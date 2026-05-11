using CommunityToolkit.HighPerformance;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using T2ACore;
using TPFun_Excel;

namespace Flow2Layout;

/// <summary>
/// 设备表分析
/// </summary>
public class EquipListAnalyzor
{
    /// <summary>
    /// 执行基于Excel的完整解析
    /// </summary>
    /// <param name="task"></param> 
    /// <param name="fileBusiness"></param>
    /// <param name="account"></param> 
    /// <param name="username"></param> 
    /// <param name="tenant"></param> 
    /// <param name="msgHub"></param> 
    /// <returns></returns>
    public static async Task<(bool, string, List<Equiplist02_equip_Class>, List<Equiplist03_para_Class>)> DoAnalyze(
        Equiplist01_task_Class task, IFileMange_Business fileBusiness,
        string account, string username, string tenant,
        IHubContext<MessageHub> msgHub)
    {
        MemoryStream xlsxMS = null;

        //【HUB】正在获取原始文件
        await MessageHelper.SafeSendMsg(account, "正在获取原始文件", msgHub);

        var (ms, msg) = await fileBusiness.GetObjectStreamOss(
            task.Equip_list_path, Config.OssConfig.BucketName);
        if (msg != "ok")
        {
            return (false, "文件获取失败", null, null);
        }

        //判断ms的文件是Xlsx，还是其他 
        if (task.File_ext.ToLower() == "xlsx") //需要利用Textin进行转化
        {
            task.Result_path = task.Equip_list_path;
            xlsxMS = ms;
        }
        else
        {
            //【HUB】发现原始文件需要处理
            await MessageHelper.SafeSendMsg(account, "发现原始文件需要处理", msgHub);

            var (textinStatus, textinMsg, newXlsxPath) = await FunTextin_EquipList
                .DoTexinTransform(task, ms, fileBusiness, account, username, tenant);

            if (!textinStatus)
            {
                return (textinStatus, textinMsg, null, null);
            }

            task.Result_path = newXlsxPath;

            var (newMs, newMsg) = await fileBusiness.GetObjectStreamOss(
                newXlsxPath, Config.OssConfig.BucketName);
            if (newMsg != "ok")
            {
                return (false, "新文件获取失败", null, null);
            }

            xlsxMS = newMs;

            //【HUB】原始文件处理完成
            await MessageHelper.SafeSendMsg(account, "原始文件处理完成", msgHub);
        }

        var (xlsxStatus, xlsxMsg, resEquips, resParas) =
            await DoXlsxDirect(task, xlsxMS, account, msgHub);

        return (xlsxStatus, xlsxMsg, resEquips, resParas);

    }

    /// <summary>
    /// 直接处理Excel的xlsx文件
    /// </summary>
    /// <param name="task"></param>
    /// <param name="ms"></param>
    /// <param name="account"></param>
    /// <param name="msgHub"></param>
    /// <returns></returns>
    private static async Task<(bool, string, List<Equiplist02_equip_Class>, List<Equiplist03_para_Class>)> DoXlsxDirect(
        Equiplist01_task_Class task, MemoryStream ms, string account, IHubContext<MessageHub> msgHub)
    {
        //File.WriteAllBytes("test.xlsx", ms.ToArray());

        var resEquips = new List<Equiplist02_equip_Class>();
        var resParas = new List<Equiplist03_para_Class>();

        var filePath = Path.GetFileName(task.Equip_list_path);
        var (excelStatus, excelMsg, cells, fileName) = XlsxReader.GetAllFromStream(ms, filePath);

        if (!excelStatus)
        {
            return (false, excelMsg, null, null);
        }

        //【HUB】准备工作完成
        await MessageHelper.SafeSendMsg(account, "准备工作完成", msgHub);

        //1. 找到初始的设备行 
        var (srStatus, srMsg, startRow) = await FunLLM_EquipList
            .GetEquipStartRow(cells, task.Id, account);
        if (!srStatus)
        {
            return (false, srMsg, null, null);
        }

        //【HUB】找到原表中设备起始行为
        await MessageHelper.SafeSendMsg(account, "找到原表中设备起始行为第" + startRow + "行", msgHub);

        //2. 将表头全部去掉;将表格中可能重复的表头也去掉 
        var headerCells = cells.FindAll(x => x.Row == startRow - 1);
        var headerFirstContent = headerCells.Find(x => x.Col == 1)?.Content.Trim(); 
        var tempEquipCells = cells.FindAll(x => x.Row >= startRow); 
        var headerRows = new List<int>(); 
        foreach (var cell in tempEquipCells)
        {
            if (cell.Col == 1 && cell.Content.Trim() == headerFirstContent)
            {
                headerRows.Add(cell.Row);
            }
        } 
        var equipCells = tempEquipCells.FindAll(x => !headerRows.Contains(x.Row));

        //3. 将设备分组 
        //分组规则：按Row排序，当遇到新Row且该Row的第一列(Col==1)内容非空时，开启新分组
        var equipGroups = EquipDataGroup.GroupCells(equipCells);

        //【HUB】设备信息片段
        await MessageHelper.SafeSendMsg(account, "找到设备信息片段共" + equipGroups.Count + "条", msgHub);

        var i = 0;
        foreach (var equipGroup in equipGroups)
        {
            i++;

            //【HUB】正在处理第x个设备
            await MessageHelper.SafeSendMsg(account, "正在处理第" + i + "个设备(共" + equipGroups.Count + ")", msgHub);

            //4. 对每一个设备分组进行处理，生成对应的设备极其参数 
            var (markupStatus, markupMsg, tempEquips) = await FunLLM_EquipList
                .GenerateEquips(equipGroup, headerCells, task.Id, account);

            if (markupStatus)
            {
                //5.将tempEquips整理成结构化的 
                var (newEquips, newParas) = EquipData.Cast(tempEquips, task);
                resEquips.AddRange(newEquips);
                resParas.AddRange(newParas);
            }

        }

        return (true, "OK", resEquips, resParas);
    }

    ///// <summary>
    ///// 执行基于Excel的完整解析
    ///// </summary>
    ///// <param name="task"></param> 
    ///// <param name="fileBusiness"></param>
    ///// <param name="account"></param> 
    ///// <returns></returns>
    //public static async Task<(bool, string, List<Equiplist02_equip_Class>, List<Equiplist03_para_Class>)> DoExcelProcess(
    //    Equiplist01_task_Class task, IFileMange_Business fileBusiness, string account)
    //{
    //    var (ms, msg) = await fileBusiness.GetObjectStreamOss(
    //        task.Equip_list_path, Config.OssConfig.BucketName);
    //    if (msg != "ok")
    //    {
    //        return (false, "文件获取失败", null, null);
    //    }

    //    var filePath = Path.GetFileName(task.Equip_list_path);
    //    var (excelStatus, excelMsg, cells, fileName) = XlsxReader.GetAllFromStream(ms, filePath);

    //    if (!excelStatus)
    //    {
    //        return (false, excelMsg, null, null);
    //    }

    //    //1. 找到初始的设备行 
    //    var (srStatus, srMsg, startRow) = await FunLLM_EquipList
    //        .GetEquipStartRow(cells, task.Id, account);
    //    if (!srStatus)
    //    {
    //        return (false, srMsg, null, null);
    //    }

    //    //2. 将表头全部去掉，然后将数据段落分组
    //    var equipCells = cells.FindAll(x => x.Row >= startRow);
    //    var equipGroups = EquipDataGroup.GroupCells(equipCells);

    //    var resEquips = new List<Equiplist02_equip_Class>();
    //    var resParas = new List<Equiplist03_para_Class>();

    //    foreach (var equipGroup in equipGroups)
    //    {
    //        //3. 对每一个设备分组进行处理，生成对应的设备极其参数 
    //        var (markupStatus, markupMsg, tempEquips) = await FunLLM_EquipList
    //            .GenerateEquips(equipGroup, task.Id, account);

    //        if (markupStatus)
    //        {
    //            //4.将tempEquips整理成结构化的 
    //            var (newEquips, newParas) = EquipData.Cast(tempEquips, task);
    //            resEquips.AddRange(newEquips);
    //            resParas.AddRange(newParas);
    //        }

    //    }

    //    return (true, "OK", resEquips, resParas);

    //}




    ///// <summary>
    ///// 执行textin解析
    ///// </summary>
    ///// <param name="task"></param>
    ///// <param name="taskBusiness"></param>
    ///// <param name="fileBusiness"></param>
    ///// <param name="account"></param>
    ///// <param name="username"></param>
    ///// <returns></returns>
    //public static async Task<(bool, string)> DoAnlyze(Equiplist01_task_Class task,
    //    IEquiplist01_task_Business taskBusiness, IFileMange_Business fileBusiness,
    //    string account, string username)
    //{
    //    var (ms, msg) = await fileBusiness.GetObjectStreamOss(
    //        task.Equip_list_path, Config.OssConfig.BucketName);
    //    if (msg != "ok")
    //    {
    //        return (false, "文件获取失败");
    //    }

    //    var (executeStatus, executeMsg, executingData, statusCode) = FunTextin.Execute(
    //        task.File_name, ms, SysSettingConfig.TEXTIN_URL, SysSettingConfig.TEXTIN_KEY);

    //    if (!executeStatus)
    //    {
    //        return (executeStatus, executeMsg);
    //    }

    //    task.Status = statusCode;
    //    task.Analyze_id = executingData;
    //    task.Update_time = FunCommon.GetStandardTimeStamp();
    //    task.Update_account = account;
    //    task.Update_username = username;

    //    var updateRes = taskBusiness.Update(task);

    //    return (updateRes, "执行提交");
    //}

    ///// <summary>
    ///// 执行检查
    ///// </summary>
    ///// <param name="task"></param>
    ///// <param name="taskBusiness"></param>
    ///// <param name="fileBusiness"></param>
    ///// <param name="account"></param>
    ///// <param name="username"></param>
    ///// <param name="tenant"></param>
    ///// <returns></returns>
    //public static async Task<(bool, string, string)> DoCheck(Equiplist01_task_Class task,
    //    IEquiplist01_task_Business taskBusiness, IFileMange_Business fileBusiness,
    //    string account, string username, string tenant)
    //{
    //    task.Status = 11; //改为进行中
    //    task.Result_path = "";
    //    task.Update_time = FunCommon.GetStandardTimeStamp();
    //    task.Update_account = account;
    //    task.Update_username = username;

    //    var updateRes1 = taskBusiness.Update(task);

    //    var (checkStatus, checkMsg, resContent, resPath) = await FunTextin.Check(
    //        task.Analyze_id, task.File_name,
    //        SysSettingConfig.TEXTIN_URL, SysSettingConfig.TEXTIN_KEY,
    //        fileBusiness, account, username, tenant);

    //    if (!checkStatus)
    //    {
    //        task.Status = 12;
    //    }
    //    else
    //    {
    //        task.Status = 13;
    //    }
    //    task.Result_path = resPath;
    //    task.Update_time = FunCommon.GetStandardTimeStamp();
    //    task.Update_account = account;
    //    task.Update_username = username;

    //    var updateRes = taskBusiness.Update(task);

    //    return (updateRes, "执行提交", resContent);
    //}

    ///// <summary>
    ///// 使用大语言模型解析
    ///// </summary>
    ///// <param name="task"></param>
    ///// <param name="mdContent"></param>
    ///// <param name="taskBusiness"></param>
    ///// <param name="fileBusiness"></param>
    ///// <param name="account"></param>
    ///// <param name="username"></param>
    ///// <param name="tenant"></param>
    ///// <returns></returns>
    //public static async Task<(bool, string, MemoryStream)> DoUseLLM(Equiplist01_task_Class task, string mdContent,
    //    IEquiplist01_task_Business taskBusiness, IFileMange_Business fileBusiness,
    //    string account, string username, string tenant)
    //{
    //    var res = false;
    //    var msg = "";
    //    MemoryStream ms = null;

    //    task.Status = 21; //改为进行中 
    //    task.Update_time = FunCommon.GetStandardTimeStamp();
    //    task.Update_account = account;
    //    task.Update_username = username;

    //    var updateRes1 = taskBusiness.Update(task);

    //    var allQuestion = MakeQuestion(mdContent);

    //    var (difyStatus, difyMsg, resText, resAudio) = await FunDifyHttp.Generate(
    //        SysSettingConfig.AI_BASE_URL, SysSettingConfig.AI_APP_KEY,
    //        task.Id.ToString(), allQuestion, account, null);

    //    if (!difyStatus)
    //    {
    //        //LLM的错误，返回上一步做的md文件
    //        task.Status = 23; //改为失败
    //        task.Error_text = difyMsg;
    //        task.Update_time = FunCommon.GetStandardTimeStamp();
    //        task.Update_account = account;
    //        task.Update_username = username;
    //        var updateRes2 = taskBusiness.Update(task);

    //        res = false;
    //        msg = difyMsg;
    //    }
    //    else
    //    {
    //        //这里还是去生成一下Excel吧
    //        (bool excelStatus, string excelMsg, MemoryStream excelMS) = MakeEquipList(resText, task.Workshop_code);
    //        if (!excelStatus)
    //        {
    //            task.Status = 23; //改为失败
    //            task.Error_text = excelMsg;
    //            task.Update_time = FunCommon.GetStandardTimeStamp();
    //            task.Update_account = account;
    //            task.Update_username = username;
    //            var updateRes3 = taskBusiness.Update(task);

    //            res = false;
    //            msg = excelMsg;
    //        }
    //        else
    //        {
    //            var resUpload = await fileBusiness.UploadFileByBytes(excelMS.ToArray(),
    //                task.File_name + ".xlsx", "application/octet-stream",
    //                account, username, tenant);

    //            task.Status = 22; //改为成功
    //            task.Result_path = resUpload.Status ? resUpload.FilePath : task.Result_path;
    //            task.Error_text = excelMsg;
    //            task.Update_time = FunCommon.GetStandardTimeStamp();
    //            task.Update_account = account;
    //            task.Update_username = username;
    //            var updateRes3 = taskBusiness.Update(task);

    //            ms = excelMS;

    //            res = true;
    //            msg = "OK";
    //        }
    //    }

    //    return (res, msg, ms);

    //}

    ///// <summary>
    ///// 创建设备表信息
    ///// </summary>
    ///// <param name="task"></param>
    ///// <param name="fileStream"></param>
    ///// <param name="equipBusiness"></param>
    ///// <param name="paraBusiness"></param>
    ///// <param name="account"></param>
    ///// <param name="username"></param>
    ///// <returns></returns>
    //public static (bool, string) DoMakeEquipments(Equiplist01_task_Class task, MemoryStream fileStream,
    //    IEquiplist02_equip_Business equipBusiness, IEquiplist03_para_Business paraBusiness,
    //    string account, string username)
    //{
    //    EquipListImportTemplate template = EquipListImportTemplate.Init();

    //    var (fileCellsStatus, fileCellsMsg, fileCells, _) = XlsxReader.GetAllFromStream(fileStream, "");

    //    if (!fileCellsStatus)
    //    {
    //        return (false, fileCellsMsg);
    //    }

    //    var (status, msg, equips, paras) = ImportWithTemplate(task, fileCells, template, account, username);

    //    if (!status)
    //    {
    //        return (status, msg);
    //    }

    //    var ovEquips = equipBusiness.SearchBy_Equiplist01_task_id(task.Id);
    //    var ovParas = paraBusiness.SearchBy_Equiplist01_task_id(task.Id);

    //    equipBusiness.Delete(ovEquips);
    //    paraBusiness.Delete(ovParas);
    //    equipBusiness.Add(equips);
    //    paraBusiness.Add(ovParas);

    //    return (status, msg);

    //}

    ///// <summary>
    ///// 模板式导入
    ///// </summary>
    ///// <param name="task"></param> 
    ///// <param name="fileCells"></param>
    ///// <param name="template"></param> 
    ///// <param name="account"></param> 
    ///// <param name="username"></param> 
    ///// <returns></returns>
    //public static (bool success, string msg, List<Equiplist02_equip_Class>, List<Equiplist03_para_Class>) ImportWithTemplate(
    //    Equiplist01_task_Class task, List<Cell> fileCells, EquipListImportTemplate template, string account, string username)
    //{
    //    //获取所有的Equip_para_template_Class
    //    //var paraTemplates = templateBusiness.GetAll();

    //    //处理表头

    //    ////表头中具有信息的单元格集合
    //    //List<Cell> templateHeadInfoCells = template.HeadCells
    //    //    .FindAll(x => x.Content.Contains("{{") &&
    //    //                  x.Content.Contains("}}"));

    //    ////表头结果集合
    //    //List<MyData> headResults = new List<MyData>();

    //    //foreach (Cell headInfoCell in templateHeadInfoCells)
    //    //{
    //    //    //模板单元格 headInfoCell

    //    //    //找fileCells中同样位置的 
    //    //    var fileCell = fileCells.Find(
    //    //        x => x.Col == headInfoCell.Col &&
    //    //             x.Row == headInfoCell.Row);

    //    //    var parseDatas = FunMatch.ParseTemplate(headInfoCell.Content, fileCell.Content);

    //    //    headResults.AddRange(parseDatas);
    //    //}

    //    //将fileCells,去掉表头，并按行号进行排序
    //    fileCells = fileCells
    //        .FindAll(x => x.Col <= template.MaxCol &&
    //                      x.Row > template.HeadMaxRow)
    //        .OrderBy(x => x.Row)
    //        .ToList();

    //    var fileLines = fileCells.GroupBy(x => x.Row).OrderBy(x => x.Key).ToList();

    //    var resEquips = new List<Equiplist02_equip_Class>(); //结果集设备
    //    var resParas = new List<Equiplist03_para_Class>(); //结果集参数

    //    var currentEquip = new Equiplist02_equip_Class();

    //    foreach (var line in fileLines)
    //    {
    //        var lineCells = line.ToList();

    //        var contentTest = true; //整行全空检测
    //        foreach (var cell in lineCells)
    //        {
    //            contentTest = contentTest && string.IsNullOrEmpty(cell.Content);
    //        }
    //        if (contentTest)
    //        {
    //            break; //遇到空行就跳出了
    //        }

    //        if (!string.IsNullOrEmpty(lineCells.First(x => x.Col == 1)?.Content.Trim()))//首列不为空，说明是设备
    //        {
    //            currentEquip = EquipCast_Template.CastFromLineCells(task.Id,
    //                task.Project_code, task.Workshop_code, lineCells,
    //                template.NodeCells, resEquips, account, username,
    //                out List<Equiplist03_para_Class> templateParas);

    //            //if (currentEquip.Equip_name == "型号")
    //            //{
    //            //    Console.WriteLine("");
    //            //}

    //            resEquips.Add(currentEquip);
    //            resParas.AddRange(templateParas);
    //        }
    //        else
    //        {
    //            var para = EquipCast_Template.CastFromLineCells(
    //                lineCells, template.ParaCells, currentEquip,
    //                account, username);

    //            resParas.Add(para);
    //        }
    //    }

    //    //后检查
    //    var otherWorkshopEquips = resEquips.FindAll(x => x.Workshop_code != task.Workshop_code);
    //    if (otherWorkshopEquips.Count > 0)
    //    {
    //        return (false, "混入其他子项设备，无法导入(" +
    //            otherWorkshopEquips[0].Workshop_code + ")", null, null);
    //    }

    //    var blankEquipCodes = resEquips.FindAll(x => x.Equip_code == task.Workshop_code);
    //    if (blankEquipCodes.Count > 0)
    //    {
    //        return (false, "找到没有设备编号的数据，无法导入(" +
    //            blankEquipCodes[0].Equip_name + ")", null, null);
    //    }

    //    bool hasDuplicates = resEquips.Count != resEquips.DistinctBy(x => x.Equip_code).Count();
    //    if (hasDuplicates)
    //    {
    //        var duplicateEquipCodes = resEquips
    //            .GroupBy(x => x.Equip_code)
    //            .Where(g => g.Count() > 1)
    //            .Select(g => g.Key)
    //            .ToList();

    //        return (false, "设备表具有相同的设备编号，无法导入(" +
    //            JsonConvert.SerializeObject(duplicateEquipCodes) + ")", null, null);
    //    }

    //    var equipCodes = resEquips.Select(x => x.Equip_code
    //        .Trim().Replace("\r", "").Replace("\n", ""));

    //    // 使用GroupBy按元素值分组，然后筛选出计数大于1的组  
    //    var duplicates = equipCodes.GroupBy(x => x)
    //        .Where(group => group.Count() > 1)
    //        .Select(group => group.Key) // 选择重复的键（即元素值）
    //        .ToList();

    //    if (duplicates.Count != 0)
    //    {
    //        return (false, "设备表具有相同的设备编号，无法导入(" +
    //            JsonConvert.SerializeObject(duplicates) + ")", null, null);
    //    }

    //    ////查找已有数据
    //    //var originEquips = SearchBy_Workshop_code(workshopCode)
    //    //    .FindAll(x => x.Equip_major == major);
    //    //var originEquipCodes = originEquips.Select(x => x.Equip_code).ToList();
    //    //var originParas = paraBusiness.SearchBy_Equip_codes(originEquipCodes);

    //    //var res = dbHelper.WithTransaction(() =>
    //    //{
    //    //    Delete(originEquips);
    //    //    paraBusiness.Delete(originParas);
    //    //    Add(resEquips);
    //    //    paraBusiness.Add(resParas);
    //    //});

    //    return (true, "OK", resEquips, resParas);
    //}


    ///// <summary>
    ///// 创建完整提示词问题
    ///// </summary>
    ///// <param name="paraContents"></param>  
    ///// <returns></returns>
    //public static string MakeQuestion(string paraContents)
    //{
    //    var res = "";
    //    res += "你是一位设备专家，现在需要根据用户提供的文本来抽取设备参数信息的结构化数据。要抽取的设备参数信息字段如下： \r\n\r\n";
    //    res += "设备编号(equip_code),设备名称(equip_name), 参数名(para_name), 参数类型(para_type), 参数值(para_value), 参数单位(unit) \r\n\r\n";
    //    res += "注意：1. 参数类型字段为：integer,double,string \r\n\r\n";
    //    res += "2. 你必须严格返回结构化的json数据，不要返回额外内容！这点切记！ \r\n\r\n";
    //    res += "3. 要抽取的这6个字段的类型都是字符串 \r\n\r\n";
    //    res += "4. 用户提供的设备参数信息中，可能存在设备编号写在一起，数量写成对应值的情况，遇到这种情况，你应该将设备编号分开，使设备和设备设备编号一对一呈现 \r\n\r\n";
    //    res += "如：设备编号为111BC01~05，这其实是表示111BC01，111BC02，111BC03，111BC04，111BC05这5台设备，所以你应该将其充分分开，不用考虑数据冗余问题 \r\n\r\n";
    //    res += "又如：设备编号为111BC03A/B/C，这其实是表示111BC03A，111BC03B，111BC03C这3台设备，同样要将其充分分开，不用考虑数据冗余问题 \r\n\r\n";
    //    res += "目前用户提供的文本在<ParaContents></ParaContents>的标签内，如下：";
    //    res += "<ParaContents>";
    //    res += paraContents;
    //    res += "</ParaContents>";
    //    res += "请根据上述内容抽取结构化设备参数信息。\r\n\r\n";
    //    return res;
    //}

    //private static (bool Status, string Msg, MemoryStream MS) MakeEquipList(string jsonContent, string workshopCode)
    //{
    //    var originDatas = JsonConvert.DeserializeObject<List<EquipExtractModel>>(jsonContent);
    //    List<Equipment> equips = Equipment.DistinctByEquipCode(originDatas, workshopCode);
    //    var cells = new List<Cell>();
    //    AddEquipListTitle(cells, workshopCode); //添加表头

    //    int currentRow = 8;
    //    foreach (Equipment equip in equips)
    //    {
    //        currentRow++;
    //        currentRow = AddEquip(cells, workshopCode, equip, currentRow);
    //    }

    //    //TODO 这里可以换成带格式的
    //    //XlsxWriter.WriteToFileWithSytle(cells);

    //    return XlsxWriter.WriteToFile(cells);

    //}

    //private static void AddEquipListTitle(List<Cell> cells, string workshopCode)
    //{
    //    cells.Add(Cell.New(1, 1, "PROJECT NAME", workshopCode));
    //    cells.Add(Cell.New(1, 4, "项目编号-项目名称", workshopCode));
    //    cells.Add(Cell.New(1, 8, "APPROVED", workshopCode));

    //    cells.Add(Cell.New(2, 1, "工程代号及名称", workshopCode));
    //    cells.Add(Cell.New(2, 8, "审   定", workshopCode));

    //    cells.Add(Cell.New(3, 1, "SUB-SECTION", workshopCode));
    //    cells.Add(Cell.New(3, 4, workshopCode + "-子项名称", workshopCode));
    //    cells.Add(Cell.New(3, 8, "CHECKED", workshopCode));
    //    cells.Add(Cell.New(3, 10, "REV.", workshopCode));

    //    cells.Add(Cell.New(4, 1, "子项代号及名称 ", workshopCode));
    //    cells.Add(Cell.New(4, 8, "校   核", workshopCode));
    //    cells.Add(Cell.New(4, 10, "修改版号", workshopCode));

    //    cells.Add(Cell.New(5, 1, "DESIGN PHASE", workshopCode));
    //    cells.Add(Cell.New(5, 8, "DESIGNED", workshopCode));
    //    cells.Add(Cell.New(5, 10, "REV.DATE", workshopCode));

    //    cells.Add(Cell.New(6, 1, "设计阶段", workshopCode));
    //    cells.Add(Cell.New(6, 8, "设   计", workshopCode));
    //    cells.Add(Cell.New(6, 10, "修改日期", workshopCode));

    //    cells.Add(Cell.New(7, 1, "ITEM NO.", workshopCode));
    //    cells.Add(Cell.New(7, 4, "TECHNICAL SPECIFICATION", workshopCode));
    //    cells.Add(Cell.New(7, 7, "Q'TY", workshopCode));
    //    cells.Add(Cell.New(7, 8, "WEIGHT", workshopCode));
    //    cells.Add(Cell.New(7, 9, "POWER", workshopCode));
    //    cells.Add(Cell.New(7, 10, "COMP.AIR", workshopCode));
    //    cells.Add(Cell.New(7, 11, "WATER", workshopCode));
    //    cells.Add(Cell.New(7, 12, "REMARKS", workshopCode));

    //    cells.Add(Cell.New(8, 1, "设备编号", workshopCode));
    //    cells.Add(Cell.New(8, 4, "技术参数", workshopCode));
    //    cells.Add(Cell.New(8, 7, "数量", workshopCode));
    //    cells.Add(Cell.New(8, 8, "重量(kg)", workshopCode));
    //    cells.Add(Cell.New(8, 9, "功率(kW)", workshopCode));
    //    cells.Add(Cell.New(8, 10, "耗气量\r\n(m³/min)", workshopCode));
    //    cells.Add(Cell.New(8, 11, "耗水量\r\n(m³/h)", workshopCode));
    //    cells.Add(Cell.New(8, 12, "备注", workshopCode));
    //}

    //private static int AddEquip(List<Cell> cells, string workshopCode, Equipment equip, int row)
    //{
    //    cells.Add(Cell.New(row, 1, workshopCode, workshopCode));
    //    cells.Add(Cell.New(row, 2, equip.Equip_code, workshopCode));
    //    cells.Add(Cell.New(row, 4, equip.Equip_name, workshopCode));

    //    var templateParas = equip.Paras.FindAll(x => x.Is_from_template == 11);

    //    AddTemplatePara(cells, workshopCode, row, templateParas, 7, "数量");
    //    AddTemplatePara(cells, workshopCode, row, templateParas, 8, "重量");
    //    AddTemplatePara(cells, workshopCode, row, templateParas, 9, "功率");
    //    AddTemplatePara(cells, workshopCode, row, templateParas, 10, "耗气量");
    //    AddTemplatePara(cells, workshopCode, row, templateParas, 11, "耗水量");
    //    AddTemplatePara(cells, workshopCode, row, templateParas, 12, "备注");

    //    var paras = equip.Paras.FindAll(x => x.Is_from_template == 10);

    //    foreach (var para in paras)
    //    {
    //        row++;
    //        cells.Add(Cell.New(row, 4, para.Para_name, workshopCode));
    //        cells.Add(Cell.New(row, 5, para.Para_value, workshopCode));
    //        cells.Add(Cell.New(row, 6, para.Para_unit, workshopCode));
    //    }
    //    return row;
    //}

    //private static void AddTemplatePara(List<Cell> cells, string workshopCode,
    //    int row, List<EquipPara> templateParas, int col, string paraName)
    //{
    //    var para = templateParas.Find(x => x.Para_name == paraName);
    //    if (para != null)
    //    {
    //        cells.Add(Cell.New(row, col, para.Para_value, workshopCode));
    //    }
    //}
}

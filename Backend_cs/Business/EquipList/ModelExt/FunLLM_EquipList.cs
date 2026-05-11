using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using T2ACore;
using TPFun_Excel;

namespace Flow2Layout;

/// <summary>
/// 设备表解析执行器
/// </summary>
public static class FunLLM_EquipList
{
    /// <summary>
    /// 执行预分析,将excel表格，前20行，发给AI，找到设备开始的第一行
    /// </summary>
    /// <param name="cells"></param> 
    /// <param name="taskId"></param>
    /// <param name="account"></param> 
    /// <returns></returns>
    public static async Task<(bool, string, int)> GetEquipStartRow(List<Cell> cells, Guid taskId, string account)
    {
        var tempCells = cells.FindAll(x => x.Row <= 20); //找到前20行

        var preAnalyzeQuestion = MakePreAnalyzeQuestion(tempCells);

        var (difyStatus, difyMsg, resText, _) = await FunDifyHttp.Generate(
            SysSettingConfig.AI_BASE_URL, SysSettingConfig.AI_APP_KEY,
            taskId.ToString(), preAnalyzeQuestion, account, null);

        if (!difyStatus)
        {
            return (false, difyMsg, -1);
        }

        var res = int.TryParse(resText, out int startRow);

        if (!res)
        {
            return (false, resText + "非数字", -1);
        }

        return (res, "OK", startRow);
    }

    /// <summary>
    /// 预分析完整提示词问题
    /// </summary>
    /// <param name="cells"></param>  
    /// <returns></returns>
    public static string MakePreAnalyzeQuestion(List<Cell> cells)
    {
        var contents = JsonConvert.SerializeObject(cells);
        var res = "";
        res += "下面是一个设备信息表的数据，我抽取了前20行，请你帮我看一下，" +
               "从哪行开始是记录第一个设备开始的行？请只返回一个int值！\r\n";
        res += "目前用户提供的文本在<Contents></Contents>的标签内，如下：";
        res += "<Contents>";
        res += contents;
        res += "</Contents>";
        return res;
    }

    /// <summary>
    /// 将一段设备的Cells整理成结构化的数据
    /// </summary>
    /// <param name="cells"></param> 
    /// <param name="headerLine"></param> 
    /// <param name="taskId"></param>
    /// <param name="account"></param> 
    /// <returns></returns>
    public static async Task<(bool, string, List<EquipData>)> GenerateEquips(
        List<Cell> cells, List<Cell> headerLine, Guid taskId, string account)
    {
        var preAnalyzeQuestion = MakeEquipQuestion(cells, headerLine);

        var (difyStatus, difyMsg, resText, _) = await FunDifyHttp.Generate(
            SysSettingConfig.AI_BASE_URL, SysSettingConfig.AI_APP_KEY,
            taskId.ToString(), preAnalyzeQuestion, account, null);

        if (!difyStatus)
        {
            return (false, difyMsg, null);
        }

        try
        {
            var equips = JsonConvert.DeserializeObject<List<EquipData>>(resText);
            return (true, "OK", equips);
        }
        catch (Exception ex)
        {
            return (false, ex.ToString(), null);
            throw;
        }

    }

    /// <summary>
    /// 生成设备极其参数的信息
    /// </summary>
    /// <param name="cells"></param>  
    /// <param name="headerLine"></param>  
    /// <returns></returns>
    public static string MakeEquipQuestion(List<Cell> cells, List<Cell> headerLine)
    {
        var tempCells = cells.FindAll(x => !string.IsNullOrEmpty(x.Content));
        var contents = JsonConvert.SerializeObject(cells);
        var res = "";
        res += "下面是一些设备信息数据，你需要帮我整理成结构化的数据。\r\n";
        res += "数据的表头信息见<Header></Header>的标签内，如下：\r\n";
        res += "<Header>\r\n";
        res += JsonConvert.SerializeObject(headerLine);
        res += "</Header>\r\n";
        res += "结构化数据的Schema见<Schema></Schema>的标签内，如下：\r\n";
        res += "<Schema>\r\n";
        res += EquipData.GetAISchema();
        res += "</Schema>\r\n";
        res += "注意：";
        res += "1.设备编号的提取必须准确！它来自原始单元格中的完整内容。";
        res += "2.内容中的设备名和参数名可能有中英文，你只需要提取中文的内容";
        res += "3.返回值为List<Equip>，即数组的形式，哪怕是只有一件设备";
        res += "4.你只能返回json的数据，不能有额外的，让我无法做反序列化的内容";
        res += "数据见<Content></Content>的标签内，如下：";
        res += "<Content>\r\n";
        res += JsonConvert.SerializeObject(tempCells);
        res += "</Content>\r\n";
        return res;
    }

    //////////////////////////////////////////////////////////////////////////

    /// <summary>
    /// 通过信息寻找设备
    /// </summary>
    /// <param name="equipContent"></param>
    /// <returns></returns>
    public static async Task<(bool, string, List<FindEquip>)> FindEquipByMsg(string equipContent)
    {
        var retrieveInfos = await FunRagFlowRetrieval.RetrieveSimple(
            SysSettingConfig.RAGFLOW_URL,
            SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
            "f2l_EquipList", equipContent);

        var res = retrieveInfos.Select(x => x.Content).ToList();

        var (account, username) = ScopeUser.GetUserAccountName();

        return await FindEquip(equipContent, res, account);
    }

    /// <summary>
    /// 通过知识库寻找设备
    /// </summary>
    /// <param name="question"></param>
    /// <param name="equipInfos"></param>
    /// <param name="account"></param>
    /// <returns></returns>
    private static async Task<(bool, string, List<FindEquip>)> FindEquip(
        string question, List<string> equipInfos, string account)
    {
        var combine_question = "用户需要到知识库中寻找设备，" +
            "我已经找到了一些设备的信息，不同设备之间我用`|||`进行了分割，" +
            "请你帮我整理并返回设备信息。要求：\r\n" +
            "1. 我检索的设备信息可能不满足用户提出的硬性要求，你需要甄别；\r\n" +
            "2. 返回的信息需要包括设备的项目号，子项号，设备编号，设备名称，这些出现在每段设备信息的开头；\r\n" +
            "3. 最好还返回一些用户问题中的条件在找到的信息中的体现；\r\n" +
            "4. 最好能找到1到2个满足用户条件的设备，如果确定没有满足的，需要返回空; \r\n" +
            "5. 你需要返回结构化的数据，因为我会直接用你的返回值进行反序列化，所以你只能返回我json格式字符串，连```json ```包裹的格式都不行！; \r\n" +
            "返回值结构如下：[{project_code:\"\",workshop_code:\"\",equip_code:\"\",key_info:\"\"},...] \r\n" +
            "" +
            "用户的问题是：【" + question + "】\r\n" +
            "知识库信息为：\r\n" +
            "【" +
            string.Join("|||", equipInfos) +
            "】";


        var (difyStatus, difyMsg, resText, _) = await FunDifyHttp.Generate(
            SysSettingConfig.AI_BASE_URL, SysSettingConfig.AI_APP_KEY,
            FunCommon.MakeSortedGuid().ToString(), combine_question, account, null);

        if (!difyStatus)
        {
            return (false, difyMsg, null);
        }

        try
        {
            var finds = JsonConvert.DeserializeObject<List<FindEquip>>(resText);
            return (true, "OK", finds);
        }
        catch (Exception ex)
        {
            return (false, ex.ToString(), null);
            throw;
        }


    }

}

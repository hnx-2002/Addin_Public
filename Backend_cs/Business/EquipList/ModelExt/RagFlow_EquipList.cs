using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class RagFlow_EquipList
{
    /// <summary>
    /// 清空所有Embedding文档
    /// </summary>
    /// <returns></returns>
    public static async Task<bool> ClearAllDocuments()
    {
        Res_DatasetInfo resDataset = await FunRagFlowDataset.GetOrCreateDataset(
            SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
            "f2l_EquipList", "工艺流程图建模智能体");

        var clearStatus = await FunRagFlowDocument.DeleteDocuments(
            SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
            resDataset.Id);

        return clearStatus;
    }
      
    /// <summary>
    /// 整理为设备的信息分块
    /// </summary> 
    /// <param name="taskEquips"></param>
    /// <param name="topEquips"></param>
    /// <param name="taskParas"></param>
    /// <returns></returns>
    public static List<(string, string, string, string, string)> GetEquipListInfos(
        List<Equiplist02_equip_Class> taskEquips,
        List<Equiplist02_equip_Class> topEquips,
        List<Equiplist03_para_Class> taskParas)
    {
        var res = new List<(string, string, string, string, string)>();

        foreach (var equip in topEquips)
        {
            //找到所有的equip的二级及以下的设备
            var allChildEquips = GetAllChildEquips(equip, taskEquips);
            var allEquips = new List<Equiplist02_equip_Class> { equip };
            allEquips.AddRange(allChildEquips);

            //找到这些设备相关的所有参数
            var relatedParas = taskParas.FindAll(x =>
                allEquips.Any(child =>
                    child.Id == x.Equiplist02_equip_id));

            //生成文本
            var content = MakeEquipInfo(allEquips, relatedParas);

            res.Add((equip.Project_code, equip.Workshop_code,
                equip.Equip_code, equip.Equip_name, content));
        }
        return res;
    }


    /// <summary>
    /// 重新生成单个设备表的所有分块
    /// </summary>
    /// <param name="taskId"></param>
    /// <param name="taskEquips"></param>
    /// <param name="topEquips"></param>
    /// <param name="taskParas"></param>
    /// <returns></returns>
    public static async Task ReGenEquipList(Guid taskId,
        List<Equiplist02_equip_Class> taskEquips,
        List<Equiplist02_equip_Class> topEquips,
        List<Equiplist03_para_Class> taskParas)
    {
        Res_DatasetInfo resDataset = await FunRagFlowDataset.GetOrCreateDataset(
            SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
            "f2l_EquipList", "工艺流程图建模智能体");

        Res_DocumentInfo taskDoc = await FunRagFlowDocument.ReGenBlankDocument(
            SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
            resDataset.Id, taskId.ToString() + ".txt");

        var infos = GetEquipListInfos(taskEquips, topEquips, taskParas);

        foreach (var (projectCode, workshopCode, equipCode, equipName, content) in infos)
        {
            //构造文本
            var reqChunk = Req_AddChunk.New(content, new List<string> {
                projectCode, workshopCode, equipCode, equipName });
            Res_ChunkInfo chunk = await FunRagFlowChunk.AddChunk(
                SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_EQUIPLIST,
                resDataset.Id, taskDoc.Id, reqChunk);
        }
    }

    /// <summary>
    /// 递归获取设备的所有子设备
    /// </summary>
    /// <param name="parentEquip">父设备</param>
    /// <param name="allEquips">所有设备列表</param>
    /// <returns>所有子设备列表</returns>
    private static List<Equiplist02_equip_Class> GetAllChildEquips(
        Equiplist02_equip_Class parentEquip, List<Equiplist02_equip_Class> allEquips)
    {
        var allChildEquips = new List<Equiplist02_equip_Class>();
        var directChildren = allEquips.FindAll(x => x.Parent_code == parentEquip.Equip_code);
        allChildEquips.AddRange(directChildren);
        foreach (var child in directChildren)
        {
            allChildEquips.AddRange(GetAllChildEquips(child, allEquips));
        }
        return allChildEquips;
    }

    /// <summary>
    /// 生成分块文本
    /// </summary>
    /// <param name="equips"></param>
    /// <param name="paras"></param>
    /// <returns></returns>
    private static string MakeEquipInfo(
        List<Equiplist02_equip_Class> equips,
        List<Equiplist03_para_Class> paras)
    {
        var res = new List<string>();

        equips = equips.OrderBy(x => x.Sort).ToList();
        var top = 0;
        foreach (var equip in equips)
        {
            if (top == 0)
            {
                res.Add(equip.Project_code + " " + equip.Workshop_code + " " +
                        equip.Equip_code + " " + equip.Equip_name);
            }
            else
            {
                res.Add(equip.Equip_code + " " + equip.Equip_name);
            }

            var findParas = paras.FindAll(x => x.Equiplist02_equip_id == equip.Id);
            foreach (var para in findParas)
            {
                res.Add(para.Para_name + ":" + para.Para_value + " " + para.Para_unit);
            }
            top++;
        }

        return string.Join("\r\n", res);
    }

}

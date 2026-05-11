using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class RagFlow_RevitDll
{
    /// <summary>
    /// 方法3：【核心】上传前检查同名文件 → 存在则删除 → 再上传
    /// </summary>
    /// <param name="txtContent"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public static async Task<(bool, string)> UploadOrReplaceDocument(
        List<MethodInfo> txtContent, string fileName)
    {
        try
        {
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);

            //找到或者创建本模块的知识库
            Res_DatasetInfo resDataset = await FunRagFlowDataset.GetOrCreateDataset(
                SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_REVITDLL,
                "f2l_RevitDll", "工艺流程图建模智能体_RevitDll");

            Res_DocumentInfo taskDoc = await FunRagFlowDocument.ReGenBlankDocument(
                SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_REVITDLL,
                resDataset.Id, fileNameWithoutExt + ".md");

            foreach (MethodInfo method in txtContent)
            {
                if (method == null) continue;

                string temp_text = method.Print();

                var reqChunk = Req_AddChunk.New(temp_text,
                    new List<string> { method.Method_name, method.Name });

                Res_ChunkInfo chunk = await FunRagFlowChunk.AddChunk(
                    SysSettingConfig.RAGFLOW_URL, SysSettingConfig.RAGFLOW_KEY_REVITDLL,
                    resDataset.Id, taskDoc.Id, reqChunk);
            }

            return (true, "OK");
        }
        catch (Exception ex)
        {
            return (false, ex.ToString());
        }


    }

    /// <summary>
    /// 通过问题去寻找方法
    /// </summary>
    /// <param name="question"></param>
    /// <returns></returns>
    public static async Task<(bool, string, string)> FindFunctions(string question)
    {
        try
        {
            var retrieveInfos = await FunRagFlowRetrieval.RetrieveSimple(
                SysSettingConfig.RAGFLOW_URL,
                SysSettingConfig.RAGFLOW_KEY_REVITDLL,
                "f2l_RevitDll", question);

            var res = retrieveInfos.Select(x => x.Content).ToList();

            return (true, "OK", string.Join("\n", res));
        }
        catch (Exception ex)
        {
            return (false, ex.ToString(), null);
        }
    }

}

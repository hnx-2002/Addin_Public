using Minio.DataModel;
using Mono.Cecil;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class FunRevitDll
{
    /// <summary>
    /// 重新生成RevitDll的RAG
    /// </summary>
    /// <param name="inEntity"></param>
    /// <param name="fileBusiness"></param>
    /// <returns></returns>
    public static async Task<(bool, string)> RegenRevitDllRag(
        Revit_dll_Class inEntity, IFileMange_Business fileBusiness)
    {
        // 3. 从OSS下载文件流
        //var filePath = inEntity.File_path.Replace("%2F", "//");
        var fileName = inEntity.File_name;
        var (ms, msg) = await fileBusiness.GetObjectStreamOss(
            inEntity.File_path, Config.OssConfig.BucketName);

        if (msg != "ok")
        {
            return (false, "文件获取失败");
        }

        List<MethodInfo> txtContent = ParseDllToText(ms);

        var (regenStatus, regenMsg) = await RagFlow_RevitDll
            .UploadOrReplaceDocument(txtContent, fileName);

        return (regenStatus, regenMsg);

    }

    /// <summary>
    /// 读取dll中的方法
    /// TODO @zzy
    /// 手眼方法，不是已经加了Attribute么？ 需要反射去找么？
    /// 另外，走的Attribute，所以是不是Mono.Cecil依赖也是不需要的？
    /// </summary>
    /// <param name="ms"></param>
    /// <returns></returns>
    private static List<MethodInfo> ParseDllToText(MemoryStream ms)
    {
        List<MethodInfo> resultList = new List<MethodInfo>();

        using (var stream = new MemoryStream(ms.ToArray()))
        {
            var assembly = AssemblyDefinition.ReadAssembly(stream);

            foreach (var module in assembly.Modules)
            {
                foreach (var type in module.Types)
                {
                    if (!type.IsPublic || type.IsInterface || type.IsValueType)
                        continue;

                    foreach (var method in type.Methods)
                    {
                        if (!method.IsPublic || !method.IsStatic)
                            continue;

                        bool hasCustomAttribute = method.CustomAttributes.Any(a =>
                            !a.AttributeType.Namespace.StartsWith("System.") &&
                            !a.AttributeType.FullName.StartsWith("System.")
                        );

                        if (!hasCustomAttribute)
                            continue;

                        // 读取名称 + 描述
                        string title = "";
                        string description = "";

                        var firstAttr = method.CustomAttributes.FirstOrDefault(a =>
                            !a.AttributeType.Namespace.StartsWith("System."));

                        if (firstAttr != null)
                        {
                            if (firstAttr.ConstructorArguments.Count >= 1)
                                title = firstAttr.ConstructorArguments[0].Value?.ToString() ?? "";
                            if (firstAttr.ConstructorArguments.Count >= 2)
                                description = firstAttr.ConstructorArguments[1].Value?.ToString() ?? "";
                        }

                        // 拼接入参
                        var paramList = new List<Input_parameter>();
                        foreach (var param in method.Parameters)
                        {
                            string typeName = param.ParameterType.Name;
                            var newPara = Input_parameter.New(param.Name, "", typeName);
                            paramList.Add(newPara);
                        }
                         
                        // 清理字符
                        title = title.Trim();
                        description = description.Trim();

                        // ✅ 创建对象
                        var info = MethodInfo.New(method.Name, title, description, paramList); 

                        // ✅ 加入 List<object>
                        resultList.Add(info);
                    }
                }
            }
        }

        return resultList;
    }


    /// <summary>
    /// 问AI过程，自动更新 is_finished 状态
    /// 规则：除 input_type = Document 的参数外，其余所有参数值都 != Null → is_finished = true
    /// </summary>
    public static bool AutoUpdateIsFinishedStatus(MethodInfo obj)
    {
        bool allValid = true;
        foreach (Input_parameter paramObj in obj.Input_parameters)
        {
            // Document 类型允许 Null，其他类型不允许
            if (paramObj.Input_type.Equals("Document", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // 非 Document 类型如果是 Null、空、空白 → 整体不完成
            if (string.IsNullOrWhiteSpace(paramObj.Para_val) ||
                paramObj.Para_val.Equals("Null", StringComparison.OrdinalIgnoreCase))
            {
                allValid = false;
                break;
            }
        }

        return allValid;

    }



}

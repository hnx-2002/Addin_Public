using System.IO;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 设备表相关的，使用Textin的方法
/// </summary>
public class FunTextin_EquipList
{
    /// <summary>
    /// 执行textin解析
    /// </summary>
    /// <param name="task"></param> 
    /// <param name="ms"></param> 
    /// <param name="fileBusiness"></param>
    /// <param name="account"></param>
    /// <param name="username"></param>
    /// <param name="tenant"></param>
    /// <returns></returns>
    public static async Task<(bool, string, string)> DoTexinTransform(Equiplist01_task_Class task,
        MemoryStream ms, IFileMange_Business fileBusiness, string account, string username, string tenant)
    {
        //执行Textin
        var (executeStatus, executeMsg, executingData, _) = FunTextin.Execute(
            task.File_name, ms, SysSettingConfig.TEXTIN_URL, SysSettingConfig.TEXTIN_KEY);
        if (!executeStatus)
        {
            return (executeStatus, executeMsg, null);
        }

        //textin返回了一个Id,executingData 
        task.Analyze_id = executingData;
        var (checkStatus, checkMsg, resContent, resPath) = await FunTextin.Check(
            SysSettingConfig.TEXTIN_URL, SysSettingConfig.TEXTIN_KEY,
            executingData, task.File_name, fileBusiness,
            account, username, tenant, "xlsx");

        if (!checkStatus)
        {
            return (checkStatus, checkMsg, null);
        }

        return (true, "OK", resPath);
    }

}

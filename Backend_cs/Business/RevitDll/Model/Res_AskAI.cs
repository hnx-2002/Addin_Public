using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Reflection;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class Res_AskAI
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 方法名
    /// </summary>
    public string Method_name { get; set; }

    /// <summary>
    /// 参数集合
    /// </summary>
    public List<Input_parameter> Input_parameters { get; set; }

    /// <summary>
    /// 是否完成
    /// </summary>
    public bool Is_finished { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Library_name { get; set; }

    /// <summary>
    /// 错误
    /// </summary>
    /// <param name="error"></param>
    /// <returns></returns>
    public static Res_AskAI CastError(string error)
    {
        var newModel = new Res_AskAI();
        newModel.Success = false;
        newModel.Method_name = error;
        newModel.Input_parameters = null;
        newModel.Is_finished = false;
        newModel.Library_name = "";
        return newModel;
    }

    /// <summary>
    /// OK
    /// </summary>
    /// <param name="method"></param> 
    /// <param name="isFinish"></param>
    /// <param name="libraryName"></param>
    /// <returns></returns>
    public static Res_AskAI CastOK(MethodInfo method, bool isFinish, string libraryName)
    {
        var newModel = new Res_AskAI();
        newModel.Success = true;
        newModel.Method_name = method.Method_name;
        newModel.Input_parameters = method.Input_parameters;
        newModel.Is_finished = isFinish;
        newModel.Library_name = libraryName;
        return newModel;
    }
}

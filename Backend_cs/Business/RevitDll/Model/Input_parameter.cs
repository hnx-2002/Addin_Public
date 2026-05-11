namespace Flow2Layout;

/// <summary>
/// 输入参数
/// </summary>
public class Input_parameter
{
    /// <summary>
    /// 参数名
    /// </summary>
    public string Para_name { get; set; }

    /// <summary>
    /// 参数值
    /// </summary>
    public string Para_val { get; set; }

    /// <summary>
    /// 参数类型
    /// </summary>
    public string Input_type { get; set; }

    /// <summary>
    /// 打印输出
    /// </summary>
    /// <returns></returns>
    public string Print()
    {
        return "参数名：" + Para_name + ";" +
               "参数值：" + Para_val + ";" +
               "类型：" + Input_type + "\n";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <param name="val"></param>
    /// <param name="paraType"></param>
    /// <returns></returns>
    public static Input_parameter New(string name, string val, string paraType)
    {
        var newModel = new Input_parameter();
        newModel.Para_name = name;
        newModel.Para_val = val;
        newModel.Input_type = paraType;
        return newModel;
    }
}

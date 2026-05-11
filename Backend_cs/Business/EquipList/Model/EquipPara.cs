namespace Flow2Layout;

/// <summary>
/// 参数实体
/// </summary> 
public class EquipPara
{
    /// <summary>
    /// 排序{Frontend:Number}
    /// </summary> 
    public int Sort { get; set; }

    /// <summary>
    /// 参数名{Search}{Validate:NotEmpty}
    /// </summary> 
    public string Para_name { get; set; }

    /// <summary>
    /// 参数类型{Frontend:Select(string:字符串,int:整数,double:浮点数)}
    /// </summary> 
    public string Para_type { get; set; }

    /// <summary>
    /// 参数单位
    /// </summary> 
    public string Para_unit { get; set; }

    /// <summary>
    /// 参数值
    /// </summary> 
    public string Para_value { get; set; }

}

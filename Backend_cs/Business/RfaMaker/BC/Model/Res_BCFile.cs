namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class Res_BCFile
{
    /// <summary>
    /// 状态
    /// </summary>
    public bool Status { get; set; }

    /// <summary>
    /// 信息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// 文件流
    /// </summary>
    public string FileBase64 { get; set; }

    /// <summary>
    /// 需要打开的页面(如支付页面)
    /// </summary>
    public string OpenUrl { get; set; }
}

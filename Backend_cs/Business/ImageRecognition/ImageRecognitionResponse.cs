using Newtonsoft.Json;

namespace Flow2Layout;


/// <summary>
/// 识图服务 完整响应模型
/// </summary>
public class ImageRecognitionResponse
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("StatusCode")]
    public int StatusCode { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("Message")]
    public string Message { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("Result")]
    public ImageRecognitionResult Result { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("IsError")]
    public bool IsError { get; set; }
}

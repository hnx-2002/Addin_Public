using Newtonsoft.Json;

namespace Flow2Layout;


/// <summary>
/// 设备识别结果
/// </summary>
public class DeviceDetection
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("class_name")]
    public string ClassName { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("class_id")]
    public int ClassId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("device_name")]
    public string DeviceName { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("bbox")]
    public BoundingBox BoundingBox { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("confidence")]
    public double Confidence { get; set; }
}


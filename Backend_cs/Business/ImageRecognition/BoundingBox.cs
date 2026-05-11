using Newtonsoft.Json;

namespace Flow2Layout;

/// <summary>
/// 坐标包围盒
/// </summary>
public class BoundingBox
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("x1")]
    public double X1 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("y1")]
    public double Y1 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("x2")]
    public double X2 { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("y2")]
    public double Y2 { get; set; }
}

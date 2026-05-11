using Newtonsoft.Json;
using System.Collections.Generic;

namespace Flow2Layout;


/// <summary>
/// 设备锚点信息
/// </summary>
public class FlowTaskAnchor
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("flow01_task_id")]
    public string Flow01TaskId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("equip_code")]
    public string EquipCode { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("equip_label")]
    public string EquipLabel { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("anchor_title")]
    public List<double> AnchorPosition { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("anchor_io")]
    public string AnchorIO { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("anchor_direction")]
    public string AnchorDirection { get; set; }
}


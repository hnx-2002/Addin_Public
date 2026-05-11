using Newtonsoft.Json;

namespace Flow2Layout;


/// <summary>
/// 设备连接关系
/// </summary>
public class FlowTaskRelation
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
    [JsonProperty("equip_from_code")]
    public string FromEquipCode { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("equip_to_code")]
    public string ToEquipCode { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("anchor_from_id")]
    public string FromAnchorId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("anchor_to_id")]
    public string ToAnchorId { get; set; }
}

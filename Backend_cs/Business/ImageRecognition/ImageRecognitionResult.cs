using Newtonsoft.Json;
using System.Collections.Generic;

namespace Flow2Layout;

/// <summary>
/// 识图服务 结果数据
/// </summary>
public class ImageRecognitionResult
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("filename")]
    public string Filename { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("image_size")]
    public List<int> ImageSize { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("flow_task_anchor")]
    public List<FlowTaskAnchor> FlowTaskAnchor { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("flow_task_relation")]
    public List<FlowTaskRelation> FlowTaskRelation { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("detections")]
    public List<DeviceDetection> Detections { get; set; }
}


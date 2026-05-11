using Newtonsoft.Json;
using T2ACore;
using TPModel;

namespace Flow2Layout;

/// <summary>
/// 转glb模型的入参
/// </summary>
public class Req_GlbModel
{
    /// <summary>
    /// 压缩数据
    /// </summary>
    public string Data { get; set; }

    /// <summary>
    /// 获取模型类
    /// </summary>
    /// <returns></returns>
    public RootModel GetModel()
    {
        return JsonConvert.DeserializeObject<RootModel>(Data.Decompress());
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipListBatchUploader;

internal static class Config
{
    /// <summary>
    /// 地址
    /// </summary>
    public static string BaseURL { get; set; } = "http://localhost:6140";

    /// <summary>
    /// 上传文件接口
    /// </summary>
    public static string UploadFileUrl => $"{BaseURL}/T2ACore/UploadFile/UploadFile";

    /// <summary>
    /// 上传大文件开始
    /// </summary>
    public static string UploadChunkStartUrl => $"{BaseURL}/T2ACore/UploadFile/UploadChunkDirectStart";

    /// <summary>
    /// 上传文件分块接口
    /// </summary>
    public static string UploadChunkUrl => $"{BaseURL}/T2ACore/UploadFile/UploadChunkDirect";

    /// <summary>
    /// 分块传输完成接口
    /// </summary>
    public static string UploadChunkEndUrl => $"{BaseURL}/T2ACore/UploadFile/UploadChunkDirectEnd";

    /// <summary>
    /// 分块大小（25M）
    /// </summary>
    public static int ChunkSize => 25 * 1024 * 1024;

    /// <summary>
    /// 添加数据接口
    /// </summary>
    public static string AddDataUrl => $"{BaseURL}/Flow2Layout/Equiplist01_task/AddTask";
}

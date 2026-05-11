using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EquipListBatchUploader;

internal class FunHttp
{
    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns></returns>
    public static TPResponse<Res_UploadFile> UploadFile(string filePath)
    {
        var client = new RestClient(new RestClientOptions(Config.UploadFileUrl)
        {
            ThrowOnAnyError = false,
        });

        var request = new RestRequest()
            .AddFile("files", filePath);
        request.Method = Method.Post;
        var response = client.ExecuteAsync<TPResponse<Res_UploadFile>>(request).GetAwaiter().GetResult();
        return response.Data;
    }

    /// <summary>
    /// 开始上传大文件分块
    /// </summary>
    /// <param name="chunkStart"></param>
    /// <returns></returns>
    public static TPResponse<string> UploadChunkStart(FileChunkStart chunkStart)
    {
        var client = new RestClient(new RestClientOptions(Config.UploadChunkStartUrl)
        {
            ThrowOnAnyError = false,
        });

        var request = new RestRequest()
            .AddHeader("Content-Type", "application/json")
            .AddJsonBody(chunkStart);
        request.Method = Method.Post;
        var response = client.ExecuteAsync<TPResponse<string>>(request).GetAwaiter().GetResult();
        return response.Data;

    }

    /// <summary>
    /// 上传文件分块
    /// </summary>
    /// <param name="chunk">文件分块</param>
    /// <returns></returns>
    public static TPResponse<bool> UploadChunk(FileChunk chunk)
    {
        var client = new RestClient(new RestClientOptions(Config.UploadChunkUrl)
        {
            ThrowOnAnyError = false,
        });

        var request = new RestRequest()
            .AddHeader("Content-Type", "application/json")
            .AddJsonBody(chunk);
        request.Method = Method.Post;
        var response = client.ExecuteAsync<TPResponse<bool>>(request).GetAwaiter().GetResult();
        return response.Data;
    }

    /// <summary>
    /// 分块传输完成
    /// </summary>
    /// <param name="chunkFinish">分块完成信息</param>
    /// <returns></returns>
    public static TPResponse<Res_UploadFile> UploadChunkEnd(FileChunkFinish chunkFinish)
    {
        var client = new RestClient(new RestClientOptions(Config.UploadChunkEndUrl)
        {
            ThrowOnAnyError = false,
        });

        var request = new RestRequest()
            .AddHeader("Content-Type", "application/json")
            .AddJsonBody(chunkFinish);
        request.Method = Method.Post;
        var response = client.ExecuteAsync<TPResponse<Res_UploadFile>>(request).GetAwaiter().GetResult();
        return response.Data;
    }

    public static string AddData(Equiplist01_task data)
    {
        var client = new RestClient(new RestClientOptions(Config.AddDataUrl)
        {
            ThrowOnAnyError = false,
            Timeout = Timeout.InfiniteTimeSpan
        });

        var request = new RestRequest()
            .AddHeader("Content-Type", "application/json")
            .AddJsonBody(data);
        request.Method = Method.Post;
        var response = client.ExecuteAsync<TPResponse<Res_2Para>>(request).GetAwaiter().GetResult();
        return response.Content;
    }
}

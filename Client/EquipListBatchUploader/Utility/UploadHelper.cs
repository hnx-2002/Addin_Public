using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipListBatchUploader;

internal static class UploadHelper
{
    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>上传结果</returns>
    public static Res_UploadFile UploadFile(string filePath)
    {
        try
        {
            FileInfo fileInfo = new FileInfo(filePath);
            long fileSize = fileInfo.Length;

            Console.WriteLine($"开始上传文件: {filePath}");
            Console.WriteLine($"文件大小: {fileSize} 字节");

            // 检查文件大小，超过25M使用分块上传
            if (fileSize > Config.ChunkSize)
            {
                return UploadFileByChunk(filePath);
            }
            else
            {
                return UploadFileDirectly(filePath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"上传文件时出错: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 直接上传文件（适用于小于25M的文件）
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>上传结果</returns>
    private static Res_UploadFile UploadFileDirectly(string filePath)
    {
        try
        {
            var response = FunHttp.UploadFile(filePath);

            if (response != null &&
                response.Result != null)
            {
                Console.WriteLine($"文件上传成功: {response.Result.Msg}");
                return response.Result;
            }
            else
            {
                Console.WriteLine($"文件上传失败: {response?.Message}");
                return response.Result;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"直接上传文件时出错: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 分块上传文件（适用于大于25M的文件）
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>上传结果</returns>
    private static Res_UploadFile UploadFileByChunk(string filePath)
    {
        try
        {
            // 生成任务ID
            Guid taskId = Guid.NewGuid();

            // 文件名
            var fileName = Path.GetFileName(filePath);

            var chunkStart = FileChunkStart.Cast(taskId, fileName);

            //开始传分块,向后端及OSS申请uploadId
            var uploadId = FunHttp.UploadChunkStart(chunkStart).Result;

            // 分割文件为块
            var chunks = FileHelper.SplitFileIntoChunks(filePath, Config.ChunkSize);
            if (chunks.Count == 0)
            {
                Console.WriteLine("文件分割失败");
                return null;
            }

            Console.WriteLine($"文件分割完成，共 {chunks.Count} 个块");

            //string fileHash = string.Empty;
            List<Task<TPResponse<bool>>> uploadTasks = new List<Task<TPResponse<bool>>>();

            // 上传每个块
            for (int i = 0; i < chunks.Count; i++)
            {
                var chunk = chunks[i];
                //fileHash += HashHelper.CalculateHash(chunk);

                var fileChunk = new FileChunk
                {
                    UploadId = uploadId,
                    TaskId = taskId,
                    Sort = i + 1,
                    Total = chunks.Count,
                    FileChunkContent = chunk,
                    FileName = fileName
                };

                // 异步上传分块
                var uploadTask = Task.Run(() => FunHttp.UploadChunk(fileChunk));
                uploadTasks.Add(uploadTask);
            }

            // 等待所有分块上传完成
            Task.WhenAll(uploadTasks).Wait();

            // 检查所有分块是否上传成功
            foreach (var task in uploadTasks)
            {
                var response = task.Result;
                if (response == null ||
                    !response.Result)
                {
                    Console.WriteLine("分块上传失败");
                    return null;
                }
            }

            // 分块上传完成，调用结束接口
            FileInfo fileInfo = new FileInfo(filePath);
            var chunkFinish = new FileChunkFinish
            {
                UploadId = uploadId,
                TaskId = taskId,
                Total = chunks.Count,
                FileName = fileInfo.Name,
                //HashCode = fileHash
            };

            var finishResponse = FunHttp.UploadChunkEnd(chunkFinish);
            if (finishResponse != null &&
                finishResponse.Result != null)
            {
                Console.WriteLine($"文件分块上传成功: {finishResponse.Result.Msg}");
            }
            else
            {
                Console.WriteLine($"文件分块上传失败: {finishResponse?.Message}");
            }
            return finishResponse.Result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"分块上传文件时出错: {ex.Message}");
            return null;
        }
    }

}

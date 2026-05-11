using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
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

                //Console.WriteLine($"开始上传文件: {filePath}");
                //Console.WriteLine($"文件大小: {fileSize} 字节");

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
                var response = FunHttp.UploadFile(Config.APIUrl, filePath);
                return response;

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
                var (status, uploadId) = FunHttp.UploadChunkStart(Config.APIUrl, chunkStart);

                if (!status)
                {
                    return Res_UploadFile.Error("开启分块上传错误");
                }

                // 分割文件为块
                var chunks = SplitFileIntoChunks(filePath, Config.ChunkSize);
                if (chunks.Count == 0)
                {
                    Console.WriteLine("文件分割失败");
                    return null;
                }

                Console.WriteLine($"文件分割完成，共 {chunks.Count} 个块");

                //string fileHash = string.Empty;
                List<Task<(bool, string)>> uploadTasks = new List<Task<(bool, string)>>();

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
                    var uploadTask = Task.Run(() => FunHttp.UploadChunk(Config.APIUrl, fileChunk));
                    uploadTasks.Add(uploadTask);
                }

                // 等待所有分块上传完成
                Task.WhenAll(uploadTasks).Wait();

                // 检查所有分块是否上传成功
                foreach (var task in uploadTasks)
                {
                    var (sta, msg) = task.Result;
                    if (!sta)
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

                var finishResponse = FunHttp.UploadChunkEnd(Config.APIUrl, chunkFinish);
                if (finishResponse != null &&
                    finishResponse.Status)
                {
                    Console.WriteLine($"文件分块上传成功: {finishResponse.Msg}");
                }
                else
                {
                    Console.WriteLine($"文件分块上传失败: {finishResponse?.Msg}");
                }
                return finishResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"分块上传文件时出错: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// 将文件分割成指定大小的Base64块
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="chunkSize">块大小</param>
        /// <returns>Base64块列表</returns>
        public static List<string> SplitFileIntoChunks(string filePath, int chunkSize)
        {
            var chunks = new List<string>();

            try
            {
                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[chunkSize];
                    int bytesRead;

                    while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        byte[] chunkBytes = new byte[bytesRead];
                        Array.Copy(buffer, 0, chunkBytes, 0, bytesRead);
                        chunks.Add(Convert.ToBase64String(chunkBytes));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"分割文件时出错: {ex.Message}");
            }

            return chunks;
        }
    }

}

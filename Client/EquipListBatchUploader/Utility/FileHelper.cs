using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipListBatchUploader;

internal class FileHelper
{
    /// <summary>
    /// 递归获取指定路径下的所有文件
    /// </summary>
    /// <param name="path">目录路径</param>
    /// <returns>文件路径列表</returns>
    public static List<string> GetAllFiles(string path)
    {
        var files = new List<string>();

        try
        {
            // 检查路径是否存在
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"路径不存在: {path}");
                return files;
            }

            // 获取当前目录下的所有文件
            files.AddRange(Directory.GetFiles(path));

            // 递归获取子目录下的文件
            foreach (var directory in Directory.GetDirectories(path))
            {
                files.AddRange(GetAllFiles(directory));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取文件时出错: {ex.Message}");
        }

        return files;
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

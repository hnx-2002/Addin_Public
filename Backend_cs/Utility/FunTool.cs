using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Flow2Layout;

/// <summary>
/// 工具
/// </summary>
public class FunTool
{ 
    /// <summary>
    /// 将多个 MemoryStream 打包成一个 ZIP 文件的 MemoryStream
    /// </summary>
    /// <param name="files">文件名与 MemoryStream 的映射，key 为 ZIP 内的文件名（可含子目录路径）</param>
    /// <returns>包含 ZIP 数据的 MemoryStream，Position 重置为 0</returns>
    public static MemoryStream CreateZipFromMemoryStreams(Dictionary<string, MemoryStream> files)
    {
        if (files == null || files.Count == 0)
            throw new ArgumentException("文件列表不能为空", nameof(files));

        var zipStream = new MemoryStream();

        // leaveOpen: true 确保 archive.Dispose() 时不关闭底层 zipStream
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var entry in files)
            {
                string fileName = entry.Key;
                MemoryStream fileStream = entry.Value;

                if (fileStream == null)
                    continue;

                // 记录原始位置，读取后恢复，避免影响调用方
                long originalPosition = fileStream.Position;

                try
                {
                    fileStream.Position = 0;

                    var zipEntry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
                    using (var entryStream = zipEntry.Open())
                    {
                        fileStream.CopyTo(entryStream);
                    }
                }
                finally
                {
                    fileStream.Position = originalPosition;
                }
            }
        }

        zipStream.Position = 0;
        return zipStream;
    }
}

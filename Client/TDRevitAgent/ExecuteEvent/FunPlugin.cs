using System;
using System.IO;
using System.IO.Compression;

namespace TDRevitAgent
{
    internal class FunPlugin
    {
        public static (bool, string) DownloadAllPlugins()
        {
            try
            {
                if (!Directory.Exists(ConstParas.TempDownloadDirectory))
                {
                    Directory.CreateDirectory(ConstParas.TempDownloadDirectory);
                }

                var (dlStatus, dlMsg, dlZipBytes) = FunHttp.DownloadDlls();
                if (!dlStatus)
                {
                    return (dlStatus, dlMsg);
                }

                var (exStatus, exMsg) = ExtractZip(
                    new MemoryStream(dlZipBytes),
                    ConstParas.TempDownloadDirectory);

                return (exStatus, exMsg);

            }
            catch (Exception ex)
            {
                //MessageBox.Show("下载依赖报错", ex.ToString());
                return (false, ex.ToString());
            }
        }
        /// <summary>
        /// 将 ZIP 包的 MemoryStream 解压到目标路径
        /// </summary>
        /// <param name="zipStream">ZIP 包的 MemoryStream</param>
        /// <param name="destinationPath">目标解压路径</param>
        /// <returns>Item1=true 成功/Item2=OK；Item1=false 失败/Item2=原因</returns>
        public static Tuple<bool, string> ExtractZip(MemoryStream zipStream, string destinationPath)
        {
            if (zipStream == null)
                return Tuple.Create(false, "输入的 MemoryStream 为 null");

            if (zipStream.Length == 0)
                return Tuple.Create(false, "输入的 MemoryStream 为空");

            if (string.IsNullOrWhiteSpace(destinationPath))
                return Tuple.Create(false, "目标路径为空或仅包含空白字符");

            try
            {
                if (!Directory.Exists(destinationPath))
                    Directory.CreateDirectory(destinationPath);
            }
            catch (Exception ex)
            {
                return Tuple.Create(false, $"创建目标目录失败: {ex.Message}");
            }

            try
            {
                if (zipStream.CanSeek)
                    zipStream.Position = 0;

                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true))
                {
                    foreach (var entry in archive.Entries)
                    {
                        // 处理目录条目
                        if (string.IsNullOrEmpty(entry.Name) && entry.FullName.EndsWith("/"))
                        {
                            var dirPath = Path.Combine(destinationPath, entry.FullName.TrimEnd('/', '\\'));
                            if (!Directory.Exists(dirPath))
                                Directory.CreateDirectory(dirPath);
                            continue;
                        }

                        // ZipSlip 防护
                        var destinationFilePath = Path.GetFullPath(Path.Combine(destinationPath, entry.FullName));
                        var destinationDir = Path.GetFullPath(destinationPath);
                        if (!destinationFilePath.StartsWith(destinationDir, StringComparison.Ordinal))
                            return Tuple.Create(false, $"检测到非法路径遍历: {entry.FullName}");

                        var entryDir = Path.GetDirectoryName(destinationFilePath);
                        if (!string.IsNullOrEmpty(entryDir) && !Directory.Exists(entryDir))
                            Directory.CreateDirectory(entryDir);

                        entry.ExtractToFile(destinationFilePath, overwrite: true);
                    }
                }

                return Tuple.Create(true, "OK");
            }
            catch (InvalidDataException)
            {
                return Tuple.Create(false, "ZIP 文件格式无效或已损坏");
            }
            catch (IOException ex)
            {
                return Tuple.Create(false, $"IO 错误: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Tuple.Create(false, $"权限不足: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Tuple.Create(false, $"解压失败: {ex.Message}");
            }
        }
    }
}

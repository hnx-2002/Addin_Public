using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    public static class FunCompression
    {
        /// <summary>
        /// 压缩字符串
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string Compress(this string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] result = Compress(inputBytes);
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 解压缩字符串
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string Decompress(this string input)
        {
            byte[] inputBytes = Convert.FromBase64String(input);
            byte[] depressBytes = Decompress(inputBytes);
            return Encoding.UTF8.GetString(depressBytes);
        }

        /// <summary>
        /// 压缩字节数组
        /// </summary>
        /// <param name="inputBytes"></param>
        public static byte[] Compress(this byte[] inputBytes)
        {
            using (MemoryStream outStream = new MemoryStream())
            {
                using (GZipStream zipStream = new GZipStream(outStream, CompressionMode.Compress, true))
                {
                    zipStream.Write(inputBytes, 0, inputBytes.Length);
                    zipStream.Close(); //很重要，必须关闭，否则无法正确解压
                    return outStream.ToArray();
                }
            }
        }

        /// <summary>
        /// 解压缩字节数组
        /// </summary>
        /// <param name="inputBytes"></param>
        public static byte[] Decompress(this byte[] inputBytes)
        {
            using (MemoryStream inputStream = new MemoryStream(inputBytes))
            {
                using (MemoryStream outStream = new MemoryStream())
                {
                    using (GZipStream zipStream = new GZipStream(inputStream, CompressionMode.Decompress))
                    {
                        zipStream.CopyTo(outStream);
                        zipStream.Close();
                        return outStream.ToArray();
                    }
                }
            }
        }

        ///// <summary>
        ///// 将指定文件夹打包成ZIP文件
        ///// </summary>
        ///// <param name="sourceFolderPath">源文件夹路径，例如：F:\desktop\download</param>
        ///// <returns>生成的ZIP文件完整路径</returns>
        //public static string CreateZipFromFolder(string sourceFolderPath)
        //{
        //    // 检查源文件夹是否存在
        //    if (!Directory.Exists(sourceFolderPath))
        //    {
        //        throw new DirectoryNotFoundException($"源文件夹不存在: {sourceFolderPath}");
        //    }

        //    // 生成ZIP文件路径（与源文件夹同级目录）
        //    string zipFilePath = $"{sourceFolderPath}.zip";

        //    // 如果ZIP文件已存在，先删除
        //    if (File.Exists(zipFilePath))
        //    {
        //        File.Delete(zipFilePath);
        //    }

        //    // 创建ZIP压缩文件
        //    ZipFile.CreateFromDirectory(
        //        sourceDirectoryName: sourceFolderPath,
        //        destinationArchiveFileName: zipFilePath,
        //        compressionLevel: CompressionLevel.Optimal,  // 最佳压缩级别
        //        includeBaseDirectory: false                   // 包含根文件夹本身
        //    );

        //    return zipFilePath;
        //}


    }
}

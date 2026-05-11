using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EquipListBatchUploader;

internal class Program
{
    static void Main(string[] args)
    {
        var logFile = "F:\\desktop\\test\\batch.log";
        var doneFile = "F:\\desktop\\test\\done.txt";

        var doneFiles = File.ReadAllLines(doneFile)
            .ToList().FindAll(x => !string.IsNullOrEmpty(x));

        var dir = "F:\\新建文件夹";
        if (!Directory.Exists(dir))
        {
            Console.WriteLine("文件夹不存在");
            return;
        }

        Console.WriteLine($"指定的路径: {dir}");

        var allFiles = FileHelper.GetAllFiles(dir).FindAll(x =>
            x.Contains("ELT") ||
            x.Contains("SBB"));


        Console.WriteLine("共找到满足条件的文件: " + allFiles.Count);

        foreach (var filePath in allFiles)
        {
            if (doneFiles.Contains(filePath))
            {
                continue;
            }


            if (filePath.ToLower().EndsWith("rar") ||
                filePath.ToLower().EndsWith("zip"))
            {
                File.AppendAllText(logFile, filePath);
            }
            else
            {
                if (filePath.ToLower().EndsWith("dwg"))
                {
                    continue;
                }


                Res_UploadFile resUpload = UploadHelper.UploadFile(filePath);
                if (resUpload.Status)
                {
                    var data = Equiplist01_task.Cast(filePath, resUpload.FilePath);

                    var resString = FunHttp.AddData(data);

                    File.AppendAllText(logFile, filePath + " " + resString + "\r\n");
                    File.AppendAllLines(doneFile, new List<string> { filePath });

                }

            }

        }


    }
}

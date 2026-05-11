using Autodesk.Revit.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;

namespace Flow2LayoutAdminClient
{
    internal class FunExport
    {
        /// <summary>
        /// 操作单个族
        /// </summary>
        /// <param name="isFromHistory"></param>
        /// <param name="doc"></param>
        /// <param name="equipIns"></param>
        public static void ExecuteSingleRfa(bool isFromHistory,
            Document doc, FamilyInstance equipIns)
        {
            if (!equipIns.Symbol.Family.Name.StartsWith("工艺_"))
            {
                ConstParas.TextBoxLog.Text += "非工艺构件：" +
                    equipIns.Symbol.Family.Name;
                return;
            }

            var paraMark = equipIns.LookupParameter("标记")?.AsString();
            if (isFromHistory) //历史库，需要排除一些典型设备
            {
                string paraMark1 = string.IsNullOrEmpty(paraMark)
                    ? string.Empty
                    : Regex.Match(paraMark, @"[A-Z]+").Value;

                if ((!ConstParas.ExcludePatternCodes.Contains(paraMark1)))
                {
                    RealExecute(doc, equipIns, paraMark, 11);
                }
                else
                {
                    ConstParas.TextBoxLog.Text += "\r\n" + "历史族排除：" +
                        equipIns.Symbol.Family.Name + "(" + paraMark + ")";
                }
            }
            else
            {
                RealExecute(doc, equipIns, paraMark, 10);
            }

        }

        private static void RealExecute(Document doc, FamilyInstance equipIns,
            string paraMark, int isFromHistory)
        {
            ConstParas.TextBoxLog.Text += "正在处理：" +
                equipIns.Symbol.Family.Name + "(" + paraMark + ")";

            var (exportStatus, exportDir) = GetEquipInfo(doc, equipIns, isFromHistory);
            if (exportStatus)
            {
                // var zipPath = FunCompression.CreateZipFromFolder(exportDir);
                ConstParas.TextBoxLog.Text += "\r\n" + equipIns.Name +
                    "(" + paraMark + ")" + "输出完成：" + exportDir;
            }
            else
            {
                ConstParas.TextBoxLog.Text += "\r\n" + exportDir;
            }
        }

        /// <summary>
        /// 获取单个设备信息（族文件、轻量化文件、族信息、参数、锚点）
        /// </summary>
        public static (bool, string) GetEquipInfo(Document doc,
            FamilyInstance fi, int isFromHistory)
        {
            try  // 必须加 try，否则报错直接崩插件
            {
                // 1. 获取项目、子项代号
                var projectCodeTest = OptParas.GetProjectWorkshop(
                    doc, out string projectCode, out string workshopCode);

                if (!projectCodeTest)
                {
                    return (false, "获取项目号/子项号失败");
                }

                //构造输出路径
                var dir = Path.Combine(Path.GetTempPath(),
                    DateTime.Now.ToString("yyyyMMddHHmmssfff"));

                // 1. 导出 RFA 源文件
                var (saveStatus, saveMsg, rfaBytes) = OptRfaFile.ExtractFamilyBytes(doc, fi);
                if (!saveStatus)
                {
                    return (false, "导出族文件错误:" + saveMsg);
                }

                Directory.CreateDirectory(dir);

                // 2. 生成 RFA 实体
                Model01_rfa rfa = Model01_rfa.NewInRvt(fi,
                    projectCode, workshopCode,
                    rfaBytes.Length, isFromHistory);

                File.WriteAllBytes(Path.Combine(dir, rfa.File_name + ".rfa"), rfaBytes);

                // 3. 读取参数
                var (paraStatus, paraMsg, paras) = FunPara.GetParas(fi, rfa.Id);

                // 4. 读取锚点
                List<Model02_anchor> anchors = FunAnchor.GetAnchors(doc, fi, rfa.Id);

                // 5. 导出 GLB
                var (glbStatus, glbMsg, glbBytes) = FunGLB.GetGLB(doc, fi);
                if (glbStatus)
                {
                    File.WriteAllBytes(Path.Combine(dir, rfa.File_name + ".glb"), glbBytes);
                }

                if (paraStatus)
                {
                    File.WriteAllText(
                        Path.Combine(dir, rfa.File_name + "_参数信息.json"),
                        JsonConvert.SerializeObject(paras, Formatting.Indented));
                }

                // 写入锚点、族信息 JSON
                File.WriteAllText(Path.Combine(dir, rfa.File_name + "_锚点信息.json"),
                    JsonConvert.SerializeObject(anchors, Formatting.Indented));

                File.WriteAllText(Path.Combine(dir, rfa.File_name + "_族信息.json"),
                    JsonConvert.SerializeObject(rfa, Formatting.Indented));

                string zipPath = DoZipDir(dir);

                return UploadZip(zipPath);
            }
            catch (Exception ex)
            {
                // 异常捕获
                return (false, $"导出/上传失败：{ex.Message}\r\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 打包 ZIP 
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        private static string DoZipDir(string dir)
        {
            var zipPath = Path.Combine(dir, "equip_data.zip");

            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                var rfaFiles = Directory.GetFiles(dir, "*.rfa");
                var glbFiles = Directory.GetFiles(dir, "*.glb");
                var paraJson = Directory.GetFiles(dir, "*_参数信息.json");
                var anchorJson = Directory.GetFiles(dir, "*_锚点信息.json");
                var rfaJson = Directory.GetFiles(dir, "*_族信息.json");

                var allFiles = rfaFiles.Concat(glbFiles)
                                       .Concat(paraJson)
                                       .Concat(anchorJson)
                                       .Concat(rfaJson);

                foreach (var file in allFiles)
                {
                    zip.CreateEntryFromFile(file, Path.GetFileName(file));
                }
            }

            return zipPath;
        }

        /// <summary>
        /// 上传zip到后端
        /// </summary>
        /// <param name="zipPath"></param>
        /// <returns></returns>
        private static (bool, string) UploadZip(string zipPath)
        {
            if (!File.Exists(zipPath))
            {
                return (false, "文件不存在：" + zipPath);
            }
            Res_UploadFile resUpload = UploadHelper.UploadFile(zipPath);
            if (resUpload.Status)
            {
                var res = FunHttp_RfaExtractor.UploadEquipInfoForm(resUpload.FilePath);
                return res;
            }
            else
            {
                return (false, "上传失败：" + resUpload.Msg);
            }
        }


    }
}

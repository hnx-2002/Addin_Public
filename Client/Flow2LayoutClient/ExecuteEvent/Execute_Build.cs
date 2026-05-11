using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutClient
{
    public class Execute_Build : IExternalEventHandler
    {
        public string GetName()
        {
            return "Execute_Build";
        }
        public void Execute(UIApplication app)
        {
            FunRichTextBox.AppendLog("程序启动", default); 
            FunRichTextBox.AppendLog("正在检索任务目录", default);
            bool flowControl_projectInfo = GetProjectInfo();
            if (!flowControl_projectInfo)
            {
                return;
            }

            FunRichTextBox.AppendLog("正在创建项目文件", default); 
            var (flowControl_doc, workDoc) = MakeWorkDocument(app);
            if (!flowControl_doc)
            {
                return;
            }

            FunRichTextBox.AppendLog("正在设置项目信息", default);
            //TODO，设置项目号子项号

        }

        private static (bool, Document) MakeWorkDocument(UIApplication app)
        {
            try
            {
                var outputPath = Path.Combine(ConstParas.WorkSpace, "output");

                var bytes_RevitTemplate = FunCommon.GetResource("TCDRI-PROJECT-2019.4.2.rte");
                var path_template = Path.Combine(Path.GetTempPath(), "TCDRI-PROJECT-2019.4.2.rte");
                File.WriteAllBytes(path_template, bytes_RevitTemplate);

                var workDoc = app.Application.NewProjectDocument(path_template);
                return (true, workDoc);
            }
            catch (Exception ex)
            {
                BadLog("创建项目文件失败:" + ex.ToString());
                return (false, null);
            }


        }

        /// <summary>
        /// 获取项目信息
        /// </summary>
        /// <returns></returns>
        private static bool GetProjectInfo()
        {
            var path_projectInfo = Path.Combine(ConstParas.WorkSpace, "projectInfo.json");
            if (!File.Exists(path_projectInfo))
            {
                BadLog("未找到项目信息");
                return false;
            }

            var content_projectInfo = File.ReadAllText(path_projectInfo);

            try
            {
                var jo_projectInfo = (JObject)JsonConvert.DeserializeObject(content_projectInfo);
                ConstParas.ProjectCode = jo_projectInfo["projectCode"].ToString();
                ConstParas.WorkshopCode = jo_projectInfo["workshopCode"].ToString();
            }
            catch (Exception ex)
            {
                BadLog("项目信息解析失败:" + ex.ToString());
                return false;
            }

            return true;
        }

        private static void BadLog(string error)
        {
            FunRichTextBox.AppendLog(error, System.Drawing.Color.Red);
            ConstParas.TotalStatus = 10;
            ConstParas.ButtonStart.Enabled = true;
            ConstParas.ButtonStop.Enabled = false;
        }
    }
}

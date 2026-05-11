using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 程序入口
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class Main_RfaExtractor : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData,
            ref string message, ElementSet elements)
        {

#if DEBUG
#else
        var (apiUrl, webUrl) = FunCommon.ReadConfig();
        Config.APIUrl = apiUrl;
        Config.WebUrl = webUrl;
#endif

            UIApplication app = commandData.Application;
            UIDocument uidoc = app.ActiveUIDocument;

            try
            {
                ConstParas.InitDocument = uidoc.Document;
            }
            catch (Exception)
            {
                Autodesk.Revit.UI.TaskDialog.Show(
                    "注意", "使用本插件前请打开一个Revit文件！");
                return Result.Cancelled;
            }

#if DEBUG
#else
            var (auth, msg) = FunHttp.FormAuth(""); //补充按钮信息 
            if (!auth)
            {
                MessageBox.Show(msg);
                return Result.Cancelled;
            }
#endif
            var frm = new Form_RfaExtractor();
            frm.Show();

            return Result.Succeeded;
        }
    }
}

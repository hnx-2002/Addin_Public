using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutClient
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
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

#if DEBUG
#else
            var auth = FunHttp.FormAuth(); //补充按钮信息 
            if (!auth)
            {
                MessageBox.Show("鉴权失败");
                return Result.Cancelled;
            }
#endif
            var frm = new FormMain();
            frm.Show();


            return Result.Succeeded;
        }
    }
}

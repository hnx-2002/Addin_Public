using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDRevitEye
{
    [Transaction(TransactionMode.Manual)]
    public class EyeTest : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData,
            ref string message, ElementSet elements)
        { 
            var test = new TestForm(commandData);
            test.Show();
             
            return Result.Succeeded;
        }
    }
}

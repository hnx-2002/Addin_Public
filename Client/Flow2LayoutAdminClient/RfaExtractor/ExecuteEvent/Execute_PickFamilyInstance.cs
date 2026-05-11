using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    internal class Execute_PickFamilyInstance : IExternalEventHandler
    {
        public string GetName()
        {
            return "Execute_PickFamilyInstance";
        }
        public void Execute(UIApplication app)
        {
            UIDocument uidoc = app.ActiveUIDocument;
            Document doc = uidoc.Document;
            try
            {
                Reference pickedRef = app.ActiveUIDocument.Selection.PickObject(
                    Autodesk.Revit.UI.Selection.ObjectType.Element,
                    "请选择一个族实例构件"
                );

                FamilyInstance ins = doc.GetElement(pickedRef) as FamilyInstance;

                FunExport.ExecuteSingleRfa(false, doc, ins);

            }
            catch (Exception ex)
            {
                if (ex is Autodesk.Revit.Exceptions.OperationCanceledException)
                {
                    return;
                }
                else
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

    }

}

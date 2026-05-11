using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI.Selection;

namespace Flow2LayoutAdminClient
{
    internal class OptSelection
    {
        /// <summary>
        /// 交互式选择族实例
        /// </summary>
        /// <param name="uidoc">当前UI文档</param>
        /// <returns>选中的族实例，用户取消时返回null</returns>
        public static FamilyInstance PickFamilyInstance(UIDocument uidoc)
        {
            if (uidoc == null)
            {
                return null;
            }

            Document doc = uidoc.Document;

            try
            {
                Reference pickedRef = uidoc.Selection.PickObject(
                    ObjectType.Element,
                    "请选择一个族实例构件"
                );

                Element element = doc.GetElement(pickedRef);
                return element as FamilyInstance;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }
    }
}
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Windows.Forms;
using View = Autodesk.Revit.DB.View;

namespace TDRevitHand
{
    public static class Hand18_AnnotationTagOperation
    {
        [HandMethod("create_text_note", "创建文本注释")]
        public static string CreateTextNote(Document doc, double x, double y, double z, string text, string typeId, string viewId)
        {
            int viewIdInt = int.Parse(viewId);
            int typeIdInt = int.Parse(typeId);

            var result = TransactionHelper.Execute(doc, "创建文本注释", () => {
                // 获取视图
                Autodesk.Revit.DB.View view = doc.GetElement(new ElementId(viewIdInt)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 获取文本类型
                TextNoteType textType = doc.GetElement(new ElementId(typeIdInt)) as TextNoteType;
                if (textType == null)
                {
                    // 使用默认文本类型
                    textType = new FilteredElementCollector(doc).OfClass(typeof(TextNoteType)).FirstElement() as TextNoteType;
                    if (textType == null)
                    {
                        return null;
                    }
                }
                
                // 创建点
                XYZ location = new XYZ(x, y, z);
                
                // 创建文本注释
                TextNote textNote = TextNote.Create(doc, view.Id, location, text, textType.Id);
                
                return textNote.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("create_marker", "创建标记")]
        public static string CreateMarker(Document doc, double x, double y, double z, string typeId, string viewId)
        {
            int viewIdInt = int.Parse(viewId);
            int typeIdInt = int.Parse(typeId);
            var result = TransactionHelper.Execute(doc, "创建标记", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewIdInt)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 获取标记类型
                FamilySymbol markerType = doc.GetElement(new ElementId(typeIdInt)) as FamilySymbol;
                if (markerType == null)
                {
                    return null;
                }
                
                // 激活标记类型
                if (!markerType.IsActive)
                {
                    markerType.Activate();
                }
                
                // 创建点
                XYZ location = new XYZ(x, y, z);
                
                // 创建标记
                FamilyInstance marker = doc.Create.NewFamilyInstance(location, markerType, view);
                
                return marker.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("create_symbolic_representation", "创建符号表示")]
        public static string CreateSymbolicRepresentation(Document doc, double x, double y, double z, string symbolId, string viewId)
        {
            int viewIdInt = int.Parse(viewId);
            int symbolIdInt = int.Parse(symbolId);
            var result = TransactionHelper.Execute(doc, "创建符号表示", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewIdInt)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 获取符号
                FamilySymbol symbol = doc.GetElement(new ElementId(symbolIdInt)) as FamilySymbol;
                if (symbol == null)
                {
                    return null;
                }
                
                // 激活符号
                if (!symbol.IsActive)
                {
                    symbol.Activate();
                }
                
                // 创建点
                XYZ location = new XYZ(x, y, z);
                
                // 创建符号表示
                FamilyInstance symbolicRep = doc.Create.NewFamilyInstance(location, symbol, view);
                
                return symbolicRep.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_text_note", "修改文本注释")]
        public static bool ModifyTextNote(Document doc, string textNoteId, string newText)
        {
            int textNoteIdInt = int.Parse(textNoteId);
            var result = TransactionHelper.Execute(doc, "修改文本注释", () => {
                // 获取文本注释
                TextNote textNote = doc.GetElement(new ElementId(textNoteIdInt)) as TextNote;
                if (textNote == null)
                {
                    return false;
                }
                
                // 修改文本注释
                textNote.Text = newText;
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_annotation", "删除注释")]
        public static bool DeleteAnnotation(Document doc, string annotationId)
        {
            int annotationIdInt = int.Parse(annotationId);
            var result = TransactionHelper.Execute(doc, "删除注释", () => {
                // 删除注释
                bool success = doc.Delete(new ElementId(annotationIdInt)).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_tag", "删除标记")]
        public static bool DeleteTag(Document doc, string tagId)
        {
            int tagIdInt = int.Parse(tagId);
            var result = TransactionHelper.Execute(doc, "删除标记", () => {
                // 删除标记
                bool success = doc.Delete(new ElementId(tagIdInt)).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_keynote", "创建 keynote")]
        public static string CreateKeynote(Document doc, string elementId, string keynoteText, string viewId)
        {
            int viewIdInt = int.Parse(viewId);
            int elementIdInt = int.Parse(elementId);
            var result = TransactionHelper.Execute(doc, "创建 keynote", () => {
                // 获取元素和视图
                Element element = doc.GetElement(new ElementId(elementIdInt));
                View view = doc.GetElement(new ElementId(viewIdInt)) as View;
                
                if (element == null || view == null)
                {
                    return null;
                }
                
                // 创建 keynote
                // 注意：实际项目中需要使用KeynoteUtils
                // 这里简化处理
                
                // 为元素设置 keynote 参数
                Parameter keynoteParam = element.get_Parameter(BuiltInParameter.KEYNOTE_PARAM);
                if (keynoteParam != null && keynoteParam.IsReadOnly)
                {
                    keynoteParam.Set(keynoteText);
                }
                
                return element.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }
    }
}
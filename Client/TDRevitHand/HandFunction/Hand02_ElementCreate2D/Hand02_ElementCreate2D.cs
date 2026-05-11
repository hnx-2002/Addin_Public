using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Electrical;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.DB.Structure;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;
using System;

namespace TDRevitHand
{
    public static class Hand02_ElementCreate2D
    {

        [HandMethod("CreateAnnotation", "创建注释",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " text(注释文本)," +
            " typeId(文本类型ID)," +
            " viewId(视图ID)；" +
            "用途：创建文本注释元素")]
        public static string CreateAnnotation(Document doc,
            double x, double y, double z,
            string text, int typeId, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建注释", () =>
            {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId)) as View;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建文本注释
                TextNote textNote = TextNote.Create(doc, view.Id,
                    location, text, new ElementId(typeId));

                return textNote.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateDimension", "创建尺寸标注",
            "参数：doc(文档)," +
            " elementIds(元素ID集合)," +
            " x,y,z(位置坐标)," +
            " viewId(视图ID)；" +
            "用途：创建尺寸标注元素")]
        public static string CreateDimension(Document doc, List<int> elementIds,
            double x, double y, double z, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建尺寸标注", () =>
            {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId)) as View;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                var refArr = new ReferenceArray();

                // 创建参考
                //List<Reference> references = new List<Reference>();
                foreach (int elementId in elementIds)
                {
                    Element element = doc.GetElement(new ElementId(elementId));
                    if (element != null)
                    {
                        refArr.Append(new Reference(element));
                    }
                }

                var line = Line.CreateBound(location, location + new XYZ(1, 0, 0));

                // 创建尺寸标注
                Dimension dimension = doc.Create.NewDimension(view, line, refArr);

                return dimension.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateTag", "创建标记",
            "参数：doc(文档)," +
            " x,y,z(位置坐标)," +
            " elementId(元素ID)," +
            " typeId(标记类型ID)," +
            " viewId(视图ID)；" +
            "用途：为指定元素创建标记")]
        public static string CreateTag(Document doc,
            double x, double y, double z,
            int elementId, int typeId, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建标记", () =>
            {
                // 获取元素、标记类型和视图
                Element element = doc.GetElement(new ElementId(elementId));
                Reference refElem = new Reference(element);
                FamilySymbol tagType = doc.GetElement(new ElementId(typeId)) as FamilySymbol;
                View view = doc.GetElement(new ElementId(viewId)) as View;

                // 创建点
                XYZ location = new XYZ(x, y, z);

                // 创建标记
                IndependentTag tag = IndependentTag.Create(
                    doc, view.Id, refElem, false,
                    TagMode.TM_ADDBY_CATEGORY,
                    TagOrientation.Horizontal, location);

                return tag.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("CreateArea", "创建面积",
            "参数：doc(文档)," +
            " boundaryLines(边界线坐标集合)," +
            " levelId(标高ID)；" +
            "用途：创建面积元素")]
        public static string CreateArea(Document doc,
    List<List<double>> boundaryLines, int levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建面积", () =>
            {
                // 1. 获取标高
                Level level = doc.GetElement(new ElementId(levelId)) as Level;
                if (level == null)
                    throw new Exception("标高不存在");

                // 2. 获取该标高对应的面积平面视图（ViewPlan）
                ViewPlan areaView = new FilteredElementCollector(doc)
                    .OfClass(typeof(ViewPlan))
                    .Cast<ViewPlan>()
                    .Where(v => v.ViewType == ViewType.AreaPlan && v.GenLevel.Id == level.Id)
                    .FirstOrDefault();

                if (areaView == null)
                    throw new Exception($"标高 {level.Name} 下未找到面积平面视图，请先创建");

                // 3. 简化处理：用UV(0,0)作为占位点（实际项目需用边界线计算封闭区域内的点）
                UV insertPoint = new UV(0, 0);

                // 4. 创建面积（参数类型匹配：ViewPlan + UV）
                Area area = doc.Create.NewArea(areaView, insertPoint);

                // 可选：给面积命名
                area.Name = "新面积";

                return area.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }



    }
}
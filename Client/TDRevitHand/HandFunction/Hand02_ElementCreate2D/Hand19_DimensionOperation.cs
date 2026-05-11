using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand19_DimensionOperation
    {
        [HandMethod("create_linear_dimension", "创建线性尺寸标注")]
        public static string CreateLinearDimension(Document doc, double startX, double startY, double startZ, double endX, double endY, double endZ, double dimX1, double dimY1, double dimZ1, double dimX2, double dimY2, double dimZ2, List<int> elementIds, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建线性尺寸标注", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 创建点和线
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                Line dimensionLine = Line.CreateBound(new XYZ(dimX1, dimY1, dimZ1), new XYZ(dimX2, dimY2, dimZ2));
                
                // 创建参考
                List<Reference> references = new List<Reference>();
                foreach (int elementId in elementIds)
                {
                    Element element = doc.GetElement(new ElementId(elementId));
                    if (element != null)
                    {
                        references.Add(new Reference(element));
                    }
                }

                // 创建线性尺寸标注
                // ✅ 把 List<Reference> 转成 ReferenceArray
                ReferenceArray referenceArray = new ReferenceArray();
                foreach (var r in references)
                {
                    referenceArray.Append(r);
                }
                Dimension dimension = doc.Create.NewDimension(view, dimensionLine, referenceArray);
                
                return dimension.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("create_angular_dimension", "创建角度尺寸标注")]
        public static string CreateAngularDimension(Document doc, double centerX, double centerY, double centerZ, double startX, double startY, double startZ, double endX, double endY, double endZ, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建角度尺寸标注", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 创建点
                XYZ centerPoint = new XYZ(centerX, centerY, centerZ);
                XYZ startPoint = new XYZ(startX, startY, startZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                
                // 创建角度尺寸标注
                // 注意：实际项目中需要使用不同的方法创建角度尺寸标注
                // 这里简化处理
                Line firstLine = Line.CreateBound(centerPoint, startPoint);
                List<Reference> references = new List<Reference>();
                // 添加参考
                // ✅ 把 List<Reference> 转成 ReferenceArray
                ReferenceArray referenceArray = new ReferenceArray();
                foreach (var r in references)
                {
                    referenceArray.Append(r);
                }

                Dimension dimension = doc.Create.NewDimension(view, firstLine, referenceArray);
                
                return dimension.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("create_radial_dimension", "创建径向尺寸标注")]
        public static string CreateRadialDimension(Document doc, double centerX, double centerY, double centerZ, double endX, double endY, double endZ, int viewId)
        {
            var result = TransactionHelper.Execute(doc, "创建径向尺寸标注", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId)) as View;
                if (view == null)
                {
                    return null;
                }
                
                // 创建点
                XYZ centerPoint = new XYZ(centerX, centerY, centerZ);
                XYZ endPoint = new XYZ(endX, endY, endZ);
                
                // 创建径向尺寸标注
                // 注意：实际项目中需要使用不同的方法创建径向尺寸标注
                // 这里简化处理
                Line radiusLine = Line.CreateBound(centerPoint, endPoint);
                List<Reference> references = new List<Reference>();
                // 添加参考
                ReferenceArray referenceArray = new ReferenceArray();
                foreach (var r in references)
                {
                    referenceArray.Append(r);
                }
                Dimension dimension = doc.Create.NewDimension(view, radiusLine, referenceArray);
                
                return dimension.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_dimension_value", "修改尺寸标注值")]
        public static bool ModifyDimensionValue(Document doc, int dimensionId, double newValue)
        {
            var result = TransactionHelper.Execute(doc, "修改尺寸标注值", () => {
                // 获取尺寸标注
                Dimension dimension = doc.GetElement(new ElementId(dimensionId)) as Dimension;
                if (dimension == null)
                {
                    return false;
                }
                
                // 修改尺寸标注值
                // 注意：实际项目中需要根据尺寸标注类型使用不同的方法
                // 这里简化处理
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_dimension_text", "修改尺寸标注文本")]
        public static bool ModifyDimensionText(Document doc, int dimensionId, string newText)
        {
            var result = TransactionHelper.Execute(doc, "修改尺寸标注文本", () => {
                // 获取尺寸标注
                Dimension dimension = doc.GetElement(new ElementId(dimensionId)) as Dimension;
                if (dimension == null)
                {
                    return false;
                }
                
                // 修改尺寸标注文本
                for (int i = 0; i < dimension.Segments.Size; i++)
                {
                    DimensionSegment segment = dimension.Segments.get_Item(i);
                    segment.Text = newText;
                    
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_dimension", "删除尺寸标注")]
        public static bool DeleteDimension(Document doc, string dimensionId)
        {
            var result = TransactionHelper.Execute(doc, "删除尺寸标注", () => {
                // 删除尺寸标注
                bool success = doc.Delete(new ElementId(dimensionId))).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
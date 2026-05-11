using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand03_ElementDelete
    {
        [HandMethod("delete_element", "删除元素")]
        public static bool DeleteElement(Document doc, string elementId)
        {
            var result = TransactionHelper.Execute(doc, "删除元素", () => {
                // 删除元素
                bool success = doc.Delete(new ElementId(elementId))).Count > 0;

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_elements", "批量删除元素")]
        public static bool DeleteElements(Document doc, List<string> elementIds)
        {
            var result = TransactionHelper.Execute(doc, "批量删除元素", () => {
                // 收集元素ID
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }

                // 批量删除元素
                bool success = doc.Delete(ids).Count > 0;

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_elements_by_filter", "按条件删除元素")]
        public static bool DeleteElementsByFilter(Document doc, Dictionary<string, object> filterCriteria)
        {
            var result = TransactionHelper.Execute(doc, "按条件删除元素", () => {
                // 创建过滤器
                ElementFilter filter = null;
                // 注意：这里需要根据filterCriteria创建相应的过滤器
                // 简化处理，实际项目中需要根据具体条件创建过滤器

                // 查找并删除元素
                FilteredElementCollector collector = new FilteredElementCollector(doc);
                if (filter != null)
                {
                    collector.WherePasses(filter);
                }

                List<ElementId> ids = new List<ElementId>();
                foreach (Element element in collector)
                {
                    ids.Add(element.Id);
                }

                // 批量删除元素
                bool success = doc.Delete(ids).Count > 0;

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_elements_in_view", "删除视图中的元素")]
        public static bool DeleteElementsInView(Document doc, string viewId, Dictionary<string, object> filterCriteria)
        {
            var result = TransactionHelper.Execute(doc, "删除视图中的元素", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 创建过滤器
                ElementFilter filter = CreateFilterFromCriteria(filterCriteria);
                
                // 收集视图中符合条件的元素
                FilteredElementCollector collector = new FilteredElementCollector(doc, view.Id);
                if (filter != null)
                {
                    collector.WherePasses(filter);
                }
                
                // 删除元素
                List<ElementId> ids = new List<ElementId>();
                foreach (Element element in collector)
                {
                    ids.Add(element.Id);
                }
                
                return doc.Delete(ids).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_unused_elements", "删除未使用的元素")]
        public static bool DeleteUnusedElements(Document doc)
        {
            var result = TransactionHelper.Execute(doc, "删除未使用的元素", () => {
                // 注意：删除未使用的元素需要使用Purge命令，这里简化处理
                // 实际项目中可能需要使用PurgeUnused方法
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_elements_by_category", "按类别删除元素")]
        public static bool DeleteElementsByCategory(Document doc, string categoryId)
        {
            var result = TransactionHelper.Execute(doc, "按类别删除元素", () => {
                // 获取类别
                Category category = doc.GetElement(new ElementId(categoryId))) as Category;
                
                // 收集类别中的元素
                FilteredElementCollector collector = new FilteredElementCollector(doc);
                collector.OfCategoryId(category.Id);
                
                // 删除元素
                List<ElementId> ids = new List<ElementId>();
                foreach (Element element in collector)
                {
                    ids.Add(element.Id);
                }
                
                return doc.Delete(ids).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_elements_by_type", "按类型删除元素")]
        public static bool DeleteElementsByType(Document doc, string typeId)
        {
            var result = TransactionHelper.Execute(doc, "按类型删除元素", () => {
                // 获取类型
                ElementType type = doc.GetElement(new ElementId(typeId))) as ElementType;
                
                // 收集该类型的元素
                FilteredElementCollector collector = new FilteredElementCollector(doc);
                collector.OfClass(type.GetType());
                collector.WhereElementIsNotElementType();
                
                // 删除元素
                List<ElementId> ids = new List<ElementId>();
                foreach (Element element in collector)
                {
                    if (element.GetTypeId() == type.Id)
                    {
                        ids.Add(element.Id);
                    }
                }
                
                return doc.Delete(ids).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        // 根据条件创建过滤器
        private static ElementFilter CreateFilterFromCriteria(Dictionary<string, object> criteria)
        {
            // 这里简化处理，实际项目中可能需要更复杂的过滤逻辑
            return null;
        }
    }
}
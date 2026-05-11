using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand06_SelectionOperation
    {
        [HandMethod("select_element", "选择元素")]
        public static bool SelectElement(UIDocument uidoc, string elementId)
        {
            // 清除现有选择
            uidoc.Selection.SetElementIds(new List<ElementId>());
            
            // 选择元素
            uidoc.Selection.SetElementIds(new List<ElementId> { new ElementId(elementId)) });
            
            return true;
        }

        [HandMethod("select_elements", "批量选择元素")]
        public static bool SelectElements(UIDocument uidoc, List<string> elementIds)
        {
            // 收集元素ID
            List<ElementId> ids = new List<ElementId>();
            foreach (string idStr in elementIds)
            {
                ids.Add(new ElementId(idStr)));
            }
            
            // 选择元素
            uidoc.Selection.SetElementIds(ids);
            
            return true;
        }

        [HandMethod("deselect_all", "取消所有选择")]
        public static bool DeselectAll(UIDocument uidoc)
        {
            // 清除所有选择
            uidoc.Selection.SetElementIds(new List<ElementId>());
            
            return true;
        }

        [HandMethod("deselect_element", "取消选择特定元素")]
        public static bool DeselectElement(UIDocument uidoc, string elementId)
        {
            // 获取当前选择
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();
            List<ElementId> newSelectedIds = new List<ElementId>(selectedIds);
            
            // 移除指定元素
            newSelectedIds.Remove(new ElementId(elementId)));
            
            // 更新选择
            uidoc.Selection.SetElementIds(newSelectedIds);
            
            return true;
        }

        [HandMethod("select_elements_by_filter", "按条件选择元素")]
        public static bool SelectElementsByFilter(Document doc, UIDocument uidoc, Dictionary<string, object> filterCriteria)
        {
            // 创建过滤器
            ElementFilter filter = CreateFilterFromCriteria(filterCriteria);
            
            // 收集符合条件的元素
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            if (filter != null)
            {
                collector.WherePasses(filter);
            }
            
            // 选择元素
            List<ElementId> ids = new List<ElementId>();
            foreach (Element element in collector)
            {
                ids.Add(element.Id);
            }
            
            uidoc.Selection.SetElementIds(ids);
            
            return true;
        }

        [HandMethod("select_elements_by_category", "按类别选择元素")]
        public static bool SelectElementsByCategory(Document doc, UIDocument uidoc, string categoryId)
        {
            // 获取类别
            Category category = doc.GetElement(new ElementId(categoryId))) as Category;
            
            // 收集类别中的元素
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfCategoryId(category.Id);
            collector.WhereElementIsNotElementType();
            
            // 选择元素
            List<ElementId> ids = new List<ElementId>();
            foreach (Element element in collector)
            {
                ids.Add(element.Id);
            }
            
            uidoc.Selection.SetElementIds(ids);
            
            return true;
        }

        [HandMethod("select_elements_by_type", "按类型选择元素")]
        public static bool SelectElementsByType(Document doc, UIDocument uidoc, string typeId)
        {
            // 获取类型
            ElementType type = doc.GetElement(new ElementId(typeId))) as ElementType;
            
            // 收集该类型的元素
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(type.GetType());
            collector.WhereElementIsNotElementType();
            
            // 选择元素
            List<ElementId> ids = new List<ElementId>();
            foreach (Element element in collector)
            {
                if (element.GetTypeId() == type.Id)
                {
                    ids.Add(element.Id);
                }
            }
            
            uidoc.Selection.SetElementIds(ids);
            
            return true;
        }

        [HandMethod("select_elements_by_box", "按框选择元素")]
        public static bool SelectElementsByBox(UIDocument uidoc, object boundingBox)
        {
            // 注意：按框选择需要用户交互，这里简化处理
            // 实际项目中可能需要使用PickBox方法
            
            return true;
        }

        [HandMethod("select_elements_by_window", "按窗口选择元素")]
        public static bool SelectElementsByWindow(UIDocument uidoc, object p1, object p2)
        {
            // 注意：按窗口选择需要用户交互，这里简化处理
            // 实际项目中可能需要使用PickBox方法
            
            return true;
        }

        [HandMethod("select_elements_by_intersection", "选择与元素相交的元素")]
        public static bool SelectElementsByIntersection(Document doc, UIDocument uidoc, string elementId)
        {
            // 获取目标元素
            Element targetElement = doc.GetElement(new ElementId(elementId)));
            
            // 获取元素边界框
            BoundingBoxXYZ boundingBox = targetElement.get_BoundingBox(null);
            if (boundingBox != null)
            {
                // 创建边界框过滤器
                BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(boundingBox);
                
                // 收集相交元素
                FilteredElementCollector collector = new FilteredElementCollector(doc);
                collector.WherePasses(filter);
                collector.WhereElementIsNotElementType();
                
                // 选择元素
                List<ElementId> ids = new List<ElementId>();
                foreach (Element element in collector)
                {
                    ids.Add(element.Id);
                }
                
                uidoc.Selection.SetElementIds(ids);
            }
            
            return true;
        }

        // 根据条件创建过滤器
        private static ElementFilter CreateFilterFromCriteria(Dictionary<string, object> criteria)
        {
            // 这里简化处理，实际项目中可能需要更复杂的过滤逻辑
            return null;
        }
    }
}
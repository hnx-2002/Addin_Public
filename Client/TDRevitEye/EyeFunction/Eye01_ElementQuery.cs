using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye01_ElementQuery
    {
        [EyeMethod("获取所有元素", "获取模型中所有元素", "注意：此方法会返回模型中的所有非类型元素")]
        public static string GetAllElements(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();

            // 获取数量
            int count = collector.GetElementCount();

            // 返回你要的字符串
            return $"已获取所有元素，元素数量为 {count}";
        }

        [EyeMethod("按类别获取元素", "按类别获取元素", "注意：需要提供正确的类别名称")]
        public static List<string> GetElementsByCategory(Document doc, string category_name)
        {
            Category category = Category.GetCategory(doc, BuiltInCategory.OST_Walls);
            foreach (Category cat in doc.Settings.Categories)
            {
                if (cat.Name.Equals(category_name, StringComparison.OrdinalIgnoreCase))
                {
                    category = cat;
                    break;
                }
            }

            if (category == null)
                return new List<string>();

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfCategoryId(category.Id);
            collector.WhereElementIsNotElementType();

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按类型获取元素", "按类型获取元素", "注意：需要提供有效的类型ID")]
        public static List<string> GetElementsByType(Document doc, int type_id)
        {
            ElementId id = new ElementId(type_id);
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e => e.GetTypeId().Equals(id));

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按族获取元素", "按族获取元素", "注意：需要提供正确的族名称")]
        public static List<string> GetElementsByFamily(Document doc, string family_name)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e =>
            {
                ElementType type = doc.GetElement(e.GetTypeId()) as ElementType;
                return type != null && type.FamilyName.Equals(family_name, StringComparison.OrdinalIgnoreCase);
            });

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按视图获取元素", "获取视图中的所有元素", "注意：需要提供有效的视图ID")]
        public static List<string> GetElementsByView(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return new List<string>();

            FilteredElementCollector collector = new FilteredElementCollector(doc, view.Id);
            collector.WhereElementIsNotElementType();

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("获取选中元素", "获取当前选中的元素", "注意：需要在Revit界面中先选择元素")]
        public static List<string> GetElementsBySelection(UIApplication uiapp)
        {
            UIDocument uidoc = uiapp.ActiveUIDocument;

            return uidoc.Selection.GetElementIds().Select(id => id.ToString()).ToList();
        }

        [EyeMethod("按条件过滤元素", "按复杂条件过滤元素", "注意：目前仅支持按类别过滤")]
        public static List<string> GetElementsByFilter(Document doc, Dictionary<string, object> filter_criteria)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();

            // 这里简化实现，实际应用中需要根据filter_criteria构建更复杂的过滤器
            if (filter_criteria.ContainsKey("category"))
            {
                string category_name = filter_criteria["category"] as string;
                if (!string.IsNullOrEmpty(category_name))
                {
                    Category category = Category.GetCategory(doc, BuiltInCategory.OST_Walls);
                    foreach (Category cat in doc.Settings.Categories)
                    {
                        if (cat.Name.Equals(category_name, StringComparison.OrdinalIgnoreCase))
                        {
                            category = cat;
                            break;
                        }
                    }

                    if (category != null)
                        collector.OfCategoryId(category.Id);
                }
            }

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("获取边界内元素", "获取边界内的元素", "注意：此方法目前返回所有元素，未实现边界过滤")]
        public static string GetElementsInBounds(Document doc, XYZ max, XYZ min)
        {
            // TODO
            // 这里需要实现边界框过滤逻辑
            // 简化实现，返回所有元素
            return GetAllElements(doc);
        }

        [EyeMethod("通过ID获取元素", "通过ID获取特定元素", "注意：需要提供有效的元素ID")]
        public static Element GetElementById(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            return doc.GetElement(id);
        }

        [EyeMethod("按标高获取元素", "获取特定标高的元素", "注意：需要提供有效的标高ID")]
        public static List<string> GetElementsByLevel(Document doc, int level_id)
        {
            ElementId id = new ElementId(level_id);
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e =>
            {
                Level level = e.LevelId != ElementId.InvalidElementId ? doc.GetElement(e.LevelId) as Level : null;
                return level != null && level.Id.Equals(id);
            });

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按阶段获取元素", "获取特定阶段的元素", "注意：需要提供有效的阶段ID")]
        public static List<string> GetElementsByPhase(Document doc, int phase_id)
        {
            ElementId id = new ElementId(phase_id);
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e => e.CreatedPhaseId.Equals(id) || e.DemolishedPhaseId.Equals(id));

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按工作集获取元素", "获取特定工作集的元素", "注意：需要提供有效的工作集ID")]
        public static List<string> GetElementsByWorkset(Document doc, int workset_id)
        {
            ElementId id = new ElementId(workset_id);
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e => e.WorksetId.Equals(id));

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按组获取元素", "获取组中的元素", "注意：需要提供有效的组ID")]
        public static List<string> GetElementsByGroup(Document doc, int group_id)
        {
            ElementId id = new ElementId(group_id);
            Group group = doc.GetElement(id) as Group;

            if (group == null)
                return new List<string>();

            return group.GetMemberIds().Select(memberId => memberId.ToString()).ToList();
        }

        //[EyeMethod("按房间获取元素", "获取房间内的元素", "注意：需要提供有效的房间ID")]
        //public static List<string> GetElementsByRoom(Document doc, int room_id)
        //{
        //    ElementId id = new ElementId(room_id);
        //    Room room = doc.GetElement(id) as Room;

        //    if (room == null)
        //        return new List<string>();

        //    FilteredElementCollector collector = new FilteredElementCollector(doc);
        //    collector.WhereElementIsNotElementType();
        //    collector.Where(e =>
        //    {
        //        SpatialElement spatialElement = e as SpatialElement;
        //        if (spatialElement != null)
        //            return spatialElement.Id.Equals(id);

        //        // 检查元素是否在房间内
        //        LocationPoint locPoint = e.Location as LocationPoint;
        //        if (locPoint != null)
        //        {
        //            Room roomAtPoint = doc.GetRoomAtPoint(locPoint.Point);
        //            return roomAtPoint != null && roomAtPoint.Id.Equals(id);
        //        }

        //        return false;
        //    });

        //    return collector.Select(e => e.Id.ToString()).ToList();
        //}

        //[EyeMethod("按空间获取元素", "获取空间内的元素", "注意：需要提供有效的空间ID")]
        //public static List<string> GetElementsBySpace(Document doc, int space_id)
        //{
        //    ElementId id = new ElementId(space_id);
        //    Space space = doc.GetElement(id) as Space;

        //    if (space == null)
        //        return new List<string>();

        //    FilteredElementCollector collector = new FilteredElementCollector(doc);
        //    collector.WhereElementIsNotElementType();
        //    collector.Where(e =>
        //    {
        //        SpatialElement spatialElement = e as SpatialElement;
        //        if (spatialElement != null)
        //            return spatialElement.Id.Equals(id);

        //        // 检查元素是否在空间内
        //        LocationPoint locPoint = e.Location as LocationPoint;
        //        if (locPoint != null)
        //        {
        //            Space spaceAtPoint = doc.GetSpaceAtPoint(locPoint.Point);
        //            return spaceAtPoint != null && spaceAtPoint.Id.Equals(id);
        //        }

        //        return false;
        //    });

        //    return collector.Select(e => e.Id.ToString()).ToList();
        //}

        [EyeMethod("按工作平面获取元素", "获取工作平面上的元素", "注意：此方法目前返回所有元素，未实现工作平面过滤")]
        public static List<string> GetElementsByWorkplane(Document doc, int workplane_id)
        {
            ElementId id = new ElementId(workplane_id);
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            // 简化实现，实际应用中需要检查元素是否在工作平面上

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("按面积获取元素", "获取面积内的元素", "注意：此方法目前返回所有元素，未实现面积过滤")]
        public static List<string> GetElementsByArea(Document doc, int area_id)
        {
            ElementId id = new ElementId(area_id);
            Area area = doc.GetElement(id) as Area;

            if (area == null)
                return new List<string>();

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            // 简化实现，实际应用中需要检查元素是否在面积内

            return collector.Select(e => e.Id.ToString()).ToList();
        }
    }


}

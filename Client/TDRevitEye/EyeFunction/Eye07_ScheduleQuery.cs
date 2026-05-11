using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye07_ScheduleQuery
    {
        [EyeMethod("获取所有明细表", "获取模型中所有明细表", "注意：此方法返回模型中所有明细表的ID")]
        public static List<string> GetAllSchedules(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(ViewSchedule));

            return collector.Select(s => s.Id.ToString()).ToList();
        }

        //[EyeMethod("获取明细表项目", "获取明细表中的所有项目", "注意：需要提供有效的明细表ID")]
        //public static List<Dictionary<string, object>> GetScheduleItems(Document doc, int schedule_id)
        //{
        //    ElementId id = new ElementId(schedule_id);
        //    ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

        //    if (schedule == null)
        //        return new List<Dictionary<string, object>>();

        //    List<Dictionary<string, object>> items = new List<Dictionary<string, object>>();

        //    try
        //    {
        //        TableData tableData = schedule.GetTableData();
        //        TableSectionData sectionData = tableData.GetSectionData(SectionType.Body);

        //        int rowCount = sectionData.NumberOfRows;
        //        int columnCount = sectionData.NumberOfColumns;

        //        for (int row = 0; row < rowCount; row++)
        //        {
        //            Dictionary<string, object> item = new Dictionary<string, object>();

        //            for (int col = 0; col < columnCount; col++)
        //            {
        //                TableCell cell = sectionData.GetTableCell(new TableCellAddress(row, col));
        //                if (cell != null)
        //                {
        //                    string fieldName = GetFieldName(schedule, col);
        //                    item[fieldName] = cell.GetText();
        //                }
        //            }

        //            items.Add(item);
        //        }
        //    }
        //    catch { }

        //    return items;
        //}

        //[EyeMethod("获取明细表字段", "获取明细表中的所有字段", "注意：需要提供有效的明细表ID")]
        //public static List<Dictionary<string, object>> GetScheduleFields(Document doc, int schedule_id)
        //{
        //    ElementId id = new ElementId(schedule_id);
        //    ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

        //    if (schedule == null)
        //        return new List<Dictionary<string, object>>();

        //    List<Dictionary<string, object>> fields = new List<Dictionary<string, object>>();

        //    try
        //    {
        //        SchedulableFieldArray schedulableFields = schedule.Definition.GetSchedulableFields();

        //        foreach (SchedulableField field in schedulableFields)
        //        {
        //            Dictionary<string, object> fieldInfo = new Dictionary<string, object>();
        //            fieldInfo["FieldName"] = field.GetName();
        //            fieldInfo["FieldId"] = field.FieldId.ToString();
        //            fields.Add(fieldInfo);
        //        }
        //    }
        //    catch { }

        //    return fields;
        //}

        //[EyeMethod("获取明细表过滤器", "获取明细表中的所有过滤器", "注意：需要提供有效的明细表ID")]
        //public static List<Dictionary<string, object>> GetScheduleFilters(Document doc, int schedule_id)
        //{
        //    ElementId id = new ElementId(schedule_id);
        //    ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

        //    if (schedule == null)
        //        return new List<Dictionary<string, object>>();

        //    List<Dictionary<string, object>> filters = new List<Dictionary<string, object>>();

        //    try
        //    {
        //        ScheduleFilterArray scheduleFilters = schedule.Definition.GetFilters();

        //        foreach (ScheduleFilter filter in scheduleFilters)
        //        {
        //            Dictionary<string, object> filterInfo = new Dictionary<string, object>();
        //            filterInfo["FieldId"] = filter.FieldId.ToString();
        //            filterInfo["FilterType"] = filter.FilterType.ToString();
        //            filterInfo["Value"] = filter.Value;
        //            filters.Add(filterInfo);
        //        }
        //    }
        //    catch { }

        //    return filters;
        //}

        //[EyeMethod("获取明细表排序", "获取明细表的排序设置", "注意：需要提供有效的明细表ID")]
        //public static Dictionary<string, object> GetScheduleSorting(Document doc, int schedule_id)
        //{
        //    ElementId id = new ElementId(schedule_id);
        //    ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

        //    if (schedule == null)
        //        return new Dictionary<string, object>();

        //    Dictionary<string, object> sorting = new Dictionary<string, object>();

        //    try
        //    {
        //        ScheduleSortGroupFieldArray sortFields = schedule.Definition.GetSortGroupFields();

        //        List<Dictionary<string, object>> sortFieldList = new List<Dictionary<string, object>>();

        //        foreach (ScheduleSortGroupField sortField in sortFields)
        //        {
        //            Dictionary<string, object> sortFieldInfo = new Dictionary<string, object>();
        //            sortFieldInfo["FieldId"] = sortField.FieldId.ToString();
        //            sortFieldInfo["SortOrder"] = sortField.SortOrder.ToString();
        //            sortFieldInfo["ShowHeader"] = sortField.ShowHeader;
        //            sortFieldList.Add(sortFieldInfo);
        //        }

        //        sorting["SortFields"] = sortFieldList;
        //    }
        //    catch { }

        //    return sorting;
        //}

        [EyeMethod("获取明细表格式", "获取明细表的格式设置", "注意：此方法目前仅返回基本格式设置")]
        public static Dictionary<string, object> GetScheduleFormatting(Document doc, int schedule_id)
        {
            ElementId id = new ElementId(schedule_id);
            ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

            if (schedule == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> formatting = new Dictionary<string, object>();

            // 这里简化实现，实际应用中需要获取更详细的格式设置
            formatting["IsFormattingEnabled"] = true;

            return formatting;
        }

        [EyeMethod("获取明细表外观", "获取明细表的外观设置", "注意：此方法目前仅返回基本外观设置")]
        public static Dictionary<string, object> GetScheduleAppearance(Document doc, int schedule_id)
        {
            ElementId id = new ElementId(schedule_id);
            ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

            if (schedule == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> appearance = new Dictionary<string, object>();

            // 这里简化实现，实际应用中需要获取更详细的外观设置
            appearance["IsAppearanceEnabled"] = true;

            return appearance;
        }

        [EyeMethod("获取明细表总计", "获取明细表的总计设置", "注意：需要提供有效的明细表ID")]
        public static Dictionary<string, object> GetScheduleGrandTotals(Document doc, int schedule_id)
        {
            ElementId id = new ElementId(schedule_id);
            ViewSchedule schedule = doc.GetElement(id) as ViewSchedule;

            if (schedule == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> grandTotals = new Dictionary<string, object>();

            try
            {
                grandTotals["ShowGrandTotal"] = schedule.Definition.ShowGrandTotal;
            }
            catch { }

            return grandTotals;
        }


        ///// <summary>
        ///// 辅助方法：获取字段名称
        ///// </summary>
        ///// <param name="schedule"></param>
        ///// <param name="columnIndex"></param>
        ///// <returns></returns>
        //private static string GetFieldName(ViewSchedule schedule, int columnIndex)
        //{
        //    try
        //    {
        //        TableData tableData = schedule.GetTableData();
        //        TableSectionData headerSection = tableData.GetSectionData(SectionType.Header);

        //        if (headerSection != null)
        //        {
        //            TableCell cell = headerSection.GetTableCell(new TableCellAddress(0, columnIndex));
        //            if (cell != null)
        //            {
        //                return cell.GetText();
        //            }
        //        }
        //    }
        //    catch { }

        //    return "Column_" + columnIndex;
        //}
    }
}

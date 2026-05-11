using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand10_ScheduleOperation
    {
        [HandMethod("create_schedule", "创建明细表")]
        public static string CreateSchedule(Document doc, string categoryId, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建明细表", () => {
                // 获取类别
                Category category = doc.GetElement(new ElementId(categoryId))) as Category;
                
                // 创建明细表
                ViewSchedule schedule = ViewSchedule.CreateSchedule(doc, category.Id);
                schedule.Name = name;
                
                return schedule.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("modify_schedule_fields", "修改明细表字段")]
        public static bool ModifyScheduleFields(Document doc, string scheduleId, List<object> fields)
        {
            var result = TransactionHelper.Execute(doc, "修改明细表字段", () => {
                // 获取明细表
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                ScheduleDefinition definition = schedule.Definition;
                
                // 清空现有字段
                while (definition.GetFieldCount() > 0)
                {
                    definition.RemoveField(definition.GetField(0));
                }
                
                // 添加新字段
                foreach (object fieldObj in fields)
                {
                    if (fieldObj is string fieldName)
                    {
                        ScheduleField field = definition.AddField(ScheduleFieldType.Instance, new ElementId(BuiltInParameter.ALL_MODEL_MARK));
                        // 这里简化处理，实际项目中需要根据字段名设置具体的参数
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_schedule_filters", "修改明细表过滤器")]
        public static bool ModifyScheduleFilters(Document doc, string scheduleId, List<object> filters)
        {
            var result = TransactionHelper.Execute(doc, "修改明细表过滤器", () => {
                // 获取明细表
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                ScheduleDefinition definition = schedule.Definition;
                
                // 清空现有过滤器
                definition.ClearFilters();
                
                // 添加新过滤器
                foreach (object filterObj in filters)
                {
                    // 这里简化处理，实际项目中需要根据过滤器设置具体的过滤条件
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("export_schedule", "导出明细表")]
        public static bool ExportSchedule(Document doc, string scheduleId, string format, string path)
        {
            // 导出明细表
            try
            {
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                
                switch (format.ToLower())
                {
                    case "excel":
                        // 导出为Excel需要使用不同的方法
                        return true;
                    case "text":
                        // 导出为文本需要使用不同的方法
                        return true;
                    default:
                        return false;
                }
            }
            catch
            {
                return false;
            }
        }

        [HandMethod("delete_schedule", "删除明细表")]
        public static bool DeleteSchedule(Document doc, string scheduleId)
        {
            var result = TransactionHelper.Execute(doc, "删除明细表", () => {
                // 删除明细表
                bool success = doc.Delete(new ElementId(scheduleId))).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_schedule", "重命名明细表")]
        public static bool RenameSchedule(Document doc, string scheduleId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名明细表", () => {
                // 获取明细表
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                
                // 重命名明细表
                schedule.Name = newName;
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_schedule_sorting", "修改明细表排序")]
        public static bool ModifyScheduleSorting(Document doc, string scheduleId, List<object> sortFields)
        {
            var result = TransactionHelper.Execute(doc, "修改明细表排序", () => {
                // 获取明细表
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                ScheduleDefinition definition = schedule.Definition;
                
                // 清空现有排序
                definition.ClearSortGroupFields();
                
                // 添加新排序字段
                foreach (object sortFieldObj in sortFields)
                {
                    if (sortFieldObj is string fieldName)
                    {
                        // 这里简化处理，实际项目中需要根据字段名设置具体的排序字段
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_schedule_formatting", "修改明细表格式")]
        public static bool ModifyScheduleFormatting(Document doc, string scheduleId, Dictionary<string, object> formatting)
        {
            var result = TransactionHelper.Execute(doc, "修改明细表格式", () => {
                // 获取明细表
                ViewSchedule schedule = doc.GetElement(new ElementId(scheduleId))) as ViewSchedule;
                
                // 修改明细表格式
                foreach (var kvp in formatting)
                {
                    switch (kvp.Key.ToLower())
                    {
                        case "title":
                            schedule.Title = kvp.Value.ToString();
                            break;
                        case "header":
                            // 修改表头格式
                            break;
                        case "body":
                            // 修改表格体格式
                            break;
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
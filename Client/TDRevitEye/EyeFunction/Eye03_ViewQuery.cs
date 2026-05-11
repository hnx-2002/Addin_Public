using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye03_ViewQuery
    {
        [EyeMethod("获取所有视图", "获取所有视图", "注意：此方法会返回所有非类型的视图元素")]
        public static List<string> GetAllViews(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(View));
            collector.WhereElementIsNotElementType();

            return collector.Select(v => v.Id.ToString()).ToList();
        }

        [EyeMethod("按类型获取视图", "按类型获取视图", "注意：需要提供正确的视图类型名称")]
        public static List<string> GetViewsByType(Document doc, string view_type)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(View));
            collector.WhereElementIsNotElementType();
            collector.Where(v =>
            {
                View view = v as View;
                return view != null && view.ViewType.ToString().Equals(view_type, StringComparison.OrdinalIgnoreCase);
            });

            return collector.Select(v => v.Id.ToString()).ToList();
        }

        [EyeMethod("获取当前视图", "获取当前活动视图", "注意：需要确保Revit界面中有活动文档和视图")]
        public static string GetCurrentView(UIApplication uiapp)
        {
            UIDocument uidoc = uiapp.ActiveUIDocument;

            if (uidoc == null || uidoc.ActiveView == null)
                return null;

            return uidoc.ActiveView.Id.ToString();
        }

        [EyeMethod("获取视图元素", "获取视图中的所有元素", "注意：需要提供有效的视图ID")]
        public static List<string> GetViewElements(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return new List<string>();

            FilteredElementCollector collector = new FilteredElementCollector(doc, view.Id);
            collector.WhereElementIsNotElementType();

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        [EyeMethod("获取视图属性", "获取视图属性", "注意：需要提供有效的视图ID")]
        public static Dictionary<string, object> GetViewProperties(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> properties = new Dictionary<string, object>();

            // 添加视图基本属性
            properties["Name"] = view.Name;
            properties["ViewType"] = view.ViewType.ToString();
            properties["Scale"] = view.Scale;
            properties["Phase"] = view.get_Parameter(BuiltInParameter.VIEW_PHASE).AsValueString();
            properties["Discipline"] = view.Discipline.ToString();
            properties["DetailLevel"] = view.DetailLevel.ToString();
            properties["CropBoxActive"] = view.CropBoxActive;
            properties["CropBoxVisible"] = view.CropBoxVisible;
            properties["ViewTemplateId"] = view.ViewTemplateId.ToString();

            // 添加其他属性
            foreach (Parameter param in view.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    string paramName = param.Definition.Name;
                    if (!properties.ContainsKey(paramName))
                    {
                        object paramValue = GetParameterValue(param);
                        properties[paramName] = paramValue;
                    }
                }
            }

            return properties;
        }

        [EyeMethod("获取视图裁剪框", "获取视图裁剪框", "注意：需要提供有效的视图ID")]
        public static BoundingBoxXYZ GetViewCropBox(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return null;

            return view.CropBox;
        }

        //[EyeMethod("获取视图过滤器", "获取视图过滤器", "注意：需要提供有效的视图ID")]
        //public static List<string> GetViewFilters(Document doc, int view_id)
        //{
        //    ElementId id = new ElementId(view_id);
        //    View view = doc.GetElement(id) as View; 
        //    if (view == null)
        //        return new List<string>(); 
        //    List<string> filterIds = new List<string>();
        //    IList<ElementId> filterElementIds = view.GetFilters(); 
        //    foreach (ElementId filterId in filterElementIds)
        //    {
        //        filterIds.Add(filterId.ToString());
        //    } 
        //    return filterIds;
        //}

        [EyeMethod("获取视图样板", "获取所有视图样板", "注意：此方法会返回所有视图样板")]
        public static List<string> GetViewTemplates(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(View));
            collector.Where(v =>
            {
                View view = v as View;
                return view != null && view.IsTemplate;
            });

            return collector.Select(v => v.Id.ToString()).ToList();
        }

        //[EyeMethod("获取视图范围", "获取视图范围", "注意：需要提供有效的视图ID，且视图必须是ViewPlan类型")]
        //public static ViewRange GetViewRange(Document doc, int view_id)
        //{
        //    ElementId id = new ElementId(view_id);
        //    View view = doc.GetElement(id) as View;

        //    if (view == null || !(view is ViewPlan))
        //        return null;

        //    ViewPlan viewPlan = view as ViewPlan;
        //    return viewPlan.GetViewRange();
        //}

        [EyeMethod("获取视图比例", "获取视图比例", "注意：需要提供有效的视图ID")]
        public static int GetViewScale(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return 0;

            return view.Scale;
        }

        [EyeMethod("获取视图可见性设置", "获取视图可见性设置", "注意：此方法目前仅返回基本可见性设置")]
        public static Dictionary<string, object> GetViewVisibilitySettings(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> visibilitySettings = new Dictionary<string, object>();

            // TODO
            // 这里简化实现，实际应用中需要获取更详细的可见性设置
            visibilitySettings["CropBoxActive"] = view.CropBoxActive;
            visibilitySettings["CropBoxVisible"] = view.CropBoxVisible;
            visibilitySettings["DetailLevel"] = view.DetailLevel.ToString();

            return visibilitySettings;
        }

        [EyeMethod("获取视图详细程度", "获取视图详细程度", "注意：需要提供有效的视图ID")]
        public static ViewDetailLevel GetViewDetailingLevel(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return ViewDetailLevel.Undefined;

            return view.DetailLevel;
        }

        [EyeMethod("获取视图专业", "获取视图专业", "注意：需要提供有效的视图ID")]
        public static ViewDiscipline GetViewDiscipline(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View; 
            return view.Discipline;
        }

        [EyeMethod("获取视图阶段", "获取视图阶段", "注意：需要提供有效的视图ID")]
        public static string GetViewPhase(Document doc, int view_id)
        {
            ElementId id = new ElementId(view_id);
            View view = doc.GetElement(id) as View;

            if (view == null)
                return null;

            Parameter phaseParam = view.get_Parameter(BuiltInParameter.VIEW_PHASE);
            if (phaseParam == null || !phaseParam.HasValue)
                return null;

            return phaseParam.AsElementId().ToString();
        }

        //[EyeMethod("获取视图浏览器组织", "获取视图浏览器组织", "注意：此方法返回当前文档的视图浏览器组织")]
        //public static ViewBrowserOrganization GetViewBrowserOrganization(Document doc)
        //{
        //    return doc.GetViewBrowserOrganization();
        //}

        // 辅助方法：获取参数值
        private static object GetParameterValue(Parameter param)
        {
            if (param == null || !param.HasValue)
                return null;

            StorageType storageType = param.StorageType;
            switch (storageType)
            {
                case StorageType.Integer:
                    return param.AsInteger();
                case StorageType.Double:
                    return param.AsDouble();
                case StorageType.String:
                    return param.AsString();
                case StorageType.ElementId:
                    return param.AsElementId().ToString();
                case StorageType.None:
                default:
                    return null;
            }
        }
    }
}

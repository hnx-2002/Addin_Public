using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye04_ModelInfo
    {
        [EyeMethod("获取模型信息", "获取模型基本信息", "注意：此方法返回模型的基本信息，包括文件路径、标题、类型等")]
        public static Dictionary<string, object> GetModelInfo(Document doc)
        {
            Dictionary<string, object> modelInfo = new Dictionary<string, object>();

            // 模型基本信息
            modelInfo["DocumentPath"] = doc.PathName;
            modelInfo["DocumentTitle"] = doc.Title;
            modelInfo["DocumentType"] = doc.IsFamilyDocument ? "Family" : "Project";
            modelInfo["IsWorkshared"] = doc.IsWorkshared;
            //modelInfo["LastSavedBy"] = doc.LastSavedBy;
            //modelInfo["LastSavedTime"] = doc.LastSavedTime;
            modelInfo["VersionBuild"] = doc.Application.VersionBuild;
            modelInfo["VersionNumber"] = doc.Application.VersionNumber;
            modelInfo["VersionName"] = doc.Application.VersionName;

            return modelInfo;
        }

        [EyeMethod("获取模型类别", "获取模型中所有类别", "注意：此方法返回模型中所有类别的ID")]
        public static List<string> GetModelCategories(Document doc)
        {
            List<string> categories = new List<string>();

            foreach (Category category in doc.Settings.Categories)
            {
                if (category != null && category.Name != null)
                {
                    categories.Add(category.Id.ToString());
                }
            }

            return categories;
        }

        [EyeMethod("获取模型类型", "获取特定类别的所有类型", "注意：需要提供正确的类别名称")]
        public static List<string> GetModelTypes(Document doc, string category_name)
        {
            Category category = null;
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
            collector.WhereElementIsElementType();

            return collector.Select(t => t.Id.ToString()).ToList();
        }

        [EyeMethod("获取模型族", "获取模型中所有族", "注意：此方法返回模型中所有族的ID")]
        public static List<string> GetModelFamilies(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Family));

            return collector.Select(f => f.Id.ToString()).ToList();
        }

        [EyeMethod("获取模型统计信息", "获取模型统计信息", "注意：此方法返回模型的元素、类别、族、视图、标高和轴网数量")]
        public static Dictionary<string, object> GetModelStatistics(Document doc)
        {
            Dictionary<string, object> statistics = new Dictionary<string, object>();

            // 元素统计
            FilteredElementCollector elementCollector = new FilteredElementCollector(doc);
            elementCollector.WhereElementIsNotElementType();
            statistics["TotalElements"] = elementCollector.Count();

            // 类别统计
            statistics["TotalCategories"] = doc.Settings.Categories.Size;

            // 族统计
            FilteredElementCollector familyCollector = new FilteredElementCollector(doc);
            familyCollector.OfClass(typeof(Family));
            statistics["TotalFamilies"] = familyCollector.Count();

            // 视图统计
            FilteredElementCollector viewCollector = new FilteredElementCollector(doc);
            viewCollector.OfClass(typeof(View));
            viewCollector.WhereElementIsNotElementType();
            statistics["TotalViews"] = viewCollector.Count();

            // 标高统计
            FilteredElementCollector levelCollector = new FilteredElementCollector(doc);
            levelCollector.OfClass(typeof(Level));
            statistics["TotalLevels"] = levelCollector.Count();

            // 轴网统计
            FilteredElementCollector gridCollector = new FilteredElementCollector(doc);
            gridCollector.OfClass(typeof(Grid));
            statistics["TotalGrids"] = gridCollector.Count();

            return statistics;
        }

        [EyeMethod("获取模型阶段", "获取模型中所有阶段", "注意：此方法返回模型中所有阶段的ID")]
        public static List<string> GetModelPhases(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Phase));

            return collector.Select(p => p.Id.ToString()).ToList();
        }

        [EyeMethod("获取模型标高", "获取模型中所有标高", "注意：此方法返回模型中所有标高的ID")]
        public static List<string> GetModelLevels(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Level));

            return collector.Select(l => l.Id.ToString()).ToList();
        }

        [EyeMethod("获取模型轴网", "获取模型中所有轴网", "注意：此方法返回模型中所有轴网的ID")]
        public static List<string> GetModelGrids(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Grid));

            return collector.Select(g => g.Id.ToString()).ToList();
        }

        [EyeMethod("获取项目信息", "获取项目信息", "注意：此方法返回项目的基本信息，包括名称、编号、地址等")]
        public static Dictionary<string, object> GetModelProjectInfo(Document doc)
        {
            Dictionary<string, object> projectInfo = new Dictionary<string, object>();

            ProjectInfo info = doc.ProjectInformation;
            if (info != null)
            {
                projectInfo["Name"] = info.Name;
                projectInfo["Number"] = info.Number;
                projectInfo["Address"] = info.Address;
                projectInfo["ClientName"] = info.ClientName;
                projectInfo["OrganizationName"] = info.OrganizationName;
                projectInfo["Author"] = info.Author;
                //projectInfo["Description"] = info.Description;
                projectInfo["IssueDate"] = info.IssueDate;
                projectInfo["Status"] = info.Status;
            }

            return projectInfo;
        }

        [EyeMethod("获取模型单位", "获取模型单位设置", "注意：此方法返回模型的单位设置")]
        public static Units GetModelUnits(Document doc)
        {
            return doc.GetUnits();
        }

        [EyeMethod("获取模型位置", "获取模型位置信息", "注意：此方法返回模型的活动项目位置")]
        public static ProjectLocation GetModelLocation(Document doc)
        {
            return doc.ActiveProjectLocation;
        }

        [EyeMethod("获取模型场地", "获取模型场地信息", "注意：此方法返回模型活动项目位置的场地信息")]
        public static SiteLocation GetModelSite(Document doc)
        {
            ProjectLocation projectLocation = doc.ActiveProjectLocation;
            if (projectLocation != null)
            {
                return projectLocation.SiteLocation;
            }

            return null;
        }

        [EyeMethod("获取分析模型设置", "获取分析模型设置", "注意：此方法目前仅返回简化的分析模型设置")]
        public static Dictionary<string, object> GetModelAnalyticalModelSettings(Document doc)
        {
            Dictionary<string, object> analyticalSettings = new Dictionary<string, object>();

            // 这里简化实现，实际应用中需要获取更详细的分析模型设置
            analyticalSettings["IsEnabled"] = true;

            return analyticalSettings;
        }

        //[EyeMethod("获取工作共享状态", "获取工作共享状态", "注意：此方法目前仅返回基本工作共享状态")]
        //public static WorksharingStatus GetModelWorksharingStatus(Document doc)
        //{
        //    if (!doc.IsWorkshared)
        //        return WorksharingStatus.NotWorkshared;

        //    // 这里简化实现，实际应用中需要获取更详细的工作共享状态
        //    return WorksharingStatus.Workshared;
        //}


    }

    //// 工作共享状态枚举
    //public enum WorksharingStatus
    //{
    //    NotWorkshared,
    //    Workshared,
    //    Central,
    //    Local
    //}
}
 

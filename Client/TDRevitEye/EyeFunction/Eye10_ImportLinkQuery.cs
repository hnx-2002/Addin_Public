using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye10_ImportLinkQuery
    {
        [EyeMethod("获取所有导入", "获取模型中所有导入", "注意：此方法返回模型中所有导入的ID")]
        public static List<string> GetAllImports(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(ImportInstance));

            return collector.Select(i => i.Id.ToString()).ToList();
        }

        [EyeMethod("获取所有链接", "获取模型中所有链接", "注意：此方法返回模型中所有链接和导入的ID")]
        public static List<string> GetAllLinks(Document doc)
        {
            List<string> linkIds = new List<string>();

            // 获取所有链接实例
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(RevitLinkInstance));
            foreach (Element link in collector)
            {
                linkIds.Add(link.Id.ToString());
            }

            collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(ImportInstance));
            foreach (Element import in collector)
            {
                linkIds.Add(import.Id.ToString());
            }

            return linkIds;
        }

        //[EyeMethod("获取链接模型元素", "获取链接模型中的所有元素", "注意：需要提供有效的链接ID，且链接必须已加载")]
        //public static List<string> GetLinkedModelElements(Document doc, int link_id)
        //{
        //    ElementId id = new ElementId(link_id);
        //    RevitLinkInstance linkInstance = doc.GetElement(id) as RevitLinkInstance;

        //    if (linkInstance == null)
        //        return new List<string>();

        //    List<string> elementIds = new List<string>();

        //    try
        //    {
        //        RevitLinkType linkType = doc.GetElement(linkInstance.GetTypeId()) as RevitLinkType;
        //        if (linkType != null && linkType.IsLoaded(doc,))
        //        {
        //            Document linkedDoc = linkInstance.GetLinkDocument();
        //            if (linkedDoc != null)
        //            {
        //                FilteredElementCollector collector = new FilteredElementCollector(linkedDoc);
        //                collector.WhereElementIsNotElementType();

        //                foreach (Element element in collector)
        //                {
        //                    elementIds.Add(element.Id.ToString());
        //                }
        //            }
        //        }
        //    }
        //    catch { }

        //    return elementIds;
        //}

        [EyeMethod("获取导入CAD属性", "获取导入CAD的属性", "注意：需要提供有效的导入ID")]
        public static Dictionary<string, object> GetImportedCadProperties(Document doc, int import_id)
        {
            ElementId id = new ElementId(import_id);
            ImportInstance importInstance = doc.GetElement(id) as ImportInstance;

            if (importInstance == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> properties = new Dictionary<string, object>();

            // 添加导入CAD基本属性
            properties["Id"] = importInstance.Id.ToString();
            properties["Name"] = importInstance.Name;

            // 添加导入CAD参数
            foreach (Parameter param in importInstance.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    string paramName = param.Definition.Name;
                    object paramValue = GetParameterValue(param);
                    properties[paramName] = paramValue;
                }
            }

            return properties;
        }

        [EyeMethod("获取链接模型属性", "获取链接模型的属性", "注意：需要提供有效的链接ID")]
        public static Dictionary<string, object> GetLinkedModelProperties(Document doc, int link_id)
        {
            ElementId id = new ElementId(link_id);
            RevitLinkInstance linkInstance = doc.GetElement(id) as RevitLinkInstance;

            if (linkInstance == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> properties = new Dictionary<string, object>();

            // 添加链接模型基本属性
            properties["Id"] = linkInstance.Id.ToString();
            properties["Name"] = linkInstance.Name;

            // 添加链接模型参数
            foreach (Parameter param in linkInstance.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    string paramName = param.Definition.Name;
                    object paramValue = GetParameterValue(param);
                    properties[paramName] = paramValue;
                }
            }

            return properties;
        }

        [EyeMethod("获取链接模型路径", "获取链接模型的路径", "注意：需要提供有效的链接ID")]
        public static ModelPath GetLinkedModelPath(Document doc, int link_id)
        {
            ElementId id = new ElementId(link_id);
            RevitLinkInstance linkInstance = doc.GetElement(id) as RevitLinkInstance;

            if (linkInstance == null)
                return null;

            RevitLinkType linkType = doc.GetElement(linkInstance.GetTypeId()) as RevitLinkType;
            if (linkType == null)
                return null;

            return linkType.GetExternalFileReference().GetPath();
        }

        [EyeMethod("获取导入CAD路径", "获取导入CAD的路径", "注意：此方法目前返回null，未实现具体逻辑")]
        public static ModelPath GetImportedCadPath(Document doc, int import_id)
        {
            ElementId id = new ElementId(import_id);
            ImportInstance importInstance = doc.GetElement(id) as ImportInstance;

            if (importInstance == null)
                return null;

            // 获取导入CAD的路径
            // 这里简化实现，实际应用中需要从ImportInstance中提取路径信息
            return null;
        }

        [EyeMethod("获取所有Revit链接", "获取模型中所有Revit链接", "注意：此方法返回模型中所有Revit链接的ID")]
        public static List<string> GetAllRevitLinks(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(RevitLinkInstance));

            return collector.Select(l => l.Id.ToString()).ToList();
        }

        [EyeMethod("获取所有CAD链接", "获取模型中所有CAD链接", "注意：此方法返回模型中所有CAD链接的ID")]
        public static List<string> GetAllCadLinks(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(ImportInstance));

            return collector.Select(i => i.Id.ToString()).ToList();
        }

        [EyeMethod("获取所有点云", "获取模型中所有点云", "注意：此方法返回模型中所有点云的ID")]
        public static List<string> GetAllPointClouds(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(PointCloudInstance));

            return collector.Select(p => p.Id.ToString()).ToList();
        }

        /// <summary>
        /// 辅助方法：获取参数值
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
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

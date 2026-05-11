using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye02_ParameterQuery
    {
        [EyeMethod("获取元素参数", "获取元素的所有参数", "注意：需要提供有效的元素ID")]
        public static Dictionary<string, object> GetElementParameters(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            foreach (Parameter param in element.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    string paramName = param.Definition.Name;
                    object paramValue = GetParameterValue(param);
                    parameters[paramName] = paramValue;
                }
            }

            return parameters;
        }

        [EyeMethod("获取参数值", "获取特定参数值", "注意：需要提供有效的元素ID和参数名称")]
        public static object GetParameterValue(Document doc, int element_id, string parameter_name)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            Parameter param = element.LookupParameter(parameter_name);
            if (param == null || !param.HasValue)
                return null;

            return GetParameterValue(param);
        }

        [EyeMethod("通过GUID获取参数值", "通过GUID获取参数值", "注意：需要提供有效的元素ID和参数GUID")]
        public static object GetParameterValueByGuid(Document doc, int element_id, string parameter_guid)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            Guid guid = new Guid(parameter_guid);
            Parameter param = element.get_Parameter(guid);
            if (param == null || !param.HasValue)
                return null;

            return GetParameterValue(param);
        }

        [EyeMethod("按参数值过滤元素", "按参数值过滤元素", "注意：operator支持 ==, !=, >, <, >=, <=")]
        public static List<string> GetElementsByParameter(Document doc, string parameter_name, object value, string @operator)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();

            List<string> result = new List<string>();

            foreach (Element element in collector)
            {
                Parameter param = element.LookupParameter(parameter_name);
                if (param != null && param.HasValue)
                {
                    object paramValue = GetParameterValue(param);
                    if (CompareValues(paramValue, value, @operator))
                    {
                        result.Add(element.Id.ToString());
                    }
                }
            }

            return result;
        }

        [EyeMethod("获取共享参数", "获取所有共享参数", "注意：需要确保项目中已加载共享参数文件")]
        public static List<string> GetSharedParameters(Document doc)
        {
            List<string> sharedParams = new List<string>();

            // 获取共享参数文件
            DefinitionFile sharedParamsFile = doc.Application.OpenSharedParameterFile();
            if (sharedParamsFile != null)
            {
                foreach (DefinitionGroup group in sharedParamsFile.Groups)
                {
                    foreach (ExternalDefinition definition in group.Definitions)
                    {
                        sharedParams.Add(definition.Name);
                    }
                }
            }

            return sharedParams;
        }

        //[EyeMethod("获取项目参数", "获取所有项目参数", "注意：此方法会返回项目中所有类别的参数")]
        //public static List<string> GetProjectParameters(Document doc)
        //{
        //    List<string> projectParams = new List<string>(); 
        //    // 获取所有类别
        //    foreach (Category category in doc.Settings.Categories)
        //    {
        //        // 获取类别参数
        //        foreach (Parameter parameter in category.GetParameters())
        //        {
        //            if (parameter != null && !projectParams.Contains(parameter.Definition.Name))
        //            {
        //                projectParams.Add(parameter.Definition.Name);
        //            }
        //        }
        //    } 
        //    return projectParams;
        //}

        [EyeMethod("通过名称获取元素参数", "通过名称获取元素参数", "注意：需要提供有效的元素ID和参数名称")]
        public static Parameter GetElementParameterByName(Document doc, int element_id, string parameter_name)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            return element.LookupParameter(parameter_name);
        }

        //[EyeMethod("获取参数定义", "获取参数定义", "注意：此方法目前返回null，未实现具体逻辑")]
        //public static ParameterDefinition GetParameterDefinition(Document doc, string parameter_id)
        //{
        //    // 这里简化实现，实际应用中需要根据parameter_id获取参数定义
        //    // 由于Revit API中没有直接通过ID获取参数定义的方法，这里返回null
        //    return null;
        //}

        //[EyeMethod("获取参数单位", "获取参数单位", "注意：此方法目前返回null，未实现具体逻辑")]
        //public static ForgeTypeId GetParameterUnits(Document doc, string parameter_id)
        //{
        //    // 这里简化实现，实际应用中需要根据parameter_id获取参数单位
        //    // 由于Revit API中没有直接通过ID获取参数单位的方法，这里返回null
        //    return null;
        //}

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

        /// <summary>
        /// 辅助方法：比较参数值
        /// </summary>
        /// <param name="paramValue"></param>
        /// <param name="targetValue"></param>
        /// <param name="operator"></param>
        /// <returns></returns>
        private static bool CompareValues(object paramValue, object targetValue, string @operator)
        {
            if (paramValue == null || targetValue == null)
                return false;

            try
            {
                // 尝试将参数值和目标值转换为相同类型进行比较
                if (paramValue is IComparable && targetValue is IComparable)
                {
                    int comparison = 0;

                    // 处理不同类型的比较
                    if (paramValue is double && targetValue is int)
                    {
                        comparison = ((double)paramValue).CompareTo((int)targetValue);
                    }
                    else if (paramValue is int && targetValue is double)
                    {
                        comparison = ((int)paramValue).CompareTo((double)targetValue);
                    }
                    else if (paramValue.GetType() == targetValue.GetType())
                    {
                        comparison = ((IComparable)paramValue).CompareTo(targetValue);
                    }
                    else
                    {
                        // 尝试转换为字符串进行比较
                        string paramStr = paramValue.ToString();
                        string targetStr = targetValue.ToString();
                        comparison = paramStr.CompareTo(targetStr);
                    }

                    // 根据操作符返回比较结果
                    switch (@operator)
                    {
                        case "==":
                            return comparison == 0;
                        case "!=":
                            return comparison != 0;
                        case ">":
                            return comparison > 0;
                        case "<":
                            return comparison < 0;
                        case ">=":
                            return comparison >= 0;
                        case "<=":
                            return comparison <= 0;
                        default:
                            return false;
                    }
                }
                else
                {
                    // 对于非可比较类型，使用相等性比较
                    return paramValue.Equals(targetValue);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
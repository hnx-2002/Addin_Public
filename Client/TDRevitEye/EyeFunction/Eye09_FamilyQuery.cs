using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye09_FamilyQuery
    {
        [EyeMethod("获取所有族", "获取模型中所有族", "注意：此方法返回模型中所有族的ID")]
        public static List<string> GetAllFamilies(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Family));

            return collector.Select(f => f.Id.ToString()).ToList();
        }

        [EyeMethod("获取族类型", "获取族的所有类型", "注意：需要提供有效的族ID")]
        public static List<string> GetFamilyTypes(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return new List<string>();

            List<string> typeIds = new List<string>();

            foreach (ElementId typeId in family.GetFamilySymbolIds())
            {
                typeIds.Add(typeId.ToString());
            }

            return typeIds;
        }

        [EyeMethod("获取族参数", "获取族的所有参数", "注意：需要提供有效的族ID")]
        public static List<Dictionary<string, object>> GetFamilyParameters(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return new List<Dictionary<string, object>>();

            List<Dictionary<string, object>> parameters = new List<Dictionary<string, object>>();

            // 获取族参数
            foreach (FamilyParameter param in family.Parameters)
            {
                if (param != null)
                {
                    Dictionary<string, object> paramInfo = new Dictionary<string, object>();
                    paramInfo["Name"] = param.Definition.Name;
                    paramInfo["Id"] = param.Id.ToString();
                    paramInfo["ParameterType"] = param.Definition.ParameterType.ToString();
                    paramInfo["StorageType"] = param.StorageType.ToString();
                    parameters.Add(paramInfo);
                }
            }

            return parameters;
        }

        [EyeMethod("获取族类别", "获取族的类别", "注意：需要提供有效的族ID")]
        public static string GetFamilyCategory(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return null;

            Category category = family.FamilyCategory;
            return category != null ? category.Id.ToString() : null;
        }

        [EyeMethod("获取族符号", "获取族的所有符号", "注意：需要提供有效的族ID")]
        public static List<string> GetFamilySymbols(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return new List<string>();

            List<string> symbolIds = new List<string>();

            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                symbolIds.Add(symbolId.ToString());
            }

            return symbolIds;
        }

        [EyeMethod("获取族文档", "获取族的文档", "注意：此方法会打开族进行编辑，需要谨慎使用")]
        public static Document GetFamilyDocument(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return null;

            try
            {
                // 打开族文档
                Document familyDoc = doc.EditFamily(family);
                return familyDoc;
            }
            catch { }

            return null;
        }

        [EyeMethod("获取族类型参数", "获取族类型的所有参数", "注意：需要提供有效的族类型ID")]
        public static List<Dictionary<string, object>> GetFamilyTypeParameters(Document doc, int type_id)
        {
            ElementId id = new ElementId(type_id);
            FamilySymbol familySymbol = doc.GetElement(id) as FamilySymbol;

            if (familySymbol == null)
                return new List<Dictionary<string, object>>();

            List<Dictionary<string, object>> parameters = new List<Dictionary<string, object>>();

            // 获取族类型参数
            foreach (Parameter param in familySymbol.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    Dictionary<string, object> paramInfo = new Dictionary<string, object>();
                    paramInfo["Name"] = param.Definition.Name;
                    paramInfo["Value"] = GetParameterValue(param);
                    parameters.Add(paramInfo);
                }
            }

            return parameters;
        }

        [EyeMethod("获取族实例", "获取族的所有实例", "注意：需要提供有效的族ID")]
        public static List<string> GetFamilyInstances(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return new List<string>();

            List<string> instanceIds = new List<string>();

            // 获取族的所有类型
            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                // 获取每个类型的实例
                FilteredElementCollector collector = new FilteredElementCollector(doc);
                collector.WhereElementIsNotElementType();
                collector.Where(e => e.GetTypeId().Equals(symbolId));

                foreach (Element instance in collector)
                {
                    instanceIds.Add(instance.Id.ToString());
                }
            }

            return instanceIds;
        }

        [EyeMethod("获取族几何信息", "获取族的几何信息", "注意：此方法会返回族第一个类型的几何信息")]
        public static GeometryElement GetFamilyGeometry(Document doc, int family_id)
        {
            ElementId id = new ElementId(family_id);
            Family family = doc.GetElement(id) as Family;

            if (family == null)
                return null;

            // 获取族的第一个类型
            ElementId symbolId = family.GetFamilySymbolIds().FirstOrDefault();
            if (symbolId == null)
                return null;

            FamilySymbol familySymbol = doc.GetElement(symbolId) as FamilySymbol;
            if (familySymbol == null)
                return null;

            // 获取族符号的几何信息
            try
            {
                return familySymbol.get_Geometry(new Options());
            }
            catch { }

            return null;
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

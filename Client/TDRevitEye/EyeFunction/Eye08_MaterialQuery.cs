using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Visual;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye08_MaterialQuery
    {
        [EyeMethod("获取所有材质", "获取模型中所有材质", "注意：此方法返回模型中所有材质的ID，格式：材质ID:xxx,材质ID:xxx")]
        public static string GetAllMaterials(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Material));

            // 拼接成：材质ID:1001,材质ID:1002,材质ID:1003
            return string.Join(",", collector.Select(m => $"材质ID:{m.Id}"));
        }

        [EyeMethod("获取材质属性", "获取材质的所有属性", "注意：需要提供有效的材质ID")]
        public static string GetMaterialProperties(Document doc, int material_id)
        {
            ElementId id = new ElementId(material_id);
            Material material = doc.GetElement(id) as Material;

            // 材质为空返回提示
            if (material == null)
                return "未找到对应材质，请检查材质ID是否正确";

            Dictionary<string, object> properties = new Dictionary<string, object>();

            // 添加材质基本属性
            properties["名称"] = material.Name;
            properties["ID"] = material.Id.ToString();
            properties["颜色"] = material.Color.ToString();
            properties["透明度"] = material.Transparency;
            properties["光泽度"] = material.Shininess;
            properties["光滑度"] = material.Smoothness;

            // 添加材质参数
            foreach (Parameter param in material.Parameters)
            {
                if (param != null && param.HasValue)
                {
                    string paramName = param.Definition.Name;
                    object paramValue = GetParameterValue(param);
                    properties[paramName] = paramValue;
                }
            }

            // ====================== 核心：转换成美观字符串 ======================
            List<string> lines = new List<string>();
            foreach (var kv in properties)
            {
                lines.Add($"{kv.Key}: {kv.Value}");
            }

            // 用换行分隔，看起来非常清晰
            return string.Join("\n", lines);
        }

        //[EyeMethod("按材质获取元素", "获取使用指定材质的所有元素", "注意：需要提供有效的材质ID")]
        //public static List<string> GetElementsByMaterial(Document doc, int material_id)
        //{
        //    ElementId id = new ElementId(material_id);
        //    Material material = doc.GetElement(id) as Material;

        //    if (material == null)
        //        return new List<string>();

        //    List<string> elementIds = new List<string>();

        //    // 获取使用此材质的所有元素
        //    FilteredElementCollector collector = new FilteredElementCollector(doc);
        //    collector.WhereElementIsNotElementType();

        //    foreach (Element element in collector)
        //    {
        //        if (UsesMaterial(element, id))
        //        {
        //            elementIds.Add(element.Id.ToString());
        //        }
        //    }

        //    return elementIds;
        //}

        //[EyeMethod("获取材质资源", "获取材质的所有资源", "注意：需要提供有效的材质ID")]
        //public static List<Asset> GetMaterialAssets(Document doc, int material_id)
        //{
        //    ElementId id = new ElementId(material_id);
        //    Material material = doc.GetElement(id) as Material;

        //    if (material == null)
        //        return new List<Asset>();

        //    List<Asset> assets = new List<Asset>();

        //    // 获取材质的各种资源
        //    Asset appearanceAsset = material.AppearanceAsset;
        //    if (appearanceAsset != null)
        //    {
        //        assets.Add(appearanceAsset);
        //    }

        //    Asset structuralAsset = material.StructuralAsset;
        //    if (structuralAsset != null)
        //    {
        //        assets.Add(structuralAsset);
        //    }

        //    Asset thermalAsset = material.ThermalAsset;
        //    if (thermalAsset != null)
        //    {
        //        assets.Add(thermalAsset);
        //    }

        //    return assets;
        //}

        //[EyeMethod("获取材质外观资源", "获取材质的外观资源", "注意：需要提供有效的材质ID")]
        //public static Asset GetMaterialAppearanceAsset(Document doc, int material_id)
        //{
        //    ElementId id = new ElementId(material_id);
        //    Material material = doc.GetElement(id) as Material;

        //    if (material == null)
        //        return null;

        //    return material.AppearanceAsset;
        //}

        //[EyeMethod("获取材质结构资源", "获取材质的结构资源", "注意：需要提供有效的材质ID")]
        //public static Asset GetMaterialStructuralAsset(Document doc, int material_id)
        //{
        //    ElementId id = new ElementId(material_id);
        //    Material material = doc.GetElement(id) as Material;

        //    if (material == null)
        //        return null;

        //    return material.StructuralAsset;
        //}

        //[EyeMethod("获取材质热工资源", "获取材质的热工资源", "注意：需要提供有效的材质ID")]
        //public static Asset GetMaterialThermalAsset(Document doc, int material_id)
        //{
        //    ElementId id = new ElementId(material_id);
        //    Material material = doc.GetElement(id) as Material;

        //    if (material == null)
        //        return null;

        //    return material.ThermalAsset;
        //}

        [EyeMethod("获取材质资源参数", "获取材质资源的参数", "注意：此方法目前返回空字典，未实现具体逻辑")]
        public static Dictionary<string, object> GetMaterialAssetParameters(Document doc, string asset_id)
        {
            // 这里简化实现，实际应用中需要根据asset_id获取资源参数
            // 由于Asset对象没有直接通过ID获取的方法，这里返回空字典
            return new Dictionary<string, object>();
        }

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


        ///// <summary>
        ///// 辅助方法：检查元素是否使用指定材质
        ///// </summary>
        ///// <param name="element"></param>
        ///// <param name="materialId"></param>
        ///// <returns></returns>
        //private static bool UsesMaterial(Element element, ElementId materialId)
        //{
        //    try
        //    {
        //        // 检查元素的材质参数
        //        Parameter materialParam = element.get_Parameter(BuiltInParameter.ELEM_MATERIAL_ID_PARAM);
        //        if (materialParam != null && materialParam.HasValue)
        //        {
        //            if (materialParam.AsElementId().Equals(materialId))
        //            {
        //                return true;
        //            }
        //        }

        //        // 对于复合结构元素，检查所有层的材质
        //        if (element is HostObject)
        //        {
        //            HostObject hostObj = element as HostObject;
        //            CompoundStructure structure = hostObj.GetCompoundStructure();
        //            if (structure != null)
        //            {
        //                for (int i = 0; i < structure.LayerCount; i++)
        //                {
        //                    if (structure.GetMaterialId(i).Equals(materialId))
        //                    {
        //                        return true;
        //                    }
        //                }
        //            }
        //        }

        //        // 检查元素几何图形使用的材质
        //        GeometryElement geometryElement = element.get_Geometry(new Options());
        //        if (geometryElement != null)
        //        {
        //            foreach (GeometryObject geomObj in geometryElement)
        //            {
        //                if (GeometryUsesMaterial(geomObj, materialId))
        //                {
        //                    return true;
        //                }
        //            }
        //        }
        //    }
        //    catch { }

        //    return false;
        //}


        /// <summary>
        /// 辅助方法：检查几何对象是否使用指定材质
        /// </summary>
        /// <param name="geomObj"></param>
        /// <param name="materialId"></param>
        /// <returns></returns>
        private static bool GeometryUsesMaterial(GeometryObject geomObj, ElementId materialId)
        {
            try
            {
                if (geomObj is Solid)
                {
                    Solid solid = geomObj as Solid;
                    foreach (Face face in solid.Faces)
                    {
                        // 这里简化实现，实际应用中需要检查面的材质
                    }
                }
                else if (geomObj is GeometryInstance)
                {
                    GeometryInstance geomInstance = geomObj as GeometryInstance;
                    GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                    foreach (GeometryObject instanceObj in instanceGeometry)
                    {
                        if (GeometryUsesMaterial(instanceObj, materialId))
                        {
                            return true;
                        }
                    }
                }
            }
            catch { }

            return false;
        }
    }
}

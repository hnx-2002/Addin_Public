using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand08_MaterialOperation
    {
        [HandMethod("create_material", "创建材质")]
        public static string CreateMaterial(Document doc, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建材质", () => {
                // 创建材质
                Material material = doc.Create.NewMaterial(name);

                return material.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_material_properties", "修改材质属性")]
        public static bool ModifyMaterialProperties(Document doc, string materialId, Dictionary<string, object> properties)
        {
            var result = TransactionHelper.Execute(doc, "修改材质属性", () => {
                // 获取材质
                Material material = doc.GetElement(new ElementId(materialId))) as Material;
                
                // 修改材质属性
                foreach (var kvp in properties)
                {
                    switch (kvp.Key.ToLower())
                    {
                        case "name":
                            material.Name = kvp.Value.ToString();
                            break;
                        case "color":
                            if (kvp.Value is int colorValue)
                            {
                                material.Color = new Color((byte)((colorValue >> 16) & 0xFF), (byte)((colorValue >> 8) & 0xFF), (byte)(colorValue & 0xFF));
                            }
                            break;
                        case "shininess":
                            if (kvp.Value is double shininessValue)
                            {
                                material.Shininess = shininessValue;
                            }
                            break;
                        case "transparency":
                            if (kvp.Value is int transparencyValue)
                            {
                                material.Transparency = transparencyValue;
                            }
                            break;
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("assign_material", "为元素分配材质")]
        public static bool AssignMaterial(Document doc, string elementId, string materialId)
        {
            var result = TransactionHelper.Execute(doc, "为元素分配材质", () => {
                // 获取元素和材质
                Element element = doc.GetElement(new ElementId(elementId)));
                Material material = doc.GetElement(new ElementId(materialId))) as Material;
                
                // 为元素分配材质
                Parameter materialParam = element.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
                if (materialParam != null && materialParam.IsEditable)
                {
                    materialParam.Set(material.Id);
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_material", "删除材质")]
        public static bool DeleteMaterial(Document doc, string materialId)
        {
            var result = TransactionHelper.Execute(doc, "删除材质", () => {
                // 删除材质
                return doc.Delete(new ElementId(materialId))).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("duplicate_material", "复制材质")]
        public static string DuplicateMaterial(Document doc, string materialId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "复制材质", () => {
                // 获取材质
                Material originalMaterial = doc.GetElement(new ElementId(materialId))) as Material;
                
                // 复制材质
                Material newMaterial = originalMaterial.Duplicate(newName);
                
                return newMaterial.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("import_material_from_library", "从库中导入材质")]
        public static string ImportMaterialFromLibrary(Document doc, string libraryPath, string materialName)
        {
            var result = TransactionHelper.Execute(doc, "从库中导入材质", () => {
                // 从库中导入材质
                // 实际项目中需要使用材质库API
                return "material_id";
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("export_material_to_library", "导出材质到库")]
        public static bool ExportMaterialToLibrary(Document doc, string materialId, string libraryPath)
        {
            var result = TransactionHelper.Execute(doc, "导出材质到库", () => {
                // 获取材质
                Material material = doc.GetElement(new ElementId(materialId))) as Material;
                
                // 导出材质到库
                // 实际项目中需要使用材质库API
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("assign_material_by_face", "为元素面分配材质")]
        public static bool AssignMaterialByFace(Document doc, string elementId, string materialId, int faceIndex)
        {
            var result = TransactionHelper.Execute(doc, "为元素面分配材质", () => {
                // 获取元素和材质
                Element element = doc.GetElement(new ElementId(elementId)));
                Material material = doc.GetElement(new ElementId(materialId))) as Material;
                
                // 为元素面分配材质
                // 实际项目中需要获取元素的几何图形并为特定面分配材质
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
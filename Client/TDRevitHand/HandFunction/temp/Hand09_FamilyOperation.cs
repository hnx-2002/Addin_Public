using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand09_FamilyOperation
    {
        [HandMethod("load_family", "加载族")]
        public static string LoadFamily(Document doc, string filePath)
        {
            var result = TransactionHelper.Execute(doc, "加载族", () => {
                // 加载族
                Family family;
                bool success = doc.LoadFamily(filePath, out family);
                return success ? family.Id.ToString() : null;
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("create_family", "创建族")]
        public static string CreateFamily(UIApplication uiapp, string name, string templatePath)
        {
            // 创建族文档
            Document familyDoc = uiapp.NewFamilyDocument(templatePath);
            
            // 保存族
            if (familyDoc != null)
            {
                familyDoc.SaveAs(name + ".rfa");
                return familyDoc.FamilyManager.Family.Id.ToString();
            }
            
            return null;
        }

        [HandMethod("modify_family_parameter", "修改族参数")]
        public static bool ModifyFamilyParameter(Document doc, string familyId, string parameterName, object value)
        {
            var result = TransactionHelper.Execute(doc, "修改族参数", () => {
                // 获取族
                Family family = doc.GetElement(new ElementId(familyId))) as Family;
                
                // 编辑族
                Document familyDoc = doc.EditFamily(family);
                FamilyManager familyManager = familyDoc.FamilyManager;
                
                // 修改族参数
                FamilyParameter parameter = familyManager.get_Parameter(parameterName);
                if (parameter != null)
                {
                    if (value is string strValue)
                    {
                        familyManager.Set(parameter, strValue);
                    }
                    else if (value is double doubleValue)
                    {
                        familyManager.Set(parameter, doubleValue);
                    }
                    else if (value is int intValue)
                    {
                        familyManager.Set(parameter, intValue);
                    }
                    
                    familyDoc.Save();
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_family", "删除族")]
        public static bool DeleteFamily(Document doc, string familyId)
        {
            var result = TransactionHelper.Execute(doc, "删除族", () => {
                // 删除族
                return doc.Delete(new ElementId(familyId))).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("edit_family", "编辑族")]
        public static object EditFamily(Document doc, string familyId)
        {
            // 编辑族
            Family family = doc.GetElement(new ElementId(familyId))) as Family;
            Document familyDoc = doc.EditFamily(family);
            
            return familyDoc;
        }

        [HandMethod("save_family", "保存族")]
        public static bool SaveFamily(Document doc, string familyId, string filePath)
        {
            // 保存族
            Family family = doc.GetElement(new ElementId(familyId))) as Family;
            Document familyDoc = doc.EditFamily(family);
            
            try
            {
                familyDoc.SaveAs(filePath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        [HandMethod("create_family_type", "创建族类型")]
        public static string CreateFamilyType(Document doc, string familyId, string typeName, Dictionary<string, object> parameters)
        {
            var result = TransactionHelper.Execute(doc, "创建族类型", () => {
                // 获取族
                Family family = doc.GetElement(new ElementId(familyId))) as Family;
                
                // 编辑族
                Document familyDoc = doc.EditFamily(family);
                FamilyManager familyManager = familyDoc.FamilyManager;
                
                // 创建族类型
                familyManager.NewType(typeName);
                
                // 设置参数
                foreach (var kvp in parameters)
                {
                    FamilyParameter parameter = familyManager.get_Parameter(kvp.Key);
                    if (parameter != null)
                    {
                        if (kvp.Value is string strValue)
                        {
                            familyManager.Set(parameter, strValue);
                        }
                        else if (kvp.Value is double doubleValue)
                        {
                            familyManager.Set(parameter, doubleValue);
                        }
                        else if (kvp.Value is int intValue)
                        {
                            familyManager.Set(parameter, intValue);
                        }
                    }
                }
                
                familyDoc.Save();
                return familyManager.CurrentType.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("delete_family_type", "删除族类型")]
        public static bool DeleteFamilyType(Document doc, string typeId)
        {
            var result = TransactionHelper.Execute(doc, "删除族类型", () => {
                // 删除族类型
                return doc.Delete(new ElementId(typeId))).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("duplicate_family_type", "复制族类型")]
        public static string DuplicateFamilyType(Document doc, string typeId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "复制族类型", () => {
                // 获取族类型
                ElementType type = doc.GetElement(new ElementId(typeId))) as ElementType;
                
                // 复制族类型
                ElementId newTypeId = type.Duplicate(newName);
                return newTypeId.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }
    }
}
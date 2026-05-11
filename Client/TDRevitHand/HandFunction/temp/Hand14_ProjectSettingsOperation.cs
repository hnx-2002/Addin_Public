using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System;

namespace TDRevitHand
{
    public static class Hand14_ProjectSettingsOperation
    {
        [HandMethod("modify_project_information", "修改项目信息")]
        public static bool ModifyProjectInformation(Document doc, Dictionary<string, object> properties)
        {
            var result = TransactionHelper.Execute(doc, "修改项目信息", () => {
                // 获取项目信息
                ProjectInfo projectInfo = doc.ProjectInformation;
                
                // 修改项目信息
                foreach (var kvp in properties)
                {
                    switch (kvp.Key.ToLower())
                    {
                        case "name":
                            projectInfo.Name = kvp.Value.ToString();
                            break;
                        case "number":
                            projectInfo.Number = kvp.Value.ToString();
                            break;
                        case "address":
                            projectInfo.Address = kvp.Value.ToString();
                            break;
                        case "clientname":
                            projectInfo.ClientName = kvp.Value.ToString();
                            break;
                        case "architectname":
                            projectInfo.ArchitectName = kvp.Value.ToString();
                            break;
                        case "builder":
                            projectInfo.Builder = kvp.Value.ToString();
                            break;
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_project_units", "修改项目单位")]
        public static bool ModifyProjectUnits(Document doc, Dictionary<string, object> unitSettings)
        {
            var result = TransactionHelper.Execute(doc, "修改项目单位", () => {
                // 获取项目单位设置
                UnitSystem unitSystem = UnitSystem.Imperial;
                if (unitSettings.ContainsKey("unitSystem"))
                {
                    Enum.TryParse(unitSettings["unitSystem"].ToString(), true, out unitSystem);
                }
                
                // 设置项目单位
                // 注意：实际项目中需要使用UnitsUtils和FormatOptions
                // 这里简化处理
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_project_location", "修改项目位置")]
        public static bool ModifyProjectLocation(Document doc, Dictionary<string, object> locationSettings)
        {
            var result = TransactionHelper.Execute(doc, "修改项目位置", () => {
                // 获取项目位置
                ProjectLocation projectLocation = doc.ActiveProjectLocation;
                
                // 修改项目位置
                if (locationSettings.ContainsKey("name"))
                {
                    projectLocation.Name = locationSettings["name"].ToString();
                }
                
                // 设置项目位置的坐标
                // 注意：实际项目中需要使用ProjectPosition
                // 这里简化处理
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_project_parameter", "创建项目参数")]
        public static string CreateProjectParameter(Document doc, string name, string type, List<string> categoryIds)
        {
            var result = TransactionHelper.Execute(doc, "创建项目参数", () => {
                // 确定参数类型
                ParameterType parameterType = ParameterType.Text;
                Enum.TryParse(type, true, out parameterType);
                
                // 收集类别
                CategorySet categorySet = doc.Application.Create.NewCategorySet();
                foreach (string categoryIdStr in categoryIds)
                {
                    Category category = doc.GetElement(new ElementId(categoryIdStr))) as Category;
                    if (category != null)
                    {
                        categorySet.Insert(category);
                    }
                }
                
                // 创建项目参数
                // 注意：实际项目中需要使用BindingMap和InstanceBinding
                // 这里简化处理
                
                return "parameter_id";
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("delete_project_parameter", "删除项目参数")]
        public static bool DeleteProjectParameter(Document doc, string parameterId)
        {
            var result = TransactionHelper.Execute(doc, "删除项目参数", () => {
                // 删除项目参数
                // 注意：实际项目中需要使用BindingMap
                // 这里简化处理
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_project_standards", "修改项目标准")]
        public static bool ModifyProjectStandards(Document doc, Dictionary<string, object> standards)
        {
            var result = TransactionHelper.Execute(doc, "修改项目标准", () => {
                // 修改项目标准
                // 注意：实际项目中需要根据具体标准类型进行处理
                // 这里简化处理
                foreach (var kvp in standards)
                {
                    // 根据标准类型进行处理
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
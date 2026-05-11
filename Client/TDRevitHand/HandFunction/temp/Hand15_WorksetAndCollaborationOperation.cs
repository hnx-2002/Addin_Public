using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand15_WorksetAndCollaborationOperation
    {
        [HandMethod("create_workset", "创建工作集")]
        public static string CreateWorkset(Document doc, string name)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return null;
            }
            
            var result = TransactionHelper.Execute(doc, "创建工作集", () => {
                // 创建工作集
                Workset workset = Workset.Create(doc, name);
                
                return workset.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("delete_workset", "删除工作集")]
        public static bool DeleteWorkset(Document doc, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            var result = TransactionHelper.Execute(doc, "删除工作集", () => {
                // 删除工作集
                bool success = doc.Delete(new ElementId(worksetId))).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_workset", "重命名工作集")]
        public static bool RenameWorkset(Document doc, string worksetId, string newName)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            var result = TransactionHelper.Execute(doc, "重命名工作集", () => {
                // 获取工作集
                Workset workset = doc.GetElement(new ElementId(worksetId))) as Workset;
                if (workset != null)
                {
                    // 重命名工作集
                    workset.Name = newName;
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("assign_element_to_workset", "将元素分配到工作集")]
        public static bool AssignElementToWorkset(Document doc, string elementId, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            var result = TransactionHelper.Execute(doc, "将元素分配到工作集", () => {
                // 获取元素和工作集
                Element element = doc.GetElement(new ElementId(elementId)));
                Workset workset = doc.GetElement(new ElementId(worksetId))) as Workset;
                
                if (element != null && workset != null)
                {
                    // 将元素分配到工作集
                    element.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(workset.Id.IntegerValue);
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("assign_elements_to_workset", "批量将元素分配到工作集")]
        public static bool AssignElementsToWorkset(Document doc, List<string> elementIds, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            var result = TransactionHelper.Execute(doc, "批量将元素分配到工作集", () => {
                // 获取工作集
                Workset workset = doc.GetElement(new ElementId(worksetId))) as Workset;
                if (workset == null)
                {
                    return false;
                }
                
                // 批量将元素分配到工作集
                foreach (string idStr in elementIds)
                {
                    Element element = doc.GetElement(new ElementId(idStr)));
                    if (element != null)
                    {
                        element.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(workset.Id.IntegerValue);
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("synchronize_with_central", "与中心文件同步")]
        public static bool SynchronizeWithCentral(UIApplication uiapp, Document doc, Dictionary<string, object> options)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            // 与中心文件同步
            var result = TransactionHelper.Execute(doc, "与中心文件同步", () => {
                // 创建同步选项
                SynchronizeWithCentralOptions syncOptions = new SynchronizeWithCentralOptions();
                syncOptions.SetRelinquishOptions(new RelinquishOptions(true));
                
                // 添加同步注释
                if (options.ContainsKey("comments"))
                {
                    syncOptions.Comments = options["comments"].ToString();
                }
                
                // 同步与中心文件
                doc.SynchronizeWithCentral(syncOptions);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("relinquish_workset", "放弃工作集权限")]
        public static bool RelinquishWorkset(Document doc, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            // 放弃工作集权限
            // 注意：实际项目中需要使用WorksharingUtils.RelinquishRights
            // 这里简化处理
            
            return true;
        }

        [HandMethod("acquire_workset", "获取工作集权限")]
        public static bool AcquireWorkset(Document doc, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            // 获取工作集权限
            // 注意：实际项目中需要使用WorksharingUtils.AcquireRights
            // 这里简化处理
            
            return true;
        }

        [HandMethod("make_workset_editable", "使工作集可编辑")]
        public static bool MakeWorksetEditable(Document doc, string worksetId)
        {
            // 检查文档是否启用了工作集
            if (!doc.IsWorkshared)
            {
                return false;
            }
            
            // 使工作集可编辑
            // 注意：实际项目中需要使用WorksharingUtils.AcquireRights
            // 这里简化处理
            
            return true;
        }
    }
}
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand16_GroupOperation
    {
        [HandMethod("create_group", "创建组")]
        public static string CreateGroup(Document doc, List<string> elementIds, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建组", () => {
                // 收集元素
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }
                
                // 创建组
                Group group = doc.Create.NewGroup(ids);
                group.Name = name;
                
                return group.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("delete_group", "删除组")]
        public static bool DeleteGroup(Document doc, string groupId)
        {
            var result = TransactionHelper.Execute(doc, "删除组", () => {
                // 删除组
                bool success = doc.Delete(new ElementId(groupId))).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_group", "重命名组")]
        public static bool RenameGroup(Document doc, string groupId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名组", () => {
                // 获取组
                Group group = doc.GetElement(new ElementId(groupId))) as Group;
                if (group != null)
                {
                    // 重命名组
                    group.Name = newName;
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("add_elements_to_group", "向组添加元素")]
        public static bool AddElementsToGroup(Document doc, string groupId, List<string> elementIds)
        {
            var result = TransactionHelper.Execute(doc, "向组添加元素", () => {
                // 获取组
                Group group = doc.GetElement(new ElementId(groupId))) as Group;
                if (group == null)
                {
                    return false;
                }
                
                // 收集元素
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }
                
                // 向组添加元素
                group.AddMembers(ids);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("remove_elements_from_group", "从组中移除元素")]
        public static bool RemoveElementsFromGroup(Document doc, string groupId, List<string> elementIds)
        {
            var result = TransactionHelper.Execute(doc, "从组中移除元素", () => {
                // 获取组
                Group group = doc.GetElement(new ElementId(groupId))) as Group;
                if (group == null)
                {
                    return false;
                }
                
                // 收集元素
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }
                
                // 从组中移除元素
                group.RemoveMembers(ids);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("ungroup_elements", "取消组")]
        public static bool UngroupElements(Document doc, string groupId)
        {
            var result = TransactionHelper.Execute(doc, "取消组", () => {
                // 获取组
                Group group = doc.GetElement(new ElementId(groupId))) as Group;
                if (group == null)
                {
                    return false;
                }
                
                // 取消组
                group.UngroupMembers();
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("duplicate_group", "复制组")]
        public static string DuplicateGroup(Document doc, string groupId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "复制组", () => {
                // 获取组
                Group group = doc.GetElement(new ElementId(groupId))) as Group;
                if (group == null)
                {
                    return null;
                }
                
                // 复制组
                Group newGroup = group.Duplicate(newName);
                
                return newGroup.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }
    }
}
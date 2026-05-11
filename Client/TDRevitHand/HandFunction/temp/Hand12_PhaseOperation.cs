using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand12_PhaseOperation
    {
        [HandMethod("create_phase", "创建阶段")]
        public static string CreatePhase(Document doc, string name)
        {
            var result = TransactionHelper.Execute(doc, "创建阶段", () => {
                // 创建阶段
                Phase phase = Phase.Create(doc, name);
                
                return phase.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }

        [HandMethod("modify_phase_order", "修改阶段顺序")]
        public static bool ModifyPhaseOrder(Document doc, System.Collections.Generic.List<string> phaseIds)
        {
            var result = TransactionHelper.Execute(doc, "修改阶段顺序", () => {
                // 收集阶段
                List<Phase> phases = new List<Phase>();
                foreach (string idStr in phaseIds)
                {
                    Phase phase = doc.GetElement(new ElementId(idStr))) as Phase;
                    if (phase != null)
                    {
                        phases.Add(phase);
                    }
                }
                
                // 修改阶段顺序
                if (phases.Count > 1)
                {
                    for (int i = 1; i < phases.Count; i++)
                    {
                        phases[i].MoveToBefore(phases[i - 1]);
                    }
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("set_element_phase_created", "设置元素创建阶段")]
        public static bool SetElementPhaseCreated(Document doc, string elementId, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "设置元素创建阶段", () => {
                // 获取元素和阶段
                Element element = doc.GetElement(new ElementId(elementId)));
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;
                
                if (element != null && phase != null)
                {
                    // 设置元素创建阶段
                    element.CreatedPhaseId = phase.Id;
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("set_element_phase_demolished", "设置元素拆除阶段")]
        public static bool SetElementPhaseDemolished(Document doc, string elementId, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "设置元素拆除阶段", () => {
                // 获取元素和阶段
                Element element = doc.GetElement(new ElementId(elementId)));
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;
                
                if (element != null && phase != null)
                {
                    // 设置元素拆除阶段
                    element.DemolishedPhaseId = phase.Id;
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("delete_phase", "删除阶段")]
        public static bool DeletePhase(Document doc, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "删除阶段", () => {
                // 删除阶段
                bool success = doc.Delete(new ElementId(phaseId))).Count > 0;
                
                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_phase", "重命名阶段")]
        public static bool RenamePhase(Document doc, string phaseId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名阶段", () => {
                // 获取阶段
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;
                if (phase != null)
                {
                    // 重命名阶段
                    phase.Name = newName;
                    return true;
                }
                
                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_phase_filter", "创建阶段过滤器")]
        public static string CreatePhaseFilter(Document doc, string name, Dictionary<string, object> filterSettings)
        {
            var result = TransactionHelper.Execute(doc, "创建阶段过滤器", () => {
                // 创建阶段过滤器
                PhaseFilter filter = PhaseFilter.Create(doc, name);
                
                // 设置过滤器设置
                foreach (var kvp in filterSettings)
                {
                    // 根据设置项设置过滤器属性
                    // 这里简化处理，实际项目中需要根据具体设置项进行处理
                }
                
                return filter.Id.ToString();
            });

            return result.Status ? result.ResultValue : string.Empty;
        }
    }
}
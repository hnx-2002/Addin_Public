using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Flow2LayoutAdminClient
{
    public class Execute_RfaExtractor : IExternalEventHandler
    {
        public string GetName()
        {
            return "Execute_RfaExtractor";
        }
        public void Execute(UIApplication app)
        {
            try
            {
                foreach (var rvtPath in ConstParas.RvtFilePaths)
                {
                    //UIDocument uidoc = app.OpenAndActivateDocument(rvtPath);
                    //Document doc = uidoc.Document;

                    if (string.IsNullOrEmpty(rvtPath))
                    {
                        Debug.WriteLine("Execute_RfaExtractor: skip null or empty rvtPath");
                        continue;
                    }

                    Debug.WriteLine("Execute_RfaExtractor: opening " + rvtPath);
                    Document doc = app.Application.OpenDocumentFile(rvtPath);

                    var projectTest = OptParas.GetProjectWorkshop(doc,
                        out string projectCode, out string projectName);

                    if (!projectTest)
                    {
#if DEBUG
                        MessageBox.Show("获取项目号，子项号失败！");
#endif 
                        continue;
                    }

                    if (string.IsNullOrEmpty(projectCode))
                    {
#if DEBUG
                        MessageBox.Show("项目号为空！");
#endif 
                        continue;
                    }

                    // 分步骤收集族实例，便于逐步调试
                    var collector = new FilteredElementCollector(doc)
                        .OfClass(typeof(FamilyInstance)); // 只保留族实例

                    // 去掉元素类型（只保留实例）
                    var nonTypeCollector = collector.WhereElementIsNotElementType();

                    // 可选调试：输出当前 collector 的元素数量 
                    // 按步骤拆分：先 Cast 成 FamilyInstance，再筛选类别，最后转成 List
                    var casted = nonTypeCollector.Cast<FamilyInstance>();
                    var filteredList = new List<FamilyInstance>();
                    foreach (var fi in casted)
                    {
                        var cat = fi.Category;
                        if (cat == null)
                        {
                            Debug.WriteLine($"Instance {fi.Id} ({fi.Name}) Category: null");
                            continue;
                        }

                        Debug.WriteLine($"Instance {fi.Id} ({fi.Name}) Category.Name: {cat.Name}, Id: {cat.Id.IntegerValue}");

                    }

                    var filtered = casted.Where(fi =>
                        fi.Category.Id == Category.GetCategory(doc, BuiltInCategory.OST_MechanicalEquipment).Id || // 机械设备
                        fi.Category.Id == Category.GetCategory(doc, BuiltInCategory.OST_GenericModel).Id           // 常规模型
                    ).ToList();

                    var instances = filtered;

                    foreach (var equipIns in instances)
                    {
                        FunExport.ExecuteSingleRfa(true, doc, equipIns);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    }
}
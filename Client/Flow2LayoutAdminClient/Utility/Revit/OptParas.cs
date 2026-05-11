using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    internal class OptParas
    {
        /// <summary>
        /// 获得工程代号 子项代号
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="ProjectCode"></param>
        /// <param name="WorkshopCode"></param>
        /// <returns></returns>
        public static bool GetProjectWorkshop(Document doc, out string ProjectCode, out string WorkshopCode)
        {
            ProjectCode = "";     // 工程代号
            WorkshopCode = "";    // 子项代号
            try
            {
                ProjectInfo ProInfo = doc.ProjectInformation;
                foreach (Autodesk.Revit.DB.Parameter para in ProInfo.ParametersMap)
                {
                    if (para.IsShared)
                    {
                        if (para.Definition.Name == "工程代号" &&
                            para.GUID.ToString() == "0d70cdd5-e546-4b83-bd73-d7bc6d3ba2d8")
                        {
                            ProjectCode = para.AsString();
                        }
                        if (para.Definition.Name == "子项代号" &&
                            para.GUID.ToString() == "93a07fe6-9c16-49f8-b95c-a51b95c7c465")
                        {
                            WorkshopCode = para.AsString();
                        }
                    }
                   
                    if (ProjectCode != "" && WorkshopCode != "")
                    {
                        return true;
                    }
                }
                
                return false;
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return false;
            }
        }

        /// <summary>
        /// 获取标记值
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static string GetParaMark(FamilyInstance instance)
        {
            var resMark = string.Empty;
            // 方法1：使用内置参数
            Parameter markParam = instance.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);
            // 方法2：使用参数名（备选）
            // Parameter markParam = instance.LookupParameter("标记");
            if (markParam != null && markParam.HasValue)
            {
                resMark = markParam.AsString();
            }
            return resMark;
        }

        /// <summary>
        /// 获取实例的double参数值(mm)
        /// </summary>
        /// <param name="ins">实例</param>
        /// <param name="paraName">参数名</param> 
        /// <param name="isMsg">是否提示</param>
        /// <returns></returns>
        public static double GetParaMetricDoubleVal(
            FamilyInstance ins, string paraName, bool isMsg = false)
        {
            var val = double.NaN;
            var para = ins.LookupParameter(paraName);
            if (para != null)
            {
                if (para.StorageType == StorageType.Double)
                {
                    val = para.AsDouble().ToMetric();
                }
                else
                {
                    if (isMsg)
                    {
                        MessageBox.Show("“" + ins.Symbol.Name + "”的“" + paraName + "”参数类型不是double");
                    }
                }
            }
            else
            {
                if (isMsg)
                {
                    MessageBox.Show("未找到“" + ins.Symbol.Name + "”的“" + paraName + "”参数");
                }
            }
            return val;
        }
    }
}

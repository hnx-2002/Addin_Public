using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    internal class FunPN
    {
        public static (bool, string, double, double) GetStartDimension(FamilyInstance familyInstance)
        {
            double res1 = -1;
            double res2 = -1;

            try
            {
                switch (familyInstance.Symbol.Family.Name)
                {
                    #region 圆形

                    case "非标_圆_01直管":
                    case "非标_圆_02弯头":
                    case "非标_圆_04圆变方":
                    case "非标_圆_05偏心圆管":
                    case "非标_圆_06弯折圆管":
                    case "非标_圆_08正三通":
                    case "非标_圆_11出口斜切":
                    case "非标_圆_16法兰不统计":
                    case "非标_圆_17盲法兰":
                    case "非标_圆_18法兰":
                    case "非标_圆_19防积灰弯头":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "直径");
                        return (true, "圆", res1, -1);

                    case "非标_圆_03变径":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "底直径");
                        return (true, "圆", res1, -1);

                    case "非标_圆_07侧三通":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "主管底直径");
                        return (true, "圆", res1, -1);

                    case "非标_圆_09斜变径三通":
                    case "非标_圆_10平变径三通":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "主管直径");
                        return (true, "圆", res1, -1);

                    case "非标_圆_12软连接":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "进口直径");
                        return (true, "圆", res1, -1);

                    case "非标_圆_13手动蝶阀":
                    case "非标_圆_14金属膨胀节":
                    case "非标_圆_15纤维膨胀节":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "DN");
                        return (true, "圆", res1, -1);

                    #endregion 圆形

                    #region 方形

                    case "非标_方_01直管":
                    case "非标_方_02弯头":
                    case "非标_方_04方变圆":
                    case "非标_方_05方形偏心":
                    case "非标_方_06方形弯折":
                    case "非标_方_09风机双进口":
                    case "非标_方_10进口斜切":
                    case "非标_方_11出口斜切":
                    case "非标_方_13斜方变方":
                    case "非标_方_14金属膨胀节":
                    case "非标_方_15纤维膨胀节":
                    case "非标_方_17靴型溜子_尾部卸料":
                    case "非标_方_18靴型溜子_中间卸料":
                    case "非标_方_19入胶带机普通溜子_尾部卸料":
                    case "非标_方_21熟料库耐磨溜子":
                    case "非标_方_23熟料库耐磨溜子":
                    case "非标_方_24法兰不统计":
                    case "非标_方_25盲法兰":
                    case "非标_方_26法兰":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "长");
                        res2 = OptParas.GetParaMetricDoubleVal(familyInstance, "宽");
                        return (true, "方", res1, res2);

                    case "非标_方_03变径":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "下底长");
                        res2 = OptParas.GetParaMetricDoubleVal(familyInstance, "下底宽");
                        return (true, "方", res1, res2);

                    case "非标_方_07侧三通":
                    case "非标_方_12方形扭转":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "底长");
                        res2 = OptParas.GetParaMetricDoubleVal(familyInstance, "底宽");
                        return (true, "方", res1, res2);

                    case "非标_方_08缩口溜子":
                    case "非标_方_16软连接":
                    case "非标_方_22熟料库耐磨溜子":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "进口长");
                        res2 = OptParas.GetParaMetricDoubleVal(familyInstance, "进口宽");
                        return (true, "方", res1, res2);

                    case "非标_方_20熟料转运站溜子":
                        res1 = OptParas.GetParaMetricDoubleVal(familyInstance, "进口长");
                        res2 = OptParas.GetParaMetricDoubleVal(familyInstance, "宽");
                        return (true, "方", res1, res2);

                    #endregion 方形

                    default:
                        return (false, "族名错误", res1, res2);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.ToString(), res1, res2);
            }
        }
    }
}

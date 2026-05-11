using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 族参数方法
    /// </summary>
    internal static class FunPara
    {
        /// <summary>
        /// 获取实例的所有参数
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="familyInstance"></param>
        /// <param name="rfaId"></param>
        /// <returns></returns>
        public static (bool, string, List<Model03_rfa_para>) GetParas(FamilyInstance familyInstance, Guid rfaId)
        {
            try
            {
                //1.基本参数
                //FamilySymbol curSymbol = familyInstance.Symbol;
                //Family family = curSymbol.Family;

                //2.实例参数
                var instanceParas = GetSubParas(familyInstance.Parameters, rfaId, false);
                //排序
                //var paras = SortParas(instanceParas, uiParaOrderId_Inst);

                //3.类型参数
                var symbolParas = GetSubParas(familyInstance.Symbol.Parameters, rfaId, true);
                //排序
                //symbolParas = SortParas(symbolParas, uiParaOrderId_Symb);

                var paras = instanceParas.Union(symbolParas).ToList();

                return (true, "OK", paras);
            }
            catch (Exception ex)
            {
                return (false, ex.ToString(), null);
            }


        }

        /// <summary>
        /// 获取实例或者类型 参数
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="rfaId"></param>
        /// <param name="idOrdered">revitUI参数顺序</param>
        private static List<Model03_rfa_para> GetSubParas(
            ParameterSet parameters, Guid rfaId, bool isSymbolPara)
        {
            var resList = new List<Model03_rfa_para>();
            //idOrdered = new List<int>();
            //bool gotOrdered = false;
            foreach (Parameter para in parameters)
            {
                //可修改的实例参数
                if (!para.IsReadOnly)
                {
                    if (para.Id.IntegerValue > 0)
                    {
                        var rfaPara = Model03_rfa_para.Cast(para, rfaId, isSymbolPara);
                        resList.Add(rfaPara);
                    }
                }
            }
            return resList;
        }


        ///// <summary>
        ///// 将集合按照revit参数顺序排序
        ///// </summary>
        ///// <param name="resList"></param>
        ///// <param name="uiParaOrderId"></param>
        ///// <returns></returns>
        //private static List<Model03_rfa_para> SortParas(
        //    List<Model03_rfa_para> resList, List<int> uiParaOrderId)
        //{
        //    var sortList = new List<Model03_rfa_para>();
        //    var hasGroup = resList.ConvertAll(x => x.Para_group).ToList().Distinct();
        //    var pgDict = ConstParas.ParaGroupMap.Select(x => x.Group_type_key);
        //    foreach (var group in pgDict)
        //    {
        //        if (hasGroup.Contains(group))
        //        {
        //            var curGroupList = resList.FindAll(x => x.Para_group == group).ToList();
        //            var curResList = new List<Model03_rfa_para>();
        //            foreach (var id in uiParaOrderId)
        //            {
        //                Model03_rfa_para curPara = curGroupList.Find(x => x.RevitId == id);
        //                if (curPara != null)
        //                {
        //                    curResList.Add(curPara);
        //                }
        //            }
        //            sortList.AddRange(curResList);
        //        }
        //    }
        //    for (int i = 0; i < sortList.Count; i++)
        //    {
        //        sortList[i].Sort = i + 1;
        //    }

        //    return sortList;
        //}

        ///// <summary>
        ///// 获取实例的double参数值(mm)
        ///// </summary>
        ///// <param name="ins">实例</param>
        ///// <param name="paraName">参数名</param>
        ///// <param name="digit">保留小数位数</param>
        ///// <param name="isMsg">是否提示</param>
        ///// <returns></returns>
        //public static double GetParaDouble(this FamilyInstance ins,
        //    string paraName, int digit = 2, bool isMsg = true)
        //{
        //    var val = double.NaN;
        //    var para = ins.LookupParameter(paraName);
        //    if (para != null)
        //    {
        //        if (para.StorageType == StorageType.Double)
        //        {
        //            val = para.AsDouble().ToMetric();
        //        }
        //        else
        //        {
        //            if (isMsg)
        //            {
        //                MessageBox.Show("“" + ins.Symbol.Name + "”的“" + paraName + "”参数类型不是double");
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (isMsg)
        //        {
        //            MessageBox.Show("未找到“" + ins.Symbol.Name + "”的“" + paraName + "”参数");
        //        }
        //    }
        //    return val;
        //}

        ///// <summary>
        ///// 获取显示单位
        ///// </summary>
        ///// <param name="para"></param>
        ///// <returns></returns>
        //private static string GetUnit(Parameter para)
        //{
        //    #region para.DisplayUnitType无效不能用此法，改为后端字典匹配

        //    //try
        //    //{
        //    //    // 获取DisplayUnitType
        //    //    DisplayUnitType displayUnitType = para.DisplayUnitType;

        //    //    // 检查是否有有效单位
        //    //    if (displayUnitType != null && displayUnitType != DisplayUnitType.DUT_UNDEFINED)
        //    //    {
        //    //        // 判断单位类型
        //    //        switch (displayUnitType)
        //    //        {
        //    //            // 长度单位
        //    //            case DisplayUnitType.DUT_METERS:
        //    //                return "m";

        //    //            case DisplayUnitType.DUT_CENTIMETERS:
        //    //                return "cm";

        //    //            case DisplayUnitType.DUT_MILLIMETERS:
        //    //                return "mm";

        //    //            case DisplayUnitType.DUT_DECIMAL_FEET:
        //    //                return "ft";

        //    //            case DisplayUnitType.DUT_FEET_FRACTIONAL_INCHES:
        //    //                return "ft-in";

        //    //            case DisplayUnitType.DUT_FRACTIONAL_INCHES:
        //    //                return "in";

        //    //            case DisplayUnitType.DUT_DECIMAL_INCHES:
        //    //                return "in";

        //    //            case DisplayUnitType.DUT_METERS_CENTIMETERS:
        //    //                return "m-cm";

        //    //            // 面积单位
        //    //            case DisplayUnitType.DUT_SQUARE_METERS:
        //    //                return "m²";

        //    //            case DisplayUnitType.DUT_SQUARE_CENTIMETERS:
        //    //                return "cm²";

        //    //            case DisplayUnitType.DUT_SQUARE_MILLIMETERS:
        //    //                return "mm²";

        //    //            case DisplayUnitType.DUT_SQUARE_FEET:
        //    //                return "ft²";

        //    //            case DisplayUnitType.DUT_SQUARE_INCHES:
        //    //                return "in²";

        //    //            case DisplayUnitType.DUT_ACRES:
        //    //                return "ac";

        //    //            case DisplayUnitType.DUT_HECTARES:
        //    //                return "ha";

        //    //            // 体积单位
        //    //            case DisplayUnitType.DUT_CUBIC_METERS:
        //    //                return "m³";

        //    //            case DisplayUnitType.DUT_CUBIC_CENTIMETERS:
        //    //                return "cm³";

        //    //            case DisplayUnitType.DUT_CUBIC_FEET:
        //    //                return "ft³";

        //    //            case DisplayUnitType.DUT_CUBIC_INCHES:
        //    //                return "in³";

        //    //            case DisplayUnitType.DUT_CUBIC_YARDS:
        //    //                return "yd³";

        //    //            case DisplayUnitType.DUT_GALLONS_US:
        //    //                return "gal (US)";

        //    //            case DisplayUnitType.DUT_LITERS:
        //    //                return "L";

        //    //            // 角度单位
        //    //            case DisplayUnitType.DUT_DECIMAL_DEGREES:
        //    //                return "°";

        //    //            case DisplayUnitType.DUT_DEGREES_AND_MINUTES:
        //    //                return "°-′";

        //    //            case DisplayUnitType.DUT_RADIANS:
        //    //                return "rad";

        //    //            case DisplayUnitType.DUT_GRADS:
        //    //                return "grad";

        //    //            //// 坡度单位
        //    //            //case DisplayUnitType.DUT_DEGREE_PERCENTAGE_RISE:
        //    //            //    return "%";
        //    //            //case DisplayUnitType.DUT_DEGREE_PITCH_DEGREES:
        //    //            //    return "°";
        //    //            //case DisplayUnitType.DUT_DEGREE_RISE_12INCHES:
        //    //            //    return ":12";

        //    //            // 力/压力单位
        //    //            case DisplayUnitType.DUT_KIPS:
        //    //                return "kip";

        //    //            case DisplayUnitType.DUT_KIPS_PER_SQUARE_FOOT:
        //    //                return "ksf";

        //    //            case DisplayUnitType.DUT_KIPS_PER_SQUARE_INCH:
        //    //                return "ksi";

        //    //            case DisplayUnitType.DUT_POUNDS_FORCE:
        //    //                return "lbf";
        //    //            //case DisplayUnitType.DUT_POUNDS_PER_SQUARE_FOOT:
        //    //            //    return "psf";
        //    //            //case DisplayUnitType.DUT_POUNDS_PER_SQUARE_INCH:
        //    //            //    return "psi";
        //    //            case DisplayUnitType.DUT_NEWTONS:
        //    //                return "N";

        //    //            case DisplayUnitType.DUT_KILONEWTONS:
        //    //                return "kN";

        //    //            case DisplayUnitType.DUT_MEGANEWTONS:
        //    //                return "MN";

        //    //            case DisplayUnitType.DUT_PASCALS:
        //    //                return "Pa";

        //    //            case DisplayUnitType.DUT_KILOPASCALS:
        //    //                return "kPa";

        //    //            case DisplayUnitType.DUT_MEGAPASCALS:
        //    //                return "MPa";
        //    //            //case DisplayUnitType.DUT_GIGAPASCALS:
        //    //            //    return "GPa";

        //    //            // 质量/密度单位
        //    //            case DisplayUnitType.DUT_KILOGRAMS_MASS:
        //    //                return "kg";
        //    //            //case DisplayUnitType.DUT_GRAMS:
        //    //            //    return "g";
        //    //            case DisplayUnitType.DUT_TONNES_MASS:
        //    //                return "t";

        //    //            case DisplayUnitType.DUT_POUNDS_MASS:
        //    //                return "lb";

        //    //            case DisplayUnitType.DUT_KILOGRAMS_PER_CUBIC_METER:
        //    //                return "kg/m³";

        //    //            case DisplayUnitType.DUT_POUNDS_MASS_PER_CUBIC_FOOT:
        //    //                return "lb/ft³";

        //    //            // 温度单位
        //    //            case DisplayUnitType.DUT_KELVIN:
        //    //                return "K";

        //    //            case DisplayUnitType.DUT_CELSIUS:
        //    //                return "°C";

        //    //            case DisplayUnitType.DUT_FAHRENHEIT:
        //    //                return "°F";

        //    //            // 电气单位
        //    //            case DisplayUnitType.DUT_AMPERES:
        //    //                return "A";

        //    //            case DisplayUnitType.DUT_VOLTS:
        //    //                return "V";

        //    //            case DisplayUnitType.DUT_WATTS:
        //    //                return "W";

        //    //            case DisplayUnitType.DUT_KILOWATTS:
        //    //                return "kW";

        //    //            case DisplayUnitType.DUT_HERTZ:
        //    //                return "Hz";
        //    //            //case DisplayUnitType.DUT_POWER_FACTOR:
        //    //            //    return "PF";

        //    //            // 时间单位
        //    //            case DisplayUnitType.DUT_SECONDS:
        //    //                return "s";

        //    //            case DisplayUnitType.DUT_MINUTES:
        //    //                return "min";

        //    //            case DisplayUnitType.DUT_HOURS:
        //    //                return "h";
        //    //            //case DisplayUnitType.DUT_DAYS:
        //    //            //    return "d";
        //    //            //case DisplayUnitType.DUT_WEEKS:
        //    //            //    return "wk";
        //    //            //case DisplayUnitType.DUT_MONTHS:
        //    //            //    return "mo";
        //    //            //case DisplayUnitType.DUT_YEARS:
        //    //            //    return "yr";

        //    //            // 速度/加速度单位
        //    //            case DisplayUnitType.DUT_METERS_PER_SECOND:
        //    //                return "m/s";

        //    //            case DisplayUnitType.DUT_METERS_PER_SECOND_SQUARED:
        //    //                return "m/s²";

        //    //            case DisplayUnitType.DUT_KILOMETERS_PER_HOUR:
        //    //                return "km/h";

        //    //            case DisplayUnitType.DUT_FEET_PER_SECOND:
        //    //                return "ft/s";

        //    //            case DisplayUnitType.DUT_MILES_PER_HOUR:
        //    //                return "mph";

        //    //            // 能量/功率单位
        //    //            case DisplayUnitType.DUT_JOULES:
        //    //                return "J";

        //    //            case DisplayUnitType.DUT_KILOJOULES:
        //    //                return "kJ";
        //    //            //case DisplayUnitType.DUT_MEGAJOULES:
        //    //            //    return "MJ";
        //    //            //case DisplayUnitType.DUT_WATT_HOURS:
        //    //            //    return "Wh";
        //    //            case DisplayUnitType.DUT_KILOWATT_HOURS:
        //    //                return "kWh";

        //    //            case DisplayUnitType.DUT_BRITISH_THERMAL_UNITS:
        //    //                return "BTU";

        //    //            // 货币单位
        //    //            case DisplayUnitType.DUT_CURRENCY:
        //    //                return "$";
        //    //            //case DisplayUnitType.DUT_CURRENCY_DECIMAL:
        //    //            //    return "$";

        //    //            // 其他常用单位
        //    //            case DisplayUnitType.DUT_PERCENTAGE:
        //    //                return "%";
        //    //            //case DisplayUnitType.DUT_RATIO:
        //    //            //    return "";
        //    //            case DisplayUnitType.DUT_GENERAL:
        //    //                return "";

        //    //            case DisplayUnitType.DUT_FIXED:
        //    //                return "";

        //    //            case DisplayUnitType.DUT_UNDEFINED:
        //    //                return "";

        //    //            case DisplayUnitType.DUT_CUSTOM:
        //    //                return "";

        //    //            default:
        //    //                return string.Empty;
        //    //        }
        //    //    }
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    //MessageBox.Show(para.ToString());
        //    //    MessageBox.Show(ex.ToString());
        //    //}

        //    #endregion para.DisplayUnitType无效不能用此法，改为后端字典匹配

        //    return string.Empty;
        //}

        ///// <summary>
        ///// 单一double函数，单位mm
        ///// </summary>
        ///// <param name="tempfamilyInstance"></param>
        ///// <param name="tempName"></param>
        ///// <returns></returns>
        //public static double GetDoubleValue(Element tempfamilyInstance, string tempName)
        //{
        //    var tempValue = tempfamilyInstance.LookupParameter(tempName);
        //    if (tempValue != null)
        //    {
        //        return tempValue.AsDouble().ToMetric();
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //}
    }

}

using System;
using System.Collections.Generic;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 设备实体
/// </summary> 
public class EquipData
{
    /// <summary>
    /// 子项编号
    /// </summary> 
    public string Workshop_code { get; set; }

    /// <summary>
    /// 序号，使用原始数据的行号作为序号
    /// </summary> 
    public int Sort { get; set; }

    ///// <summary>
    ///// 层级(顶层为0,子设备为1，以此类推)
    ///// </summary> 
    //public int Level { get; set; }

    ///// <summary>
    ///// 父级设备编码
    ///// </summary>
    //public string Parent_code { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary> 
    public string Equip_code { get; set; }

    /// <summary>
    /// 设备名{Search}
    /// </summary> 
    public string Equip_name { get; set; }

    /// <summary>
    /// 生产厂家(设备表备注)
    /// </summary> 
    public string Manufacturer { get; set; }

    /// <summary>
    /// 设备参数
    /// </summary>
    public List<EquipPara> Paras { get; set; }


    /// <summary>
    /// 获取Schema
    /// </summary>
    /// <returns></returns>
    public static string GetAISchema()
    {
        var list = new List<string>();
        #region 代码模板
        list.Add("{");
        list.Add("  \"title\": \"Equip\",");
        list.Add("  \"description\": \"设备实体\",");
        list.Add("  \"type\": \"object\",");
        list.Add("  \"properties\": {");
        list.Add("    \"workshop_code\": {");
        list.Add("      \"type\": \"string\",");
        list.Add("      \"description\": \"子项编号(一般是位于第1列中)\"");
        list.Add("    },");
        list.Add("    \"equip_code\": {");
        list.Add("      \"type\": \"string\",");
        list.Add("      \"description\": \"设备编号(基本上满足固定格式：`设备特征码(基本2位)`+`大排序编号(2位，01开始，超过99的从A1排到Z9)`，" +
                 "如一级设备:`BF01`、`VA99`、`VAB3`，" +
                 "二级设备：`FA01MT01`或者`FA01.MT01`,即可能存在这个点(.)，" +
                 "多个设备情况：`FA01~09`表示`FA01`直到`FA09`,共9台设备)，设备编号基本上位于第2列，除了有波浪线的情况以外不需要额外修改\"");
        list.Add("    },");
        //list.Add("    \"parent_code\": {");
        //list.Add("      \"type\": \"string\",");
        //list.Add("      \"description\": \"父级设备编码\"");
        //list.Add("    },");
        //list.Add("    \"level\": {");
        //list.Add("      \"type\": \"integer\",");
        //list.Add("      \"description\": \"层级(一级设备为0,二级设备设备为1，以此类推)\"");
        //list.Add("    },");
        list.Add("    \"sort\": {");
        list.Add("      \"type\": \"integer\",");
        list.Add("      \"description\": \"排序，使用原始数据的Row值作为序号\"");
        list.Add("    },");
        list.Add("    \"equip_name\": {");
        list.Add("      \"type\": \"string\",");
        list.Add("      \"description\": \"设备名\"");
        list.Add("    },");
        list.Add("    \"manufacturer\": {");
        list.Add("      \"type\": \"string\",");
        list.Add("      \"description\": \"生产厂家(设备表备注)\"");
        list.Add("    },");
        list.Add("    \"paras\": {");
        list.Add("      \"type\": \"array\",");
        list.Add("      \"description\": \"设备参数\",");
        list.Add("      \"items\": {");
        list.Add("        \"$ref\": \"#/definitions/EquipPara\"");
        list.Add("      }");
        list.Add("    }");
        list.Add("  },");
        list.Add("  \"required\": [\"workshop_code\", \"level\", \"equip_code\", \"equip_name\"],");
        list.Add("  \"definitions\": {");
        list.Add("    \"EquipPara\": {");
        list.Add("      \"title\": \"EquipPara\",");
        list.Add("      \"description\": \"参数实体\",");
        list.Add("      \"type\": \"object\",");
        list.Add("      \"properties\": {");
        list.Add("        \"sort\": {");
        list.Add("          \"type\": \"integer\",");
        list.Add("          \"description\": \"排序，使用原始数据的Row值作为序号\"");
        list.Add("        },");
        list.Add("        \"para_name\": {");
        list.Add("          \"type\": \"string\",");
        list.Add("          \"description\": \"参数名\"");
        list.Add("        },");
        list.Add("        \"para_type\": {");
        list.Add("          \"type\": \"string\",");
        list.Add("          \"description\": \"参数类型(string:字符串,int:整数,double:浮点数)\",");
        list.Add("          \"enum\": [\"string\", \"int\", \"double\"]");
        list.Add("        },");
        list.Add("        \"para_unit\": {");
        list.Add("          \"type\": \"string\",");
        list.Add("          \"description\": \"参数单位\"");
        list.Add("        },");
        list.Add("        \"para_value\": {");
        list.Add("          \"type\": \"string\",");
        list.Add("          \"description\": \"参数值\"");
        list.Add("        }");
        list.Add("      },");
        list.Add("      \"required\": [\"sort\", \"para_name\", \"para_type\"]");
        list.Add("    }");
        list.Add("  }");
        list.Add("}");
        #endregion 代码模板

        return string.Join("\r\n", list);

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="equips"></param>
    /// <param name="task"></param>
    /// <returns></returns>
    public static (List<Equiplist02_equip_Class>, List<Equiplist03_para_Class>) Cast(
        List<EquipData> equips, Equiplist01_task_Class task)
    {
        var resEquips = new List<Equiplist02_equip_Class>();
        var resParas = new List<Equiplist03_para_Class>();

        foreach (var equip in equips)
        {
            var newEquip = CastEquip(equip, task);

            if (newEquip == null)
            {
                continue;
            }

            var newParas = CastPara(equip, task, newEquip.Id);

            resEquips.Add(newEquip);
            resParas.AddRange(newParas);
        }

        return (resEquips, resParas);

    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="inClass"></param>
    /// <param name="task"></param>
    /// <returns></returns>
    public static Equiplist02_equip_Class CastEquip(
        EquipData inClass, Equiplist01_task_Class task)
    {
        var dt = FunCommon.GetStandardTimeStamp();
        var newModel = new Equiplist02_equip_Class();
        newModel.Id = FunCommon.MakeSortedGuid();
        newModel.Equiplist01_task_id = task.Id;
        newModel.Project_code = task.Project_code;
        newModel.Workshop_code = inClass.Workshop_code;
        newModel.Sort = inClass.Sort;
        newModel.Equip_code = inClass.Workshop_code + inClass.Equip_code;

        var (test, msg, lvl, parent) = ParseHierarchy(
            inClass.Workshop_code, newModel.Equip_code);

        if (!test)
        {
            return null;
        }

        newModel.Level = lvl;
        newModel.Parent_code = parent;

        newModel.Equip_name = inClass.Equip_name;
        newModel.Manufacturer = inClass.Manufacturer;
        newModel.Create_account = task.Create_account;
        newModel.Create_username = task.Create_username;
        newModel.Create_time = dt;
        newModel.Update_account = task.Update_account;
        newModel.Update_username = task.Update_username;
        newModel.Update_time = dt;
        newModel.Remark = "";
        return newModel;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="inClass"></param>
    /// <param name="task"></param>
    /// <param name="equipId"></param>
    /// <returns></returns>
    public static List<Equiplist03_para_Class> CastPara(EquipData inClass,
        Equiplist01_task_Class task, Guid equipId)
    {
        var dt = FunCommon.GetStandardTimeStamp();

        var res = new List<Equiplist03_para_Class>();

        var i = 0;

        if (inClass.Paras == null || inClass.Paras.Count < 1)
        {
            return res;
        }

        foreach (var para in inClass.Paras)
        {
            i++;
            var newModel = new Equiplist03_para_Class();
            newModel.Id = FunCommon.MakeSortedGuid();
            newModel.Equiplist01_task_id = task.Id;
            newModel.Project_code = task.Project_code;
            newModel.Workshop_code = inClass.Workshop_code;
            newModel.Equiplist02_equip_id = equipId;
            newModel.Equip_code = inClass.Workshop_code + inClass.Equip_code;
            newModel.Sort = i;
            newModel.Para_name = para.Para_name;
            newModel.Para_type = para.Para_type;
            newModel.Para_unit = para.Para_unit;
            newModel.Para_value = para.Para_value;
            newModel.Create_account = task.Create_account;
            newModel.Create_username = task.Create_username;
            newModel.Create_time = dt;
            newModel.Update_account = task.Update_account;
            newModel.Update_username = task.Update_username;
            newModel.Update_time = dt;
            newModel.Remark = "";
            res.Add(newModel);
        }
        return res;

    }


    /// <summary>
    /// 解析编号层级结构
    /// </summary>
    /// <param name="prefix">前缀，如 "111", "215", "CS01"</param>
    /// <param name="code">完整编号，如 "111BF01", "215FA01MT01", "415BF12.VA01.MT01"</param>
    /// <returns>解析结果，包含层级和父级编号</returns>
    public static (bool, string, int, string) ParseHierarchy(string prefix, string code)
    {
        if (string.IsNullOrEmpty(code))
        {
            return (false, "编号不能为空", -1, "");
        }

        if (string.IsNullOrEmpty(prefix))
        {
            return (false, "前缀不能为空", -1, "");
        }

        // 标准化处理：移除所有点号，统一处理
        string normalizedCode = code.Replace(".", "");

        // 验证前缀匹配
        if (!normalizedCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return (false, $"编号 {code} 不包含前缀 {prefix}", -1, "");
        }

        // 移除前缀，获取剩余部分
        string remaining = normalizedCode.Substring(prefix.Length);

        // 验证剩余部分是否为 特征码(2位) + 排序号(2位) 的整数倍
        const int segmentLength = 4; // 2位特征码 + 2位排序号

        if (remaining.Length % segmentLength != 0 || remaining.Length < segmentLength)
        {
            return (false, $"编号格式错误：剩余部分长度 {remaining.Length} 不是 {segmentLength} 的倍数", -1, "");
        }

        // 计算层级：每组4位代表一个层级，层级从0开始计数
        int segmentCount = remaining.Length / segmentLength;
        int level = segmentCount - 1; // 1个段=层级0, 2个段=层级1, 3个段=层级2...

        // 构建父级编号
        string parentCode = string.Empty;

        if (level > 0)
        {
            // 父级 = 前缀 + 前面所有段（去掉最后一段）
            int parentLength = prefix.Length + (segmentCount - 1) * segmentLength;
            string parentNormalized = normalizedCode.Substring(0, parentLength);

            // 恢复点号格式（如果原始输入包含点号）
            parentCode = RestoreDotFormat(code, normalizedCode, parentNormalized);
        }

        return (true, "OK", level, parentCode);

    }

    /// <summary>
    /// 根据原始格式的点号模式，恢复父级编号的点号格式
    /// </summary>
    private static string RestoreDotFormat(string originalCode,
        string normalizedCode, string parentNormalized)
    {
        // 如果原始没有点号，直接返回
        if (!originalCode.Contains("."))
            return parentNormalized;

        // 重建带点号的版本
        // 格式：前缀.特征码排序号.特征码排序号...
        var parts = new List<string>();
        parts.Add(parentNormalized.Substring(0,
            parentNormalized.Length - (parentNormalized.Length - parentNormalized.Length / 4 * 4))); // 前缀部分需要重新计算

        // 重新计算：前缀后的每4位一组，用点号连接
        int prefixLen = parentNormalized.Length % 4 == 0
            ? parentNormalized.Length - (parentNormalized.Length / 4 - 1) * 4
            : parentNormalized.Length;
        // 简化处理：直接按4位分段，但保留前缀完整性

        string prefix = parentNormalized.Substring(0,
            parentNormalized.Length % 4 == 0
            ? 4
            : parentNormalized.Length % 4);
        // 实际上前缀长度不固定，需要动态计算

        // 更可靠的方法：按原始code的点号位置推断
        return BuildDottedCode(parentNormalized, originalCode);
    }

    /// <summary>
    /// 根据原始编号的点号模式，为父级编号添加点号
    /// </summary>
    private static string BuildDottedCode(string normalizedParent, string originalReference)
    {
        // 分析原始编号的结构，推断点号位置
        // 原始：415BF12.VA01.MT01 -> 前缀415，然后BF12，VA01，MT01各一段

        // 策略：按每4位（特征码+排序号）分段，但保留前缀
        var result = new System.Text.StringBuilder();

        // 找到前缀后的第一个点号位置，确定前缀长度
        int firstDot = originalReference.IndexOf('.');
        int prefixLength = firstDot > 0 ? firstDot :
            (originalReference.Length - originalReference.Replace(".", "").Length == 0 ?
             originalReference.Length % 4 == 0 ? 4 : originalReference.Length % 4 :
             originalReference.Length - (originalReference.Length - firstDot) / 5 * 5);

        // 简化：直接按4位分组，前缀单独处理
        if (originalReference.Contains("."))
        {
            // 有点号格式：计算前缀长度
            string[] originalParts = originalReference.Split('.');
            prefixLength = originalParts[0].Length;

            // 父级编号按相同规则构建
            result.Append(normalizedParent.Substring(0, prefixLength));

            int idx = prefixLength;
            while (idx < normalizedParent.Length)
            {
                result.Append('.');
                result.Append(normalizedParent.Substring(idx, Math.Min(4, normalizedParent.Length - idx)));
                idx += 4;
            }
        }
        else
        {
            // 无点号格式，直接返回
            return normalizedParent;
        }

        return result.ToString();
    }

}



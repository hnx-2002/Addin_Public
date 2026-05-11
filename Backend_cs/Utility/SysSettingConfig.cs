using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Flow2Layout;

/// <summary>
/// 系统配置中心 —— 无字典，一遍遍历
/// </summary>
public static class SysSettingConfig
{
    #region 配置项（只加属性+特性即可）

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("RAGFLOW_URL")]
    public static string RAGFLOW_URL { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("RAGFLOW_KEY_EQUIPLIST")]
    public static string RAGFLOW_KEY_EQUIPLIST { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("AI_BASE_URL")]
    public static string AI_BASE_URL { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("AI_APP_KEY")]
    public static string AI_APP_KEY { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("TEXTIN_URL")]
    public static string TEXTIN_URL { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("TEXTIN_KEY")]
    public static string TEXTIN_KEY { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("RAGFLOW_DATASET_ID")]
    public static string RAGFLOW_DATASET_ID { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("RAGFLOW_KEY_REVITDLL")]
    public static string RAGFLOW_KEY_REVITDLL { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("IMAGE_RECOGNITION_SERVICE")]
    public static string IMAGE_RECOGNITION_SERVICE { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    [ConfigCode("IMAGE_RECOGNITION_AUTH")]
    public static string IMAGE_RECOGNITION_AUTH { get; private set; }

    #endregion

    /// <summary>
    /// 刷新入口：O(n) 一次遍历，无字典，无 if
    /// </summary>
    public static void Refresh(IEnumerable<Sys_setting_Class> datas)
    {
        if (datas == null) return;

        // 1. 先把类型映射做成局部函数，避免反射开销
        object ConvertTo(string raw, string typeHint) => typeHint?.ToLower() switch
        {
            "bool" => bool.Parse(raw),
            "int" => int.Parse(raw),
            "decimal" => decimal.Parse(raw),
            _ => raw,               // 默认 string
        };

        // 2. 编译一次属性缓存
        var map = Cache.Value;                      // List<(prop,code)>

        // 3. 遍历配置源——只走一遍
        foreach (var cfg in datas)
        {
            var target = map.FirstOrDefault(m => m.code.Equals(
                cfg.Setting_code, StringComparison.OrdinalIgnoreCase));
            if (target.prop == null) continue;      // 代码里没有对应属性，跳过

            var value = ConvertTo(cfg.Setting_value, cfg.Setting_type);
            target.prop.SetValue(null, value);      // 直接赋值
        }
    }

    #region 私有辅助
    private static readonly Lazy<List<(PropertyInfo prop, string code)>> Cache =
        new Lazy<List<(PropertyInfo, string)>>(() =>
            typeof(SysSettingConfig)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Select(p => (prop: p, code: p.GetCustomAttribute<ConfigCodeAttribute>()?.Code))
            .Where(x => x.code != null)
            .ToList());

    [AttributeUsage(AttributeTargets.Property)]
    private sealed class ConfigCodeAttribute : Attribute
    {
        public string Code { get; }
        public ConfigCodeAttribute(string code) => Code = code;
    }
    #endregion
}
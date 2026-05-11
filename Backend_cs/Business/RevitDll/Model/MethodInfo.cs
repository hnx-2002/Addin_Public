using NetTaste;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Flow2Layout;

/// <summary>
/// 定义历史数据类
/// </summary>
public class MethodInfo
{
    /// <summary>
    /// 
    /// </summary>
    public string Method_name { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public List<Input_parameter> Input_parameters { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="methodName"></param>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <param name="paras"></param>
    /// <returns></returns>
    public static MethodInfo New(string methodName,
        string name, string description, List<Input_parameter> paras)
    {
        var newModel = new MethodInfo();
        newModel.Method_name = methodName;
        newModel.Name = name;
        newModel.Description = description;
        newModel.Input_parameters = paras;
        return newModel;
    }

    /// <summary>
    /// 打印
    /// </summary>
    /// <returns></returns>
    public string Print()
    {
        var paraTexts = Input_parameters.Select(x => x.Print());

        return $"" +
            $"方法名:{Method_name}，" +
            $"操作:{Name}，" +
            $"描述:{Description}，" +
            $"入参:{string.Join("", paraTexts)}"; //Input_parameter的Print()方法带\n
    }

    /// <summary>
    /// 问AI环节的校验返回值方法
    /// </summary> 
    /// <returns></returns>
    public (bool, string) ValidateResponseStructure()
    {
        if (string.IsNullOrEmpty(Method_name))
        {
            return (false, "缺少或格式错误：method_name（必须为字符串）");
        }


        foreach (Input_parameter item in Input_parameters)
        {
            if (string.IsNullOrEmpty(item.Para_name))
            {
                return (false, "参数对象必须包含 para_name 字段（字符串类型）");
            }

            if (string.IsNullOrEmpty(item.Input_type))
            {
                return (false, "参数对象必须包含 input_type 字段（字符串类型）");
            }

            // 2. 校验 input_type 不为空、null、Null 
            string inputTypeStr = item.Input_type.Trim();
            bool isInputTypeEmpty = string.IsNullOrWhiteSpace(inputTypeStr);
            bool isInputTypeNullText = inputTypeStr.Equals("null", StringComparison.OrdinalIgnoreCase);

            if (isInputTypeEmpty || isInputTypeNullText)
            {
                return (false, "input_type 不能为空、null、Null 或空白字符");
            }
        }

        return (true, "OK");
    }
}

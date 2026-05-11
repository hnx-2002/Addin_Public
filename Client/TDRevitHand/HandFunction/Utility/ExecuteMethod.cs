using Autodesk.Revit.DB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace TDRevitHand
{
    public static class ExecuteMethod
    {
        /// <summary>
        /// 执行指定的方法
        /// </summary>
        /// <param name="doc">Revit 文档</param>
        /// <param name="json">包含方法名和参数的 JSON 字符串</param>
        /// <returns>方法执行结果</returns>
        public static string Execute(Document doc, string json)
        {
            try
            {
                // 解析 JSON 数据
                var request = JsonConvert.DeserializeObject<MethodRequest>(json);
                if (request == null || string.IsNullOrEmpty(request.Method))
                {
                    return JsonConvert.SerializeObject(new { success = false, message = "无效的请求格式" });
                }

                // 获取所有包含 HandMethod 属性的方法
                var methods = GetHandMethods();

                // 查找指定的方法
                if (!methods.TryGetValue(request.Method, out var methodInfo))
                {
                    return JsonConvert.SerializeObject(new { success = false, message = $"未找到方法: {request.Method}" });
                }

                // 准备参数
                var parameters = methodInfo.GetParameters();
                var args = new object[parameters.Length];

                // 第一个参数通常是 doc
                if (parameters.Length > 0 && parameters[0].ParameterType == typeof(Document))
                {
                    args[0] = doc;
                }

                // 填充其他参数
                if (request.Params != null)
                {
                    for (int i = 1; i < parameters.Length; i++)
                    {
                        var param = parameters[i];
                        var paramName = param.Name;

                        // 从 JSON 中获取参数值
                        if (request.Params.TryGetValue(paramName, out var paramValue))
                        {
                            // 转换参数类型
                            args[i] = Convert.ChangeType(paramValue, param.ParameterType);
                        }
                        else
                        {
                            return JsonConvert.SerializeObject(new { success = false, message = $"缺少参数: {paramName}" });
                        }
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new { success = false, message = "缺少参数" });
                }

                // 执行方法
                var result = methodInfo.Invoke(null, args);

                // 返回结果
                return JsonConvert.SerializeObject(new { success = true, result = result });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 获取所有包含 HandMethod 属性的方法
        /// </summary>
        /// <returns>方法名到方法信息的映射</returns>
        private static Dictionary<string, MethodInfo> GetHandMethods()
        {
            var methods = new Dictionary<string, MethodInfo>();
            var assembly = Assembly.GetExecutingAssembly();

            // 遍历所有类型
            foreach (var type in assembly.GetTypes())
            {
                // 遍历类型的所有方法
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    // 检查方法是否包含 HandMethod 属性
                    var attribute = method.GetCustomAttribute<HandMethodAttribute>();
                    if (attribute != null)
                    {
                        methods[attribute.Name] = method;
                    }
                }
            }

            return methods;
        }

        /// <summary>
        /// 方法请求类
        /// </summary>
        private class MethodRequest
        {
            [JsonProperty("method")]
            public string Method { get; set; }

            [JsonProperty("params")]
            public Dictionary<string, object> Params { get; set; }
        }
    }
}

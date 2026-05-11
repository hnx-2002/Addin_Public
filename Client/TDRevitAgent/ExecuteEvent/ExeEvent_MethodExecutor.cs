using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TDRevitAgent
{
    public class ExeEvent_MethodExecutor : IExternalEventHandler
    {
        public string GetName()
        {
            return "ExeEvent_MethodExecutor";
        }
        public void Execute(UIApplication app)
        {
            UIDocument uidoc = app.ActiveUIDocument;
            ConstParas.CurrentDoc = uidoc.Document;
            if (ConstParas.CurrentDoc == null)
            {
                MessageBox.Show("未找到项目文件");
                return;
            }

            //TODO 继续补全

            //ExecuteMethod(string libraryName, string methodName, JArray paramArray)

        }

        private object ExecuteMethod(string libraryName, string methodName, JArray paramArray)
        {
            string cacheKey = $"{libraryName}.{methodName}";

            var methodFindTest = ConstParas.MethodCache
                .TryGetValue(cacheKey, out MethodInfo method);

            if (!methodFindTest)
            {
                Assembly assembly = GetTargetAssembly(libraryName);
                if (assembly == null)
                {
                    MessageBox.Show($"未找到插件：{libraryName}.dll，请先下载");
                    throw new Exception($"未找到插件：{libraryName}.dll，请先下载");
                }

                Type[] staticTypes = assembly.GetTypes()
                    .Where(t => t.IsClass && t.IsAbstract && t.IsSealed)
                    .ToArray();

                foreach (Type type in staticTypes)
                {
                    method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
                    if (method != null)
                    {
                        ConstParas.MethodCache[cacheKey] = method;
                        break;
                    }
                }

                if (method == null)
                {
                    MessageBox.Show($"未找到方法：{methodName}");
                    throw new Exception($"未找到方法：{methodName}");
                }

            }

            return InvokeMethod(method, paramArray);
        }

        private Assembly GetTargetAssembly(string libraryName)
        {
            string dllPath = Path.Combine(ConstParas.TempDownloadDirectory, $"{libraryName}.dll");
            if (!File.Exists(dllPath)) return null;
            return Assembly.LoadFrom(dllPath);
        }

        private object InvokeMethod(MethodInfo method, JArray paramArray)
        {
            ParameterInfo[] paramInfos = method.GetParameters();
            object[] args = new object[paramInfos.Length];

            for (int i = 0; i < paramInfos.Length; i++)
            {
                ParameterInfo p = paramInfos[i];

                if (p.ParameterType == typeof(Document))
                {
                    args[i] = ConstParas.CurrentDoc;
                    continue;
                }

                if (paramArray == null) continue;

                foreach (JObject item in paramArray)
                {
                    string key = item.Properties().First().Name;

                    if (p.Name.Equals(key, StringComparison.OrdinalIgnoreCase))
                    {
                        args[i] = item[key].ToObject(p.ParameterType);
                        break;
                    }
                }
            }

            return method.Invoke(null, args);
        }

    }
}

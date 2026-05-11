using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutClient
{
    internal class FunCommon
    {
        /// <summary>
        /// 从嵌入的文件获取文件流
        /// 注意，约定这个文件在文件夹Resource下
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] GetResource(string fileName)
        {
            // 获取当前执行程序的Assembly对象  
            Assembly assembly = Assembly.GetExecutingAssembly();

            // 1. 拿到正在执行的方法
            MethodBase mb = MethodBase.GetCurrentMethod();
            // 2. 拿到声明该方法的类型
            Type t = mb.DeclaringType;
            // 3. 再取命名空间
            string ns = t.Namespace;   // "abc.Def"

            // 获取嵌入资源的名称  
            string resourceName = ns + ".Resource." + fileName; // 根据实际情况调整  

            // 尝试获取资源的流  
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream != null)
                {
                    // 将Stream转换为byte[]  
                    byte[] buffer = new byte[stream.Length];
                    stream.Read(buffer, 0, buffer.Length);

                    return buffer;
                }
            }

            return null;
        }

        /// <summary>
        /// 读取Token
        /// </summary>
        /// <returns></returns>
        public static string ReadToken()
        {
            try
            {
                var IIESPTab = AppDomain.CurrentDomain.GetAssemblies()
                    .First(x => x.GetName().Name.StartsWith(Config.RootName));
                var TokenType = IIESPTab.GetType(Config.RootName + ".Token");
                var Token = TokenType.GetMethod("GetCurrentToken").Invoke(null, null).ToString();
                return Token;
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                MessageBox.Show(error);
                return null;
            }
        }

        /// <summary>
        /// 读取配置
        /// </summary>
        /// <returns></returns>
        public static (string ApiUrl, string WebUrl) ReadConfig()
        {
            try
            {
                var IIESPTab = AppDomain.CurrentDomain.GetAssemblies()
                    .First(x => x.GetName().Name.StartsWith(Config.RootName));
                var ConfigType = IIESPTab.GetType(Config.RootName + ".Config");
                var apiUrl = ConfigType.GetMethod("GetCurrentApiUrl").Invoke(null, null).ToString();
                var webUrl = ConfigType.GetMethod("GetCurrentWebUrl").Invoke(null, null).ToString();

                return (apiUrl, webUrl);
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                MessageBox.Show(error);
                return (null, null);
            }
        }

        /// <summary>
        /// 获取当前AssemblyVersion
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentVersion()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            return assembly.GetName().Version.ToString();
        }


    }

}

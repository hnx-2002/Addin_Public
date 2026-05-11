using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TDRevitAgent
{
    internal class ConstParas
    {
        /// <summary>
        /// 当前项目
        /// </summary>
        public static Document CurrentDoc { get; set; }
         
        /// <summary>
        /// 下载 Revit DLL 的基础地址
        /// </summary>
        public static string TempDownloadDirectory
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp_down");
            }
        }

        /// <summary>
        /// 方法字典
        /// </summary>
        public static Dictionary<string, MethodInfo> MethodCache { get; set; } = new Dictionary<string, MethodInfo>();


    }
}

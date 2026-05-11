using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutClient
{
    internal class Config
    {
        /// <summary>
        /// 根文件命名空间
        /// Revit2018叫做IIESPTabs
        /// Revit2026叫做IIESPTabs2026
        /// </summary>
        public static string RootName { get; set; } = "IIESPTabs";

        /// <summary>
        /// 联系人，如：wrx{@1713}
        /// </summary>
        public static string Maintainer { get; set; } = "wrx{@1713}";

        /// <summary>
        /// 插件编号（IIESP鉴权用）
        /// </summary>
        public static string ToolCode { get; set; } = "Flow2Layout";

        /// <summary>
        /// 软件版本
        /// </summary>
        public static string Rev { get; set; } = FunCommon.GetCurrentVersion();

        /// <summary>
        /// API地址
        /// </summary>
        internal static string APIUrl { get; set; } = "http://localhost:6140";

        /// <summary>
        /// Web地址
        /// </summary>
        internal static string WebUrl { get; set; } = "http://localhost:6140";


        /// <summary>
        /// API域
        /// </summary>
        public static string APIDomain
        {
            get
            {
                return APIUrl.Split(':')[1].Substring(2);
            }
        }

        /// <summary>
        /// API域
        /// </summary>
        public static string WebDomain
        {
            get
            {
                return WebUrl.Split(':')[1].Substring(2);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutClient
{
    internal static class ConstParas
    {
        /// <summary>
        /// 工作目录
        /// </summary>
        public static string WorkSpace { get; set; }

        /// <summary>
        /// 总体状态（10停止，11启动）
        /// </summary>
        public static int TotalStatus { get; set; }

        /// <summary>
        /// 项目号
        /// </summary>
        public static string ProjectCode { get; set; }

        /// <summary>
        /// 子项号
        /// </summary>
        public static string WorkshopCode { get; set; }


        /// <summary>
        /// 日志窗口
        /// </summary>
        public static RichTextBox LogBox { get; set; }

        /// <summary>
        /// 开始按钮
        /// </summary>
        public static Button ButtonStart { get; set; }

        /// <summary>
        /// 停止按钮
        /// </summary>
        public static Button ButtonStop { get; set; }
    }
}

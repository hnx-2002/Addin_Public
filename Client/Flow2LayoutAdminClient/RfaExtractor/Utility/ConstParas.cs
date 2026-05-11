using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    internal class ConstParas
    {
        /// <summary>
        /// 要整理的文件地址集合
        /// </summary>
        public static List<string> RvtFilePaths { get; set; } = new List<string>();

        /// <summary>
        /// 日志窗口
        /// </summary>
        public static TextBox TextBoxLog { get; set; }

        /// <summary>
        /// 初始项目文件
        /// </summary>
        public static Document InitDocument { get; set; }

        /// <summary>
        /// 用户选择的族实例
        /// </summary>
        public static FamilyInstance SelectedFamilyInstance { get; set; }

        /// <summary>
        /// ParaGroup字典
        /// </summary>
        public static List<Dict_revit01_para_group> ParaGroupMap { get; set; } = new List<Dict_revit01_para_group>();

        /// <summary>
        /// 计算设备锚点的外扩尺寸(mm)
        /// </summary>
        public static double AnchorExtend { get; set; } = 20.0;

        /// <summary>
        /// 统计锚点的非标组件名称集合
        /// </summary>
        public static List<string> PnNames_Anchor { get; set; } = new List<string>
        {
            "非标_圆_01直管","非标_圆_02弯头" ,"非标_圆_03变径","非标_圆_04圆变方","非标_圆_05偏心圆管","非标_圆_06弯折圆管",
            "非标_圆_07侧三通","非标_圆_08正三通","非标_圆_09斜变径三通","非标_圆_10平变径三通",  //三通业务分析可注释
            "非标_圆_11出口斜切","非标_圆_12软连接","非标_圆_13手动蝶阀","非标_圆_14金属膨胀节",
            "非标_圆_15纤维膨胀节",/*"非标_圆_16法兰不统计",*/"非标_圆_17盲法兰","非标_圆_18法兰","非标_圆_19防积灰弯头",

            "非标_方_01直管","非标_方_02弯头","非标_方_03变径","非标_方_04方变圆","非标_方_05方形偏心",
            "非标_方_06方形弯折","非标_方_07侧三通","非标_方_08缩口溜子",//"非标_方_09风机双进口",

            "非标_方_10进口斜切","非标_方_11出口斜切","非标_方_12方形扭转","非标_方_13斜方变方",
            "非标_方_14金属膨胀节","非标_方_15纤维膨胀节","非标_方_16软连接",
            //"非标_方_17靴型溜子_尾部卸料","非标_方_18靴型溜子_中间卸料","非标_方_19入胶带机普通溜子_尾部卸料",
            //"非标_方_20熟料转运站溜子","非标_方_21熟料库耐磨溜子","非标_方_22熟料库耐磨溜子","非标_方_23熟料库耐磨溜子",
            /*"非标_方_24法兰不统计",*/"非标_方_25盲法兰","非标_方_26法兰"
        };

        /// <summary>
        /// 盘历史族需要排除的特征编码
        /// </summary>
        public static List<string> ExcludePatternCodes { get; set; } = new List<string>
        {
            "AE","AF","AT","AW","BC","BE",/*"BF",*/"BI","BL",
            "DR","EH","EP",/*"FA",*/"HC","HD","HU","KI","LU",
            "MC","MH","PG","PM","PR","RE","SG","ST"
        };

        /// <summary>
        /// 计算设备锚点:非标面与设备面距离(mm)
        /// </summary>
        public static double AnchorFaceGap { get; set; } = 3.0;

        /// <summary>
        /// 是否读取非标接口？ture→非标的端接口，false→设备族面的接口
        /// </summary>
        public static bool IsGetPnInterface { get; set; } = true;
    }
}

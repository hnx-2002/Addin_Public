using System;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 单位静态方法
    /// </summary>
    internal static class FunUnit
    {
        /// <summary>
        /// 转为弧度制
        /// </summary>
        /// <param name="degree"></param>
        /// <returns></returns>
        public static double ToRadian(this double degree)
        {
            const double radiansPerDegree = Math.PI / 180.0;
            return degree * radiansPerDegree;
        }

        /// <summary>
        /// 转为角度制
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        public static double ToDegree(this double radian)
        {
            const double degreesPerRadian = 180.0 / Math.PI;
            return radian * degreesPerRadian;
        }

        /// <summary>
        /// 毫米转英尺
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public static double ToBritish(this double p)
        {
            return p / 304.8;
        }

        /// <summary>
        /// 英尺转毫米
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public static double ToMetric(this double p)
        {
            return p * 304.8;
        }

        /// <summary>
        /// double：保留n位小数(四舍五入,消除后续0)
        /// </summary>
        /// <param name="numTarget">目标数</param>
        /// <param name="digit">位数n</param>
        /// <returns></returns>
        public static double DoubleRound(this double numTarget, int digit = 0)
        {
            decimal res = Math.Round((decimal)numTarget,
                digit, MidpointRounding.AwayFromZero);
            double a = Convert.ToDouble(res);
            return a;
        }
    }
}

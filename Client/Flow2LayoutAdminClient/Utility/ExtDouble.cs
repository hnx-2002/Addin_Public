using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    internal static class ExtDouble
    {
        /// <summary>
        /// 检查两个decimal值是否在公差范围内相等
        /// </summary>
        /// <param name="value1">第一个值</param>
        /// <param name="value2">第二个值</param>
        /// <param name="tolerance">公差</param>
        /// <returns>是否相等</returns>
        public static bool IsEqual(this double value1, double value2, double tolerance)
        {
            return Math.Abs(value1 - value2) < tolerance;
        }

    }
}

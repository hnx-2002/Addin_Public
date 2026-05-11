using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 锚点相等性比较器
    /// </summary>
    internal class AnchorEqualityComparer : IEqualityComparer<Model02_anchor>
    {
        public bool Equals(Model02_anchor x, Model02_anchor y)
        {
            if (x == null && y == null)
                return true;
            if (x == null || y == null)
                return false;

            return NewEquals(x, y);
        }

        public int GetHashCode(Model02_anchor obj)
        {
            if (obj == null)
                return 0;

            // 基于比较参数计算哈希码
            int hash = 17;
            hash = hash * 23 + obj.Diameter.GetHashCode();
            hash = hash * 23 + obj.Length.GetHashCode();
            hash = hash * 23 + obj.Width.GetHashCode();
            hash = hash * 23 + obj.Radius_a.GetHashCode();
            hash = hash * 23 + obj.Radius_b.GetHashCode();
            hash = hash * 23 + obj.Anchor_center_x.GetHashCode();
            hash = hash * 23 + obj.Anchor_center_y.GetHashCode();
            hash = hash * 23 + obj.Anchor_center_z.GetHashCode();
            hash = hash * 23 + obj.Anchor_normal_x.GetHashCode();
            hash = hash * 23 + obj.Anchor_normal_y.GetHashCode();
            hash = hash * 23 + obj.Anchor_normal_z.GetHashCode();
            return hash;
        }


        /// <summary>
        /// 比较两个锚点是否相等（基于指定参数）
        /// </summary>
        /// <param name="target">目标锚点</param>
        /// <param name="other">另一个锚点对象</param>
        /// <returns>是否相等</returns>
        private static bool NewEquals(Model02_anchor target, Model02_anchor other)
        {
            if (other == null)
                return false;

            // 定义公差
            double tolerance = 1E-8;

            // 比较指定参数
            return target.Diameter.IsEqual(other.Diameter, tolerance) &&
                   target.Length.IsEqual(other.Length, tolerance) &&
                   target.Width.IsEqual(other.Width, tolerance) &&
                   target.Radius_a.IsEqual(other.Radius_a, tolerance) &&
                   target.Radius_b.IsEqual(other.Radius_b, tolerance) &&
                   target.Anchor_center_x.IsEqual(other.Anchor_center_x, tolerance) &&
                   target.Anchor_center_y.IsEqual(other.Anchor_center_y, tolerance) &&
                   target.Anchor_center_z.IsEqual(other.Anchor_center_z, tolerance) &&
                   target.Anchor_normal_x.IsEqual(other.Anchor_normal_x, tolerance) &&
                   target.Anchor_normal_y.IsEqual(other.Anchor_normal_y, tolerance) &&
                   target.Anchor_normal_z.IsEqual(other.Anchor_normal_z, tolerance);
        }


    }
}

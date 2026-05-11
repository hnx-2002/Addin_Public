using System.Collections.Generic;

namespace TPModel
{
    /// <summary>
    /// 面
    /// </summary>
    public class TPFace
    {
        /// <summary>
        /// 点集合
        /// </summary>
        public List<TPPoint> Points { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public TPFace()
        {
            Points = new List<TPPoint>();
        }
    }
}

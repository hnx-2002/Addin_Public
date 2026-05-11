using System.Collections.Generic;

namespace TPModel_gltf
{
    /// <summary>
    /// 特指三角面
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

        /// <summary>
        /// 构造函数
        /// </summary>
        public TPFace(List<TPPoint> points)
        {
            Points = points;
        }

    }


}


namespace TPModel_gltf
{
    /// <summary>
    /// 三维点
    /// </summary>
    public class TPPoint
    {
        /// <summary>
        /// 第一个坐标
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// 第二个坐标
        /// </summary>
        public float Y { get; set; }

        /// <summary>
        /// 第三个坐标
        /// </summary>
        public float Z { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary> 
        public TPPoint() { }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        public TPPoint(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        public TPPoint(double x, double y, double z)
        {
            X = (float)x;
            Y = (float)y;
            Z = (float)z;
        }
    }


}


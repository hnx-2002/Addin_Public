namespace TPModel
{
    /// <summary>
    /// 点
    /// </summary>
    public class TPPoint
    {
        /// <summary>
        /// 
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public float Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public float Z { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        public TPPoint(float x, float y, float z)
        {
            X = x; Y = y; Z = z;
        }

    }
}

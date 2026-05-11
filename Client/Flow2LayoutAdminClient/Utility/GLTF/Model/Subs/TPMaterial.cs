namespace TPModel_gltf
{
    /// <summary>
    /// 材质
    /// </summary>
    public class TPMaterial
    {
        /// <summary>
        /// 材质编号
        /// </summary>
        public string MaterialId { get; set; }

        /// <summary>
        /// 透明度 0到100
        /// </summary>
        public int Transparency { get; set; }

        /// <summary>
        /// 颜色的红通道
        /// </summary>
        public float Red { get; set; }

        /// <summary>
        /// 颜色的绿色通道
        /// </summary>
        public float Green { get; set; }

        /// <summary>
        /// 颜色的蓝色通道
        /// </summary>
        public float Blue { get; set; }

        /// <summary>
        /// 颜色的透明通道(范围0到1)
        /// </summary> 
        public float Alpha { get; set; }

        /// <summary>
        /// 创建材质
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trans"></param>
        /// <param name="r"></param>
        /// <param name="g"></param>
        /// <param name="b"></param>
        /// <param name="a"></param>
        /// <returns></returns>
        public static TPMaterial CreateMaterial(string id,
            int trans, float r, float g, float b, float a)
        {
            var material = new TPMaterial();
            material.MaterialId = id;
            material.Transparency = trans;
            material.Red = r;
            material.Green = g;
            material.Blue = b;
            material.Alpha = a;
            return material;
        }

    }


}

using System.Collections.Generic;

namespace TPModel_gltf
{
    /// <summary>
    /// gltf 模型数据结构
    /// </summary>
    public class RootModel_gltf
    {
        /// <summary>
        /// 模型名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 版权，创建人，版本
        /// </summary>
        public TPAsset Asset { get; set; }

        /// <summary>
        /// 场景集合
        /// </summary>
        public List<TPScene> Scenes { get; set; }

        /// <summary>
        /// 材质集合
        /// </summary>
        public List<TPMaterial> Materials { get; set; }

        /// <summary>
        /// Mesh集合
        /// </summary>
        public List<TPMesh> Meshes { get; set; }

        /// <summary>
        /// 节点集合
        /// </summary>
        public List<TPNode> Nodes { get; set; }

        /// <summary>
        /// 初始化模型
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static RootModel_gltf InitModel(string name)
        {
            var model = new RootModel_gltf();
            model.Name = name;
            model.Asset = new TPAsset();
            model.Materials = new List<TPMaterial>();
            model.Scenes = new List<TPScene>();
            model.Meshes = new List<TPMesh>();
            model.Nodes = new List<TPNode>();
            return model;
        }

    }

}


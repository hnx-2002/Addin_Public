using System;

namespace TPModel_gltf
{
    /// <summary>
    /// 节点
    /// </summary>
    public class TPNode
    {
        /// <summary>
        /// Node的Id
        /// </summary>
        public Guid NodeId { get; set; }

        /// <summary>
        /// 节点名，默认Element的Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Mesh的索引
        /// </summary>
        public Guid MeshId { get; set; }

        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="name"></param>
        /// <param name="meshId"></param>
        /// <returns></returns>
        public static TPNode CreateNewNode(string name, Guid meshId)
        {
            var node = new TPNode();
            node.Name = name;
            node.MeshId = meshId;
            node.NodeId = Guid.NewGuid();
            return node;
        }
    }


}


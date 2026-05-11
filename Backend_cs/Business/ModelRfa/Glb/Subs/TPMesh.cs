using System;
using System.Collections.Generic; 

namespace TPModel
{
    /// <summary>
    /// Mesh
    /// </summary>
    public class TPMesh
    {
        /// <summary>
        /// Mesh的Id
        /// </summary>
        public Guid MeshId { get; set; } 
        /// <summary>
        /// 名称，默认一律使用ElementId
        /// </summary>
        public string Name { get; set; } 
        /// <summary>
        /// 材质编码
        /// </summary>
        public string MaterialId { get; set; } 
        /// <summary>
        /// 顶点总数
        /// </summary>
        public int PointAmount { get; set; } 
        /// <summary>
        /// 面总数
        /// </summary>
        public int FaceAmount { get; set; } 
        /// <summary>
        /// 面集合
        /// </summary>
        public List<TPFace> Faces { get; set; }

        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static TPMesh CreateNewMesh(string name)
        {
            var mesh = new TPMesh();
            mesh.Name = name;
            mesh.MeshId = Guid.NewGuid();
            mesh.Faces = new List<TPFace>();
            return mesh;
        }
         
    }


}

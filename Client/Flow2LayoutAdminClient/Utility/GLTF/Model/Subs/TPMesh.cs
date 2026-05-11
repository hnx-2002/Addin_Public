using System;
using System.Collections.Generic;

namespace TPModel_gltf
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
        /// 名称（Revit可使用ElementId）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类别
        /// </summary>
        public string Category { get; set; }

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
        /// 三角面集合
        /// </summary>
        public List<TPFace> Faces { get; set; }

        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cate"></param>
        /// <returns></returns>
        public static TPMesh InitMesh(string name, string cate)
        {
            var mesh = new TPMesh();
            mesh.MeshId = Guid.NewGuid();
            mesh.Name = name;
            mesh.Category = cate;
            mesh.MaterialId = "";
            mesh.PointAmount = 0;
            mesh.FaceAmount = 0;
            mesh.Faces = new List<TPFace>();
            return mesh;
        }

    }

}


using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SharpGLTF.Schema2;
using System.Collections.Generic; 
using System.Linq; 
using System.Numerics;

namespace TPModel
{
    /// <summary>
    /// 导出
    /// </summary>
    public static class Exporter
    {
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="model"></param> 
        public static (bool Status, byte[] Content, string Error) Export(this RootModel model)
        {
            try
            {

                #region 处理材质

                //材质键值对
                Dictionary<string, MaterialBuilder> _materials =
                    new Dictionary<string, MaterialBuilder>();

                foreach (var material in model.Materials)
                {
                    if (!_materials.ContainsKey(material.MaterialId))
                    {
                        _materials.Add(material.MaterialId, CastMaterial(material));
                    }
                }

                #endregion 处理材质

                var _model = ModelRoot.CreateModel();
                _model.Asset.Copyright = model.Asset.Copyright;
                _model.Asset.Generator = model.Asset.Generator;

                var scene1 = model.Scenes.FirstOrDefault();

                var _scene = scene1 != null
                    ? _model.UseScene(scene1.Name)
                    : _model.UseScene("Default");

                foreach (var node in model.Nodes)
                {
                    var tempMesh = model.Meshes
                        .Find(x => x.MeshId == node.MeshId);
                    if (tempMesh != null)
                    {
                        var tempMaterial = _materials[tempMesh.MaterialId];
                        var _mesh = new MeshBuilder<VertexPosition>(tempMesh.Name);
                        var prim = _mesh.UsePrimitive(tempMaterial);
                        foreach (var face in tempMesh.Faces)
                        {
                            var vps = new VertexPosition[3];
                            for (var i = 0; i < face.Points.Count; i++)
                            {
                                var p = face.Points[i];
                                vps[i] = new VertexPosition(p.X, p.Y, p.Z);
                            }
                            prim.AddTriangle(vps[0], vps[1], vps[2]);
                        }

                        var mesh = _model.CreateMeshes(_mesh)[0];
                        if (tempMesh.PointAmount > 0)
                        {
                            _scene.CreateNode(node.Name).WithMesh(mesh);
                        }
                    }
                }

                //                _model.SaveGLB(filePath + ".glb");
                //                var bytes = File.ReadAllBytes(filePath + ".glb"); 
                //#if DEBUG
                //                _model.SaveGLTF(filePath + ".gltf");
                //#else 
                //            try
                //            {
                //                File.Delete(filePath + ".glb");
                //            }
                //            catch { }
                //#endif

                var bytes = _model.WriteGLB().ToArray();

                return (true, bytes, "");
            }
            catch (System.Exception ex)
            {
                return (false, null, ex.ToString());
            }

        }


        /// <summary>
        /// 转换材质
        /// </summary>
        /// <param name="tpMaterial">TP材质</param>
        public static MaterialBuilder CastMaterial(TPMaterial tpMaterial)
        {
            MaterialBuilder m;

            if (tpMaterial.MaterialId == "Default")
            {
                m = new MaterialBuilder()
                    .WithDoubleSide(true)
                    .WithMetallicRoughnessShader()
                    .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA,
                                      new Vector4(0.5f, 0.5f, 0.5f, 1))
                    //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.MetallicFactor, 0.0)
                    //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.RoughnessFactor, 0.0)
                    .WithMetallicRoughness(0.0f, 0.0f)
                    ;
            }
            else
            {
                if (tpMaterial.Transparency != 0) //透明度不是0则
                {
                    m = new MaterialBuilder()
                        .WithAlpha(SharpGLTF.Materials.AlphaMode.BLEND)
                        .WithDoubleSide(true)
                        .WithMetallicRoughnessShader()
                        .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA,
                                          GetVector4ByTPMaterial(tpMaterial))
                        //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.MetallicFactor, 0.0)
                        //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.RoughnessFactor, 0.0)
                        .WithMetallicRoughness(0.0f, 0.0f)
                        ;
                }
                else
                {
                    m = new MaterialBuilder()
                        .WithDoubleSide(true)
                        .WithMetallicRoughnessShader()
                        .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA,
                                          GetVector4ByTPMaterial(tpMaterial))
                        //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.MetallicFactor, 0.0)
                        //.WithChannelParam(KnownChannel.MetallicRoughness, KnownProperty.RoughnessFactor, 0.0)
                        .WithMetallicRoughness(0.0f, 0.0f)
                        ;
                }
            }

            //m.UseChannel("MetallicRoughness");
            m.UseChannel(KnownChannel.MetallicRoughness);

            return m;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tpMaterial"></param>
        /// <returns></returns>
        public static Vector4 GetVector4ByTPMaterial(TPMaterial tpMaterial)
        {
            return new Vector4(
                tpMaterial.Red,
                tpMaterial.Green,
                tpMaterial.Blue,
                tpMaterial.Alpha);
        }
    }
}
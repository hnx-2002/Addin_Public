using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.IO;

namespace TPModel_gltf
{
    /// <summary>
    /// 
    /// </summary>
    public class GlbExportContext : IExportContext
    {
        /// <summary>
        /// 坐标系类型
        /// </summary>
        public static CoordinateTypeEnum CurrentOordinateType;

        /// <summary>
        /// 根节点模型
        /// </summary>
        public RootModel_gltf _model;
        private TPScene _scene;  //场景 
        private TPMesh _mesh; //三角网
        private TPMaterial _material; //材质 
        private List<TPMaterial> _materials = new List<TPMaterial>(); //材质集合

        private Stack<Document> _documentStack = new Stack<Document>();         //文档栈
        private Stack<Transform> _transformationStack = new Stack<Transform>(); //变换矩阵栈

        //调试记录
        private List<string> DebugList = new List<string>();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="coordinate"></param>
        public GlbExportContext(Document doc, CoordinateTypeEnum coordinate)
        {
            CurrentOordinateType = coordinate;
            _documentStack.Push(doc);                       //构造时进栈
            _transformationStack.Push(Transform.Identity);  //
        }

        /// <summary>
        /// 当前文档，返回栈顶
        /// </summary>
        private Document CurrentDocument
        {
            get
            {
                return _documentStack.Peek();
            }
        }

        /// <summary>
        /// 当前矩阵变换，返回栈顶
        /// </summary>
        private Transform CurrentTransform
        {
            get
            {
                return _transformationStack.Peek();
            }
        }


        /// <summary>
        /// 接口实现
        /// </summary>
        public bool Start()
        {
            DebugList = new List<string>();

            _material = TPMaterial.CreateMaterial("Default", 100, 0.5f, 0.5f, 0.5f, 1);
            _materials.Add(_material);

            var fileName = string.IsNullOrEmpty(CurrentDocument.PathName)
                ? "TPModel"
                : Path.GetFileNameWithoutExtension(CurrentDocument.PathName);

            _model = RootModel_gltf.InitModel(fileName);

            _scene = TPScene.InitScene("Default");
            _model.Scenes.Add(_scene);

            return true;
        }

        /// <summary>
        /// 接口实现
        /// </summary>
        public void Finish()
        {
            _model.Materials = _materials;
        }

        /// <summary>
        /// 接口实现
        /// </summary>
        public bool IsCanceled()
        {
            return false;
        }

        /// <summary>
        /// 接口实现 处理构件开始
        /// 自定义导出时，枚举用于处理渲染节点的动作
        /// </summary>
        public RenderNodeAction OnElementBegin(ElementId elementId)
        {
            var cateTest = GLBTool.CheckElementCategory(CurrentDocument, elementId);
            if (!cateTest)
            {
                return RenderNodeAction.Skip;
            }

            var bbox = CurrentDocument.GetElement(elementId)
                .get_BoundingBox(CurrentDocument.ActiveView);
            if (bbox == null)
            {
                return RenderNodeAction.Skip;
            }

            string cate = "";
            try
            {
                var cateElem = CurrentDocument.GetElement(elementId);
                var cateInt = cateElem.Category.Id.IntegerValue;
                cate = ((BuiltInCategory)cateInt).ToString();
            }
            catch { }

            _mesh = TPMesh.InitMesh(elementId.IntegerValue.ToString(), cate);

            return RenderNodeAction.Proceed;
        }

        /// <summary>
        /// 接口实现 处理构件结束
        /// </summary>
        public void OnElementEnd(ElementId elementId)
        {
            //一个模型组装完毕（就是一个材质的单个模型） 
            var cateTest = GLBTool.CheckElementCategory(CurrentDocument, elementId);
            if (!cateTest)
            {
                return;
            }

            string elemName = CurrentDocument.GetElement(elementId).Name;
            if (_mesh.FaceAmount > 0)
            {
                _model.Meshes.Add(_mesh);
                var node = TPNode.CreateNewNode(elemName, _mesh.MeshId);
                _model.Nodes.Add(node);
                _scene.NodeIds.Add(node.NodeId);
            }
        }

        /// <summary>
        /// 接口实现 处理面开始
        /// </summary>
        public RenderNodeAction OnFaceBegin(FaceNode node)
        {
            return RenderNodeAction.Proceed;
        }

        /// <summary>
        /// 接口实现 处理面结束
        /// </summary>
        public void OnFaceEnd(FaceNode node)
        {
        }

        /// <summary>
        /// 接口实现  处理实例开始
        /// Instance会有矩阵变换问题，系统族没有
        /// </summary>
        public RenderNodeAction OnInstanceBegin(InstanceNode node)
        {
            //对构件进行矩阵变换，并进栈
            var nodeTrans = node.GetTransform();
            _transformationStack.Push(CurrentTransform.Multiply(nodeTrans));

            return RenderNodeAction.Proceed;
        }

        /// <summary>
        /// 接口实现  处理实例结束
        /// </summary>
        public void OnInstanceEnd(InstanceNode node)
        {
            //出栈
            _transformationStack.Pop();
        }

        /// <summary>
        /// 接口实现  处理光开始
        /// </summary>
        public void OnLight(LightNode node)
        {
        }

        /// <summary>
        /// 接口实现  处理链接开始
        /// 这里直接将链接文件进栈了，其实实际应该不管
        /// </summary>
        public RenderNodeAction OnLinkBegin(LinkNode node)
        {
            return RenderNodeAction.Skip;
        }

        /// <summary>
        /// 接口实现  处理链接结束
        /// </summary>
        public void OnLinkEnd(LinkNode node)
        {
        }

        /// <summary>
        /// 接口实现  处理材质开始
        /// </summary>
        public void OnMaterial(MaterialNode node)
        {
            //一个模型一个面都调用一次
            ElementId id = node.MaterialId;
            if (ElementId.InvalidElementId != id)
            {
                Element m = CurrentDocument.GetElement(id);
                //处理没有 唯一ID的问题
                bool flag = GLBTool.ContainProperty(m, "UniqueId");
                if (flag)
                {
                    var find = _materials.Find(x => x.MaterialId == m.UniqueId);
                    if (find == null)
                    {
                        Material material = CurrentDocument.GetElement(m.UniqueId) as Material;
                        _materials.Add(GLBTool.MaterialCast(material));
                    }

                    _material = _materials.Find(x => x.MaterialId == m.UniqueId);
                }
                else
                {
                    _material = _materials.Find(x => x.MaterialId == "Default");
                }
            }
            else
            {
                _material = _materials.Find(x => x.MaterialId == "Default");
            }

        }

        /// <summary>
        /// 接口实现  处理三角网开始
        /// </summary>
        public void OnPolymesh(PolymeshTopology node)
        {
            try
            {
                _mesh.PointAmount = node.NumberOfPoints; //点数
                _mesh.FaceAmount = node.NumberOfFacets;  //面数
                _mesh.MaterialId = _material.MaterialId; //材质Id

                IList<XYZ> vertices = node.GetPoints();  //返回所有点
                IList<XYZ> normals = node.GetNormals();  //返回所有法向量

                //DistributionOfNormals指示沿镶嵌多边形网格曲面的法向量分布。
                DistributionOfNormals distrib = node.DistributionOfNormals;

                var points = new List<TPPoint>();

                XYZ point;
                Transform curTrans = CurrentTransform;
                for (int i = 0; i < _mesh.PointAmount; i++)
                {
                    point = curTrans.OfPoint(node.GetPoint(i)); //得到矩阵变换后的点 

                    if (CurrentOordinateType == CoordinateTypeEnum.Threejs)
                    {
                        points.Add(new TPPoint((float)point.Y, (float)point.Z, (float)point.X));
                    }
                    else if (CurrentOordinateType == CoordinateTypeEnum.Origin)
                    {
                        points.Add(new TPPoint((float)point.X, (float)point.Y, (float)point.Z));
                    }
                    else
                    {
                        points.Add(new TPPoint((float)point.X, (float)point.Y, (float)point.Z));
                    }
                }

                PolymeshFacet polyMF;
                for (int i = 0; i < _mesh.FaceAmount; i++)
                {
                    polyMF = node.GetFacet(i);

                    var pointList = new List<TPPoint>();
                    pointList.Add(points[polyMF.V1]);
                    pointList.Add(points[polyMF.V2]);
                    pointList.Add(points[polyMF.V3]);

                    var tpface = new TPFace(pointList);
                    _mesh.Faces.Add(tpface);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
        }

        /// <summary>
        /// 接口实现 不处理RPC模型
        /// </summary>
        public void OnRPC(RPCNode node)
        {
        }

        /// <summary>
        /// 接口实现  视图处理开始
        /// </summary>
        public RenderNodeAction OnViewBegin(ViewNode node)
        {
            //0到15 默认8 级别越小减面的程度越高，最优是0最低是15总共份16级
            //SolidOrShellTessellationControls.LevelOfDetail曲面细分着色器控制lod范围0到1；
            //ViewNode.LevelOfDetail是视图将呈现的详细程度，取值范围[0,15]Revit将在细分面时使用建议的详细程度； 
            //否则，它将使用基于输出分辨率的默认算法。
            //如果要求明确的细节级别（即正值），则使用接近有效范围中间值的值会产生非常合理的细分。 Revit使用级别8作为其“正常” LoD。
            //对于face.Triangulate(precision) 详细程度。 其范围是从0到1。0是最低的详细级别，而1是最高的详细级别。 

            return RenderNodeAction.Proceed;
        }

        /// <summary>
        /// 接口实现  处理视图结束
        /// </summary>
        public void OnViewEnd(ElementId elementId)
        {
        }

    }
}

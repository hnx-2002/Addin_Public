using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye05_GeometryInfo
    {
        [EyeMethod("获取元素几何信息", "获取元素几何信息", "注意：需要提供有效的元素ID")]
        public static GeometryElement GetElementGeometry(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            GeometryElement geometryElement = null;
            try
            {
                geometryElement = element.get_Geometry(new Options());
            }
            catch { }

            return geometryElement;
        }

        [EyeMethod("获取元素边界框", "获取元素边界框", "注意：需要提供有效的元素ID")]
        public static BoundingBoxXYZ GetElementBounds(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            return element.get_BoundingBox(null);
        }

        [EyeMethod("获取元素位置", "获取元素位置", "注意：需要提供有效的元素ID")]
        public static Location GetElementLocation(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            return element.Location;
        }

        [EyeMethod("获取元素旋转角度", "获取元素旋转角度", "注意：仅适用于有LocationPoint的元素")]
        public static double GetElementRotation(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return 0.0;

            LocationPoint locPoint = element.Location as LocationPoint;
            if (locPoint != null)
            {
                return locPoint.Rotation;
            }

            return 0.0;
        }

        //[EyeMethod("获取元素变换矩阵", "获取元素变换矩阵", "注意：需要提供有效的元素ID")]
        //public static Transform GetElementTransform(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return null;

        //    return element .GetTransform();
        //}

        //[EyeMethod("获取元素可见性", "获取元素在视图中的可见性", "注意：需要提供有效的元素ID和视图ID")]
        //public static bool GetElementVisibility(Document doc, int element_id, int view_id)
        //{
        //    ElementId elemId = new ElementId(element_id);
        //    Element element = doc.GetElement(elemId);

        //    ElementId viewElemId = new ElementId(view_id);
        //    View view = doc.GetElement(viewElemId) as View;

        //    if (element == null || view == null)
        //        return false;

        //    // 检查元素是否在视图中可见
        //    return view.CanElementBeSeen(element);
        //}

        //[EyeMethod("获取元素材质ID", "获取元素使用的材质ID", "注意：需要提供有效的元素ID")]
        //public static List<string> GetElementMaterialIds(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return new List<string>();

        //    List<string> materialIds = new List<string>();

        //    // 获取元素的材质参数
        //    Parameter materialParam = element.get_Parameter(BuiltInParameter.ELEM_MATERIAL_ID_PARAM);
        //    if (materialParam != null && materialParam.HasValue)
        //    {
        //        materialIds.Add(materialParam.AsElementId().ToString());
        //    }

        //    // 对于复合结构元素，获取所有材质
        //    if (element is HostObject)
        //    {
        //        HostObject hostObj = element as HostObject;
        //        CompoundStructure structure = hostObj.GetCompoundStructure();
        //        if (structure != null)
        //        {
        //            for (int i = 0; i < structure.LayerCount; i++)
        //            {
        //                ElementId matId = structure.GetMaterialId(i);
        //                if (matId != ElementId.InvalidElementId)
        //                {
        //                    materialIds.Add(matId.ToString());
        //                }
        //            }
        //        }
        //    }

        //    return materialIds;
        //}

        [EyeMethod("获取元素实体", "获取元素的实体", "注意：需要提供有效的元素ID")]
        public static List<Solid> GetElementSolids(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<Solid>();

            List<Solid> solids = new List<Solid>();

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        Solid solid = geomObj as Solid;
                        if (solid != null && solid.Volume > 0)
                        {
                            solids.Add(solid);
                        }
                        else if (geomObj is GeometryInstance)
                        {
                            GeometryInstance geomInstance = geomObj as GeometryInstance;
                            GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                            foreach (GeometryObject instanceObj in instanceGeometry)
                            {
                                Solid instanceSolid = instanceObj as Solid;
                                if (instanceSolid != null && instanceSolid.Volume > 0)
                                {
                                    solids.Add(instanceSolid);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            return solids;
        }

        [EyeMethod("获取元素面", "获取元素的面", "注意：需要提供有效的元素ID")]
        public static List<Face> GetElementFaces(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<Face>();

            List<Face> faces = new List<Face>();

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        CollectFaces(geomObj, faces);
                    }
                }
            }
            catch { }

            return faces;
        }

        [EyeMethod("获取元素边", "获取元素的边", "注意：需要提供有效的元素ID")]
        public static List<Edge> GetElementEdges(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<Edge>();

            List<Edge> edges = new List<Edge>();

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        CollectEdges(geomObj, edges);
                    }
                }
            }
            catch { }

            return edges;
        }

        [EyeMethod("获取元素顶点", "获取元素的顶点", "注意：需要提供有效的元素ID")]
        public static List<XYZ> GetElementVertices(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<XYZ>();

            List<XYZ> vertices = new List<XYZ>();

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        CollectVertices(geomObj, vertices);
                    }
                }
            }
            catch { }

            return vertices;
        }

        [EyeMethod("获取元素中心点", "获取元素中心点", "注意：需要提供有效的元素ID")]
        public static XYZ GetElementCenterPoint(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            BoundingBoxXYZ bounds = element.get_BoundingBox(null);
            if (bounds != null)
            {
                return (bounds.Min + bounds.Max) / 2;
            }

            return null;
        }

        [EyeMethod("获取元素体积", "获取元素体积", "注意：需要提供有效的元素ID")]
        public static double GetElementVolume(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return 0.0;

            double volume = 0.0;

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        volume += CalculateVolume(geomObj);
                    }
                }
            }
            catch { }

            return volume;
        }

        [EyeMethod("获取元素面积", "获取元素面积", "注意：需要提供有效的元素ID")]
        public static double GetElementArea(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return 0.0;

            double area = 0.0;

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        area += CalculateArea(geomObj);
                    }
                }
            }
            catch { }

            return area;
        }

        [EyeMethod("获取元素长度", "获取元素长度", "注意：仅适用于有线形长度参数的元素")]
        public static double GetElementLength(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return 0.0;

            // 对于线和墙等线性元素，获取长度
            Parameter lengthParam = element.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
            if (lengthParam != null && lengthParam.HasValue)
            {
                return lengthParam.AsDouble();
            }

            return 0.0;
        }

        [EyeMethod("获取元素周长", "获取元素周长", "注意：需要提供有效的元素ID")]
        public static double GetElementPerimeter(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return 0.0;

            double perimeter = 0.0;

            try
            {
                GeometryElement geometryElement = element.get_Geometry(new Options());
                if (geometryElement != null)
                {
                    foreach (GeometryObject geomObj in geometryElement)
                    {
                        perimeter += CalculatePerimeter(geomObj);
                    }
                }
            }
            catch { }

            return perimeter;
        }

        [EyeMethod("获取元素交点", "获取两元素的交点", "注意：此方法目前返回空列表，未实现具体逻辑")]
        public static List<XYZ> GetElementIntersections(Document doc, int element_id1, int element_id2)
        {
            ElementId id1 = new ElementId(element_id1);
            Element element1 = doc.GetElement(id1);

            ElementId id2 = new ElementId(element_id2);
            Element element2 = doc.GetElement(id2);

            if (element1 == null || element2 == null)
                return new List<XYZ>();

            // TODO
            // 这里简化实现，实际应用中需要更复杂的几何相交计算
            return new List<XYZ>();
        }

        /// <summary>
        /// 辅助方法：收集面
        /// </summary>
        /// <param name="geomObj"></param>
        /// <param name="faces"></param>
        private static void CollectFaces(GeometryObject geomObj, List<Face> faces)
        {
            Solid solid = geomObj as Solid;
            if (solid != null && solid.Faces.Size > 0)
            {
                foreach (Face face in solid.Faces)
                {
                    faces.Add(face);
                }
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    CollectFaces(instanceObj, faces);
                }
            }
        }

        /// <summary>
        /// 辅助方法：收集边
        /// </summary>
        /// <param name="geomObj"></param>
        /// <param name="edges"></param>
        private static void CollectEdges(GeometryObject geomObj, List<Edge> edges)
        {
            Solid solid = geomObj as Solid;
            if (solid != null && solid.Edges.Size > 0)
            {
                foreach (Edge edge in solid.Edges)
                {
                    edges.Add(edge);
                }
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    CollectEdges(instanceObj, edges);
                }
            }
        }
         
        /// <summary>
        /// 辅助方法：收集顶点
        /// </summary>
        /// <param name="geomObj"></param>
        /// <param name="vertices"></param>
        private static void CollectVertices(GeometryObject geomObj, List<XYZ> vertices)
        {
            Solid solid = geomObj as Solid;
            if (solid != null && solid.Edges.Size > 0)
            {
                foreach (Edge edge in solid.Edges)
                {
                    Curve curve = edge.AsCurve();
                    vertices.Add(curve.GetEndPoint(0));
                    vertices.Add(curve.GetEndPoint(1));
                }
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    CollectVertices(instanceObj, vertices);
                }
            }
        }
         
        /// <summary>
        /// 辅助方法：计算体积
        /// </summary>
        /// <param name="geomObj"></param>
        /// <returns></returns>
        private static double CalculateVolume(GeometryObject geomObj)
        {
            double volume = 0.0;

            Solid solid = geomObj as Solid;
            if (solid != null)
            {
                volume += solid.Volume;
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    volume += CalculateVolume(instanceObj);
                }
            }

            return volume;
        }

        /// <summary>
        /// 辅助方法：计算面积
        /// </summary>
        /// <param name="geomObj"></param>
        /// <returns></returns>
        private static double CalculateArea(GeometryObject geomObj)
        {
            double area = 0.0;

            Solid solid = geomObj as Solid;
            if (solid != null)
            {
                foreach (Face face in solid.Faces)
                {
                    area += face.Area;
                }
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    area += CalculateArea(instanceObj);
                }
            }

            return area;
        }

        /// <summary>
        /// 辅助方法：计算周长
        /// </summary>
        /// <param name="geomObj"></param>
        /// <returns></returns>
        private static double CalculatePerimeter(GeometryObject geomObj)
        {
            double perimeter = 0.0;

            Solid solid = geomObj as Solid;
            if (solid != null)
            {
                foreach (Edge edge in solid.Edges)
                {
                    perimeter += edge.AsCurve().Length;
                }
            }
            else if (geomObj is GeometryInstance)
            {
                GeometryInstance geomInstance = geomObj as GeometryInstance;
                GeometryElement instanceGeometry = geomInstance.GetInstanceGeometry();
                foreach (GeometryObject instanceObj in instanceGeometry)
                {
                    perimeter += CalculatePerimeter(instanceObj);
                }
            }

            return perimeter;
        }
    }
}

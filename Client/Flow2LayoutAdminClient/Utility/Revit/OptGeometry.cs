using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    internal class OptGeometry
    {
        /// <summary>
        /// 获取族实例的所有平面
        /// </summary>
        /// <param name="ins"></param>
        /// <returns></returns>
        public static List<PlanarFace> GetInstanceFaces(FamilyInstance ins)
        {
            var allFaces = new List<PlanarFace>();
            var geo = ins.get_Geometry(new Options()
            {
                ComputeReferences = true,
                DetailLevel = ViewDetailLevel.Fine
            });
            foreach (var item in geo)
            {
                var geoInstance = item as GeometryInstance;
                var solInstance = item as Solid;
                if (solInstance != null)
                {
                    foreach (var item1 in solInstance.Faces)
                    {
                        if (item1 is PlanarFace planarFace)
                        {
                            allFaces.Add(planarFace);
                        }
                    }
                }
                else
                {
                    if (geoInstance != null)
                    {
                        foreach (var item2 in geoInstance.GetInstanceGeometry())
                        {
                            if (item2 as Solid != null)
                            {
                                foreach (var item3 in (item2 as Solid).Faces)
                                {
                                    if (item3 is PlanarFace planarFace)
                                    {
                                        allFaces.Add(planarFace);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return allFaces;
        }

        /// <summary>
        /// 获取族实例外扩一段距离的新包围盒的outline
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="instance"></param>
        /// <param name="biggerExt">公制长度</param>
        /// <returns></returns>
        public static Outline GetBiggerBoundingBoxOutline(
            Document doc, FamilyInstance instance, double biggerExt)
        {
            var view3d = doc.ActiveView;
            // 获取族实例的包围盒
            BoundingBoxXYZ boundingBox = instance.get_BoundingBox(view3d);
            if (boundingBox == null)
            {
                return null;

            }

            //转换为英尺
            double tolerance = biggerExt.ToBritish();

            var min_new = new XYZ(
                boundingBox.Min.X - tolerance,
                boundingBox.Min.Y - tolerance,
                boundingBox.Min.Z - tolerance);

            var max_new = new XYZ(
                boundingBox.Max.X + tolerance,
                boundingBox.Max.Y + tolerance,
                boundingBox.Max.Z + tolerance);

            var outline = new Outline(min_new, max_new);
            return outline;
        }

        /// <summary>
        /// 找起始面向量
        /// </summary>
        /// <param name="familyInstance"></param>
        /// <returns></returns>
        public static XYZ FindStartDirection(FamilyInstance familyInstance)
        {
            try
            {
                //handOrientation
                var handOrientation = familyInstance.HandOrientation;
                //facingOrientation
                var facingOrientation = familyInstance.FacingOrientation;

                //起始面法向量
                return handOrientation.CrossProduct(facingOrientation).Negate();

            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>
        /// 找起始点坐标
        /// 该方法有硬编码，主要适配工艺非标构件
        /// </summary>
        /// <param name="familyInstance"></param>
        /// <param name="startDirection"></param>
        /// <returns></returns>
        public static XYZ FindStartPoint(FamilyInstance familyInstance, XYZ startDirection)
        {
            try
            {
                LocationPoint locationPoint = familyInstance.Location as LocationPoint;
                //基点
                var origin = locationPoint.Point;
                //偏移（mm）
                var offset = OptParas.GetParaMetricDoubleVal(familyInstance, "偏移");
                //翻转（1→是，0→否）
                var whetherOverturn = 0;
                var tempWhetherOverturn = familyInstance.LookupParameter("翻转");
                if (tempWhetherOverturn != null)
                {
                    whetherOverturn = tempWhetherOverturn.AsInteger();
                }
                //偏移方向向量
                var vector3OffsetDirection = XYZ.Zero;
                //不翻转
                if (whetherOverturn == 0)
                {
                    vector3OffsetDirection = startDirection;
                }
                //翻转
                else if (whetherOverturn == 1)
                {
                    vector3OffsetDirection = startDirection.Negate();
                }
                //单位向量
                var vector3OriginDirectionUnit = vector3OffsetDirection.Normalize();
                //实际向量
                var vector3OriginDirectionActual = vector3OriginDirectionUnit.Multiply(offset.ToBritish());
                //起点坐标
                var startPoint = origin.Add(vector3OriginDirectionActual);

                return startPoint;
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>
        /// 找末尾面向量及末尾点
        /// </summary>
        /// <param name="pnInstance">非标族</param>
        /// <returns></returns>
        public static List<PlanarFace> FindPNEndFaces(FamilyInstance pnInstance)
        {
            var res = new List<PlanarFace>();
            try
            {
                var geo = pnInstance.get_Geometry(new Options()
                {
                    ComputeReferences = true,
                    DetailLevel = ViewDetailLevel.Fine
                });
                foreach (var item in geo)
                {
                    var geoInstance = item as GeometryInstance;
                    var solInstance = item as Solid;
                    if (solInstance != null)
                    {
                        foreach (var item1 in solInstance.Faces)
                        {
                            if (item1 is PlanarFace pf && pf.IsTwoSided)
                            {
                                res.Add(pf);
                            }
                        }
                    }
                    else
                    {
                        if (geoInstance != null)
                        {
                            foreach (var item2 in geoInstance.GetInstanceGeometry())
                            {
                                if (item2 as Solid != null)
                                {
                                    foreach (var item3 in (item2 as Solid).Faces)
                                    {
                                        if (item3 is PlanarFace pf && pf.IsTwoSided)
                                        {
                                            res.Add(pf);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString(), "找末尾面向量及末尾点错误");
            }
            //防积灰弯头去除两个矩形面
            if (pnInstance.Symbol.Family.Name == "非标_圆_19防积灰弯头")
            {
                var newPf = new List<PlanarFace>();
                foreach (var pf in res)
                {
                    var isArc = true;
                    var curveLoops = pf.GetEdgesAsCurveLoops();
                    foreach (var curveLoop in curveLoops)
                    {
                        foreach (var curve in curveLoop)
                        {
                            if (curve as Line != null)
                            {
                                isArc = false;
                                break;
                            }
                        }
                        if (isArc == false)
                        {
                            break;
                        }
                    }
                    if (isArc)
                    {
                        newPf.Add(pf);
                    }
                }
                return newPf;
            }
            else
            {
                return res;
            }

        }

        /// <summary>
        /// 按照面的轮廓转化准锚点集合_圆形
        /// </summary>
        /// <param name="loopArcs">弧线轮廓集合</param> 
        /// <returns>status,msg,中心点，直径</returns>
        public static (bool, string, XYZ, double) TransLoopsToAnchor_Circle(List<Arc> loopArcs)
        {
            //var resAnceors = new List<Model02_anchor>();
            var searchCount = loopArcs.Count;
            var queArcs = new Queue<Arc>(loopArcs);
            while (queArcs.Count > 0 && searchCount > 0)
            {
                bool isStartArcComposeCircle = false;
                var startArc = queArcs.Dequeue();
                var targetArc = startArc;
                searchCount--;
                var curCircle = new List<Arc> { startArc }; //用于收集startArc匹配成的圆形
                while (queArcs.Count > 0 && searchCount > 0)
                {
                    var curArc = queArcs.Dequeue();
                    searchCount--;
                    if (OptGeometry.IsTailConnectedHead(targetArc, curArc))
                    {
                        curCircle.Add(curArc);
                        //判断最后一条直线的尾巴是否与第一条直线的头相连，是→形成闭合矩形
                        if (OptGeometry.IsTailConnectedHead(curArc, startArc))
                        {
                            isStartArcComposeCircle = true;
                            var diameter = startArc.Radius.ToMetric() * 2.0;
                            return (true, "OK", startArc.Center, diameter);
                        }
                        targetArc = curArc;
                    }
                    else
                    {
                        queArcs.Enqueue(curArc);
                    }
                }

                if (!isStartArcComposeCircle)
                {
                    return (false, "未找到匹配的圆形", null, -1);
                }
            }
            return (false, "跳出循环", null, -1);
        }

        /// <summary>
        /// 按照面的轮廓转化准锚点集合_矩形
        /// </summary>
        /// <param name="loopLines">直线轮廓集合</param>
        /// <param name="faceNormal"></param>
        /// <param name="rfaId"></param>
        /// <returns></returns>
        public static (bool, string, XYZ, double, double) TransLoopsToAnchor_Rect(List<Line> loopLines)
        {
            var searchCount = loopLines.Count;
            var queLines = new Queue<Line>(loopLines);
            while (queLines.Count > 0 && searchCount > 0)
            {
                bool isStartLineComposeRect = false;
                var startLine = queLines.Dequeue();
                var targetLine = startLine;
                searchCount--;
                var curRect = new List<Line> { startLine }; //用于收集startLine匹配成的矩形
                while (queLines.Count > 0 && searchCount > 0)
                {
                    var curLine = queLines.Dequeue();
                    searchCount--;
                    if (OptGeometry.IsTailConnectedHead(targetLine, curLine))
                    {
                        curRect.Add(curLine);
                        //判断最后一条直线的尾巴是否与第一条直线的头相连，是→形成闭合矩形
                        if (OptGeometry.IsTailConnectedHead(curLine, startLine) &&
                            curRect.Count == 4)
                        {
                            isStartLineComposeRect = true;
                            var recCenter = OptGeometry.GetRecCenter(curRect);
                            curRect = curRect.OrderBy(x => x.Length).ToList();
                            var length = curRect.Last().Length.ToMetric();
                            var width = curRect.First().Length.ToMetric();

                            return (true, "OK", recCenter, length, width);
                        }
                        targetLine = curLine;
                    }
                    else
                    {
                        queLines.Enqueue(curLine);
                    }
                }
                if (!isStartLineComposeRect)
                {
                    return (false, "未找到匹配的矩形", null, -1, -1);
                }
            }
            return (false, "跳出循环", null, -1, -1);
        }

        /// <summary>
        /// 按照面的轮廓转化准锚点集合_椭圆形
        /// </summary>
        /// <param name="loopEllipses">椭圆轮廓集合</param>
        /// <param name="faceNormal"></param>
        /// <param name="rfaId"></param>
        /// <returns></returns>
        public static (bool, string, XYZ, double, double) TransLoopsToAnchor_Ellipse(List<Ellipse> loopEllipses)
        {
            var searchCount = loopEllipses.Count;
            var queEllipses = new Queue<Ellipse>(loopEllipses);
            while (queEllipses.Count > 0 && searchCount > 0)
            {
                bool isStartEllipseComposeCircle = false;
                var startEllipse = queEllipses.Dequeue();
                searchCount--;
                while (queEllipses.Count > 0 && searchCount > 0)
                {
                    var curEllipse = queEllipses.Dequeue();
                    searchCount--;
                    if (OptGeometry.IsCircle(startEllipse, curEllipse))
                    {
                        isStartEllipseComposeCircle = true;
                        var radiusX = startEllipse.RadiusX.ToMetric();
                        var radiusY = startEllipse.RadiusY.ToMetric();

                        return (true, "OK", startEllipse.Center, radiusX, radiusY);
                    }
                    else
                    {
                        queEllipses.Enqueue(curEllipse);
                    }
                }
                if (!isStartEllipseComposeCircle)
                {
                    return (false, "未找到匹配的矩形", null, -1, -1);
                }
            }
            return (false, "跳出循环", null, -1, -1);
        }



        /// <summary>
        /// 检查曲线1的尾是否与曲线2的头相连
        /// </summary>
        /// <param name="curve1"></param>
        /// <param name="curve2"></param>
        /// <param name="tolerance">坐标比较公差</param>
        /// <returns>是否相连</returns>
        public static bool IsTailConnectedHead(Curve curve1, Curve curve2, double tolerance = 1E-9)
        {
            XYZ targetCurveEnd = curve1.GetEndPoint(1);
            XYZ curCurveStart = curve2.GetEndPoint(0);

            // 检查当前曲线的起点是否与现有曲线的起点或终点重合
            if (targetCurveEnd.IsAlmostEqualTo(curCurveStart, tolerance))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取多边形的中心
        /// </summary>
        /// <param name="lines"></param>
        /// <returns></returns>
        public static XYZ GetRecCenter(List<Line> lines)
        {
            double xSum = 0;
            double ySum = 0;
            double zSum = 0;
            foreach (Line line in lines)
            {
                var sp = line.GetEndPoint(0);
                xSum += sp.X;
                ySum += sp.Y;
                zSum += sp.Z;
            }
            var center = new XYZ(xSum / lines.Count, ySum / lines.Count, zSum / lines.Count);
            return center;
        }


        /// <summary>
        /// 检查两曲线是否组成圆形/椭圆形
        /// </summary>
        /// <param name="targetCurve">目标曲线</param>
        /// <param name="curCurve">要比对的曲线</param>
        /// <param name="tolerance">坐标比较公差</param>
        /// <returns>是否相连</returns>
        public static bool IsCircle(Curve targetCurve, Curve curCurve, double tolerance = 1E-9)
        {
            XYZ targetCurveStart = targetCurve.GetEndPoint(0);
            XYZ targetCurveEnd = targetCurve.GetEndPoint(1);

            XYZ curCurveStart = curCurve.GetEndPoint(0);
            XYZ curCurveEnd = curCurve.GetEndPoint(1);

            // 检查当前曲线的起点是否与现有曲线的起点或终点重合
            if (targetCurveStart.IsAlmostEqualTo(curCurveEnd, tolerance) &&
                targetCurveEnd.IsAlmostEqualTo(curCurveStart, tolerance))
            {
                return true;
            }
            return false;
        }


        /// <summary>
        /// 判断两个向量是否平行
        /// </summary>
        /// <param name="v1"></param>
        /// <param name="v2"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public static bool IsParallel(XYZ v1, XYZ v2, double tolerance = 1E-9)
        {
            var crossProduct = v1.CrossProduct(v2);
            return crossProduct.IsAlmostEqualTo(XYZ.Zero, tolerance);
        }

        /// <summary>
        /// 从几何体计算包围盒（备用方法）
        /// </summary>
        public static BoundingBoxXYZ GetBoundingBoxFromGeometry(FamilyInstance ins)
        {
            BoundingBoxXYZ bbox = new BoundingBoxXYZ();
            bbox.Min = new XYZ(double.MaxValue, double.MaxValue, double.MaxValue);
            bbox.Max = new XYZ(double.MinValue, double.MinValue, double.MinValue);

            Options options = new Options();
            GeometryElement geomElement = ins.get_Geometry(options);

            if (geomElement != null)
            {
                foreach (GeometryObject geomObj in geomElement)
                {
                    if (geomObj is Solid solid && solid.Volume > 0)
                    {
                        BoundingBoxXYZ solidBBox = solid.GetBoundingBox();
                        Transform transform = solidBBox.Transform;

                        XYZ[] corners = new XYZ[]
                        {
                    solidBBox.Min,
                    new XYZ(solidBBox.Max.X, solidBBox.Min.Y, solidBBox.Min.Z),
                    new XYZ(solidBBox.Min.X, solidBBox.Max.Y, solidBBox.Min.Z),
                    new XYZ(solidBBox.Min.X, solidBBox.Min.Y, solidBBox.Max.Z),
                    new XYZ(solidBBox.Max.X, solidBBox.Max.Y, solidBBox.Min.Z),
                    new XYZ(solidBBox.Max.X, solidBBox.Min.Y, solidBBox.Max.Z),
                    new XYZ(solidBBox.Min.X, solidBBox.Max.Y, solidBBox.Max.Z),
                    solidBBox.Max
                        };

                        foreach (XYZ corner in corners)
                        {
                            XYZ worldPoint = transform.OfPoint(corner);
                            bbox.Min = new XYZ(
                                Math.Min(bbox.Min.X, worldPoint.X),
                                Math.Min(bbox.Min.Y, worldPoint.Y),
                                Math.Min(bbox.Min.Z, worldPoint.Z)
                            );
                            bbox.Max = new XYZ(
                                Math.Max(bbox.Max.X, worldPoint.X),
                                Math.Max(bbox.Max.Y, worldPoint.Y),
                                Math.Max(bbox.Max.Z, worldPoint.Z)
                            );
                        }
                    }
                }
            }

            // 如果几何体计算失败，使用原点位置
            if (bbox.Min.X == double.MaxValue)
            {
                LocationPoint locPoint = ins.Location as LocationPoint;
                if (locPoint != null)
                {
                    XYZ point = locPoint.Point;
                    double offset = 5.0; // 默认5英尺偏移
                    bbox.Min = point - new XYZ(offset, offset, offset);
                    bbox.Max = point + new XYZ(offset, offset, offset);
                }
            }

            return bbox;
        }
    }
}

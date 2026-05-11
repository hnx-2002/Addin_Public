using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 族锚点方法
    /// </summary>
    internal class FunAnchor
    {
        /// <summary>
        /// 三维视图中，获取指定设备实例的锚点
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="eqInstance"></param>
        /// <param name="rfaId"></param>
        /// <returns></returns>
        public static List<Model02_anchor> GetAnchors(Document doc, FamilyInstance eqInstance, Guid rfaId)
        {
            //获取干涉非标组件
            var intersectInstences = GetElementsByBoundingBox(doc, eqInstance, ConstParas.AnchorExtend);

            //获取有效非标组件
            var pnAnchors = GetValidPns(intersectInstences);

            //获取设备面信息
            var faces = OptGeometry.GetInstanceFaces(eqInstance);

            //查找与非标匹配的设备锚点
            var validAnchors = GetValidFaces(pnAnchors, faces, rfaId);

            //去重
            var resAnchors = DistinctAnchor(validAnchors);
            return resAnchors;
        }

        /// <summary>
        /// 通过包围盒筛选干涉的族实例
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="instance"></param>
        /// <param name="expandedTolerance">外扩公差(mm)</param>
        /// <returns></returns>
        private static List<FamilyInstance> GetElementsByBoundingBox(Document doc,
            FamilyInstance instance, double expandedTolerance)
        {
            Outline outline = OptGeometry.GetBiggerBoundingBoxOutline(
                doc, instance, expandedTolerance);

            // 创建包围盒过滤器 过滤器有重载参数，true→不碰，false→碰
            BoundingBoxIntersectsFilter bboxFilter = new BoundingBoxIntersectsFilter(outline);

            // 筛选与包围盒相交的元素
            List<Element> candidates = new FilteredElementCollector(doc)
                .WherePasses(bboxFilter)
                .OfClass(typeof(FamilyInstance))
                .WhereElementIsNotElementType() //排除所有类型图元
                .Where(e => e.Id != instance.Id)// 排除自身
                .ToList();
            var familyInstences = candidates.ConvertAll(x => x as FamilyInstance);
            return familyInstences;
        }

        /// <summary>
        /// 获取组件转为锚点的集合
        /// </summary>
        /// <param name="familyInstances">干涉组件集合</param>
        /// <returns></returns>
        private static List<Model02_anchor> GetValidPns(List<FamilyInstance> familyInstances)
        {
            var anchors = new List<Model02_anchor>();
            foreach (var familyInstance in familyInstances)
            {
                if (ConstParas.PnNames_Anchor.Contains(familyInstance.Name))
                {
                    XYZ startDirection = OptGeometry.FindStartDirection(familyInstance);
                    if (startDirection == null)
                    {
                        continue;
                    }

                    XYZ startPoint = OptGeometry.FindStartPoint(familyInstance, startDirection);
                    if (startPoint == null)
                    {
                        continue;
                    }

                    var (dimStatus, dimMsg, val1, val2) = FunPN.GetStartDimension(familyInstance);
                    if (!dimStatus)
                    {
                        continue;
                    }

                    var startAnchor = Model02_anchor.Cast(Guid.Empty, familyInstance.Name,
                        dimMsg, val1, val2, startPoint, startDirection);

                    anchors.Add(startAnchor);

                    var endFaces = OptGeometry.FindPNEndFaces(familyInstance);

                    var endAnchors = new List<Model02_anchor>();
                    foreach (var endFace in endFaces)
                    {
                        List<Model02_anchor> endAnchorSet = TransFaceToAnchor(endFace, Guid.Empty);
                    }

                    //var endAnchors = FindEndAnchors(familyInstance);
                    var tupleSizes = GetEndDimensions(familyInstance);
                    double thick = OptParas.GetParaMetricDoubleVal(familyInstance, "非标_壁厚");
                    if (!double.IsNaN(thick)) //跳过壁厚参数错误的溜子
                    {
                        var isCor = CorrectSize(endAnchors, tupleSizes, thick);
                    }
                    anchors.AddRange(endAnchors);
                }
            }
            return anchors;
        }

        /// <summary>
        /// 按照面的轮廓转化准锚点集合
        /// </summary>
        /// <param name="face"></param>
        /// <param name="rfaId"></param>
        /// <returns></returns>
        public static List<Model02_anchor> TransFaceToAnchor(PlanarFace face, Guid rfaId)
        {
            var resAnceors = new List<Model02_anchor>();
            var faceNormal = face.FaceNormal;
            var curveLoops = face.GetEdgesAsCurveLoops();
            foreach (var curveLoop in curveLoops)
            {
                //收集路径的所有曲线
                var loopArcs = new List<Arc>();
                var loopLines = new List<Line>();
                var loopEllipses = new List<Ellipse>();
                foreach (var curve in curveLoop)
                {
                    if (curve is Arc arc)
                    {
                        loopArcs.Add(arc);
                    }
                    else if (curve is Line line)
                    {
                        loopLines.Add(line);
                    }
                    else if (curve is Ellipse ellipse)
                    {
                        loopEllipses.Add(ellipse);
                    }
                    //其他形式曲线暂不支持
                }

                if (loopArcs.Count > 0)
                {
                    var (circleStatus, circleMsg, circleCenter, circleDiameter) =
                        OptGeometry.TransLoopsToAnchor_Circle(loopArcs);
                    if (circleStatus)
                    {
                        var curAnceors_Circle = Model02_anchor.Cast(rfaId, "",
                            "圆", circleDiameter, -1, circleCenter, faceNormal);
                        resAnceors.Add(curAnceors_Circle);
                    }
                }

                if (loopLines.Count > 0)
                {
                    var (recStatus, recMsg, recCenter, recLength, recWidth) =
                        OptGeometry.TransLoopsToAnchor_Rect(loopLines);
                    if (recStatus)
                    {
                        var curAnceors_Rec = Model02_anchor.Cast(rfaId, "",
                            "方", recLength, recWidth, recCenter, faceNormal);
                        resAnceors.Add(curAnceors_Rec);
                    }
                }

                if (loopEllipses.Count > 0)
                {
                    var (ellipseStatus, ellipseMsg, ellipseCenter, ellipseRA, ellipseRB) =
                        OptGeometry.TransLoopsToAnchor_Ellipse(loopEllipses);
                    if (ellipseStatus)
                    {
                        var curAnceors_Ellipse = Model02_anchor.Cast(rfaId, "",
                            "椭圆", ellipseRA, ellipseRB, ellipseCenter, faceNormal);
                        resAnceors.Add(curAnceors_Ellipse);
                    }
                }

            }
            //TODO此处可能会出现多个锚点？ 
            return resAnceors;
        }





        /// <summary>
        /// 查找与非标匹配的设备锚点
        /// </summary>
        /// <param name="pnAnchors">非标首尾面的锚点</param>
        /// <param name="faces">设备面集合</param>
        /// <returns></returns>
        private static List<Model02_anchor> GetValidFaces
            (List<Model02_anchor> pnAnchors, List<PlanarFace> faces, Guid rfaId)
        {
            var validAnchors = new List<Model02_anchor>();
            foreach (var pnAnchor in pnAnchors)
            {
                foreach (var face in faces)
                {
                    var anchorNormal = face.FaceNormal;
                    var location = new XYZ(pnAnchor.Anchor_center_x,
                        pnAnchor.Anchor_center_y, pnAnchor.Anchor_center_z);
                    var direction = new XYZ(pnAnchor.Anchor_normal_x,
                        pnAnchor.Anchor_normal_y, pnAnchor.Anchor_normal_z);
                    var distance = GetPointDistanceToFace(face, location);

                    //1.设备准锚点法向量与非标组件法向量平行
                    //2.非标组件首尾点在当前准锚点的面上
                    if (OptGeometry.IsParallel(direction, anchorNormal) &&
                        distance < ConstParas.AnchorFaceGap)
                    {
                        if (ConstParas.IsGetPnInterface)
                        {
                            var eqAnchor = Model02_anchor.TransPnAnchorToEqAnchor(pnAnchor, rfaId);
                            validAnchors.Add(eqAnchor);
                        }
                        else
                        {
                            var anchor = TransFaceToAnchor(face, rfaId);
                            validAnchors.AddRange(anchor);
                        }
                    }
                }
            }
            return validAnchors;
        }


        /// <summary>
        /// 获取平面外一点到平面的距离(mm)
        /// </summary>
        /// <param name="face"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        private static double GetPointDistanceToFace(PlanarFace face, XYZ point)
        {
            var distance = double.MaxValue;

            #region 1.revit方法，有intersect == null的bug

            //将点投影到平面上
            IntersectionResult intersect = face.Project(point);
            if (intersect == null)
            {
                return distance;
            }
            //double distance = connect.Location.DistanceTo(intersect.XYZPoint);
            distance = intersect.Distance.ToMetric();

            #endregion 1.revit方法，有intersect == null的bug

            #region 2.自写几何方法

            ////标准平面方程：ax + by + cz + d = 0
            ////其中(a, b, c) 是平面的法向量，(x, y, z) 是平面上任意点的坐标，d 是一个常数项。
            //var faceNormal = face.FaceNormal.Normalize();
            //var D = -faceNormal.DotProduct(face.Origin);
            //var tempDis = faceNormal.DotProduct(point) + D;
            //distance = Math.Abs(tempDis).ToMetric();

            #endregion 2.自写几何方法

            return distance;
        }


        /// <summary>
        /// 从锚点列表中去重
        /// </summary>
        /// <param name="anchors">锚点列表</param>
        /// <returns>去重后的锚点列表</returns>
        public static List<Model02_anchor> DistinctAnchor(List<Model02_anchor> anchors)
        {
            List<Model02_anchor> uniqueAnchors = new List<Model02_anchor>();
            HashSet<Model02_anchor> seenAnchors = new HashSet<Model02_anchor>(new AnchorEqualityComparer());

            foreach (Model02_anchor anchor in anchors)
            {
                if (seenAnchors.Add(anchor))
                {
                    uniqueAnchors.Add(anchor);
                }
            }

            return uniqueAnchors;
        }


        /// <summary>
        /// 纠正透明面loop直径为参数数据
        /// </summary>
        /// <param name="allAnchors">透明面锚点</param>
        /// <param name="tupleSizes">参数尺寸对</param>
        /// <param name="thick">壁厚</param>
        /// <returns></returns>
        private static bool CorrectSize(List<Model02_anchor> allAnchors,
            List<(string Type, double Size1, double Size2)> tupleSizes,
            double thick)
        {
            if (tupleSizes == null || tupleSizes.Count == 0)
            {
                return false;
            }
            try
            {
                //1.tuple排序，前大后小，圆形Size2 = 0.0
                var tupleSizes_Order = new List<(string Type, double Size1, double Size2)>();
                foreach (var tuple in tupleSizes)
                {
                    var listSize = new List<double> { tuple.Size1, tuple.Size2 };
                    listSize = listSize.OrderBy(x => x).ToList();
                    tupleSizes_Order.Add((tuple.Type, listSize.Last(), listSize.First()));
                }
                //2.判断接口与尺寸的差距，差距小的替换为尺寸
                var tupleSizes_Circle = tupleSizes_Order.FindAll(x => x.Type == "圆形").OrderBy(x => x.Size1).ToList();
                var tupleSizes_Rec = tupleSizes_Order.FindAll(x => x.Type == "矩形").OrderBy(x => x.Size1).ToList();

                foreach (var anchor in allAnchors)
                {
                    if (anchor.Anchor_face_type == "圆形")
                    {
                        //找透明面尺寸与参数相同的，公差=1mm
                        var closestList = tupleSizes_Circle.FindAll(x =>
                            x.Size1.IsEqual(anchor.Diameter, 1.0));
                        //如果没找到，壁厚凑
                        if (closestList.Count == 0)
                        {
                            var closestList2 = tupleSizes_Circle.FindAll(x =>
                                x.Size1.IsEqual(anchor.Diameter + thick * 2.0, 1.0));
                            if (closestList2.Count == 0)
                            {
                                MessageBox.Show("未找到匹配的 圆形数据！");
                            }
                            else
                            {
                                anchor.Diameter = closestList2.First().Size1;
                            }
                        }
                    }
                    else if (anchor.Anchor_face_type == "矩形")
                    {
                        //找透明面尺寸与参数相同的，公差=1mm
                        var closestList = tupleSizes_Rec.FindAll(x =>
                            x.Size1.IsEqual(anchor.Length, 1.0) &&
                            x.Size2.IsEqual(anchor.Width, 1.0));
                        //如果没找到，壁厚凑
                        if (closestList.Count == 0)
                        {
                            var closestList2 = tupleSizes_Rec.FindAll(x =>
                                x.Size1.IsEqual(anchor.Length + thick * 2.0, 1.0) &&
                                x.Size2.IsEqual(anchor.Width + thick * 2.0, 1.0));
                            if (closestList2.Count == 0)
                            {
                                MessageBox.Show("未找到匹配的 矩形数据！");
                            }
                            else
                            {
                                anchor.Length = closestList2.First().Size1;
                                anchor.Width = closestList2.First().Size2;
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// 获取出口尺寸 长宽组合的集合:圆(直径，0)，方(长，宽) 名称上的长宽，不代表长>宽
        /// </summary>
        /// <param name="familyInstance"></param>
        /// <returns></returns>
        private static List<(string Type, double Size1, double Size2)> GetEndDimensions(FamilyInstance familyInstance)
        {
            try
            {
                switch (familyInstance.Symbol.Family.Name)
                {
                    #region 圆形

                    case "非标_圆_01直管":
                    case "非标_圆_02弯头":
                    case "非标_圆_05偏心圆管":
                    case "非标_圆_06弯折圆管":
                    case "非标_圆_08正三通":
                    case "非标_圆_11出口斜切":
                    case "非标_圆_16法兰不统计":
                    case "非标_圆_17盲法兰":
                    case "非标_圆_18法兰":
                    case "非标_圆_19防积灰弯头":
                    case "非标_方_04方变圆":
                        var diaTuple = GetDiameter_End(familyInstance, "直径");
                        return new List<(string, double, double)> { ("圆形", diaTuple.Item1, diaTuple.Item2) };

                    case "非标_圆_03变径":
                        var diaTuple2 = GetDiameter_End(familyInstance, "顶直径");
                        return new List<(string, double, double)> { ("圆形", diaTuple2.Item1, diaTuple2.Item2) };

                    case "非标_圆_07侧三通":
                        var diaTuple3 = GetDiameter_End(familyInstance, "主管顶直径");
                        var diaTuple4 = GetDiameter_End(familyInstance, "岔管顶直径");
                        return new List<(string, double, double)>
                        { ("圆形", diaTuple3.Item1, diaTuple3.Item2) , ("圆形", diaTuple4.Item1, diaTuple4.Item2) };

                    case "非标_圆_09斜变径三通":
                    case "非标_圆_10平变径三通":
                        var diaTuple5 = GetDiameter_End(familyInstance, "岔管直径");
                        return new List<(string, double, double)> { ("圆形", diaTuple5.Item1, diaTuple5.Item2) };

                    case "非标_圆_12软连接":
                        var diaTuple6 = GetDiameter_End(familyInstance, "出口直径");
                        return new List<(string, double, double)> { ("圆形", diaTuple6.Item1, diaTuple6.Item2) };

                    case "非标_圆_13手动蝶阀":
                    case "非标_圆_14金属膨胀节":
                    case "非标_圆_15纤维膨胀节":
                        var diaTuple7 = GetDiameter_End(familyInstance, "DN");
                        return new List<(string, double, double)> { ("圆形", diaTuple7.Item1, diaTuple7.Item2) };

                    #endregion 圆形

                    #region 方形

                    case "非标_方_01直管":
                    case "非标_方_02弯头":
                    case "非标_方_05方形偏心":
                    case "非标_方_06方形弯折":
                    //case "非标_方_10进口斜切": //没有出口尺寸
                    //case "非标_方_11出口斜切": //没有出口尺寸
                    case "非标_方_14金属膨胀节":
                    case "非标_方_15纤维膨胀节":
                    case "非标_方_17靴型溜子_尾部卸料":
                    case "非标_方_18靴型溜子_中间卸料":
                    case "非标_方_19入胶带机普通溜子_尾部卸料":
                    case "非标_方_21熟料库耐磨溜子":
                    case "非标_方_23熟料库耐磨溜子":
                    case "非标_方_24法兰不统计":
                    case "非标_方_25盲法兰":
                    case "非标_方_26法兰":
                    case "非标_圆_04圆变方":
                        var diaTuple11 = GetDiameter_End(familyInstance, "长", "宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple11.Item1, diaTuple11.Item2) };

                    case "非标_方_03变径":
                        var diaTuple12 = GetDiameter_End(familyInstance, "上底长", "上底宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple12.Item1, diaTuple12.Item2) };

                    case "非标_方_07侧三通":
                        var diaTuple13 = GetDiameter_End(familyInstance, "顶长", "顶宽");
                        var diaTuple14 = GetDiameter_End(familyInstance, "岔管长", "岔管宽");
                        return new List<(string, double, double)>
                        { ("矩形", diaTuple13.Item1, diaTuple13.Item2),("矩形", diaTuple14.Item1, diaTuple14.Item2) };

                    case "非标_方_12方形扭转":
                        var diaTuple15 = GetDiameter_End(familyInstance, "顶长", "顶宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple15.Item1, diaTuple15.Item2) };

                    case "非标_方_08缩口溜子":
                    case "非标_方_09风机双进口":
                    case "非标_方_13斜方变方":
                    case "非标_方_16软连接":
                        var diaTuple16 = GetDiameter_End(familyInstance, "出口长", "出口宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple16.Item1, diaTuple16.Item2) };

                    case "非标_方_20熟料转运站溜子":
                        var diaTuple17 = GetDiameter_End(familyInstance, "进口长", "宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple17.Item1, diaTuple17.Item2) };

                    case "非标_方_22熟料库耐磨溜子":
                        var diaTuple18 = GetDiameter_End(familyInstance, "进口长", "进口宽");
                        return new List<(string, double, double)> { ("矩形", diaTuple18.Item1, diaTuple18.Item2) };

                    #endregion 方形

                    default:
                        return null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 获取出口尺寸对
        /// </summary>
        /// <param name="familyInstance"></param>
        /// <param name="dia1Name"></param>
        /// <param name="dia2Name"></param>
        /// <returns></returns>
        private static (double, double) GetDiameter_End(
            FamilyInstance familyInstance, string dia1Name, string dia2Name = null)
        {
            double diameter1 = OptParas.GetParaMetricDoubleVal(familyInstance, dia1Name);
            double diameter2 = 0.0;
            if (dia2Name != null)
            {
                diameter2 = OptParas.GetParaMetricDoubleVal(familyInstance, dia2Name);
            }
            return (diameter1, diameter2);
        }

        ///// <summary>
        ///// 获取进口尺寸_圆
        ///// </summary>
        ///// <param name="startAnchor"></param>
        ///// <param name="familyInstance"></param>
        ///// <param name="paraName"></param>
        //private static void GetDiameter_Circle(Model02_anchor startAnchor,
        //    FamilyInstance familyInstance, string paraName)
        //{
        //    startAnchor.Id = Guid.NewGuid();
        //    startAnchor.Anchor_face_type = "圆形";
        //    startAnchor.Diameter = familyInstance.GetParaDouble(paraName);
        //}

        ///// <summary>
        ///// 获取进口尺寸_方
        ///// </summary>
        ///// <param name="startAnchor"></param>
        ///// <param name="familyInstance"></param>
        ///// <param name="lengthName"></param>
        ///// <param name="widthName"></param>
        //private static void GetDiameter_Rec(Model02_anchor startAnchor,
        //    FamilyInstance familyInstance, string lengthName, string widthName)
        //{
        //    startAnchor.Id = Guid.NewGuid();
        //    startAnchor.Anchor_face_type = "矩形";
        //    startAnchor.Length = familyInstance.GetParaDouble(lengthName);
        //    startAnchor.Width = familyInstance.GetParaDouble(widthName);
        //}


        ///// <summary>
        ///// 查找与非标匹配的设备锚点
        ///// </summary>
        ///// <param name="validPns"></param>
        ///// <param name="anchors"></param>
        ///// <returns></returns>
        //private static List<Model02_anchor> GetValidAnchors
        //    (List<PN> validPns, List<Model02_anchor> anchors)
        //{
        //    var validAnchors = new List<Model02_anchor>();
        //    foreach (PN pn in validPns)
        //    {
        //        foreach (var connect in pn.Connects)
        //        {
        //            foreach (var anchor in anchors)
        //            {
        //                var anchorNormal = GetAnchorNormal(anchor);
        //                //1.设备准锚点法向量与非标组件法向量平行
        //                //2.非标组件首尾点在当前准锚点的面上
        //                if (connect.Direction.IsParallel(anchorNormal))
        //                {
        //                    validAnchors.Add(anchor);
        //                }
        //            }
        //        }
        //    }
        //    return validAnchors;
        //}

        //private static XYZ GetAnchorNormal(Model02_anchor anchor)
        //{
        //    var xyz = new XYZ(anchor.Anchor_normal_x,
        //        anchor.Anchor_center_y, anchor.Anchor_center_z);
        //    return xyz;
        //}

    }
}

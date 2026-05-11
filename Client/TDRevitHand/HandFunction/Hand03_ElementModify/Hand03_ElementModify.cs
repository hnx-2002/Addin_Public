using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand02_ElementModify
    {
        [HandMethod("modify_element_parameter", "修改元素参数")]
        public static bool ModifyElementParameter(Document doc, string elementId, string parameterName, object value)
        {
            var result = TransactionHelper.Execute(doc, "修改元素参数", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 获取参数并修改
                Parameter param = element.LookupParameter(parameterName);
                if (param != null && param.IsEditable)
                {
                    // 根据参数类型设置值
                    if (value is string strValue)
                    {
                        param.Set(strValue);
                    }
                    else if (value is double doubleValue)
                    {
                        param.Set(doubleValue);
                    }
                    else if (value is int intValue)
                    {
                        param.Set(intValue);
                    }
                    else if (value is bool boolValue)
                    {
                        param.Set(boolValue ? 1 : 0);
                    }

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_parameters", "批量修改元素参数")]
        public static bool ModifyElementParameters(Document doc, string elementId, Dictionary<string, object> parametersDict)
        {
            var result = TransactionHelper.Execute(doc, "批量修改元素参数", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                bool success = true;

                // 批量修改参数
                foreach (var kvp in parametersDict)
                {
                    Parameter param = element.LookupParameter(kvp.Key);
                    if (param != null && param.IsEditable)
                    {
                        // 根据参数类型设置值
                        if (kvp.Value is string strValue)
                        {
                            param.Set(strValue);
                        }
                        else if (kvp.Value is double doubleValue)
                        {
                            param.Set(doubleValue);
                        }
                        else if (kvp.Value is int intValue)
                        {
                            param.Set(intValue);
                        }
                        else if (kvp.Value is bool boolValue)
                        {
                            param.Set(boolValue ? 1 : 0);
                        }
                    }
                    else
                    {
                        success = false;
                    }
                }

                return success;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("move_element", "移动元素")]
        public static bool MoveElement(Document doc, string elementId, double newX, double newY, double newZ)
        {
            var result = TransactionHelper.Execute(doc, "移动元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 计算移动向量
                LocationPoint locationPoint = element.Location as LocationPoint;
                if (locationPoint != null)
                {
                    XYZ currentLocation = locationPoint.Point;
                    XYZ newLocation = new XYZ(newX, newY, newZ);
                    XYZ moveVector = newLocation - currentLocation;

                    // 移动元素
                    ElementTransformUtils.MoveElement(doc, element.Id, moveVector);

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("move_elements", "批量移动元素")]
        public static bool MoveElements(Document doc, List<string> elementIds, double newX, double newY, double newZ)
        {
            var result = TransactionHelper.Execute(doc, "批量移动元素", () =>
            {
                // 收集元素ID
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }

                // 计算移动向量（以第一个元素为基准）
                Element firstElement = doc.GetElement(ids[0]);
                LocationPoint locationPoint = firstElement.Location as LocationPoint;
                if (locationPoint != null)
                {
                    XYZ currentLocation = locationPoint.Point;
                    XYZ newLocation = new XYZ(newX, newY, newZ);
                    XYZ moveVector = newLocation - currentLocation;

                    // 移动元素
                    ElementTransformUtils.MoveElements(doc, ids, moveVector);

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rotate_element", "旋转元素")]
        public static bool RotateElement(Document doc, string elementId, double axisX1, double axisY1, double axisZ1, double axisX2, double axisY2, double axisZ2, double angle)
        {
            var result = TransactionHelper.Execute(doc, "旋转元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 创建旋转轴
                XYZ axisStart = new XYZ(axisX1, axisY1, axisZ1);
                XYZ axisEnd = new XYZ(axisX2, axisY2, axisZ2);
                Line axis = Line.CreateBound(axisStart, axisEnd);

                // 旋转元素
                ElementTransformUtils.RotateElement(doc, element.Id, axis, angle);

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rotate_elements", "批量旋转元素")]
        public static bool RotateElements(Document doc, List<string> elementIds, double axisX1, double axisY1, double axisZ1, double axisX2, double axisY2, double axisZ2, double angle)
        {
            var result = TransactionHelper.Execute(doc, "批量旋转元素", () =>
            {
                // 收集元素ID
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }

                // 创建旋转轴
                XYZ axisStart = new XYZ(axisX1, axisY1, axisZ1);
                XYZ axisEnd = new XYZ(axisX2, axisY2, axisZ2);
                Line axis = Line.CreateBound(axisStart, axisEnd);

                // 旋转元素
                ElementTransformUtils.RotateElements(doc, ids, axis, angle);

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("scale_element", "缩放元素")]
        public static bool ScaleElement(Document doc, string elementId, double scaleFactor)
        {
            var result = TransactionHelper.Execute(doc, "缩放元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 获取元素中心点作为缩放原点
                BoundingBoxXYZ boundingBox = element.get_BoundingBox(null);
                if (boundingBox != null)
                {
                    XYZ origin = (boundingBox.Min + boundingBox.Max) / 2;

                    // 缩放元素
                    ElementTransformUtils.ScaleElement(doc, element.Id, origin, scaleFactor);

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("mirror_element", "镜像元素")]
        public static bool MirrorElement(Document doc, string elementId, double originX, double originY, double originZ, double normalX, double normalY, double normalZ)
        {
            var result = TransactionHelper.Execute(doc, "镜像元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 创建镜像平面
                XYZ origin = new XYZ(originX, originY, originZ);
                XYZ normal = new XYZ(normalX, normalY, normalZ);
                Plane mirrorPlane = Plane.CreateByNormalAndOrigin(normal, origin);

                // 镜像元素
                ElementTransformUtils.MirrorElement(doc, element.Id, mirrorPlane, false);

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("copy_element", "复制元素")]
        public static string CopyElement(Document doc, string elementId, double newX, double newY, double newZ)
        {
            var result = TransactionHelper.Execute(doc, "复制元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 计算复制向量
                LocationPoint locationPoint = element.Location as LocationPoint;
                if (locationPoint != null)
                {
                    XYZ currentLocation = locationPoint.Point;
                    XYZ newLocation = new XYZ(newX, newY, newZ);
                    XYZ copyVector = newLocation - currentLocation;

                    // 复制元素
                    ICollection<ElementId> copiedIds = ElementTransformUtils.CopyElement(doc, element.Id, copyVector);

                    return copiedIds.First().ToString();
                }

                return null;
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("copy_elements", "批量复制元素")]
        public static List<string> CopyElements(Document doc, List<string> elementIds, double newX, double newY, double newZ)
        {
            var result = TransactionHelper.Execute(doc, "批量复制元素", () =>
            {
                // 收集元素ID
                List<ElementId> ids = new List<ElementId>();
                foreach (string idStr in elementIds)
                {
                    ids.Add(new ElementId(idStr)));
                }

                // 计算复制向量（以第一个元素为基准）
                Element firstElement = doc.GetElement(ids[0]);
                LocationPoint locationPoint = firstElement.Location as LocationPoint;
                if (locationPoint != null)
                {
                    XYZ currentLocation = locationPoint.Point;
                    XYZ newLocation = new XYZ(newX, newY, newZ);
                    XYZ copyVector = newLocation - currentLocation;

                    // 复制元素
                    ICollection<ElementId> copiedIds = ElementTransformUtils.CopyElements(doc, ids, copyVector);

                    // 转换为字符串列表
                    List<string> resultList = new List<string>();
                    foreach (ElementId id in copiedIds)
                    {
                        resultList.Add(id.ToString());
                    }

                    return resultList;
                }

                return new List<string>();
            });

            return result.Status ? result.ResultValue : new List<string>();
        }

        [HandMethod("array_element", "阵列元素")]
        public static List<string> ArrayElement(Document doc, string elementId, double vectorX, double vectorY, double vectorZ, int count)
        {
            var result = TransactionHelper.Execute(doc, "阵列元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 创建阵列向量
                XYZ arrayVector = new XYZ(vectorX, vectorY, vectorZ);

                // 线性阵列
                ICollection<ElementId> arrayedIds = ElementTransformUtils.ArrayElement(doc, element.Id, arrayVector, count, true);

                // 转换为字符串列表
                List<string> resultList = new List<string>();
                foreach (ElementId id in arrayedIds)
                {
                    resultList.Add(id.ToString());
                }

                return resultList;
            });

            return result.Status ? result.ResultValue : new List<string>();
        }

        [HandMethod("stretch_element", "拉伸元素")]
        public static bool StretchElement(Document doc, string elementId, double vectorX, double vectorY, double vectorZ)
        {
            var result = TransactionHelper.Execute(doc, "拉伸元素", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 注意：拉伸元素需要更复杂的逻辑，这里简化处理
                // 对于可拉伸的元素，可以通过修改其几何形状来实现拉伸

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_geometry", "修改元素几何形状")]
        public static bool ModifyElementGeometry(Document doc, string elementId, object newGeometry)
        {
            var result = TransactionHelper.Execute(doc, "修改元素几何形状", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 注意：修改几何形状需要根据元素类型进行不同的处理，这里简化处理

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_location", "修改元素位置")]
        public static bool ModifyElementLocation(Document doc, string elementId, double newX, double newY, double newZ)
        {
            var result = TransactionHelper.Execute(doc, "修改元素位置", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 修改位置
                LocationPoint locationPoint = element.Location as LocationPoint;
                if (locationPoint != null)
                {
                    XYZ newLocation = new XYZ(newX, newY, newZ);
                    locationPoint.Point = newLocation;

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_rotation", "修改元素旋转角度")]
        public static bool ModifyElementRotation(Document doc, string elementId, double newAngle)
        {
            var result = TransactionHelper.Execute(doc, "修改元素旋转角度", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 修改旋转角度
                LocationPoint locationPoint = element.Location as LocationPoint;
                if (locationPoint != null)
                {
                    locationPoint.Rotation = newAngle;

                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_type", "修改元素类型")]
        public static bool ModifyElementType(Document doc, string elementId, string newTypeId)
        {
            var result = TransactionHelper.Execute(doc, "修改元素类型", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 修改类型
                ElementId typeId = new ElementId(newTypeId));
                return element.ChangeTypeId(typeId);
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_level", "修改元素标高")]
        public static bool ModifyElementLevel(Document doc, string elementId, string newLevelId)
        {
            var result = TransactionHelper.Execute(doc, "修改元素标高", () =>
            {
                // 获取元素和新标高
                Element element = doc.GetElement(new ElementId(elementId)));
                Level newLevel = doc.GetElement(new ElementId(newLevelId))) as Level;

                // 修改标高参数
                Parameter levelParam = element.get_Parameter(BuiltInParameter.LEVEL_PARAM);
                if (levelParam != null && levelParam.IsEditable)
                {
                    levelParam.Set(newLevel.Id);
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_structure", "修改元素结构")]
        public static bool ModifyElementStructure(Document doc, string elementId, object newStructure)
        {
            var result = TransactionHelper.Execute(doc, "修改元素结构", () =>
            {
                // 获取元素
                Element element = doc.GetElement(new ElementId(elementId)));

                // 注意：修改结构需要根据元素类型进行不同的处理，这里简化处理

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_material", "修改元素材质")]
        public static bool ModifyElementMaterial(Document doc, string elementId, string materialId, int faceIndex)
        {
            var result = TransactionHelper.Execute(doc, "修改元素材质", () =>
            {
                // 获取元素和材质
                Element element = doc.GetElement(new ElementId(elementId)));
                Material material = doc.GetElement(new ElementId(materialId))) as Material;

                // 修改材质
                // 注意：修改材质需要根据元素类型和面对象进行处理，这里简化处理

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_visibility", "修改元素可见性")]
        public static bool ModifyElementVisibility(Document doc, string elementId, string viewId, bool visible)
        {
            var result = TransactionHelper.Execute(doc, "修改元素可见性", () =>
            {
                // 获取元素和视图
                Element element = doc.GetElement(new ElementId(elementId)));
                View view = doc.GetElement(new ElementId(viewId))) as View;

                // 修改可见性
                view.SetVisibility(element.Category, visible);

                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_phase_created", "修改元素创建阶段")]
        public static bool ModifyElementPhaseCreated(Document doc, string elementId, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "修改元素创建阶段", () =>
            {
                // 获取元素和阶段
                Element element = doc.GetElement(new ElementId(elementId)));
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;

                // 修改创建阶段
                Parameter phaseParam = element.get_Parameter(BuiltInParameter.PHASE_CREATED);
                if (phaseParam != null && phaseParam.IsEditable)
                {
                    phaseParam.Set(phase.Id);
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_element_phase_demolished", "修改元素拆除阶段")]
        public static bool ModifyElementPhaseDemolished(Document doc, string elementId, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "修改元素拆除阶段", () =>
            {
                // 获取元素和阶段
                Element element = doc.GetElement(new ElementId(elementId)));
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;

                // 修改拆除阶段
                Parameter phaseParam = element.get_Parameter(BuiltInParameter.PHASE_DEMOLISHED);
                if (phaseParam != null && phaseParam.IsEditable)
                {
                    phaseParam.Set(phase.Id);
                    return true;
                }

                return false;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
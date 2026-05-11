using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDRevitEye
{
    public static class Eye06_RelationQuery
    {
        //[EyeMethod("获取元素宿主", "获取元素的宿主", "注意：需要提供有效的元素ID")]
        //public static string GetElementHost(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return null;

        //    // 对于 hosted 元素，获取其宿主
        //    Element host = null;

        //    // 尝试获取墙、天花板、楼板等宿主
        //    if (element is HostObjectUtils)
        //    {
        //        try
        //        {
        //            host = HostObjectUtils.GetHostObject(element);
        //        }
        //        catch { }
        //    }

        //    if (host == null)
        //    {
        //        // 尝试通过参数获取宿主
        //        Parameter hostParam = element.get_Parameter(BuiltInParameter.HOST_ID_PARAM);
        //        if (hostParam != null && hostParam.HasValue)
        //        {
        //            host = doc.GetElement(hostParam.AsElementId());
        //        }
        //    }

        //    return host != null ? host.Id.ToString() : null;
        //}

        //[EyeMethod("获取宿主元素", "获取宿主上的所有元素", "注意：需要提供有效的宿主元素ID")]
        //public static List<string> GetElementHostedElements(Document doc, int host_id)
        //{
        //    ElementId id = new ElementId(host_id);
        //    Element host = doc.GetElement(id);

        //    if (host == null)
        //        return new List<string>();

        //    List<string> hostedElementIds = new List<string>();

        //    // 对于宿主对象，获取其上面的 hosted 元素
        //    if (host is HostObject)
        //    {
        //        HostObject hostObj = host as HostObject;
        //        IList<ElementId> hostedIds = HostObjectUtils.GetHostedElements(hostObj);
        //        foreach (ElementId hostedId in hostedIds)
        //        {
        //            hostedElementIds.Add(hostedId.ToString());
        //        }
        //    }

        //    return hostedElementIds;
        //}

        [EyeMethod("获取类型实例", "获取类型的所有实例", "注意：需要提供有效的类型ID")]
        public static List<string> GetElementInstances(Document doc, int type_id)
        {
            ElementId id = new ElementId(type_id);

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.WhereElementIsNotElementType();
            collector.Where(e => e.GetTypeId().Equals(id));

            return collector.Select(e => e.Id.ToString()).ToList();
        }

        //[EyeMethod("获取元素依赖关系", "获取元素依赖关系", "注意：此方法返回元素的类型、标高和宿主依赖")]
        //public static List<string> GetElementDependencies(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return new List<string>();

        //    List<string> dependencyIds = new List<string>();

        //    // 获取元素的依赖关系
        //    // 这里简化实现，实际应用中需要更复杂的依赖关系分析

        //    // 检查类型依赖
        //    if (element.GetTypeId() != ElementId.InvalidElementId)
        //    {
        //        dependencyIds.Add(element.GetTypeId().ToString());
        //    }

        //    // 检查标高依赖
        //    if (element.LevelId != ElementId.InvalidElementId)
        //    {
        //        dependencyIds.Add(element.LevelId.ToString());
        //    }

        //    // 检查宿主依赖
        //    string hostId = GetElementHost(doc, element_id);
        //    if (!string.IsNullOrEmpty(hostId))
        //    {
        //        dependencyIds.Add(hostId);
        //    }

        //    return dependencyIds;
        //}

        [EyeMethod("获取元素引用", "获取元素的引用", "注意：此方法目前仅返回元素的基本引用")]
        public static List<Reference> GetElementReferences(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<Reference>();

            List<Reference> references = new List<Reference>();

            // 这里简化实现，实际应用中需要获取更详细的引用信息
            references.Add(new Reference(element));

            return references;
        }

        [EyeMethod("获取元素连接关系", "获取元素的连接关系", "注意：此方法目前返回空列表，未实现具体逻辑")]
        public static List<string> GetElementConnections(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<string>();

            List<string> connectionIds = new List<string>();

            // 这里简化实现，实际应用中需要获取更详细的连接关系

            return connectionIds;
        }

        [EyeMethod("获取元素所属组", "获取元素所属的组", "注意：需要提供有效的元素ID")]
        public static List<string> GetElementGroups(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new List<string>();

            List<string> groupIds = new List<string>();

            // 获取包含此元素的所有组
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(Group));

            foreach (Group group in collector)
            {
                if (group.GetMemberIds().Contains(id))
                {
                    groupIds.Add(group.Id.ToString());
                }
            }

            return groupIds;
        }

        [EyeMethod("获取组成员", "获取组中的成员", "注意：需要提供有效的组ID")]
        public static List<string> GetGroupMembers(Document doc, int group_id)
        {
            ElementId id = new ElementId(group_id);
            Group group = doc.GetElement(id) as Group;

            if (group == null)
                return new List<string>();

            return group.GetMemberIds().Select(memberId => memberId.ToString()).ToList();
        }

        //[EyeMethod("获取元素所在房间", "获取元素所在的房间", "注意：需要提供有效的元素ID")]
        //public static string GetElementRoom(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return null;

        //    // 尝试获取元素所在的房间
        //    Room room = null;

        //    // 对于空间元素，直接返回
        //    if (element is Room)
        //    {
        //        room = element as Room;
        //    }
        //    else
        //    {
        //        // 对于其他元素，通过位置获取房间
        //        LocationPoint locPoint = element.Location as LocationPoint;
        //        if (locPoint != null)
        //        {
        //            room = doc.GetRoomAtPoint(locPoint.Point);
        //        }
        //        else
        //        {
        //            // 尝试通过边界框中心点获取房间
        //            BoundingBoxXYZ bounds = element.get_BoundingBox(null);
        //            if (bounds != null)
        //            {
        //                XYZ center = (bounds.Min + bounds.Max) / 2;
        //                room = doc.GetRoomAtPoint(center);
        //            }
        //        }
        //    }

        //    return room != null ? room.Id.ToString() : null;
        //}

        //[EyeMethod("获取元素所在空间", "获取元素所在的空间", "注意：需要提供有效的元素ID")]
        //public static string GetElementSpace(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return null;

        //    // 尝试获取元素所在的空间
        //    Space space = null;

        //    // 对于空间元素，直接返回
        //    if (element is Space)
        //    {
        //        space = element as Space;
        //    }
        //    else
        //    {
        //        // 对于其他元素，通过位置获取空间
        //        LocationPoint locPoint = element.Location as LocationPoint;
        //        if (locPoint != null)
        //        {
        //            space = doc.GetSpaceAtPoint(locPoint.Point);
        //        }
        //        else
        //        {
        //            // 尝试通过边界框中心点获取空间
        //            BoundingBoxXYZ bounds = element.get_BoundingBox(null);
        //            if (bounds != null)
        //            {
        //                XYZ center = (bounds.Min + bounds.Max) / 2;
        //                space = doc.GetSpaceAtPoint(center);
        //            }
        //        }
        //    }

        //    return space != null ? space.Id.ToString() : null;
        //}

        [EyeMethod("获取元素所在面积", "获取元素所在的面积", "注意：此方法目前返回null，未实现具体逻辑")]
        public static string GetElementArea(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return null;

            // 尝试获取元素所在的面积
            // 这里简化实现，实际应用中需要更复杂的面积检测逻辑

            return null;
        }

        [EyeMethod("获取元素阶段信息", "获取元素的阶段信息", "注意：需要提供有效的元素ID")]
        public static Dictionary<string, object> GetElementPhases(Document doc, int element_id)
        {
            ElementId id = new ElementId(element_id);
            Element element = doc.GetElement(id);

            if (element == null)
                return new Dictionary<string, object>();

            Dictionary<string, object> phaseInfo = new Dictionary<string, object>();

            // 获取元素的创建阶段和拆除阶段
            phaseInfo["CreatedPhaseId"] = element.CreatedPhaseId.ToString();
            phaseInfo["DemolishedPhaseId"] = element.DemolishedPhaseId.ToString();

            return phaseInfo;
        }

        //[EyeMethod("获取元素设计选项", "获取元素的设计选项", "注意：需要提供有效的元素ID")]
        //public static string GetElementDesignOption(Document doc, int element_id)
        //{
        //    ElementId id = new ElementId(element_id);
        //    Element element = doc.GetElement(id);

        //    if (element == null)
        //        return null;

        //    // 获取元素的设计选项
        //    ElementId designOptionId = element.DesignOptionId;
        //    if (designOptionId != ElementId.InvalidElementId)
        //    {
        //        return designOptionId.ToString();
        //    }

        //    return null;
        //}
    }
}

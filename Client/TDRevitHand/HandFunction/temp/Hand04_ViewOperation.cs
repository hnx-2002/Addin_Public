using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;

namespace TDRevitHand
{
    public static class Hand04_ViewOperation
    {
        [HandMethod("create_view", "创建新视图")]
        public static string CreateView(Document doc, string viewType, string name, string levelId)
        {
            var result = TransactionHelper.Execute(doc, "创建新视图", () => {
                // 获取标高
                Level level = doc.GetElement(new ElementId(levelId))) as Level;
                
                // 根据视图类型创建视图
                View newView = null;
                switch (viewType.ToLower())
                {
                    case "floorplan":
                        newView = ViewPlan.Create(doc, new ElementId(BuiltInCategory.OST_FloorPlans), level.Id);
                        break;
                    case "ceilingplan":
                        newView = ViewPlan.Create(doc, new ElementId(BuiltInCategory.OST_CeilingPlans), level.Id);
                        break;
                    case "3d":
                        newView = View3D.CreateIsometric(doc, new ElementId(BuiltInViewType.ThreeD));
                        break;
                    case "section":
                        // 创建剖面视图需要更多参数，这里简化处理
                        break;
                    case "elevation":
                        // 创建立面视图需要更多参数，这里简化处理
                        break;
                }
                
                // 设置视图名称
                if (newView != null)
                {
                    newView.Name = name;
                    return newView.Id.ToString();
                }
                
                return null;
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("duplicate_view", "复制视图")]
        public static string DuplicateView(Document doc, string viewId, string duplicateType)
        {
            var result = TransactionHelper.Execute(doc, "复制视图", () => {
                // 获取视图
                View originalView = doc.GetElement(new ElementId(viewId))) as View;
                
                // 根据复制类型复制视图
                ViewDuplicateOption option = ViewDuplicateOption.Duplicate;
                switch (duplicateType.ToLower())
                {
                    case "withdetailing":
                        option = ViewDuplicateOption.WithDetailing;
                        break;
                    case "asdependent":
                        option = ViewDuplicateOption.AsDependent;
                        break;
                }
                
                // 复制视图
                ElementId newViewId = originalView.Duplicate(option);
                View newView = doc.GetElement(newViewId) as View;
                newView.Name = originalView.Name + " - 副本";
                
                return newViewId.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_view_properties", "修改视图属性")]
        public static bool ModifyViewProperties(Document doc, string viewId, Dictionary<string, object> properties)
        {
            var result = TransactionHelper.Execute(doc, "修改视图属性", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 修改属性
                foreach (var kvp in properties)
                {
                    if (kvp.Key == "name")
                    {
                        view.Name = kvp.Value.ToString();
                    }
                    else if (kvp.Key == "scale")
                    {
                        if (view is ViewPlan viewPlan)
                        {
                            viewPlan.Scale = kvp.Value.ToString());
                        }
                    }
                    // 可以添加更多属性修改
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("set_current_view", "设置当前视图")]
        public static bool SetCurrentView(UIDocument uidoc, string viewId)
        {
            // 设置当前视图
            uidoc.ActiveView = uidoc.Document.GetElement(new ElementId(viewId))) as View;
            
            return true;
        }

        [HandMethod("apply_view_template", "应用视图样板")]
        public static bool ApplyViewTemplate(Document doc, string viewId, string templateId)
        {
            var result = TransactionHelper.Execute(doc, "应用视图样板", () => {
                // 获取视图和视图样板
                View view = doc.GetElement(new ElementId(viewId))) as View;
                View template = doc.GetElement(new ElementId(templateId))) as View;
                
                // 应用视图样板
                view.ApplyTemplateParameters(template);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_view_filter", "创建视图过滤器")]
        public static string CreateViewFilter(Document doc, string viewId, string filterName, Dictionary<string, object> criteria)
        {
            var result = TransactionHelper.Execute(doc, "创建视图过滤器", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 创建过滤器
                ElementId filterId = ViewFilter.Create(doc, filterName);
                ViewFilter filter = doc.GetElement(filterId) as ViewFilter;
                
                // 设置过滤器条件
                // 这里简化处理，实际项目中需要根据criteria设置具体的过滤条件
                
                // 将过滤器添加到视图
                view.AddFilter(filterId);
                
                return filterId.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_view_crop", "修改视图裁剪")]
        public static bool ModifyViewCrop(Document doc, string viewId, object cropBox)
        {
            var result = TransactionHelper.Execute(doc, "修改视图裁剪", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 启用裁剪
                view.CropBoxActive = true;
                
                // 设置裁剪框
                // 这里简化处理，实际项目中需要根据cropBox设置具体的裁剪框
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("zoom_to_element", "缩放到元素")]
        public static bool ZoomToElement(UIDocument uidoc, string elementId)
        {
            // 缩放到元素
            uidoc.ShowElements(new ElementId(elementId)));
            
            return true;
        }

        [HandMethod("zoom_to_elements", "缩放到多个元素")]
        public static bool ZoomToElements(UIDocument uidoc, List<string> elementIds)
        {
            // 收集元素ID
            List<ElementId> ids = new List<ElementId>();
            foreach (string idStr in elementIds)
            {
                ids.Add(new ElementId(idStr)));
            }
            
            // 缩放到多个元素
            uidoc.ShowElements(ids);
            
            return true;
        }

        [HandMethod("zoom_to_bounds", "缩放到边界")]
        public static bool ZoomToBounds(UIDocument uidoc, object bounds)
        {
            // 缩放到边界
            // 这里简化处理，实际项目中需要根据bounds设置具体的边界
            
            return true;
        }

        [HandMethod("delete_view", "删除视图")]
        public static bool DeleteView(Document doc, string viewId)
        {
            var result = TransactionHelper.Execute(doc, "删除视图", () => {
                // 删除视图
                return doc.Delete(new ElementId(viewId))).Count > 0;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("rename_view", "重命名视图")]
        public static bool RenameView(Document doc, string viewId, string newName)
        {
            var result = TransactionHelper.Execute(doc, "重命名视图", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 重命名视图
                view.Name = newName;
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("create_view_template", "创建视图样板")]
        public static string CreateViewTemplate(Document doc, string name, string baseViewId)
        {
            var result = TransactionHelper.Execute(doc, "创建视图样板", () => {
                // 获取基础视图
                View baseView = doc.GetElement(new ElementId(baseViewId))) as View;
                
                // 创建视图样板
                View template = baseView.Duplicate(ViewDuplicateOption.Duplicate);
                template.Name = name;
                template.ViewTemplateId = ElementId.InvalidElementId;
                
                return template.Id.ToString();
            });

            return result.Status ? result.ResultValue : null;
        }

        [HandMethod("modify_view_range", "修改视图范围")]
        public static bool ModifyViewRange(Document doc, string viewId, object viewRange)
        {
            var result = TransactionHelper.Execute(doc, "修改视图范围", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 修改视图范围
                // 这里简化处理，实际项目中需要根据viewRange设置具体的视图范围
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_view_visibility", "修改视图可见性")]
        public static bool ModifyViewVisibility(Document doc, string viewId, string categoryId, bool visible)
        {
            var result = TransactionHelper.Execute(doc, "修改视图可见性", () => {
                // 获取视图和类别
                View view = doc.GetElement(new ElementId(viewId))) as View;
                Category category = doc.GetElement(new ElementId(categoryId))) as Category;
                
                // 修改可见性
                view.SetVisibility(category, visible);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_view_scale", "修改视图比例")]
        public static bool ModifyViewScale(Document doc, string viewId, int scale)
        {
            var result = TransactionHelper.Execute(doc, "修改视图比例", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 修改比例
                if (view is ViewPlan viewPlan)
                {
                    viewPlan.Scale = scale;
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_view_detailing", "修改视图详细程度")]
        public static bool ModifyViewDetailing(Document doc, string viewId, string detailingLevel)
        {
            var result = TransactionHelper.Execute(doc, "修改视图详细程度", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 设置详细程度
                switch (detailingLevel.ToLower())
                {
                    case "coarse":
                        view.DetailLevel = ViewDetailLevel.Coarse;
                        break;
                    case "medium":
                        view.DetailLevel = ViewDetailLevel.Medium;
                        break;
                    case "fine":
                        view.DetailLevel = ViewDetailLevel.Fine;
                        break;
                }
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("modify_view_phase", "修改视图阶段")]
        public static bool ModifyViewPhase(Document doc, string viewId, string phaseId)
        {
            var result = TransactionHelper.Execute(doc, "修改视图阶段", () => {
                // 获取视图和阶段
                View view = doc.GetElement(new ElementId(viewId))) as View;
                Phase phase = doc.GetElement(new ElementId(phaseId))) as Phase;
                
                // 修改视图阶段
                view.get_Parameter(BuiltInParameter.VIEW_PHASE).Set(phase.Id);
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }

        [HandMethod("publish_view", "发布视图")]
        public static bool PublishView(Document doc, string viewId, Dictionary<string, object> options)
        {
            var result = TransactionHelper.Execute(doc, "发布视图", () => {
                // 获取视图
                View view = doc.GetElement(new ElementId(viewId))) as View;
                
                // 发布视图
                // 这里简化处理，实际项目中需要根据options设置具体的发布选项
                
                return true;
            });

            return result.Status ? result.ResultValue : false;
        }
    }
}
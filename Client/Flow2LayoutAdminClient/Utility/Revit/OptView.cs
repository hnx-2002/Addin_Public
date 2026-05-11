using Autodesk.Revit.DB;
using System;
using System.Linq;

namespace Flow2LayoutAdminClient
{
    internal class OptView
    {

        /// <summary>
        /// 获取或创建三维视图，并设置为详细模式（精细）和真实显示样式
        /// </summary>
        /// <param name="doc">Revit文档</param>
        /// <returns>配置好的View3D对象</returns>
        public static View3D GetOrCreate3DView(Document doc)
        {
            // 首先尝试查找现有的非模板三维视图
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            View3D view3D = collector.OfClass(typeof(View3D))
                .Cast<View3D>().FirstOrDefault(v =>
                    v.ViewType == ViewType.ThreeD &&
                    !v.IsTemplate);

            // 使用事务进行创建或修改操作
            
            using (Transaction trans = new Transaction(doc, "获取或创建3D视图"))
            {
                trans.Start();
                OptFailure.DealwithFailure(trans);
                if (view3D == null)
                {
                    // 获取三维视图族类型
                    ViewFamilyType viewFamilyType = new FilteredElementCollector(doc)
                        .OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>()
                        .FirstOrDefault(x => x.ViewFamily == ViewFamily.ThreeDimensional);

                    if (viewFamilyType == null)
                    {
                        trans.RollBack();
                        return null;
                    }

                    // 创建正交三维视图
                    view3D = View3D.CreateIsometric(doc, viewFamilyType.Id);
                    view3D.Name = "View3D" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }

                // 设置详细程度为精细（详细模式）
                view3D.DetailLevel = ViewDetailLevel.Fine;

                // 设置显示样式为真实
                view3D.DisplayStyle = DisplayStyle.Realistic;

                trans.Commit();
            }

            return view3D;
        }
    }
}

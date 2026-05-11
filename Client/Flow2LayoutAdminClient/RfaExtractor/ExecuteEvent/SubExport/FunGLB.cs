using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TPModel_gltf;

namespace Flow2LayoutAdminClient
{
    internal class FunGLB
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="ins"></param>
        /// <returns></returns>
        public static (bool, string, byte[]) GetGLB(Document doc, FamilyInstance ins)
        {
            try
            {
                View3D view3D = OptView.GetOrCreate3DView(doc);
                if (view3D == null)
                {
                    return (false, "未能找到三维视图", null);
                }

                DoIsolate(doc, view3D, ins);

                GlbExportContext myExp = new GlbExportContext(doc, CoordinateTypeEnum.Threejs);
                CustomExporter exporter = new CustomExporter(doc, myExp);
                exporter.IncludeGeometricObjects = false;
                exporter.Export(view3D);

                var (glbStatus, glbMsg, glbBytes) = FunHttpGlb.TransformGLB(Config.APIUrl, myExp._model);

                ExitIsolate(doc, view3D);

                if (glbStatus)
                {
                    return (true, "OK", glbBytes);
                }
                else
                {
                    return (false, glbMsg, null);
                }

            }
            catch (Exception ex)
            {
                return (false, ex.ToString(), null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="activeView"></param>
        /// <param name="ins"></param>
        private static void DoIsolate(Document doc, View3D activeView, FamilyInstance ins)
        {


            Transaction trans = new Transaction(doc, "隔离族实例并调整视图");
            try
            {
                trans.Start();
                OptFailure.DealwithFailure(trans);
                // 4. 隔离族实例（隐藏其他所有元素）
                List<ElementId> idsToIsolate = new List<ElementId> { ins.Id };
                activeView.IsolateElementsTemporary(idsToIsolate);

                trans.Commit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                trans.RollBack();
            }
        }

        private static void ExitIsolate(Document doc, Autodesk.Revit.DB.View activeView)
        {
            //4.退出临时隔离
            using (Transaction trans = new Transaction(doc, "退出临时隔离"))
            {
                trans.Start();
                //退出临时隔离
                OptFailure.DealwithFailure(trans);
                activeView.TemporaryViewModes.DeactivateMode(
                    TemporaryViewMode.TemporaryHideIsolate);
                ////退出所有临时模式
                //activeView.TemporaryViewModes.DeactivateAllModes();
                trans.Commit();
            }
        }

    }


}

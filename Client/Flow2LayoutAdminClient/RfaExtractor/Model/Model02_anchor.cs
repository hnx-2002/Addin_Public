using Autodesk.Revit.DB;
using System;

namespace Flow2LayoutAdminClient
{
    /// <summary>
    /// 族锚点信息
    /// </summary>
    public class Model02_anchor
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 族Id
        /// </summary>
        public Guid Model01_rfa_id { get; set; }

        /// <summary>
        /// 锚点信息
        /// </summary>
        public string Anchor_title { get; set; }

        ///// <summary>
        ///// 锚点类型
        ///// </summary>
        //public string Anchor_io { get; set; }

        ///// <summary>
        ///// 锚点物料
        ///// </summary>
        //public string Anchor_material { get; set; }

        /// <summary>
        /// 面类型("圆"/"方"/"椭圆")
        /// </summary>
        public string Anchor_face_type { get; set; }

        /// <summary>
        /// 直径(mm)
        /// </summary>
        public double Diameter { get; set; }

        /// <summary>
        /// 长(mm)
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// 宽(mm)
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 椭圆a(mm)
        /// </summary>
        public double Radius_a { get; set; }

        /// <summary>
        /// 椭圆b(mm)
        /// </summary>
        public double Radius_b { get; set; }

        /// <summary>
        /// 锚点中心x坐标
        /// </summary>
        public double Anchor_center_x { get; set; }

        /// <summary>
        /// 锚点中心y坐标
        /// </summary>
        public double Anchor_center_y { get; set; }

        /// <summary>
        /// 锚点中心z坐标
        /// </summary>
        public double Anchor_center_z { get; set; }

        /// <summary>
        /// 锚点法向量x坐标
        /// </summary>
        public double Anchor_normal_x { get; set; }

        /// <summary>
        /// 锚点法向量y坐标
        /// </summary>
        public double Anchor_normal_y { get; set; }

        /// <summary>
        /// 锚点法向量z坐标
        /// </summary>
        public double Anchor_normal_z { get; set; }

        public static Model02_anchor Cast(Guid rfaId, string title,
            string faceType, double val1, double val2,
            XYZ center, XYZ normal)
        {
            var newModel = new Model02_anchor();
            newModel.Id = Guid.NewGuid();
            newModel.Model01_rfa_id = rfaId;
            newModel.Anchor_title = title;
            //newModel.Anchor_io = inClass.Anchor_io;
            //newModel.Anchor_material = inClass.Anchor_material;
            newModel.Anchor_face_type = faceType;

            if (faceType == "圆")
            {
                newModel.Diameter = val1;
            }
            else if (faceType == "方")
            {
                newModel.Length = val1;
                newModel.Width = val2;
            }
            else if (faceType == "椭圆")
            {
                newModel.Radius_a = val1;
                newModel.Radius_b = val2;
            }

            newModel.Anchor_center_x = center.X;
            newModel.Anchor_center_y = center.Y;
            newModel.Anchor_center_z = center.Z;
            newModel.Anchor_normal_x = normal.X;
            newModel.Anchor_normal_y = normal.Y;
            newModel.Anchor_normal_z = normal.Z;
            return newModel;
        }


        public static Model02_anchor TransPnAnchorToEqAnchor(Model02_anchor pnAnchor, Guid rfaId)
        {
            var eqAnchor = new Model02_anchor();
            eqAnchor.Id = pnAnchor.Id;
            eqAnchor.Model01_rfa_id = rfaId;
            eqAnchor.Anchor_title = pnAnchor.Anchor_title;
            //eqAnchor.Anchor_io = pnAnchor.Anchor_io;
            //eqAnchor.Anchor_material = pnAnchor.Anchor_material;
            eqAnchor.Anchor_face_type = pnAnchor.Anchor_face_type;
            eqAnchor.Diameter = pnAnchor.Diameter;
            eqAnchor.Length = pnAnchor.Length;
            eqAnchor.Width = pnAnchor.Width;
            eqAnchor.Radius_a = pnAnchor.Radius_a;
            eqAnchor.Radius_b = pnAnchor.Radius_b;
            eqAnchor.Anchor_center_x = pnAnchor.Anchor_center_x;
            eqAnchor.Anchor_center_y = pnAnchor.Anchor_center_y;
            eqAnchor.Anchor_center_z = pnAnchor.Anchor_center_z;
            eqAnchor.Anchor_normal_x = -pnAnchor.Anchor_normal_x;
            eqAnchor.Anchor_normal_y = -pnAnchor.Anchor_normal_y;
            eqAnchor.Anchor_normal_z = -pnAnchor.Anchor_normal_z;
            return eqAnchor;


        }

        ///// <summary>
        ///// 新锚点_圆形
        ///// </summary>
        ///// <param name="rfaId">族id</param>
        ///// <param name="diameter">圆直径</param>   
        ///// <param name="center">面中心</param> 
        ///// <param name="faceNormal">面法向量</param>
        ///// <returns></returns>     
        //public static Model02_anchor NewAnchor_Circle(Guid rfaId,
        //    double diameter, XYZ center, XYZ faceNormal)
        //{
        //    var newAnchor = new Model02_anchor();
        //    newAnchor.Id = Guid.NewGuid();
        //    newAnchor.Model01_rfa_id = rfaId;
        //    newAnchor.Anchor_face_type = "圆";
        //    newAnchor.Diameter = diameter;
        //    newAnchor.Anchor_center_x = center.X;
        //    newAnchor.Anchor_center_y = center.Y;
        //    newAnchor.Anchor_center_z = center.Z;
        //    newAnchor.Anchor_normal_x = faceNormal.X;
        //    newAnchor.Anchor_normal_y = faceNormal.Y;
        //    newAnchor.Anchor_normal_z = faceNormal.Z;
        //    return newAnchor;
        //}

        ///// <summary>
        ///// 新锚点_矩形
        ///// </summary>
        ///// <param name="rfaId">族id</param>
        ///// <param name="length">矩形长</param>
        ///// <param name="width">矩形宽</param> 
        ///// <param name="center">面中心</param>
        ///// <param name="faceNormal">面法向量</param>
        ///// <returns></returns>
        //public static Model02_anchor NewAnchor_Rec(Guid rfaId,
        //    double length, double width, XYZ center, XYZ faceNormal)
        //{
        //    var newAnchor = new Model02_anchor();
        //    newAnchor.Id = Guid.NewGuid();
        //    newAnchor.Model01_rfa_id = rfaId;
        //    newAnchor.Anchor_face_type = "方";
        //    newAnchor.Length = length;
        //    newAnchor.Width = width;
        //    newAnchor.Anchor_center_x = center.X;
        //    newAnchor.Anchor_center_y = center.Y;
        //    newAnchor.Anchor_center_z = center.Z;
        //    newAnchor.Anchor_normal_x = faceNormal.X;
        //    newAnchor.Anchor_normal_y = faceNormal.Y;
        //    newAnchor.Anchor_normal_z = faceNormal.Z;
        //    return newAnchor;
        //}

        ///// <summary>
        ///// 新锚点_椭圆形
        ///// </summary> 
        ///// <param name="rfaId">族id</param>
        ///// <param name="radiusX">椭圆长轴</param>
        ///// <param name="radiusY">椭圆短轴</param>    
        ///// <param name="center">面中心</param> 
        ///// <param name="faceNormal">面法向量</param>
        ///// <returns></returns>
        //public static Model02_anchor NewAnchor_Ellipse(Guid rfaId,
        //    double radiusX, double radiusY, XYZ center, XYZ faceNormal)
        //{
        //    var newAnchor = new Model02_anchor();
        //    newAnchor.Id = Guid.NewGuid();
        //    newAnchor.Model01_rfa_id = rfaId;
        //    newAnchor.Anchor_face_type = "椭圆";
        //    newAnchor.Radius_a = radiusX;
        //    newAnchor.Radius_b = radiusY;
        //    newAnchor.Anchor_center_x = center.X;
        //    newAnchor.Anchor_center_y = center.Y;
        //    newAnchor.Anchor_center_z = center.Z;
        //    newAnchor.Anchor_normal_x = faceNormal.X;
        //    newAnchor.Anchor_normal_y = faceNormal.Y;
        //    newAnchor.Anchor_normal_z = faceNormal.Z;
        //    return newAnchor;
        //}
    }

}

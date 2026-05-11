/**
 * model02_anchor
 * 设备族锚点
 */
export interface Model02_anchor_Class {
  /** 主键Id */
  id: string;
  /** 族Id */
  model01_rfa_id: string | null;
  /** 锚点信息 */
  anchor_title: string | null;
  /** 锚点类型 */
  anchor_io: string | null;
  /** 锚点物料 */
  anchor_material: string | null;
  /** 面类型 */
  anchor_face_type: string | null;
  /** 直径(mm) */
  diameter: number | null;
  /** 长(mm) */
  length: number | null;
  /** 宽(mm) */
  width: number | null;
  /** 椭圆a(mm) */
  radius_a: number | null;
  /** 椭圆b(mm) */
  radius_b: number | null;
  /** 锚点中心x坐标 */
  anchor_center_x: number | null;
  /** 锚点中心y坐标 */
  anchor_center_y: number | null;
  /** 锚点中心z坐标 */
  anchor_center_z: number | null;
  /** 锚点面法向量x坐标 */
  anchor_normal_x: number | null;
  /** 锚点法向量y坐标 */
  anchor_normal_y: number | null;
  /** 锚点法向量z坐标 */
  anchor_normal_z: number | null;
  /** 创建账号 */
  create_account: string | null;
  /** 创建人 */
  create_username: string | null;
  /** 创建时间 */
  create_time: number | null;
  /** 更新账号 */
  update_account: string | null;
  /** 更新人 */
  update_username: string | null;
  /** 更新时间 */
  update_time: number | null;
  /** 备注 */
  remark: string | null;
}
/**
 * model02_anchor检索类
 * 设备族锚点
 */
export interface Model02_anchor_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 族Id */
  model01_rfa_id: string | null;
  /** 锚点信息 */
  anchor_title: string | null;
  /** 锚点类型 */
  anchor_io: string | null;
  /** 锚点物料 */
  anchor_material: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

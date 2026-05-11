/**
 * yield03_ancillary
 * 提资建模
 */
export interface Yield03_ancillary_Class {
  /** Id */
  id: string;
  /** 任务Id */
  task01_base_id: string;
  /** 排序 */
  sort: number | null;
  /** 布置标题 */
  layout_title: string | null;
  /** 布置原则 */
  layout_note: string | null;
  /** 附属模型类型 */
  ancillary_type: string | null;
  /** 构件名称 */
  item_name: string | null;
  /** 布置x坐标 */
  location_x: number | null;
  /** 布置y坐标 */
  location_y: number | null;
  /** 布置z坐标 */
  location_z: number | null;
  /** 第二点x坐标 */
  p2_x: number | null;
  /** 第二点y坐标 */
  p2_y: number | null;
  /** 第三点z坐标 */
  p2_z: number | null;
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
 * yield03_ancillary检索类
 * 提资建模
 */
export interface Yield03_ancillary_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务Id */
  task01_base_id: string;
  /** 布置标题 */
  layout_title: string | null;
  /** 构件名称 */
  item_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

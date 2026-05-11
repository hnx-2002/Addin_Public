/**
 * flow02_anchor
 * 设备锚点
 */
export interface Flow02_anchor_Class {
  /** id */
  id: string;
  /** 任务Id */
  flow01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 设备标签 */
  equip_label: string | null;
  /** 锚点信息 */
  anchor_title: string | null;
  /** 锚点类型 */
  anchor_io: string | null;
  /** 锚点物料 */
  anchor_material: string | null;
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
 * flow02_anchor检索类
 * 设备锚点
 */
export interface Flow02_anchor_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务Id */
  flow01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 设备标签 */
  equip_label: string | null;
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

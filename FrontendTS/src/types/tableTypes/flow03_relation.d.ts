/**
 * flow03_relation
 * 设备关联
 */
export interface Flow03_relation_Class {
  /** id */
  id: string;
  /** 任务Id */
  flow01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 设备编号 */
  equip_from_code: string | null;
  /** 设备编号 */
  equip_to_code: string | null;
  /** 来自锚点Id */
  anchor_from_id: string | null;
  /** 目标锚点Id */
  anchor_to_id: string | null;
  /** 关联非标信息 */
  relation_pn: string | null;
  /** 非标编号 */
  pn_code: string | null;
  /** 物料 */
  material: string | null;
  /** 能力 */
  capacity: number | null;
  /** 单位 */
  unit: string | null;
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
 * flow03_relation检索类
 * 设备关联
 */
export interface Flow03_relation_Search {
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
  equip_from_code: string | null;
  /** 设备编号 */
  equip_to_code: string | null;
  /** 来自锚点Id */
  anchor_from_id: string | null;
  /** 目标锚点Id */
  anchor_to_id: string | null;
  /** 关联非标信息 */
  relation_pn: string | null;
  /** 非标编号 */
  pn_code: string | null;
  /** 物料 */
  material: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

/**
 * equiplist02_equip
 * 设备台账
 */
export interface Equiplist02_equip_Class {
  /** id */
  id: string;
  /** 任务Id */
  equiplist01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 排序 */
  sort: number | null;
  /** 层级(顶层为0,子设备为1，以此类推) */
  level: number | null;
  /** 父级设备编码 */
  parent_code: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 设备名 */
  equip_name: string | null;
  /** 生产厂家(设备表备注) */
  manufacturer: string | null;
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
 * equiplist02_equip检索类
 * 设备台账
 */
export interface Equiplist02_equip_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务Id */
  equiplist01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 父级设备编码 */
  parent_code: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 设备名 */
  equip_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

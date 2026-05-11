/**
 * equiplist03_para
 * 设备参数
 */
export interface Equiplist03_para_Class {
  /** Id */
  id: string;
  /** 任务Id */
  equiplist01_task_id: string;
  /** 项目编号(冗余) */
  project_code: string | null;
  /** 子项编号(冗余) */
  workshop_code: string | null;
  /** 设备Id */
  equiplist02_equip_id: string;
  /** 设备编号 */
  equip_code: string | null;
  /** 排序 */
  sort: number | null;
  /** 参数名 */
  para_name: string | null;
  /** 参数类型 */
  para_type: string | null;
  /** 参数单位 */
  para_unit: string | null;
  /** 参数值 */
  para_value: string | null;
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
 * equiplist03_para检索类
 * 设备参数
 */
export interface Equiplist03_para_Search {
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
  /** 设备Id */
  equiplist02_equip_id: string;
  /** 设备编号 */
  equip_code: string | null;
  /** 参数名 */
  para_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

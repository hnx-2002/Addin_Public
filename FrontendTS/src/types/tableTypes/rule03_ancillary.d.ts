/**
 * rule03_ancillary
 * 提资布置规则
 */
export interface Rule03_ancillary_Class {
  /** 主键Id */
  id: string;
  /** 子项编号 */
  workshop_code: string | null;
  /** 排序 */
  sort: number | null;
  /** 布置操作名称 */
  step_name: string | null;
  /** 布置说明 */
  step_note: string | null;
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
 * rule03_ancillary检索类
 * 提资布置规则
 */
export interface Rule03_ancillary_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 子项编号 */
  workshop_code: string | null;
  /** 布置操作名称 */
  step_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

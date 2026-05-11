/**
 * dict_revit04_display_unit
 * 显示单位
 */
export interface Dict_revit04_display_unit_Class {
  /** 主键Id */
  id: string;
  /** 单位类型 */
  display_unit_type_key: string | null;
  /** 单位名称 */
  display_unit_type_val: string | null;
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
 * dict_revit04_display_unit检索类
 * 显示单位
 */
export interface Dict_revit04_display_unit_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 单位类型 */
  display_unit_type_key: string | null;
  /** 单位名称 */
  display_unit_type_val: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

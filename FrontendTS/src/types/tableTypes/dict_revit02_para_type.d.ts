/**
 * dict_revit02_para_type
 * 参数类型
 */
export interface Dict_revit02_para_type_Class {
  /** 主键Id */
  id: string;
  /** 参数类型 */
  para_type_key: string | null;
  /** 类型名称 */
  para_type_val: string | null;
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
 * dict_revit02_para_type检索类
 * 参数类型
 */
export interface Dict_revit02_para_type_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 参数类型 */
  para_type_key: string | null;
  /** 类型名称 */
  para_type_val: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

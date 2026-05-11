/**
 * dict_revit01_para_group
 * 参数分组
 */
export interface Dict_revit01_para_group_Class {
  /** 主键Id */
  id: string;
  /** 参数分组 */
  group_type_key: string | null;
  /** 分组名称 */
  group_type_val: string | null;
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
 * dict_revit01_para_group检索类
 * 参数分组
 */
export interface Dict_revit01_para_group_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 参数分组 */
  group_type_key: string | null;
  /** 分组名称 */
  group_type_val: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

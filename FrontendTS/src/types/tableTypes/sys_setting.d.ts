/**
 * sys_setting
 * 系统配置
 */
export interface Sys_setting_Class {
  /** id */
  id: string;
  /** 编码 */
  setting_code: string | null;
  /** 配置值 */
  setting_value: string | null;
  /** 配置类型 */
  setting_type: string | null;
  /** 描述 */
  description: string | null;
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
 * sys_setting检索类
 * 系统配置
 */
export interface Sys_setting_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 编码 */
  setting_code: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

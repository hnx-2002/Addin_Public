/**
 * revit_dll
 * Revit方法包
 */
export interface Revit_dll_Class {
  /** id */
  id: string;
  /** 包类型 */
  dll_type: string | null;
  /** 方法文件名 */
  file_name: string | null;
  /** 文件大小 */
  file_size: number | null;
  /** 文件地址 */
  file_path: string | null;
  /** dll版本号 */
  dll_version: string | null;
  /** 提取到的方法总数 */
  method_count: number | null;
  /** 功能说明 */
  dll_note: string | null;
  /** 本次上传或更新的说明 */
  change_note: string | null;
  /** 状态 */
  status: number | null;
  /** 错误信息 */
  error_text: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 创建人姓名 */
  create_username: string | null;
  /** 创建时间 */
  create_time: number | null;
  /** 更新账号 */
  update_account: string | null;
  /** 更新人姓名 */
  update_username: string | null;
  /** 更新时间 */
  update_time: number | null;
  /** 备注 */
  remark: string | null;
}
/**
 * revit_dll检索类
 * Revit方法包
 */
export interface Revit_dll_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 包类型 */
  dll_type: string | null;
  /** 方法文件名 */
  file_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

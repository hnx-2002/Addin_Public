/**
 * equiplist01_task
 * 设备表任务
 */
export interface Equiplist01_task_Class {
  /** Id */
  id: string;
  /** 任务标题 */
  task_title: string | null;
  /** 项目编号 */
  project_code: string | null;
  /** 子项编号 */
  workshop_code: string | null;
  /** 设备表 */
  equip_list_path: string | null;
  /** 资源文件名称 */
  file_name: string | null;
  /** 文件扩展名 */
  file_ext: string | null;
  /** 文件大小 */
  file_size: number | null;
  /** 解析工具服务Id */
  analyze_id: string | null;
  /** 解析地址 */
  result_path: string | null;
  /** 状态 */
  status: number | null;
  /** 错误信息 */
  error_text: string | null;
  /** 归档 */
  is_archived: number | null;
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
 * equiplist01_task检索类
 * 设备表任务
 */
export interface Equiplist01_task_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务标题 */
  task_title: string | null;
  /** 项目编号 */
  project_code: string | null;
  /** 子项编号 */
  workshop_code: string | null;
  /** 资源文件名称 */
  file_name: string | null;
  /** 文件扩展名 */
  file_ext: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

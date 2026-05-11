/**
 * task01_base
 * 建模任务
 */
export interface Task01_base_Class {
  /** Id */
  id: string;
  /** 任务标题 */
  task_title: string | null;
  /** 项目编号 */
  project_code: string | null;
  /** 子项编号 */
  workshop_code: string | null;
  /** 任务Id */
  equiplist01_task_id: string;
  /** 任务Id */
  flow01_task_id: string;
  /** 状态 */
  status: number | null;
  /** 错误信息 */
  error_msg: string | null;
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
 * task01_base检索类
 * 建模任务
 */
export interface Task01_base_Search {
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
  /** 任务Id */
  equiplist01_task_id: string;
  /** 任务Id */
  flow01_task_id: string;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

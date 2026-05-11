/**
 * task04_log
 * 任务执行记录
 */
export interface Task04_log_Class {
  /** Id */
  id: string;
  /** 任务Id */
  task01_base_id: string | null;
  /** 记录类型 */
  log_type: string | null;
  /** 上一级任务 */
  parent_id: string | null;
  /** 层级 */
  level: number | null;
  /** 排序 */
  sort: number | null;
  /** 上下文 */
  context: string | null;
  /** LLM的回答 */
  answer: string | null;
  /** 整理后的结果 */
  result: string | null;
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
 * task04_log检索类
 * 任务执行记录
 */
export interface Task04_log_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务Id */
  task01_base_id: string | null;
  /** 上一级任务 */
  parent_id: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

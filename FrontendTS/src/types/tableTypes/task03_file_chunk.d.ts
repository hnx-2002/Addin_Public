/**
 * task03_file_chunk
 * 文件分块
 */
export interface Task03_file_chunk_Class {
  /** Id */
  id: string;
  /** 任务id */
  task01_base_id: string | null;
  /** 文件Id */
  task02_file_id: string | null;
  /** 版本号 */
  rev: string | null;
  /** 排序 */
  sort: number | null;
  /** 页码 */
  page: number | null;
  /** 隶属目录 */
  catalog: string | null;
  /** 文本内容 */
  text: string | null;
  /** 类别 */
  category: number | null;
  /** 独立文件地址(嵌入图片时起作用) */
  single_file_path: string | null;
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
 * task03_file_chunk检索类
 * 文件分块
 */
export interface Task03_file_chunk_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务id */
  task01_base_id: string | null;
  /** 文件Id */
  task02_file_id: string | null;
  /** 版本号 */
  rev: string | null;
  /** 类别 */
  category: number | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

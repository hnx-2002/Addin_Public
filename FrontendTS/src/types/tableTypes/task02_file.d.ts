/**
 * task02_file
 * 任务文件
 */
export interface Task02_file_Class {
  /** Id */
  id: string;
  /** 任务id */
  task01_base_id: string | null;
  /** 父级Id */
  parent_id: string | null;
  /** 排序 */
  sort: number | null;
  /** 是否为叶子节点 */
  is_leaf: number | null;
  /** 资源地址 */
  file_path: string | null;
  /** 资源文件名称 */
  file_name: string | null;
  /** 文件扩展名 */
  file_ext: string | null;
  /** 文件大小 */
  file_size: number | null;
  /** 资料关键字 */
  file_key_words: string | null;
  /** 预览地址 */
  preview_path: string | null;
  /** 截图地址 */
  shotcut_path: string | null;
  /** 描述 */
  discription: string | null;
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
 * task02_file检索类
 * 任务文件
 */
export interface Task02_file_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务id */
  task01_base_id: string | null;
  /** 父级Id */
  parent_id: string | null;
  /** 资源文件名称 */
  file_name: string | null;
  /** 文件扩展名 */
  file_ext: string | null;
  /** 资料关键字 */
  file_key_words: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

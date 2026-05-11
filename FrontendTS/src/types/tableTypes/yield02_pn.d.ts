/**
 * yield02_pn
 * 非标建模
 */
export interface Yield02_pn_Class {
  /** Id */
  id: string;
  /** 任务Id */
  task01_base_id: string;
  /** 排序 */
  sort: number | null;
  /** 布置标题 */
  layout_title: string | null;
  /** 布置原则 */
  layout_note: string | null;
  /** 主路径能力 */
  main_capacity: string | null;
  /** 相关设备关联关系id */
  flow03_relation_id: string | null;
  /** 非标编号 */
  pn_code: string | null;
  /** 典型非标名称 */
  spec_name: string | null;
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
 * yield02_pn检索类
 * 非标建模
 */
export interface Yield02_pn_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 任务Id */
  task01_base_id: string;
  /** 布置标题 */
  layout_title: string | null;
  /** 相关设备关联关系id */
  flow03_relation_id: string | null;
  /** 非标编号 */
  pn_code: string | null;
  /** 典型非标名称 */
  spec_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

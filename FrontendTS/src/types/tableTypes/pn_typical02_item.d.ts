/**
 * pn_typical02_item
 * 典型非标构件
 */
export interface Pn_typical02_item_Class {
  /** id */
  id: string;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 零件id */
  pn_base01_item_id: string | null;
  /** 排序 */
  sort: number | null;
  /** 零件名(冗余) */
  part_name: string | null;
  /** 点位或构件描述 */
  description: string | null;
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
 * pn_typical02_item检索类
 * 典型非标构件
 */
export interface Pn_typical02_item_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 零件id */
  pn_base01_item_id: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

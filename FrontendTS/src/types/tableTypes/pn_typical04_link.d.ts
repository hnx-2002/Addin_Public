/**
 * pn_typical04_link
 * 典型非标连接
 */
export interface Pn_typical04_link_Class {
  /** id */
  id: string;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 配置中上一个构件id */
  from_pn_typical02_item_id: string | null;
  /** 配置中下一个构件id */
  to_pn_typical02_item_id: string | null;
  /** 连接名(用于多进出口的连接判断) */
  link_name: string | null;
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
 * pn_typical04_link检索类
 * 典型非标连接
 */
export interface Pn_typical04_link_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 配置中上一个构件id */
  from_pn_typical02_item_id: string | null;
  /** 配置中下一个构件id */
  to_pn_typical02_item_id: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

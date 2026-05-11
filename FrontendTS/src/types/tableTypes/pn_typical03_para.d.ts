/**
 * pn_typical03_para
 * 典型非标参数
 */
export interface Pn_typical03_para_Class {
  /** id */
  id: string;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 典型非标零件Id */
  pn_typical02_item_id: string | null;
  /** 排序 */
  sort: number | null;
  /** 是类型参数 */
  is_symbol_para: number | null;
  /** 参数名称 */
  para_name: string | null;
  /** 参数组(对应ParameterGroup) */
  para_group: string | null;
  /** 参数类型(对应ParameterType) */
  para_type: string;
  /** 单位类型(对应UnitType) */
  unit_type: string | null;
  /** 当前参数值 */
  current_value: string | null;
  /** 单位 */
  unit: string | null;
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
 * pn_typical03_para检索类
 * 典型非标参数
 */
export interface Pn_typical03_para_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 典型非标Id */
  pn_typical01_model_id: string | null;
  /** 典型非标零件Id */
  pn_typical02_item_id: string | null;
  /** 参数名称 */
  para_name: string | null;
  /** 参数组(对应ParameterGroup) */
  para_group: string | null;
  /** 参数类型(对应ParameterType) */
  para_type: string;
  /** 单位类型(对应UnitType) */
  unit_type: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

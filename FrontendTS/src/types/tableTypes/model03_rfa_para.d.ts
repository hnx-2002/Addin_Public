/**
 * model03_rfa_para
 * 设备族
 */
export interface Model03_rfa_para_Class {
  /** 主键Id */
  id: string;
  /** 族Id */
  model01_rfa_id: string | null;
  /** 排序 */
  sort: number | null;
  /** 参数名称 */
  para_name: string | null;
  /** 参数组(对应ParameterGroup) */
  para_group: string | null;
  /** 参数类型(对应ParameterType) */
  para_type: string;
  /** 单位类型(对应UnitType) */
  unit_type: string | null;
  /** 读取参数时的默认值 */
  default_val: string | null;
  /** 单位 */
  unit: string | null;
  /** 是类型参数 */
  is_symbol_para: number | null;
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
 * model03_rfa_para检索类
 * 设备族
 */
export interface Model03_rfa_para_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 族Id */
  model01_rfa_id: string | null;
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

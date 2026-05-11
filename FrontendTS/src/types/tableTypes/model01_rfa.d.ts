/**
 * model01_rfa
 * 设备族
 */
export interface Model01_rfa_Class {
  /** 主键Id */
  id: string;
  /** 来自历史库 */
  is_from_history: number | null;
  /** 项目编号 */
  project_code: string | null;
  /** 子项编号 */
  workshop_code: string | null;
  /** 族实例Id */
  instance_id: number | null;
  /** 族类型名 */
  symbol_name: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 族文件地址 */
  rfa_path: string | null;
  /** 族预览地址 */
  glb_path: string | null;
  /** 族文件名称 */
  file_name: string | null;
  /** 族文件大小 */
  file_size: number | null;
  /** 标准设备类型 */
  standard_equip_type: string | null;
  /** 标准设备名称 */
  standard_equip_name: string | null;
  /** 名称 */
  equip_name: string | null;
  /** 设备规格 */
  equip_type: string | null;
  /** 设备型号 */
  equip_spec: string | null;
  /** 设备能力 */
  equip_capacity: string | null;
  /** 其他说明 */
  note: string | null;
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
 * model01_rfa检索类
 * 设备族
 */
export interface Model01_rfa_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 来自历史库 */
  is_from_history: number | null;
  /** 项目编号 */
  project_code: string | null;
  /** 子项编号 */
  workshop_code: string | null;
  /** 设备编号 */
  equip_code: string | null;
  /** 族文件地址 */
  rfa_path: string | null;
  /** 族预览地址 */
  glb_path: string | null;
  /** 族文件名称 */
  file_name: string | null;
  /** 标准设备类型 */
  standard_equip_type: string | null;
  /** 标准设备名称 */
  standard_equip_name: string | null;
  /** 名称 */
  equip_name: string | null;
  /** 设备规格 */
  equip_type: string | null;
  /** 设备型号 */
  equip_spec: string | null;
  /** 设备能力 */
  equip_capacity: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

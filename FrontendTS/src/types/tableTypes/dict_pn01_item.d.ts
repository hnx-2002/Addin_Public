/**
 * dict_pn01_item
 * 非标零件
 */
export interface Dict_pn01_item_Class {
  /** id */
  id: string;
  /** 族名 */
  family_name: string | null;
  /** Revit类型 */
  category: string | null;
  /** 类型(圆,方) */
  part_type: string | null;
  /** 排序 */
  sort: number | null;
  /** 单件名称(非标明细表) */
  part_name: string | null;
  /** 规格名称(非标明细表) */
  spec_name: string | null;
  /** 族文件地址 */
  rfa_path: string | null;
  /** 展示用glb文件地址 */
  glb_path: string | null;
  /** 族初始方向(某轴正/负方向) */
  initial_direction: string | null;
  /** 原点沿X轴方向偏移量(mm) */
  origin_offset_x: number | null;
  /** 原点沿Y轴方向偏移量(mm) */
  origin_offset_y: number | null;
  /** 原点沿Z轴方向偏移量(mm) */
  origin_offset_z: number | null;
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
 * dict_pn01_item检索类
 * 非标零件
 */
export interface Dict_pn01_item_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 族名 */
  family_name: string | null;
  /** 类型(圆,方) */
  part_type: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

/**
 * dict01_equip_type
 * 设备类型
 */
export interface Dict01_equip_type_Class {
  /** 主键Id */
  id: string;
  /** 父级设备Id */
  parent_id: string | null;
  /** 排序 */
  sort: number | null;
  /** 特征编码 */
  equip_pattern: string | null;
  /** 名称 */
  equip_name: string | null;
  /** 大类分类 */
  up_type: string | null;
  /** 子类分类 */
  sub_type: string | null;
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
 * dict01_equip_type检索类
 * 设备类型
 */
export interface Dict01_equip_type_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 父级设备Id */
  parent_id: string | null;
  /** 特征编码 */
  equip_pattern: string | null;
  /** 名称 */
  equip_name: string | null;
  /** 大类分类 */
  up_type: string | null;
  /** 子类分类 */
  sub_type: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

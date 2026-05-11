/**
 * pn_typical01_model
 * 典型非标
 */
export interface Pn_typical01_model_Class {
  /** id */
  id: string;
  /** 典型非标分类 */
  scheme_type: string | null;
  /** 典型非标名称(如，小烟囱，风机到收尘器等) */
  scheme_name: string | null;
  /** 说明 */
  description: string | null;
  /** 展示用glb文件地址 */
  preview_glb_path: string | null;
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
 * pn_typical01_model检索类
 * 典型非标
 */
export interface Pn_typical01_model_Search {
  /** 页码 */
  page: number;
  /** 单页数量 */
  pageSize: number;
  /** 典型非标分类 */
  scheme_type: string | null;
  /** 典型非标名称(如，小烟囱，风机到收尘器等) */
  scheme_name: string | null;
  /** 创建账号 */
  create_account: string | null;
  /** 更新账号 */
  update_account: string | null;
}

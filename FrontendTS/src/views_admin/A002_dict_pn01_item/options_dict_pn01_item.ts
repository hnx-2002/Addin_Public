import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取dict_pn01_item的category选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_dict_pn01_item_category_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('公制机械设备'), value: 'OST_MechanicalEquipment' },
    { label: translate.t('公制常规模型'), value: 'OST_GenericModel' },
  ];
}

/**
 * 获取dict_pn01_item的part_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_dict_pn01_item_part_type_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('圆'), value: '圆' },
    { label: translate.t('方'), value: '方' },
    { label: translate.t('支座'), value: '支座' },
    { label: translate.t('衬板'), value: '衬板' },
    { label: translate.t('其它'), value: '其它' },
  ];
}

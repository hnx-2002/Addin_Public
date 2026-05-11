import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取flow02_anchor的anchor_io选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_flow02_anchor_anchor_io_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('入口'), value: 'in' },
    { label: translate.t('出口'), value: 'out' },
    { label: translate.t('嵌入'), value: 'embed' },
  ];
}

/**
 * 获取flow02_anchor的anchor_material选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_flow02_anchor_anchor_material_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('固'), value: 'solid' },
    { label: translate.t('气'), value: 'air' },
    { label: translate.t('水'), value: 'water' },
    { label: translate.t('压缩空气'), value: 'gas' },
    { label: translate.t('二氧化碳'), value: 'co2' },
    { label: translate.t('油'), value: 'oil' },
  ];
}

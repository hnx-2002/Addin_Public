import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取yield03_ancillary的ancillary_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_yield03_ancillary_ancillary_type_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('轴网'), value: 'Grid' },
    { label: translate.t('标高'), value: 'Level' },
    { label: translate.t('楼板'), value: 'Floor' },
    { label: translate.t('柱'), value: 'Column' },
    { label: translate.t('楼梯'), value: 'Stair' },
  ];
}

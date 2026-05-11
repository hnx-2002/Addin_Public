import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取dict_pn02_para的is_symbol_para选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_dict_pn02_para_is_symbol_para_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('是'), value: 11 },
    { label: translate.t('不是'), value: 10 },
  ];
}

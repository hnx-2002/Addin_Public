import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取pn_typical03_para的is_symbol_para选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_pn_typical03_para_is_symbol_para_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [{ label: translate.t('是'), value: 11 }];
}

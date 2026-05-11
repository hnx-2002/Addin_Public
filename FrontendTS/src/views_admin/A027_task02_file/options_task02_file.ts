import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取task02_file的is_leaf选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_task02_file_is_leaf_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [{ label: translate.t('否'), value: 10 }];
}

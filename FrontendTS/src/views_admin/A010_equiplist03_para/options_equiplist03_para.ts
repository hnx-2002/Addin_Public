import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取equiplist03_para的para_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_equiplist03_para_para_type_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('字符串'), value: 'string' },
    { label: translate.t('整数'), value: 'int' },
    { label: translate.t('浮点数'), value: 'double' },
  ];
}

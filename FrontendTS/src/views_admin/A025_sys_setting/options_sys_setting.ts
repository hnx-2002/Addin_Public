import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取sys_setting的setting_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_sys_setting_setting_type_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('bool'), value: 'bool' },
    { label: translate.t('int'), value: 'int' },
    { label: translate.t('string'), value: 'string' },
  ];
}

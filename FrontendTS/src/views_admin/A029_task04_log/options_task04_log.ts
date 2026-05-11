import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取task04_log的log_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_task04_log_log_type_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('初始问题'), value: '初始问题' },
    { label: translate.t('任务分解'), value: '任务分解' },
    { label: translate.t('子任务'), value: '子任务' },
  ];
}

import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取flow01_task的status选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_flow01_task_status_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('新建'), value: 10 },
    { label: translate.t('解析中'), value: 11 },
    { label: translate.t('解析成功'), value: 12 },
    { label: translate.t('解析失败'), value: 13 },
    { label: translate.t('错误'), value: 20 },
  ];
}

import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取equiplist01_task的status选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_equiplist01_task_status_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('新建'), value: 10 },
    { label: translate.t('解析中'), value: 11 },
    { label: translate.t('解析成功'), value: 12 },
    { label: translate.t('解析失败'), value: 13 },
    { label: translate.t('转化中'), value: 21 },
    { label: translate.t('转化成功'), value: 22 },
    { label: translate.t('转化失败'), value: 23 },
    { label: translate.t('错误'), value: 30 },
  ];
}

/**
 * 获取equiplist01_task的is_archived选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_equiplist01_task_is_archived_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('否'), value: 10 },
    { label: translate.t('是'), value: 11 },
  ];
}

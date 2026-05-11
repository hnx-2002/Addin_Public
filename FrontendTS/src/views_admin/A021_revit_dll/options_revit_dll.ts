import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取revit_dll的dll_type选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_revit_dll_dll_type_options(translate: Composer<LanDict, {}, {}, keyof LanDict>) {
  return [
    { label: translate.t('查看'), value: '查看' },
    { label: translate.t('执行'), value: '执行' },
  ];
}

/**
 * 获取revit_dll的status选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_revit_dll_status_options(translate: Composer<LanDict, {}, {}, keyof LanDict>) {
  return [
    { label: translate.t('新建'), value: 10 },
    { label: translate.t('解析中'), value: 11 },
    { label: translate.t('解析成功'), value: 12 },
    { label: translate.t('解析失败'), value: 13 },
    { label: translate.t('同步中'), value: 21 },
    { label: translate.t('同步成功'), value: 22 },
    { label: translate.t('同步失败'), value: 23 },
    { label: translate.t('错误'), value: 30 },
  ];
}


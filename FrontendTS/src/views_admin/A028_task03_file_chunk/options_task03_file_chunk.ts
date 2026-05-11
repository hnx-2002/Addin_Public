import type { Composer } from 'vue-i18n';
import type { LanDict } from '../../types/LanDict.ts';

/**
 * 获取task03_file_chunk的category选项
 *
 * @export
 * @param {Composer<LanDict, {}, {}, keyof LanDict>} translate
 * @return {*}
 */
export function get_task03_file_chunk_category_options(
  translate: Composer<LanDict, {}, {}, keyof LanDict>,
) {
  return [
    { label: translate.t('未知'), value: 0 },
    { label: translate.t('文本'), value: 10 },
    { label: translate.t('图片'), value: 11 },
    { label: translate.t('表格'), value: 12 },
  ];
}

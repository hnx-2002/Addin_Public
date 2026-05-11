<script setup lang="ts">
import { ref, watch } from 'vue';
import { NSpace, NButton } from 'naive-ui';
import { XMarkdown } from 'vue-element-plus-x';
import { translate } from '@utility/i18n.ts';
import { downloadByBinary } from '@utility/frontDownload.ts';

defineExpose({ changeText });
const emit = defineEmits([]);
const inPara = defineProps({});

const fileText = ref<string>('');

// fileText.value = `
//   ## 11111.xlsx 1201 1201HP01 料斗
// 有效容积:25 m³
// 有效储量:392.857142857143 t
// 物料:Clay
// 容重:1.35 t/m³
// 最大进料粒度:Clay, max. 500 mm
// 物料水分:Clay, 15~28%
// > 在库中找到如下相关设备：
//     1. F221B 112 112HO07
//         有效容积:25 m³, 有效储量:40 t, 物料:砂岩, 容重:1.5 t/m³, 与用户要求的物料Clay不符，有效储量不满足392.86t
//     2. F203 211 211HO02
//         有效容积:25 m³, 有效储量:36 t, 物料:石灰石混合料, 容重:1.45 t/m³, 物料不符，有效储量远低于要求
// ## 11111.xlsx 1201 1201AF01 板式喂料机
// 型号:HAF 18106
// 驱动安装方式:Single Drive
// 规格:Width 1800, L=10600mm
// 物料:Clay
// 容重:1.35 t/m³
// 最大进料粒度:Clay, max. 500 mm
// 物料水分:Clay, 15~28%
// 能力:normal 500 t/h
// 给料速度: m/s
// 倾角:23 °
// 1201AF01.MT01 变频电机
// 型号:95.69
// 功率:22 kW
// 电压:380 (60Hz) V
// 转速: r/min
// 1201AF01.GB01 减速机
// 型号:
// 速比:i=
// >在库中找到如下相关设备：
//     1. F256 112 112AC02
//         设备名称:板式给料机,型号:,驱动安装方式:右装,规格:B1600x9000 mm,物料:粘土,容重:1.3 t/m³,能力:100~250 t/h,最大进料粒度:≤350 mm,给料速度:0.042-0.104 m/s,倾角:20 °,变频电机型号:YE4VF180L-4,功率:22 kW,电压:380 V,转速: r/min,减速机型号:DLPIIKAS07-400-L24-FJ02-FJ06-R,速比:i=389.56;匹配用户条件情况:物料匹配Clay(粘土),容重1.3接近1.35,宽度1600小于1800,长度9000小于10600,能力范围包含normal 500 t/h但为最大值边缘,倾角20°接近23°,驱动方式为右装但未明确是否支持Single Drive,电机功率22kW匹配,电压380V匹配
//     2. 1108 111 111AC02
//         设备名称:板式给料机,型号:BWJ230.12-00-1/2JSNF,传动形式:单传动,规格:B2300x11934 mm,物料:石灰石,能力:500~1500 t/h,最大进料粒度:≤1000x1000x1000 mm,给料速度:0.05~0.14 m/s,倾角:23°,变频电机型号:YVP 315L1-6,功率:110 kW,电压:380 V,转速:980 r/min,减速机型号:X4KH310/HH/B,速比:i=280;匹配用户条件情况:物料为石灰石不匹配Clay,但能力normal 500 t/h满足,倾角23°完全匹配,规格宽度2300>1800且长度11934>10600满足,驱动方式为单传动可视为Single Drive,电机电压380V匹配但功率110kW远超22kW不匹配

//   `;

watch(fileText, (newValue) => {
  console.log('fileText changed:', newValue);
});

function changeText(content: any) {
  // 确保content是字符串类型
  if (typeof content === 'string') {
    fileText.value = content;
  } else if (content && typeof content === 'object') {
    // 如果是对象，尝试转换为字符串
    try {
      fileText.value = JSON.stringify(content, null, 2);
    } catch (e) {
      fileText.value = String(content);
    }
  } else {
    fileText.value = String(content);
  }
}

function download() {
  if (!fileText.value) return;

  // 创建Blob对象，包含fileText内容
  const blob = new Blob([fileText.value], { type: 'text/markdown;charset=utf-8' });

  // 使用项目中的工具函数下载
  downloadByBinary(blob, 'report.md');
}
</script>

<template>
  <div class="report-show-container">
    <div class="report-show-header">
      <NSpace justify="end">
        <NButton type="primary" @click="download">{{ translate.t('下载') }}</NButton>
      </NSpace>
    </div>
    <div class="report-show-content">
      <XMarkdown :markdown="fileText"></XMarkdown>
    </div>
  </div>
</template>

<style scoped>
.report-show-container {
  display: flex;
  flex-direction: column;
  width: 100%;
  height: 100%;
}

.report-show-header {
  padding-bottom: 10px;
}

.report-show-content {
  flex: 1;
  overflow: auto;
}
</style>

<script setup lang="ts">
import { onMounted, useTemplateRef } from 'vue';
import { NFlex } from 'naive-ui';
import Layout_LeftRight from './Layout_LeftRight.vue';
import HistRefForm from './HistRefForm.vue';
import ReportShow from './ReportShow.vue';

defineExpose({});
const emit = defineEmits([]);
const inPara = defineProps({});

const ReportShowRef = useTemplateRef('ReportShowRef'); //loading控件

onMounted(() => {});

function changeContent(content: string) {
  ReportShowRef.value?.changeText(content);
}
</script>

<template>
  <div class="hist-ref-container">
    <Layout_LeftRight :LeftWidth="'350px'">
      <template #top>
        <NFlex justify="space-between" align="center">
          <h2>历史设备检索</h2>
          <div class="usage-info">
            使用说明：上传准备报价的设备表文件,格式不限，本系统将会检索历史项目推荐参考设备
          </div>
          <div style="width: 10px"></div>
        </NFlex>
      </template>
      <template #left>
        <HistRefForm @submitResult="changeContent"></HistRefForm>
      </template>
      <template #right>
        <ReportShow ref="ReportShowRef" style="flex: 1; height: 100%"></ReportShow>
      </template>
    </Layout_LeftRight>
  </div>
</template>
<style scoped>
.hist-ref-container {
  width: 100%;
  height: 100%;
  overflow: hidden;
}
.top-content {
  display: flex;
  align-items: flex-start;
  justify-content: center;
  position: relative;
}

.top-content h2 {
  margin: 0;
  text-align: center;
}

.top-content .usage-info {
  position: absolute;
  right: 10px;
  top: 10px;
  font-size: 14px;
  color: #666;
}
</style>

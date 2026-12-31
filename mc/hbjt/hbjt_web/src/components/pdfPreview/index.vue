<template>
  <div class="pdf-preview pdf-wrap">
    <vue-pdf-embed :source="state.source" class="vue-pdf-embed" :page="state.pageNum" />
  </div>
  <div class="page-tool">
    <div class="page-tool-item" @click="lastPage">上一页</div>
    <div class="page-tool-item">{{ state.pageNum }}/{{ state.numPages }}</div>
    <div class="page-tool-item" @click="nextPage">下一页</div>
  </div>
</template>
<script setup lang="ts">
import { reactive, onMounted } from 'vue';
import VuePdfEmbed from 'vue-pdf-embed';
import { createLoadingTask } from 'vue3-pdfjs';
// 获得总页数
const props = defineProps({
  pdfUrl: {
    type: String,
    required: true,
  },
});
const state = reactive({
  source: props.pdfUrl, // 预览pdf文件地址
  pageNum: 1, // 当前页面
  numPages: 0, // 总页数
});
onMounted(() => {
  const loadingTask = createLoadingTask(state.source);
  loadingTask.promise.then((pdf: { numPages: number }) => {
    state.numPages = pdf.numPages;
  });
});
watch(() => props.pdfUrl, () => {
  state.source = props.pdfUrl;
});
function lastPage() {
  if (state.pageNum > 1) {
    state.pageNum -= 1;
  }
}

function nextPage() {
  if (state.pageNum < state.numPages) {
    state.pageNum += 1;
  }
}

</script>
<style lang="css" scoped>
.pdf-preview {
  position: relative;
  height: 450px;
  box-sizing: border-box;
}

.pdf-wrap {
  overflow-y: auto;
}

.vue-pdf-embed {
  text-align: center;
  width: 515px;
  border: 1px solid #e5e5e5;
  margin: 0 auto;
  box-sizing: border-box;
  transform: scale(1.3, 1.3);
  transform-origin: top;
}

.page-tool {
  position: absolute;
  bottom: 70px;
  padding-left: 15px;
  padding-right: 15px;
  display: flex;
  align-items: center;
  background: rgb(66, 66, 66);
  color: white;
  border-radius: 19px;
  z-index: 100;
  cursor: pointer;
  margin-left: 50%;
  transform: translateX(-50%);
}

.page-tool-item {
  padding: 8px 15px;
  padding-left: 10px;
  cursor: pointer;
}
</style>

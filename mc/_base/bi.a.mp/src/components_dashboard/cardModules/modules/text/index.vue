<template>
  <!-- 文本  -->
  <div class="text-main">
    <div class="htmlbox" v-if="textContemt" v-html="textContemt"></div>
    <div v-else>请输入文本内容</div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

const props = defineProps<{
  propItemInfo?: any
}>()

const textContemt = ref()
const init = () => {
  textContemt.value = props.propItemInfo?.definition?.settings?.elementSet?.content || ''
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.text-main {
  height: 100%;
  display: flex;
  align-items: center;
  .htmlbox {
    width: 100%;
    height: 100%;
    overflow: auto;
  }
}
[data-theme='dark'][data-pagetype='dashboard'] .htmlbox {
  color: #ddd;
}
</style>

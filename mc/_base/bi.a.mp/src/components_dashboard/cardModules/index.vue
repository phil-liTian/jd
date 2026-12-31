<template>
  <!-- 复杂报表 渲染组件 -->
  <div class="card-modules">
    <component :is="temps[propCardInfo.category]" :propItemInfo="propCardInfo" @changeitem="changeItem"></component>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import complexreport from './modules/complexreport/index.vue'
import text from './modules/text/index.vue'
import filter from './modules/filter/index.vue'

const emit = defineEmits(['changeitem'])
const temps: any = {
  complexreport: complexreport,
  text: text,
  filter: filter,
}

const props = defineProps<{
  propCardInfo?: any
}>()
const changeItem = (item: any) => {
  emit('changeitem', item)
}

onMounted(() => {})
</script>

<style lang="scss" scoped>
.card-modules {
  height: 100%;
}
</style>

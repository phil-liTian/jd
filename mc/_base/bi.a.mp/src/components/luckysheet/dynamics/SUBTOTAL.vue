<template>
  <div class="dynamic-item">
    <label>扩展方向</label>
    <el-radio-group v-model="formValue.expandRefs[0].direction">
      <el-radio value="Vertical">纵向 <i class="iconfont iconyoujiantou" style="transform: rotate(90deg)"></i></el-radio>
      <el-radio value="Horizontal">横向 <i class="iconfont iconyoujiantou"></i></el-radio>
    </el-radio-group>
  </div>
  <div class="dynamic-item">
    <label>引用单元格</label>
    <el-input v-model="formValue.expandRefs[0].cellRefPos" placeholder="如 A1" />
  </div>
</template>

<script setup lang="ts">
import _ from 'lodash'
import { ref, onMounted, computed, reactive, watch } from 'vue'

const props = defineProps<{
  propItemInfo?: any
}>()
const emit = defineEmits(['submit', 'update'])

let formValue = ref({
  expandRefs: [
    {
      direction: 'Horizontal',
      cellRefPos: '',
    },
  ],
})

const init = () => {
  if (props.propItemInfo) {
    formValue.value = props.propItemInfo
  }
}

const exportParam = () => {
  return { expandRefs: formValue.value.expandRefs }
}

watch(
  () => _.cloneDeep(formValue.value),
  (newLen, oldLen) => {
    if (JSON.stringify(newLen) != JSON.stringify(oldLen)) {
      emit('update')
    }
  },
  { deep: true },
)
onMounted(() => {
  init()
})
defineExpose({ exportParam })
</script>

<style lang="scss" scoped></style>

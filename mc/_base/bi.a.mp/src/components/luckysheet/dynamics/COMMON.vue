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
  <div class="dynamic-item">
    <label>合并单元格</label>
    <el-switch v-model="formValue.needMergeAdjacentCells" />
  </div>
  <div class="dynamic-item">
    <label>不额外添加行列</label>
    <el-switch v-model="formValue.disableExpandCount" />
    <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="300" trigger="hover">
      一般适用于数据交替插入场景，数据间隔插入时必须打开
      <template #reference>
        <i class="iconfont iconwenhao4"></i>
      </template>
    </el-popover>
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
  disableExpandCount: true,
  needMergeAdjacentCells: false,
})

const init = () => {
  if (props.propItemInfo) {
    formValue.value = props.propItemInfo
  }
}

const exportParam = () => {
  return formValue.value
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

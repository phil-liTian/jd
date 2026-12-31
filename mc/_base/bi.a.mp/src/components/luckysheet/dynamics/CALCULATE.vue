<template>
  <div class="dynamic-item">
    <label>扩展方向</label>
    <el-checkbox-group v-model="checkList">
      <el-checkbox value="Vertical">纵向 <i class="iconfont iconyoujiantou" style="transform: rotate(90deg)"></i></el-checkbox>
      <div class="checkbox-r" v-if="checkList.includes('Vertical')">
        <span>引用单元格</span>
        <el-input v-model="cellRefPos.Vertical" placeholder="如 A1" />
      </div>
      <el-checkbox value="Horizontal">横向 <i class="iconfont iconyoujiantou"></i></el-checkbox>
      <div class="checkbox-r" v-if="checkList.includes('Horizontal')">
        <span>引用单元格</span>
        <el-input v-model="cellRefPos.Horizontal" placeholder="如 A1" />
      </div>
    </el-checkbox-group>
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
import { ref, onMounted, computed, watch } from 'vue'

const props = defineProps<{
  propItemInfo?: any
}>()
const emit = defineEmits(['submit', 'update'])

const checkList = ref([])
const cellRefPos = ref({
  Vertical: '',
  Horizontal: '',
})
let formValue = ref({
  expandRefs: [],
  disableExpandCount: false,
})

const init = async () => {
  if (props.propItemInfo && props.propItemInfo?.expandRefs.length) {
    props.propItemInfo?.expandRefs.forEach((x) => {
      checkList.value.push(x.direction)
      cellRefPos.value[x.direction] = x.cellRefPos
    })
    formValue.value.disableExpandCount = props.propItemInfo.disableExpandCount
  } else {
    checkList.value = ['Horizontal']
  }
}

const exportParam = () => {
  formValue.value.expandRefs = checkList.value.map((x) => {
    return {
      direction: x,
      cellRefPos: cellRefPos.value[x],
    }
  })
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
watch(
  () => _.cloneDeep(checkList.value),
  (newLen, oldLen) => {
    if (JSON.stringify(newLen) != JSON.stringify(oldLen)) {
      emit('update')
    }
  },
  { deep: true },
)
watch(
  () => _.cloneDeep(cellRefPos.value),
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

<template>
  <div class="dynamic-item" v-if="['Col', 'Row'].includes(formulaType)">
    <label>扩展方向</label>
    <el-checkbox-group v-model="checkList">
      <template v-if="formulaType == 'Row'">
        <el-checkbox label="Vertical" value="Vertical">纵向 <i class="iconfont iconyoujiantou" style="transform: rotate(90deg)"></i></el-checkbox>
        <div class="checkbox-r" v-if="checkList.includes('Vertical')">
          <span>引用单元格</span>
          <el-input v-model="cellRefPos.Vertical" placeholder="如 A1" />
        </div>
      </template>
      <template v-if="formulaType == 'Col'">
        <el-checkbox label="Horizontal" value="Horizontal">横向 <i class="iconfont iconyoujiantou"></i></el-checkbox>
        <div class="checkbox-r" v-if="checkList.includes('Horizontal')">
          <span>引用单元格</span>
          <el-input v-model="cellRefPos.Horizontal" placeholder="如 A1" />
        </div>
      </template>
    </el-checkbox-group>
  </div>
  <template v-if="['Col', 'Row'].includes(formulaType)">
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
  <template v-if="formulaType == 'Grand'">
    <div style="font-size: 14px; text-align: center; padding-top: 10px; color: #a8abb2">暂无配置项</div>
  </template>
</template>

<script setup lang="ts">
import _ from 'lodash'
import { ref, onMounted, computed, inject, watch } from 'vue'

// 注入响应式的值
const selectCellInfo = inject('selectCellInfo')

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
const formulaType = ref()
const formulaSettings = ref()

const init = async () => {
  const { cell } = selectCellInfo.value
  if (cell && cell.myv) {
    const myv = JSON.parse(cell.myv)
    formulaType.value = myv.formulaSettings.parameter.type
    formulaSettings.value = myv.formulaSettings
  }

  if (props.propItemInfo && props.propItemInfo.expandRefs && props.propItemInfo.expandRefs.length) {
    if (formulaType.value == 'Col') {
      checkList.value = ['Horizontal']
    } else if (formulaType.value == 'Row') {
      checkList.value = ['Vertical']
    } else if (formulaType.value == 'Grand') {
      checkList.value = []
    }

    props.propItemInfo?.expandRefs.forEach((x) => {
      cellRefPos.value[x.direction] = x.cellRefPos
    })
    formValue.value.disableExpandCount = props.propItemInfo.disableExpandCount || false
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

<template>
  <div class="dynamic-item">
    <label>扩展方向</label>
    <el-radio-group v-model="formValue.expandRefs[0].direction">
      <el-radio value="Vertical">纵向 <i class="iconfont iconyoujiantou" style="transform: rotate(90deg)"></i></el-radio>
      <el-radio value="Horizontal">横向 <i class="iconfont iconyoujiantou"></i></el-radio>
    </el-radio-group>
  </div>
  <div class="dynamic-item">
    <label>是否去重</label>
    <el-switch v-model="formValue.isDistinct" />
  </div>
  <div class="dynamic-item" v-if="!formValue.isDistinct">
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
import { ref, onMounted, computed, reactive, inject, watch } from 'vue'
import commonSheetJs from '@/script/commonSheet'

// 注入响应式的值
const cardList = inject('cardList')
const selectCellInfo = inject('selectCellInfo')

const props = defineProps<{
  propItemInfo?: any
}>()
const emit = defineEmits(['submit', 'update'])

const sortJson = {
  String: [
    {
      label: 'Asc',
      value: 'A-Z',
    },
    {
      label: 'Desc',
      value: 'Z-A',
    },
  ],
}

let formValue = ref({
  expandRefs: [
    {
      direction: 'Vertical',
    },
  ],
  isDistinct: false,
  needMergeAdjacentCells: false,
  disableExpandCount: false,
  // sortingHint: 'Asc',
})
const sortList = ref([])
const curColumn = ref()

const init = async () => {
  const { cell } = selectCellInfo.value
  if (cell && cell.myv) {
    const { formulaSettings, dynamicSettings } = JSON.parse(cell.myv)
    formValue.value = dynamicSettings

    const parameter = formulaSettings.parameter
    const allColumns = cardList.value.flatMap((x) => x.columns || [])
    curColumn.value = allColumns.find((x) => x.fullAlias == parameter.alias)
  }
  sortList.value = sortJson[curColumn.value.dataType]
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

<template>
  <div class="editSheet">
    <LuckysheetComponents ref="sheet1ref" :opts="editOptions" :onCreated="(st: any) => (sheet1 = st)" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, provide, computed } from 'vue'
import _ from 'lodash'
import LuckysheetComponents from '@/components/luckysheet/LuckysheetComponents.vue'
import commonSheetJs from '@/script/commonSheet'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()

const props = defineProps<{
  cardList?: any
}>()

/*------------------------------------ 初始 start --------------------------------------------*/
// 编辑 配置
const sheet1 = ref(null)
const editOptions = {
  options: {},
  sheetOption: {},
  celldata: [], //初始化使用的单元格数据
}
const init = () => {
  // 如果定义有cells 数据 回显
  if (sheetStore.cnCardPocketParams) {
    const bookmarkres = _.cloneDeep(sheetStore.cnCardPocketParams)
    editOptions.celldata = commonSheetJs.cardDefinitionToCellData(bookmarkres, props.cardList)
    const elementSet = bookmarkres.definition.settings.elementSet ? JSON.parse(bookmarkres.definition.settings.elementSet) : {}
    editOptions.sheetOption = elementSet.sheetOption || {}
  }
}

/*------------------------------------ 初始 end --------------------------------------------*/

provide(
  'cardList',
  computed(() => props.cardList),
)

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.editSheet {
  height: 100%;
  #editsheetid {
    height: 100%;
    border: 1px solid #ccc;
  }
}
</style>

<template>
  <!-- 中国式报表  -->
  <div class="chart-main" style="height: 100%">
    <previewTable
      v-if="isInitOK && propItemInfo && propItemInfo.celldata.length && tableWorksheet"
      :settings="propItemInfo.definition.settings"
      :tableWorksheet="tableWorksheet"
    />
    <LuckysheetIframe
      class="luckysheetbox"
      v-if="isInitOK && propItemInfo && propItemInfo.celldata.length"
      ref="sheet1ref"
      :opts="previewOptions"
      :onCreated="(st: any) => (sheet1 = st)"
      @emitSheetData="emitSheetData"
    />
    <div class="nodata" v-else>
      <div>
        <img src="~@/assets/images/nodata-bg.png" alt />
        <span>暂无数据</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount } from 'vue'
import bus from '@/plugin/bus'
import LuckysheetIframe from '@/components/luckysheet/LuckysheetIframe.vue'
import previewTable from '@/components/luckysheet/previewTable.vue'
import { exportLuckyToExcel, getLuckyToExcel, worksheetToHtml } from '@/components/luckysheet/excelscripts/exportExcel'

const props = defineProps<{
  propItemInfo?: any
}>()

/*------------------------------------ 初始化 start --------------------------------------------*/

// 预览 配置
const sheet1 = ref(null)
let previewOptions = {
  options: {
    showtoolbar: false, // 是否显示工具栏
    showinfobar: false, // 是否显示顶部信息栏
    showstatisticBar: false, // 是否显示底部计数栏
    sheetBottomConfig: false, // sheet页下方的添加行按钮和回到顶部按钮配置
    allowEdit: false, // 是否允许前台编辑
    enableAddRow: false, // 是否允许增加行
    enableAddCol: false, // 是否允许增加列
    sheetFormulaBar: false, // 是否显示公式栏
    enableAddBackTop: false, //返回头部按钮
    showsheetbar: false, // 是否显示sheet
    rowHeaderWidth: 0, // 隐藏 行列
    columnHeaderHeight: 0, // 隐藏 行列
  },
  sheetOption: {},
  celldata: [], //初始化使用的单元格数据
  config: {
    allowEdit: false,
    copyAllow: true,
    authority: {
      selectLockedCells: 0, //选定锁定单元格
      sheet: 1,
    },
  },
}

const isInitOK = ref(false)
const initCellData = () => {
  previewOptions.options = { ...previewOptions.options, ...props.propItemInfo.cardOptions.options }
  previewOptions.celldata = props.propItemInfo.celldata
  previewOptions.config = { ...previewOptions.config }
  previewOptions.sheetOption = { config: props.propItemInfo.cardOptions.sheetOption }
  isInitOK.value = true
}
/*------------------------------------ 初始化 end --------------------------------------------*/

const exportBuffer = ref()
const tableWorksheet = ref()
const tableHtml = ref()
const initWorksheetToHtml = async (sheetData, sheetOption) => {
  const searchData = props.propItemInfo.cardData
  const { buffer, worksheet } = await getLuckyToExcel({ searchData, bookmarkres: { definition: props.propItemInfo.definition }, sheetData, sheetOption })
  exportBuffer.value = buffer
  tableWorksheet.value = worksheet
  // tableHtml.value = await worksheetToHtml({ worksheet })
}
const emitSheetData = (item) => {
  // 色阶设置
  const elementSet = props.propItemInfo.definition?.settings?.elementSet || ''
  const parseElementSet = elementSet ? JSON.parse(elementSet) : ''
  const { sheetOption } = parseElementSet
  initWorksheetToHtml(item, sheetOption)
}
const exportExcel = async () => {
  exportLuckyToExcel(exportBuffer.value, props.propItemInfo.name)
}

onMounted(() => {
  initCellData()
  bus.on('export-excel', (item) => {
    if (item.id == props.propItemInfo.id) {
      exportExcel()
    }
  })
})

onBeforeUnmount(() => {
  bus.off('export-excel')
})
</script>

<style lang="scss" scoped>
.chart-main {
  padding-top: 10px;
}
.nodata {
  width: 100%;
  height: 100%;
  text-align: center;
  display: flex;
  align-items: center;
  justify-content: center;
  img {
    display: block;
    margin: 0 auto;
    width: 80px;
  }
  span {
    display: inline-block;
    padding-left: 15px;
    font-size: 14px;
    margin-top: 5px;
    color: #adb5bd;
  }
}
.luckysheetbox {
  position: fixed;
  left: -10000px;
}
</style>

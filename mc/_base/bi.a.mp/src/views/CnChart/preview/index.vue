<template>
  <div class="preview">
    <div class="preview-l">
      <div class="preview-top">
        <h3>
          <span>{{ chartoption && chartoption.chartSetting && chartoption.chartSetting.nameCN }}</span>
          <el-popover v-model:visible="titleVisible" popper-class="title-popper" placement="bottom-start" width="500" trigger="manual" @show="showpop">
            <el-form v-if="titleVisible" :model="titleForm" :rules="rules" ref="titleFormref">
              <el-form-item label="" prop="nameCN">
                <el-input v-model="titleForm.nameCN" />
              </el-form-item>
            </el-form>
            <div class="popover-btns">
              <el-button round @click="cancelTitle">取消</el-button>
              <el-button round @click="saveTitle(titleFormref)" type="primary">确定</el-button>
            </div>
            <template #reference>
              <i class="iconfont iconbianji1" @click="titleVisible = true" />
            </template>
          </el-popover>
        </h3>
        <div class="chart_setting">
          <div class="chart_setting_export">
            <i class="iconfont iconshuaxin2" @click="refresh" title="刷新"></i>
            <i class="iconfont iconxiazai" @click="exportExcel" title="导出"></i>
          </div>
        </div>
      </div>
      <div class="preview-main">
        <template v-if="previewOptions.celldata && previewOptions.celldata.length">
          <previewTable v-if="isInitOK && tableWorksheet" :tableWorksheet="tableWorksheet" :settings="settings" :tableHtml="tableHtml" />
          <LuckysheetComponents
            style="height: 550px; margin-top: 10px; position: fixed; right: -100000px"
            v-if="isInitOK"
            ref="sheet1ref"
            :opts="previewOptions"
            :onCreated="(st: any) => (sheet1 = st)"
            @emitSheetData="emitSheetData"
          />
        </template>
        <div class="nodata" v-else>
          <div v-if="isInitOK">
            <img src="~@/assets/images/nodata-bg.png" alt />
            <span>暂无数据</span>
          </div>
        </div>
      </div>
    </div>
    <div class="preview-r">
      <previewset v-if="isInitOK" />
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage, ElLoading } from 'element-plus'
import bus from '@/plugin/bus'
import storeSheet from '@/stores/sheet'
import LuckysheetComponents from '@/components/luckysheet/LuckysheetIframe.vue'
import previewset from './previewset.vue'
import previewTable from '@/components/luckysheet/previewTable.vue'
import { postComplexreportSearch, getComplexreportSearch } from '@/api/biapi'
import { exportLuckyToExcel, getLuckyToExcel, worksheetToHtml } from '@/components/luckysheet/excelscripts/exportExcel'
import commonSheetJs from '@/script/commonSheet'
import { de } from 'element-plus/es/locale/index.mjs'
const route = useRoute()
const sheetStore = storeSheet()

const settings = computed(() => sheetStore.sheetsSettings && sheetStore.sheetsSettings.settings)
/**
 * 预览页面：进来后先根据id获取当前定义， 再用定义请求数据。
 */
/*------------------------------------ 初始化 start --------------------------------------------*/
// const emit = defineEmits(['changeset'])

// 预览 配置
const sheet1 = ref(null)
const previewOptions = {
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
    config: {
      allowEdit: false,
      copyAllow: true,
      authority: {
        selectLockedCells: 0, //选定锁定单元格
        sheet: 1,
      },
    },
  },
  sheetOption: {},
  celldata: [],
}

const isInitOK = ref(false)
let loadingInstance: any = null
const chartoption = ref()

const bookmarkres = ref()
const init = async () => {
  chartoption.value = {
    chartSetting: {
      nameCN: '',
    },
  }

  const bookmarkId = route.query.bookmarkID
  const pocketID = route.query.pocketID
  const cnCardParams = _.cloneDeep(sheetStore.cnCardParams)
  const cnCardPocketParams = _.cloneDeep(sheetStore.cnCardPocketParams)
  if (pocketID) {
    bookmarkres.value = cnCardPocketParams
  } else if (bookmarkId) {
    bookmarkres.value = cnCardParams
  }

  if (cnCardPocketParams && !cnCardParams) {
    const cnCardData = sheetStore.cnCardData

    const dataSets = cnCardPocketParams.definition.parameter.dataSets.map((x) => {
      const definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
      const parameter = definition.parameter
      const idSplits = x.id.split('_')
      const findcardData = cnCardData.find((c) => c.customid == x.id)
      return {
        customid: x.id,
        id: x.category == 'event' ? parameter.events[0].id : null,
        code: x.category == 'entity' ? parameter.category : null,
        metaType: idSplits[0],
        category: x.category || '',
        name: x.name,
        searchParam: parameter,
        searchRes: findcardData ? findcardData.searchRes : null,
        chartSetting: x.definition.settings,
        selected: false,
      }
    })
    bus.emit('sync-cnparams', dataSets)
  }

  chartoption.value.chartSetting.nameCN = bookmarkres.value.nameCN
  initSearch()

  // 如果当前表有设置则将设置存定义 如果没有设置 存默认设置，标题和设置修改同步改store ，保存时从store拿最新设置
  let defaultSet = {
    nameCN: bookmarkres.value.definition.parameter.dataSets[0].definition.settings.nameCN,
    settings: {
      styleSet: {
        showTitle: true,
      },
    },
  }
  if (bookmarkres.value) {
    if (bookmarkres.value.nameCN) {
      defaultSet.nameCN = _.cloneDeep(bookmarkres.value.nameCN)
    }
    defaultSet.settings = _.cloneDeep(bookmarkres.value.definition.settings)
  }
  sheetStore.setSheetsSettings(defaultSet)
}
/*------------------------------------ 初始化 end --------------------------------------------*/

/*------------------------------------ 功能 start --------------------------------------------*/
// 查询数据
const searchInfo = ref(null)
const initSearch = async (ignoreCache?: any) => {
  isInitOK.value = false
  loadingInstance = ElLoading.service({
    fullscreen: true,
    background: 'rgba(0, 0, 0, 0.8)',
  })
  let parameter = _.cloneDeep(bookmarkres.value.definition.parameter)
  parameter.cells.forEach((x) => {
    if (x.formulaSettings && x.formulaSettings.parameter && typeof x.formulaSettings.parameter != 'string') {
      x.formulaSettings.parameter = JSON.stringify(x.formulaSettings.parameter)
    }
  })
  const param = {
    cells: parameter.cells,
    dataSets: parameter.dataSets.map((x) => {
      return {
        ...x,
        definition: JSON.stringify(x.definition),
      }
    }),
  }
  try {
    const res = await postComplexreportSearch({ ignoreCache }, param)
    if (res.code == 200) {
      searchInfo.value = res
      initCellData()
    } else {
      recurrence(res)
    }
  } catch (e) {
    loadingInstance.close()
  }
}

const recurrence = async (value) => {
  if (value && value.code === 201) {
    try {
      const coderes = await getComplexreportSearch(value.data.requestID)
      if (coderes && coderes.code == 200) {
        searchInfo.value = coderes
        initCellData()
      } else if (coderes && coderes.code == 201) {
        setTimeout(async () => {
          return await recurrence(coderes)
        }, 2000)
      } else if (coderes && coderes.code == 202) {
        setTimeout(async () => {
          return await recurrence(value)
        }, 2000)
      }
    } catch (e) {
      loadingInstance.close()
    }
  }
}

const initCellData = () => {
  const searchData = searchInfo.value?.data || []
  const { celldata, options, config } = commonSheetJs.cardDataToCellData({ cardData: searchData, bookmarkres: bookmarkres.value })
  previewOptions.options = { ...previewOptions.options, ...options }
  previewOptions.celldata = celldata
  previewOptions.options.config = { ...previewOptions.options.config }
  previewOptions.sheetOption = { config }
  isInitOK.value = true
  loadingInstance.close()
}

// 标题
const titleFormref = ref(null)
const titleVisible = ref(false)
const titleForm = ref({
  nameCN: '',
})
const rules = {
  nameCN: [{ required: true, message: '请输入中文标题', trigger: 'red' }],
}
const showpop = () => {
  titleForm.value.nameCN = _.cloneDeep(chartoption.value.chartSetting.nameCN)
}
const cancelTitle = () => {
  titleVisible.value = false
}
const saveTitle = async (formEl) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      chartoption.value.chartSetting.nameCN = titleForm.value.nameCN && _.cloneDeep(titleForm.value.nameCN)
      titleVisible.value = false

      let sheetsSettings = sheetStore.sheetsSettings
      sheetsSettings.nameCN = chartoption.value.chartSetting.nameCN
      sheetStore.setSheetsSettings(sheetsSettings)
    } else {
      console.log('error submit!', fields)
    }
  })
}

const refresh = () => {
  initSearch(true)
}
const exportBuffer = ref()
const tableWorksheet = ref()
const tableHtml = ref()
const exportExcel = async () => {
  exportLuckyToExcel(exportBuffer.value, chartoption.value.chartSetting.nameCN)
}
const initWorksheetToHtml = async (sheetData, sheetOption) => {
  const searchData = searchInfo.value?.data || []
  const { buffer, worksheet } = await getLuckyToExcel({ searchData, bookmarkres: bookmarkres.value, sheetData, sheetOption })
  exportBuffer.value = buffer
  tableWorksheet.value = worksheet
  // tableHtml.value = await worksheetToHtml({ worksheet })
}

const emitSheetData = (item) => {
  // 色阶设置
  const elementSet = sheetStore.sheetsSettings?.settings?.elementSet || ''
  const parseElementSet = elementSet ? JSON.parse(elementSet) : ''
  const { sheetOption } = parseElementSet
  initWorksheetToHtml(item, sheetOption)
}
/*------------------------------------ 功能 start --------------------------------------------*/

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.preview {
  width: 100%;
  margin-top: 10px;
  height: calc(100% - 0px);
  background: #fff;
  display: flex;
  .preview-l {
    height: 100%;
    flex: 1;
    max-width: calc(100% - 200px);
    .preview-main {
      margin-top: 10px;
      height: calc(100% - 65px);
    }
  }
  .preview-r {
    flex-shrink: 0;
    width: 200px;
    margin-left: 10px;
    border-left: 1px solid #e5e5e5;
  }
}
.preview-top {
  padding-top: 5px;
  display: flex;
  justify-content: space-between;
  align-items: end;
  h3 {
    flex: 1;
    font-size: 18px;
    color: #333;
    display: flex;
    align-items: center;
    padding-left: 15px;
    padding-top: 10px;
    height: 40px;
    > span {
      display: block;
      max-width: calc(100% - 90px);
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
    i {
      @include high_color1($highcolor-cheng);
      cursor: pointer;
      font-size: 16px;
      margin-left: 3px;
    }
  }
  .chart_setting {
    display: flex;
    > div {
      margin-left: 10px;
      font-size: 12px;
    }
    .chart_setting_export {
      display: flex;
      align-items: center;
      i {
        width: 24px;
        height: 24px;
        font-size: 14px;
        padding: 5px;
        margin-right: 5px;
        background: #f2f6fc;
        @include high_color1($highcolor-cheng);
        cursor: pointer;
      }
    }
    .el-checkbox {
      margin-right: 6px;
    }
  }
}
.preview-main {
  width: calc(100% - 20px);
  margin: 0 15px;
}
.nodata {
  height: 80%;
  min-height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
  img {
    width: 60px;
    display: block;
  }
  span {
    display: inline-block;
    width: 60px;
    padding-left: 5px;
    font-size: 12px;
    margin-top: 0px;
    color: #adb5bd;
    text-align: center;
  }
}
</style>

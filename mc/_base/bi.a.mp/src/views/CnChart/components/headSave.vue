<template>
  <div class="headSave">
    <h2></h2>
    <div class="head-m">
      <div
        class="item"
        :class="{
          active: ['complexreport', 'complexreportedit', 'complexreportpreview'].includes(route.name),
          uncurrent: ['complexreportedit', 'complexreportpreview'].includes(route.name),
        }"
      >
        <span class="numidx">1</span>
        <span class="label" :class="{ canclick: ['complexreportedit', 'complexreportpreview'].includes(route.name) }" @click="linkto('complexreport')">
          数据准备
        </span>
        <span class="line"></span>
      </div>
      <div
        class="item"
        :class="{ active: ['complexreportedit', 'complexreportpreview'].includes(route.name), uncurrent: ['complexreportpreview'].includes(route.name) }"
      >
        <span class="line"></span>
        <span class="numidx">2</span>
        <span class="label" :class="{ canclick: ['complexreportpreview'].includes(route.name) }" @click="linkto('complexreportedit')">报表编辑</span>
        <span class="line"></span>
      </div>
      <div class="item" :class="{ active: ['complexreportpreview'].includes(route.name) }">
        <span class="line"></span>
        <span class="numidx">3</span>
        <span class="label">报表预览</span>
      </div>
    </div>
    <div class="head-r foot-btns">
      <el-button class="cancel" round @click="cancel">取 消</el-button>
      <el-button class="cancel" v-if="['complexreportedit', 'complexreportpreview'].includes(route.name)" round @click="back(route.name)">上一步</el-button>
      <el-button v-if="['complexreportpreview'].includes(route.name)" type="primary" round @click="save">保 存</el-button>
      <el-button v-if="['complexreport', 'complexreportedit'].includes(route.name)" type="primary" round @click="next(route.name)">下一步</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, inject, onBeforeUnmount, computed, watch } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import bus from '@/plugin/bus'
import { postBookmark, putBookmark, getPocket, postPocket } from '@/api/biapi'
import commonSheetJs from '@/script/commonSheet'
import commonJs from '@/script/common'
import searchJs from '@/views/CnChart/preparation/searchjs.js'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()
const router = useRouter()
const route = useRoute()
/**
 * 取消 下一步 上一步 保存
 * 数据准备：执行下一步时，先比较当前获取定义的 dataSets 和缓存里定义 dataSets 是否一致，
 * 如果相同则直接将定义存储临时定义
 * 如果不同则清掉cells 再存储临时定义
 *
 * 报表编辑：执行下一步时，校验获取的定义和pocketID的定义是否一致，若不一致更新 存储临时定义，若一致直接到预览
 *
 */

/*------------------------------------ 初始化 start --------------------------------------------*/
const dashboardID = route.query.dashboardID
const emit = defineEmits(['nextStep'])

const init = () => {}

const cnparams = ref([])
/*------------------------------------ 初始化 end --------------------------------------------*/

/*------------------------------------ 操作按钮方法 start --------------------------------------------*/
const linkto = (item: string) => {
  if (item == 'complexreport' && ['complexreportedit', 'complexreportpreview'].includes(route.name)) {
    router.push({
      path: `/analysis/complexreport`,
      query: { ...route.query },
    })
  } else if (item == 'complexreportedit' && ['complexreportpreview'].includes(route.name)) {
    router.push({
      path: `/analysis/complexreport/edit`,
      query: { ...route.query },
    })
  }
}
// 取消
const cancel = () => {
  router.push({
    path: `/dashboard`,
    query: { dashboardID, projectID: route.query.projectID },
  })
}
// 上一步
const back = (item: string) => {
  if (item == 'complexreportpreview') {
    router.push({
      path: `/analysis/complexreport/edit`,
      query: { ...route.query },
    })
  }
  if (item == 'complexreportedit') {
    router.push({
      path: `/analysis/complexreport`,
      query: { ...route.query },
    })
  }
}
// 下一步
const next = async (item: string) => {
  // 存储临时定义 比较是否有变化
  let pocketID = route.query.pocketID
  const cnCardParams = sheetStore.cnCardParams
  const cnCardPocketParams = sheetStore.cnCardPocketParams
  let param = getparam()
  // 数据准备 比较定义 dataSets
  if (item == 'complexreport') {
    const newdataSets = param.definition.parameter.dataSets
    const olddataSets = pocketID ? cnCardPocketParams.definition.parameter.dataSets : (cnCardParams && cnCardParams.definition.parameter.dataSets) || ''
    const oldcells = pocketID ? cnCardPocketParams.definition.parameter.cells : (cnCardParams && cnCardParams.definition.parameter.cells) || []
    const oldsettings = pocketID ? cnCardPocketParams.definition.settings : (cnCardParams && cnCardParams.definition.settings) || ''
    if (oldcells.length && oldsettings) {
      param.definition.parameter.cells = oldcells
      param.definition.settings = oldsettings
    }
    const issame = commonJs.deepEqual(newdataSets, olddataSets)
    if (issame) {
      param = pocketID ? _.cloneDeep(cnCardPocketParams) : _.cloneDeep(cnCardParams)
    }
    pocketID = await saveCardPocketParams(param)
  }
  if (item == 'complexreportedit') {
    const issame = commonJs.deepEqual(param.definition, cnCardPocketParams.definition)
    if (!issame) {
      pocketID = await saveCardPocketParams(param)
    }
  }

  if (item == 'complexreport') {
    router.push({
      path: `/analysis/complexreport/edit`,
      query: { ...route.query, pocketID },
    })
  }
  if (item == 'complexreportedit') {
    router.push({
      path: `/analysis/complexreport/preview`,
      query: { ...route.query, pocketID },
    })
  }
}
// 保存
const save = () => {
  const bookmarkID = route.query.bookmarkID
  let param = getparam()
  const cnCardPocketParams = sheetStore.cnCardPocketParams
  param = _.cloneDeep(cnCardPocketParams)
  param.dashboardIDs = [dashboardID]
  param.definition.parameter.dataSets.forEach((x) => {
    if (x.definition && typeof x.definition !== 'string') {
      x.definition = JSON.stringify(x.definition)
    }
  })
  param.definition.parameter.cells.forEach((x) => {
    if (x.formulaSettings.parameter && typeof x.formulaSettings.parameter !== 'string') {
      x.formulaSettings.parameter = JSON.stringify(x.formulaSettings.parameter)
    }
  })

  const sheetsSettings = sheetStore.sheetsSettings
  param.nameCN = sheetsSettings.nameCN
  param.definition.settings = sheetsSettings.settings

  if (bookmarkID) {
    param.id = bookmarkID
    putBookmark(param).then((v) => {
      router.push({
        path: `/dashboard`,
        query: { dashboardID, projectID: route.query.projectID },
      })
    })
  } else {
    postBookmark(param).then((v) => {
      router.push({
        path: `/dashboard`,
        query: { dashboardID, projectID: route.query.projectID },
      })
    })
  }
}
const saveCardPocketParams = async (param: any) => {
  const pocketRes = await postPocket({ content: JSON.stringify(param) })
  sheetStore.setCnCardPocketParams(param)
  return pocketRes?.data || ''
}

const getparam = () => {
  const dataSets = cnparams.value.map((x) => {
    if (x.metaType == 'bookmark') {
      return {
        id: x.customid,
        name: x.name,
        category: x.category,
        definition: { parameter: x.searchParam, settings: x.chartSetting },
      }
    } else {
      let newsetting = searchJs.searchEndSetting(x)
      return {
        id: x.customid,
        name: x.name,
        category: x.metaType,
        definition: { parameter: x.searchParam, settings: newsetting },
      }
    }
  })
  let param = {
    nameCN: dataSets[0].definition.settings.nameCN,
    nameEN: '',
    category: 'complexreport',
    definition: {
      parameter: {
        cells: [],
        dataSets,
      },
      settings: {
        styleSet: {
          showTitle: true,
        },
      },
    },
    dashboardIDs: [],
  }

  // 把 报表名称和报表设置带入
  let pocketID = route.query.pocketID
  const cnCardPocketParams = sheetStore.cnCardPocketParams
  if (pocketID) {
    param.nameCN = _.cloneDeep(cnCardPocketParams.nameCN)
    param.definition.settings = _.cloneDeep(cnCardPocketParams.definition.settings)
  }

  // 如果是编辑页面 下一步时需要获取最新 Luckysheet 工作表数据
  if (route.name == 'complexreportedit') {
    bus.emit('update-sheetData')
    const allSheetsData = computed(() => sheetStore.allSheetsData)

    const cells = commonSheetJs.cellDataToCardData({ allSheetsData: allSheetsData.value })
    param.definition.parameter.cells = cells
    const { config, luckysheet_conditionformat_save } = allSheetsData.value[0]
    let sheetOption = { config }
    if (luckysheet_conditionformat_save) {
      let new_conditionformat = []
      luckysheet_conditionformat_save.forEach((x) => {
        const cellrange = x.cellrange[0]
        const findIdx = new_conditionformat.findIndex((c) => {
          const newcellrange = c.cellrange[0]
          return newcellrange.column[0] == cellrange.column[0] && newcellrange.row[0] == cellrange.row[0]
        })
        if (findIdx >= 0) {
          new_conditionformat[findIdx] = x
        } else {
          new_conditionformat.push(x)
        }
      })

      sheetOption.luckysheet_conditionformat_save = new_conditionformat
    }

    param.definition.settings.elementSet = JSON.stringify({ sheetOption })
  }

  return _.cloneDeep(param)
}
/*------------------------------------ 操作按钮方法 end --------------------------------------------*/

const syncCnparams = (item: any) => {
  cnparams.value = _.cloneDeep(item)
  sheetStore.setCnCardData(item)
}

onMounted(() => {
  init()
  bus.on('sync-cnparams', (item) => {
    syncCnparams(item)
  })
})
onBeforeUnmount(() => {
  bus.off('sync-cnparams')
})
</script>

<style lang="scss" scoped>
.headSave {
  width: calc(100% - 10px);
  background: #fff;
  height: 50px;
  padding: 0 15px 0 20px;
  box-shadow: 0 0 10px 0 rgba(0, 0, 0, 0.12);
  display: flex;
  align-items: center;
  justify-content: space-between;
  h2 {
    width: 264px;
    height: 32px;
    font-size: 18px;
  }
  .head-m {
    display: flex;
    .item {
      display: flex;
      align-items: center;
      &.active {
        .line,
        .numidx {
          @include high_bg1($highcolor-cheng);
        }
        .label {
          @include high_color1($highcolor-cheng);
        }
        &.uncurrent {
          .numidx {
            background: #fff;
            @include high_border1($highcolor-cheng);
          }
        }
      }

      .line {
        display: inline-block;
        width: 60px;
        height: 2px;
        background: #ccc;
      }
      .label {
        margin: 0 5px;
        &.canclick {
          cursor: pointer;
        }
      }
      .numidx {
        display: inline-block;
        width: 24px;
        height: 24px;
        margin-left: 4px;
        border-radius: 24px;
        background: #ccc;
        display: flex;
        align-items: center;
        justify-content: center;
        color: #fff;
      }
    }
  }
  .head-r {
    width: 264px;
    text-align: right;
  }
}
</style>

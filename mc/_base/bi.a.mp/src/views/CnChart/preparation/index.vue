<template>
  <div class="datapreparation">
    <div class="page-l" :class="{ w520: chartOption.metaType != 'bookmark', w260: chartOption.metaType == 'bookmark' }" v-if="loadOK">
      <search
        :key="chartkey"
        :ref="(el: any) => setRef(el, 'searchref')"
        :propsCnChartOption="cnChartOptions"
        :propsChartOption="chartOption"
        @change-res="changeRes"
        @change-set="newchangeset"
        @measure-change="(item) => measurechange('', item)"
        @event-change="eventchange"
      />
    </div>
    <div class="page-r" :key="searchkey" :class="{ 'page-r-bookmark': chartOption.metaType == 'bookmark' }">
      <chartbox
        ref="chartboxref"
        :key="chartkey || (chartOption && chartOption.customid)"
        :propsChartOption="chartOption"
        @timechangeset="(v) => changeSet(v, 'timechange')"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, provide } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import bus from '@/plugin/bus.ts'
import search from './search.vue'
import chartbox from './chartbox/index.vue'
import { getBehaviorSearch, getAttributeSearch } from '@/api/biapi'
import storeSheet from '@/stores/sheet'
import commonSheetJs from '@/script/commonSheet'
import searchJs from './searchjs'
import metadataJs from '@/script/metadataModules/index.js'
const sheetStore = storeSheet()
const route = useRoute()

// 多个卡片可切换，每次展示一个卡片的定义和数据 cnChartOptions = [], 展示 chartOption

const loadOK = ref(false)
const eventlist: any = ref([])
const cnChartOptions: any = ref([])
const searchParam = ref(null)
const bookmarkname = ref('')
const chartOption: any = ref(null)
chartOption.value = {
  searchRes: null,
  searchParam: null,
  chartSetting: { nameCN: '' },
}

// 组件 refs
const refs: any = reactive({
  searchref: ref(null),
})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}

//查询时 1，重新设置路由参数que, 2，获取最新数据,3，根据最新条件得到图表类型展示
const changeRes = ({ param, propGroupSet, refresh }) => {
  searchParam.value = param
  if (!chartOption.value.chartSetting) {
    chartOption.value.chartSetting = { nameCN: '' }
  }
  const setting = chartOption.value.chartSetting
  if (setting && !setting.nameCN) {
    bookmarkname.value = refs['searchref'].getBookmarkName()
    chartOption.value.chartSetting.nameCN = bookmarkname.value || ''
  }
  getSearch({ ignoreCache: refresh })
}
const newchangeset = (item) => {
  const finditem = cnChartOptions.value.map((x) => x.customid == item.customid)
  finditem.chartSetting = item.chartSetting
  if (chartOption.value.customid == item.customid) {
    chartOption.value.chartSetting = item.chartSetting
  }
}
// 数据集改变时 先过滤掉没有的 再同步信息 如果有定义没有数据 则请求数据
const eventchange = ({ item, isinit, isUpdate }) => {
  eventlist.value = item
  const curcodes = cnChartOptions.value.map((x) => x.customid)
  const listcodes = item.map((x) => x.customid)
  const findadd = item.find((x) => !curcodes.includes(x.customid))
  const finddelidx = curcodes.findIndex((x) => !listcodes.includes(x))
  if (finddelidx >= 0) {
    cnChartOptions.value.splice(finddelidx, 1)
  }
  if (findadd) {
    const newitem = {
      searchRes: null,
      searchParam: null,
      chartSetting: {
        nameCN: '',
        eventSet: {
          rename: {
            originalValue: findadd.name,
            renameValue: findadd.name,
          },
        },
      },
      ...findadd,
    }
    cnChartOptions.value.push(newitem)
  }
  cnChartOptions.value.forEach((x: any, i: number) => {
    const finditem = item.find((c: any) => x.customid == c.customid)
    if (finditem) {
      let newitem = {
        ...x,
        ...finditem,
        chartSetting: x.chartSetting,
        searchParam: x.searchParam,
        searchRes: x.searchRes,
      }
      if (!newitem.chartSetting) {
        newitem.chartSetting = {
          nameCN: '',
          eventSet: {
            rename: {
              originalValue: x.name,
              renameValue: x.name,
            },
          },
        }
      }
      if (finditem.metaType == 'bookmark') {
        newitem.id = finditem.customid.split('_')[1]
      }
      cnChartOptions.value[i] = newitem
    }
  })

  chartOption.value = cnChartOptions.value.find((x) => x.selected) || {
    searchRes: null,
    searchParam: null,
    chartSetting: { nameCN: '' },
  }
  if (isUpdate) {
    const findUpdate = item.find((x) => x.selected)
    chartOption.value = findUpdate
    searchkey.value++
  }
  if (chartOption.value.searchParam && !chartOption.value.searchRes) {
    searchParam.value = chartOption.value.searchParam
    getSearch({})
    const filterNoneRes = cnChartOptions.value.filter((x) => !x.selected && x.searchParam && !x.searchRes)
    filterNoneRes.forEach((x) => {
      getSearch({ item: x })
    })
  } else if ((chartOption.value.metaType == 'bookmark' && !chartOption.value.searchRes) || isUpdate) {
    getBookmarkSearch()
  }
}
//时间和对比类型改变  调用点击查询方法
const changeSet = (item, timechange) => {
  const { chartoption, refresh, isTitle } = item
  chartOption.value = chartoption
  if (isTitle) return
  if (chartOption.value.searchParam && chartOption.value.searchParam.contrastType !== 'Current') {
    // chartOption.value.chartSetting.styleSet.enableComparison = true
  }
  if (timechange) {
    refs['searchref'].searchClick({ refresh })
  }
}
const measurechange = (isclear, measurelist?: any) => {
  if (measurelist && !measurelist.length) {
    measurechange('clear')
  }
  // 如果已经有标题且还未查询到结果 则不更新标题
  if (!chartOption.value.chartSetting || (chartOption.value.chartSetting.nameCN && chartOption.value.searchParam && !chartOption.value.searchRes)) {
    return
  }
  bookmarkname.value = refs['searchref'].getInitCardName()
  chartOption.value.chartSetting.nameCN = bookmarkname.value
  if (!eventlist.value.length && (isclear || !bookmarkname.value)) {
    chartOption.value.cardinfos = null
    chartOption.value.searchParam = null
    chartOption.value.searchRes = null
    searchParam.value = null
    chartOption.value.chartSetting = { nameCN: '' }
    chartkey.value++
  }
}

// 查询
const searchkey = ref(0)
const chartkey = ref(0)
const getSearch = async ({ item, ignoreCache = null }) => {
  if (item) {
    let finditem = cnChartOptions.value.find((x) => x.customid === item.customid)
    finditem.searchParam = item.searchParam
    finditem.searchRes = ''
    const param = item.searchParam
    let res: any = await getSearchData({ item, ignoreCache, param })
    finditem.searchRes = commonSheetJs.renameSearchData(res.data, item.chartSetting)
    bus.emit('sync-cnparams', cnChartOptions.value)
  } else {
    chartOption.value.searchParam = searchParam.value
    chartOption.value.searchRes = ''
    const param = searchParam.value
    let res: any = await getSearchData({ item: chartOption.value, ignoreCache, param })
    chartOption.value.searchRes = commonSheetJs.renameSearchData(res.data, chartOption.value.chartSetting)
    let finditem = cnChartOptions.value.find((x) => x.customid === chartOption.value.customid)
    finditem = chartOption.value
    bus.emit('sync-cnparams', cnChartOptions.value)
  }
}
const getBookmarkSearch = async () => {
  let finditem = cnChartOptions.value.find((x) => x.customid === chartOption.value.customid)
  finditem.searchParam = chartOption.value.searchParam
  finditem.searchRes = ''
  const setting = chartOption.value.chartSetting
  if (setting && !setting.nameCN) {
    bookmarkname.value = setting.eventSet.rename.renameValue
    chartOption.value.chartSetting.nameCN = bookmarkname.value || ''
  }

  let res = await searchJs.cardSearch(chartOption.value)
  finditem.searchRes = commonSheetJs.renameSearchData(res.data, chartOption.value.chartSetting)
  bus.emit('sync-cnparams', cnChartOptions.value)
}
// 根据分析类型查询数据
const getSearchData = async ({ item, ignoreCache, param }) => {
  if (item.metaType == 'bookmark') {
    return await searchJs.cardSearch(item, ignoreCache)
  } else {
    if (item.metaType == 'event') {
      return await getBehaviorSearch({ ignoreCache }, param)
    } else if (item.metaType == 'entity') {
      return await getAttributeSearch({ ignoreCache }, param)
    }
  }
}

// 初始 如果有临时定义则优先用临时定义
const bookmarkres = ref()
const init = async () => {
  const bookmarkId = route.query.bookmarkID
  const pocketID = route.query.pocketID
  const cnCardParams = _.cloneDeep(sheetStore.cnCardParams)
  const cnCardPocketParams = _.cloneDeep(sheetStore.cnCardPocketParams)
  let que = null
  if (pocketID) {
    bookmarkres.value = cnCardPocketParams
  } else if (bookmarkId) {
    bookmarkres.value = cnCardParams
  } else {
    bookmarkres.value = {}
  }
  if (bookmarkres.value.definition) {
    que = bookmarkres.value.definition
    const content = bookmarkres.value.content
    que.settings.content = content
    initBookmarkRes(que)
    searchkey.value++
  }
  const promises = cnChartOptions.value.map(async (x) => {
    if (x.metaType == 'event') {
      await metadataJs.ensureHasDetail({ id: x.id }, { source: 'behavior' })
    } else if (x.metaType == 'entity') {
      await metadataJs.ensureHasDetail({ code: x.code }, { source: 'attribute' })
    }
  })
  await Promise.all(promises)
  loadOK.value = true
}
const initBookmarkRes = (que) => {
  let item = []
  item = que.parameter.dataSets
    .filter((x) => {
      const definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
      const parameter = definition.parameter
      return parameter || x.category == 'bookmark'
    })
    .map((x) => {
      const definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
      const parameter = definition.parameter
      let settings = definition.settings
      if (settings && !settings.eventSet) {
        settings.eventSet = {
          rename: {
            originalValue: x.name,
            renameValue: x.name,
          },
        }
      } else if (settings.eventSet.rename && !settings.nameCN) {
        settings.nameCN = settings.eventSet.rename.renameValue
      }
      const idSplits = x.id.split('_')
      return {
        customid: x.id,
        id: x.category == 'event' ? parameter.events[0].id : null,
        code: x.category == 'entity' ? parameter.category : null,
        metaType: idSplits[0],
        category: x.category || '',
        name: x.name,
        searchParam: parameter,
        searchRes: null,
        chartSetting: settings,
        selected: false,
      }
    })
  cnChartOptions.value = item
}
onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.datapreparation {
  width: 100%;
  height: calc(100% - 10px);
  display: flex;
  .page-l {
    background: #fff;
    width: 520px;
    &.w260 {
      width: 260px;
    }
  }
  .page-r {
    width: calc(100% - 520px);
    margin-left: 520px;
    height: 100%;
    &.page-r-bookmark {
      width: calc(100% - 260px);
      margin-left: 260px;
    }
  }
}
</style>

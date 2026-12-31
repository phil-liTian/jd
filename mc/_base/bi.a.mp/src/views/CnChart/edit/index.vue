<template>
  <div class="cnchartedit" v-if="isInitOK">
    <div class="edit-l">
      <leftCard :cardList="cardList" />
    </div>
    <div class="edit-r">
      <editSheet :cardList="cardList" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import bus from '@/plugin/bus'
import leftCard from './leftCard.vue'
import editSheet from './editLuckySheet.vue'
import storeSheet from '@/stores/sheet'
import commonSheetJs from '@/script/commonSheet'
import searchJs from '../preparation/searchjs'
import { getComplexreportBehaviorSearch, getComplexreportAttributeSearch, getBookmark } from '@/api/biapi'
const route = useRoute()
const sheetStore = storeSheet()

const isInitOK = ref(false)
const cardList = ref([])
const cnChartOptions = ref()
const init = () => {
  let bookmarkId = route.query.bookmarkID
  // 如果没有卡片数据 根据定义 得到卡片数据
  const findUnData = sheetStore.cnCardData.find((x) => !x.searchRes)
  if (!sheetStore.cnCardData.length || findUnData) {
    initBookmarkRes()
  } else {
    cnChartOptions.value = sheetStore.cnCardData
    getCardList()
  }
}
const initBookmarkRes = () => {
  const que = _.cloneDeep(sheetStore.cnCardPocketParams.definition)
  que.settings.content = _.cloneDeep(sheetStore.cnCardPocketParams.content)
  cnChartOptions.value = que.parameter.dataSets.map((x) => {
    const definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
    const parameter = definition.parameter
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
      chartSetting: x.definition.settings,
      selected: false,
    }
  })
  cnChartOptions.value.forEach((x) => {
    getSearch({ item: x })
  })
}
const getSearch = async ({ item, ignoreCache = null }) => {
  let finditem = cnChartOptions.value.find((x) => x.customid === item.customid)
  finditem.searchParam = item.searchParam
  finditem.searchRes = ''
  const param = { parameter: item.searchParam, settings: item.chartSetting }
  let res: any = await getSearchData({ item, ignoreCache, param })
  finditem.searchRes = commonSheetJs.renameSearchData(res.data, item.chartSetting)
  bus.emit('sync-cnparams', cnChartOptions.value)

  let findNoneRes = cnChartOptions.value.find((x) => !x.searchRes)
  if (!findNoneRes) {
    getCardList()
  }
}
// 根据分析类型查询数据
const getSearchData = async ({ item, ignoreCache, param }) => {
  let res = ''
  if (item.metaType == 'bookmark') {
    res = await searchJs.cardSearch(item)
  } else {
    if (item.metaType == 'event') {
      res = await getComplexreportBehaviorSearch({ ignoreCache }, param)
    } else if (item.metaType == 'entity') {
      res = await getComplexreportAttributeSearch({ ignoreCache }, param)
    }
  }
  return res
}

const getCardList = () => {
  cardList.value = cnChartOptions.value
    .filter((x) => {
      return x.searchParam || x.metaType == 'bookmark'
    })
    .map((x, idx) => {
      let columns = x?.searchRes?.columns || []
      const newColumns = columns
        .map((c) => {
          c.metaType = x.metaType
          c.customid = x.customid
          return c
        })
        .filter((c) => !['Rate'].includes(c.usage))
      return {
        name: x.name,
        id: x.id,
        code: x.code,
        metaType: x.metaType,
        columns: newColumns,
        chartSetting: x.chartSetting,
        customid: x.customid,
      }
    })
  isInitOK.value = true
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.cnchartedit {
  height: 100%;
  display: flex;
  justify-content: space-between;
  .edit-l {
    width: 250px;
    height: 100%;
    background: #fff;
  }
  .edit-r {
    width: calc(100% - 260px);
    height: 100%;
  }
  .dragitem {
    cursor: pointer;
  }
}
</style>

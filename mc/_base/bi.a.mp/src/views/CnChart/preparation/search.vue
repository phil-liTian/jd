<template>
  <div class="newsearch" v-if="chartoption">
    <!-- 数据集 字段-->
    <div class="search-l">
      <searchEvent :propsCnChartOption="propsCnChartOption" @namechange="namechange" @eventchange="eventchange" />
      <searchField v-show="chartoption.metaType != 'bookmark'" :analysistype="analysistype" />
    </div>
    <div class="search-r" v-show="chartoption.metaType != 'bookmark'" :key="propsChartOption && propsChartOption.customid">
      <div class="search-r-main">
        <!-- 指标 -->
        <searchMeasure
          :ref="(el: any) => setRef(el, 'measureRef')"
          :analysistype="analysistype"
          :propevents="analysistype == 'behavior' ? chartoption.searchParam && chartoption.searchParam.events : chartoption.searchParam"
          :propsetting="chartoption.chartSetting"
          :eventsList="eventsList"
          @measureChange="measureChange"
        />
        <!-- 维度 -->
        <searchGroup
          :ref="(el: any) => setRef(el, 'groupRef')"
          :analysistype="analysistype"
          :propevents="analysistype == 'behavior' ? chartoption.searchParam && chartoption.searchParam.events : chartoption.searchParam"
          :propgroups="chartoption.searchParam && chartoption.searchParam.groups"
          :propsetting="chartoption.chartSetting"
          :eventsList="eventsList"
          :measuresList="measuresList"
          @groupChange="groupChange"
        />
        <!-- 排序 -->
        <searchSort
          v-if="groupsList && groupsList.length"
          :ref="(el: any) => setRef(el, 'pagingRef')"
          :measuresList="measuresList"
          :groupsList="groupsList"
          :proppaging="getPaging()"
          @ordersChange="ordersChange"
        />
        <!-- 筛选 -->
        <searchFilter
          :key="eventkey"
          :ref="(el: any) => setRef(el, 'filterRef')"
          :analysistype="analysistype"
          :propfilter="chartoption.searchParam && chartoption.searchParam.filter"
          :eventsList="eventsList"
        />
      </div>

      <div class="searchbtn">
        <el-button :class="{ uncanclick: !(measuresList && measuresList.length) }" type="primary" @click="searchClick({})">查询</el-button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { createApp, ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import storGlobal from '@/stores/global'
import _ from 'lodash'
import bus from '@/plugin/bus.ts'
import searchEvent from '../components/search/searchEvent.vue'
import searchField from '../components/search/searchField.vue'
import searchMeasure from '../components/search/measure/searchMeasure.vue'
import searchGroup from '../components/search/group/searchGroup.vue'
import searchSort from '../components/search/sort/searchSort.vue'
import searchFilter from '../components/search/filter/searchFilter.vue'
import searchJs from './searchjs'
const router = useRouter()
const globalStore = storGlobal()
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()

/**
 * 有指标才可查询，查询时，从各组件获取请求参数，并获取最新设置数据 ，然后讲定义设置和图表设置组装成保存卡片的数据 settings。
 * 事件改变时，删除时将相关的指标、分组、排序、筛选条件删除
 *
 * 保存时: 1，当前选择指标的事件才有效；
 *        2，拖拽分组时，若当前拖拽属性对应的事件未选择指标，则提示 “ 当前事件添加指标后再添加分组 ”；
 *        3，新增删除指标时，分组展示优化
 */

const props = defineProps<{
  propsCnChartOption?: any
  propsChartOption?: any
}>()
const emit = defineEmits(['event-change', 'measure-change', 'change-res', 'change-set'])
const analysistype = ref('behavior')

const chartoption: any = ref(null)
const eventsList: any = ref([])
const measuresList = ref([])
const groupsList = ref([])
const eventkey = ref(0)
const debounce = _.debounce(
  () => {
    propGroupSetChange()
  },
  200,
  {
    trailing: true,
  },
)

const init = () => {
  chartoption.value = props.propsChartOption
  const metaType = props.propsChartOption.metaType
  analysistype.value = metaType == 'event' ? 'behavior' : metaType == 'entity' ? 'attribute' : 'bookmark'
  const searchParam = chartoption.value && chartoption.value.searchParam
  if (searchParam) {
    if (analysistype.value == 'behavior') {
      eventsList.value = [chartoption.value.customid]
    } else if (analysistype.value == 'attribute') {
      eventsList.value = [searchParam.category]
    }
  }
}

const namechange = ({ item, idx }) => {
  const cnChartOptions = sheetStore.cnCardData
  let finditem = cnChartOptions.find((x) => x.customid == item[idx].customid)
  finditem.chartSetting = item[idx].chartSetting
  bus.emit('sync-cnparams', cnChartOptions)
  emit('change-set', item[idx])
}
const eventchange = ({ item, isinit, isUpdate }) => {
  eventsList.value = item.filter((x) => x.selected).map((x: any) => x.customid)
  emit('event-change', { item, isinit, isUpdate })
}
const measureChange = (item) => {
  measuresList.value = item.map((x) => {
    if (x.operateObj.renameValue) {
      x.name = x.operateObj.renameValue
    }
    return x
  })
  debounce()
}
const groupChange = (item) => {
  groupsList.value = item.map((x) => {
    if (x.operateObj.renameValue) {
      x.name = x.operateObj.renameValue
    }
    return x
  })
  debounce()
}
const ordersChange = (item) => {
  // if (searchParam.value.paging && searchParam.value.paging.orders) {
  //   searchParam.value.paging.orders = item
  // }
}
const getPaging = () => {
  let paging = _.cloneDeep(chartoption.value && chartoption.value.searchParam && chartoption.value.searchParam.paging)
  if (!paging) return null
  const measureCodes = measuresList.value.map((x) => x.code)
  const groupsCodes = groupsList.value.map((x) => x.code)
  const filterorders = paging.orders
  if (!measureCodes.length) return
  filterorders.forEach((x) => {
    let findfield = ''
    if (x.usage == 'Measure') {
      findfield = measuresList.value[x.index]
      if (!x.code) {
        x.code = findfield.code
      } else if (x.code != findfield.code) {
        const findfidx = measuresList.value.findIndex((m) => m.code == x.code)
        x.index = findfidx
      }
    }
    if (x.usage == 'Group') {
      findfield = groupsList.value[x.index]
      if (!x.code) {
        x.code = findfield.code
      } else if (!findfield || x.code != findfield.code) {
        const findfidx = groupsList.value.findIndex((m) => m.code == x.code)
        x.index = findfidx
      }
    }
  })
  paging.orders = filterorders
  return paging
}

const cardname = ref('')
const getBookmarkName = () => {
  if (!(chartoption.value.chartSetting && chartoption.value.chartSetting.nameCN)) {
    const fieldsList = refs['measureRef'].exportNameParam()
    const groupsList = (refs['groupRef'] && refs['groupRef'].exportParam()) || []
    globalStore.setIsInitNewName(false)
    return searchJs.initBookmarkEventName({ measurelist: fieldsList, nameCN: chartoption.value.chartSetting.nameCN })
  } else {
    return (chartoption.value.chartSetting && chartoption.value.chartSetting.nameCN) || cardname.value
  }
}
const getInitCardName = () => {
  const fieldsList = refs['measureRef'].exportNameParam()
  const groupsList = (refs['groupRef'] && refs['groupRef'].exportParam()) || []
  globalStore.setIsInitNewName(false)
  cardname.value = searchJs.initBookmarkEventName({ measurelist: fieldsList, nameCN: chartoption.value.chartSetting.nameCN })
  return cardname.value
}
const propGroupSetChange = () => {
  if (measuresList.value && measuresList.value.length && chartoption.value.chartSetting) {
    chartoption.value.chartSetting['propGroupSet'] = searchJs.initNewSetting({
      chartoption: chartoption.value,
      measuresList: measuresList.value,
      groupsList: groupsList.value,
    })
  }
}

// 组件 refs
const refs: any = reactive({
  measureRef: ref(null),
  groupRef: ref(null),
  pagingRef: ref(null),
  filterRef: ref(null),
})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}
const timeRanges = ref()
const timeRangesChange = (item: any) => {
  timeRanges.value = item
}
const searchClick = ({ refresh }) => {
  let param = ''
  if (analysistype.value == 'bookmark') {
    // 如果是卡片 模板分析查询是否有时间组件
    const category = props.propsChartOption.category
    param = props.propsChartOption.searchParam
    if (category == 'template') {
      const findTimePicker = param.components.find((c) => c.type == 'TimePicker')
      if (findTimePicker) {
        findTimePicker.timeRange = timeRanges.value[0]
      }
    }

    let propGroupSet = ''
    // 根据定义获取最新 设置
    propGroupSet = searchJs.initNewSetting({ chartoption: props.propsChartOption, measuresList: measuresList.value, groupsList: groupsList.value }, 'search')
    emit('change-res', { param, propGroupSet, refresh })
  }
  if (!(measuresList.value && measuresList.value.length)) return
  // 查询时 获取每个组件最新定义
  // 事件指标
  const events = (refs['measureRef'] && refs['measureRef'].exportParam()) || []
  // 分组
  const groups = (refs['groupRef'] && refs['groupRef'].exportParam()) || []
  // 排序
  let paging = (refs['pagingRef'] && refs['pagingRef'].exportParam()) || null
  // 筛选条件
  const filter = (refs['filterRef'] && refs['filterRef'].exportParam()) || null
  // 排序根据分组 过滤一次
  const orders = paging && paging.orders.filter((x) => (x.usage == 'Group' && groups[x.index]) || x.usage !== 'Group')
  if (orders && orders.length) {
    paging.orders = orders.map((ord) => {
      return {
        direction: ord.direction,
        index: ord.index,
        usage: ord.usage,
      }
    })
  } else {
    paging = null
  }
  if (analysistype.value == 'behavior') {
    param = {
      contrastType: (props.propsChartOption.searchParam && props.propsChartOption.searchParam.contrastType) || 'Current',
      events,
      filter,
      groups,
      paging,
      timeRanges: timeRanges.value,
    }
  }
  if (analysistype.value == 'attribute') {
    param = {
      category: props.propsChartOption.code,
      measures: events[0].measures,
      filter,
      groups,
      paging,
    }
  }

  let propGroupSet = ''
  // 根据定义获取最新 设置
  propGroupSet = searchJs.initNewSetting({ chartoption: props.propsChartOption, measuresList: measuresList.value, groupsList: groupsList.value }, 'search')
  emit('change-res', { param, propGroupSet, refresh })
  // searchParam.value = param
}

const propseventid = computed(() => props.propsChartOption && props.propsChartOption.customid)
watch(
  () => propseventid.value,
  (newval, oldval) => {
    // 数据集修改
    init()
  },
  { deep: true },
)
watch(
  () => measuresList.value.length,
  (newval, oldval) => {
    // 指标改变 通知标题修改
    if (newval.length || oldval.length) {
      emit('measure-change', measuresList.value)
    }
  },
)

onMounted(() => {
  init()
  bus.on('timeRanges-change', (item: any) => {
    timeRangesChange(item)
  })
})
onBeforeUnmount(() => {
  bus.off('timeRanges-change')
})
defineExpose({ getBookmarkName, getInitCardName, searchClick })
</script>

<style lang="scss">
@import '@/assets/style/v3/search.scss';
@import '@/assets/style/pages/groupCom.scss';
</style>

<style lang="scss" scoped>
.newsearch {
  .searchbtn {
    width: 100%;
    position: absolute;
    bottom: 0;
    background: #fff;
    .el-button {
      margin: 10px;
      border-radius: 20px;
      width: calc(100% - 20px);
      &.uncanclick {
        background: rgba(0, 0, 0, 0.1);
        border: 1px solid rgba(0, 0, 0, 0.01);
      }
    }
  }
}
</style>

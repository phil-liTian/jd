<template>
  <!-- 拖拽 -->
  <div class="cn-grid-list" :key="gridkey" v-if="gridData.length > 0">
    <grid-layout
      :layout.sync="gridData"
      :col-num="12"
      :row-height="52"
      :responsive="false"
      :is-draggable="true"
      :is-resizable="true"
      :vertical-compact="true"
      :use-css-transforms="true"
      :margin="[15, 15]"
      @layout-updated="layoutUpdated"
      @layout-ready="layoutReady"
    >
      <grid-item
        v-if="gridReady"
        :class="fullScreenId == item.id ? 'fullScreen' : ''"
        v-for="item in gridData"
        :x="item.x"
        :y="item.y"
        :w="item.w"
        :h="item.h"
        :i="item.i"
        @mouseleave="mouseleaveGridItem"
      >
        <template v-for="chartItem in chartData">
          <div
            class="grid-item cardloading"
            v-if="chartItem.id === item.id"
            v-loading="chartItem.loading"
            :class="'loading' + basicInfo.project.mainColor"
            :element-loading-svg="''"
          >
            <div class="grid-title">
              <div class="signFull">
                <h3 v-if="chartItem.definition.settings.styleSet && chartItem.definition.settings.styleSet.showTitle">{{ chartItem.name }}</h3>
                <span @click="signFull">退出全屏</span>
              </div>
              <!-- 设置 -->
              <div class="set-btn">
                <cardSet
                  :propitem="chartItem"
                  :propactiveid="activeid"
                  @change-set="(setval) => changeSet(setval, item)"
                  @activebtn="activebtn(item)"
                  @updatebookmark="updatebookmark"
                  @copybookmark="copybookmark"
                  @refreshbookmark="refreshbookmark(item)"
                  @delete="deleteItem(item)"
                  @moveFilter="moveFilter"
                  @exportItem="exportItem(chartItem)"
                />
              </div>
            </div>
            <div class="grid-item-main" :style="{ height: chartItem.name ? 'calc(100% - 20px)' : '100%' }">
              <!-- 所有页面元素组件 -->
              <cardModules
                v-if="(chartItem.category == 'complexreport' && chartItem.cardData) || chartItem.category != 'complexreport'"
                :propCardInfo="chartItem"
                :key="chartItem.category != 'complexreport' && chartItem.chartkey"
                @changeitem="(emitData) => changeItem(emitData, chartItem)"
              />
            </div>
          </div>
        </template>
      </grid-item>
    </grid-layout>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount, watch, provide } from 'vue'
import _ from 'lodash'
import { useRoute } from 'vue-router'
import cardSet from '@/components_dashboard/cardSet/index.vue'
import { updateBookmarkPosition, getBookmark } from '@/api/biapi'
import cnDashboardJs from '@/views/Cndashboard/cmdashboard'
import cardModules from '@/components_dashboard/cardModules/index.vue'
import commonSheetJs from '@/script/commonSheet'
import bus from '@/plugin/bus'
import Scheduler from '@/plugin/Scheduler'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { basicInfo } = globalStore
const route = useRoute()
const dashboardID = route.query.dashboardID

const props = defineProps<{
  propBookmarks?: any
}>()
const emit = defineEmits(['deletebookmark', 'copybookmark', 'moveFilter'])

/**
 * 数据面板（中国式报表）
 * 筛选器操作后 触发联动卡片重新请求
 *
 */

/*------------------------------------ 初始 start --------------------------------------------*/
const gridReady = ref(false) // 加载完后再渲染 可避免页面元素晃动
const gridData = ref([]) //位置
const copygridData = ref([]) //暂存位置
const chartData: any = ref([]) //卡片数据
const activeid = ref('') //当前选中卡片
const gridkey = ref(0)
const initBookmarks = ref([])

const init = () => {
  initBookmarks.value = getInitBookmarks()
  const dashboardDateFilterIds = getDashboardDateFilter()
  const positions = props.propBookmarks.map((x, i) => {
    const pos = {
      id: x.id,
      x: x.positionV2.col,
      y: x.positionV2.row,
      w: x.positionV2.x,
      h: x.positionV2.y,
      i,
    }
    return pos
  })
  gridData.value = positions
  const scheduler = new Scheduler(5, route.fullPath)
  setTimeout(() => {
    initBookmarks.value.forEach(async (x, i) => {
      await setChartData({ idx: i, bookmark: x, scheduler, dashboardDateFilterIds, isInit: true })
    })
    scheduler.start()
  }, 50)
}
const setChartData = async ({ idx, bookmark, scheduler, datasets, refresh, dashboardDateFilterIds, isInit }) => {
  const filterSets = chartData.value[idx]?.filterSets || ''
  chartData.value[idx] = cnDashboardJs.initChartDefinition({ bookmark })
  chartData.value[idx].i = idx
  chartData.value[idx].chartkey = new Date().getTime()
  chartData.value[idx].initLoading = true
  if (filterSets) {
    chartData.value[idx].filterSets = filterSets
  }
  if (bookmark.category == 'complexreport') {
    if (!(dashboardDateFilterIds && dashboardDateFilterIds.includes(bookmark.id))) {
      chartData.value[idx].cardData = await cnDashboardJs.initChartData({ bookmark, scheduler, datasets, refresh })
    }
    const findFilter = initBookmarks.value.filter((x) => {
      const initPrefilter = x.initPrefilter && x.initPrefilter.find((c) => c.id == bookmark.id)
      return initPrefilter
    })
    // 如果当前筛选器关联的卡片都请求数据完成 则触发筛选器方法
    if (findFilter && findFilter.length && isInit) {
      findFilter.forEach((x) => {
        const findUnData = x.initPrefilter.filter((p) => {
          const findChart = chartData.value.find((c) => c.id == p.id && !c.initLoading)
          return findChart
        })
        if (!findUnData.length) {
          chartData.value[idx].initLoading = true
          setTimeout(() => {
            bus.emit('active-trigger-date', x.id)
            x.initPrefilter.forEach((m) => {
              let finditem = chartData.value.find((n) => n.id == m.id)
              if (finditem) finditem.initLoading = false
            })
          }, 1000)
        }
      })
    }
  }
}
// 报表查询到数据后
const searchEnd = ({ bookmark, searchData }) => {
  const findItem = chartData.value.find((x) => x.id == bookmark.id)
  const { celldata, options, config } = commonSheetJs.cardDataToCellData({
    cardData: searchData,
    bookmarkres: { ...bookmark, definition: JSON.parse(bookmark.definition) },
  })
  findItem.cardData = searchData
  findItem.celldata = celldata
  findItem.cardOptions = { options, sheetOption: config }
  setTimeout(() => {
    findItem.loading = false
  }, 350)
}
/*------------------------------------ 初始 end --------------------------------------------*/
/*------------------------------------ 设置 start --------------------------------------------*/
const fullScreenId = ref('')
const changeSet = (set, item) => {
  if (set.type == 'fullscreen') {
    fullScreenId.value = fullScreenId.value == item.id ? '' : item.id
  }
}

const signFull = () => {
  fullScreenId.value = ''
}

const activebtn = (item) => {
  activeid.value = !activeid.value ? item.id : ''
}
const refreshbookmark = async (item) => {
  const bookmark = props.propBookmarks.find((x) => x.id == item.id)
  const idx = chartData.value.findIndex((x) => x.id == item.id)
  const findChart = chartData.value.find((x) => x.id == item.id)
  const newdatasets = cnDashboardJs.addDatasets(findChart)
  await setChartData({ idx, bookmark, datasets: newdatasets, refresh: true })
}
const deleteItem = (item) => {
  const findidx = gridData.value.findIndex((x) => x.id == item.id)
  gridData.value.splice(findidx, 1)
  gridData.value.forEach((x, i) => {
    x.i = i
  })
  chartData.value.splice(findidx, 1)
  emit('deletebookmark', item)
  gridkey.value++
  gridReady.value = false
}
/*------------------------------------ 设置 end --------------------------------------------*/
/*------------------------------------ 筛选器 start --------------------------------------------*/
// text 修改编辑保存后 需同步 chartData
const updatebookmark = async (item) => {
  const bookmarkRes = await getBookmark(item.id)
  const bookmark = props.propBookmarks.find((x) => x.id == item.id)
  const idx = chartData.value.findIndex((x) => x.id == item.id)
  bookmark.definition = bookmarkRes.data.definition
  await setChartData({ idx, bookmark })
}
// 筛选器回调:
// 1: 把筛选器数据先放到关联的卡片上 filterSets:{ id:{}} ;
// 2: 把没被关联但是卡片有这个筛选器的数据清掉
// 3: 再把这些卡片上所有的筛选器数据 拼成最新的注入数据 再查询所有卡片linkageBookmarks 并更新
const changeItem = (emitData: any, chartItem: any) => {
  let linkageBookmarks: any = []
  if (chartItem.category == 'filter') {
    emitData.forEach(async (x) => {
      if (x.dataSets && x.dataSets.length) {
        const findChart = chartData.value.find((c) => c.id == x.id)
        if (findChart) {
          if (!findChart.filterSets) findChart.filterSets = {}
          findChart.filterSets[chartItem.id] = x
          linkageBookmarks.push(x.id)
        }
      }
    })
  }
  // 筛选卡片里只保留被当前筛选器关联的
  chartData.value.forEach((c) => {
    if (c.filterSets && c.filterSets[chartItem.id] && !linkageBookmarks.includes(c.id)) {
      delete c.filterSets[chartItem.id]
    }
  })

  linkageBookmarks.forEach(async (x) => {
    const bookmark = props.propBookmarks.find((c) => c.id == x)
    const findChart = chartData.value.find((c) => c.id == x)
    const findidx = chartData.value.findIndex((c) => c.id == x)
    const newdatasets = cnDashboardJs.addDatasets(findChart)
    await setChartData({ idx: findidx, bookmark, datasets: newdatasets })
  })
}

const filtertoolsEnd = (item) => {
  changeItem(item, { category: 'filter' })
}

// 初始如果有时间筛选器在面板 则初始按筛选器显示时间渲染，新增初始 initFilter 参数 如果有参数则查询条件新增参数
const getInitBookmarks = () => {
  return props.propBookmarks.map((x) => {
    if (x.category == 'filter') {
      const definition = JSON.parse(x.definition)
      const elementSet = JSON.parse(definition.settings.elementSet)
      const content = elementSet && elementSet.content
      const filterConfig = content && content.filterConfig
      if (filterConfig && content.reportRelate && content.reportRelate.length) {
        x.initPrefilter = content.reportRelate
      }
      if (content && content.location == 'Dashboard' && content.filterType == 'date') {
        x.initCards = content.reportRelate.map((x) => x.id)
      }
    }
    return x
  })
}
const getDashboardDateFilter = () => {
  let ids = []
  const initdatefilters = initBookmarks.value.filter((x) => x.initCards)
  initdatefilters.forEach((x) => {
    ids = ids.concat(x.initCards)
  })
  return ids
}
/*------------------------------------ 筛选器 end --------------------------------------------*/

/*------------------------------------ 数据面板操作 start --------------------------------------------*/
// 完成mount中的所有操作时生成的事件
const layoutReady = () => {
  gridReady.value = true
}
// 更新事件（布局更新或栅格元素的位置重新计算）
const layoutUpdated = (newLayout) => {
  if (!gridReady.value) return
  let newgrid = newLayout.map((x, idx) => {
    return {
      dashboardID: dashboardID,
      bookmarkID: x.id,
      row: x.y,
      col: x.x,
      x: x.w,
      y: x.h,
    }
  })
  try {
    updateBookmarkPosition(newgrid).then(
      (v) => {
        gridData.value.map((x, i) => {
          gridData.value[i] = x
        })
        copygridData.value = JSON.parse(JSON.stringify(gridData.value))
      },
      (e) => {
        _.cloneDeep(copygridData.value).forEach((x, i) => {
          gridData.value[i] = x
        })
      },
    )
  } catch (error) {
    _.cloneDeep(copygridData.value).forEach((x, i) => {
      gridData.value[i] = x
    })
  }
}
const mouseleaveGridItem = () => {
  activeid.value = ''
}
/*------------------------------------ 数据面板操作 end --------------------------------------------*/
const copybookmark = () => {
  emit('copybookmark')
}
// 监听卡片新增
const bookmarkChanhe = async (isadd: string) => {
  gridkey.value++
  gridReady.value = false
  if (isadd == 'add') {
    const gridDataIds = gridData.value.map((x) => x.id)
    const finditem = props.propBookmarks.find((x) => !gridDataIds.includes(x.id))
    const pos = {
      id: finditem.id,
      x: finditem.positionV2.col,
      y: finditem.positionV2.row,
      w: finditem.positionV2.x,
      h: finditem.positionV2.y,
      i: gridData.value.length,
    }
    gridData.value.push(pos)
    // chartData.value[gridData.value.length - 1] = await cnDashboardJs.initChartData({ bookmark: finditem })
    // chartData.value[gridData.value.length - 1].i = gridData.value.length - 1

    await setChartData({ idx: gridData.value.length - 1, bookmark: finditem })
  } else {
  }
}
const moveFilter = () => {
  emit('moveFilter')
}
const exportItem = (item) => {
  bus.emit('export-excel', item)
}

watch(
  () => props.propBookmarks.length,
  (newLen, oldLen) => {
    if (newLen > oldLen) {
      bookmarkChanhe('add')
    }
  },
)
onMounted(() => {
  init()
  bus.on('search-end', (item) => {
    searchEnd(item)
  })
  bus.on('filtertools-end', (item) => {
    filtertoolsEnd(item)
  })
})
onBeforeUnmount(() => {
  bus.off('search-end')
  bus.off('filtertools-end')
})
</script>

<style lang="scss" scoped>
.cn-grid-list {
  margin-top: 10px;
  width: 100%;
  .vue-grid-layout {
    width: calc(100% + 15px);
    margin-left: -15px;
    margin-right: -15px;
  }
  .vue-grid-item {
    padding: 10px 15px;
    border-radius: 6px;
    @include theme_bg1($theme-light);
    &:hover {
      z-index: 19;
    }
  }
  .grid-item {
    height: 100%;
  }
  .grid-title {
    display: flex;
    justify-content: space-between;
    line-height: 20px;
    .signFull {
      box-shadow: 0 0 15px 0 rgba(136, 152, 170, 0.25);
      display: flex;
      align-items: center;
      justify-content: space-between;
      h3 {
        font-size: 16px;
        color: #333;
        padding-top: 5px;
      }
      span {
        display: none;
      }
    }
  }
  .grid-item-main {
    width: 100%;
    height: 100%;
  }
}
</style>
<style lang="scss">
.cn-grid-list {
  .grid-title {
    position: relative;
    .set-btn {
      position: absolute;
      right: -15px;
      top: 0;
      z-index: 99;
      display: none;
      @include theme_bg1($theme-light);
      border-radius: 6px;
      padding-top: 2px;
      i {
        color: #adb5bd;
      }
    }
  }
  .vue-grid-item {
    &:hover {
      .set-btn {
        display: block;
        i:hover {
          @include high_color1($highcolor-cheng);
        }
      }
    }
  }
}
.fullScreen {
  transform: none !important;
  position: fixed !important;
  width: 100% !important;
  height: 100% !important;
  left: 0 !important;
  top: -2px !important;
  z-index: 99999 !important;
  padding-top: 0 !important;
  .signFull {
    width: calc(100% + 30px);
    height: 64px;
    margin-left: -15px;
    margin-right: -15px;
    padding-left: 15px;
    span {
      display: block !important;
      line-height: 34px;
      margin-right: 20px;
      cursor: pointer;
      @include high_color1($highcolor-cheng);
    }
  }
  .set-btn {
    display: none !important;
  }
  .grid-item-main {
    height: calc(100% - 60px) !important;
  }
}
</style>

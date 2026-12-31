<template>
  <div class="cndashboard">
    <div class="dashboard-head">
      <div>
        <filterTools v-if="filterBarData.length" :propBookmarks="filterBarData" @deletebookmark="deletebookmark" @moveFilter="moveFilter" />
      </div>
      <div class="addbtn">
        <addBtnDialog @addbookmark="addbookmark" />
      </div>
    </div>
    <div class="dashboard-main">
      <draggableList
        v-if="dashboardData.length"
        :propBookmarks="dashboardData"
        @copybookmark="copybookmark"
        @deletebookmark="deletebookmark"
        @moveFilter="moveFilter"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, provide, watch, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import addBtnDialog from '@/components_dashboard/pageElements/addBtn.vue'
import filterTools from './filterTools/index.vue'
import draggableList from './draggableList/index.vue'
import { getBookmarks } from '@/api/biapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { menus } = globalStore
const route = useRoute()

/**
 * 数据面板页面：
 * 初始根据卡片字段 location : 'Dashboard'/'FilterBar' 分为筛选器渲染和数据面板渲染
 * 先获取页面卡片，然后根据定义请求数据，每次最多请求5个卡片，单个卡片请求完成后更新数据并渲染卡片
 *
 *
 */

/**
 * 筛选器参数：
 * {
 *  location:'Dashboard',
 *  filterType:'condition', // select date condition
 *  fieldConfig:{ //字段配置数据
 *    // 选择 日期 条件 只传各自的参数
 *  },
 *  reportRelate:[] // 报表联动数据
 */

const dashboardData = ref([]) //位于面板的卡片
const filterBarData = ref([]) //位于筛选栏的卡片

// let dashboard = ''
const init = () => {
  // 获取当前dashboard
  // dashboard = findItemById(menus.dashboards, watchdashboardID.value)
  initbookmarks()
}
// function findItemById(array, id) {
//   for (const item of array) {
//     if (item.id == id) {
//       return item
//     }
//     if (item.children) {
//       const result = findItemById(item.children, id)
//       if (result) {
//         return result
//       }
//     }
//   }
//   return null
// }

const initbookmarks = () => {
  const dashboardID = route.query.dashboardID
  let newdashboardData: any = []
  let newfilterBarData: any = []
  getBookmarks('bi', dashboardID).then((v: any) => {
    v.data.forEach((element) => {
      if (element.category !== 'filter') {
        newdashboardData.push(element)
      }
      if (element.category === 'filter') {
        const definition = JSON.parse(element.definition)
        const elementSet = JSON.parse(definition.settings.elementSet)
        elementSet.location === 'Dashboard' ? newdashboardData.push(element) : newfilterBarData.push(element)
      }
    })
    dashboardData.value = newdashboardData
    filterBarData.value = newfilterBarData
  })
}

const addbookmark = () => {
  initbookmarks()
}
const copybookmark = () => {
  initbookmarks()
}
const deletebookmark = (item) => {
  const findidx = dashboardData.value.findIndex((x) => x.id == item.id)
  dashboardData.value.splice(findidx, 1)
}

const moveFilter = () => {
  dashboardData.value = []
  filterBarData.value = []
  initbookmarks()
}

const watchdashboardID = computed(() => route.query.dashboardID)
watch(watchdashboardID, (newVal, oldVal) => {
  dashboardData.value = []
  filterBarData.value = []
  initbookmarks()
})
provide('bookmarksList', dashboardData)
onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.cndashboard {
  margin-left: 15px;
  height: 100%;
  overflow: auto;
}
.dashboard-head {
  width: 100%;
  min-height: 54px;
  @include theme_bg1($theme-light);
  padding: 4px 15px;
  display: flex;
  justify-content: space-between;
  h3 {
    font-size: 18px;
    @include theme_color2($highcolor-cheng);
  }
  .addbtn {
    height: 46px;
    display: flex;
    align-items: center;
    outline-style: none;
  }
}
.dashboard-main {
}
</style>

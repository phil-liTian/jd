<template>
  <div class="app-homecontainer">
    <div class="app-homeleft">
      <div class="app-box">
        <div class="app-box">
          <div class="app-box-title">
            <span class="box-titleleft">数据总览</span>
            <div>
              <span class="box-titleright">数据更新时间：{{ refreshData }}</span>
              <a :href="url1" target="_blank" class="box-more">更多数据</a>
            </div>
          </div>
          <div class="app-box-con app-sumary-con">
            <Sumary>
              <sumary-item v-model="sumaryItemData1"></sumary-item>
              <sumary-item v-model="sumaryItemData2"></sumary-item>
              <sumary-item v-model="sumaryItemData3"></sumary-item>
            </Sumary>
          </div>
        </div>
      </div>

      <div class="app-box mar-top">
        <div class="app-box-title">
          <span class="box-titleleft">运营实况</span>
          <div>
            <span class="box-titleright">数据更新时间：{{ refreshData }}</span>
            <a :href="url2" target="_blank" class="box-more">更多数据</a>
          </div>
        </div>
        <div class="app-box-con app-sumary-con app-rank-box">
          <rankList v-model="rankData1"></rankList>
          <rankList v-model="rankData2"></rankList>
          <rankList v-model="rankData3"></rankList>
        </div>
      </div>

      <div class="app-box mar-top">
        <div class="app-box-title">
          <span class="box-titleleft">运营指南</span>
        </div>
        <div class="app-box-con app-sumary-con app-box-grid">
          <div v-for="(item, index) in guidenceData" :key="index" class="grid-item">
            <div class="grid-tit">{{ item.tit }}</div>
            <div class="grid-li" v-for="(items, index) in item.list" :key="index" @click="goto(items.url)">
              <img class="item-img" :src="items.img" />
              <p>
              <div class="item-tit">{{ items.tit }}</div>
              <div class="item-sub">{{ items.sub }}</div>
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="app-homeright">
      <!-- 活动日历 -->
      <rightinfo v-model="activityCalendarData"></rightinfo>

      <!-- 任务事项 -->
      <rightinfo v-model="jobData"></rightinfo>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import rankList from '@/components/Statistics/ranklist.vue'
import rightinfo from '@/components/Statistics/rightinfo.vue'
import Sumary from '@/components/Statistics/Sumary.vue'
import SumaryItem from '@/components/Statistics/SumaryItem.vue'
import { ElMessage, dayjs } from 'element-plus'
import { getCorpJobListApi, getActivityCalendarApi } from '@/api/wecom/statistics'
import config from '@/utils/config'
const today =  dayjs().format('YYYY-MM-DD');  // 获取今天
const todayStart = dayjs().startOf('day').format('YYYY-MM-DD HH:mm:ss'); // 获取今天开始时间
const todayEnd = dayjs().endOf('day').format('YYYY-MM-DD HH:mm:ss'); // 获取今天结束时间
const yesterday = dayjs().subtract(1, 'day').format('YYYY-MM-DD');  //获取昨天

const refreshData = ref(todayStart)
const route = useRoute()
const mallID = ref(route.query.mallID || 0)

const url1 = ref(`${config.mpBase}/a/wecom/dataStatistics/customers?mallID=${mallID.value}`) // 客户数据统计
const url2 = ref(`${config.mpBase}/a/wecom/dataStatistics/contact?mallID=${mallID.value}`) // 客户联系人统计

const sumaryItemData1 = reactive({type: 1, date: [yesterday, yesterday]})
const sumaryItemData2 = reactive({type: 2, date: [yesterday, yesterday]})
const sumaryItemData3 = reactive({type: 3, date: [yesterday, yesterday]})

const rankData1 = reactive({
  type: 16,
  date: [yesterday, yesterday]
})


const rankData2 = reactive({
  type: 17,
  date: [yesterday, yesterday]
})


const rankData3 = reactive({
  type: 18,
  date: [yesterday, yesterday]
})

const guidenceData = ref([
  {
    tit: '引流获客',
    list: [
      {
        img: '/@pic/sp_mall/73gfa6e8-b863-44e3-aa42-afb844cdad20.png',
        tit: '欢迎语配置',
        sub: '客户添加后发送欢迎语',
        url: `${config.mpBase}/a/wecom/community/welcome/list?mallID=${mallID.value}`
      },
      {
        img: '/@pic/sp_mall/78g7a7cf-a7d2-4683-b007-45a8d395a77e.png',
        tit: '标签配置',
        sub: '设置标签，扫码自动打标签',
        url: `${config.mpBase}/a/wecom/community/tag/list?mallID=${mallID.value}`
      },
      {
        img: '/@pic/sp_mall/77gda83f-6634-4470-a035-7483d7e8fac1.png',
        tit: '二维码创建',
        sub: '创建二维码，添加客户',
        url: `${config.mpBase}/a/wecom/community/code/list?mallID=${mallID.value}`
      },
    ],
  },
  {
    tit: '用户活跃',
    list: [
      {
        img: '/@pic/sp_mall/70g7a0d1-31f3-4fdf-9b5c-a06880ff341c.png',
        tit: '消息群发',
        sub: '向客户群发企微消息或短信等',
        url: `${config.mpBase}/a/msg2/customgroup/list?mallID=${mallID.value}`
      },
      {
        img: '/@pic/sp_mall/7egaaedb-a254-47da-b27d-fb63174d7925.png',
        tit: '营销道具',
        sub: '配置仅限企微客户或企微群员的营销道具',
        url: `${config.mpBase}/a/wecom/operationsManagement/marketingProps?mallID=${mallID.value}`
      },
      {
        img: '/@pic/sp_mall/7bg9a401-21c6-48fa-868d-0d2c3abe99c9.png',
        tit: '海报编辑',
        sub: '编辑创建海报内容，用于活动转发',
        url: `${config.mpBase}/a/wecom/content/material/list?mallID=${mallID.value}`
      },
    ],
  },
  {
    tit: '营销转化',
    list: [
      {
        img: '/@pic/sp_mall/76g5ade1-cff3-4900-8dd0-77f9ac09e9a0.png',
        tit: '团购',
        sub: '配置团购，在企微社群中使用',
        url: `${config.tuan}/Tuan/TuanList?mallID=${mallID.value}&groupID=3`
      },
      {
        img: '/@pic/sp_mall/7bgea384-24c3-4721-9203-3d3f951c0145.png',
        tit: '活动',
        sub: '配置项目活动，引导客户前往',
        url: `${config.mpBase}/a/hui/Promotion/ActivityList?mallID=${mallID.value}&groupID=1`
      },
      {
        img: '/@pic/sp_mall/7fg5a3fa-20a9-44a7-9acf-ff0173d089d5.png',
        tit: '电商',
        sub: '配置电商商品，在社群进行转化',
        url: `${config.shopping}/MallProduct?mallID=${mallID.value}`
      },
    ],
  },
])

// 活动日历
const activityCalendarData = reactive({
  title: '活动日历',
  type: 1,
  url:  `${config.mpBase}/a/wecom/operationsManagement/activityCalendar?mallID=${mallID.value}`,
  list: []
})

// 任务事项
const jobData = reactive({
  title: '任务事项',
  type: 2,
  url: `${config.mpBase}/a/wecom/operationsManagement/taskManage?mallID=${mallID.value}`,
  list: []
})

const weekDates = [
  { name: '星期一', id: 1, wname: '一' },
  { name: '星期二', id: 2, wname: '二' },
  { name: '星期三', id: 3, wname: '三' },
  { name: '星期四', id: 4, wname: '四' },
  { name: '星期五', id: 5, wname: '五' },
  { name: '星期六', id: 6, wname: '六' },
  { name: '星期日', id: 7, wname: '日' },
]

const getActivityTime = (item: any) => {
  let weekNames = ['']
  let dayOfMonth = ''
  let time = ''

  if (item?.weekList) {
    weekNames = weekDates.filter((item1) => item.weekList?.includes(item1.id)).map((item2) => item2.wname)
  }
  if (item?.dayOfMonth) {
    dayOfMonth = item.dayOfMonth.join(',')
  }

  const timsData: any = {
    0: `每日 ${item.startTime}-${item.endTime}`, //日
    1: `每周${weekNames?.join(',')} ${item.startTime}-${item.endTime}`, //周
    2: `每月${dayOfMonth}号 ${item.startTime}-${item.endTime}`, //月
  }

  if (item.activityCycle == 1) { 
    // 单次活动
    time = `${dayjs(item.startDateTime).format('YYYY年MM月DD日 HH:mm:ss')}-${dayjs(item.endDateTime).format('YYYY年MM月DD日 HH:mm:ss')}`
  } else {
    // 循环活动
    time = timsData[item.activityFrequency]
  }

  return time
}


const getActivityCalendarData = async () => {
  const res: any = await getActivityCalendarApi({
    mallId: mallID.value,
    startDate: todayStart,
    endDate: todayEnd,
  })
  if(res.bizCode === 1 && res.data) {
    const activityKeys = Object.keys(res.data)
    if(activityKeys.length) {
      if(res.data[activityKeys[0]]?.length) {
        const result = res.data[activityKeys[0]].map((item: any) => {
          return {
            title: item.activityName,
            desc: item.activityType === 1?'客户活动':'群活动',
            time: getActivityTime(item)
          }
        })
        activityCalendarData.list = result
      }
    }
  }
}

const getJobTime = (item: any) => {
  let time = ''
  if(item.jobCycle === 1) {
    time = '永久有效'
  } else if(item.jobCycle === 2) {
    time = `${dayjs(item.startTime).format('YYYY年MM月DD日 HH:mm:ss')} - ${dayjs(item.endTime).format('YYYY年MM月DD日 HH:mm:ss')}`
  }
  return time
}

const getJobData = async () => {
  const res: any = await getCorpJobListApi({
    mallId: mallID.value,
    date: today,
  })
  if(res.bizCode === 1 && res.data) {
     const result = res.data.map((item: any) => {
      return {
        title: item.jobName,
        desc: item.jobUsers,
        time: getJobTime(item),
      }
    })
    jobData.list = result
  }
}


function goto(url: string) {
  window.open(url, '_blank')
}

onMounted(() => {
  getActivityCalendarData()
  getJobData()
})
</script>

<style lang="scss" scoped>
@import '@/styles/statistics.scss';

.app-rank-box {
  display: flex;
}

.app-box-grid {
  display: grid;
  grid-template-columns: repeat(3, 320px);
  grid-template-rows: repeat(1, auto);
  gap: 10px 20px;

  .grid-item {
    padding: 20px;

    .grid-tit {
      font-size: 16px;
      margin-bottom: 20px;
      color: rgba(0, 0, 0, 0.85);
      font-weight: 500;
    }

    .grid-li {
      display: flex;
      align-items: center;
      margin-bottom: 20px;
      cursor: pointer;

      .item-img {
        width: 60px;
        height: 60px;
        margin-right: 12px;
      }

      .item-tit {
        font-size: 16px;
        color: rgba(0, 0, 0, 0.85);
      }

      .item-sub {
        font-size: 14px;
        color: #999;
        margin-top: 6px;
        white-space: nowrap;
      }
    }
  }
}
</style>

<template>
  <el-scrollbar v-loading="isLoading" ref="scrollbarRef" :class="noticeInfo?.isShow ? 'scrollall' : 'scrollall1'">
    <div v-for="(itemc, index) in calendarList" :key="itemc.key" :ref="setItemRef(index)">
      <el-calendar v-model="itemc.month">
        <template #header="{ date }">
          <el-row justify="space-between" @click.stop="handleCellClick" style="width: 100%; cursor: initial">
            <span link>{{ date }}</span>
            <el-button type="primary" link v-if="index === 0" @click="handleMonthChange('prev')">上个月</el-button>
          </el-row>
        </template>
        <template #date-cell="{ data }">
          <div class="cell-container" @click.stop="handleCellClick">
            <el-row :class="['cell-rowdate', dayjs().valueOf() < dayjs(data.date).valueOf() ? 'cell-rowdate-gray' : '']">
              <div :class="dayjs().format('YYYY-MM-DD') === data.day ? 'cell-datetit-cur' : ''">{{ data.date.getDate() }}</div>
              <div class="cell-titdate">{{ getLunarDay(data.date) }}</div>
              <div class="holidayclass" v-html="holidayList.find((items: any) => items.holidaysDate === data.day)?.html"></div>
            </el-row>
            <calendar-cell
              v-if="getDayEvents(data, cellWidth)?.length"
              :list="getDayEvents(data, cellWidth)"
              :data="data"
              @trigger="handleGoPlandetail"
            ></calendar-cell>
          </div>
        </template>
      </el-calendar>
    </div>
    <el-row style="padding: 0 15px; margin-top: -20px" justify="end">
      <el-button type="primary" link @click="handleMonthChange('next')">下个月</el-button>
    </el-row>
  </el-scrollbar>
</template>
<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import { dayjs } from 'element-plus'
import isoWeek from 'dayjs/plugin/isoWeek'
dayjs.extend(isoWeek)
import weekOfYear from 'dayjs/plugin/weekOfYear'
dayjs.extend(weekOfYear)
import weekday from 'dayjs/plugin/weekday'
dayjs.extend(weekday)
import { getLunar } from 'chinese-lunar-calendar'
import calendarCell from './components/calendar-cell.vue'
const scrollbarRef = ref<InstanceType<typeof ElScrollbar>>()
const isLoading = ref(false)
const cellWidth = ref(0) // 初始宽度
const currentType = ref('current') // 操作类型 上一月 or 下一月

const globalStore = useGlobalStore()
const { noticeInfo } = storeToRefs(globalStore)

interface Props {
  data: {
    categoryID: number
    subCategoryID: number
    date: string
    keywords: string
    projectID: any
    type: number
    week: number
    aplanStatus?: any
    mplanStatus?: any
  }
}
const emit = defineEmits(['daychange'])
const props = withDefaults(defineProps<Props>(), {
  data: {
    categoryID: 0,
    subCategoryID: 0,
    date: '',
    keywords: '',
    projectID: '',
    type: 0,
    week: 1,
    aplanStatus: 1,
    mplanStatus: 0,
  },
})
const route = useRoute()
const router = useRouter()
const atype = ref(route.query.atype) // 营销规则类型
const queryData = atype.value ? { atype: atype.value } : {}
const processedEvents = ref<any>([])
const holidayList = ref<any>([])
const lunarData = ref<any>({}) // 用于缓存计算过的农历数据，提高性能
const periodicArr = ref([
  { label: '每日', value: 'day' },
  { label: '每周', value: 'week' },
  { label: '每月', value: 'month' },
  { label: '每季度', value: 'quarter' },
  { label: '每年', value: 'year' },
  { label: '有效期内', value: 'range' },
])
const calendarList = ref<any>([])
// 计算农历日期并返回“初几”这样的格式
const getLunarDay = (date: any) => {
  const key = date.toISOString()
  if (!lunarData.value[key]) {
    const lunarInfo = getLunar(date.getFullYear(), date.getMonth() + 1, date.getDate())
    lunarData.value[key] = lunarInfo.dateStr
  }
  return lunarData.value[key]
}
const refList = ref<any>([])
const setItemRef = (index: number) => {
  return (el: any) => {
    if (el) {
      refList.value[index] = el
    }
  }
}
//点击某个cell
//点击跳转某个计划
const handleGoPlandetail = (row: any) => {
  const routeData = router.resolve({
    name: 'planEdit',
    query: {
      projectID: row.projectID,
      planID: row.planID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      ...queryData,
    },
  })
  window.open(routeData.href, '_blank')
}

watch(
  () => props.data,
  (value) => {
    if (value.week === 1) {
      changeLocal.changeLoacal('cn')
    } else {
      changeLocal.changeLoacal('en')
    }
    handleCanlendar(value)
  }
)

const handleResize = useDebounce(() => {
  handleRefresh()
}, 100)

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
})

onMounted(() => {
  getLunarDay(new Date())
  handleCanlendar(props.data)
  window.addEventListener('resize', handleResize)
})

const handleRefresh = () => {
  const targetElement0 = refList.value[0]
  const targetElement1 = refList.value[1]
  const targetElement2 = refList.value[2]

  // 更新日历单元格宽度
  cellWidth.value = targetElement1?.querySelectorAll('.el-calendar-table__row .el-calendar-day')[0]?.offsetWidth

  // 更新窗口滚动位置
  if (currentType.value === 'current') {
    scrollbarRef.value?.setScrollTop(targetElement1?.offsetTop)
  } else if (currentType.value === 'prev') {
    scrollbarRef.value?.setScrollTop(targetElement0?.offsetTop)
  } else if (currentType.value === 'next') {
    scrollbarRef.value?.setScrollTop(targetElement2?.offsetTop)
  }

  currentType.value = 'current'
}

const getListData = async (postData: any) => {
  if (isLoading.value) return
  processedEvents.value = []
  isLoading.value = true
  try {
    const res: any = await getMarketingPlanListCanlendarAPI(postData)
    if (res?.bizCode === 1) {
      const result = res.data?.planGroups
      const holiday = res.data.holidayList
      holiday.forEach((items: any) => {
        items.holidaysDate = dayjs(items.holidaysDate).format('YYYY-MM-DD')
        items.html = `<p style=${items.type === 0 ? 'color:#67C23A;' : 'color:#F56C6C;'}>${items.type === 1 ? '班' : '休'}</p>`
      })
      holidayList.value = holiday
      result?.forEach((item: any) => {
        let startime: any = ''
        let endtime: any = ''
        let startDate = ''
        let endDate = ''
        let typeObj = { dot: 'gray', content: 'gray' }
        if (item.type === 1) {
          //单次执行
          //没有执行时间则按照创建时间在日历上展示
          if (item.oncePlan?.executeTime) {
            startDate = item.oncePlan.executeTime
            endDate = item.oncePlan.executeTime
            startime = dayjs(item.oncePlan.executeTime).format('YYYY-MM-DD')
            endtime = dayjs(item.oncePlan.executeTime).format('YYYY-MM-DD')
          } else {
            startDate = item.createTime
            endDate = '9999-12-31'
            startime = dayjs(item.createTime).format('YYYY-MM-DD')
            endtime = '9999-12-31'
          }
        } else if (item.type === 2) {
          //事件执行
          startDate = item.eventPlan.startTime
          endDate = item.eventPlan?.endTime ? item.eventPlan.endTime : '9999-12-31'
          startime = dayjs(item.eventPlan.startTime).format('YYYY-MM-DD')
          endtime = item.eventPlan?.endTime ? dayjs(item.eventPlan.endTime).format('YYYY-MM-DD') : '9999-12-31'
          typeObj = item.eventPlan.status === 1 ? { dot: 'green', content: 'green' } : { dot: 'red', content: 'red' }
          const diffday = dayjs(endtime).diff(startime, 'day')
          item.name = item.eventPlan?.endTime
            ? diffday > 1
              ? `${item.name}，${startime} ~ ${endtime}`
              : item.name
            : `${item.name}，自${item.eventPlan.startTime}开始`
        } else if (item.type === 3) {
          startDate = item.cyclePlan.startTime
          endDate = item.cyclePlan?.endTime ? item.cyclePlan.endTime : '9999-12-31'
          //周期执行  2禁用 1启用
          typeObj = item.cyclePlan.status === 1 ? { dot: 'green', content: 'green' } : { dot: 'red', content: 'red' }
          startime = dayjs(item.cyclePlan.startTime).format('YYYY-MM-DD')
          endtime = item.cyclePlan?.endTime ? dayjs(item.cyclePlan.endTime).format('YYYY-MM-DD') : '9999-12-31'
          item.name = `${item.name}（${periodicArr.value.find((items: any) => items.value === item.cyclePlan.sendCycle)?.label}）`
        }
        item.startDate = dayjs(startDate).format('YYYY-MM-DD')
        item.endDate = dayjs(endDate).format('YYYY-MM-DD')
        item.hstartTime = dayjs(startime).valueOf()
        item.hendTime = dayjs(endtime).valueOf()
        if (dayjs(startime).valueOf() > dayjs().valueOf()) {
          //未开始
          typeObj = { dot: 'empty', content: 'gray' }
        }
        if (dayjs(endtime).valueOf() < dayjs().valueOf()) {
          //已过期
          typeObj = { dot: 'gray', content: 'gray' }
        }
        item.typeObj = typeObj
      })
      processedEvents.value = result || []
      nextTick(() => {
        handleRefresh()
      })
    } else {
      currentType.value = 'current'
    }
  } catch (e) {
    currentType.value = 'current'
  }
  isLoading.value = false
}

const handleCanlendar = (postData: any) => {
  const preMonth = dayjs(postData.date).subtract(1, 'month')
  const preMonthFirstDay = dayjs(preMonth).startOf('month').startOf('week').format('YYYY-MM-DD 00:00:00')
  const nextMonth = dayjs(postData.date).add(1, 'month')
  const nextMonthFormate = dayjs(nextMonth).format('YYYY-MM')
  const nextMonthLastDay = dayjs(nextMonthFormate).endOf('month').endOf('week').format('YYYY-MM-DD 23:59:59')
  const nowMonthFirstDay = dayjs(postData.date).startOf('month').startOf('week').format('YYYY-MM-DD 00:00:00')
  calendarList.value = [
    { month: dayjs(preMonth).toDate(), key: preMonthFirstDay },
    { month: dayjs(postData.date).toDate(), key: nowMonthFirstDay },
    { month: dayjs(nextMonth).toDate(), key: nextMonthLastDay },
  ]
  postData.startTime = preMonthFirstDay
  postData.endTime = nextMonthLastDay
  getListData(postData)
}

// 两个时间比较是否在同一周
function isSameWeek(date1, date2) {
  // 使用 dayjs 对象创建两个时间
  const d1 = dayjs(date1)
  const d2 = dayjs(date2)

  // 获取两个时间的年份和周数
  const year1 = d1.year()
  const week1 = d1.week()
  const year2 = d2.year()
  const week2 = d2.week()

  // 如果年份和周数都相同，则在同一周
  return year1 === year2 && week1 === week2
}

const getDayEvents = (data: any, cellWidth: any) => {
  const blockWidth = cellWidth || 0

  // 在第一列展示名称
  // 获取当前日期是周几
  const dayOfWeek = dayjs(data.day).day()
  let showName = false
  if (props.data.week === 0 && dayOfWeek === 0) {
    showName = true
  } else if (props.data.week === 1 && dayOfWeek === 1) {
    showName = true
  }

  const getTitleWidth = (item: any, showName) => {
    // 标题最大展示格数
    const maxDisplayLength = blockWidth > 0 ? Math.ceil((item.name?.length * 12 + 21) / blockWidth) : 0

    // 开始日期和结束日期
    const startDate = showName ? data.day : item.startDate
    const endDate = item.endDate

    // 任务开始时间是周几
    let dayOfWeekStart = dayjs(startDate).day()

    // 任务结束时间是周几
    let dayOfWeekEnd = dayjs(endDate).day()

    // 文字最大显示宽度
    let realWidth = ''

    // 开始时间和结束时间是否在同一周
    if (isSameWeek(startDate, endDate)) {
      if (props.data.week === 0) {
        // 0123456
        // 此处无需处理
      } else if (props.data.week === 1) {
        // 1234560
        if (dayOfWeekStart === 0) dayOfWeekStart = 7
        if (dayOfWeekEnd === 0) dayOfWeekEnd = 7
      }
      let minDisplayLength = dayOfWeekEnd - dayOfWeekStart + 1
      if (minDisplayLength < maxDisplayLength) {
        realWidth = minDisplayLength * blockWidth - 21
      }
    } else {
      if (props.data.week === 0) {
        // 0123456
        dayOfWeekStart = dayOfWeekStart + 1
      } else if (props.data.week === 1) {
        // 1234560
        if (dayOfWeekStart === 0) dayOfWeekStart = 7
      }
      let minDisplayLength = 7 - dayOfWeekStart + 1
      if (minDisplayLength < maxDisplayLength) {
        realWidth = minDisplayLength * blockWidth - 21
      }
    }

    return realWidth ? `width: ${realWidth}px` : ''
  }

  const currentDayTimes = dayjs(data.day).valueOf()

  const result = processedEvents.value.map((item) => {
    return {
      ...item,
      extraConfig: {
        showName: data.day === item.startDate || showName,
        titleWidth: getTitleWidth(item, showName),
        showCell: currentDayTimes >= item.hstartTime && currentDayTimes <= item.hendTime,
      },
    }
  })

  return result
}

const handleMonthChange = useDebouncedRef((type: string) => {
  currentType.value = type
  let selectDate = ''
  if (type === 'prev') {
    selectDate = dayjs(calendarList.value[1].month).subtract(1, 'month').format('YYYY-MM-DD')
  } else {
    selectDate = dayjs(calendarList.value[1].month).add(1, 'month').format('YYYY-MM-DD')
  }
  emit('daychange', selectDate)
}, 1000)

const handleCellClick = (event) => {
  event.preventDefault()
}
</script>

<style scoped lang="scss">
.scrollall {
  height: calc(100vh - 275px);
}
.scrollall1 {
  height: calc(100vh - 225px);
}

.cell-container {
  min-height: 120px;
  .cell-rowdate {
    padding: 0 8px;
    margin-bottom: 8px;
    .cell-titdate {
      margin-left: 8px;
    }
    .cell-datetit-cur {
      width: 20px;
      height: 20px;
      border-radius: 10px;
      background: #738ba7;
      color: #fff;
      display: flex;
      font-size: 13px;
      align-items: center;
      justify-content: center;
    }
    &.cell-rowdate-gray {
      color: #999;
    }
  }
  .holidayclass {
    margin-left: auto;
  }
}

:deep(.el-calendar-table) {
  thead th:before {
    content: '周';
  }
  .el-calendar-day {
    height: auto;
    padding: 8px 0;
    font-size: 14px;
    &:hover {
      background-color: initial;
    }
  }
  td.is-selected {
    background-color: #fff;
  }
}
</style>

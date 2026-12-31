<template>
  <div class="eq-box">
    <div class="eq-head">
      <span>消息推送结果汇总</span>
      <div>
        <el-icon :class="{ 'is-loading': [1].includes(table.listLoadingIndex) }" @click="handleSearch(1)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('all')" v-show="download"> <Download /> </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <el-table :data="table.pageData" :height="maxHeight" ref="multipleTable" stripe border v-loading="[0, 1].includes(table.listLoadingIndex)">
        <el-table-column prop="msgType" label="消息类型" min-width="110"></el-table-column>
        <el-table-column label="推送成功" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 1)">{{ scope.row.success }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="推动失败/未推送" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 2)">{{ scope.row.failure }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="未获取发送结果" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 0)">{{ scope.row.missPush }}</el-link>
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="110">
          <template v-slot="scope">
            <el-button type="primary" text size="small" @click="handleLook(scope.row, -1)">查看详情</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box" v-for="(item, index) in planSendResultCountList" :key="index">
    <div class="eq-head">
      <span>{{ item.desc }}消息</span>
      <div>
        <el-icon :class="{ 'is-loading': [2].includes(table.listLoadingIndex) }" @click="handleSearch(2)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle(item.exportCode)" v-show="download">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <div class="eq-datas" :id="`qd_data_ms_${index}`" v-loading="[0, 2].includes(table.listLoadingIndex)"></div>
    </div>
  </div>

  <!-- 消息发送详情抽屉 -->
  <msg-send-detail-drawer ref="msgSendDetailDrawerRef" />
</template>
<script setup lang="ts">
import msgSendDetailDrawer from './msgSendDetailDrawer.vue'
import config from '@/utils/config'
import * as echarts from 'echarts/core'
import { LineChart, BarChart } from 'echarts/charts'
import { TitleComponent, TooltipComponent, GridComponent, DatasetComponent, TransformComponent, LegendComponent, DataZoomComponent } from 'echarts/components'
import { LabelLayout, UniversalTransition } from 'echarts/features'
import { CanvasRenderer } from 'echarts/renderers'
import router from '@/router'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const atype = ref(route.query.atype || '')

echarts.use([
  TitleComponent,
  TooltipComponent,
  GridComponent,
  DatasetComponent,
  TransformComponent,
  LineChart,
  LabelLayout,
  UniversalTransition,
  CanvasRenderer,
  LegendComponent,
  DataZoomComponent,
  BarChart,
])

export interface Props {
  maxHeight: number
  projectID: number | string
  mallID: number | string
  planID?: number | string
  planDetail: any
  searchQuery: any
  noticeID?: number | string
  download?: boolean
}
const props = withDefaults(defineProps<Props>(), {
  download: true,
})

// 消息发送详情抽屉REF
const msgSendDetailDrawerRef = ref<InstanceType<typeof msgSendDetailDrawer>>()

// 表格对象
const table = reactive({
  pageData: [],
  listLoadingIndex: -1,
  listLoading: false,
})
const planSendResultCountList = ref([])

let params: any = null
const emit = defineEmits<{
  exportHandle: any
}>()

const exportHandle = async (module: any) => {
  let res: any = await exportSendMsgs({ ...params, module })
  if (res?.bizCode === 1) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'success',
    }).then(() => {
      window.open($commonJS.getDownLoadUrl(), '_blank')
    })
  } else {
    ElMessage.error(res.msg || '下载失败，请稍后重试！')
  }
}
const handleSearch = async (index) => {
  if (table.listLoading) return
  table.listLoadingIndex = index
  table.listLoading = true
  const { dateRange, type, guid } = props.searchQuery
  const para: any = {
    mallID: props.mallID,
    type,
    startDate: dateRange[0],
    endDate: dateRange[1],
    guid,
  }
  let url = ''
  if (props.planID) {
    para.planID = props.planID
    url = 'getSendMessageSummary'
  }
  if (props.noticeID) {
    para.noticeID = props.noticeID
    url = 'getNoticeSendMessageSummary'
  }
  params = para
  try {
    const res: any = await getPushMessageList(para, url)
    table.pageData = res?.data?.resultList || []
    if (props.noticeID) {
      table.listLoading = false
      table.listLoadingIndex = -1
      return
    }
    planSendResultCountList.value = res?.data?.planSendResultCountList || []
    nextTick(() => {
      planSendResultCountList.value.forEach((f: any, i) => {
        initChartData(f.planSendResultCountDtoList, i)
      })
    })
  } catch (e) {}
  table.listLoading = false
  table.listLoadingIndex = -1
}

const chartOptions = {
  tooltip: {
    trigger: 'axis',
  },
  color: ['#409eff', '#faef85'],
  dataZoom: [
    {
      textStyle: {
        color: '#8392A5',
      },
      handleIcon:
        'path://M10.7,11.9v-1.3H9.3v1.3c-4.9,0.3-8.8,4.4-8.8,9.4c0,5,3.9,9.1,8.8,9.4v1.3h1.3v-1.3c4.9-0.3,8.8-4.4,8.8-9.4C19.5,16.3,15.6,12.2,10.7,11.9z M13.3,24.4H6.7V23h6.6V24.4z M13.3,19.6H6.7v-1.4h6.6V19.6z',
      dataBackground: {
        areaStyle: {
          color: '#8392A5',
        },
        lineStyle: {
          opacity: 0.8,
          color: '#8392A5',
        },
      },
      brushSelect: true,
      height: 10,
    },
    {
      type: 'inside',
    },
  ],
  yAxis: {
    type: 'value',
    axisTick: {
      length: 0,
    },
    axisLabel: {
      color: '#444',
    },
    axisLine: {
      show: true,
      lineStyle: {
        color: '#E9ECEF',
      },
    },
  },
}
const initChartData = (list: any, index: number) => {
  if (!list?.length) return
  const ele = document.getElementById(`qd_data_ms_${index}`)
  if (!ele) return
  const myChart = echarts.init(ele)
  myChart.setOption(
    Object.assign(chartOptions, {
      legend: {
        data: ['成功', '失败'],
      },
      xAxis: {
        type: 'category',
        data: list.map((m) => {
          let l = m.dim.split('')
          l.splice(4, 0, '-')
          l.splice(7, 0, '-')
          return l.join('')
        }),
        axisTick: {
          length: 0,
        },
        axisLabel: {
          color: '#444',
        },
        axisLine: {
          lineStyle: {
            color: '#E9ECEF',
          },
        },
      },
      series: ['成功', '失败'].map((m, i) => {
        return {
          type: 'line',
          name: m,
          data: i === 0 ? list.map((f) => f.successCount) : list.map((f) => f.failureCount),
        }
      }),
    })
  )
}
const handleLook = (item: any, type: number) => {
  if (props.planDetail.msgVersion === 1) {
    if (msgSendDetailDrawerRef.value) {
      const { dateRange } = props.searchQuery
      let eventLabel = '' // 事件标记
      let sendResultType = 0
      let businessNo: any = ''
      if (props.planDetail.planGroup.type === 2) {
        const { sendEvents } = props.planDetail.planGroup.aplan
        if (sendEvents?.length > 1) {
          if (sendEvents.includes('ConsumeBonus')) {
            eventLabel = 'ConsumeBonus_ims'
          } else {
            eventLabel = sendEvents[sendEvents.length - 1] + '_ims'
          }
        } else {
          eventLabel = sendEvents[0] + '_ims'
        }
      } else {
        eventLabel = 'IMS_active'
      }
      if (type == 1) {
        sendResultType = 4 //发送成功
      } else if (type == 2) {
        sendResultType = 3 //发送失败
      } else if (type == 0) {
        sendResultType = 5 //未获取发送结果
      }
      if (props.planID) {
        businessNo = props.planID
      }
      if (props.noticeID) {
        businessNo = props.noticeID
      }
      msgSendDetailDrawerRef.value.handleOpen({
        iframeUrl: `${config.local}/a/commpage/messagesenddetails?mallID=${props.mallID}&beginCompleteTime=${dateRange[0]} 00:00:00&endCompleteTime=${dateRange[1]} 23:59:59&businessNo=${businessNo}&eventLabal=${eventLabel}&sendChannelId=${item.channelId}&sendResultType=${sendResultType}&isims=true`,
      })
    }
  } else {
    let title = item.msgType
    let appText = ''
    switch (type) {
      case 1:
        appText = '推送成功'
        break
      case 2:
        appText = '推送失败/未推送'
        break
      case 0:
        appText = '未获取发送结果'
        break
    }
    title += appText + '明细'
    const { dateRange } = props.searchQuery
    const { categoryID, subCategoryID } = route.query
    const routeData = router.resolve({
      name: 'statisticsDetail',
      query: {
        projectID: props.projectID,
        planID: props.planID,
        categoryID,
        subCategoryID,
        atype: atype.value,
        mallID: props.mallID,
        resourceType: item.msgCode,
        resultType: type,
        startDate: dateRange[0],
        endDate: dateRange[1],
        ruleId: '',
        title,
        type: props.planDetail.planGroup.type,
      },
    })
    window.open(routeData.href, '_blank')
  }
}

// 监听父组建传递的查询条件变化重新查询表格
watch(
  () => props.searchQuery,
  (val) => {
    if (Object.keys(val).length) {
      handleSearch(0)
    }
  },
  {
    immediate: true,
  }
)
// 监听父组建传递的商场ID变化重新查询表格
watch(
  () => props.mallID,
  () => {
    handleSearch(0)
  }
)

onMounted(() => {})
</script>

<style lang="scss" scoped></style>

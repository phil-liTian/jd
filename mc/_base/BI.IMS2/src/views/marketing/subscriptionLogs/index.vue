<template>
  <el-container>
    <el-main>
      <el-form label-width="auto" size="large">
        <el-row :gutter="20">
          <el-col :span="7">
            <el-form-item label="关键字">
              <el-input v-model="searchForm.phone" placeholder="请输入" style="width: 320px"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="7">
            <el-form-item label="事件类型">
              <el-select v-model="searchForm.eventCode" filterable clearable placeholder="请选择" style="width: 320px">
                <el-option v-for="item in optionsEvent" :key="item.code" :label="item.name" :value="item.code" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item label="时间范围">
              <div style="width: 380px">
                <el-date-picker
                  v-model="timeRangeValue"
                  type="datetimerange"
                  range-separator="~"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  unlink-panels
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  :disabled-date="disabledDate"
                  :default-time="defaultTime"
                  :default-value="defaultValue"
                  @calendar-change="handleChange"
                  :clearable="false"
                  :editable="false"
                  style="width: 100%"
                />
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" ">
          <el-button type="primary" plain round size="default" @click="handleSearch">查询</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="tableData.data" v-loading="tableData.isLoading" stripe border style="width: 100%">
        <el-table-column prop="eventCode" label="事件类型" width="180">
          <template #default="scope">
            {{ getEventName(scope.row.eventCode) }}
          </template>
        </el-table-column>
        <el-table-column prop="eventTime" label="订阅时间" width="180" />
        <el-table-column prop="eventData" label="事件订阅字段(部分)">
          <template #default="scope">
            <div class="ellipsis-3">{{ scope.row.eventData }}</div>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template v-slot="scope">
            {{ scope.row.name }}<el-button type="primary" link @click="showRowDetail(scope.row.eventData)">查看详情</el-button>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>

  <el-dialog title="详情" v-model="showModel" style="max-width: 90%">
    <div style="max-height: 70vh; overflow-y: auto">
      <highlightjs language="json" :autodetect="false" :code="rowEventDetailData" />
    </div>
  </el-dialog>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'

const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)])
const defaultValue = ref<any>([dayjs().format('YYYY-MM-DD 00:00:00'), dayjs().format('YYYY-MM-DD 23:59:59')])
const pickerMinDate = ref([])

const searchForm = reactive({
  eventCode: '',
  phone: '',
  beginTime: defaultValue.value[0],
  endTime: defaultValue.value[1],
})

const timeRangeValue: any = computed({
  get() {
    if (searchForm?.beginTime && searchForm?.endTime) {
      return [searchForm.beginTime, searchForm.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      searchForm.beginTime = value[0]
      searchForm.endTime = value[1]
    } else {
      searchForm.beginTime = ''
      searchForm.endTime = ''
    }
  },
})

const optionsEvent = ref<any>()

const tableData = reactive<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  isLoading: false,
})

const showModel = ref(false)
const rowEventDetailData = ref('')

const handleSearch = () => {
  getList()
}

const showRowDetail = (data: any) => {
  rowEventDetailData.value = JSON.stringify(JSON.parse(data), null, 2)
  showModel.value = true
}

const getEventData = async () => {
  const res: any = await getMarketingEventData()
  if (res.bizCode === 1 && res.data) {
    const result = res.data.marketingEvents || []
    result.push({ code: 'ConsumeRefund', name: '会员消费退款' })
    searchForm.eventCode = result[0]?.code || ''
    optionsEvent.value = result
  }
  getList()
}

const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getgetMarketingEventLogListAPI({ pageIndex: tableData.pageIndex, pageSize: tableData.pageSize, ...searchForm })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const disabledDataDefault = (time) => {
  // 禁用前3个月以及今日以后的数据
  if (timeRangeValue.value && timeRangeValue.value[0]) {
    // 获取选择的开始日期
    const startDate = timeRangeValue.value[0].replace(/-/g, '/')
    // 允许的最大日期（开始日期后3个月）
    const maxDate = new Date(startDate)
    const nowDate = new Date()
    maxDate.setMonth(maxDate.getMonth() + 3)
    // 允许的最小日期（开始日期前3个月）
    const minDate = new Date(startDate)
    minDate.setMonth(minDate.getMonth() - 3)
    // 禁用超出开始日期一个月范围的日期
    return time.getTime() > nowDate.getTime() || time.getTime() > maxDate.getTime() || time.getTime() < minDate.getTime()
  }
  // 如果没有选择开始日期，则不禁用任何日期
  return false
}

const disabledDate = (time: any) => {
  if (pickerMinDate.value.length) {
    if (pickerMinDate.value.length === 2) {
      pickerMinDate.value = []
      return disabledDataDefault(time)
    }
    // 禁用当日之前和当日之后的数据,只能查询当日
    let maxTime = new Date(pickerMinDate.value[0]).getTime() + 1000 * 60 * 60 * 24 - 1
    let minTime = new Date(pickerMinDate.value[0]).getTime() - 1000 * 60 * 60 * 24 + 1
    return time.getTime() > maxTime || time.getTime() < minTime
  } else {
    return disabledDataDefault(time)
  }
}

const handleChange = (e) => {
  if (e[1] !== null) {
    pickerMinDate.value = e
  } else {
    pickerMinDate.value = [e[0]]
  }
}

const getEventName = (code) => {
  return optionsEvent.value.find((item) => item.code === code)?.name || code
}

onMounted(() => {
  getEventData()
})
</script>
<style lang="scss" scoped>
.ellipsis-3 {
  display: -webkit-box;
  overflow: hidden;
  text-overflow: ellipsis;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  word-break: break-all;
}
</style>

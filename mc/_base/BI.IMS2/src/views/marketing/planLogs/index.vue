<template>
  <el-container>
    <el-main>
      <el-form label-width="auto" size="large">
        <template v-if="type === '2'">
          <el-row :gutter="20">
            <el-col :span="8">
              <el-form-item label="营销计划ID">
                <el-input v-model="searchForm.planID" placeholder="请输入" style="width: 320px"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户ID">
                <el-input v-model="searchForm.userID" placeholder="请输入" style="width: 320px"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="营销节点">
                <el-select v-model="searchForm.guid" placeholder="请选择" style="width: 320px">
                  <el-option v-for="item in guidList" :key="item.label" :label="item.label" :value="item.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="手机号码">
                <el-input v-model="searchForm.phone" placeholder="请输入" style="width: 320px"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="事件发生时间">
                <div style="width: 320px">
                  <el-date-picker
                    v-model="searchTime"
                    type="daterange"
                    range-separator="~"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    unlink-panels
                    format="YYYY-MM-DD"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-value="defaultValue"
                    :default-time="defaultTime"
                    :clearable="false"
                    :editable="false"
                    style="width: 100%"
                  />
                </div>
              </el-form-item>
            </el-col>
          </el-row>
        </template>
        <template v-else>
          <el-row :gutter="20">
            <el-col :span="8">
              <el-form-item label="事件发生时间">
                <div style="width: 320px">
                  <el-date-picker
                    v-model="searchTime"
                    type="daterange"
                    range-separator="~"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    unlink-panels
                    format="YYYY-MM-DD"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-value="defaultValue"
                    :default-time="defaultTime"
                    :clearable="false"
                    style="width: 100%"
                  />
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="营销节点">
                <el-select v-model="searchForm.guid" placeholder="请选择" style="width: 320px">
                  <el-option v-for="item in guidList" :key="item.label" :label="item.label" :value="item.value" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
        </template>
        <el-form-item label=" ">
          <el-button type="primary" round plain size="default" @click="checkHandler(searchFormRef)">查询</el-button>
        </el-form-item>
        <el-form-item v-if="type === '2'">
          <el-button v-if="checkPermission(21)" type="primary" style="margin-left: auto" link @click="gotoPage">查看事件订阅日志</el-button>
        </el-form-item>
      </el-form>
      <el-table :span-method="arraySpanMethod" v-loading="tableData.isLoading" :data="tableData.data" stripe border style="width: 100%">
        <el-table-column prop="eventSerialNo" label="事件ID" width="320" />
        <el-table-column prop="userID" label="用户ID" v-if="type === '2'" width="120" />
        <el-table-column prop="guid" label="节点ID" width="90" />
        <el-table-column prop="guname" label="节点名称" width="140" />
        <el-table-column prop="checkPoint" label="节点日志" min-width="400">
          <template v-slot="scope">
            <el-text link :type="scope.row.highlightLog ? 'danger' : 'default'">{{ scope.row.checkPoint }}</el-text>
            <el-button type="primary" link @click="handleDetails(scope.row.details)" v-if="scope.row.detailDicCount > 0">(详情)</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="checkTime" label="节点时间" width="180"> </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>

  <el-dialog v-model="dialogObj.show" title="详情" style="max-width: 90%">
    <div style="max-height: 600px; overflow-y: auto">
      <highlightjs language="json" :autodetect="false" :code="dialogObj.content" />
    </div>
  </el-dialog>
</template>
<script lang="ts" setup>
import { emitter } from '@/utils/eventBus'
import dayjs from 'dayjs'
import type { TableColumnCtx } from 'element-plus'
const route = useRoute()
const router = useRouter()
const dialogObj = reactive<any>({
  show: false,
  content: [],
})
const type = ref(String(route.query.type || ''))
const uid = ref(route.query.uid || '')
const planID = ref(Number(route.query.planID) || 0)
const projectID = ref(Number(route.query.projectID) || 0)
const atype = ref(route.query.atype)
const readHistory = ref(route.query.readHistory || false)
const queryData = atype.value ? { atype: atype.value } : {}
const searchFormRef = ref<FormInstance>()

const defaultValue = reactive([
  dayjs()
    .subtract(type.value === '2' ? 6 : 2, 'day')
    .format('YYYY-MM-DD 00:00:00'),
  dayjs().format('YYYY-MM-DD 23:59:59'),
])
const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)])

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
  isLoading: false,
})
const guidList = ref<any>([{ label: '全部节点', value: '-1' }])
const searchForm = reactive<any>({
  planID: planID.value,
  userID: uid.value || '',
  guid: '-1',
  phone: '',
  beginTime: defaultValue[0],
  endTime: defaultValue[1],
  projectID: projectID.value,
})

const searchTime = computed({
  get() {
    if (searchForm.beginTime && searchForm.endTime) {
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
const eventObj = reactive<any>({
  '1': {
    name: '营销日志',
  }, //单次执行日志
  '2': { name: '事件触发日志' }, //事件日志
  '3': {
    name: '营销日志',
  }, //周期日志
})

const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    let res: any = null
    if (type.value === '2') {
      let params: any = {}
      // 是否查询历史日志，通过url传入
      if (readHistory.value) {
        params.readHistory = true
      }
      res = await getSeeMarketLogListAPI({
        ...searchForm,
        ...params,
        pageIndex: tableData.pageIndex,
        pageSize: tableData.pageSize,
      })
    } else {
      res = await getMarketingLogsList({
        ...searchForm,
        pageIndex: tableData.pageIndex,
        pageSize: tableData.pageSize,
      })
    }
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

const gotoPage = () => {
  const { categoryID, subCategoryID } = route.query
  const routeData = router.resolve({
    name: 'subscriptionLogs',
    query: {
      projectID: projectID.value,
      categoryID,
      subCategoryID,
      ...queryData,
    },
  })
  window.open(routeData.href, '_blank')
}

const changeMetaName = () => {
  emitter.emit('changeMetaName', {
    name: eventObj[type.value]?.name || '',
  })
}

onMounted(() => {
  if (type.value !== '2') {
    getList()
  }
  getSelectData()
  changeMetaName()
})

const checkHandler = () => {
  if (type.value === '2' && !(searchForm.userID || searchForm.phone)) {
    ElMessageBox.alert('请输入用户ID或手机号码！', '提示', {
      confirmButtonText: '好的',
    })
    return
  }
  getList()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}
const handleDetails = (itemData: any) => {
  dialogObj.content = itemData ? JSON.stringify(itemData, null, 2) : ''
  dialogObj.show = true
}
const getSelectData = async () => {
  const res: any = await getMarketingPlanGroupgetPlanBriefInfoList({
    planID: planID.value,
    projectID: projectID.value,
  })
  if (res.bizCode === 1) {
    let result = res.data.guMap
    result = result.map((obj: any) => {
      let key = Object.keys(obj)[0]
      let value = `${obj[key]}`
      return { value: key, label: value }
    })
    result.unshift({ label: '全部节点', value: '-1' })
    guidList.value = result
  }
}
interface SpanMethodProps {
  row: any
  column: TableColumnCtx<any>
  rowIndex: number
  columnIndex: number
}
const arraySpanMethod = ({ row, column, rowIndex, columnIndex }: SpanMethodProps) => {
  if (columnIndex === 0) {
    if (rowIndex === 0 || row.eventSerialNo !== tableData.data[rowIndex - 1]?.eventSerialNo) {
      let rowSpan = 1
      for (let i = rowIndex + 1; i < tableData.data.length; i++) {
        if (tableData.data[i]?.eventSerialNo === row.eventSerialNo) {
          rowSpan++
        } else {
          break
        }
      }
      return [rowSpan, 1]
    } else {
      return [0, 0]
    }
  }
}
</script>
<style lang="scss"></style>

<template>
  <el-container>
    <el-main>
      <el-form ref="searchFormRef" size="large" :model="searchForm" inline label-width="auto">
        <el-form-item label="计划ID" v-if="planID === ''">
          <el-input v-model="searchForm.planID" clearable style="width: 320px" placeholder="请输入计划ID"></el-input>
        </el-form-item>
        <el-form-item label="操作时间">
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
        <el-form-item>
          <el-button plain round type="primary" size="default" @click="handleSearch">查询</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="tableData.data" v-loading="tableData.isLoading" stripe border style="width: 100%">
        <el-table-column label="操作人" prop="createUser" width="150" />
        <el-table-column label="操作时间" prop="createTime" width="180" />
        <el-table-column label="计划ID" prop="planID" width="100" />
        <el-table-column label="计划名称" prop="planName" width="300" />
        <el-table-column label="操作内容" prop="opInfo" min-width="320">
          <template v-slot="scope">
            <el-row>
              {{ scope.row.opInfo }}
              <el-button type="primary" link @click="goDetail(scope.row)">【详情】</el-button>
            </el-row>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import { type FormInstance, type FormRules } from 'element-plus'
const route = useRoute()
const router = useRouter()

const searchFormRef = ref<FormInstance>()
const projectID = ref(route.query.projectID)
const planID = ref(route.query.planID || '')
const atype = ref(route.query.atype)
const queryData = atype.value ? { atype: atype.value } : {}

const defaultValue = reactive([dayjs().subtract(6, 'day').format('YYYY-MM-DD 00:00:00'), dayjs().format('YYYY-MM-DD 23:59:59')])
const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)])

const searchForm = reactive<any>({
  projectID: projectID.value,
  planID: planID.value,
  planName: '',
  beginTime: defaultValue[0],
  endTime: defaultValue[1],
})

const tableData = reactive<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  isLoading: false,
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

const handleSearch = () => {
  getList()
}

const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await getOperationLogsListAPI({ pageIndex: tableData.pageIndex, pageSize: tableData.pageSize, ...searchForm })
    if (res.bizCode === 1) {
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

const goDetail = async (row: any) => {
  const routeData = router.resolve({
    name: 'planEdit',
    query: {
      logID: row.id,
      projectID: projectID.value,
      updateGuids: row.updateGuids?.length ? JSON.stringify(row.updateGuids) : [],
      updateRemark: row.updateRemark1?.length ? JSON.stringify(row.updateRemark1) : [],
      ...queryData,
    },
  })
  window.open(routeData.href, '_blank')
}

onMounted(() => {
  getList()
})
</script>
<style lang="scss" scoped></style>

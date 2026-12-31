<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ pageTitle }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="110px" size="large">
          <el-row>
            <el-col :span="7">
              <el-form-item label="创建时间：" prop="createTime">
                <el-date-picker
                  v-model="createTimeRange"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                  @change="onDateRangeChange"
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="处理状态：" prop="status">
                <el-select v-model="searchForm.status" placeholder="全部" clearable size="large">
                  <el-option label="全部" :value="0" />
                  <el-option label="未开始" :value="1" />
                  <el-option label="排队中" :value="2" />
                  <el-option label="处理中" :value="3" />
                  <el-option label="处理完成" :value="4" />
                  <el-option label="处理失败" :value="5" />
                  <el-option label="已取消" :value="6" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="5" class="mg-btns">
              <el-button size="default" type="primary" @click="handleSearch">查询</el-button>
              <el-button size="default" plain @click="handleReset">重置</el-button>
            </el-col>
          </el-row>
        </el-form>
      </div>

      <div class="mg-toolbar">
        <el-button type="success" plain :icon="Download" @click="handleExport">导出</el-button>
      </div>

      <el-table :data="tableData.data" stripe>
        <el-table-column label="创建时间" prop="createTime" width="170" />
        <el-table-column label="操作类型" width="100">
          <template #default="{ row }">
            <el-tag :type="operateTypeTagType(row.operateType)" effect="light">{{ row.operateTypeDesc }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="文件名称" prop="fileName" min-width="180" show-overflow-tooltip />
        <el-table-column label="处理状态" width="110">
          <template #default="{ row }">
            <el-tag :type="statusTagType(row.status)" effect="light">{{ row.statusDesc }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="已执行/总条数" width="130">
          <template #default="{ row }">
            {{ row.executedCount || 0 }} / {{ row.totalCount || 0 }}
          </template>
        </el-table-column>
        <el-table-column label="异常说明" prop="errorMsg" min-width="200" show-overflow-tooltip />
        <el-table-column label="异常数据文件" width="160">
          <template #default="{ row }">
            <el-button v-if="row.failFileUrl" link type="primary" @click="downloadFailFile(row)">下载</el-button>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column label="创建人" prop="creator" width="120" />
        <el-table-column label="最后操作人" prop="updator" width="120" />
        <el-table-column label="最后更新时间" prop="updateTime" width="170" />
      </el-table>

      <div class="mg-pagination-box">
        <el-pagination
          v-model:current-page="searchForm.pageIndex"
          v-model:page-size="searchForm.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 30, 50]"
          layout="total, sizes, prev, pager, next, jumper"
          background
          @size-change="getList"
          @current-change="getList"
        />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { Download } from '@element-plus/icons-vue'
import {
  enterpriseBatchImportRecordList,
  enterpriseBatchImportRecordExportUrl,
} from '@/api/enterprise'

const route = useRoute()
const router = useRouter()
import store from '@/stores'

const title = ref(route.meta.title)
const mallId = computed(() => Number(route.query.mallID || store.getters.mallId || 0))
const groupId = computed(() => Number(route.query.mgroupID || 0))
const bizType = computed(() => Number(route.query.bizType || 1))
const enterpriseId = computed(() => Number(route.query.enterpriseId || 0))
const pageTitle = computed(() => bizType.value === 2 ? '员工批量导入记录' : title.value)

const defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]
const createTimeRange = ref<string[]>([])

const searchForm = reactive({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  groupId: groupId.value,
  bizType: bizType.value,
  enterpriseId: enterpriseId.value,
  operateType: 0,
  status: 0,
  createStartTime: '',
  createEndTime: '',
})

const tableData = reactive<any>({ data: [], total: 0 })

const getList = async () => {
  searchForm.mallId = mallId.value
  searchForm.groupId = groupId.value
  searchForm.bizType = bizType.value
  searchForm.enterpriseId = enterpriseId.value
  const { d } = await enterpriseBatchImportRecordList(searchForm)
  tableData.data = d?.data?.data || []
  tableData.total = d?.data?.totalCount || 0
}

const onDateRangeChange = (val: string[] | null) => {
  searchForm.createStartTime = val && val[0] ? val[0] : ''
  searchForm.createEndTime = val && val[1] ? val[1] : ''
}

const handleSearch = () => {
  searchForm.pageIndex = 1
  getList()
}

const handleReset = () => {
  searchForm.operateType = 0
  searchForm.status = 0
  searchForm.createStartTime = ''
  searchForm.createEndTime = ''
  createTimeRange.value = []
  handleSearch()
}

const handleExport = () => {
  window.location.href = enterpriseBatchImportRecordExportUrl({ ...searchForm, usePage: false })
}

const downloadFailFile = (row: any) => {
  if (!row.failFileUrl) return
  // 页面为 HTTPS 时，HTTP 链接会被浏览器拦截（混合内容下载），统一升级为 HTTPS
  window.open(row.failFileUrl.replace(/^http:\/\//i, 'https://'))
}

const operateTypeTagType = (v: any) => (v === 1 ? 'success' : v === 2 ? 'warning' : 'info')
const statusTagType = (v: any) => {
  if (v === 4) return 'success'
  if (v === 5) return 'danger'
  if (v === 6) return 'info'
  if (v === 3) return 'warning'
  return ''
}

// 处理中/排队中的记录存在时，轮询刷新
let pollTimer: any = null
const startPolling = () => {
  stopPolling()
  pollTimer = setInterval(() => {
    const hasPending = (tableData.data || []).some(
      (r: any) => r.status === 2 || r.status === 3
    )
    if (hasPending) {
      getList()
    } else {
      stopPolling()
    }
  }, 10000)
}
const stopPolling = () => {
  if (pollTimer) {
    clearInterval(pollTimer)
    pollTimer = null
  }
}

onMounted(() => {
  getList()
  startPolling()
})

onUnmounted(() => {
  stopPolling()
})
</script>

<style scoped lang="scss">
.mg-box { padding: 16px; }
.mg-tit-bar { font-size: 18px; font-weight: 600; margin-bottom: 12px; }
.mg-search-box { margin-bottom: 12px; }
.mg-btns { display: flex; gap: 8px; align-items: flex-start; padding-top: 4px; padding-left: 16px; }
.mg-toolbar { margin-bottom: 12px; display: flex; gap: 8px; }
.mg-pagination-box { margin-top: 16px; display: flex; justify-content: flex-end; }
:deep(.el-tag) { font-weight: 500; }
</style>

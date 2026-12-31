<route lang="json">
{
  "name": "levelChangeList",
  "meta": {
    "auth": true,
    "title": "层级变更记录"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>层级变更记录</h2>
      <accountTree @change-account="changeAccount" />
    </div>
    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" label-width="110px">
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="账户ID">
              <el-input v-model="searchForm.tierAccountTid" placeholder="请输入账户ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户OwnerID">
              <el-input v-model="searchForm.accountOwnerId" placeholder="请输入账户OwnerID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户Ownertid">
              <el-input v-model="searchForm.accountOwnerTid" placeholder="请输入账户Ownertid" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更前等级">
              <el-select v-model="searchForm.oldTlcCardLevel" placeholder="请选择变更前等级" clearable style="width: 100%">
                <el-option
                  v-for="item in levelOptions"
                  :key="item.tlcId"
                  :label="item.tlcTitle"
                  :value="item.tlcCardLevel"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更后等级">
              <el-select v-model="searchForm.newTlcCardLevel" placeholder="请选择变更后等级" clearable style="width: 100%">
                <el-option
                  v-for="item in levelOptions"
                  :key="item.tlcId"
                  :label="item.tlcTitle"
                  :value="item.tlcCardLevel"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更类型">
              <el-select v-model="searchForm.changeType" placeholder="请选择变更类型" clearable style="width: 100%">
                <el-option label="全部" value="" />
                <el-option label="自动升降级/保级" value="AUTO" />
                <el-option label="手动调整" value="MANUAL" />
                <el-option label="开卡" value="INIT" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="升降级类型">
              <el-select v-model="searchForm.tlcChangeType" placeholder="请选择升降级类型" clearable style="width: 100%">
                <el-option label="全部" value="" />
                <el-option label="升级" value="UPGRADE" />
                <el-option label="降级" value="DOWNGRADE" />
                <el-option label="保级" value="KEEP" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更时间">
              <el-date-picker
                v-model="searchForm.dateRange"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期时间"
                end-placeholder="结束日期时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="24" style="text-align: right">
            <el-form-item>
              <el-button type="primary" @click="handleSearch" icon="Search">查询</el-button>
              <el-button @click="handleReset" icon="Refresh">重置</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>

    <!-- 数据列表 -->
    <div class="table-container">
      <div class="table-header">
        <span class="table-title">等级变更明细</span>
        <div class="table-actions">
          <el-button :loading="exportLoading" @click="handleExport" v-if="checkPermission('API_tier_account_tlc_history_page')" >导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <el-table-column label="账户ID" prop="tierAccountTid" min-width="280" />
        <el-table-column label="账户OwnerID" prop="accountOwnerId" min-width="130" />
        <el-table-column label="账户Ownertid" prop="accountOwnerTid" min-width="280" />
        <el-table-column label="变更前等级" prop="oldTlcTitle" min-width="110">
          <template #default="{ row }">
            <el-tag type="primary" size="small">{{ row.oldTlcTitle || '-' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="变更后等级" prop="newTlcTitle" min-width="160">
          <template #default="{ row }">
            <el-tag type="primary" size="small">{{ row.newTlcTitle || '-' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="变更类型" prop="changeType" min-width="130">
          <template #default="{ row }">
            <el-tag :type="getChangeTypeTag(row.changeType)" size="small">
              {{ getChangeTypeLabel(row.changeType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="升降级类型" prop="tlcChangeType" min-width="110">
          <template #default="{ row }">
            <el-tag :type="getTlcChangeTypeTag(row.tlcChangeType)" size="small">
              {{ getTlcChangeTypeLabel(row.tlcChangeType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="变更备注" prop="changeReason" min-width="180" show-overflow-tooltip />
        <el-table-column label="操作人" prop="operatorName" min-width="120" />
        <el-table-column label="变更时间" prop="changeTime" min-width="170" />
      </el-table>

      <!-- 分页 -->
      <div class="pagination-wrap">
        <el-pagination
          v-model:current-page="tableData.pageNum"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchList"
          @current-change="fetchList"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import accountTree from '../level/components/accountTree.vue'
import { postTierLevelList, postTierAccountTlcHistoryPage } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

const route = useRoute()
const loading = ref(false)

const searchForm = reactive({
  tierAccountId: null as number | null,
  tierAccountTid: '',
  accountOwnerId: null as number | null,
  accountOwnerTid: '',
  oldTlcCardLevel: null as number | null,
  newTlcCardLevel: null as number | null,
  changeType: '',
  tlcChangeType: '',
  dateRange: [] as string[]
})

const tableData = reactive<{
  pageNum: number
  pageSize: number
  total: number
  data: any[]
}>({
  pageNum: 1,
  pageSize: 20,
  total: 0,
  data: []
})

const accountProgId = ref<number | null>(null)
const accountTierSettingId = ref<number | null>(null)
// 标记是否已从 query 初始化过筛选参数（仅首次生效）
const queryInitialized = ref(false)

const fetchList = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) return
  loading.value = true
  try {
    const res: any = await postTierAccountTlcHistoryPage({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      tierAccountId: searchForm.tierAccountId || null,
      tierAccountTid: searchForm.tierAccountTid || null,
      accountOwnerId: searchForm.accountOwnerId || null,
      accountOwnerTid: searchForm.accountOwnerTid || null,
      oldTlcCardLevel: searchForm.oldTlcCardLevel || null,
      newTlcCardLevel: searchForm.newTlcCardLevel || null,
      changeType: searchForm.changeType || null,
      tlcChangeType: searchForm.tlcChangeType || null,
      changeTimeStart: searchForm.dateRange?.[0] || null,
      changeTimeEnd: searchForm.dateRange?.[1] || null,
      pageNum: tableData.pageNum,
      pageSize: tableData.pageSize
    })
    const bizData = res?.d
    if (bizData?.bizCode === 1) {
      tableData.data = bizData.data?.records || []
      tableData.total = bizData.data?.total || 0
    } else {
      tableData.data = []
      tableData.total = 0
    }
  } catch (error) {
    console.error('获取等级变更明细失败:', error)
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  tableData.pageNum = 1
  fetchList()
}

const handleReset = () => {
  searchForm.tierAccountId = null
  searchForm.tierAccountTid = ''
  searchForm.accountOwnerId = ''
  searchForm.accountOwnerTid = ''
  searchForm.oldTlcCardLevel = null
  searchForm.newTlcCardLevel = null
  searchForm.changeType = ''
  searchForm.tlcChangeType = ''
  searchForm.dateRange = []
  tableData.pageNum = 1
  fetchList()
}

const exportLoading = ref(false)

const handleExport = () => {
  if (!accountProgId.value || !accountTierSettingId.value) {
    ElMessage.warning('请先选择层级体系')
    return
  }
  // 导出复用查询参数，用 window.open 发起 GET 直接下载文件流
  const params: Record<string, any> = {
    progId: accountProgId.value,
    tierSettingId: accountTierSettingId.value,
    tierAccountId: searchForm.tierAccountId || null,
    tierAccountTid: searchForm.tierAccountTid || null,
    accountOwnerId: searchForm.accountOwnerId || null,
    accountOwnerTid: searchForm.accountOwnerTid || null,
    oldTlcCardLevel: searchForm.oldTlcCardLevel || null,
    newTlcCardLevel: searchForm.newTlcCardLevel || null,
    changeType: searchForm.changeType || null,
    tlcChangeType: searchForm.tlcChangeType || null,
    changeTimeStart: searchForm.dateRange?.[0] || null,
    changeTimeEnd: searchForm.dateRange?.[1] || null
  }
  const query = Object.entries(params)
    .filter(([, v]) => v !== null && v !== '' && v !== undefined)
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v as string | number)}`)
    .join('&')
  exportLoading.value = true
  window.open(`/api/clyops/mp/flow/trigger/API_tier_account_tlc_history_page?output=excel${query ? `&${query}` : ''}`, '_blank')
  // window.open 为非阻塞行为，无下载完成回调，短延时分摊 loading 态
  setTimeout(() => {
    exportLoading.value = false
  }, 1500)
}

const getChangeTypeTag = (type: string): 'primary' | 'success' | 'warning' | 'danger' | 'info' => {
  const map: Record<string, 'primary' | 'success' | 'warning' | 'danger' | 'info'> = {
    AUTO: 'success',
    MANUAL: 'primary',
    INIT: 'warning'
  }
  return map[type] || 'info'
}

const getChangeTypeLabel = (type: string): string => {
  const map: Record<string, string> = {
    AUTO: '自动升降级/保级',
    MANUAL: '手动调整',
    INIT: '开卡'
  }
  return map[type] || type
}

const getTlcChangeTypeTag = (type: string): 'primary' | 'success' | 'warning' | 'danger' | 'info' => {
  const map: Record<string, 'primary' | 'success' | 'warning' | 'danger' | 'info'> = {
    UPGRADE: 'success',
    DOWNGRADE: 'warning',
    KEEP: 'info',
    INIT: 'warning'
  }
  return map[type] || 'info'
}

const getTlcChangeTypeLabel = (type: string): string => {
  const map: Record<string, string> = {
    UPGRADE: '升级',
    DOWNGRADE: '降级',
    KEEP: '保级',
    INIT: '开卡'
  }
  return map[type] || type
}

// 等级下拉列表
const levelOptions = ref<{ tlcId: number; tlcCardLevel: number; tlcTitle: string }[]>([])

const fetchLevelOptions = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) return
  try {
    const res: any = await postTierLevelList({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      forEdit: true
    })
    if (res && res.bizCode === 1) {
      levelOptions.value = res.data?.tierLevelConfigList || []
    }
  } catch (error) {
    console.error('获取等级列表失败:', error)
  }
}

const changeAccount = (item: any) => {
  accountProgId.value = item?.progId ?? null
  accountTierSettingId.value = item?.id ?? null
  searchForm.oldTlcCardLevel = null
  searchForm.newTlcCardLevel = null
  levelOptions.value = []
  tableData.pageNum = 1

  // 首次初始化时，将 query 参数回填到筛选表单并自动查询
  if (!queryInitialized.value) {
    queryInitialized.value = true
    const q = route.query
    if (q.tierAccountTid) searchForm.tierAccountTid = String(q.tierAccountTid)
  }

  fetchLevelOptions()
  fetchList()
}

onMounted(() => {
  if (route.query.tierAccountId) {
    searchForm.tierAccountId = Number(route.query.tierAccountId)
  }
})
</script>

<style scoped>
.page-main {
  min-height: 100%;
  padding-bottom: 24px;
}
.page-header {
  display: flex;
  align-items: center;
}

.filter-bar {
  background: #fff;
  padding: 16px 20px 0;
  border-radius: 10px;
  margin-bottom: 16px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-container {
  background: #fff;
  border-radius: 10px;
  padding: 16px 20px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}

.table-title {
  font-size: 15px;
  font-weight: 600;
  color: #303133;
}

.table-actions {
  display: flex;
  gap: 8px;
}

.pagination-wrap {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}
</style>
<route lang="json">
{
  "name": "accountCustomList",
  "meta": {
    "auth": true,
    "title": "值账户列表"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>值账户列表</h2>
      <accountTree @change-account="changeAccount" />
    </div>

    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" label-width="130px">
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="账户ID">
              <el-input v-model="searchForm.accountTid" placeholder="请输入账户ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户OwnerID">
              <el-input v-model="searchForm.accountOwnerId" placeholder="请输入账户OwnerID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户OwnerTid">
              <el-input v-model="searchForm.accountOwnerTid" placeholder="请输入账户OwnerTid" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="当前总账户值">
              <div class="range-input">
                <el-input-number v-model="searchForm.totalValueMin" placeholder="最小值" :controls="false" style="width: calc(50% - 12px)" />
                <span class="range-separator">~</span>
                <el-input-number v-model="searchForm.totalValueMax" placeholder="最大值" :controls="false" style="width: calc(50% - 12px)" />
              </div>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="当前总可用账户值">
              <div class="range-input">
                <el-input-number v-model="searchForm.availableValueMin" placeholder="最小值" :controls="false" style="width: calc(50% - 12px)" />
                <span class="range-separator">~</span>
                <el-input-number v-model="searchForm.availableValueMax" placeholder="最大值" :controls="false" style="width: calc(50% - 12px)" />
              </div>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账号状态">
              <el-select v-model="searchForm.accountStatus" placeholder="请选择账号状态" clearable style="width: 100%">
                <el-option label="正常" value="ENABLED" />
                <el-option label="已冻结" value="FROZEN" />
                <el-option label="未激活" value="UNACTIVATED" />
                <el-option label="已注销" value="CANCELLED" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="searchForm.createTimeRange"
                type="datetimerange"
                range-separator="~"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="最后更新时间">
              <el-date-picker
                v-model="searchForm.updateTimeRange"
                type="datetimerange"
                range-separator="~"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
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

    <!-- 账户列表 -->
    <div class="table-container">
      <div class="table-header">
        <span class="table-title">账户列表</span>
        <div class="table-actions">
          <el-button v-if="canManualAdjust && checkPermission('API_va_account_manual_adjust')" type="primary" @click="handleManualAdjust">手动调整</el-button>
          <el-button :loading="exportLoading" @click="handleExport">导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <el-table-column label="账户ID" prop="accountTid" min-width="180" show-overflow-tooltip />
        <el-table-column label="账户OwnerID" prop="accountOwnerId" min-width="140" />
        <el-table-column label="账户OwnerTid" prop="accountOwnerTid" min-width="180" show-overflow-tooltip />
        <el-table-column label="当前总账户值" prop="totalValue" min-width="140" />
        <el-table-column label="当前总可用账户值" prop="availableValue" min-width="160" />
        <el-table-column label="当前总冻结账户值" prop="frozenValue" min-width="160" />
        <el-table-column label="当前总待生效账户值" prop="pendingValue" min-width="170" />
        <el-table-column label="账号状态" prop="accountStatus" min-width="100">
          <template #default="{ row }">
            <el-tag :type="row.accountStatus === 'ENABLED' ? 'success' : row.accountStatus === 'FROZEN' ? 'warning' : row.accountStatus === 'UNACTIVATED' ? 'info' : 'danger'" size="small">
              {{ row.accountStatusName || row.accountStatus }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" prop="createTime" min-width="180" />
        <el-table-column label="最后更新时间" prop="updateTime" min-width="180" />
        <el-table-column label="操作" fixed="right" width="180">
          <template #default="{ row }">
            <el-button type="primary" link @click="handleViewDetail(row)">查看明细</el-button>
            <el-button
              v-if="row.accountStatus === 'ENABLED' && canFreeze"
              type="warning"
              link
              @click="handleToggleFreeze(row)"
            >冻结</el-button>
            <el-button v-if="row.accountStatus === 'FROZEN' && canUnfreeze" type="success" link @click="handleToggleFreeze(row)">解冻</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <div class="pagination-wrap">
        <el-pagination
          v-model:current-page="tableData.pageIndex"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchList"
          @current-change="fetchList"
        />
      </div>
    </div>

    <!-- 冻结/解冻确认弹窗 -->
    <el-dialog v-model="freezeDialogVisible" :title="freezeDialogTitle" width="400px" :close-on-click-modal="false">
      <p>{{ freezeDialogContent }}</p>
      <el-form :model="freezeForm" label-width="80px" style="margin-top: 12px">
        <el-form-item label="操作原因">
          <el-input v-model="freezeForm.changeReason" type="textarea" :rows="3" placeholder="请输入操作原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="freezeDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="freezeLoading" @click="confirmToggleFreeze">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed} from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import accountTree from '../components/accountTree.vue'
import { postValueAccountPage, postValueAccountFreeze, postValueAccountUnfreeze, postVaSettingConfigQuery } from '@/api/operation/account'
import storGlobal from '@/stores'
import checkPermission from '@/utils/permission'

const globalStore = storGlobal()

const router = useRouter()
const loading = ref(false)

// 筛选表单（字段与接口入参对齐）
const searchForm = reactive({
  accountTid: null as string | null,
  accountOwnerId: null as number | null,
  accountOwnerTid: null as string | null,
  totalValueMin: null as number | null,
  totalValueMax: null as number | null,
  availableValueMin: null as number | null,
  availableValueMax: null as number | null,
  accountStatus: null as string | null,
  createTimeRange: null as [string, string] | null,
  updateTimeRange: null as [string, string] | null
})

// accountTree 选中的 progId 和 vaSettingId
const checkAccount = reactive({
  progId: null as number | null,
  vaSettingId: null as number | null
})

// 列表数据
const tableData = reactive<{
  pageIndex: number
  pageSize: number
  total: number
  data: any[]
}>({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
  data: []
})

// 冻结弹窗
const freezeDialogVisible = ref(false)
const freezeDialogTitle = ref('')
const freezeDialogContent = ref('')
const freezeLoading = ref(false)
const currentRow = ref<any>(null)
const freezeForm = reactive({ changeReason: '' })

const actionConfig = ref<Set<string>>(new Set())

const canFreeze = computed(() => actionConfig.value.has('freeze'))
const canUnfreeze = computed(() => actionConfig.value.has('unfreeze'))
const canManualAdjust = computed(() =>
  actionConfig.value.has('plus') || actionConfig.value.has('reduce') || actionConfig.value.has('freeze')
)

// 统一构建列表/导出查询参数，避免两处重复维护
const buildListParams = () => ({
  progId: checkAccount.progId,
  vaSettingId: checkAccount.vaSettingId,
  accountTid: searchForm.accountTid || null,
  accountOwnerId: searchForm.accountOwnerId || null,
  accountOwnerTid: searchForm.accountOwnerTid || null,
  totalValueMin: searchForm.totalValueMin,
  totalValueMax: searchForm.totalValueMax,
  availableValueMin: searchForm.availableValueMin,
  availableValueMax: searchForm.availableValueMax,
  accountStatus: searchForm.accountStatus || null,
  createTimeStart: searchForm.createTimeRange?.[0] || null,
  createTimeEnd: searchForm.createTimeRange?.[1] || null,
  updateTimeStart: searchForm.updateTimeRange?.[0] || null,
  updateTimeEnd: searchForm.updateTimeRange?.[1] || null
})

// 防止分页组件 v-model 变化触发重复请求
const fetchList = async () => {
  // 生效数值账户体系为空（集团无可用体系或未匹配选择）时不发查询，避免无前置参数请求被后端校验拒绝
  if (!checkAccount.progId || !checkAccount.vaSettingId) return
  if (loading.value) return
  loading.value = true
  try {
    const res = await postValueAccountPage({
      ...buildListParams(),
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize
    })
    const bizData = res?.d
    if (bizData?.bizCode === 1) {
      tableData.data = bizData.data?.records ?? []
      tableData.total = bizData.data?.total ?? 0
      tableData.pageIndex = bizData.data?.pageIndex ?? tableData.pageIndex
    } else {
      tableData.data = []
      tableData.total = 0
      // returnOrg 请求拦截器不弹错，业务失败必须在此提示，否则被静默吞成空列表
      ElMessage.error(bizData?.msg || '查询值账户列表失败')
    }
  } catch (error) {
    console.error('获取值账户列表失败:', error)
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  tableData.pageIndex = 1
  fetchList()
}

const handleReset = () => {
  searchForm.accountTid = null
  searchForm.accountOwnerId = null
  searchForm.accountOwnerTid = null
  searchForm.totalValueMin = null
  searchForm.totalValueMax = null
  searchForm.availableValueMin = null
  searchForm.availableValueMax = null
  searchForm.accountStatus = null
  searchForm.createTimeRange = null
  searchForm.updateTimeRange = null
  tableData.pageIndex = 1
  fetchList()
}

const changeAccount = (item: any) => {
  const vaSettingId = item?.id ?? null
  const tree = globalStore.loyaltyProgramValueAccountTree as any[]
  const parent = tree?.find((x) => x.children?.some((c: any) => c.id == vaSettingId))
  checkAccount.progId = parent?.id ?? null
  checkAccount.vaSettingId = vaSettingId
  tableData.pageIndex = 1
  fetchList()
  if (vaSettingId) {
    loadProgramConfigOptions()
  } else {
    actionConfig.value = new Set()
  }
}

// 查看明细 - 跳转到账户变更明细页
const handleViewDetail = (row: any) => {
  router.push({
    name: 'accountChangeList',
    query: {
      accountId: checkAccount.vaSettingId,
      vaAccountDbId: row.id,
      accountTid: row.accountTid
    }
  })
}

// 冻结/解冻
const handleToggleFreeze = (row: any) => {
  currentRow.value = row
  freezeForm.changeReason = ''
  if (row.accountStatus === 'ENABLED') {
    freezeDialogTitle.value = '冻结账户'
    freezeDialogContent.value = `确认冻结账户 ${row.id} 吗？冻结后该账户将无法正常使用。`
  } else {
    freezeDialogTitle.value = '解冻账户'
    freezeDialogContent.value = `确认解冻账户 ${row.id} 吗？`
  }
  freezeDialogVisible.value = true
}

const confirmToggleFreeze = async () => {
  freezeLoading.value = true
  try {
    const isFreeze = currentRow.value.accountStatus === 'ENABLED'
    const params = {
      progId: checkAccount.progId,
      vaSettingId: checkAccount.vaSettingId,
      vaAccountDbId: currentRow.value.id,
      changeReason: freezeForm.changeReason
    }
    if (isFreeze) {
      await postValueAccountFreeze(params)
    } else {
      await postValueAccountUnfreeze(params)
    }
    ElMessage.success(`${isFreeze ? '冻结' : '解冻'}成功`)
    freezeDialogVisible.value = false
    fetchList()
  } finally {
    freezeLoading.value = false
  }
}

const exportLoading = ref(false)

const handleExport = () => {
  if (!checkAccount.progId || !checkAccount.vaSettingId) {
    ElMessage.warning('请先选择值账户')
    return
  }
  // 导出复用列表接口，追加 ?output=excel 返回文件流，用 window.open 直接下载
  const query = Object.entries(buildListParams())
    .filter(([, v]) => v !== null && v !== '' && v !== undefined)
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v as string | number)}`)
    .join('&')
  exportLoading.value = true
  window.open(`/api/clyops/mp/flow/trigger/API_va_account_page?output=excel${query ? `&${query}` : ''}`, '_blank')
  // window.open 为非阻塞行为，无下载完成回调，短延时分摊 loading 态
  setTimeout(() => {
    exportLoading.value = false
  }, 1500)
}

const handleManualAdjust = () => {
  router.push({
    name: 'accountCustomAdjust',
    query: {
      progId: checkAccount.progId,
      vaSettingId: checkAccount.vaSettingId
    }
  })
}

// 加载数值账户运营配置查询
const loadProgramConfigOptions = async () => {
  if (!checkAccount.vaSettingId) return
  try {
    const res: any = await postVaSettingConfigQuery({ accountSettingId: checkAccount.vaSettingId })
    if (res && res.bizCode === 1 && Array.isArray(res.data?.actionList)) {
      actionConfig.value = new Set<string>(res.data.actionList.filter((a: any) => a.enabled).map((a: any) => a.actionCode))
    } else {
      actionConfig.value = new Set()
    }
  } catch (error) {
    console.error('获取数值账户运营配置失败:', error)
    actionConfig.value = new Set()
  }
}
</script>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  margin-bottom: 16px;
}

.page-main {
  min-height: 100%;
  padding-bottom: 24px;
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

.range-input {
  display: flex;
  align-items: center;
  width: 100%;
}

.range-separator {
  margin: 0 6px;
  color: #909399;
  flex-shrink: 0;
}
</style>

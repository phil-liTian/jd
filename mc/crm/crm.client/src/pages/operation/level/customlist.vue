<route lang="json">
{
  "name": "levelCustomList",
  "meta": {
    "auth": true,
    "title": "层级账户列表"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>层级账户列表</h2>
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
            <el-form-item label="当前等级">
              <el-select v-model="searchForm.tlcCardLevel" placeholder="请选择当前等级" clearable style="width: 100%">
                <el-option v-for="item in levelOptions" :key="item.tlcId" :label="item.tlcTitle" :value="item.tlcCardLevel" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker v-model="searchForm.dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账号状态">
              <el-select v-model="searchForm.accountStatus" placeholder="请选择账号状态" clearable style="width: 100%">
                <el-option label="全部" value="" />
                <el-option label="正常" value="ENABLED" />
                <el-option label="已冻结" value="FROZEN" />
                <el-option label="未激活" value="UNACTIVATED" />
                <el-option label="已注销" value="CANCELLED" />
              </el-select>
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
        <span class="table-title">账户等级明细</span>
        <div class="table-actions">
          <el-button v-if="canAdd" type="primary" @click="handleAdd">新增账户</el-button>
          <el-button :loading="exportLoading" @click="handleExport">导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <el-table-column label="账户ID" prop="tierAccountTid" min-width="280" />
        <el-table-column label="账户OwnerID" prop="accountOwnerId" min-width="120" />
        <el-table-column label="账户Ownertid" prop="accountOwnerTid" min-width="280" />
        <el-table-column label="当前等级" prop="tlcTitle" min-width="170">
          <template #default="{ row }">
            <el-tag type="primary" size="small">{{ row.tlcTitle }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="等级到期时间" prop="gradeExpireTime" min-width="170">
          <template #default="{ row }">{{ row.gradeExpireTime || '永久有效' }}</template>
        </el-table-column>
        <el-table-column label="账号状态" prop="accountStatus" min-width="100">
          <template #default="{ row }">
            <el-tag :type="accountStatusTagType(row.accountStatus)" size="small">
              {{ accountStatusLabel(row.accountStatus) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" prop="createTime" min-width="170" />
        <el-table-column label="最后更新时间" prop="updateTime" min-width="170" />
        <el-table-column label="操作" fixed="right" min-width="270">
          <template #default="{ row }">
            <el-button type="primary" link @click="handleViewChange(row)" v-if="checkPermission('API_tier_account_tlc_history_page')">查看变更明细</el-button>
            <el-button type="primary" link @click="handleAdjustLevel(row)" v-if="canAdjust && row.accountStatus === 'ENABLED' && checkPermission('API_tier_account_grade_change')">手动调整等级</el-button>
            <el-button v-if="canFreeze && row.accountStatus === 'ENABLED' && checkPermission('API_tier_account_freeze')" type="warning" link @click="handleFreezeToggle(row)">冻结</el-button>
            <el-button v-if="canUnfreeze && row.accountStatus === 'FROZEN' && checkPermission('API_tier_account_unfreeze')" type="success" link @click="handleFreezeToggle(row)">解冻</el-button>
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

    <!-- 手动调整等级弹框 -->
    <el-dialog v-model="adjustDialogVisible" title="手动调整等级" width="500px" :close-on-click-modal="false" @close="handleAdjustClose">
      <el-form v-if="adjustDialogVisible" ref="adjustFormRef" :model="adjustForm" :rules="adjustFormRules" label-width="120px">
        <el-form-item label="账户ID">
          <span>{{ adjustForm.accountId }}</span>
        </el-form-item>
        <el-form-item label="账户OwnerID">
          <span>{{ adjustForm.accountOwnerId }}</span>
        </el-form-item>
        <el-form-item label="账户Ownertid">
          <span>{{ adjustForm.accountOwnerTid }}</span>
        </el-form-item>
        <el-form-item label="当前等级">
          <span>{{ adjustForm.currentLevelName }}</span>
        </el-form-item>
        <el-form-item label="调整项" prop="adjustType">
          <el-radio-group v-model="adjustForm.adjustType">
            <el-radio value="level">等级</el-radio>
            <el-radio value="expireTime">到期时间</el-radio>
            <el-radio value="both">等级和到期时间</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="adjustForm.adjustType === 'level' || adjustForm.adjustType === 'both'" label="调整为" prop="newTlcCardLevel">
          <el-select v-model="adjustForm.newTlcCardLevel" placeholder="请选择目标等级" style="width: 100%">
            <el-option v-for="item in levelOptions" :key="item.tlcId" :label="item.tlcTitle" :value="item.tlcCardLevel" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="adjustForm.adjustType === 'expireTime' || adjustForm.adjustType === 'both'" label="等级到期时间" prop="newGradeExpireTime">
          <el-date-picker v-model="adjustForm.newGradeExpireTime" type="datetime" placeholder="请选择等级到期时间" value-format="YYYY-MM-DD HH:mm:ss" style="width: 100%" />
        </el-form-item>
        <el-form-item label="调整原因" prop="changeReason">
          <el-input v-model="adjustForm.changeReason" type="textarea" :rows="3" placeholder="请输入调整原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="handleAdjustClose">取消</el-button>
        <el-button type="primary" :loading="adjustLoading" @click="handleAdjustSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance } from 'element-plus'
import accountTree from '../level/components/accountTree.vue'
import { postTierLevelList, postTierAccountPage, postTierAccountFreeze, postTierAccountUnfreeze, postTierAccountGradeChange, postTierSettingConfigQuery } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

const router = useRouter()
const loading = ref(false)

// 筛选表单
const searchForm = reactive({
  tierAccountTid: '',
  accountOwnerId: null as number | null,
  accountOwnerTid: '',
  tlcCardLevel: '' as number | '',
  dateRange: [] as string[],
  accountStatus: ''
})

// 表格数据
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

const actionConfig = ref<Set<string>>(new Set())

const canFreeze = computed(() => actionConfig.value.has('freeze'))
const canUnfreeze = computed(() => actionConfig.value.has('unfreeze'))
const canAdjust = computed(() => actionConfig.value.has('adjust'))

const fetchList = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) return
  loading.value = true
  try {
    const res: any = await postTierAccountPage({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      tierAccountTid: searchForm.tierAccountTid || null,
      accountOwnerId: searchForm.accountOwnerId || null,
      accountOwnerTid: searchForm.accountOwnerTid || null,
      tlcCardLevel: searchForm.tlcCardLevel || null,
      accountStatus: searchForm.accountStatus || null,
      createTimeStart: searchForm.dateRange?.[0] ? `${searchForm.dateRange[0]} 00:00:00` : null,
      createTimeEnd: searchForm.dateRange?.[1] ? `${searchForm.dateRange[1]} 23:59:59` : null,
      updateTimeStart: null,
      updateTimeEnd: null,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize
    })
    if (res && res.bizCode === 1) {
      tableData.data = res.data?.records || []
      tableData.total = res.data?.total || 0
    }
  } catch (error) {
    console.error('获取账户等级列表失败:', error)
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  tableData.pageIndex = 1
  fetchList()
}

const handleReset = () => {
  searchForm.tierAccountTid = ''
  searchForm.accountOwnerId = ''
  searchForm.accountOwnerTid = ''
  searchForm.tlcCardLevel = ''
  searchForm.dateRange = []
  searchForm.accountStatus = ''
  tableData.pageIndex = 1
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
    tierAccountTid: searchForm.tierAccountTid || null,
    accountOwnerId: searchForm.accountOwnerId || null,
    accountOwnerTid: searchForm.accountOwnerTid || null,
    tlcCardLevel: searchForm.tlcCardLevel || null,
    accountStatus: searchForm.accountStatus || null,
    createTimeStart: searchForm.dateRange?.[0] ? `${searchForm.dateRange[0]} 00:00:00` : null,
    createTimeEnd: searchForm.dateRange?.[1] ? `${searchForm.dateRange[1]} 23:59:59` : null,
    updateTimeStart: null,
    updateTimeEnd: null
  }
  const query = Object.entries(params)
    .filter(([, v]) => v !== null && v !== '' && v !== undefined)
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v as string | number)}`)
    .join('&')
  exportLoading.value = true
  window.open(`/api/clyops/mp/flow/trigger/API_tier_account_page?output=excel${query ? `&${query}` : ''}`, '_blank')
  // window.open 为非阻塞行为，无下载完成回调，短延时分摊 loading 态
  setTimeout(() => {
    exportLoading.value = false
  }, 1500)
}

// 新增账户
const handleAdd = () => {
  // TODO: 实现新增账户逻辑
  ElMessage.info('新增账户功能待实现')
}

// 查看变更明细
const handleViewChange = (row: any) => {
  router.push({
    path: '/operation/level/changelist',
    query: { tierAccountId: row.id, accountId: accountTierSettingId.value, tierAccountTid: row.tierAccountTid }
  })
}

// 手动调整等级
const adjustDialogVisible = ref(false)
const adjustLoading = ref(false)
const adjustFormRef = ref<FormInstance>()
const adjustForm = reactive({
  accountId: '',
  accountOwnerId: '',
  accountOwnerTid: '',
  tierAccountId: null as number | null,
  currentLevelName: '',
  adjustType: '' as 'level' | 'expireTime' | 'both' | '',
  newTlcCardLevel: null as number | null,
  newGradeExpireTime: '',
  changeReason: ''
})
const adjustFormRules = computed(() => ({
  adjustType: [{ required: true, message: '请选择调整项', trigger: 'change' }],
  newTlcCardLevel: adjustForm.adjustType === 'level' || adjustForm.adjustType === 'both' ? [{ required: true, message: '请选择目标等级', trigger: 'change' }] : [],
  newGradeExpireTime: adjustForm.adjustType === 'expireTime' || adjustForm.adjustType === 'both' ? [{ required: true, message: '请选择等级到期时间', trigger: 'change' }] : [],
  changeReason: [{ required: true, message: '请输入调整原因', trigger: 'blur' }]
}))

const handleAdjustLevel = (row: any) => {
  adjustForm.accountId = row.tierAccountTid
  adjustForm.accountOwnerId = row.accountOwnerId || ''
  adjustForm.accountOwnerTid = row.accountOwnerTid || ''
  adjustForm.tierAccountId = row.id
  adjustForm.currentLevelName = row.tlcTitle
  adjustForm.adjustType = ''
  adjustForm.newTlcCardLevel = null
  adjustForm.newGradeExpireTime = ''
  adjustForm.changeReason = ''
  adjustDialogVisible.value = true
}

const handleAdjustClose = () => {
  adjustDialogVisible.value = false
  adjustFormRef.value?.clearValidate()
}

const handleAdjustSubmit = async () => {
  if (!adjustFormRef.value) return
  await adjustFormRef.value.validate(async (valid) => {
    if (!valid) return
    adjustLoading.value = true
    try {
      const res: any = await postTierAccountGradeChange({
        progId: accountProgId.value,
        tierSettingId: accountTierSettingId.value,
        tierAccountId: adjustForm.tierAccountId,
        newTlcCardLevel: adjustForm.newTlcCardLevel,
        newGradeExpireTime: adjustForm.newGradeExpireTime || null,
        changeReason: adjustForm.changeReason
      })
      if (res && res.bizCode === 1) {
        ElMessage.success('等级调整成功')
        handleAdjustClose()
        fetchList()
      }
    } catch (error) {
      console.error('调整等级失败:', error)
    } finally {
      adjustLoading.value = false
    }
  })
}

// 冻结/解冻
const handleFreezeToggle = (row: any) => {
  const isFreezing = row.accountStatus === 'ENABLED'
  const action = isFreezing ? '冻结' : '解冻'

  ElMessageBox.prompt(`请输入${action}原因`, `确认${action}账户「${row.tierAccountTid}」`, {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    inputType: 'textarea',
    inputPlaceholder: `请输入${action}原因`,
    inputValidator: (val) => !!val?.trim() || '原因不能为空',
    type: 'warning'
  })
    .then(async ({ value: changeReason }) => {
      try {
        if (isFreezing) {
          const res: any = await postTierAccountFreeze({
            progId: accountProgId.value,
            tierSettingId: accountTierSettingId.value,
            tierAccountId: row.id,
            changeReason
          })
          if (res && res.bizCode === 1) {
            ElMessage.success('冻结成功')
            fetchList()
          }
        } else {
          const res: any = await postTierAccountUnfreeze({
            progId: accountProgId.value,
            tierSettingId: accountTierSettingId.value,
            tierAccountId: row.id,
            changeReason
          })
          if (res && res.bizCode === 1) {
            ElMessage.success('解冻成功')
            fetchList()
          }
        }
      } catch (error) {
        console.error(`${action}失败:`, error)
      }
    })
    .catch(() => {})
}

// 等级下拉列表
const levelOptions = ref<{ tlcId: number; tlcCardLevel: number; tlcTitle: string; tlcIsDefault: number }[]>([])

const fetchLevelOptions = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) return
  try {
    const res: any = await postTierLevelList({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      forEdit: false
    })
    if (res && res.bizCode === 1) {
      levelOptions.value = res.data?.tierLevelConfigList || []
    }
  } catch (error) {
    console.error('获取等级列表失败:', error)
  }
}

const checkAccount = ref<any>({})
const accountProgId = ref<number | null>(null)
const accountTierSettingId = ref<number | null>(null)

const changeAccount = (item: any) => {
  checkAccount.value = item
  accountProgId.value = item?.progId ?? null
  accountTierSettingId.value = item?.id ?? null
  tableData.pageIndex = 1
  fetchLevelOptions()
  fetchList()
  loadProgramConfigOptions()
}

// 账号状态映射
const accountStatusLabel = (status: string): string => {
  const map: Record<string, string> = {
    ENABLED: '正常',
    FROZEN: '已冻结',
    UNACTIVATED: '未激活',
    CANCELLED: '已注销'
  }
  return map[status] || status
}

const accountStatusTagType = (status: string): 'success' | 'danger' | 'info' | 'warning' => {
  const map: Record<string, 'success' | 'danger' | 'info' | 'warning'> = {
    ENABLED: 'success',
    FROZEN: 'danger',
    UNACTIVATED: 'info',
    CANCELLED: 'warning'
  }
  return map[status] || 'info'
}

// 加载层级账户运营配置查询
const loadProgramConfigOptions = async () => {
  if (!accountTierSettingId.value) return
  try {
    const res: any = await postTierSettingConfigQuery({ tierSettingId: accountTierSettingId.value })
    if (res && res.bizCode === 1 && Array.isArray(res.data?.actionList)) {
      actionConfig.value = new Set<string>(res.data.actionList.filter((a: any) => a.enabled).map((a: any) => a.actionCode))
    } else {
      actionConfig.value = new Set()
    }
  } catch (error) {
    console.error('获取层级账户运营配置失败:', error)
    actionConfig.value = new Set()
  }
}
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

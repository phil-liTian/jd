<route lang="json">
{
  "name": "levelRetentionProgress",
  "meta": {
    "auth": true,
    "title": "保级/降级进度查询"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>保级/降级进度查询</h2>
      <accountTree @change-account="changeAccount" />
    </div>
    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" label-width="110px">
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
            <el-form-item label="账户Ownertid">
              <el-input v-model="searchForm.accountOwnerTid" placeholder="请输入账户Ownertid" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="预计结果">
              <el-select v-model="searchForm.expectedResult" placeholder="请选择预计结果" clearable style="width: 100%">
                <el-option label="保级" value="KEEP" />
                <el-option label="降级" value="DOWNGRADE" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="当前等级">
              <el-select v-model="searchForm.currentTlcId" placeholder="请选择当前等级" clearable style="width: 100%">
                <el-option v-for="item in levelOptions" :key="item.tlcId" :label="item.tlcTitle" :value="item.tlcId" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="到期后等级">
              <el-select v-model="searchForm.expectedTlcId" placeholder="请选择到期后等级" clearable style="width: 100%">
                <el-option v-for="item in levelOptions" :key="item.tlcId" :label="item.tlcTitle" :value="item.tlcId" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="等级到期时间">
              <el-date-picker v-model="searchForm.expireDateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="YYYY-MM-DD" style="width: 100%" />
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
        <span class="table-title">保级/降级进度列表</span>
        <div class="table-actions">
          <el-button :loading="exportLoading" @click="handleExport" v-if="checkPermission('TierProgressExport')">导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <el-table-column label="账户ID" prop="accountTid" min-width="280" />
        <el-table-column label="账户OwnerID" prop="accountOwnerId" min-width="120" />
        <el-table-column label="账户Ownertid" prop="accountOwnerTid" min-width="280" />
        <el-table-column label="当前等级" prop="currentLevelTitle" min-width="160">
          <template #default="{ row }">
            <el-tag type="primary" size="small">{{ row.currentLevelTitle || '—' }}</el-tag>
          </template>
        </el-table-column>
         <el-table-column label="进度" prop="progressDetail" min-width="120">
          <template #default="{ row }">
            <el-button v-if="row.progressDetail && row.progressDetail.items && row.progressDetail.items.length && checkPermission('TierProgressQuery')" type="primary" link size="small" @click="handleViewProgress(row)">查看进度</el-button>
            <span v-else class="no-progress-text">暂无进度</span>
          </template>
        </el-table-column>
        <el-table-column label="到期后等级" prop="expectedLevelTitle" min-width="160">
          <template #default="{ row }">
            <el-tag :type="afterLevelTagType(row.expectedResult)" size="small">{{ row.expectedLevelTitle || '—' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="预计结果" prop="expectedResult" min-width="100">
          <template #default="{ row }">
            <el-tag :type="expectedResultTagType(row.expectedResult)" size="small">
              {{ expectedResultLabel(row.expectedResult) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="等级到期时间" prop="gradeExpireTime" min-width="170">
          <template #default="{ row }">{{ row.gradeExpireTime || '永久有效' }}</template>
        </el-table-column>
        <el-table-column label="计算更新时间" prop="calcUpdateTime" min-width="170">
          <template #default="{ row }">{{ row.calcUpdateTime || '—' }}</template>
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

    <!-- 保级/降级进度弹窗 -->
    <el-dialog v-model="progressDialogVisible" title="保级/降级进度" width="640px" destroy-on-close>
      <template v-if="currentRow">
        <div class="progress-dialog-detail">
          <div v-if="currentRow.progressDetail.conditionRelation" class="condition-relation-tip">保级条件（{{ currentRow.progressDetail.conditionRelation === 'or' ? '满足任一即可' : '需全部满足' }}）<el-tag :type="isAllMet(currentRow.progressDetail) ? 'success' : 'warning'" size="small">
              {{ isAllMet(currentRow.progressDetail) ? '已满足' : '进行中' }}
            </el-tag></div>
          <div v-for="(item, idx) in currentRow.progressDetail.items" :key="idx" class="progress-item">
            <div class="progress-item-header">
              <span class="indicator-name">{{ getFieldName(item.fieldName) }}</span>
              <span class="indicator-values">
                <template v-if="item.targetValue != null"> {{ formatNumber(item.value) }} / {{ formatNumber(parseFloat(item.targetValue)) }} ({{ calcPercent(item.value, item.targetValue) }}%)</template>
                <template v-else>
                  {{ formatNumber(item.value) }}
                </template>
              </span>
              <el-icon v-if="item.targetValue != null && item.condition" :class="isConditionMet(item) ? 'indicator-met' : 'indicator-unmet'">
                <CircleCheckFilled v-if="isConditionMet(item)" />
              </el-icon>
            </div>
            <el-progress
              v-if="item.targetValue != null"
              :percentage="Math.min(calcPercent(item.value, item.targetValue), 100)"
              :stroke-width="12"
              :color="isConditionMet(item) ? '#67c23a' : '#e6a23c'"
              :show-text="false"
              class="indicator-progress"
            />
          </div>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { CircleCheckFilled, CircleCloseFilled } from '@element-plus/icons-vue'
import accountTree from '../level/components/accountTree.vue'
import { getLocalesKey } from '@/i18n'
import { postTierLevelList, postTierRetentionProgressPage, postTierRetentionProgressExport } from '@/api/operation/level'
import checkPermission from '@/utils/permission'

const loading = ref(false)

// 进度详情弹窗
const progressDialogVisible = ref(false)
const currentRow = ref<any>(null)

const handleViewProgress = (row: any) => {
  currentRow.value = row
  progressDialogVisible.value = true
}

// 筛选表单
const searchForm = reactive({
  accountTid: '',
  accountOwnerId: null as number | null,
  accountOwnerTid: '',
  expectedResult: '',
  currentTlcId: '' as number | '',
  expectedTlcId: '' as number | '',
  expireDateRange: [] as string[]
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

const fetchList = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) return
  loading.value = true
  try {
    const res: any = await postTierRetentionProgressPage({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      accountTid: searchForm.accountTid || null,
      accountOwnerId: searchForm.accountOwnerId || null,
      accountOwnerTid: searchForm.accountOwnerTid || null,
      expectedResult: searchForm.expectedResult || null,
      currentTlcId: searchForm.currentTlcId || null,
      expectedTlcId: searchForm.expectedTlcId || null,
      gradeExpireTimeStart: searchForm.expireDateRange?.[0] || null,
      gradeExpireTimeEnd: searchForm.expireDateRange?.[1] || null,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize
    })
    const bizData = res?.d
    if (bizData?.bizCode === 1) {
      tableData.data = bizData.data?.data || []
      tableData.total = bizData.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.total = 0
    }
  } catch (error) {
    console.error('获取保级/降级进度列表失败:', error)
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  tableData.pageIndex = 1
  fetchList()
}

const handleReset = () => {
  searchForm.accountTid = ''
  searchForm.accountOwnerId = null
  searchForm.accountOwnerTid = ''
  searchForm.expectedResult = ''
  searchForm.currentTlcId = ''
  searchForm.expectedTlcId = ''
  searchForm.expireDateRange = []
  tableData.pageIndex = 1
  fetchList()
}

const exportLoading = ref(false)

const handleExport = async () => {
  if (!accountProgId.value || !accountTierSettingId.value) {
    ElMessage.warning('请先选择层级体系')
    return
  }
  exportLoading.value = true
  try {
    // 接口仅收 POST，查询条件走 body，追加 ?output=excel 后响应为 Excel 文件流
    const blob: any = await postTierRetentionProgressExport({
      progId: accountProgId.value,
      tierSettingId: accountTierSettingId.value,
      accountTid: searchForm.accountTid || null,
      accountOwnerId: searchForm.accountOwnerId || null,
      accountOwnerTid: searchForm.accountOwnerTid || null,
      expectedResult: searchForm.expectedResult || null,
      currentTlcId: searchForm.currentTlcId || null,
      expectedTlcId: searchForm.expectedTlcId || null,
      gradeExpireTimeStart: searchForm.expireDateRange?.[0] || null,
      gradeExpireTimeEnd: searchForm.expireDateRange?.[1] || null,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize
    })
    // 响应未声明 blob 类型时兜底为 JSON 错误信息
    if (blob instanceof Blob && blob.type && blob.type.includes('application/json')) {
      const text = await blob.text()
      const err = JSON.parse(text || '{}')
      ElMessage.error(err?.d?.msg || err?.msg || '导出失败')
      return
    }
    if (!blob || blob.size === 0) {
      ElMessage.warning('导出数据为空')
      return
    }
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `保级降级进度_${Date.now()}.xlsx`
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    window.URL.revokeObjectURL(url)
    ElMessage.success('导出成功')
  } catch (error: any) {
    console.error('导出保级/降级进度列表失败:', error)
    ElMessage.error(error?.msg || '导出失败')
  } finally {
    exportLoading.value = false
  }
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

const accountProgId = ref<number | null>(null)
const accountTierSettingId = ref<number | null>(null)

const changeAccount = (item: any) => {
  accountProgId.value = item?.progId ?? null
  accountTierSettingId.value = item?.id ?? null
  tableData.pageIndex = 1
  fetchLevelOptions()
  fetchList()
}

// 预计结果标签文字
const expectedResultLabel = (result: string): string => {
  const map: Record<string, string> = {
    KEEP: '保级',
    UPGRADE: '升级',
    DOWNGRADE: '降级'
  }
  return map[result] || result || '—'
}

// 预计结果标签类型
const expectedResultTagType = (result: string): 'success' | 'danger' | 'info' | 'warning' => {
  const map: Record<string, 'success' | 'danger' | 'info' | 'warning'> = {
    KEEP: 'success',
    UPGRADE: 'warning',
    DOWNGRADE: 'danger'
  }
  return map[result] || 'info'
}

// 到期后等级标签类型
const afterLevelTagType = (result: string): 'success' | 'danger' | 'info' | 'warning' => {
  const map: Record<string, 'success' | 'danger' | 'info' | 'warning'> = {
    KEEP: 'success',
    UPGRADE: 'warning',
    DOWNGRADE: 'danger'
  }
  return map[result] || 'info'
}

// 判断单条指标是否满足条件（新格式 condition: GTE/GT/LTE/LT/EQ/NEQ）
const isConditionMet = (item: { value: number; targetValue: string; condition: string }): boolean => {
  const current = item.value
  const target = parseFloat(item.targetValue)
  if (isNaN(target)) return false
  switch (item.condition) {
    case 'GTE':
      return current >= target
    case 'GT':
      return current > target
    case 'LTE':
      return current <= target
    case 'LT':
      return current < target
    case 'EQ':
      return current === target
    case 'NEQ':
      return current !== target
    default:
      return false
  }
}

// 判断整体是否满足保级条件
const isAllMet = (detail: { conditionRelation: string | null; items: any[] }): boolean => {
  if (!detail.items || detail.items.length === 0) return false
  const validItems = detail.items.filter((item: any) => item.targetValue != null && item.condition)
  if (validItems.length === 0) return false
  if (detail.conditionRelation === 'or') {
    return validItems.some((item: any) => isConditionMet(item))
  }
  return validItems.every((item: any) => isConditionMet(item))
}

// 获取多语言字段名称
const getFieldName = (fieldName: Record<string, string> | string): string => {
  if (!fieldName) return '—'
  if (typeof fieldName === 'string') return fieldName
  return fieldName[getLocalesKey()] || fieldName.zh_CN || Object.values(fieldName).find((v) => v) || '—'
}

// 计算完成百分比
const calcPercent = (value: number, targetValue: string): number => {
  const target = parseFloat(targetValue)
  if (!target || isNaN(target)) return 0
  return Math.round((value / target) * 1000) / 10
}

// 数字格式化（千分位）
const formatNumber = (num: number): string => {
  if (num == null || isNaN(num)) return '—'
  return num.toLocaleString()
}

// 获取进度摘要文字
const getProgressBrief = (detail: { conditionRelation: string | null; items: any[] }): string => {
  if (!detail.items || detail.items.length === 0) return ''
  const validItems = detail.items.filter((item: any) => item.targetValue != null && item.condition)
  if (validItems.length === 0) return ''
  const metCount = validItems.filter((item: any) => isConditionMet(item)).length
  return `${metCount}/${validItems.length} 项达标`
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

.progress-summary {
  display: flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;
}

.progress-brief {
  font-size: 12px;
  color: #909399;
}

.condition-relation-tip {
  font-size: 13px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 12px;
  padding-bottom: 8px;
  border-bottom: 1px solid #ebeef5;
}

.progress-item {
  margin-bottom: 14px;
}

.progress-item:last-child {
  margin-bottom: 0;
}

.progress-item-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 6px;
}

.indicator-name {
  font-size: 13px;
  color: #303133;
  font-weight: 500;
  flex-shrink: 0;
}

.indicator-values {
  font-size: 12px;
  color: #606266;
  margin-left: auto;
  margin-right: 8px;
}

.indicator-progress {
  width: 100%;
}

.indicator-met {
  color: #67c23a;
  font-size: 16px;
  flex-shrink: 0;
}

.indicator-unmet {
  color: #f56c6c;
  font-size: 16px;
  flex-shrink: 0;
}

.progress-dialog-desc {
  margin-bottom: 20px;
}

.progress-dialog-status {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 12px;
  padding-bottom: 8px;
  border-bottom: 1px solid #ebeef5;
}

.progress-dialog-detail {
  background: #f8f9fb;
  border-radius: 8px;
  padding: 16px;
}

.no-progress-text {
  font-size: 13px;
  color: #909399;
}

</style>

<template>
  <div class="equity-grant-page">
    <div class="page-header">
      <div class="breadcrumb">
        <h2>权益使用规则配置</h2>
      </div>
      <el-button type="primary" v-if="checkPermission('BenefitDiscountruleCreate')" @click="showAddDialog">新建规则</el-button>
    </div>

    <div class="filter-card">
      <el-form :model="queryForm" label-width="80px" class="filter-form">
        <el-form-item label="时机">
          <el-select v-model="queryForm.discountBusinessTriggerId" placeholder="全部" class="wd-180">
            <el-option v-for="item in timeOptions" :key="item.value" :label="item.label" :value="item.value">
              <div class="busibar">
                <span>{{ item.label }}</span>
                <span class="rightcon">{{ item.code }}</span>
              </div>
            </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="规则状态">
          <el-select v-model="queryForm.versionStatus" placeholder="请选择规则状态" class="wd-180">
            <el-option label="全部" value=""></el-option>
            <el-option label="草稿" value="0"></el-option>
            <el-option label="已发布" value="1"></el-option>
            <el-option label="发布失败" value="2"></el-option>
            <el-option label="待审核" value="3"></el-option>
            <el-option label="审核中" value="4"></el-option>
            <el-option label="审核成功" value="5"></el-option>
            <el-option label="审核失败" value="6"></el-option>
            <el-option label="已失效" value="7"></el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="规则名称">
          <el-input v-model="queryForm.discountTitle" placeholder="请输入关键字" class="wd-180" clearable>
            <template #suffix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleSearch">
            <el-icon><Search /></el-icon>
            查询
          </el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div>
      <el-table :data="ruleList" border class="rule-table" header-cell-class-name="table-header-cell">
        <el-table-column prop="id" label="规则ID" width="80" />
        <el-table-column prop="discountTitle" label="规则名称" min-width="120" show-overflow-tooltip />
        <el-table-column prop="discountBusinessTriggerId" label="触发时机" min-width="100" show-overflow-tooltip>
          <template #default="{ row }">
            {{ getTriggerNameById(row.discountBusinessTriggerId) }}
          </template>
        </el-table-column>
        <el-table-column prop="discountActionType" label="规则计算类型" min-width="150" show-overflow-tooltip>
          <template #default="{ row }">
            {{ discountActionTypeText(row.discountActionType) }}
          </template>
        </el-table-column>
        <el-table-column prop="discountRank" label="优先级" width="120" />
        <el-table-column label="规则生效时间" min-width="150" align="center">
          <template #default="{ row }">
            <div class="time-col">
              <span class="time-text">{{ row.discountEffectiveTime }}</span>
              <span class="time-split">至</span>
              <span class="time-text">{{ row.discountExpireTime }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="规则状态" width="120" align="center">
          <template #default="{ row }">
            <el-tag :type="statusTagType(row.versionStatus)" effect="light" class="status-tag">
              {{ statusText(row.versionStatus) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" min-width="220" fixed="right" align="center">
          <template #default="{ row }">
            <el-button text type="primary" size="small" v-if="checkPermission('BenefitDiscountruleQuery')" @click="handleView(row)">查看</el-button>
            <el-button text type="primary" size="small" v-if="checkPermission('BenefitDiscountruleEdit')" @click="editRule(row)">编辑</el-button>
            <el-button text type="danger" size="small" @click="deleteRule(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-container">
        <el-pagination
          v-model:current-page="pagination.page"
          v-model:page-size="pagination.pageSize"
          :total="pagination.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handlePageChange"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { TriggerInfoByAccount, pageBenefitDiscountConfig, deleteBenefitDiscountConfig } from '@/api/operation/equity'
import checkPermission from '@/utils/permission'

// 定义props
const props = defineProps<{
  progId: string
  benefitId: string
  bocId: string
  pno: string
}>()
type RuleStatus = '0' | '1' | '2' | '3' | '4' | '5' | '6' | '7'

interface RuleItem {
  id: string
  name: string
  trigger: string
  resource: string
  startTime: string
  endTime: string
  versionStatus: RuleStatus
  count?: number
  desc?: string
}

interface TimeOption {
  value: string | number
  label: string
  code?: string
}

const timeOptions = ref<TimeOption[]>([])

const router = useRouter()
const ruleFormRef = ref()
const isEdit = ref(false)
const loading = ref(false)

const queryForm = reactive({
  discountBusinessTriggerId: '',
  versionStatus: '',
  discountTitle: ''
})

const pagination = reactive({
  page: 1,
  pageSize: 10,
  total: 0
})

const ruleList = ref<RuleItem[]>([])

const ruleForm = reactive<RuleItem>({
  id: '',
  name: '',
  trigger: '',
  resource: '',
  startTime: '',
  endTime: '',
  versionStatus: '0',
  count: 1,
  desc: ''
})

const discountActionTypeText = (type: string | number) => {
  const map: Record<string, string> = {
    '1': '资格判断',
    '2': '买单折扣',
    '3': '积分(值账户)兑换规则',
    '4': '积分(值账户)兑换值计算'
  }
  return map[String(type)] || String(type)
}

const statusText = (status: RuleStatus) => {
  const map: Record<RuleStatus, string> = {
    '0': '草稿',
    '1': '已发布',
    '2': '发布失败',
    '3': '待审核',
    '4': '审核中',
    '5': '审核成功',
    '6': '审核失败',
    '7': '已失效'
  }
  return map[status] || status
}

const statusTagType = (status: RuleStatus): 'success' | 'info' | 'warning' | 'danger' | 'primary' | undefined => {
  const map: Record<RuleStatus, 'success' | 'info' | 'warning' | 'danger' | 'primary'> = {
    '0': 'info', // 草稿 - 灰色
    '1': 'success', // 已发布 - 绿色
    '2': 'danger', // 发布失败 - 红色
    '3': 'warning', // 待审核 - 黄色
    '4': 'warning', // 审核中 - 黄色
    '5': 'success', // 审核成功 - 绿色
    '6': 'danger', // 审核失败 - 红色
    '7': 'info' // 已失效 - 灰色
  }
  return map[status] || 'info'
}

// 根据ID获取触发时机名称
const getTriggerNameById = (id: string | number) => {
  if (!id || timeOptions.value.length === 0) {
    return ''
  }
  const found = timeOptions.value.find((item) => item.value === id)
  return found ? found.label : String(id)
}

const filteredRules = computed(() => {
  return ruleList.value.filter((item) => {
    const matchStatus = queryForm.versionStatus ? item.versionStatus === queryForm.versionStatus : true
    const discountTitle = queryForm.discountTitle.trim()
    const matchKeyword = discountTitle ? item.name.includes(discountTitle) || item.trigger.includes(discountTitle) || item.resource.includes(discountTitle) : true
    const matchTime = filterByTimeType(item, queryForm.discountBusinessTriggerId)
    return matchStatus && matchKeyword && matchTime
  })
})

const pagedRules = computed(() => {
  const start = (pagination.page - 1) * pagination.pageSize
  const end = start + pagination.pageSize
  return filteredRules.value.slice(start, end)
})

const filterByTimeType = (item: RuleItem, type: string) => {
  if (!type) return true
  const now = Date.now()
  const toDate = (val: string) => {
    if (!val || val.includes('永久') || val.includes('待定')) return null
    const t = new Date(val.replace(/-/g, '/')).getTime()
    return Number.isNaN(t) ? null : t
  }

  const start = toDate(item.startTime)
  const end = toDate(item.endTime)

  if (type === '7d') {
    return start ? now - start <= 7 * 24 * 3600 * 1000 : true
  }
  if (type === '30d') {
    return start ? now - start <= 30 * 24 * 3600 * 1000 : true
  }
  if (type === 'due') {
    return end ? end - now <= 7 * 24 * 3600 * 1000 && end - now > 0 : false
  }
  return true
}

const loadRuleList = async () => {
  try {
    loading.value = true

    const params = {
      pageSize: pagination.pageSize,
      pageIndex: pagination.page,
      discountTitle: queryForm.discountTitle,
      progId: props.progId,
      benefitId: props.benefitId,
      bocId: props.bocId,
      discountBusinessTriggerId: queryForm.discountBusinessTriggerId,
      versionStatus: queryForm.versionStatus,
      langCode: getLocalesKey() // 获取语言代码
    }

    const response = await pageBenefitDiscountConfig(params)

    if (response && response.data) {
      ruleList.value = response.data.data || []
      // 如果接口返回总数量，更新 total 属性
      pagination.total = response.data.totalCount || 0
    }
  } catch (error) {
    console.error('获取权益分配规则列表失败:', error)
  } finally {
    loading.value = false
  }
}

// 添加获取时机数据的方法
const loadTimeOptions = async () => {
  try {
    let param = {
      progId: props.progId,
      accountId: props.benefitId,
      accountType: 3,
      bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_use'
    }
    const response = await TriggerInfoByAccount(param) // 调用时机接口
    if (response && response.data) {
      timeOptions.value = response.data.map((item: any) => ({
        value: item.id,
        label: item.triggerName[getLocalesKey()],
        code: item.triggerCode
      }))
    } else {
      timeOptions.value = []
    }
  } catch (error) {
    console.error('获取时机选项失败:', error)
    timeOptions.value = []
  }
}

const handleSearch = () => {
  pagination.page = 1
  loadRuleList()
}

const handleReset = () => {
  queryForm.discountBusinessTriggerId = ''
  queryForm.versionStatus = ''
  queryForm.discountTitle = ''
  pagination.page = 1
  loadRuleList()
}

const handlePageChange = (page: number) => {
  pagination.page = page
  loadRuleList()
}

const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  pagination.page = 1
  loadRuleList()
}

const showAddDialog = () => {
  // 跳转到AddUsageRule页面，携带必要的参数和当前tab信息
  router.push({
    path: '/operation/equity/AddUsageRule',
    query: {
      type: 'add',
      progId: props.progId,
      benefitId: props.benefitId,
      bocId: props.bocId,
      no: props.pno,
      tab: '3'
    }
  })
}

const editRule = (row: RuleItem) => {
  // 跳转到编辑页面，携带必要的参数和type
  router.push({
    path: '/operation/equity/AddUsageRule',
    query: {
      type: 'edit',
      id: row.id,
      progId: props.progId,
      benefitId: props.benefitId,
      bocId: props.bocId,
      no: props.pno,
      tab: '3'
    }
  })
}

const handleView = (row: RuleItem) => {
  // 跳转到查看页面，携带必要的参数和type
  router.push({
    path: '/operation/equity/AddUsageRule',
    query: {
      type: 'view',
      id: row.id,
      progId: props.progId,
      benefitId: props.benefitId,
      bocId: props.bocId,
      no: props.pno,
      tab: '3'
    }
  })
}

const deleteRule = async (id: string) => {
  try {
    await ElMessageBox.confirm('确定删除此规则吗？', '删除确认', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    // 调用删除API
    const response = await deleteBenefitDiscountConfig({ id, benefitId: props.benefitId })

    if (response && response.bizCode === 1) {
      ElMessage.success('删除成功')
      await loadRuleList()
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('删除规则失败:', error)
    }
  }
}

onMounted(() => {
  loading.value = true
  loadTimeOptions()
  loadRuleList()
})
</script>

<style scoped>
/* 修复内容宽度问题 */
.equity-grant-page {
  padding: 0 0 20px;
  min-width: 0;
  flex: 1;
  box-sizing: border-box;
  background: #fff;
  max-width: 100% !important;
  overflow-x: hidden !important;
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 15px;
  padding-bottom: 10px;
}

.breadcrumb h2 {
  margin: 0;
  font-size: 18px;
  color: #1f2d3d;
  font-weight: 600;
}
.filter-card {
  margin: 30px 0;
  overflow-x: auto !important;
  -webkit-overflow-scrolling: touch !important;
  padding-bottom: 8px !important;
}

.filter-card .filter-form {
  display: flex !important;
  flex-wrap: wrap; /* 允许换行 */
  align-items: flex-end !important;
  gap: 15px !important;
  margin: 0 !important;
}

/* 针对不同筛选项设置灵活宽度 */
.filter-card .el-form-item {
  margin-bottom: 0 !important;
  flex: 0 0 calc(25% - 15px); /* 默认一行最多4个 */
  min-width: 180px;
}

.filter-card .filter-form .el-form-item:last-child {
  flex: 0 0 auto;
  margin-top: auto;
}
/* 小屏幕适配 */
@media (max-width: 1200px) {
  .filter-card .el-form-item {
    flex: 0 0 calc(33.333% - 15px); /* 一行3个 */
  }
}

@media (max-width: 992px) {
  .filter-card .el-form-item {
    flex: 0 0 calc(50% - 15px); /* 一行2个 */
  }
}

@media (max-width: 768px) {
  .filter-card .el-form-item {
    flex: 0 0 100%; /* 一行1个 */
  }
}

.table-card {
  border: 1px solid #ebeef5;
  width: 100%;
  box-sizing: border-box;
}

.rule-table {
  width: 100%;
  table-layout: fixed;
  max-width: 100% !important;
}

/* 控制表格容器宽度 */
.table-container {
  width: 100% !important;
  max-width: 100% !important;
}

.table-header-cell {
  background-color: #f8f9fb !important;
  color: #606266;
  font-weight: 600;
}

.time-col {
  display: flex;
  align-items: center;
  flex-direction: column;
  gap: 6px;
  color: #606266;
}

.time-text {
  white-space: nowrap;
}

.time-split {
  color: #c0c4cc;
}

.status-tag {
  min-width: 70px;
  text-align: center;
}

.pagination-container {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.total-text {
  color: #606266;
  font-size: 13px;
}

.wd-160 {
  width: 160px;
}

.wd-180 {
  width: 180px;
}

.wd-220 {
  width: 220px;
}

.wd-240 {
  width: 240px;
}

.unit-text {
  margin-left: 8px;
  color: #606266;
}

.busibar {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.rightcon {
  color: #909399;
  font-size: 12px;
}
</style>

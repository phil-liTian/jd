<template>
  <div class="tab-content level-system-layout">
    <!-- 左侧列表区域 -->
    <div class="left-panel">
      <!-- 搜索区域 -->
      <div class="search-section">
        <el-form :model="levelSearchForm" label-position="left" label-width="0">
          <div class="search-row">
            <el-input v-model="levelSearchForm.keyword" placeholder="搜索关键字" clearable class="search-input" />
            <el-select v-model="levelSearchForm.bizStatus" placeholder="请选择状态" clearable class="status-select">
              <el-option label="启用" value="1" />
              <el-option label="禁用" value="2" />
            </el-select>
            <el-button type="primary" @click="handleLevelSearch" icon="Search">查询</el-button>
          </div>
        </el-form>
      </div>

      <!-- 操作按钮 -->
      <div class="action-section" v-if="!isViewMode">
        <el-button type="primary" @click="handleCreateLevelSystem" icon="Plus">新建体系</el-button>
      </div>

      <!-- 列表表格 -->
      <div class="table-section">
        <el-table :data="levelTableData.data" stripe border highlight-current-row height="100%" :show-header="false">
          <el-table-column prop="name" min-width="200" show-overflow-tooltip>
            <template #default="{ row }">
              <div class="table-cell-content">
                <div class="cell-title">{{ row.benefitName[getLocalesKey()] }}</div>
                <div class="cell-subtitle">体系ID: {{ row.benefitNo }}</div>
                <div class="cell-subtitle">修改时间: {{ row.updateTime }}</div>
                <div class="cell-subtitle">修改人: {{ row.updator }}</div>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="bizStatus" width="70">
            <template #default="{ row }">
              <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'" size="small">
                {{ row.bizStatus === 1 ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column width="100" fixed="right">
            <template #default="{ row }">
              <el-button size="small" type="primary" link @click="handleEditLevelSystem(row)">{{ isViewMode ? '查看' : '编辑' }}</el-button>
              <el-button type="warning" link @click="handleToggleNumberStatus(row)" size="small" v-if="!isViewMode">
                {{ row.bizStatus === 1 ? '禁用' : '启用' }}
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 右侧详情/编辑区域 -->
    <div class="right-panel">
      <div v-if="!selectedLevelSystem" class="placeholder">
        <el-empty description="请选择权益方案" />
      </div>

      <div v-else class="edit-form">
        <h3>权益方案{{ isViewMode ? '查看' : '编辑' }}</h3>
        <el-tabs v-model="activeLevelTab" class="level-sub-tabs">
          <!-- 基础信息 tab -->
          <el-tab-pane label="方案基本信息" name="basic">
            <BasicInfoTab
              ref="basicInfoTabRef"
              :form-data="levelSystemForm"
              :is-view-mode="isViewMode"
              :had-version="formData.hadVersion"
              :plan-scope-unified="planScopeUnified"
              :business-scope-options="businessScopeOptions"
              :business-subject-type="businessSubjectType"
              :business-subject-options="businessSubjectOptions"
              :subject-loading="subjectLoading"
              :original-data="originalData"
              @save="handleSaveBasicInfo"
              @cancel="cancelEditLevelSystem"
            />
          </el-tab-pane>

          <!-- 权益授权主体绑定 tab -->
          <el-tab-pane label="权益授权主体绑定" name="binding">
            <AuthorizationBindingTab :is-view-mode="isViewMode" :selected-level-system="selectedLevelSystem" />
          </el-tab-pane>

          <!-- 权益分层方式 tab -->
          <el-tab-pane label="权益分层方式" name="layer">
            <LayerMethodTab :is-view-mode="isViewMode" :selected-level-system="selectedLevelSystem" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>

    <!-- 新建权益弹框 -->
    <AddEquityDialog v-model="levelSystemDialogVisible" :formData="levelSystemForm" :businessScopeOptions="businessScopeOptions" :scope-unified-plan="planScopeUnified" @confirm="handleCreateSuccess" @cancel="handleLevelSystemDialogClose" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { getModelList, listBenefit, draftListBenefit, toggleStatusBenefit, updateBenefit} from '@/api/loyalty'
import { getSelectDataCustActions } from '@/api/customer'
import { DEFAULT_SCOPE_TYPE, isScopeUnified } from '@/utils/scope'
import AddEquityDialog from './AddEquityDialog.vue'
import BasicInfoTab from './tabs/BasicInfoTab.vue'
import AuthorizationBindingTab from './tabs/AuthorizationBindingTab.vue'
import LayerMethodTab from './tabs/LayerMethodTab.vue'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface ModelItem {
  id: string
  tableName: I18nValue
  tableCode: string
}

interface CustomerPlanItem {
  progId: string
  progName: I18nValue
  progCode: string
}

interface BusinessGroup {
  id: string
  name: string
}

interface LevelSystemForm {
  benefitName: I18nValue
  benefitDisplayName: I18nValue
  benefitDesc: I18nValue
  benefitNo: string
  bizStatus?: number
  poolSource?: string
  poolName?: I18nValue
}

interface LevelSystemFormData extends LevelSystemForm {
  id: string
  businessSubject: string
  poolId: string
  scopeType?: string
  businessGroupIds?: string[]
  bizSubjectSource?: number
}

interface LevelSearchForm {
  keyword: string
  bizStatus: string
}

interface LevelTableData {
  pageIndex: number
  pageSize: number
  totalCount: number
  data: any[]
}

interface ParentFormData {
  progName: I18nValue
  progDesc: I18nValue
  id?: string
  hadVersion?: boolean
  scopeUnified?: string
}

const route = useRoute()
// 所属计划为「业务适用范围统一设置」：隐藏范围配置区，创建/编辑一律走「同忠诚度计划」分支
const planScopeUnified = computed(() => isScopeUnified(props.formData.scopeUnified))

const props = defineProps<{
  formData: ParentFormData
  isViewMode: boolean
  businessScopeOptions: BusinessScopeOption[]
}>()

const emit = defineEmits<{
  (e: 'createLevelSystem', data: any): void
  (e: 'updateLevelSystem', data: any): void
  (e: 'toggleLevelStatus', data: any): void
  (e: 'deleteLevelSystem', data: any): void
}>()

const levelSystemDialogVisible = ref(false)
const levelLoading = ref(false)
const levelSystemFormRef = ref<any>(null)
const selectedLevelSystem = ref<any>(null)
const activeLevelTab = ref('basic')
const activeActionTab = ref('lifecycle')
const businessSubjectType = ref('1')
const basicInfoTabRef = ref<any>(null)
const subjectLoading = ref(false)
const businessSubjectOptions = ref<any[]>([])
const originalData = ref<(ModelItem | CustomerPlanItem)[]>([])

// 业务项目组相关数据
const selectedGroupsInfo = ref<BusinessGroup[]>([])

// 表单数据
const levelSystemForm = reactive<LevelSystemFormData>({
  benefitName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  benefitDisplayName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  benefitDesc: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  benefitNo: '',
  businessSubject: '',
  poolId: '',
  scopeType: DEFAULT_SCOPE_TYPE,
  bizSubjectSource: undefined,
  bizStatus: undefined,
  id: ''
})

// 搜索表单
const levelSearchForm = reactive<LevelSearchForm>({
  keyword: '',
  bizStatus: ''
})

// 表格数据
const levelTableData = reactive<LevelTableData>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: []
})

// 表单规则
const levelSystemRules = {
  benefitName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入权益体系名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  businessSubject: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!levelSystemForm.businessSubject) {
          callback(new Error('请选择业务主体'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ],
  poolId: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!levelSystemForm.poolId) {
          callback(new Error('请选择业务适用范围'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
}

// 获取权益体系列表
const getLevelSystemList = async () => {
  levelLoading.value = true
  try {
    const params = {
      keyword: levelSearchForm.keyword,
      bizStatus: levelSearchForm.bizStatus,
      pageIndex: levelTableData.pageIndex,
      pageSize: levelTableData.pageSize,
      progId: route.query.progId,
      langCode: getLocalesKey()
    }
    let response
    if (props.isViewMode) {
      response = await listBenefit(params)
    } else {
      response = await draftListBenefit(params)
    }
    levelTableData.data = response.data.data || []
    levelTableData.totalCount = response.data.totalCount || 0
  } catch (error) {
    console.error('获取数值账户列表失败:', error)
    levelTableData.data = []
    levelTableData.totalCount = 0
  } finally {
    levelLoading.value = false
  }
}

// 切换权益体系状态
const handleToggleNumberStatus = async (row: any) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'

  try {
    await ElMessageBox.confirm(`确定要${action}权益体系"${row.benefitName[getLocalesKey()]}"吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const params = {
      id: row.id,
      bizStatus: newStatus,
      progId: route.query.progId
    }

    const response = await toggleStatusBenefit(params)
    if (response.bizCode === 1) {
      ElMessage.success(`${action}成功`)

      // 刷新列表
      getLevelSystemList()
    }
  } catch (error) {
    // 用户取消操作或请求失败
    console.log('操作已取消或失败')
  }
}

// 处理数值账户搜索
const handleLevelSearch = () => {
  levelTableData.pageIndex = 1
  getLevelSystemList()
}

// 处理数值账户分页
const handleLevelPagination = (e: any) => {
  levelTableData.pageIndex = e.page
  levelTableData.pageSize = e.limit
  getLevelSystemList()
}

// 新建数值账户
const handleCreateLevelSystem = () => {
  // 重置表单数据
  Object.assign(levelSystemForm, {
    benefitName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDisplayName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    poolSource: '',
    benefitNo: ''
  })
  
  // 重置业务主体和业务适用范围数据
  levelSystemForm.businessSubject = ''
  levelSystemForm.poolId = ''
  levelSystemForm.scopeType = DEFAULT_SCOPE_TYPE
  businessSubjectType.value = '1'
  
  // 新建时默认选中第一条业务适用范围
  if (props.businessScopeOptions && props.businessScopeOptions.length > 0) {
    levelSystemForm.poolId = String(props.businessScopeOptions[0].value)
  }

  levelSystemDialogVisible.value = true
}

// 编辑权益方案
const handleEditLevelSystem = async (row: any) => {
  // 设置选中行
  selectedLevelSystem.value = row
  
  // 将row数据填充到表单中
  levelSystemForm.id = row.id
  levelSystemForm.benefitName = row.benefitName
  levelSystemForm.benefitDesc = row.benefitDesc
  levelSystemForm.benefitDisplayName = row.benefitDisplayName
  levelSystemForm.benefitNo = row.benefitNo
  
  // 处理业务主体相关的字段
  if (row.bizSubjectSource) {
    levelSystemForm.bizSubjectSource = row.bizSubjectSource
  }
  if (row.bizSubjectId) {
    levelSystemForm.businessSubject = row.bizSubjectId
  }

  // 设置业务适用范围来源（1=同忠诚度计划 2=自定义），决定子组件是否展示业务池选择
  levelSystemForm.poolSource = row.poolSource
  // 回显范围类型（未回传时按项目组处理）
  levelSystemForm.scopeType = row.scopeType || DEFAULT_SCOPE_TYPE

  // 回显业务适用范围：优先使用接口返回的 poolName，供子组件展示已选名称
  levelSystemForm.poolName = row.poolName

  // 设置业务适用范围
  if (row.poolId) {
    // 如果已有值，使用原有值，确保转换为字符串类型
    levelSystemForm.poolId = String(row.poolId)
  } else {
    // 如果是新建或没有值，不设置默认值，让用户手动选择
    levelSystemForm.poolId = ''
  }

  // 重置 tab 到第一个
  activeLevelTab.value = 'basic'
}

const handleCreateSuccess = () => {
  getLevelSystemList() // 或者其他获取列表的方法
}

// 切换业务主体类型时加载数据
const handleSubjectTypeChange = (type: string) => {
  // 确保类型是 '1' 或 '2'
  const validatedType = type === '1' ? '1' : '2'
  businessSubjectType.value = validatedType as '1' | '2'
  // 重置业务主体选择
  levelSystemForm.businessSubject = ''
  // 加载对应类型的数据
  const subjectType = validatedType === '2' ? 'dataModel' : 'customerPlan'
  loadSubjectOptions(subjectType)
}

// 加载业务主体选项
const loadSubjectOptions = async (type: 'dataModel' | 'customerPlan') => {
  subjectLoading.value = true
  try {
    let data: any[] = []
    if (type === 'dataModel') {
      // 调用getModelList接口
      const response = await getModelList({})
      data = response.data || []
      originalData.value = [...data]
      // 转换为下拉选项格式
      businessSubjectOptions.value = data.map((item: ModelItem) => ({
        value: item.id,
        label: item.tableName[getLocalesKey()],
        code: item.tableCode
      }))
    } else {
      const response = await getSelectDataCustActions({})
      data = response.data || []
      originalData.value = [...data]
      // 转换为下拉选项格式
      businessSubjectOptions.value = data.map((item: CustomerPlanItem) => ({
        value: item.progId,
        label: item.progName[getLocalesKey()],
        code: item.progCode
      }))
    }
  } catch (error) {
    ElMessage.error(`获取${type === 'dataModel' ? '数据模型' : '客户方案'}列表失败`)
    businessSubjectOptions.value = []
    originalData.value = []
  } finally {
    subjectLoading.value = false
  }
}

// 根据ID获取选中项的完整信息
const getSelectedItemById = (id: string) => {
  return originalData.value.find((item) => {
    if (businessSubjectType.value === '2') {
      return (item as ModelItem).id === id
    } else {
      return (item as CustomerPlanItem).progId === id
    }
  }) as ModelItem | CustomerPlanItem | undefined
}

// 模糊搜索方法
const remoteMethod = (query: string) => {
  if (query) {
    subjectLoading.value = true
    // 模拟异步请求，实际应用中这里应该调用API
    setTimeout(() => {
      const filteredOptions = businessSubjectOptions.value.filter((item) => item.label.toLowerCase().includes(query.toLowerCase()))
      subjectLoading.value = false
    }, 200)
  } else {
    // 重新加载所有选项 - 修正这里
    const subjectType = businessSubjectType.value === '2' ? 'dataModel' : 'customerPlan'
    loadSubjectOptions(subjectType)
  }
}

// 处理业务适用范围变化
const handleBusinessScopeChange = (value: string) => {
  if (value !== 'specific') {
    if (levelSystemForm.businessGroupIds) {
      levelSystemForm.businessGroupIds = []
    }
    selectedGroupsInfo.value = []
  }
}

// 处理业务适用范围清空
const handleBusinessScopeClear = () => {
  if (levelSystemForm.businessGroupIds) {
    levelSystemForm.businessGroupIds = []
  }
  selectedGroupsInfo.value = []
}

// 获取业务适用范围文本
const getBusinessScopeText = (value: string) => {
  // 确保value是字符串类型，处理数字1转换为字符串'1'
  const stringValue = String(value)
  const option = props.businessScopeOptions.find((item) => item.value === stringValue)
  return option?.label || '--'
}

// 保存权益体系
const saveLevelSystem = async () => {
  try {
    // 表单验证 - 验证所有字段包括业务主体和业务适用范围
    await levelSystemFormRef.value.validate()

    // 构建保存数据
    const saveData = {
      id: selectedLevelSystem.value.id,
      benefitName: levelSystemForm.benefitName,
      benefitDesc: levelSystemForm.benefitDesc,
      benefitNo: levelSystemForm.benefitNo,
      bizSubjectSource: Number(businessSubjectType.value),
      bizSubjectId: levelSystemForm.businessSubject,
      poolId: levelSystemForm.poolId,
      bizStatus: selectedLevelSystem.value.bizStatus || 1
    }

    // 调用更新接口
    await updateBenefit(saveData)

    ElMessage.success('保存成功')

    // 刷新列表
    getLevelSystemList()
  } catch (error) {
    console.error('保存失败:', error)
    if (error !== false) { // 如果不是表单验证错误
      ElMessage.error('保存失败，请重试')
    }
  }
}

// 保存权益体系基础信息后的处理：刷新列表并同步当前选中行，避免再次编辑时回显旧数据
const handleSaveBasicInfo = async () => {
  // 刷新左侧列表，确保列表展示最新数据
  await getLevelSystemList()
  // 用刷新后的最新行数据同步当前选中行，保证再次点击编辑时读取的是更新后的内容
  if (selectedLevelSystem.value) {
    const updatedRow = levelTableData.data.find((item: any) => item.id === selectedLevelSystem.value.id)
    if (updatedRow) {
      selectedLevelSystem.value = updatedRow
    }
  }
}

// 取消编辑
const cancelEditLevelSystem = () => {
  selectedLevelSystem.value = null
}

// 关闭对话框
const handleLevelSystemDialogClose = () => {
  levelSystemDialogVisible.value = false
}

// 计算属性：获取选中的数据模型ID
const getSelectedModelId = computed(() => {
  const selectedItem = getSelectedItemById(levelSystemForm.businessSubject)
  return selectedItem && 'id' in selectedItem ? selectedItem.id : ''
})

// 计算属性：获取选中的客户方案ID
const getSelectedCustomerPlanId = computed(() => {
  const selectedItem = getSelectedItemById(levelSystemForm.businessSubject)
  return selectedItem && 'progId' in selectedItem ? selectedItem.progId : ''
})

defineExpose({
  loadData: getLevelSystemList
})
</script>

<style scoped>
.level-system-layout {
  display: flex;
  height: calc(100vh - 300px);
  min-height: 500px;
}

.left-panel {
  width: 470px;
  padding-right: 20px;
  border-right: 1px solid #ebeef5;
  display: flex;
  flex-direction: column;
}

.right-panel {
  flex: 1;
  padding-left: 20px;
  display: flex;
  flex-direction: column;
  min-width: 0;
}

.search-section {
  background: #f8f9fa;
  padding: 16px;
  border-radius: 4px;
  margin-bottom: 16px;
}

.search-row {
  display: flex;
  gap: 12px;
  align-items: center;
}

.search-input {
  flex: 1;
}

.status-select {
  width: 120px;
}

.action-section {
  margin-bottom: 16px;
}

.table-section {
  flex: 1;
  overflow: auto;
}

.table-cell-content .cell-title {
  font-weight: 500;
  color: #303133;
  margin-bottom: 4px;
}

.table-cell-content .cell-subtitle {
  font-size: 12px;
  color: #909399;
}

.pagination-section {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}

.placeholder {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}

.edit-form {
  flex: 1;
  overflow-y: auto;
}

.quick-options {
  display: flex;
  gap: 12px;
}

.quick-options .el-button {
  padding: 8px 16px;
}

.level-sub-tabs {
  margin-top: 20px;
}

.level-basic-form {
  padding: 20px 0;
}

.action-sub-tabs {
  margin-top: 16px;
}

.action-table-container {
  padding: 20px 0;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.more-settings h4 {
  margin-bottom: 16px;
  color: #606266;
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 8px;
}

.deduction-priority-list {
  width: 100%;
}

.priority-item {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
  padding: 12px;
  background-color: #f8f9fa;
  border-radius: 4px;
}

.priority-item.first-item {
  background-color: #e8f4ff;
}

.priority-label {
  width: 120px;
  font-weight: 500;
}

.field-select,
.order-select {
  width: 120px;
}

.negative-checkbox {
  margin-left: 12px;
}

.delete-btn {
  margin-left: 12px;
  padding: 0;
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.add-priority-btn {
  margin-top: 8px;
}

.business-scope-container {
  margin-top: 5px;
}

.business-subject-container {
  width: 100%;
}

.tip-text {
  font-size: 12px;
  color: #909399;
  margin-bottom: 8px;
}

.subject-type-buttons {
  margin-bottom: 8px;
  display: flex;
  gap: 8px;
}

.warning-text {
  font-size: 12px;
  color: #e6a23c;
  margin-top: 8px;
}

.select-with-id {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-top: 8px;
}

.selected-id-display-inline {
  padding: 0 10px;
  background-color: #f0f9ff;
  border: 1px solid #b3d8ff;
  border-radius: 4px;
  font-size: 12px;
  color: #409eff;
  word-break: break-all;
}
</style>

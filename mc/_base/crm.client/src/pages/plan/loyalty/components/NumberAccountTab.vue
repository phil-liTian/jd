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
        <el-button type="primary" @click="handleCreateLevelSystem" icon="Plus">新建数值账户</el-button>
      </div>

      <!-- 列表表格 -->
      <div class="table-section">
        <el-table :data="levelTableData.data" stripe border highlight-current-row height="100%" :show-header="false">
          <el-table-column prop="name" min-width="180" show-overflow-tooltip>
            <template #default="{ row }">
              <div class="table-cell-content">
                <div class="cell-title">{{ row.accountName[getLocalesKey()] }}</div>
                <div class="cell-subtitle">账户ID: {{ row.accountNo }}</div>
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

      <!-- 分页 -->
      <div class="pagination-section">
        <pagination v-model:page="levelTableData.pageIndex" v-model:limit="levelTableData.pageSize" :total="levelTableData.totalCount" @pagination="handleLevelPagination" />
      </div>
    </div>

    <!-- 右侧详情/编辑区域 -->
    <div class="right-panel">
      <div v-if="!selectedLevelSystem" class="placeholder">
        <el-empty description="请选择数值账户" />
      </div>

      <div v-else class="edit-form">
        <h3>数值账户{{ isViewMode ? '查看' : '编辑' }}</h3>
        <el-tabs v-model="activeLevelTab" class="level-sub-tabs">
          <!-- 账户基础配置 tab -->
          <el-tab-pane label="账户基础配置" name="basic">
            <el-form ref="levelSystemFormRef" :model="levelSystemForm" :rules="levelSystemRules" label-width="120px" class="level-basic-form">
              <el-form-item label="账户ID" prop="accountNo">
                <span>{{ levelSystemForm.accountNo }}</span>
              </el-form-item>

              <el-form-item label="账户名称" prop="accountName">
                <el-input-i18n v-model="levelSystemForm.accountName" placeholder="请输入数值账户名称" :disabled="isViewMode"/>
              </el-form-item>

              <el-form-item label="账户类型" prop="accountUnit">
                <el-input-i18n v-model="levelSystemForm.accountUnit" placeholder="请输入账户类型" :disabled="isViewMode"/>
              </el-form-item>

              <el-form-item label="账户描述" prop="accountDesc">
                <el-input-i18n v-model="levelSystemForm.accountDesc" type="textarea" :rows="4" placeholder="请输入体系描述" :disabled="isViewMode"/>
              </el-form-item>

              <!-- 计划为「统一设置」时整块隐藏：子体系一律跟随计划范围，不展示也不提交自定义范围 -->
              <el-form-item v-if="!planScopeUnified" label="业务适用范围" prop="poolSource">
                <div class="business-scope-container">
                  <div class="toggle-buttons">
                    <el-button :type="levelSystemForm.poolSource === 1 ? 'primary' : 'default'" size="small" :disabled="isViewMode || formData.hadVersion" @click="handlePoolSourceChange(1)"> 同忠诚度计划 </el-button>
                    <el-button :type="levelSystemForm.poolSource === 2 ? 'primary' : 'default'" size="small" :disabled="isViewMode || formData.hadVersion" @click="handlePoolSourceChange(2)"> 自定义 </el-button>
                  </div>

                  <ScopeSelector
                    v-if="levelSystemForm.poolSource === 2"
                    v-model:scope-type="levelSystemForm.scopeType"
                    v-model:scope-id="levelSystemForm.poolId"
                    v-model:scope-name="selectedBusinessScopeName"
                    :disabled="isViewMode || formData.hadVersion"
                    style="margin-top: 8px"
                  />
                </div>
              </el-form-item>

              <!-- 更多设置配置 -->
              <div class="more-settings">
                <h4>更多设置</h4>

                <el-form-item label="数值精度" prop="digitsPrecision">
                  <el-select v-model="levelSystemForm.digitsPrecision" placeholder="请选择数值精度" class="wd-320" :disabled="isViewMode">
                    <el-option v-for="item in precisionOptions" :key="item.value" :label="item.label" :value="item.value" />
                  </el-select>
                </el-form-item>

                <el-form-item label="舍入方法" prop="roundingType">
                  <el-select v-model="levelSystemForm.roundingType" placeholder="请选择舍入方法" class="wd-320" :disabled="isViewMode">
                    <el-option v-for="item in roundingMethodOptions" :key="item.value" :label="item.label" :value="item.value" />
                  </el-select>
                </el-form-item>

                <el-form-item label="扣除优先级" required>
                  <div class="deduction-priority-list">
                    <div v-for="(item, index) in levelSystemForm.valueDeductionRules" :key="index" class="priority-item" :class="{ 'first-item': index === 0 }">
                      <span class="priority-label">{{ item.priorityLabel }}</span>
                      <el-select v-model="item.field" placeholder="请选择字段" class="field-select" :disabled="item.isFixed" @change="(val) => handleFieldChange(val, index)">
                        <el-option v-for="option in getAvailableFieldOptions(index)" :key="option.value" :label="option.label" :value="option.value" />
                      </el-select>
                      <el-select v-model="item.order" placeholder="请选择顺序" class="order-select" :disabled="item.isFixed">
                        <el-option v-for="option in getOrderOptions(item.field)" :key="option.value" :label="option.label" :value="option.value" />
                      </el-select>
                      <!-- 第一条添加"的积分"文本 -->
                      <span v-if="index === 0" class="integral-text">的积分</span>
                      <el-button v-if="index > 0" type="danger" link @click="removeDeductionPriority(index)" class="delete-btn">
                        <el-icon><Delete /></el-icon>
                      </el-button>
                    </div>
                    <el-button type="primary" link @click="addDeductionPriority" class="add-priority-btn" :disabled="isViewMode"> + 添加条件 </el-button>
                  </div>
                </el-form-item>

                <!-- 是否支持负值作为独立一行 -->
                <el-form-item label="是否支持负值" prop="allowNegative">
                  <el-select v-model="levelSystemForm.allowNegative" placeholder="请选择是否支持负值" class="wd-320" :disabled="isViewMode">
                    <el-option label="是" value="1" />
                    <el-option label="否" value="0" />
                  </el-select>
                </el-form-item>
              </div>
              <el-form-item v-if="!isViewMode">
                <el-button type="primary" @click="saveLevelSystem">保存</el-button>
                <el-button @click="cancelEditLevelSystem">取消</el-button>
              </el-form-item>
            </el-form>
          </el-tab-pane>

          <!-- 账户业务动作管理 tab -->
          <el-tab-pane label="账户业务动作管理" name="actions">
            <el-tabs v-model="activeActionTab" class="action-sub-tabs">
              <!-- 账户生命周期业务动作管理 -->
              <el-tab-pane label="账户生命周期业务动作管理" name="lifecycle">
                <el-table :data="lifecycleActions" border stripe style="width: 100%; margin-top: 16px">
                  <el-table-column prop="actionName" label="业务动作名称" min-width="120" show-overflow-tooltip>
                    <template #default="{ row }">
                      {{ row.actionName[getLocalesKey()] }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="actionCode" label="动作code" min-width="80" show-overflow-tooltip />
                  <el-table-column label="预置/自定义" width="150">
                    <template #default="{ row }">
                      <el-tag :type="row.actionType === 1 ? 'success' : 'warning'">
                        {{ row.actionType === 1 ? '预置' : '自定义' }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column prop="updateTime" label="最后修改" width="160" />
                  <el-table-column label="启用状态" width="100">
                    <template #default="{ row }">
                      <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'" size="small">
                        {{ row.bizStatus === 1 ? '启用' : '禁用' }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="150" fixed="right" v-if="!isViewMode">
                    <template #default="{ row }">
                      <el-button type="warning" link @click.stop="TogglecycleNumberStatus(row)" size="small" v-if="!isViewMode">
                        {{ row.bizStatus === 2 ? '启用' : '禁用' }}
                      </el-button>
                    </template>
                  </el-table-column>
                </el-table>

                <pagination
                  v-model:page="lifecyclePagination.pageIndex"
                  v-model:limit="lifecyclePagination.pageSize"
                  :total="lifecyclePagination.totalCount"
                  @pagination="handleLifecyclePagination"
                  style="margin-top: 16px; justify-content: flex-end"
                />
              </el-tab-pane>

              <!-- 数值账户变动业务动作管理 -->
              <el-tab-pane label="账户交易业务动作管理" name="levelChange">
                <el-table :data="levelChangeActions" border stripe style="width: 100%; margin-top: 16px">
                  <el-table-column prop="actionName" label="业务动作名称" min-width="120" show-overflow-tooltip>
                    <template #default="{ row }">
                      {{ row.actionName[getLocalesKey()] }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="actionCode" label="动作code" min-width="80" show-overflow-tooltip />
                  <el-table-column label="预置/自定义" width="150">
                    <template #default="{ row }">
                      <el-tag :type="row.actionType === 1 ? 'success' : 'warning'">
                        {{ row.actionType === 1 ? '预置' : '自定义' }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column prop="updateTime" label="最后修改" width="160" />
                  <el-table-column label="启用状态" width="100">
                    <template #default="{ row }">
                      <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'" size="small">
                        {{ row.bizStatus === 1 ? '启用' : '禁用' }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="150" fixed="right" v-if="!isViewMode">
                    <template #default="{ row }">
                      <el-button type="warning" link @click.stop="TogglecycleNumberStatus(row)" size="small" v-if="!isViewMode">
                        {{ row.bizStatus === 2 ? '启用' : '禁用' }}
                      </el-button>
                    </template>
                  </el-table-column>
                </el-table>

                <pagination
                  v-model:page="levelChangePagination.pageIndex"
                  v-model:limit="levelChangePagination.pageSize"
                  :total="levelChangePagination.totalCount"
                  @pagination="handleLevelChangePagination"
                  style="margin-top: 16px; justify-content: flex-end"
                />
              </el-tab-pane>
            </el-tabs>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>

    <!-- 新建数值账户弹框 -->
    <AddNumberDialog v-model="levelSystemDialogVisible" :formData="levelSystemForm" :scope-unified-plan="planScopeUnified" @confirm="handleCreateSuccess" @cancel="handleLevelSystemDialogClose" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { DEFAULT_SCOPE_TYPE, isScopeUnified } from '@/utils/scope'
import {
  getVAlist,
  draftListVASetting,
  toggleStatusVASetting,
  toggleActiconSetting,
  draftDetailVASetting,
  getVADetail,
  updateVASetting,
  cycleActionVASetting,
  draftcleActionVASetting,
  transactionVASetting,
  drafttransactionVASetting
} from '@/api/loyalty'
import AddNumberDialog from './AddNumberDialog.vue'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface BusinessAction {
  id: string
  actionName: string
  actionCode: string
  actionType: 1
  updateTime: string
  bizStatus: 2 | 1
}

interface DeductionPriorityItem {
  priorityLabel: string
  field: string
  order: string
  allowNegative: number
  isFixed?: boolean
  ruleType?: number
  rulePriority?: number
  rank?: number
}

interface LevelSystemForm {
  accountName: I18nValue
  accountDesc: I18nValue
  accountNo: string
  poolSource?: number
  poolId?: string
  scopeType?: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，默认项目组
  digitsPrecision: string
  roundingType?: string
  valueDeductionRules: DeductionPriorityItem[]
  allowNegative: string
  bizStatus?: string
  accountUnit?: I18nValue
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

interface LifecyclePagination {
  pageIndex: number
  pageSize: number
  totalCount: number
}

interface LevelChangePagination {
  pageIndex: number
  pageSize: number
  totalCount: number
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  poolId?: string
  hadVersion: boolean
  id?: string
  scopeUnified?: string
}

const route = useRoute()
const props = defineProps<{
  formData: FormData
  isViewMode: boolean
  businessScopeOptions: BusinessScopeOption[]
}>()

// 所属计划为「业务适用范围统一设置」：隐藏范围配置区，创建/编辑一律走「同忠诚度计划」分支
const planScopeUnified = computed(() => isScopeUnified(props.formData.scopeUnified))

const emit = defineEmits<{
  (e: 'createLevelSystem', data: any): void
  (e: 'updateLevelSystem', data: any): void
  (e: 'toggleLevelStatus', data: any): void
  (e: 'deleteLevelSystem', data: any): void
}>()

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

const levelSystemDialogVisible = ref(false)
const levelLoading = ref(false)
const levelSystemFormRef = ref<any>(null)
const selectedLevelSystem = ref<any>(null)
const activeLevelTab = ref('basic')
const activeActionTab = ref('lifecycle')

// 数值精度选项
const precisionOptions = [
  { label: '小数点后0位小数', value: '0' },
  { label: '小数点后1位小数', value: '1' },
  { label: '小数点后2位小数', value: '2' },
  { label: '小数点后3位小数', value: '3' }
]

// 舍入方法选项
const roundingMethodOptions = [
  { label: '四舍五入', value: '1' },
  { label: '向0取整', value: '2' },
  { label: '背0取整', value: '3' },
  { label: '向正无穷取整', value: '4' },
  { label: '向负无穷取整', value: '5' },
  { label: '银行家舍入法', value: '6' }
]

// 扣除字段选项
const deductionFieldOptions = [
  { label: '过期时间', value: 'expireTime' },
  { label: '发放时间', value: 'issueTime' }
]

// 排序选项根据字段变化
const getOrderOptions = (field: string) => {
  if (field === 'expireTime') {
    return [
      { label: '更早', value: 'earlier' },
      { label: '更晚', value: 'later' }
    ]
  } else if (field === 'issueTime') {
    return [
      { label: '更早', value: 'earlier' },
      { label: '更晚', value: 'later' }
    ]
  }
  return []
}

// 表单数据
const levelSystemForm = reactive<LevelSystemForm>({
  accountName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  accountDesc: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  accountUnit: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  accountNo: '',
  poolSource: 1,
  allowNegative: '0',
  digitsPrecision: '',
  roundingType: '',
  valueDeductionRules: [
    {
      priorityLabel: '优先扣除',
      field: 'expireTime',
      order: 'earlier',
      allowNegative: 1,
      isFixed: true,
      ruleType: 1,
      rulePriority: 1,
      rank: 1
    }
  ]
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

// 生命周期动作相关数据
const lifecycleActions = ref([])

const lifecyclePagination = reactive<LifecyclePagination>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 2
})

// 层级变动动作相关数据
const levelChangeActions = ref([])

const levelChangePagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 2
})

// 表单规则
const levelSystemRules = {
  name: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入体系名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  accountUnit: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入账户类型'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  poolSource: [{ required: true, message: '请选择业务适用范围', trigger: 'change' }],
  digitsPrecision: [{ required: true, message: '请选择数值精度', trigger: 'change' }],
  roundingType: [{ required: true, message: '请选择舍入方法', trigger: 'change' }]
}

const getRuleTypeByField = (field: string) => {
  const typeMap: Record<string, number> = {
    expireTime: 1, // 过期时间对应规则类型1
    issueTime: 2 // 发放时间对应规则类型2
  }
  return typeMap[field] || 1
}

// 获取数值账户列表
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
      response = await getVAlist(params)
    } else {
      response = await draftListVASetting(params)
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

// 处理数值账户搜索
const handleLevelSearch = () => {
  levelTableData.pageIndex = 1
  getLevelSystemList() // 调用获取数据方法
}

// 处理数值账户分页
const handleLevelPagination = (e: any) => {
  levelTableData.pageIndex = e.page
  levelTableData.pageSize = e.limit
  getLevelSystemList() // 调用获取数据方法
}

// 新建数值账户
const handleCreateLevelSystem = () => {
  // 重置表单数据
  Object.assign(levelSystemForm, {
    accountName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    accountUnit: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    accountDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    poolSource: '',
    poolId: '',
    scopeType: DEFAULT_SCOPE_TYPE,
    accountNo: '',
    digitsPrecision: '0', // 默认值
    roundingType: '1', // 默认值
    allowNegative: '0', // 默认值
    valueDeductionRules: [
      {
        priorityLabel: '优先扣除',
        field: 'expireTime',
        order: 'earlier',
        allowNegative: 1,
        isFixed: true,
        ruleType: 1,
        rulePriority: 1,
        rank: 1
      }
    ]
  })

  levelSystemDialogVisible.value = true
}

// 编辑数值账户
const handleEditLevelSystem = async (row: any) => {
  let response
  const params = {
    id: row.id,
    progId: route.query.progId
  }
  if (props.isViewMode) {
    // 查看模式下调用正式详情接口
    response = await getVADetail(params)
  } else {
    // 编辑模式下调用草稿详情接口
    response = await draftDetailVASetting(params)
  }

  if (response.bizCode === 1 && response.data) {
    Object.assign(levelSystemForm, {
      ...response.data,
      digitsPrecision: String(response.data.digitsPrecision),
      roundingType: String(response.data.roundingType),
      allowNegative: response.data.allowNegative === 1 ? '1' : '0',
      valueDeductionRules: formatDeductionRules(response.data.valueDeductionRules)
    })
    // 范围类型兼容：未回传时按项目组处理
    levelSystemForm.scopeType = response.data.scopeType || DEFAULT_SCOPE_TYPE

    // 设置业务适用范围名称回显（用于自定义模式）
    if (response.data.poolSource === 2 && response.data.poolId) {
      selectedBusinessScopeName.value = response.data.poolName?.[getLocalesKey()] || response.data.poolName?.zh_CN || ''
    } else {
      selectedBusinessScopeName.value = ''
    }

    // 重置 tab 到第一个
    activeLevelTab.value = 'basic'
    activeActionTab.value = 'lifecycle'

    // 设置选中行
    selectedLevelSystem.value = response.data
  }
}

// 获取生命周期动作列表
const getLifecycleActions = async () => {
  try {
    const params = {
      progId: route.query.progId,
      valueAccountSettingId: selectedLevelSystem.value.id,
      pageIndex: lifecyclePagination.pageIndex,
      pageSize: lifecyclePagination.pageSize
    }

    let response
    if (props.isViewMode) {
      response = await cycleActionVASetting(params) // 查看模式下调用
    } else {
      response = await draftcleActionVASetting(params) // 编辑模式下调用
    }

    if (response.bizCode === 1) {
      lifecycleActions.value = response.data.data || []
      lifecyclePagination.totalCount = response.data.totalCount || 0
    }
  } catch (error) {
    console.error('获取生命周期动作列表失败:', error)
    lifecycleActions.value = []
    lifecyclePagination.totalCount = 0
  }
}

// 获取层级变动动作列表
const getLevelChangeActions = async () => {
  try {
    const params = {
      progId: route.query.progId,
      valueAccountSettingId: selectedLevelSystem.value.id,
      pageIndex: levelChangePagination.pageIndex,
      pageSize: levelChangePagination.pageSize
    }

    let response
    if (props.isViewMode) {
      response = await transactionVASetting(params) // 查看模式下调用
    } else {
      response = await drafttransactionVASetting(params) // 编辑模式下调用
    }

    if (response.bizCode === 1) {
      levelChangeActions.value = response.data.data || []
      levelChangePagination.totalCount = response.data.totalCount || 0
    }
  } catch (error) {
    console.error('获取层级变动动作列表失败:', error)
    levelChangeActions.value = []
    levelChangePagination.totalCount = 0
  }
}

// 格式化扣减规则数据
const formatDeductionRules = (rules: any[]) => {
  if (!rules || !Array.isArray(rules)) return []

  // 定义优先级标签映射
  const priorityLabels = ['优先扣除', '其次扣除', '再次扣除', '然后扣除', '最后扣除']

  return rules
    .sort((a, b) => a.rulePriority - b.rulePriority) // 按优先级排序
    .map((rule, index) => ({
      ...rule, // 保留原始数据，如id、rank等
      priorityLabel: priorityLabels[index] || `第${index + 1}优先`,
      field: getRuleFieldByType(rule.ruleType), // 根据规则类型映射字段
      order: getRuleOrder(rule.ruleType), // 根据规则类型映射顺序
      isFixed: true // 接口数据是固定的，不允许编辑
    }))
}

// 根据规则类型获取字段
const getRuleFieldByType = (ruleType: number) => {
  const fieldMap: Record<number, string> = {
    1: 'expireTime', // 假设1对应过期时间
    2: 'issueTime' // 假设2对应发放时间
    // 可根据实际业务规则添加更多映射
  }
  return fieldMap[ruleType] || 'expireTime'
}

// 根据规则类型获取排序方式
const getRuleOrder = (ruleType: number) => {
  // 可根据实际业务规则确定排序方式
  return ruleType === 1 ? 'earlier' : 'later'
}

// 切换数值账户状态
const handleToggleNumberStatus = (row: any) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'

  ElMessageBox.confirm(`确定要${action}数值账户"${row.accountName[getLocalesKey()]}"吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        // 调用API切换数值账户状态
        const params = {
          id: row.id,
          progId: route.query.progId,
          bizStatus: newStatus
        }
        const response = await toggleStatusVASetting(params)

        if (response.bizCode === 1) {
          row.bizStatus = newStatus
          emit('toggleLevelStatus', { row, newStatus })
          ElMessage.success(`${action}成功`)

          // 重新获取列表数据以确保状态同步
          await getLevelSystemList()
        }
      } catch (error) {
        console.error('切换数值账户状态失败:', error)
      }
    })
    .catch(() => {
      // 用户取消操作
    })
}

// 保存数值账户
const saveLevelSystem = async () => {
  try {
    const valid = await levelSystemFormRef.value?.validate()
    if (!valid) return

    // 计划为「统一设置」时，提交强制按「同忠诚度计划」分支（不携带自定义范围参数，后端按计划范围执行）
    const finalPoolSource = planScopeUnified.value ? 1 : levelSystemForm.poolSource

    // 准备发送到后端的数据，将表单格式转换回接口格式
    const submitData = {
      progId: route.query.progId,
      ...levelSystemForm,
      poolSource: finalPoolSource,
      poolId: finalPoolSource === 2 ? levelSystemForm.poolId : '',
      // 将数值精度从字符串转回数字
      digitsPrecision: Number(levelSystemForm.digitsPrecision),
      // 将舍入方法从字符串转回数字
      roundingType: Number(levelSystemForm.roundingType),
      // 将是否支持负值从字符串转回数字
      allowNegative: levelSystemForm.allowNegative === '1' ? 1 : 0,
      // 范围类型（同忠诚度计划分支不传，后端按原类型/项目组默认处理）
      scopeType: levelSystemForm.poolSource === 2 ? levelSystemForm.scopeType || DEFAULT_SCOPE_TYPE : undefined,
      // 转换扣减规则格式
      valueDeductionRules: levelSystemForm.valueDeductionRules.map((rule) => ({
        ruleType: rule.ruleType || getRuleTypeByField(rule.field),
        rulePriority: rule.rulePriority || 1,
        rank: rule.rank || 1
      }))
    }

    // 调用更新接口
    const response = await updateVASetting(submitData)

    if (response.bizCode === 1) {
      ElMessage.success('保存成功')
      // 重新获取列表数据以确保更新
      await getLevelSystemList()
      cancelEditLevelSystem()
    } else {
      ElMessage.error(`保存失败: ${response.msg}`)
    }
  } catch (error) {
    console.error('保存数值账户失败:', error)
  }
}

// 取消编辑数值账户
const cancelEditLevelSystem = () => {
  selectedLevelSystem.value = null
  selectedBusinessScopeName.value = ''
}

// 关闭新建数值账户弹框
const handleLevelSystemDialogClose = () => {
  levelSystemDialogVisible.value = false
  selectedBusinessScopeName.value = ''
  if (levelSystemFormRef.value) {
    levelSystemFormRef.value?.resetFields()
  }
}

// 处理生命周期分页
const handleLifecyclePagination = (e: any) => {
  lifecyclePagination.pageIndex = e.page
  lifecyclePagination.pageSize = e.limit
  getLifecycleActions()
}

// 处理数值账户分页
const handleLevelChangePagination = (e: any) => {
  levelChangePagination.pageIndex = e.page
  levelChangePagination.pageSize = e.limit
  getLevelChangeActions()
}

// 获取可用的字段选项（排除当前已选择的字段）
const getAvailableFieldOptions = (currentIndex: number) => {
  const usedFields = levelSystemForm.valueDeductionRules
    .filter((_, index) => index !== currentIndex)
    .map(rule => rule.field)
  return deductionFieldOptions.filter(option => !usedFields.includes(option.value))
}

// 处理字段变更
const handleFieldChange = (field: string, index: number) => {
  const rule = levelSystemForm.valueDeductionRules[index]
  rule.field = field
  rule.ruleType = getRuleTypeByField(field)
  rule.order = field === 'expireTime' ? 'earlier' : 'later'
}

// 添加扣除优先级项
const addDeductionPriority = () => {
  const nextIndex = levelSystemForm.valueDeductionRules.length
  const priorityLabels = ['优先扣除', '其次扣除', '再次扣除', '然后扣除', '最后扣除']
  
  // 检查是否所有字段都已被使用
  const usedFields = levelSystemForm.valueDeductionRules.map(rule => rule.field)
  const availableFields = deductionFieldOptions.filter(option => !usedFields.includes(option.value))
  
  if (availableFields.length === 0) {
    ElMessage.warning('所有字段都已被选择，无法添加更多条件')
    return
  }
  
  // 默认选择第一个可用字段
  const defaultField = availableFields[0].value
  const defaultOrder = defaultField === 'expireTime' ? 'earlier' : 'later'
  
  levelSystemForm.valueDeductionRules.push({
    priorityLabel: priorityLabels[nextIndex] || `第${nextIndex + 1}优先`,
    field: defaultField,
    order: defaultOrder,
    allowNegative: 1,
    // 添加接口所需的字段
    ruleType: getRuleTypeByField(defaultField), // 根据字段获取规则类型
    rulePriority: nextIndex + 1, // 规则优先级
    rank: nextIndex + 1 // 规则排序
  })
}

const handleCreateSuccess = () => {
  getLevelSystemList() // 或者其他获取列表的方法
}

// 删除扣除优先级项
const removeDeductionPriority = (index: number) => {
  levelSystemForm.valueDeductionRules.splice(index, 1)
}

// 切换业务适用范围类型（同忠诚度计划 / 自定义）
// 仅针对未发布过的草稿（!formData.hadVersion）允许修改类型
const handlePoolSourceChange = (source: number) => {
  // 已发布过或查看模式不允许修改类型
  if (props.formData.hadVersion || props.isViewMode) return

  // 类型未变化时无需处理
  if (levelSystemForm.poolSource === source) return

  levelSystemForm.poolSource = source

  if (source === 1) {
    // 切换为"同忠诚度计划"：清空自定义选择的项目
    levelSystemForm.poolId = ''
    levelSystemForm.scopeType = DEFAULT_SCOPE_TYPE
    selectedBusinessScopeName.value = ''
  }
}

//启用禁用业务动作
const TogglecycleNumberStatus = async (row: any) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'

  ElMessageBox.confirm(`确定要${action}业务动作吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        // 调用API切换数值账户状态
        const params = {
          subProgId: selectedLevelSystem.value.id,
          bizStatus: newStatus,
          actionCode: row.actionCode,
          progId: route.query.progId
        }

        const response = await toggleActiconSetting(params)

        if (response.bizCode === 1) {
          row.bizStatus = newStatus
          emit('toggleLevelStatus', { row, newStatus })
          ElMessage.success(`${action}成功`)

          if (activeLevelTab.value === 'actions') {
            if (activeActionTab.value === 'lifecycle') {
              await getLifecycleActions()
            } else if (activeActionTab.value === 'levelChange') {
              await getLevelChangeActions()
            }
          }
        } else {
          ElMessage.error(`${action}失败: ${response.msg}`)
        }
      } catch (error) {
        ElMessage.error(`${action}失败`)
      }
    })
    .catch(() => {
      // 用户取消操作
    })
}

watch(
  [activeLevelTab, activeActionTab],
  ([newLevelTab, newActionTab]) => {
    if (newLevelTab === 'actions') {
      if (newActionTab === 'lifecycle') {
        getLifecycleActions()
      } else if (newActionTab === 'levelChange') {
        getLevelChangeActions()
      }
    }
  },
  { immediate: true }
)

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
  width: 440px;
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
</style>

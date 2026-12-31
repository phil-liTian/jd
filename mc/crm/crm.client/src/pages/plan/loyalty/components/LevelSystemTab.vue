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
          <el-table-column prop="name" min-width="180" show-overflow-tooltip>
            <template #default="{ row }">
              <div class="table-cell-content">
                <div class="cell-title">{{ row.tierName[getLocalesKey()] }}</div>
                <div class="cell-subtitle">体系ID: {{ row.tierNo }}</div>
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
              <el-button size="small" type="primary" link @click.stop="handleEditLevelSystem(row)">{{ isViewMode?'查看':'编辑'}}</el-button>
              <el-button type="warning" link @click.stop="handleToggleLevelStatus(row)" size="small" v-if="!isViewMode">
                {{ row.bizStatus === 2 ? '启用' : '禁用' }}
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
        <el-empty description="请选择层级体系" />
      </div>

      <div v-else class="edit-form">
        <h3>层级体系{{isViewMode?'查看':'编辑'}}</h3>
        <el-tabs v-model="activeLevelTab" class="level-sub-tabs">
          <!-- 体系基础配置 tab -->
          <el-tab-pane label="体系基础配置" name="basic">
            <el-form ref="levelSystemFormRef" :model="levelSystemForm" :rules="levelSystemRules" label-width="120px" class="level-basic-form">
              <el-form-item label="体系ID" prop="tierNo">
                <span>{{ levelSystemForm.tierNo }}</span>
              </el-form-item>

              <el-form-item label="体系名称" prop="tierName">
                <el-input-i18n v-model="levelSystemForm.tierName" placeholder="请输入层级体系名称" :disabled="isViewMode" />
              </el-form-item>

              <el-form-item label="层级显示名称" prop="displayName">
                <el-input-i18n v-model="levelSystemForm.displayName" placeholder="请输入层级显示名称" :disabled="isViewMode" />
              </el-form-item>

              <el-form-item label="体系描述" prop="tierDesc">
                <el-input-i18n v-model="levelSystemForm.tierDesc" type="textarea" :rows="4" placeholder="请输入体系描述" :disabled="isViewMode" />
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
                    v-model:scope-name="selectedBusinessScopeNameEdit"
                    :disabled="isViewMode || formData.hadVersion"
                    style="margin-top: 8px"
                  />
                </div>
              </el-form-item>
              <el-form-item v-if="!isViewMode">
                <el-button type="primary" @click="saveLevelSystem">保存</el-button>
                <el-button @click="cancelEditLevelSystem">取消</el-button>
              </el-form-item>
            </el-form>
          </el-tab-pane>

          <!-- 层级体系业务动作管理 tab -->
          <el-tab-pane label="层级体系业务动作管理" name="actions">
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
                      <el-button type="warning" link @click.stop="TogglelifecycleStatus(row)" size="small">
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

              <!-- 账户层级变动业务动作管理 -->
              <el-tab-pane label="账户层级变动业务动作管理" name="levelChange">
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
                  <el-table-column label="操作" width="150" fixed="right">
                    <template #default="{ row }">
                      <el-button type="warning" link @click.stop="TogglelifecycleStatus(row)" size="small" v-if="!isViewMode">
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

    <!-- 新建层级体系弹框 -->
    <el-dialog v-model="levelSystemDialogVisible" title="新建层级体系" width="600px" @close="handleLevelSystemDialogClose">
      <el-form ref="levelSystemFormRef" :model="levelSystemForm" :rules="levelSystemRules" label-width="120px">
        <el-form-item label="体系名称" prop="tierName">
          <el-input-i18n v-model="levelSystemForm.tierName" placeholder="请输入体系名称" :maxlength="50" show-word-limit />
        </el-form-item>

        <el-form-item label="层级显示名称" prop="displayName">
          <div class="display-name-container">
            <el-input-i18n v-model="levelSystemForm.displayName" placeholder="请输入层级显示名称" :maxlength="15" show-word-limit />
            <div class="quick-options">
              <el-button type="success" plain @click="setDisplayName('会员等级')" size="small">会员等级</el-button>
              <el-button type="success" plain @click="setDisplayName('付费会员')" size="small">付费会员</el-button>
            </div>
          </div>
        </el-form-item>

        <el-form-item label="体系描述">
          <el-input-i18n v-model="levelSystemForm.tierDesc" type="textarea" :rows="4" :maxlength="500" show-word-limit placeholder="请输入体系描述" />
        </el-form-item>

        <!-- 计划为「统一设置」时整块隐藏：子体系一律跟随计划范围，创建按「同忠诚度计划」提交 -->
        <el-form-item v-if="!planScopeUnified" label="业务适用范围" prop="poolId">
          <div class="business-scope-container">
            <div class="toggle-buttons">
              <el-button :type="useSamePlan ? 'primary' : 'default'" @click="useSamePlan = true" size="small"> 同忠诚度计划 </el-button>
              <el-button :type="!useSamePlan ? 'primary' : 'default'" @click="useSamePlan = false" size="small"> 自定义 </el-button>
            </div>

            <ScopeSelector
              v-if="!useSamePlan"
              v-model:scope-type="levelSystemForm.scopeType"
              v-model:scope-id="levelSystemForm.poolId"
              v-model:scope-name="selectedBusinessScopeName"
              style="margin-top: 8px"
            />
          </div>
        </el-form-item>
      </el-form>

      <template #footer>
        <span class="dialog-footer">
          <el-button @click="handleLevelSystemDialogClose">取消</el-button>
          <el-button type="primary" @click="submitLevelSystemForm">创建层级体系</el-button>
        </span>
      </template>
    </el-dialog>

  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  listTierSetting,
  draftListTierSetting,
  createTierSetting,
  toggleStatusTierSetting,
  draftcycleActionTierSetting,
  cycleActionTierSetting,
  changeActionTierSetting,
  draftchangeActionTierSetting,
  draftDetailTierSetting,
  detailTierSetting,
  updateTierSetting,
  toggleActionStatusclick
} from '@/api/loyalty'
import { getLocalesKey } from '@/i18n'
import { DEFAULT_SCOPE_TYPE, isScopeUnified } from '@/utils/scope'
import { getQueryValue, syncSelectionToQuery, resolveTreeSelection } from '@/utils/routeParams'
import { tierSettingTree } from '@/api/operation/level'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface LevelSystemForm {
  id?: string
  tierNo?: string
  progId?: Number
  tierName: I18nValue
  displayName: I18nValue
  tierDesc: I18nValue
  poolId: string
  scopeType?: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，默认项目组
  poolSource?: number // 添加此字段
  bizStatus?: string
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

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  poolId?: string
  hadVersion: boolean
  id?: string
  scopeUnified?: string
}

const route = useRoute()
const router = useRouter()
const props = defineProps<{
  formData: FormData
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
// URL 参数 tierSettingId 直达开关：初始化自动打开一次后不重复触发
const autoOpenedFromQuery = ref(false)
const levelSystemFormRef = ref<any>(null)
const isSubmitting = ref(false) // 提交防抖标志
const selectedLevelSystem = ref<any>(null)
const activeLevelTab = ref('basic')
const activeActionTab = ref('lifecycle')
const useSamePlan = ref(true) // 默认使用同忠诚度计划

// 所属计划为「业务适用范围统一设置」：隐藏范围配置区，提交一律走「同忠诚度计划」分支
const planScopeUnified = computed(() => isScopeUnified(props.formData.scopeUnified))

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')
const selectedBusinessScopeNameEdit = ref('')

// 表单数据
const levelSystemForm = reactive<LevelSystemForm>({
  id: '',
  tierNo: '',
  tierName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  displayName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  tierDesc: {
    zh_CN: '',
    zh_HK: '',
    zh_US: ''
  },
  poolId: '',
  scopeType: DEFAULT_SCOPE_TYPE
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
  totalCount: 0
})

// 层级变动动作相关数据
const levelChangeActions = ref([])

const levelChangePagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0
})

// 表单规则
const levelSystemRules = {
  tierName: [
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
  displayName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入层级显示名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  poolSource: [{ required: true, message: '请选择业务适用范围', trigger: 'change' }]
}

// 获取层级体系列表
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
      response = await listTierSetting(params)
    } else {
      response = await draftListTierSetting(params)
    }
    levelTableData.data = response.data.data || []
    levelTableData.totalCount = response.data.totalCount || 0

    // URL 参数 tierSettingId 直达：列表加载后自动打开指定子体系的编辑面板（仅初始化执行一次）
    // 直连参数按体系 ID 或编号匹配；列表行 id 在草稿（编辑 mode）/正式（查看 mode）两种模式下口径不同，编号（tierNo）两口径一致
    const queryTierSettingId = getQueryValue(route.query, 'tierSettingId')
    if (queryTierSettingId && !autoOpenedFromQuery.value) {
      autoOpenedFromQuery.value = true
      let hit = levelTableData.data.find((r: any) => String(r.id) === queryTierSettingId || String(r.tierNo) === queryTierSettingId)
      if (!hit) {
        // 都未直接命中时，经体系树把正式体系 ID 换算成编号再匹配草稿行（编号与正式行一致）
        try {
          const treeResp: any = await tierSettingTree({ langCode: getLocalesKey() })
          if (treeResp && treeResp.bizCode === 1) {
            const resolved = resolveTreeSelection(treeResp.data || [], queryTierSettingId, String(route.query.progId || '') || undefined)
            if (resolved?.child?.no) {
              hit = levelTableData.data.find((r: any) => String(r.tierNo) === String(resolved.child.no))
            }
          }
        } catch (error) {
          console.error('体系编号换算失败:', error)
        }
      }
      if (!hit) {
        ElMessage.warning(`未找到层级体系 [${queryTierSettingId}]，请确认后重试`)
      }
      await handleEditLevelSystem(hit || { id: queryTierSettingId })
    }
  } catch (error) {
    console.error('获取层级体系列表失败:', error)
    levelTableData.data = []
    levelTableData.totalCount = 0
  } finally {
    levelLoading.value = false
  }
}

// 快捷选项
const setDisplayName = (value: string) => {
  levelSystemForm.displayName.zh_CN = value
  levelSystemForm.displayName.zh_HK = value
  levelSystemForm.displayName.en_US = value
}

// 切换业务适用范围类型（同忠诚度计划 / 自定义）
// 仅针对未发布过的草稿（!formData.hadVersion）允许修改类型
const handlePoolSourceChange = (source: number) => {
  // 已发布过的体系不允许修改类型
  if (props.formData.hadVersion || props.isViewMode) return

  // 类型未变化时无需处理
  if (levelSystemForm.poolSource === source) return

  levelSystemForm.poolSource = source

  if (source === 1) {
    // 切换为"同忠诚度计划"：清空自定义选择的项目
    levelSystemForm.poolId = ''
    levelSystemForm.scopeType = DEFAULT_SCOPE_TYPE
    selectedBusinessScopeNameEdit.value = ''
  }
}

// 处理层级体系搜索
const handleLevelSearch = () => {
  levelTableData.pageIndex = 1
  getLevelSystemList() // 调用获取数据方法
}

// 处理层级体系分页
const handleLevelPagination = (e: any) => {
  levelTableData.pageIndex = e.page
  levelTableData.pageSize = e.limit
  getLevelSystemList() // 调用获取数据方法
}

// 新建层级体系
const handleCreateLevelSystem = () => {
  // 重置表单数据
  Object.assign(levelSystemForm, {
    tierName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    displayName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    tierDesc: {
      zh_CN: '',
      zh_HK: '',
      zh_US: ''
    },
    poolId: '',
    scopeType: DEFAULT_SCOPE_TYPE
  })
  useSamePlan.value = true

  levelSystemDialogVisible.value = true
}

// 编辑层级体系
const handleEditLevelSystem = async (row: any) => {
  // 同步当前编辑的子体系到 URL，用户复制地址即可直达
  syncSelectionToQuery(router, route, { tierSettingId: row.id })
  try {
    let response;

    if (props.isViewMode) {
      // 查看模式下调用正式详情接口
      response = await detailTierSetting({ id: row.id, progId:route.query.progId})
    } else {
      // 编辑模式下调用草稿详情接口
      response = await draftDetailTierSetting({ id: row.id, progId:route.query.progId })
    }

    if (response.bizCode === 1 && response.data) {
      // 填充编辑表单
      levelSystemForm.id = response.data.id
      levelSystemForm.tierNo = response.data.tierNo
      levelSystemForm.tierName = response.data.tierName
      levelSystemForm.displayName = response.data.displayName
      levelSystemForm.progId = response.data.progId
      levelSystemForm.bizStatus = response.data.bizStatus
      levelSystemForm.tierDesc = response.data.tierDesc
      levelSystemForm.poolId = response.data.poolId
      levelSystemForm.poolSource = response.data.poolSource
      // 范围类型兼容：未回传时按项目组处理
      levelSystemForm.scopeType = response.data.scopeType || DEFAULT_SCOPE_TYPE

      // 设置业务适用范围名称回显（编辑模式）
      if (response.data.poolId) {
        selectedBusinessScopeNameEdit.value = response.data.poolName?.[getLocalesKey()] || response.data.poolName?.zh_CN || ''
      }

      // 重置 tab 到第一个
      activeLevelTab.value = 'basic'
      activeActionTab.value = 'lifecycle'

      // 设置选中行
      selectedLevelSystem.value = response.data
    }
  } catch (error) {
    console.error('获取层级体系详情失败:', error)
    ElMessage.error('获取层级体系详情失败')
  }
}

// 切换层级体系状态
const handleToggleLevelStatus = async (row: any) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'

  try {
    await ElMessageBox.confirm(`确定要${action}层级体系"${row.tierName[getLocalesKey()]}"吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const params = {
      id: row.id,
      progId: route.query.progId,
      bizStatus: newStatus
    }

    const response = await toggleStatusTierSetting(params)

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

// 保存层级体系
const saveLevelSystem = async () => {
  try {
    const valid = await levelSystemFormRef.value?.validate()
    if (!valid) return

    // 当poolSource为2且可自定义（计划非统一设置）时，校验是否选择了项目
    if (!planScopeUnified.value && levelSystemForm.poolSource === 2 && !levelSystemForm.poolId) {
      ElMessage.warning('请选择业务适用范围')
      return
    }

    // 计划为「统一设置」时，提交强制按「同忠诚度计划」分支（不携带自定义范围参数，后端按计划范围执行）
    const finalPoolSource = planScopeUnified.value ? 1 : levelSystemForm.poolSource

    // 构建 API 请求参数
    const params = {
      id: levelSystemForm.id,
      progId: route.query.progId,
      tierName: levelSystemForm.tierName,
      displayName: levelSystemForm.displayName,
      tierDesc: levelSystemForm.tierDesc,
      poolSource: finalPoolSource,
      poolId: finalPoolSource === 2 ? levelSystemForm.poolId : '',
      scopeType: finalPoolSource === 2 ? levelSystemForm.scopeType || DEFAULT_SCOPE_TYPE : undefined,
      bizStatus: levelSystemForm.bizStatus
    }

    await updateTierSetting(params)
    ElMessage.success('保存成功')
    cancelEditLevelSystem()

    // 刷新列表
    getLevelSystemList()
  } catch (error) {
    console.error('保存层级体系失败:', error)
  }
}

// 取消编辑层级体系
const cancelEditLevelSystem = () => {
  selectedLevelSystem.value = null
  selectedBusinessScopeNameEdit.value = ''
  // 清除 URL 中的子体系参数
  syncSelectionToQuery(router, route, { tierSettingId: null })
}

// 提交层级体系表单（带防抖）
const submitLevelSystemForm = async () => {
  // 防抖处理：防止重复提交
  if (isSubmitting.value) return
  isSubmitting.value = true
  
  try {
    const valid = await levelSystemFormRef.value?.validate()
    if (!valid) return

    // 计划为「统一设置」时，创建强制走「同忠诚度计划」分支（范围区已隐藏，不携带自定义范围参数）
    const finalUseSamePlan = planScopeUnified.value ? true : useSamePlan.value

    let poolId = ''
    if (finalUseSamePlan) {
      // 如果选择"同忠诚度计划"，可能需要从formData或路由参数中获取计划的poolId
      poolId = props.formData.poolId || '' // 假设formData中有poolId字段
    } else {
      // 如果选择"自定义"，使用适用范围选择器选择的值
      poolId = levelSystemForm.poolId || ''
      if (!poolId) {
        ElMessage.warning('请选择业务适用范围')
        return
      }
    }
    const scopeType = finalUseSamePlan ? undefined : levelSystemForm.scopeType || DEFAULT_SCOPE_TYPE

    // 构建 API 请求参数
    const params = {
      progId: route.query.progId,
      tierName: levelSystemForm.tierName,
      displayName: levelSystemForm.displayName,
      tierDesc: levelSystemForm.tierDesc,
      poolSource: finalUseSamePlan ? '1' : '2',
      poolId: poolId,
      scopeType
    }

    await createTierSetting(params)
    ElMessage.success('新建层级体系成功')
    handleLevelSystemDialogClose()

    // 刷新列表
    getLevelSystemList()
  } catch (error) {
    console.error('新建层级体系失败:', error)
    ElMessage.error('新建层级体系失败')
  } finally {
    isSubmitting.value = false
  }
}

// 获取生命周期业务动作列表
const getLifecycleActions = async () => {
  try {
    const params = {
      progId: route.query.progId,
      tierSettingId: selectedLevelSystem.value.id,
      pageIndex: lifecyclePagination.pageIndex,
      pageSize: lifecyclePagination.pageSize
    }

    let response
    if (props.isViewMode) {
      response = await cycleActionTierSetting(params)
    } else {
      response = await draftcycleActionTierSetting(params)
    }
    
    lifecycleActions.value = response.data.data || []
    lifecyclePagination.totalCount = response.data.totalCount || 0
  } catch (error) {
    lifecycleActions.value = []
    lifecyclePagination.totalCount = 0
  }
}

// 获取层级变动业务动作列表
const getLevelChangeActions = async () => {
  try {
    const params = {
      progId: route.query.progId,
      tierSettingId: selectedLevelSystem.value.id,
      pageIndex: levelChangePagination.pageIndex,
      pageSize: levelChangePagination.pageSize
    }

    let response
    if (props.isViewMode) {
      response = await changeActionTierSetting(params)
    } else {
      response = await draftchangeActionTierSetting(params)
    }

    levelChangeActions.value = response.data.data || []
    levelChangePagination.totalCount = response.data.totalCount || 0
  } catch (error) {
    levelChangeActions.value = []
    levelChangePagination.totalCount = 0
  }
}

// 关闭层级体系弹框
const handleLevelSystemDialogClose = () => {
  levelSystemDialogVisible.value = false
  levelSystemFormRef.value?.resetFields()
  useSamePlan.value = true
  selectedBusinessScopeName.value = ''
  levelSystemForm.scopeType = DEFAULT_SCOPE_TYPE
}

// 处理生命周期分页
const handleLifecyclePagination = (e: any) => {
  lifecyclePagination.pageIndex = e.page
  lifecyclePagination.pageSize = e.limit
  if (selectedLevelSystem.value) {
    getLifecycleActions(selectedLevelSystem.value.id)
  }
}

// 处理层级变动分页
const handleLevelChangePagination = (e: any) => {
  levelChangePagination.pageIndex = e.page
  levelChangePagination.pageSize = e.limit
  if (selectedLevelSystem.value) {
    getLevelChangeActions(selectedLevelSystem.value.id)
  }
}

//启用禁用业务动作
const TogglelifecycleStatus = async (row: any) => {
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

        const response = await toggleActionStatusclick(params)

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

.display-name-container {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.display-name-container .el-input {
  margin-bottom: 8px;
}

.quick-options {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
}

.quick-options .el-button {
  margin-bottom: 0;
}
.business-scope-container {
  width: 100%;
  margin-top: 5px;
}

.toggle-buttons {
  display: flex;
  gap: 8px;
  margin-bottom: 8px;
}

.toggle-buttons .el-button {
  margin-bottom: 0;
}
</style>

<template>
  <div class="timing-chance-tab">
    <el-tabs v-model="activeTab" class="sub-tabs" @tab-change="handleTabChange">
      <el-tab-pane label="主体特征" name="mainFeature">
        <div class="main-feature-content">
          <div class="add-buttons" v-if="!isViewMode">
            <el-button type="primary" @click="handleAddMainFeature"> 添加主体特征 </el-button>
          </div>

          <!-- 主体特征表格 -->
          <el-table :data="mainFeatureTableData" style="width: 100%" border stripe>
            <el-table-column prop="propertyName" label="特征名称" min-width="120" show-overflow-tooltip>
              <template #default="scope">
                {{ scope.row.propertyName[getLocalesKey()] }}
              </template>
            </el-table-column>
            <el-table-column prop="propertyCode" label="特征code" width="150" />
            <el-table-column prop="valueType" label="值类型" width="120">
              <template #default="scope">
                {{ getValueTypeName(scope.row.valueType) }}
              </template>
            </el-table-column>
            <el-table-column prop="businessScope" label="适用范围" min-width="180">
              <template #default="scope">
                {{ getScopeNames(scope.row.businessScope) }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最后修改" width="300">
              <template #default="scope">{{ scope.row.updator }},{{ scope.row.updateTime }}</template>
            </el-table-column>
            <el-table-column prop="bizStatus" label="启用状态" width="100">
              <template #default="scope">
                <el-tag :type="scope.row.bizStatus === 1 ? 'success' : 'info'">
                  {{ scope.row.bizStatus === 1 ? '启用' : '禁用' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="150">
              <template #default="scope">
                <el-button type="primary" link @click.stop="handleFeatureEdit(scope.row)" size="small">{{ isViewMode ? '查看' : '编辑' }}</el-button>
                <el-button type="warning" link @click.stop="ToggleFeatureStatus(scope.row)" size="small" v-if="!isViewMode">
                  {{ scope.row.bizStatus === 1 ? '禁用' : '启用' }}
                </el-button>
              </template>
            </el-table-column>
          </el-table>

          <!-- 分页组件 -->
          <el-pagination
            layout="total, sizes, prev, pager, next, jumper"
            :total="mainFeatureTotal"
            :page-sizes="[10, 20, 50, 100]"
            :page-size="pageSize"
            :current-page="currentPage"
            @size-change="handleSizeChange"
            @current-change="handlePageChange"
            background
            class="pagination"
          />
        </div>
      </el-tab-pane>

      <el-tab-pane label="时机特征" name="timingFeature">
        <div class="timing-feature-content">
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
              <el-button type="primary" @click="handleAddTiming" icon="Plus">新建时机</el-button>
            </div>

            <!-- 列表表格 -->
            <div class="table-section">
              <el-table :data="levelTableData.data" stripe border highlight-current-row height="100%" :show-header="false">
                <el-table-column prop="name" min-width="150" show-overflow-tooltip>
                  <template #default="{ row }">
                    <div class="table-cell-content">
                      <div class="cell-title">{{ row.triggerName }}</div>
                      <div class="cell-subtitle">时机code:{{ row.triggerCode }}</div>
                      <div class="cell-subtitle">修改时间: {{ row.lastModifyTime }}</div>
                      <div class="cell-subtitle">修改人: {{ row.lastModifier }}</div>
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
                    <el-button type="warning" link @click="handleToggleTimingStatus(row)" size="small" v-if="!isViewMode">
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
              <el-empty description="请选择时机" />
              <div class="placeholder-tip">从左侧列表中选择一个时机进行配置</div>
            </div>

            <div v-else class="edit-form">
              <h3>时机设置</h3>
              <el-tabs v-model="timingSettingActiveTab" class="timing-setting-tabs">
                <!-- 时机基本设置 -->
                <el-tab-pane label="时机基本设置" name="basicSetting">
                  <el-form :model="selectedLevelSystem" label-width="180px">
                    <!-- 时间选择 -->
                    <el-form-item label="时机选择">
                      <el-select v-model="selectedLevelSystem.timeSelection" placeholder="请选择时间" disabled>
                        <el-option v-for="item in timeOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
                      </el-select>
                    </el-form-item>

                    <!-- 可用值账户/层级体系 -->
                    <el-form-item label="可用值账户/层级体系">
                      <el-tree
                        ref="treeRef"
                        :data="treeData || []"
                        show-checkbox
                        node-key="id"
                        :props="defaultProps"
                        :checkable="!isViewMode"
                        :default-checked-keys="safeCheckedKeys"
                        :expand-on-click-node="false"
                        @check-change="!isViewMode ? handleTreeCheckChange : null"
                        @check="!isViewMode ? handleTreeCheck : null"
                        default-expand-all
                      >
                      </el-tree>
                    </el-form-item>

                    <!-- 业务规则 -->
                    <el-form-item label="业务规则">
                      <div class="scenario-switches">
                        <el-switch
                          v-for="(scenario, index) in safeBusinessScenarios"
                          :key="scenario.code"
                          :model-value="!!scenario.checked"
                          :active-text="scenario.name"
                          :disabled="isViewMode"
                          @update:model-value="(val) => handleScenarioToggle(index, val)"
                        >
                        </el-switch>
                      </div>
                    </el-form-item>

                    <el-form-item v-if="!isViewMode">
                      <el-button type="primary" @click="saveLevelSystem">保存</el-button>
                      <el-button @click="cancelEdit">取消</el-button>
                    </el-form-item>
                  </el-form>
                </el-tab-pane>

                <!-- 时机特征 -->
                <el-tab-pane label="时机特征" name="timingFeatureTable">
                  <!-- 表格1：时机特征 -->
                  <div class="timing-feature-table">
                    <div class="table-title-bar">
                      <h4 class="table-title">时机特征</h4>
                    </div>
                    <el-table :data="timingFeatureData || []" style="width: 100%" border stripe>
                      <el-table-column prop="name" label="特征名称" min-width="120" show-overflow-tooltip />
                      <el-table-column prop="code" label="特征code" width="120" />
                      <el-table-column prop="type" label="值类型" width="100">
                        <template #default="scope">
                          {{ getValueTypeName(scope.row.type) }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="updator" label="最后修改" min-width="180">
                        <template #default="scope"> {{ scope.row.updator }}，{{ scope.row.updateTime }} </template>
                      </el-table-column>
                      <el-table-column prop="bizStatus" label="启用状态" width="100">
                        <template #default="scope">
                          <el-tag :type="scope.row.bizStatus === 1 ? 'success' : 'info'">
                            {{ scope.row.bizStatus === 1 ? '启用' : '禁用' }}
                          </el-tag>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作" fixed="right" width="150">
                        <template #default="scope">
                          <el-button link type="primary" size="small" @click="handleEditTimingFeature(scope.row)"> {{ isViewMode ? '查看' : '编辑' }} </el-button>
                          <el-button type="warning" link @click.stop="ToggleTimingFeature(scope.row)" size="small" v-if="!isViewMode">
                            {{ scope.row.bizStatus === 2 ? '启用' : '禁用' }}
                          </el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                    <!-- 时机特征分页 -->
                    <pagination v-model:page="timingFeaturePage.pageIndex" v-model:limit="timingFeaturePage.pageSize" :total="timingFeaturePage.totalCount" @pagination="handleTimingFeaturePagination" />
                  </div>

                  <!-- 表格2：主体指标参数映射 -->
                  <div class="subject-indicator-table">
                    <div class="table-title-bar">
                      <h4 class="table-title">主体指标参数映射</h4>
                      <span class="table-title-tip">列表中主体指标在本时机下完成参数映射设置后，才能在本时机触发的业务规则中使用</span>
                    </div>
                    <el-table :data="subjectIndicatorData || []" style="width: 100%" border stripe>
                      <el-table-column prop="metricsName" label="指标名称" min-width="120" show-overflow-tooltip />
                      <el-table-column prop="metricsCode" label="指标code" width="150" />
                      <el-table-column prop="fieldType" label="值类型" width="120">
                        <template #default="scope">
                          {{ getValueTypeName(scope.row.fieldType) }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="isConfigured" label="是否已设置" width="110">
                        <template #default="scope">
                          <el-tag :type="scope.row.isConfigured ? 'success' : 'info'">
                            {{ scope.row.isConfigured ? '已设置' : '未设置' }}
                          </el-tag>
                        </template>
                      </el-table-column>
                      <el-table-column prop="updator" label="最后修改" min-width="180">
                        <template #default="scope"> {{ scope.row.updator }}{{ scope.row.updator && scope.row.updateTime ? '，' : '' }}{{ scope.row.updateTime }} </template>
                      </el-table-column>
                      <el-table-column label="操作" fixed="right" width="120">
                        <template #default="scope">
                          <el-button link type="primary" size="small" @click="handleEditSubjectIndicator(scope.row)">{{ isViewMode ? '查看' : '编辑' }}</el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                    <!-- 主体指标参数映射分页 -->
                    <pagination v-model:page="subjectIndicatorPage.pageIndex" v-model:limit="subjectIndicatorPage.pageSize" :total="subjectIndicatorPage.totalCount" @pagination="handleSubjectIndicatorPagination" />
                  </div>
                </el-tab-pane>
              </el-tabs>
            </div>
          </div>
        </div>
      </el-tab-pane>
    </el-tabs>
  </div>
  <!-- 新建/编辑主体特征弹框 -->
  <AddMainFeatureDialog
    v-model="mainfeatureDialogVisible"
    :isViewMode="isViewMode"
    :basicData="formData"
    :editData="editFeatureData"
    :isEditMode="isEditFeatureMode"
    :scopeTreeDataProp="treeData"
    @confirm="handleCreatefeature"
    @cancel="handlemainfeatureDialogClose"
  />

  <!-- 新建/编辑时机弹框 -->
  <AddTimingDialog v-model="timingDialogVisible" :editData="editTimingData" :isEditMode="isEditTimingMode" :isViewMode="isViewMode" @confirm="handleCreateTiming" @cancel="handleTimingDialogClose" />

  <!-- 时机特征设置弹框 -->
  <el-dialog title="时机特征设置" v-model="timingFeatureDialogVisible" width="600px" @close="handleCloseTimingFeatureDialog">
    <el-form :model="timingFeatureForm" :rules="isViewMode ? {} : timingFeatureRules" ref="timingFeatureFormRef" label-width="180px">
      <!-- 组件选择 -->
      <el-form-item label="组件选择" prop="componentSelection">
        <div class="component-selection">
          <!-- 值类型常量比较通用组件 -->
          <div class="component-item">
            <el-checkbox v-model="timingFeatureForm.useConstantComparison" :disabled="isViewMode" label="值类型常量比较通用组件" @change="handleConstantComparisonChange"> </el-checkbox>
            <div v-show="timingFeatureForm.useConstantComparison || timingFeatureForm.comparisonOperators.length > 0" class="component-config">
              <el-select v-model="timingFeatureForm.comparisonOperators" multiple :disabled="isViewMode" placeholder="请选择支持的比较符" style="width: 100%; margin-top: 10px" @change="handleComparisonOperatorsChange">
                <el-option v-for="operator in comparisonOperators" :key="operator.value" :label="operator.label" :value="operator.value" :disabled="isOperatorDisabled(operator.value)"> </el-option>
              </el-select>
              <div class="tip-text">提示：默认全选所有比较符</div>
            </div>
          </div>

          <!-- 选择器 -->
          <div class="component-item" style="margin-top: 15px">
            <el-checkbox v-model="timingFeatureForm.useSelector" :disabled="isViewMode" label="选择器" @change="handleSelectorChange"> </el-checkbox>
            <div v-show="timingFeatureForm.useSelector || timingFeatureForm.selectorInstance" class="component-config">
              <el-select v-model="timingFeatureForm.selectorInstance" placeholder="请选择选择器实例" :disabled="isViewMode" style="width: 100%; margin-top: 10px">
                <el-option v-for="selector in selectorInstances" :key="selector.value" :label="selector.label" :value="selector.value"> </el-option>
              </el-select>
              <div class="tip-text">选择器实例的返回字段值，需要与当前特征字段值匹配</div>
            </div>
          </div>
        </div>
      </el-form-item>
    </el-form>

    <template #footer v-if="!isViewMode">
      <span class="dialog-footer">
        <el-button @click="timingFeatureDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitTimingFeature">确定</el-button>
      </span>
    </template>
  </el-dialog>

  <!-- 主体指标参数映射弹框 -->
  <el-dialog title="指标参数映射" v-model="indicatorMappingDialogVisible" width="600px" @close="handleCloseIndicatorMappingDialog">
    <el-form :model="indicatorMappingForm" ref="indicatorMappingFormRef" label-width="140px">
      <el-form-item label="指标名称">
        <span>{{ indicatorMappingForm.metricsName }}</span>
      </el-form-item>
      <el-form-item label="指标code">
        <span>{{ indicatorMappingForm.metricsCode }}</span>
      </el-form-item>
      <el-form-item label="值类型">
        <span>{{ getValueTypeName(indicatorMappingForm.fieldType) }}</span>
      </el-form-item>
    </el-form>

    <!-- 指标参数映射区块 -->
    <div v-if="metricsParamsLoading" class="metrics-params-loading">
      <el-icon class="is-loading"><i class="el-icon-loading" /></el-icon>
      <span>加载指标参数中...</span>
    </div>
    <template v-else>
      <!-- metricsParamList 为空：展示提示文案 -->
      <div v-if="metricsParamList.length === 0" class="metrics-params-tip">该指标无需参数映射。</div>
      <!-- metricsParamList 有值：展示参数映射配置 -->
      <div v-else class="metrics-params-block">
        <div class="metrics-params-header">
          <span class="metrics-params-title">指标参数映射</span>
        </div>
        <div class="metrics-params-table">
          <!-- 表头 -->
          <div class="metrics-params-row metrics-params-row--header">
            <div class="metrics-params-cell metrics-params-cell--label">字段名</div>
            <div class="metrics-params-cell metrics-params-cell--value">映射值</div>
          </div>
          <!-- 数据行 -->
          <div v-for="param in metricsParamList" :key="param.paramCode" class="metrics-params-row">
            <div class="metrics-params-cell metrics-params-cell--label">
              {{ param.paramName?.[getLocalesKey()] }}
              <el-tag v-if="param.required" type="danger" size="small" class="required-tag">必填</el-tag>
            </div>
            <div class="metrics-params-cell metrics-params-cell--value">
              <el-select v-model="paramMappings[param.paramCode]" placeholder="请选择" :disabled="isViewMode" clearable class="mapping-select">
                <el-option v-for="opt in paramMappingOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
              </el-select>
            </div>
          </div>
        </div>
      </div>
    </template>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="indicatorMappingDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitIndicatorMapping" v-if="!isViewMode">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import {
  getSubjectList,
  getSubjectDraftList,
  getLoyaltyScopeTree,
  getDraftScopeTree,
  toggleSubject,
  getbusinesslist,
  getbusinessdraftList,
  toggleBizSetting,
  getbusinessTrigger,
  getBusinessScenesList,
  updateBizSetting,
  getBizTPropertyList,
  getBizTPropertyDraftList,
  toggleBizTProperty,
  updateBizTProperty,
  getcomparisonList,
  getBizTMetricsMappingDraftList,
  getBizTMetricsMappingList,
  getMetricsParams,
  updateBizTMetricsMapping
} from '@/api/loyalty/timing'
import { getLocalesKey } from '@/i18n'
import AddMainFeatureDialog from './AddMainFeatureDialog.vue'
import AddTimingDialog from './AddTimingDialog.vue'

// 当前激活的子tab
const loading = ref(false)
const activeTab = ref('mainFeature')
// 时机设置内部tab：basicSetting-时机基本设置 / timingFeatureTable-时机特征
const timingSettingActiveTab = ref('basicSetting')
const currentPage = ref(1)
const pageSize = ref(10)
const mainFeatureTotal = ref(0)
const levelLoading = ref(false)
const selectedLevelSystem = ref(null)
const treeRef = ref()

const levelSearchForm = reactive({
  keyword: '',
  bizStatus: ''
})

interface FormData {
  versionType?: string
}

const props = defineProps({
  formData: FormData,
  isViewMode: Boolean
})

const route = useRoute()
interface LevelDataItem {
  id: string | number
  name: string
  status: number
  createTime?: string
  updateTime?: string
  [key: string]: any // 允许其他字段
}

interface LevelTableData {
  data: LevelDataItem[]
  total?: number
  pageIndex?: number
  pageSize?: number
}
// 表格数据
const levelTableData = reactive<LevelTableData>({
  data: [],
  total: 0,
  pageIndex: 1,
  pageSize: 20
})

// 主体特征表格数据
const mainFeatureTableData = ref([])

// 表单数据
const form = reactive({
  timeSelection: '',
  opportunityCode: '',
  accountHierarchy: [],
  businessScenarios: []
})

const formRef = ref(null)

const timingFeatureData = ref([])
// 时机特征分页
const timingFeaturePage = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0
})
// 主体指标参数映射表格数据
const subjectIndicatorData = ref([])
// 主体指标参数映射分页
const subjectIndicatorPage = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0
})
const mainfeatureDialogVisible = ref(false)

// 值类型映射
const valueTypeMap = {
  1: '字符串',
  2: '布尔',
  3: '整型',
  4: '长整型',
  5: '浮点型',
  6: '双精度浮点型',
  7: '字节',
  8: '短整型',
  9: '日期时间',
  10: '日期',
  11: '高精度小数',
  12: '枚举'
}

// 获取值类型名称 - 保持原有的函数
const getValueTypeName = (valueType) => {
  return valueTypeMap[valueType] || `未知类型(${valueType})`
}

// 表单验证规则
const rules = {
  timeSelection: [{ required: true, message: '请选择时间', trigger: 'change' }],
  opportunityCode: [{ required: true, message: '请输入时机code', trigger: 'blur' }],
  accountHierarchy: [{ type: 'array', required: true, message: '请选择账户/层级体系', trigger: 'change' }]
}

// 时间选项
const timeOptions = ref([])

// 层级树数据
const treeData = ref([])

const defaultProps = {
  children: 'children',
  label: 'label'
}

// 业务场景选项
const scenarioOptions = ref([])

const timingDialogVisible = ref(false)
const timingFeatureDialogVisible = ref(false)
const timingFeatureFormRef = ref(null)
const editFeatureData = ref(null)
const isEditFeatureMode = ref(false)
const isEditTimingMode = ref(false)

// 时机特征表单数据
const timingFeatureForm = reactive({
  name: '',
  code: '',
  valueType: '',
  useConstantComparison: false,
  comparisonOperators: [],
  useSelector: false,
  selectorInstance: '',
  status: '启用'
})

const safeCheckedKeys = computed(() => {
  if (!selectedLevelSystem.value || !selectedLevelSystem.value.accountHierarchy) {
    return []
  }

  // 确保 accountHierarchy 是数组，并且所有元素都是字符串或数字
  const accountHierarchy = selectedLevelSystem.value.accountHierarchy
  if (Array.isArray(accountHierarchy)) {
    return accountHierarchy.filter((key) => typeof key === 'string' || typeof key === 'number')
  }

  return []
})

const safeBusinessScenarios = computed(() => {
  const list = selectedLevelSystem.value?.businessScenarios
  return Array.isArray(list) ? list : []
})

// 添加获取时机选项的方法
const loadTimeOptions = async () => {
  try {
    const response = await getbusinessTrigger() // 使用获取时机的API
    if (response && response.data) {
      timeOptions.value = response.data.map((item: any) => ({
        value: item.id,
        label: item.name[getLocalesKey()] || item.name
      }))
    } else {
      timeOptions.value = []
    }
  } catch (error) {
    console.error('获取时机选项失败:', error)
    timeOptions.value = []
  }
}

// 获取比较符选项
const loadComparisonOperators = async (type) => {
  try {
    const response = await getcomparisonList({ fieldType: type })
    if (response && response.data && Array.isArray(response.data)) {
      comparisonOperators.value = response.data.map((item) => ({
        value: item.code,
        label: item.name[getLocalesKey()],
        id: item.id
      }))
    } else {
      comparisonOperators.value = []
    }
  } catch (error) {
    comparisonOperators.value = []
    ElMessage.error('获取比较符选项失败')
  }
}

// 时机特征表单验证规则
const timingFeatureRules = computed(() => {
  // 查看模式下不应用校验规则
  if (props.isViewMode) {
    return {}
  }

  return {
    componentSelection: [
      {
        validator: (rule, value, callback) => {
          if (!timingFeatureForm.useConstantComparison && !timingFeatureForm.useSelector) {
            callback(new Error('至少选择一个组件'))
          } else {
            callback()
          }
        },
        trigger: 'change'
      }
    ]
  }
})

// 判断比较符选项是否应该被禁用（已选中则禁用）
const isOperatorDisabled = (operatorValue) => {
  return timingFeatureForm.comparisonOperators.some((item) => {
    // 检查 item 是否为有效对象
    if (typeof item === 'object' && item !== null && item.value) {
      return item.value === operatorValue
    }
    // 如果 item 不是对象，尝试直接比较（虽然这种情况应该不会发生）
    const operator = comparisonOperators.value.find((op) => op.value === item)
    return operator && operator.value === operatorValue
  })
}

// // 处理比较符选择变化
const handleComparisonOperatorsChange = async () => {
  setTimeout(() => {
    // 让 Vue 有机会更新 DOM
  }, 0)
}

// 获取时机特征关联列表
const loadTimingFeatureData = async (row) => {
  try {
    let response
    let params = {
      pageIndex: timingFeaturePage.pageIndex,
      pageSize: timingFeaturePage.pageSize,
      progId: route.query.progId,
      langCode: getLocalesKey(),
      triggerSettingId: row.triggerSettingId
    }
    if (props.isViewMode) {
      // 查看模式，使用正式列表接口
      response = await getBizTPropertyList(params)
    } else {
      // 编辑/草稿模式，使用草稿列表接口
      response = await getBizTPropertyDraftList(params)
    }

    // 处理返回的数据，确保传入表格的一定是数组
    if (response && response.data) {
      if (Array.isArray(response.data)) {
        timingFeatureData.value = response.data
        timingFeaturePage.totalCount = response.data.length
      } else {
        timingFeatureData.value = Array.isArray(response.data.data) ? response.data.data : []
        timingFeaturePage.totalCount = response.data.totalCount || 0
      }
    } else {
      timingFeatureData.value = []
      timingFeaturePage.totalCount = 0
    }

    return timingFeatureData.value
  } catch (error) {
    console.error('获取时机特征关联数据失败:', error)
    timingFeatureData.value = []
    timingFeaturePage.totalCount = 0
    throw error
  }
}

// 获取主体指标参数映射列表
const loadSubjectIndicatorData = async (row) => {
  try {
    const params = {
      pageIndex: subjectIndicatorPage.pageIndex,
      pageSize: subjectIndicatorPage.pageSize,
      progId: route.query.progId,
      triggerSettingId: row.triggerSettingId
    }
    let response
    if (props.isViewMode) {
      response = await getBizTMetricsMappingList(params)
    } else {
      response = await getBizTMetricsMappingDraftList(params)
    }
    if (response && response.data) {
      if (Array.isArray(response.data)) {
        subjectIndicatorData.value = response.data
        subjectIndicatorPage.totalCount = response.data.length
      } else {
        subjectIndicatorData.value = Array.isArray(response.data.data) ? response.data.data : []
        subjectIndicatorPage.totalCount = response.data.totalCount || 0
      }
    } else {
      subjectIndicatorData.value = []
      subjectIndicatorPage.totalCount = 0
    }
  } catch (error) {
    console.error('获取主体指标参数映射数据失败:', error)
    subjectIndicatorData.value = []
    subjectIndicatorPage.totalCount = 0
  }
}

// 获取主体特征列表
const loadMainFeatureData = async () => {
  loading.value = true
  try {
    const params = {
      pageIndex: currentPage.value,
      pageSize: pageSize.value,
      progId: route.query.progId,
      langCode: getLocalesKey()
    }

    let response
    if (props.isViewMode) {
      response = await getSubjectList(params)
    } else {
      response = await getSubjectDraftList(params)
    }
    mainFeatureTableData.value = response.data.data || []
    mainFeatureTotal.value = response.data.totalCount
  } catch (error) {
    mainFeatureTableData.value = []
    mainFeatureTotal.value = 0
  } finally {
    loading.value = false
  }
}

// 获取时机特征列表数据
const fetchLevelData = async () => {
  try {
    let response
    let param = {
      progId: route.query.progId,
      keyword: levelSearchForm.keyword,
      pageIndex: levelTableData.pageIndex,
      pageSize: levelTableData.pageSize,
      bizStatus: levelSearchForm.bizStatus,
      langCode: getLocalesKey()
    }
    if (props.isViewMode) {
      // 查看模式下获取正式列表
      response = await getbusinesslist(param)
    } else {
      // 编辑/添加模式下获取草稿列表
      response = await getbusinessdraftList(param)
    }

    // 处理返回的数据
    if (response && response.bizCode === 1) {
      levelTableData.data = response.data.data
    } else {
      levelTableData.data = []
    }
  } catch (error) {
    levelTableData.data = []
  }
}

// 比较符选项（mock数据）
const comparisonOperators = ref([])

// 选择器实例选项（mock数据）
const selectorInstances = [
  { value: 'selector1', label: '用户属性选择器' },
  { value: 'selector2', label: '商品类别选择器' },
  { value: 'selector3', label: '地区选择器' },
  { value: 'selector4', label: '时间范围选择器' }
]

const loadTreeData = async () => {
  try {
    const fetchTree = props.isViewMode ? getLoyaltyScopeTree : getDraftScopeTree
    const response = await fetchTree({ progId: route.query.progId, langCode: getLocalesKey() })
    // 添加数据验证
    if (response && response.data) {
      treeData.value = transformTreeData(response.data)
    } else {
      treeData.value = []
    }
  } catch (error) {
    treeData.value = [] // 确保失败时也有默认值
  }
}

const transformTreeData = (data) => {
  if (!data || !Array.isArray(data)) {
    return []
  }
  return data.map((item) => ({
    id: `${item.type}-${item.id}`, // 使用type-id组合作为唯一标识符
    originalId: item.id, // 保留原始ID
    label: item.name,
    type: item.type,
    children: item.children && Array.isArray(item.children) ? transformTreeData(item.children) : []
  }))
}

//启用禁用主体特征
const ToggleFeatureStatus = async (row) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'
  ElMessageBox.confirm(`确定要${action}主体特征"${row.propertyName[getLocalesKey()]}"吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        const params = {
          id: row.id,
          progId: route.query.progId,
          bizStatus: newStatus
        }

        const response = await toggleSubject(params)
        if (response.bizCode === 1) {
          row.bizStatus = newStatus
          // emit('toggleLevelStatus', { row, newStatus })
          ElMessage.success(`${response.data}`)

          // 重新获取列表数据以确保状态同步
          loadMainFeatureData()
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

// 切换时机状态
const handleToggleTimingStatus = async (row) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'
  ElMessageBox.confirm(`确定要${action}时机"${row.triggerName}"吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        const params = {
          id: row.triggerSettingId,
          progId: route.query.progId,
          bizStatus: newStatus
        }

        const response = await toggleBizSetting(params)
        if (response.bizCode === 1) {
          row.bizStatus = newStatus
          ElMessage.success(`${response.data}`)

          // 重新获取列表数据以确保状态同步
          fetchLevelData()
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

// 切换时机特征状态
const ToggleTimingFeature = async (row) => {
  const newStatus = row.bizStatus === 1 ? 2 : 1
  const action = newStatus === 1 ? '启用' : '禁用'
  ElMessageBox.confirm(`确定要${action}时机特征"${row.name}"吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(async () => {
      try {
        const params = {
          id: row.id,
          progId: route.query.progId,
          bizStatus: newStatus
        }

        const response = await toggleBizTProperty(params)
        if (response.bizCode === 1) {
          row.bizStatus = newStatus
          ElMessage.success(`${response.data}`)

          // 重新获取当前选中时机的时机特征列表数据
          if (selectedLevelSystem.value) {
            await loadTimingFeatureData(selectedLevelSystem.value)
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

const handleCreatefeature = () => {
  loadMainFeatureData()
}

const handleCreateTiming = () => {
  fetchLevelData()
}

const handleConstantComparisonChange = () => {
  if (!isViewMode && timingFeatureFormRef.value) {
    timingFeatureFormRef.value.validateField('componentSelection')
  }
}

const handleSelectorChange = () => {
  if (!isViewMode && timingFeatureFormRef.value) {
    timingFeatureFormRef.value.validateField('componentSelection')
  }
}

// 关闭时机特征弹框处理
const handleCloseTimingFeatureDialog = () => {
  if (timingFeatureFormRef.value) {
    timingFeatureFormRef.value.resetFields()
  }
}

// 提交时机特征
const submitTimingFeature = async () => {
  if (timingFeatureFormRef.value) {
    timingFeatureFormRef.value.validate(async (valid) => {
      if (valid) {
        try {
          // 构建提交参数 - 转换comparisonList格式
          const comparisonList = timingFeatureForm.comparisonOperators
            .filter((operator) => operator && (typeof operator === 'object' ? operator.value : operator))
            .map((operator) => {
              const opValue = typeof operator === 'object' ? operator.value : operator
              return {
                refCode: opValue,
                sort: typeof operator === 'object' ? operator.sort || 0 : 0
              }
            })
          const params = {
            id: timingFeatureForm.id, // 如果是编辑模式，需要传id
            comparisonList: comparisonList,
            progId: route.query.progId
          }

          // 调用后端API保存数据
          const response = await updateBizTProperty(params)

          if (response.bizCode === 1) {
            ElMessage.success('时机特征修改成功')
            timingFeatureDialogVisible.value = false

            // 刷新数据
            if (selectedLevelSystem.value) {
              await loadTimingFeatureData(selectedLevelSystem.value)
            }
          } else {
            ElMessage.error(`保存失败: ${response.msg}`)
          }
        } catch (error) {
          console.error('保存时机特征失败:', error)
        }
      } else {
        return false
      }
    })
  }
}

// 处理标签页切换
const handleTabChange = (tabName) => {
  if (tabName === 'mainFeature') {
    loadMainFeatureData()
  } else if (tabName === 'timingFeature') {
    fetchLevelData()
  }
}

const handleEditTimingFeature = async (row) => {
  // 确保比较符数据已加载
  if (comparisonOperators.value.length === 0) {
    await loadComparisonOperators(row.type)
  }

  // 1. 根据comparisonList是否有值来决定是否勾选'值类型常量比较通用组件'复选框
  timingFeatureForm.useConstantComparison = !!(row.comparisonList && Array.isArray(row.comparisonList) && row.comparisonList.length > 0)

  // 2. 设置comparisonList的值
  if (timingFeatureForm.useConstantComparison) {
    timingFeatureForm.comparisonOperators = row.comparisonList.map((item) => ({
      value: item.code,
      label: item.name[getLocalesKey()],
      sort: item.sort,
      id: item.id
    }))
  } else {
    timingFeatureForm.comparisonOperators = []
  }

  // 3. 设置选择器相关字段
  timingFeatureForm.useSelector = !!row.useSelector
  timingFeatureForm.selectorInstance = row.selectorInstance || ''
  timingFeatureForm.id = row.id || '' // 保存时机特征的ID用于提交时区分编辑/新增

  // 检查是否已有选中的时机系统，如果没有或不是当前时机，则重新加载
  const currentSelectedTimingId = selectedLevelSystem.value ? selectedLevelSystem.value.triggerSettingId : null
  if (!selectedLevelSystem.value || currentSelectedTimingId !== row.triggerSettingId) {
    // 从时机列表中找到对应的时机数据
    const timingData = levelTableData.data.find((item) => item.triggerSettingId === row.triggerSettingId)
    if (timingData) {
      // 重新调用handleEditLevelSystem来正确设置selectedLevelSystem
      await handleEditLevelSystem(timingData)

      // 等待DOM更新完成，确保树形控件也完成了更新
      await nextTick()
    }
  }

  // 最后才显示时机特征编辑对话框
  timingFeatureDialogVisible.value = true
}

// 主体指标参数映射弹框
const indicatorMappingDialogVisible = ref(false)
const indicatorMappingFormRef = ref(null)
const indicatorMappingForm = reactive({
  subjectPropertyId: '',
  metricsName: '',
  metricsCode: '',
  fieldType: '',
  dataMetricsInterfaceId: '',
  metricsId: '' // 指标ID，提交时使用
})
// 独立 ref，确保动态 key 的响应式正常工作
const paramMappings = ref<Record<string, string>>({})

// 指标参数列表（表格行数据）
const metricsParamList = ref<any[]>([])
// 指标参数映射下拉选项（paramMappingList）
const paramMappingOptions = ref<{ value: any; label: string }[]>([])
const metricsParamsLoading = ref(false)

// 加载指标参数映射数据（参考 AddMainFeatureDialog 调用 getMetricsParams）
const loadMetricsParams = async (modelId: any, fieldId: any) => {
  if (!modelId || !fieldId) return
  try {
    if (metricsParamList.value.length === 0) {
      metricsParamsLoading.value = true
    }
    const params = {
      modelId,
      fieldId,
      progId: route.query.progId,
      triggerSettingId: selectedLevelSystem.value?.triggerSettingId,
      edit: props.isViewMode ? false : true
    }
    const res = await getMetricsParams(params)
    if (res.bizCode === 1 && res.data) {
      metricsParamList.value = res.data.metricsParamList || []
      paramMappingOptions.value = (res.data.paramMappingList || []).map((item: any) => ({
        value: item.code,
        label: item.nameLangMap?.[getLocalesKey()] || item.code
      }))
    } else {
      metricsParamList.value = []
      paramMappingOptions.value = []
    }
  } catch (error) {
    console.error('获取指标参数映射数据失败:', error)
    metricsParamList.value = []
    paramMappingOptions.value = []
  } finally {
    metricsParamsLoading.value = false
  }
}

// 主体指标参数映射 - 编辑
const handleEditSubjectIndicator = async (row) => {
  indicatorMappingForm.subjectPropertyId = row.subjectPropertyId || ''
  indicatorMappingForm.metricsName = row.metricsName || ''
  indicatorMappingForm.metricsCode = row.metricsCode || ''
  indicatorMappingForm.fieldType = row.fieldType
  indicatorMappingForm.dataMetricsInterfaceId = row.dataMetricsInterfaceId || ''
  indicatorMappingForm.metricsId = row.fieldId || ''
  paramMappings.value = {}
  metricsParamList.value = []
  paramMappingOptions.value = []
  await loadMetricsParams(row.modelId, row.fieldId)
  // 预初始化所有参数的 key，并回显已保存的映射值
  const mappings: Record<string, string> = {}
  metricsParamList.value.forEach((param: any) => {
    // 用 paramCode 作为唯一 key，先初始化为空
    mappings[param.paramCode] = ''
    // 如果有已保存的值则回显
    if (param.paramFQN) {
      mappings[param.paramCode] = param.paramFQN
    }
  })
  paramMappings.value = mappings
  indicatorMappingDialogVisible.value = true
}

// 关闭弹框时重置
const handleCloseIndicatorMappingDialog = () => {
  if (indicatorMappingFormRef.value) {
    indicatorMappingFormRef.value.resetFields()
  }
  indicatorMappingForm.subjectPropertyId = ''
  indicatorMappingForm.metricsName = ''
  indicatorMappingForm.metricsCode = ''
  indicatorMappingForm.fieldType = ''
  indicatorMappingForm.dataMetricsInterfaceId = ''
  indicatorMappingForm.metricsId = ''
  paramMappings.value = {}
  metricsParamList.value = []
  paramMappingOptions.value = []
}

// 提交指标参数映射
const submitIndicatorMapping = async () => {
  try {
    // 构建 mappingList
    const mappingList = metricsParamList.value
      .filter((param: any) => paramMappings.value[param.paramCode])
      .map((param: any) => ({
        metricsId: indicatorMappingForm.metricsId,
        metricsParamId: param.paramId,
        paramType: param.paramType,
        paramFQN: paramMappings.value[param.paramCode]
      }))

    const params = {
      progId: route.query.progId,
      triggerSettingId: selectedLevelSystem.value?.triggerSettingId,
      subjectPropertyId: indicatorMappingForm.subjectPropertyId,
      mappingList
    }
    const response = await updateBizTMetricsMapping(params)
    if (response.bizCode === 1) {
      ElMessage.success('指标参数映射保存成功')
      indicatorMappingDialogVisible.value = false
      // 刷新列表
      if (selectedLevelSystem.value) {
        await loadSubjectIndicatorData(selectedLevelSystem.value)
      }
    } else {
      ElMessage.error(`保存失败: ${response.msg}`)
    }
  } catch (error) {
    console.error('保存指标参数映射失败:', error)
  }
}

// 处理添加主体特征
const handleAddMainFeature = () => {
  isEditFeatureMode.value = false
  editFeatureData.value = null
  mainfeatureDialogVisible.value = true
}

// 处理编辑主体特征
const handleFeatureEdit = (row) => {
  isEditFeatureMode.value = true
  editFeatureData.value = row
  mainfeatureDialogVisible.value = true
}

// 处理分页变化
const handlePageChange = (page) => {
  currentPage.value = page
  loadMainFeatureData()
}

// 处理每页显示数量变化
const handleSizeChange = (val) => {
  pageSize.value = val
  loadMainFeatureData()
}

// 处理级别搜索
const handleLevelSearch = () => {
  levelTableData.pageIndex = 1
  fetchLevelData()
}

// 处理时机分页
const handleLevelPagination = () => {
  fetchLevelData()
}

// 处理时机特征表格分页
const handleTimingFeaturePagination = () => {
  if (selectedLevelSystem.value) {
    loadTimingFeatureData(selectedLevelSystem.value)
  }
}

// 处理主体指标参数映射表格分页
const handleSubjectIndicatorPagination = () => {
  if (selectedLevelSystem.value) {
    loadSubjectIndicatorData(selectedLevelSystem.value)
  }
}

// 新建时机系统
const handleAddTiming = () => {
  // 重置表单数据
  Object.assign(form, {
    timeSelection: '',
    opportunityCode: '',
    accountHierarchy: [],
    businessScenarios: []
  })

  // 重置业务场景选项
  scenarioOptions.value.forEach((scenario) => {
    scenario.checked = false
  })

  // 显示弹框
  timingDialogVisible.value = true
}

// 编辑时机系统
const handleEditLevelSystem = async (row) => {
  try {
    // 确保时机选项已加载
    if (timeOptions.value.length === 0) {
      await loadTimeOptions()
    }

    // 从API获取业务场景选项
    const scenariosResponse = await getBusinessScenesList({
      triggerId: row.businessTriggerId
    })

    let businessScenarios = []
    if (scenariosResponse && scenariosResponse.data && Array.isArray(scenariosResponse.data)) {
      // 获取所有可能的业务场景选项
      const allScenarios = scenariosResponse.data.map((item: any) => ({
        id: item.sceneCode,
        name: item.sceneName[getLocalesKey()],
        code: item.sceneCode,
        type: item.sceneType,
        description: item.sceneName[getLocalesKey()],
        checked: false // 默认未选中
      }))

      // 获取当前时机已启用的场景
      const enabledSceneCodes = row.sceneList ? row.sceneList.map((scene) => scene.sceneCode) : []

      // 设置已启用的场景为选中状态
      businessScenarios = allScenarios.map((scenario) => ({
        ...scenario,
        checked: enabledSceneCodes.includes(scenario.code)
      }))
    }

    // 每次都重新获取层级树数据，确保数据最新
    await loadTreeData()

    // 构建映射后的数据
    const mappedData = {
      ...row,
      timeSelection: row.businessTriggerId,
      // 回显可用值账户/层级体系：支持 type=2 的"所有值账户"组节点（refId=-901 或 0）
      // 命中时会勾选当前树上所有值账户（含新建的）
      accountHierarchy: buildEchoCheckedKeys(row.scopeList, treeData.value),
      businessScenarios: businessScenarios // 包含选中状态的业务场景
    }

    selectedLevelSystem.value = mappedData
    // 切换时机时重置分页
    timingFeaturePage.pageIndex = 1
    subjectIndicatorPage.pageIndex = 1
    await nextTick()
    if (treeRef.value) {
      // 确保 accountHierarchy 是数组并且只包含字符串或数字
      let checkedKeys = []
      if (Array.isArray(mappedData.accountHierarchy)) {
        checkedKeys = mappedData.accountHierarchy.filter((key) => typeof key === 'string' || typeof key === 'number')
      }

      try {
        treeRef.value.setCheckedKeys(checkedKeys)
      } catch (error) {
        // 选中节点失败时忽略，避免阻塞编辑流程
      }
    }

    await loadTimingFeatureData(row)
    await loadSubjectIndicatorData(row)
  } catch (error) {
    console.error('加载编辑数据失败:', error)
  }
}

const findNodeIdByType = (targetType: number, treeNodes: any[]): string | null => {
  if (!treeNodes || !Array.isArray(treeNodes)) {
    return null
  }

  for (const node of treeNodes) {
    // 如果节点的 type 匹配目标类型，返回该节点的 id
    if (node.type === targetType) {
      return node.id.toString()
    }

    // 递归查找子节点
    if (node.children && Array.isArray(node.children)) {
      const foundId = findNodeIdByType(targetType, node.children)
      if (foundId) {
        return foundId
      }
    }
  }

  return null
}

// 根据已保存的 scopeList 构建回显所需的选中节点 id 列表
// - type=2 且 refId∈{-901,0}（全选值账户）：勾选组节点，el-tree 联动自动勾选其全部后代（含新建的）
// - 其他 refId=0：定位对应 type 的根节点
// - 其余：按 "type-refId" 还原
const buildEchoCheckedKeys = (scopeList, treeNodes) => {
  if (!scopeList || !Array.isArray(scopeList)) return []
  return scopeList
    .map((scope) => {
      if (scope.type === 2 && (scope.refId === -901 || scope.refId === 0)) {
        return findNodeIdByType(2, treeNodes)
      }
      if (scope.refId === 0) {
        return findNodeIdByType(scope.type, treeNodes)
      }
      return `${scope.type}-${scope.refId}`
    })
    .filter((key) => key !== null && key !== undefined)
}

// 收集 type=2 组节点（所有值账户）下全部后代的原始 id
// 子账户的 type 与组节点不同（组为 type=2，子账户为 type=3），无法按 type 过滤，需按 id 精准移除
const collectValueAccountChildIds = (treeNodes) => {
  const ids = []
  const collect = (node) => {
    if (node.children && Array.isArray(node.children)) {
      node.children.forEach((child) => {
        ids.push(child.originalId)
        collect(child)
      })
    }
  }
  const walk = (nodes) => {
    for (const node of nodes) {
      if (node.type === 2) {
        collect(node)
      } else if (node.children && Array.isArray(node.children)) {
        walk(node.children)
      }
    }
  }
  walk(treeNodes || [])
  return ids
}

// 提交：值账户组节点被勾选（即全选，el-tree 联动保证）→ 移除其全部子账户条目，只存组节点 {type:2, refId:-901}
const collapseAllValueAccountsToGroup = (scopeList, checkedKeys, treeNodes) => {
  if (!scopeList || !Array.isArray(scopeList)) return scopeList
  const groupId = findNodeIdByType(2, treeNodes)
  if (!groupId || !checkedKeys || !checkedKeys.includes(groupId)) return scopeList
  // 全选：移除组节点下全部子账户条目
  const childIds = collectValueAccountChildIds(treeNodes)
  const rest = scopeList.filter((item) => !childIds.includes(item.refId))
  // 确保存在单个组节点条目（getCheckedNodes 可能已带入组节点，去重）
  if (!rest.some((item) => item.type === 2 && (item.refId === -901 || item.refId === 0))) {
    rest.push({ type: 2, refId: -901 })
  }
  return rest
}

const actualSelectedNodes = ref([])

// 处理树节点选中状态变化（用户实际操作的节点）
const handleTreeCheckChange = (data, checked) => {
  // 我们可以根据 checked 状态来更新实际选中的节点列表
  const nodeId = data.id
  const nodeIndex = actualSelectedNodes.value.indexOf(nodeId)

  if (checked && nodeIndex === -1) {
    // 节点被选中且不在列表中，添加到列表
    actualSelectedNodes.value.push(nodeId)
  } else if (!checked && nodeIndex > -1) {
    // 节点被取消选中且在列表中，从列表移除
    actualSelectedNodes.value.splice(nodeIndex, 1)
  }
}

const handleTreeCheck = (data, checkedInfo) => {
  // 获取当前所有选中的节点（包括因父子联动而选中的节点）
  const currentCheckedKeys = treeRef.value.getCheckedKeys()

  // 更新 selectedLevelSystem 的 accountHierarchy 为当前所有选中的节点
  if (selectedLevelSystem.value) {
    selectedLevelSystem.value.accountHierarchy = currentCheckedKeys.filter((key) => typeof key === 'string' || typeof key === 'number')
  }
}

// 保存时机系统
const saveLevelSystem = async () => {
  if (!selectedLevelSystem.value) return

  try {
    // 获取当前所有选中的节点（包括因父子联动选中的）
    let selectedNodes = []
    if (treeRef.value) {
      selectedNodes = treeRef.value.getCheckedNodes(false) // false 表示不只返回叶节点
    }

    // 构建scopeList参数 - 从选中的节点中提取 type 和 refId
    let scopeList = selectedNodes
      .map((node) => {
        // 节点 ID 格式是 "type-id"，需要解析出 type 和 id
        const parts = node.id.toString().split('-')
        if (parts.length >= 2) {
          const type = parseInt(parts[0])
          const refIdStr = parts.slice(1).join('-') // 以防 ID 中包含负号
          const refId = parseInt(refIdStr)

          return {
            type: type,
            refId: refId
          }
        } else {
          console.error('Invalid node id format:', node.id)
          return null
        }
      })
      .filter((item) => item !== null) // 过滤掉无效项

    // 全选「所有值账户」时：只存组节点 {type:2, refId:-901}，不再展开写死每个账户 ID
    const checkedKeys = treeRef.value ? treeRef.value.getCheckedKeys() : []
    scopeList = collapseAllValueAccountsToGroup(scopeList, checkedKeys, treeData.value)

    // 构建sceneList参数 - 只包含已选中的场景
    const sceneList = selectedLevelSystem.value.businessScenarios
      .filter((scenario) => scenario.checked)
      .map((scenario) => ({
        sceneCode: scenario.code
      }))

    const params = {
      id: selectedLevelSystem.value.triggerSettingId, // 使用触发器设置ID
      progId: route.query.progId,
      businessTriggerId: selectedLevelSystem.value.timeSelection, // 使用timeSelection作为businessTriggerId
      scopeList: scopeList,
      sceneList: sceneList
    }

    // 调用更新API
    const response = await updateBizSetting(params)
    ElMessage.success('保存成功')

    // 刷新列表
    fetchLevelData()
    cancelEdit()
  } catch (error) {
    console.error('保存失败:', error)
  }
}

// 处理业务场景切换
const handleScenarioToggle = (scenarioIndex: number, newValue: unknown) => {
  if (selectedLevelSystem.value && selectedLevelSystem.value.businessScenarios) {
    // 将事件值统一转换为布尔值，避免类型不一致导致不可编辑
    const checked = !!newValue
    selectedLevelSystem.value.businessScenarios[scenarioIndex].checked = checked
  }
}

// 取消编辑
const cancelEdit = () => {
  selectedLevelSystem.value = null
}

// 获取适用范围名称
const getScopeNames = (businessScope) => {
  if (!businessScope || !Array.isArray(businessScope) || businessScope.length === 0) {
    return '未设置'
  }

  if (!treeData.value || treeData.value.length === 0) {
    return '数据加载中...'
  }

  // 查找对应的节点名称
  const scopeNames = businessScope.map((scope) => {
    const { type, refId } = scope
    const combinedId = `${type}-${refId}`

    // 在树形数据中查找匹配的节点
    const findNode = (nodes) => {
      for (const node of nodes) {
        if (node.id === combinedId) {
          return node.label
        }
        if (node.children && node.children.length > 0) {
          const found = findNode(node.children)
          if (found) return found
        }
      }
      return null
    }

    const name = findNode(treeData.value)
    return name || `未知节点(type:${type}, id:${refId})`
  })

  return scopeNames.join('、')
}

// 统一的数据加载方法
const loadData = async () => {
  // 根据当前激活的子 tab 加载对应数据
  if (activeTab.value === 'mainFeature') {
    await loadMainFeatureData()
  } else if (activeTab.value === 'timingFeature') {
    await fetchLevelData()
  }
  // 预加载公共数据
  await loadTreeData()
  await loadTimeOptions()
}

defineExpose({
  loadData
})
</script>

<style scoped>
.table-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin: 20px 0 10px;
}

.timing-feature-table {
  margin-top: 10px;
}

.timing-feature-table :deep(.pagination-container),
.subject-indicator-table :deep(.pagination-container) {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}

.timing-feature-table :deep(.pagination-container .el-pagination),
.subject-indicator-table :deep(.pagination-container .el-pagination) {
  margin-top: 0;
}

.subject-indicator-table {
  margin-top: 24px;
}

.table-title-bar {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 10px;
}

.table-title {
  margin: 0;
  font-size: 14px;
  font-weight: 600;
  color: #303133;
}

.table-title-tip {
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}

.timing-setting-tabs {
  margin-top: 10px;
}

.timing-chance-tab {
  padding: 20px;
}

.add-buttons {
  margin-bottom: 20px;
}

.add-buttons .el-button {
  margin-right: 10px;
  margin-bottom: 10px;
}

.main-feature-content,
.timing-feature-content {
  padding: 20px 0;
}

.pagination {
  margin-top: 20px;
  text-align: right;
}

.search-section {
  padding: 15px;
  background-color: #f5f7fa;
  margin-bottom: 15px;
  border-radius: 4px;
}

.search-row {
  display: flex;
  gap: 15px;
  align-items: center;
}

.search-input {
  width: 200px;
}

.status-select {
  width: 120px;
}

.table-section {
  flex: 1;
  overflow: hidden;
}

.table-cell-content {
  display: flex;
  flex-direction: column;
}

.cell-title {
  font-weight: bold;
  margin-bottom: 5px;
}

.cell-subtitle {
  font-size: 12px;
  color: #999;
  line-height: 1.4;
}

.placeholder-tip {
  text-align: center;
  color: #999;
  font-size: 14px;
  margin-top: -20px;
}

.timing-feature-content {
  display: flex;
  height: calc(100vh - 250px);
}

.left-panel {
  width: 410px;
  display: flex;
  flex-direction: column;
  border-right: 1px solid #ebeef5;
  padding-right: 15px;
}

.right-panel {
  flex: 1;
  padding-left: 15px;
  overflow-y: auto;
}

.action-section {
  margin-bottom: 15px;
}

.pagination-section {
  margin-top: 15px;
  display: flex;
  justify-content: flex-end;
}

.edit-form {
  padding: 20px;
}

.placeholder-text {
  color: #999;
  font-style: italic;
}

.scenario-switches {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.component-selection {
  width: 100%;
}

.component-item {
  padding: 10px;
  border: 1px solid #ebeef5;
  border-radius: 4px;
}

.component-config {
  margin-top: 10px;
  padding: 10px;
  background-color: #f5f7fa;
  border-radius: 4px;
}

.tip-text {
  font-size: 12px;
  color: #999;
  margin-top: 5px;
}

/* 指标参数映射区块 */
.metrics-params-loading {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 12px 20px;
  color: #909399;
  font-size: 13px;
}

.metrics-params-tip {
  margin: 0 20px 16px;
  padding: 10px 14px;
  background: #f4f9ff;
  border-radius: 4px;
  font-size: 13px;
  color: #606266;
  line-height: 1.6;
}

.metrics-params-block {
  margin: 0 20px 16px;
}

.metrics-params-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 10px;
}

.metrics-params-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
}

.metrics-params-table {
  border: 1px solid #ebeef5;
  border-radius: 4px;
  overflow: hidden;
}

.metrics-params-row {
  display: flex;
  align-items: center;
  border-bottom: 1px solid #ebeef5;
}

.metrics-params-row:last-child {
  border-bottom: none;
}

.metrics-params-row--header {
  background: #f5f7fa;
  font-weight: 600;
  color: #606266;
  font-size: 13px;
}

.metrics-params-cell {
  padding: 10px 14px;
  font-size: 13px;
  color: #303133;
}

.metrics-params-cell--label {
  width: 180px;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  gap: 6px;
  border-right: 1px solid #ebeef5;
}

.metrics-params-cell--value {
  flex: 1;
}

.required-tag {
  font-size: 11px;
  padding: 0 4px;
  height: 18px;
  line-height: 18px;
}

.mapping-select {
  width: 200px;
}
</style>

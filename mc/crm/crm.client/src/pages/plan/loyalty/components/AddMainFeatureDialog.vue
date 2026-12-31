<template>
  <el-dialog v-model="dialogVisible" :title="getDialogTitle()" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="140px">
      <!-- 特征选择 -->
      <el-form-item label="特征选择" prop="type">
        <el-radio-group v-model="displayType" :disabled="isReadonlyMode || props.isEditMode">
          <el-radio-button label="model">主体模型属性</el-radio-button>
          <el-radio-button label="indicator">主体指标</el-radio-button>
        </el-radio-group>
      </el-form-item>

      <el-form-item :label="displayType === 'model' ? '特征' : '指标'" prop="featureId" v-if="formData.type">
        <!-- 编辑模式下显示只读输入框，添加模式下显示树选择器 -->
        <el-input
          v-if="props.isEditMode"
          :value="featureDisplayName"
          disabled
          :placeholder="displayType === 'model' ? '请选择主体数据模型中的字段' : '选择主体指标'"
        />
        <el-tree-select
          v-else
          v-model="formData.featureId"
          :data="treeFeatureOptions"
          :props="treeSelectProps"
          :check-strictly="true"
          :default-expand-all="true"
          node-key="value"
          :placeholder="displayType === 'model' ? '请选择主体数据模型中的字段' : '选择主体指标'"
          :disabled="isReadonlyMode"
          @change="handleFeatureChange"
        >
          <template #default="{ data, node }">
            <span
              class="tree-node-content"
              :class="{
                'node-clickable': data.isField && !data.isDuplicate,
                'node-disabled': data.isMainTable && displayType === 'indicator'
              }"
              @click="(data.isAssociateTable || data.isMainTable || data.isDuplicate) && !(data.isMainTable && displayType === 'indicator') ? handleNodeClick(data, node, $event) : null"
            >
              <!-- 关联表节点可展开标识 -->
              <span
                v-if="data.isAssociateTable && !data.isDuplicate"
                class="expand-icon"
                :class="{ 'expanded': !data.collapsed }"
              ></span>
              <span class="node-label">{{ data.label }}</span>
              <span v-if="data.code" class="node-code">{{ data.code }}</span>
            </span>
          </template>
        </el-tree-select>
      </el-form-item>

      <el-row v-if="formData.featureId">
        <el-col :span="12">
          <el-form-item :label="displayType === 'model' ? '特征code' : '指标code'">
            <el-input v-model="formData.featureCode" disabled />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="值类型">
            <el-input :value="getValueTypeLabel(formData.valueType)" disabled />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 指标参数映射区块（仅在主体指标 tab 且已选择指标时显示） -->
      <template v-if="displayType === 'indicator' && formData.featureId">
        <!-- 加载中 -->
        <div v-if="metricsParamsLoading" class="metrics-params-loading">
          <el-icon class="is-loading"><i class="el-icon-loading" /></el-icon>
          <span>加载指标参数中...</span>
        </div>
        <template v-else>
          <!-- metricsParamList 为空：展示提示文案 -->
          <div v-if="metricsParamList.length === 0" class="metrics-params-tip">
            该指标可以在事件、API时机触发的规则（如：账户发放、特殊升级规则），和定时、到期触发规则（如：保级/降级规则）中使用。
          </div>
          <!-- metricsParamList 有值：展示参数映射配置 -->
          <div v-else class="metrics-params-block">
            <div class="metrics-params-header">
              <span class="metrics-params-title">指标参数映射</span>
              <el-radio-group v-model="formData.metricsParamMappingMode" :disabled="props.isEditMode && !refMapTypeEditable" size="small">
                <el-radio-button label="byTrigger">按时机设置</el-radio-button>
                <el-radio-button label="unified">统一设置</el-radio-button>
              </el-radio-group>
            </div>
            <div class="metrics-params-table">
              <!-- 表头 -->
              <div class="metrics-params-row metrics-params-row--header">
                <div class="metrics-params-cell metrics-params-cell--label">字段名</div>
                <div class="metrics-params-cell metrics-params-cell--value">
                  <span v-if="formData.metricsParamMappingMode === 'byTrigger'">映射值</span>
                  <span v-else>映射值</span>
                </div>
              </div>
              <!-- 数据行 -->
              <div
                v-for="param in metricsParamList"
                :key="param.paramDesc"
                class="metrics-params-row"
              >
                <div class="metrics-params-cell metrics-params-cell--label">
                  {{ param.paramName?.[getLocalesKey()] }}
                  <el-tag v-if="param.required" type="danger" size="small" class="required-tag">必填</el-tag>
                </div>
                <div class="metrics-params-cell metrics-params-cell--value">
                  <!-- 按时机设置：写死提示文字 -->
                  <span v-if="formData.metricsParamMappingMode === 'byTrigger'" class="by-trigger-tip">
                    请在时机中分别设置
                  </span>
                  <!-- 统一设置：下拉框 -->
                  <el-select
                    v-else
                    v-model="formData.metricsParamMappings[param.paramName]"
                    placeholder="请选择"
                    class="wd-200"
                    clearable
                  >
                    <el-option
                      v-for="opt in paramMappingOptions"
                      :key="opt.value"
                      :label="opt.label"
                      :value="opt.value"
                    />
                  </el-select>
                </div>
              </div>
            </div>
            <!-- 提示文案 -->
            <div class="metrics-params-mode-tip">
              <template v-if="formData.metricsParamMappingMode === 'byTrigger'">
                该指标可以在时间、API时机触发的规则（如：账户发放、特殊升级规则）中使用。
              </template>
              <template v-else>
                该指标仅可以在<span class="metrics-params-mode-tip--emphasis">完成参数映射的时机</span>触发的规则（如：账户发放、特殊升级规则）中使用。
              </template>
            </div>
          </div>
        </template>
      </template>

      <!-- 可用范围 -->
      <el-form-item label="可用范围" prop="scopeIds">
        <div v-if="!scopeTreeData || scopeTreeData.length === 0" class="no-data-container">暂无数据</div>
        <el-tree ref="scopeTreeRef" :data="scopeTreeData" v-else show-checkbox node-key="id" :props="treeProps" @check-change="handleScopeChange" default-expand-all />
      </el-form-item>

      <!-- 更多设置 -->
      <el-divider content-position="left">更多设置</el-divider>
      <el-form-item label="组件选择" prop="componentTypes">
        <div class="component-checkbox-group">
          <!-- 值类型常量比较组件选择 -->
          <div class="component-item">
            <el-checkbox v-model="isConstantChecked" :disabled="isComponentDisabled" label="constant" @change="handleConstantChange">值类型常量比较组件选择</el-checkbox>
            <el-select
              v-if="isConstantChecked"
              v-model="formData.componentSettings.constant"
              :disabled="isViewMode"
              multiple
              placeholder="请选择值类型常量比较组件选择"
              style="margin-top: 10px"
              class="wd-320"
              :loading="constantOptionsLoading"
            >
              <el-option v-for="item in getComponentOptions('constant')" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </div>

          <!-- 选择器组件选择 -->
          <div class="component-item">
            <el-checkbox v-model="isSelectorChecked" :disabled="isComponentDisabled" label="selector" @change="handleSelectorChange">选择器组件选择</el-checkbox>
            <el-select v-if="isSelectorChecked" v-model="formData.componentSettings.selector" :disabled="isViewMode" placeholder="请选择选择器组件选择" style="margin-top: 10px" class="wd-320">
              <el-option v-for="item in getComponentOptions('selector')" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <!-- 选择器提示信息 -->
            <div v-if="isSelectorChecked" class="selector-tip">选择器实例的返回字段值，需要与当前特征字段值匹配</div>
          </div>
        </div>
      </el-form-item>
    </el-form>

    <template #footer v-if="!isViewMode">
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">{{ props.isEditMode ? '保存' : '添加' }}</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch, computed, nextTick } from 'vue'
import { useRouter, useRoute, routeLocationKey } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { getLoyaltyScopeTree, getDraftScopeTree, getModelFields, getProgramMetrics, getMetricsParams, createSubject, getcomparisonList, updateSubject } from '@/api/loyalty/timing'
import { getLocalesKey } from '@/i18n'

interface Props {
  basicData?: any
  modelValue?: boolean
  editData?: any // 编辑模式下的数据
  isEditMode?: boolean // 编辑或添加
  isViewMode?: boolean // 查看
  scopeTreeDataProp?: any[] // 父组件已加载的范围树数据
}
const constantOptionsLoading = ref(false)
const props = withDefaults(defineProps<Props>(), {
  basicData: null,
  modelValue: false,
  editData: null,
  isEditMode: false,
  isViewMode: false,
  scopeTreeDataProp: null
})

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

const displayType = computed({
  get: () => {
    if (formData.type === '1' || formData.type === '2') {
      return 'model'
    } else if (formData.type === '3') {
      return 'indicator'
    }
    return ''
  },
  set: (value) => {
    if (value === 'model') {
      // 默认设置为 '1'，但在获取特征时会根据实际选择的字段确定具体类型
      formData.type = '1'
    } else if (value === 'indicator') {
      formData.type = '3'
    }
  }
})

const getDialogTitle = () => {
  if (props.isViewMode) {
    return '查看主体特征'
  } else if (props.isEditMode) {
    return '编辑主体特征'
  } else {
    return '添加主体特征'
  }
}

// 编辑模式下特征显示名称（用于显示可读的字段名称）
const featureDisplayName = computed(() => {
  if (props.isEditMode) {
    // 编辑模式下，优先显示 propertyName 中的语言值
    return props.editData?.propertyName?.[getLocalesKey()]
  }
  return formData.featureId
})

// 获取值类型中文名称的方法
const getValueTypeLabel = (value: number | string) => {
  const numValue = typeof value === 'string' ? parseInt(value) : value
  return valueTypeMap[numValue] || `未知类型(${numValue})`
}

const isReadonlyMode = computed(() => {
  return props.isViewMode || (props.basicData && props.basicData.versionType === 2 && props.isEditMode)
})

// 组件选择是否应该被禁用（需要先有特征选择和特征，以及值类型）
const isComponentDisabled = computed(() => {
  return props.isViewMode || !formData.type || !formData.featureId || !formData.valueType
})

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value) => emit('update:modelValue', value)
})
const loading = ref(false)
const formRef = ref<any>(null)
const scopeTreeRef = ref<any>(null)

// 添加单独的复选框状态
const isConstantChecked = ref(false)
const isSelectorChecked = ref(false)

interface FormData {
  id?: string // 主体特征ID
  type: string // 特征类型：model或indicator
  featureId: string // 特征ID
  featureCode: string // 特征code
  valueType: string // 值类型
  scopeIds: string[] // 可用范围ID数组
  componentTypes: string[] // 组件类型数组
  componentSettings: {
    constant?: string[]
    selector?: string
  } // 组件设置
  refPath?: string // 引用路径
  // 指标参数映射（type=3 时有效）
  metricsParamMappingMode: 'unified' | 'byTrigger' // 统一设置 or 按时机设置
  metricsParamMappings: Record<string, string> // paramName -> 选中的 mapping code
}

const formData = reactive<FormData>({
  id: '',
  type: '',
  featureId: '',
  featureCode: '',
  valueType: '',
  scopeIds: [],
  componentTypes: [],
  componentSettings: {
    constant: [],
    selector: ''
  },
  metricsParamMappingMode: 'unified',
  metricsParamMappings: {}
})

const route = useRoute()
// 树形选择器选项（用于模型类型）
const treeFeatureOptions = ref<any[]>([])

// 指标参数映射相关状态
const metricsParamList = ref<any[]>([])       // 参数列表（metricsParamList）
const paramMappingOptions = ref<any[]>([])    // 映射选项（paramMappingList）
const metricsParamsLoading = ref(false)       // 加载状态
const refMapTypeEditable = ref(false)         // 映射模式是否可编辑（从 editData 读取）

// 已加载的表ID集合（用于判断是否重复）
const loadedTableIds = ref<Set<string>>(new Set())

// 树形选择器配置（computed 以响应 displayType 变化）
const treeSelectProps = computed(() => ({
  value: 'value',
  label: 'label',
  children: 'children',
  disabled: (data: any) => {
    // indicator 模式下主表节点不可选
    if (data.isMainTable && displayType.value === 'indicator') return true
    // 如果节点有isDuplicate标识或isDisabled标识，则禁用
    return data.isDuplicate === true || data.isDisabled === true
  }
}))

// 组件选项
const componentOptions = ref([
  { value: 'constant', label: '值类型常量比较通用组件' },
  { value: 'selector', label: '选择器' }
])

// 组件设置选项类型
interface ComponentOption {
  value: string
  label: string
}

interface ComponentSettingOptions {
  constant: ComponentOption[]
  selector: ComponentOption[]
}

// 组件设置选项
const componentSettingOptions = ref<ComponentSettingOptions>({
  constant: [], // 初始为空，将通过接口动态加载
  selector: [
    { value: 'single', label: '单选' },
    { value: 'multiple', label: '多选' },
    { value: 'cascader', label: '级联选择' }
  ]
})

// 可用范围树数据
const scopeTreeData = ref([])

// 树组件属性
const treeProps = {
  children: 'children',
  label: 'label'
}

const validateComponentTypes = (rule: any, value: any, callback: any) => {
  if (!isConstantChecked.value && !isSelectorChecked.value) {
    callback(new Error('请选择至少一个组件类型'))
  } else {
    callback()
  }
}

const rules = reactive({
  type: [{ required: !isReadonlyMode.value, message: '请选择特征类型', trigger: 'change' }],
  featureId: [{ required: !isReadonlyMode.value, message: '请选择特征', trigger: 'change' }],
  scopeIds: [{ required: !isReadonlyMode.value, message: '请选择可用范围', trigger: 'change' }],
  componentTypes: [{ required: !isReadonlyMode.value, validator: validateComponentTypes, trigger: 'change' }]
})

// 根据refId和refItemId推断特征类型
const inferTypeFromRefIds = (refId, refItemId) => {
  // 这里需要根据实际业务逻辑来判断
  // 可能需要先获取所有数据才能确定类型
  return '1' // 默认返回1（主体模型属性）
}

// 处理常量组件选择变化
const handleConstantChange = async (val: any) => {
  const checked = Boolean(val)

  if (checked && !formData.componentTypes.includes('constant')) {
    formData.componentTypes.push('constant')

    // 编辑模式或添加模式下，自动选中所有可用选项
    if (formData.valueType) {
      // 等待数据加载完成，直接使用返回的数据
      const loadedOptions = await loadConstantComponentOptions(formData.valueType)
      if (loadedOptions && loadedOptions.length > 0) {
        const selectedValues = loadedOptions.map((item) => item.value)
        formData.componentSettings.constant = selectedValues

        // 确保DOM更新
        await nextTick()
      }
    }
  } else if (!checked && formData.componentTypes.includes('constant')) {
    const index = formData.componentTypes.indexOf('constant')
    formData.componentTypes.splice(index, 1)
    // 清空已选择的常量组件
    if (formData.componentSettings.constant) {
      formData.componentSettings.constant = []
    }
  }

  // 触发验证
  if (formRef.value) {
    formRef.value.validateField('componentTypes')
  }
}

// 处理选择器组件选择变化
const handleSelectorChange = (val: any) => {
  const checked = Boolean(val)
  if (checked && !formData.componentTypes.includes('selector')) {
    formData.componentTypes.push('selector')

    // 编辑模式下，自动选中第一个可用选项
    if (props.isEditMode) {
      const allOptions = getComponentOptions('selector')
      if (allOptions && allOptions.length > 0) {
        formData.componentSettings.selector = allOptions[0].value
      }
    }
  } else if (!checked && formData.componentTypes.includes('selector')) {
    const index = formData.componentTypes.indexOf('selector')
    formData.componentTypes.splice(index, 1)
    // 清空已选择的选项
    if (formData.componentSettings.selector) {
      formData.componentSettings.selector = ''
    }
  }

  // 触发验证
  if (formRef.value) {
    formRef.value.validateField('componentTypes')
  }
}

// 正在加载标志，防止并发重复请求
let treeDataLoading = false
// 标志位：populateEditData 内部正在设置 formData.type，跳过 watch(formData.type) 触发的请求
let isPopulatingEditData = false

const loadTreeData = async () => {
  // 如果本地已有数据则不重复请求
  if (scopeTreeData.value.length > 0) return
  // 防止并发重复请求
  if (treeDataLoading) return
  treeDataLoading = true
  try {
    const fetchTree = props.isViewMode ? getLoyaltyScopeTree : getDraftScopeTree
    const response = await fetchTree({ progId: route.query.progId, langCode: getLocalesKey() })
    scopeTreeData.value = transformTreeData(response.data)

    // 在添加模式下，默认选中所有子节点
    if (!props.isEditMode && !props.isViewMode && scopeTreeData.value.length > 0) {
      // 使用 nextTick 确保DOM更新后再设置选中状态
      await nextTick()

      nextTick(() => {
        if (scopeTreeRef.value) {
          // 获取所有节点ID
          const allNodeIds = getAllNodeIds(scopeTreeData.value)
          // 设置树的选中状态
          scopeTreeRef.value.setCheckedKeys(allNodeIds)
          // 同步更新formData中的scopeIds
          formData.scopeIds = allNodeIds
        }
      })
    }
  } catch (error) {
    console.error('获取树形数据失败:', error)
  } finally {
    treeDataLoading = false
  }
}

// 获取树形数据中所有节点的ID
const getAllNodeIds = (nodes: any[]): string[] => {
  let ids: string[] = []
  for (const node of nodes) {
    // 确保节点有ID才添加，同时转换为字符串
    if (node.id !== undefined && node.id !== null) {
      ids.push(String(node.id))
    }
    if (node.children && node.children.length > 0) {
      ids = ids.concat(getAllNodeIds(node.children))
    }
  }
  return ids
}

const transformTreeData = (data) => {
  if (!data || !Array.isArray(data)) {
    return []
  }
  return data.map((item) => ({
    id: String(item.id), // 确保id是字符串类型，便于匹配
    label: item.name, // el-tree 默认使用 label 作为显示文本
    type: item.type,
    children: item.children && Array.isArray(item.children) ? transformTreeData(item.children) : []
  }))
}

// 辅助函数：截取metaCode中冒号后面的部分
const extractAfterColon = (metaCode: string): string => {
  if (!metaCode) return ''
  const colonIndex = metaCode.indexOf(':')
  return colonIndex > -1 ? metaCode.substring(colonIndex + 1) : metaCode
}

// 处理主体特征模型&指标数据
const transformModelData = (data: any) => {
  // 处理数据，无论是对象还是数组格式
  let dataArray: any[] = []
  if (Array.isArray(data)) {
    // 如果是数组格式
    dataArray = data
  } else if (data && typeof data === 'object') {
    // 如果是单个对象格式
    dataArray = [data]
  }

  const result: any[] = []

  dataArray.forEach((item, index) => {
    // 检查是否是有效的数据项
    if (!item || typeof item !== 'object') {
      return
    }

    // 创建主表节点（最上层）
    if (item.tableId) {
      // 记录主表ID
      loadedTableIds.value.add(String(item.tableId))
      const mainTableNode: any = {
        value: `${item.tableId}`,
        label: `${item.tableName[getLocalesKey()]}`,
        code: item.tableMetaCode,
        type: 'mainTable', // 主表类型
        isMainTable: true, // 标识为主表
        children: []
      }

      // 1. 添加主表的fieldList字段
      if (item.fieldList && Array.isArray(item.fieldList)) {
        item.fieldList.forEach((field: any) => {
          if (field.id) {
            // 兼容 fieldType 和 valueType 两种字段名（model 用 fieldType，indicator 可能用 valueType）
            const resolvedFieldType = field.fieldType ?? field.valueType
            mainTableNode.children.push({
              value: `${field.id}`,
              label: `${field.fieldName[getLocalesKey()]}`,
              code: field.fieldCode,
              type: 'field',
              fieldType: resolvedFieldType,
              valueTypeLabel: getValueTypeLabel(resolvedFieldType),
              fieldCategory: field.fieldCategory,
              parentId: item.tableId,
              parentTableType: 'mainTable', // 标识来自主表
              isField: true, // 标识为字段节点
              refPath: `${item.tableCode}:${extractAfterColon(field.metaCode)}`, // 主表字段的refPath：tableCode + 冒号 + metaCode冒号后的部分
              isDisabled: field.exists === true // 如果exists为true，禁用该字段
            })
          }
        })
      }

      // 2. 添加associateTables关联表节点
      if (item.associateTables && Array.isArray(item.associateTables)) {
        item.associateTables.forEach((associate: any, assocIndex: number) => {
          if (associate.associateTableId) {
            // 记录关联表ID
            loadedTableIds.value.add(String(associate.associateTableId))

            // 创建关联表节点
            const associateTableNode: any = {
              value: `${associate.associateTableId}`,
              label: `${associate.associateDisplayName}`,
              code: extractAfterColon(associate.associateTableMetaCode), // 显示 associateTableMetaCode 冒号后的字符串
              type: 'associateTable', // 关联表类型
              isAssociateTable: true, // 标识为关联表
              parentId: item.tableId,
              parentTableType: 'mainTable', // 标识来自主表
              collapsed: true, // 初始状态为收起
              loaded: false, // 初始状态为未加载
              children: associate.fieldList && Array.isArray(associate.fieldList) ? [] : [],
              associateTableMetaCode: associate.associateTableMetaCode, // 保存关联表的mateCode
              parentRefPath: `${item.tableCode}`, // 保存父级refPath（主表的tableCode）
              refPath: `${item.tableCode}:${extractAfterColon(associate.associateTableMetaCode)}` // 当前节点的refPath：主表tableCode + 冒号 + 截取mateCode冒号后的部分
            }

            // 如果关联表有fieldList，直接添加为字段
            if (associate.fieldList && Array.isArray(associate.fieldList)) {
              associate.fieldList.forEach((field: any) => {
                if (field.id) {
                  const resolvedFieldType = field.fieldType ?? field.valueType
                  associateTableNode.children.push({
                    value: `${field.id}`,
                    label: `${field.fieldName[getLocalesKey()]}`,
                    code: field.fieldCode,
                    type: 'field',
                    fieldType: resolvedFieldType,
                    valueTypeLabel: getValueTypeLabel(resolvedFieldType),
                    fieldCategory: field.fieldCategory,
                    parentId: associate.associateTableId,
                    parentTableType: 'associateTable', // 标识来自关联表
                    associateTableId: associate.associateTableId, // 保存关联表ID
                    isField: true, // 标识为字段节点
                    refPath: `${item.tableCode}:${extractAfterColon(associate.associateTableMetaCode)}:${extractAfterColon(field.metaCode)}`, // 字段的refPath：主表tableCode + 冒号 + 关联表mateCode冒号后部分 + 冒号 + 字段metaCode冒号后部分
                    isDisabled: field.exists === true // 如果exists为true，禁用该字段
                  })
                }
              })
            }

            mainTableNode.children.push(associateTableNode)
          }
        })
      }

      result.push(mainTableNode)
    }
  })
  return result
}

// 处理范围选择变化
const handleScopeChange = () => {
  if (scopeTreeRef.value) {
    formData.scopeIds = scopeTreeRef.value.getCheckedKeys()
  }
}

// 获取组件标签
const getComponentLabel = (component: string) => {
  const option = componentOptions.value.find((item) => item.value === component)
  return option ? option.label : component
}

// 获取组件设置选项
const getComponentOptions = (component: string) => {
  if (component === 'constant' && formData.valueType) {
    // 如果是 constant 类型且已选择值类型，调用接口获取选项
    return componentSettingOptions.value.constant
  }
  return (componentSettingOptions.value as any)[component] || []
}

// 获取特征选项
const fetchFeatureOptions = async () => {
  if (displayType.value) {
    try {
      let param = { progId: route.query.progId }
      let res
      if (displayType.value === 'model') {
        res = await getModelFields(param)
      } else {
        res = await getProgramMetrics(param)
      }

      if (res.bizCode === 1 && res.data) {
        treeFeatureOptions.value = transformModelData(res.data)
      }
    } catch (error) {
      console.error('获取指标数据失败:', error)
    }
  } else {
    featureOptions.value = []
    treeFeatureOptions.value = []
  }
}

// 根据refId和refItemId查找特征信息
const findFeatureInfoByRefIds = (refId, refItemId) => {
  if (!treeFeatureOptions.value || !refId || !refItemId) {
    return null
  }

  // 遍历树形结构查找匹配的特征
  const findFeature = (nodes) => {
    for (const node of nodes) {
      // 优先查找字段节点（直接匹配 refItemId）
      if (node.isField && node.value === refItemId?.toString()) {
        return {
          type: node.fieldCategory?.toString() || formData.type,
          featureId: node.value,
          featureCode: node.code || node.label,
          valueType: node.fieldType?.toString() || '',
          refPath: node.refPath || '' // 返回 refPath
        }
      }

      // 递归检查子节点
      if (node.children && node.children.length > 0) {
        const result = findFeature(node.children)
        if (result) return result
      }
    }
    return null
  }

  const result = findFeature(treeFeatureOptions.value)
  return result
}

watch(
  () => props.editData,
  async (newVal, oldVal) => {
    // 仅当对话框已打开、oldVal 也有值（非首次打开）、且 id 真正发生切换时才重新填充
    // 首次打开时 oldVal 为 null，由 watch(dialogVisible) 统一处理，避免两者同时触发重复调用接口
    if (newVal && oldVal && props.isEditMode && dialogVisible.value && newVal?.id !== oldVal?.id) {
      await populateEditData(newVal)
    }
  },
  { immediate: false }
)

// 将填充编辑数据的逻辑提取为独立函数
const populateEditData = async (editData) => {
  // 防止并发重入：若上一次填充尚未完成，直接跳过（同一弹框打开动作不应并发执行两次）
  if (isPopulatingEditData) return
  // 整个填充过程期间阻止 watch(formData.type/valueType) 触发接口请求，避免重复调用
  isPopulatingEditData = true
  try {
    resetForm()

    // 先加载可用范围数据
    await loadTreeData()

    // 填充编辑数据到表单
    formData.id = editData.id
    formData.type = editData.type?.toString() || ''

    // 根据 type 获取相应的特征选项
    await fetchFeatureOptionsByType(formData.type)

    // 等待数据加载完成后设置特征信息
    await nextTick()

    // 编辑模式下，直接从接口返回的数据读取特征值
    if (props.isEditMode) {
      // 特征code取propertyMateCode
      formData.featureCode = editData.propertyMetaCode || ''
      // 值类型对应valueType的映射值
      formData.valueType = editData.valueType?.toString() || ''
      // refPath直接从接口数据获取
      formData.refPath = editData.refPath || ''
    } else {
      // 添加模式下，根据refId和refItemId设置featureId
      const featureInfo = findFeatureInfoByRefIds(editData.refId, editData.refItemId)
      if (featureInfo) {
        formData.featureCode = featureInfo.featureCode
        formData.valueType = featureInfo.valueType?.toString() || ''
        formData.refPath = featureInfo.refPath || ''
      } else {
        console.error('未找到对应的特征信息', editData.refId, editData.refItemId)
      }
    }

    // 从 editData 读取 refMapTypeEditable（不受 type 限制），兼容布尔和数字1
    refMapTypeEditable.value = !!editData.refMapTypeEditable

    // 若是指标类型，先加载指标参数映射并回显，再赋值 featureId 触发区块渲染，避免闪跳
    if (formData.type === '3') {
      const refItemId = props.isEditMode
        ? editData.refItemId?.toString() || ''
        : findFeatureInfoByRefIds(editData.refId, editData.refItemId)?.featureId || ''

      if (refItemId) {
        const findNodeByValue = (nodes: any[], targetValue: string): any => {
          for (const node of nodes) {
            if (node.value === targetValue) return node
            if (node.children?.length) {
              const found = findNodeByValue(node.children, targetValue)
              if (found) return found
            }
          }
          return null
        }
        const indicatorNode = findNodeByValue(treeFeatureOptions.value, refItemId)
        const modelId = indicatorNode?.parentId ?? editData.refId
        await fetchMetricsParams({
          modelId,
          fieldId: refItemId,
          progId: route.query.progId,
        })
        // 回显映射模式：refMapType 2=byTrigger 3=unified
        if (editData.refMapType === 2) {
          formData.metricsParamMappingMode = 'byTrigger'
        } else {
          formData.metricsParamMappingMode = 'unified'
        }
        // 回显映射值：直接从 metricsParamList 中每项的 paramFQN 作为下拉框的选中值
        if (metricsParamList.value.length > 0) {
          const mappings: Record<string, string> = {}
          metricsParamList.value.forEach((param: any) => {
            if (param.paramName && param.paramFQN) {
              mappings[param.paramName] = param.paramFQN
            }
          })
          formData.metricsParamMappings = mappings
        }
      }
    }

    // 数据全部就绪后再赋值 featureId，触发指标参数区块一次性渲染
    if (props.isEditMode) {
      formData.featureId = editData.refItemId?.toString() || ''
    } else {
      const featureInfo = findFeatureInfoByRefIds(editData.refId, editData.refItemId)
      if (featureInfo) {
        formData.featureId = featureInfo.featureId
      }
    }

    // 等待 DOM 更新
    await nextTick()

    // 映射可用范围
    if (editData.businessScope && Array.isArray(editData.businessScope)) {
      formData.scopeIds = []

      const getAllNodes = (nodes) => {
        let allNodes = []
        for (const node of nodes) {
          allNodes.push(node)
          if (node.children && node.children.length > 0) {
            allNodes = allNodes.concat(getAllNodes(node.children))
          }
        }
        return allNodes
      }

      const allTreeNodes = getAllNodes(scopeTreeData.value)

      editData.businessScope.forEach(scope => {
        const matchedNode = allTreeNodes.find(node => node.id === scope.refId?.toString())
        if (matchedNode) {
          formData.scopeIds.push(matchedNode.id)
        }
      })
    }

    // 设置组件选择状态和配置
    await setComponentSettingsFromEditData(editData)

    // 设置树形选择器的选中状态
    if (scopeTreeRef.value && formData.scopeIds.length > 0) {
      await nextTick()
      scopeTreeRef.value.setCheckedKeys(formData.scopeIds)
    }

    // 触发表单验证
    if (formRef.value) {
      await nextTick()
      formRef.value.clearValidate()
    }
  } finally {
    isPopulatingEditData = false
  }
}
// 添加新的函数来处理编辑数据中的组件设置
const setComponentSettingsFromEditData = async (editData: any) => {
  // 重置组件选择状态
  isConstantChecked.value = false
  isSelectorChecked.value = false
  formData.componentTypes = []
  formData.componentSettings = {
    constant: [],
    selector: ''
  }

  // 处理 comparisonList 来设置 constant 组件
  if (editData.comparisonList && Array.isArray(editData.comparisonList) && editData.comparisonList.length > 0) {
    // 先加载常量组件选项
    if (formData.valueType) {
      await loadConstantComponentOptions(formData.valueType)
    }

    // 使用 code 值作为选中的值
    const constantCodes = editData.comparisonList.map((item) => item.code)
    if (constantCodes.length > 0) {
      isConstantChecked.value = true
      if (!formData.componentTypes.includes('constant')) {
        formData.componentTypes.push('constant')
      }
      formData.componentSettings.constant = constantCodes
    }
  }
}

// 根据类型获取特征选项
const fetchFeatureOptionsByType = async (type) => {
  try {
    let param = { progId: route.query.progId }
    let res
    if (type === '1' || type === '2') {
      // 主体模型属性或主体衍生属性
      res = await getModelFields(param)
    } else if (type === '3') {
      // 主体指标
      res = await getProgramMetrics(param)
    } else {
      // 默认获取模型数据
      res = await getModelFields(param)
    }

    if (res.bizCode === 1 && res.data) {
      treeFeatureOptions.value = transformModelData(res.data)
    }
  } catch (error) {
    console.error('获取特征选项失败:', error)
  }
}

// 添加清空特征相关数据的方法
const clearFeatureRelatedData = () => {
  formData.featureId = ''
  formData.featureCode = ''
  formData.valueType = ''
  treeFeatureOptions.value = [] // 清空树形选择器的选项

  // 重置组件选择状态
  isConstantChecked.value = false
  isSelectorChecked.value = false
  formData.componentTypes = []
  formData.componentSettings = {
    constant: [],
    selector: ''
  }

  // 清空 comparison 列表选项（切换特征/指标类型时重置）
  componentSettingOptions.value.constant = []

  // 重置指标参数映射状态
  resetMetricsParams()

  // 强制更新UI
  nextTick(() => {
    if (formRef.value) {
      formRef.value.clearValidate(['featureId', 'componentTypes']) // 清除特征选择和组件类型的验证错误
    }
  })
}

watch(
  () => formData.type,
  async (newVal) => {
    // populateEditData 内部设置 formData.type 时跳过，避免重复请求
    if (isPopulatingEditData) return
    if (newVal && !isReadonlyMode.value) {
      // 非已发布状态可以编辑
      clearFeatureRelatedData()
      await fetchFeatureOptions()
    } else {
      // 在编辑模式下，如果树形数据为空，也需要获取数据
      if (displayType.value === 'model') {
        await fetchFeatureOptionsByType('1') // 传入 '1' 来获取模型数据
      } else {
        await fetchFeatureOptionsByType('3') // 传入 '3' 来获取指标数据
      }
    }
  }
)

watch(
  () => [formData.valueType, isConstantChecked.value],
  async ([newIsConstantChecked]) => {
    if (!newIsConstantChecked) {
      // 如果取消选中常量组件，清空选项
      componentSettingOptions.value.constant = []
    }
  },
  { immediate: false } // 避免初始触发
)

// 加载常量比较组件选项
const loadConstantComponentOptions = async (valueType: string) => {
  if (!valueType) {
    componentSettingOptions.value.constant = []
    return
  }

  constantOptionsLoading.value = true
  try {
    const res = await getcomparisonList({ fieldType: valueType })
    if (res.bizCode === 1 && res.data && Array.isArray(res.data)) {
      // 转换数据格式为组件选项
      componentSettingOptions.value.constant = res.data.map((item) => ({
        value: item.code,
        label: item.name[getLocalesKey()]
      }))
      return componentSettingOptions.value.constant
    } else {
      componentSettingOptions.value.constant = []
      return []
    }
  } catch (error) {
    componentSettingOptions.value.constant = []
    return []
  } finally {
    constantOptionsLoading.value = false
  }
}

// 统一的节点点击处理
const handleNodeClick = async (data: any, node: any, event: MouseEvent) => {

  // indicator 模式下不处理节点点击（无关联表懒加载）
  if (displayType.value !== 'model') {
    event.stopPropagation()
    return
  }

  // 如果节点被标记为重复，不允许点击
  if (data.isDuplicate) {
    // 阻止事件冒泡，防止下拉框关闭或选中
    event.stopPropagation()
    return
  }

  // 判断节点类型
  if (data.isMainTable) {
    event.stopPropagation()
    return
  }

  if (data.isAssociateTable) {
    event.stopPropagation()
    
    // 已加载则切换展开/收起状态
    if (data.loaded) {
      const toggleNodeChildren = (nodes: any[]): boolean => {
        for (const n of nodes) {
          // 精确匹配当前点击的节点实例：value + parentId + parentTableType
          if (n.value === data.value && n.parentId === data.parentId && n.parentTableType === data.parentTableType) {
            if (n.collapsed) {
              // 还原子节点
              n.children = n._backupChildren || []
              n.collapsed = false
            } else {
              // 备份并清空子节点以收起
              n._backupChildren = JSON.parse(JSON.stringify(n.children || []))
              n.children = []
              n.collapsed = true
            }
            return true
          }
          if (n.children && n.children.length > 0) {
            const found = toggleNodeChildren(n.children)
            if (found) return true
          }
        }
        return false
      }
      
      toggleNodeChildren(treeFeatureOptions.value)
      
      // 触发视图更新
      treeFeatureOptions.value = JSON.parse(JSON.stringify(treeFeatureOptions.value))
      await nextTick()
      return
    }

    try {
      const param = {
        progId: route.query.progId,
        modelId: data.value // 使用关联表的ID作为modelId
      }
      const res = await getModelFields(param)

      if (res.bizCode === 1 && res.data) {
        // 处理返回的数据：提取fieldList和associateTables
        let childFields: any[] = []

        const processModelData = (modelItem: any) => {
          // 注意：当通过modelId查询关联表时，返回的tableId就是当前表本身
          // 所以不应该将tableId作为子节点，而是只处理fieldList和associateTables

          // 获取当前关联表的refPath（已经在创建节点时设置）
          const currentRefPath = data.refPath || ''

          // 处理fieldList字段 - 直接作为当前关联表的子字段
          if (modelItem.fieldList && Array.isArray(modelItem.fieldList)) {
            modelItem.fieldList.forEach((field: any) => {
              if (field.id) {
                childFields.push({
                  value: `${field.id}`,
                  label: `${field.fieldName[getLocalesKey()]}`,
                  code: field.fieldCode,
                  type: 'field',
                  fieldType: field.fieldType,
                  valueTypeLabel: getValueTypeLabel(field.fieldType),
                  fieldCategory: field.fieldCategory,
                  parentId: data.value, // 使用当前关联表的ID
                  parentTableType: 'associateTable',
                  associateTableId: data.value,
                  isField: true,
                  refPath: `${currentRefPath}:${extractAfterColon(field.metaCode)}`, // 累加字段的metaCode（截取冒号后部分）
                  isDisabled: field.exists === true // 如果exists为true，禁用该字段
                })
              }
            })
          }

          // 处理associateTables - 作为子关联表
          if (modelItem.associateTables && Array.isArray(modelItem.associateTables)) {
            modelItem.associateTables.forEach((associate: any) => {
              if (associate.associateTableId) {
                const associateTableIdStr = String(associate.associateTableId)

                // 检查该关联表ID是否已在loadedTableIds集合中
                const isDuplicate = loadedTableIds.value.has(associateTableIdStr)

                // 构建子关联表的refPath（截取mateCode冒号后的部分）
                const subRefPath = `${currentRefPath}:${extractAfterColon(associate.associateTableMetaCode)}`

                const subAssociateNode: any = {
                  value: associateTableIdStr,
                  label: `${associate.associateDisplayName}`,
                  code: extractAfterColon(associate.associateTableMetaCode), // 显示 associateTableMetaCode 冒号后的字符串
                  type: 'associateTable',
                  isAssociateTable: true,
                  parentId: data.value,
                  parentTableType: 'associateTable',
                  collapsed: true, // 初始状态为收起
                  loaded: false, // 初始状态为未加载
                  children: associate.fieldList && Array.isArray(associate.fieldList) ? [] : [],
                  associateTableMetaCode: associate.associateTableMetaCode, // 保存mateCode
                  parentRefPath: currentRefPath, // 保存父级refPath
                  refPath: subRefPath // 当前节点的refPath
                }

                // 如果重复，标记为不可点击
                if (isDuplicate) {
                  subAssociateNode.isDuplicate = true
                } else {
                  // 如果不重复，添加到集合中
                  loadedTableIds.value.add(associateTableIdStr)
                }

                // 如果有fieldList，直接添加
                if (associate.fieldList && Array.isArray(associate.fieldList)) {
                  associate.fieldList.forEach((field: any) => {
                    if (field.id) {
                      subAssociateNode.children.push({
                        value: `${field.id}`,
                        label: `${field.fieldName[getLocalesKey()]}`,
                        code: field.fieldCode,
                        type: 'field',
                        fieldType: field.fieldType,
                        valueTypeLabel: getValueTypeLabel(field.fieldType),
                        fieldCategory: field.fieldCategory,
                        parentId: associate.associateTableId,
                        parentTableType: 'associateTable',
                        associateTableId: associate.associateTableId,
                        isField: true,
                        refPath: `${subRefPath}:${extractAfterColon(field.metaCode)}`, // 累加字段的metaCode（截取冒号后部分）
                        isDisabled: field.exists === true // 如果exists为true，禁用该字段
                      })
                    }
                  })
                }

                childFields.push(subAssociateNode)
              }
            })
          }
        }

        // 处理返回的数据（可能是对象或数组）
        if (Array.isArray(res.data)) {
          res.data.forEach(item => processModelData(item))
        } else if (res.data && typeof res.data === 'object') {
          processModelData(res.data)
        }

        // 找到当前关联表节点并添加子节点
        if (childFields.length > 0) {
          const findAndUpdateNode = (nodes: any[]): boolean => {
            for (const node of nodes) {
              // 精确匹配当前点击的节点实例：value + parentId + parentTableType
              if (node.value === data.value && node.parentId === data.parentId && node.parentTableType === data.parentTableType) {
                // 直接设置子节点
                node.children = childFields
                // 标记为已加载（记录在节点实例上，避免影响其他同值节点）
                node.loaded = true
                node.collapsed = false
                return true
              }
              // 递归搜索子节点
              if (node.children && node.children.length > 0) {
                const found = findAndUpdateNode(node.children)
                if (found) return found
              }
            }
            return false
          }

          const updated = findAndUpdateNode(treeFeatureOptions.value)

          // 强制更新视图 - 创建新的数组引用以触发响应式更新
          treeFeatureOptions.value = JSON.parse(JSON.stringify(treeFeatureOptions.value))

          // 强制更新视图
          await nextTick()
        }
      }
    } catch (error) {
      console.error('加载关联表子节点数据失败:', error)
    }
  }
}

// 处理特征选择变化（处理选中值）
const handleFeatureChange = async (value: any) => {
  if (!value) return

  // 根据选择的特征ID获取对应的特征信息
  const findFeatureByValue = (nodes: any[], targetValue: string): any => {
    for (const node of nodes) {
      if (node.value === targetValue) {
        return node
      }
      if (node.children && node.children.length > 0) {
        const found = findFeatureByValue(node.children, targetValue)
        if (found) return found
      }
    }
    return null
  }

  const selectedFeature = findFeatureByValue(treeFeatureOptions.value, value)
  if (selectedFeature) {
    // 自动填充特征code和值类型
    formData.featureCode = selectedFeature.code || selectedFeature.label
    // 使用 fieldType 或 valueType 作为值类型（指标节点可能使用 valueType）
    formData.valueType = selectedFeature.fieldType?.toString() || selectedFeature.valueType?.toString() || ''
    // 设置 refPath（如果节点有 refPath 属性）
    if (selectedFeature.refPath) {
      formData.refPath = selectedFeature.refPath
    }

    // 指标类型时，调用 getMetricsParams 获取参数映射信息
    if (displayType.value === 'indicator' && selectedFeature.isField) {
      // 切换指标时先重置映射值，但不清空列表（避免闪烁）
      formData.metricsParamMappings = {}
      formData.metricsParamMappingMode = 'unified'
      await fetchMetricsParams({
        modelId: selectedFeature.parentId,
        fieldId: selectedFeature.value,
        progId: route.query.progId
      })
    } else {
      // 切换到非指标或清空时，重置指标参数数据
      resetMetricsParams()
    }
  }
}

// 获取指标参数映射数据
const fetchMetricsParams = async (params: { modelId: any; fieldId: any; progId: any; triggerSettingId?: number }) => {
  // 仅在无历史数据时才显示 loading，避免闪烁
  if (metricsParamList.value.length === 0) {
    metricsParamsLoading.value = true
  }
  try {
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
    console.error('获取指标参数失败:', error)
    metricsParamList.value = []
    paramMappingOptions.value = []
  } finally {
    metricsParamsLoading.value = false
  }
}

// 重置指标参数相关状态
const resetMetricsParams = () => {
  metricsParamList.value = []
  paramMappingOptions.value = []
  formData.metricsParamMappingMode = 'unified'
  formData.metricsParamMappings = {}
  refMapTypeEditable.value = false
}

// 监听 valueType 变化，重新获取 getcomparisonList（特征/指标切换后 valueType 更新时触发）
watch(
  () => formData.valueType,
  async (newVal, oldVal) => {
    if (!newVal || !formData.featureId) {
      componentSettingOptions.value.constant = []
      return
    }
    // valueType 未发生实质变化时不重复请求
    if (newVal === oldVal) return
    // populateEditData 执行期间由 setComponentSettingsFromEditData 统一加载，此处跳过
    if (isPopulatingEditData) return

    // 重新获取 comparison 列表
    const options = await loadConstantComponentOptions(newVal)

    // 如果不是编辑模式和查看模式，自动勾选常量组件并全选所有选项
    if (!props.isEditMode && !props.isViewMode) {
      isConstantChecked.value = true
      if (!formData.componentTypes.includes('constant')) {
        formData.componentTypes.push('constant')
      }
      formData.componentSettings.constant = (options || []).map((item) => item.value)
      await nextTick()
      if (formRef.value) {
        formRef.value.validateField('componentTypes')
      }
    }
  }
)

onMounted(() => {})

// 监听对话框显示状态
watch(dialogVisible, async (newVisible) => {
  if (newVisible && props.isEditMode && props.editData) {
    // 对话框打开且为编辑模式，填充数据
    await populateEditData(props.editData)
  } else if (newVisible && !props.isEditMode && !props.isViewMode) {
    // 添加模式，重置表单并加载数据
    resetForm()
    loadTreeData()
    displayType.value = 'model'
  }
})

// 关闭对话框
const handleClose = () => {
  dialogVisible.value = false
  resetForm()
}

// 重置表单
const resetForm = () => {
  formData.type = ''
  formData.featureId = ''
  formData.featureCode = ''
  formData.valueType = ''
  formData.scopeIds = []
  formData.componentTypes = []
  formData.componentSettings = {}
  formData.refPath = '' // 清空refPath
  formData.metricsParamMappingMode = 'unified'
  formData.metricsParamMappings = {}

  isConstantChecked.value = false
  isSelectorChecked.value = false

  // 清空特征选项
  treeFeatureOptions.value = []

  // 清空指标参数状态
  metricsParamList.value = []
  paramMappingOptions.value = []
  refMapTypeEditable.value = false

  // 清空已加载的表ID集合
  loadedTableIds.value.clear()

  // 清空可用范围树数据，并重置加载标志，确保下次打开弹框时重新请求
  scopeTreeData.value = []
  treeDataLoading = false

  formRef.value?.clearValidate()

  // 重置树形选择器
  nextTick(() => {
    if (scopeTreeRef.value) {
      scopeTreeRef.value.setCheckedKeys([])
    }
  })
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return

  // 验证表单
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  // 根据选择的特征类型确定参数
  let type, refId, refItemId, refPath

  if (formData.type) {
    // 编辑模式：直接使用 editData 中的原始数据
    if (props.isEditMode && props.editData) {
      type = parseInt(formData.type)
      refId = props.editData.refId?.toString()
      refItemId = props.editData.refItemId?.toString()
      refPath = props.editData.refPath || ''
    } else {
      // 添加模式：从树形结构中获取相关信息
      const findFeatureByValue = (nodes: any[], targetValue: string): any => {
        for (const node of nodes) {
          if (node.value === targetValue) {
            return node
          }
          if (node.children && node.children.length > 0) {
            const found = findFeatureByValue(node.children, targetValue)
            if (found) return found
          }
        }
        return null
      }

      const selectedFeature = findFeatureByValue(treeFeatureOptions.value, formData.featureId)
      if (!selectedFeature) {
        ElMessage.error('未找到选择的特征信息')
        return
      }

      // 根据 fieldCategory 确定类型
      if (selectedFeature.fieldCategory === 1) {
        // 普通字段 - 主体属性
        type = 1
        refId = selectedFeature.parentId // 关联模型ID（表ID）
        refItemId = selectedFeature.value // 关联模型字段ID
        refPath = selectedFeature.refPath || ''
      } else if (selectedFeature.fieldCategory === 2) {
        // 衍生字段 - 主体衍生属性
        type = 2
        refId = selectedFeature.parentId // 关联模型ID
        refItemId = selectedFeature.value // 关联模型字段ID
        refPath = selectedFeature.refPath || ''
      } else if (selectedFeature.fieldCategory === 3) {
        // 指标
        type = 3
        refId = selectedFeature.parentId // 关联模型ID
        refItemId = selectedFeature.value // 指标ID
        refPath = selectedFeature.refPath || ''
      } else {
        // 默认作为普通字段处理
        type = 1
        refId = selectedFeature.parentId
        refItemId = selectedFeature.value
        refPath = selectedFeature.refPath || ''
      }
    }
  } else {
    ElMessage.error('请选择正确的特征类型')
    return
  }
  // 获取选中的节点 ID
  const checkedKeys = scopeTreeRef.value.getCheckedKeys()

  // 获取去重后的有效节点 ID
  const effectiveNodeIds = getEffectiveNodeIds(scopeTreeData.value, checkedKeys)

  // 根据选中的范围ID，从scopeTreeData中查找对应的节点信息，构建scopeList
  const scopeList = effectiveNodeIds
    .map((scopeId) => {
      // 从scopeTreeData中查找对应的节点
      const findNodeById = (nodes: any[], id: string): any => {
        for (const node of nodes) {
          if (node.id === id) {
            return node
          }
          if (node.children && node.children.length > 0) {
            const found = findNodeById(node.children, id)
            if (found) return found
          }
        }
        return null
      }

      const node = findNodeById(scopeTreeData.value, scopeId)
      if (node) {
        return {
          type: node.type || 'default', // 确保type有默认值
          refId: scopeId // 使用选中的范围ID作为refId
        }
      }
      return null // 如果找不到节点，返回null
    })
    .filter((item) => item !== null) // 过滤掉null值

  const comparisonList =
    formData.componentSettings.constant && Array.isArray(formData.componentSettings.constant)
      ? formData.componentSettings.constant.map((code: string, index: number) => ({
          refCode: code,
          sort: 0
        }))
      : []

  const params: any = {
    id: props.isEditMode ? formData.id : '',
    progId: route.query.progId,
    type,
    refId,
    refItemId,
    refPath: refPath || '',
    scopeList,
    comparisonList
  }

  // type=3（主体指标）时，追加指标参数映射相关字段
  if (formData.type === '3') {
    // refMapType: 1=无需映射, 2=按时机参数映射, 3=统一设置
    if (metricsParamList.value.length === 0) {
      params.refMapType = 1
    } else if (formData.metricsParamMappingMode === 'byTrigger') {
      params.refMapType = 2
    } else {
      params.refMapType = 3
    }

    // refMapType=3 时构建 metricsMappingList
    if (params.refMapType === 3) {
      params.metricsMappingList = metricsParamList.value
        .filter((param) => formData.metricsParamMappings[param.paramName])
        .map((param) => ({
          metricsParamId: param.paramId,
          paramFQN: formData.metricsParamMappings[param.paramName]
        }))
    }
  }

  loading.value = true

  try {
    let response
    if (props.isEditMode) {
      // 编辑模式
      response = await updateSubject(params)
    } else {
      // 添加模式
      response = await createSubject(params)
    }
    if (response && response.bizCode === 1) {
      ElMessage.success('主体特征创建成功')
      resetForm()
      emit('confirm')
      dialogVisible.value = false
    } else {
      ElMessage.error(response?.msg || '操作失败')
    }
  } catch (error: any) {
    // 拦截器已处理（bizCode != 1）则跳过，避免重复提示
    if (!error?.handled) {
      ElMessage.error(error?.message || '操作失败')
    }
  } finally {
    loading.value = false
  }
}

// 获取有效的节点 ID（如果父节点被选中，则不包含其子节点）
const getEffectiveNodeIds = (treeData: any[], checkedKeys: string[]) => {
  const result: string[] = []

  const traverse = (nodes: any[], parentPath: string[] = []) => {
    for (const node of nodes) {
      // 检查当前节点是否被选中
      const isNodeChecked = checkedKeys.includes(node.id)

      // 如果当前节点被选中
      if (isNodeChecked) {
        // 检查当前节点的父路径中是否有任何节点被选中
        // 如果父路径中有节点被选中，则跳过当前节点（因为已经被父节点包含了）
        const hasCheckedParent = parentPath.some((parentId) => checkedKeys.includes(parentId))

        if (!hasCheckedParent) {
          // 如果没有选中的父节点，则添加当前节点
          result.push(node.id)
        }
      }

      // 继续遍历子节点，并添加当前节点ID到路径中
      if (node.children && node.children.length > 0) {
        const newParentPath = isNodeChecked ? [...parentPath, node.id] : parentPath
        traverse(node.children, newParentPath)
      }
    }
  }

  traverse(treeData)
  return result
}
</script>

<style scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.component-checkbox-group {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.component-item {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.selector-tip {
  font-size: 12px;
  color: #909399;
  padding: 4px 0;
  margin-top: -10px;
  margin-bottom: 10px;
}

/* 特征选择高亮样式 */
:deep(.el-radio-group .el-radio-button.is-active .el-radio-button__inner) {
  background-color: #409eff;
  border-color: #409eff;
  color: #fff;
  box-shadow: 0 2px 8px rgba(64, 158, 255, 0.3);
}

:deep(.el-radio-group .el-radio-button:not(.is-active):hover .el-radio-button__inner) {
  border-color: #409eff;
}

.tree-node-content {
  display: flex;
  justify-content: flex-start;
  align-items: center;
  width: 100%;
  position: relative;
}

.tree-node-content.node-disabled {
  cursor: not-allowed;
  opacity: 0.5;
  pointer-events: none;
}

.tree-node-content.node-clickable {
  cursor: pointer;
}

.tree-node-content.node-clickable:hover {
  background-color: #f5f7fa;
}

/* 节点图标占位符，确保所有节点文字对齐 */
.tree-node-content::before {
  content: '';
  display: inline-block;
  width: 14px;
  flex-shrink: 0;
}

/* 关联表节点：使用可展开标识 */
.expand-icon {
  display: inline-block;
  width: 0;
  height: 0;
  border: 4px solid transparent;
  border-left-color: #c0c4cc;
  position: absolute;
  left: 2px;
  cursor: pointer;
}

/* 展开时旋转图标 */
.expand-icon.expanded {
  display: none;
}

.node-label {
  flex: 1;
}

.node-code {
  margin-left: 8px;
  font-size: 12px;
  color: #909399;
}

/* 指标参数映射区块 */
.metrics-params-loading {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 12px 0 12px 140px;
  color: #909399;
  font-size: 13px;
}

.metrics-params-tip {
  margin: 0 0 16px 140px;
  padding: 10px 14px;
  background: #f4f9ff;
  border-radius: 4px;
  font-size: 13px;
  color: #606266;
  line-height: 1.6;
}

.metrics-params-block {
  margin: 0 0 16px 140px;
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

.by-trigger-tip {
  color: #909399;
  font-size: 13px;
}

.metrics-params-mode-tip {
  margin-top: 8px;
  padding: 8px 12px;
  background: #f4f9ff;
  border-radius: 4px;
  font-size: 12px;
  color: #909399;
  line-height: 1.6;
}

.metrics-params-mode-tip--emphasis {
  font-weight: 700;
  color: #606266;
}

.wd-200 {
  width: 200px;
}


.no-data-container {
  color: #909399;
  font-size: 14px;
}

.scope-tree {
  width: 100%;
  min-height: 40px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  padding: 8px;
}
</style>

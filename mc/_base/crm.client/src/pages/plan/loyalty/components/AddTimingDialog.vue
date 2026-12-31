<template>
  <el-dialog v-model="dialogVisible" :title="props.isEditMode ? '编辑时机' : '添加时机'" width="800px" @close="handleClose">
    <el-form :model="formData" :rules="rules" ref="formRef" label-width="180px">
      <!-- 时间选择 -->
      <el-form-item label="时机选择" prop="timeSelection">
        <el-select v-model="formData.timeSelection" placeholder="请选择时机">
          <el-option v-for="item in timeOptions" :key="item.value" :label="item.label" :value="item.value">
            <div class="busibar">
              <span>{{ item.label }}</span>
              <span class="rightcon">{{ item.code }}</span>
            </div>
          </el-option>
        </el-select>
      </el-form-item>

      <!-- 可用值账户/层级体系 -->
      <el-form-item label="可用值账户/层级体系" prop="accountHierarchy">
        <el-tree ref="treeRef" :data="treeData" show-checkbox node-key="id" :props="{ children: 'children', label: 'label' }" @check-change="handleTreeCheckChange" default-expand-all> </el-tree>
      </el-form-item>

      <!--业务规则 -->
      <el-form-item label="业务规则" prop="businessScenarios">
        <div v-if="!formData.timeSelection" class="placeholder-text">请先选择时机</div>
        <div v-else-if="businessScenariosOptions.length === 0" class="placeholder-text">该时机下暂无业务规则</div>
        <div v-else class="scenario-switches">
          <el-switch
            v-for="scenario in businessScenariosOptions"
            :key="scenario.id"
            v-model="scenario.enabled"
            :active-value="1"
            :inactive-value="0"
            :active-text="scenario.name"
            size="default"
            @change="handleScenarioToggle(scenario.code, $event)"
          >
          </el-switch>
        </div>
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">{{ props.isEditMode ? '保存' : '添加' }}</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script setup lang="ts">
import { ref, reactive, onMounted, watch, nextTick, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { getbusinessTrigger, getLoyaltyScopeTree, getDraftScopeTree, getBusinessScenesList, createBizSetting } from '@/api/loyalty/timing'

interface Props {
  modelValue?: boolean
  editData?: any // 编辑模式下的数据
  isEditMode?: boolean // 是否为编辑模式
  isViewMode?: boolean // 是否为查看模式
}

interface BusinessScenario {
  id: string | number
  name: string
  code: string
  type: number
  description?: string
  enabled?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  editData: null,
  isEditMode: false,
  isViewMode: false
})

const businessScenariosOptions = ref<BusinessScenario[]>([]) // 业务场景选项
const availableScenarios = ref<string[]>([])

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

interface TimeOption {
  value: string | number
  label: string
}

const treeRef = ref()
const timeOptions = ref<TimeOption[]>([])
const dialogVisible = computed<boolean>({
  get: () => props.modelValue,
  set: (value) => emit('update:modelValue', value)
})
const loading = ref(false)
const formRef = ref<any>(null)

interface FormData {
  timeSelection?: string | number
  accountHierarchy?: any[]
  businessScenarios?: any[]
}

const formData = reactive<FormData>({
  timeSelection: undefined,
  accountHierarchy: [],
  businessScenarios: []
})

// 层级树数据（mock数据）
interface TreeNode {
  id: number
  label: string
  type: number
  children?: TreeNode[]
}

const treeData = ref<TreeNode[]>([])
const route = useRoute()

const rules = {
  timeSelection: [{ required: true, message: '请选择时机', trigger: 'change' }],
  accountHierarchy: [
    {
      validator: (rule: any, value: any[], callback: any) => {
        // 使用简单的验证，实际验证在handleSubmit中处理
        callback()
      },
      trigger: 'blur'
    }
  ],
  businessScenarios: [
    {
      validator: (rule: any, value: any[], callback: any) => {
        if (!formData.timeSelection) {
          // 如果没有选择时机，则不验证业务场景
          callback()
          return
        }
        if (!value || value.length === 0) {
          callback(new Error('请选择至少一个业务场景'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
}

// 添加获取时机数据的方法
const loadTimeOptions = async () => {
  try {
    const response = await getbusinessTrigger() // 调用时机接口
    if (response && response.data) {
      // 假设后端返回的数据格式为 { data: [{id: 1, name: '时机1'}, ...] }
      timeOptions.value = response.data.map((item: any) => ({
        value: item.id,
        label: item.name[getLocalesKey()],
        code: item.code
      }))
    } else {
      timeOptions.value = []
    }
  } catch (error) {
    console.error('获取时机选项失败:', error)
    timeOptions.value = []
    ElMessage.error('获取时机选项失败')
  }
}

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
  } catch (error: any) {
    console.error('获取树形数据失败:', error)
    // 提供更详细的错误信息
    if (error.response) {
      console.error('API响应状态:', error.response.status)
      console.error('API响应数据:', error.response.data)
    } else if (error.request) {
      console.error('网络请求错误:', error.request)
    } else {
      console.error('错误信息:', error.message)
    }
    treeData.value = [] // 确保失败时也有默认值
  }
}

const transformTreeData = (data: any): any[] => {
  if (!data || !Array.isArray(data)) {
    return []
  }
  return data.map((item) => ({
    id: item.id,
    label: item.name,
    type: item.type,
    children: item.children && Array.isArray(item.children) ? transformTreeData(item.children) : []
  }))
}

const fetchBusinessScenes = async (triggerId: string | number) => {
  try {
    const response = await getBusinessScenesList({
      triggerId: triggerId
    })

    // 处理返回的数据
    if (response && response.data && Array.isArray(response.data)) {
      businessScenariosOptions.value = response.data.map((item: any) => ({
        id: item.sceneCode,
        name: item.sceneName[getLocalesKey()] || item.sceneName.zh_CN,
        code: item.sceneCode,
        type: item.sceneType,
        description: item.sceneName[getLocalesKey()] || item.sceneName.zh_CN,
        enabled: 1 // 默认启用所有业务场景
      }))

      // 更新formData中的businessScenarios数组为所有场景（全部启用）
      formData.businessScenarios = businessScenariosOptions.value.map((item) => item.code)

      // 更新可用场景列表
      availableScenarios.value = businessScenariosOptions.value.map((item) => item.code)
    } else {
      businessScenariosOptions.value = []
      availableScenarios.value = []
      formData.businessScenarios = []
    }

    return businessScenariosOptions.value
  } catch (error) {
    console.error('获取业务场景失败:', error)
    businessScenariosOptions.value = []
    availableScenarios.value = []
    formData.businessScenarios = []
    throw error
  }
}

// 处理业务场景开关切换
const handleScenarioToggle = (scenarioCode: string, enabled: number) => {
  // 找到对应的场景并更新其状态
  const scenario = businessScenariosOptions.value.find((item) => item.code === scenarioCode)
  if (scenario) {
    scenario.enabled = enabled
  }

  // 更新formData中的businessScenarios数组
  if (enabled === 1) {
    // 添加到已选择的业务场景
    if (!formData.businessScenarios?.includes(scenarioCode)) {
      formData.businessScenarios?.push(scenarioCode)
    }
  } else {
    // 从已选择的业务场景中移除
    if (formData.businessScenarios) {
      const index = formData.businessScenarios.indexOf(scenarioCode)
      if (index > -1) {
        formData.businessScenarios.splice(index, 1)
      }
    }
  }

  // 触发表单验证
  if (formRef.value) {
    formRef.value.validateField('businessScenarios')
  }
}

// 处理树形组件选中变化
const handleTreeCheckChange = () => {
  // 触发accountHierarchy字段的验证
  if (formRef.value) {
    formRef.value.validateField('accountHierarchy')
  }
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return

  // 验证表单
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  // 获取树形组件选中节点
  let checkedNodes = []
  if (treeRef.value) {
    // Element Plus Tree 组件的正确访问方式
    checkedNodes = treeRef.value.getCheckedNodes(true) || []
  } else {
    console.warn('treeRef 未正确引用')
  }

  // 构建scopeList参数
  const scopeList = checkedNodes.map((node: any) => ({
    type: node.type,
    refId: node.id
  }))

  // 全选「所有值账户」时：只存组节点 {type:2, refId:-901}（与层级/权益一致），不再展开写死每个账户 ID
  const checkedKeys = treeRef.value ? treeRef.value.getCheckedKeys() : []
  const collapsedScopeList = collapseAllValueAccountsToGroup(scopeList, checkedKeys, treeData.value)

  // 构建sceneList参数 - 确保只获取已启用的场景
  const enabledScenarios = businessScenariosOptions.value
    .filter((scenario) => scenario.enabled)
    .map((scenario) => ({
      sceneCode: scenario.code
    }))

  console.log('启用的业务场景:', enabledScenarios)

  const params = {
    progId: route.query.progId, // 忠诚度计划ID
    businessTriggerId: formData.timeSelection, // 关联时机ID
    scopeList: collapsedScopeList, // 时机可用业务范围设置列表
    sceneList: enabledScenarios // 时机可触发业务场景设置列表
  }

  loading.value = true

  try {
    const response = await createBizSetting(params)
    ElMessage.success(props.isEditMode ? '时机编辑成功' : '时机添加成功')
    emit('confirm') // 触发成功事件
    dialogVisible.value = false // 关闭对话框
    resetForm() // 重置表单
  } catch (error) {
    // 只有当错误是有效的字符串且不是用户取消时才显示
    if (typeof error === 'string' && error !== 'cancel') {
      ElMessage.error(error)
    } else if (error?.message && error !== 'cancel') {
      ElMessage.error(error.message)
    }
  } finally {
    loading.value = false
  }
}

// 监听时机选择变化
watch(
  () => formData.timeSelection,
  async (newVal) => {
    // 当时机选择变化时，获取对应的业务场景选项
    if (newVal) {
      try {
        await fetchBusinessScenes(newVal)

        // 默认选中树形组件中的所有节点
        nextTick(() => {
          if (treeRef.value && treeData.value.length > 0) {
            // 获取所有节点的ID
            const allNodeIds = getAllNodeIds(treeData.value)
            // 设置选中所有节点
            treeRef.value.setCheckedKeys(allNodeIds)

            // 更新formData中的accountHierarchy
            const checkedNodes = treeRef.value.getCheckedNodes(true) || []
            formData.accountHierarchy = checkedNodes.map((node: any) => ({
              type: node.type,
              refId: node.id
            }))
          }
        })
      } catch (error) {
        console.error('加载业务场景失败:', error)
        ElMessage.error('获取业务场景失败')
      }
    } else {
      // 时机清空时，也清空业务场景选项
      businessScenariosOptions.value = []
      availableScenarios.value = []
      formData.businessScenarios = []

      // 清空树形组件的选中状态
      nextTick(() => {
        if (treeRef.value) {
          treeRef.value.setCheckedKeys([])
          formData.accountHierarchy = []
        }
      })
    }
  }
)

onMounted(() => {
  loadTimeOptions()
  loadTreeData()
})

// 监听弹框打开，每次打开时重新获取最新数据
watch(
  () => props.modelValue,
  async (newVal) => {
    if (newVal) {
      await Promise.all([loadTimeOptions(), loadTreeData()])
      // 编辑模式下回显已保存的可用值账户/层级体系
      if (props.isEditMode && props.editData) {
        await nextTick()
        populateEditData(props.editData)
      }
    }
  }
)

// 编辑模式回显：根据 editData.scopeList 设置树形选中状态
// - type=2 且 refId 为 -901（或兼容历史的 0）：勾选当前树上所有值账户（含新建的）
// - 其余：按 refId 还原选中
const populateEditData = (editData: any) => {
  if (!editData || !Array.isArray(editData.scopeList) || treeData.value.length === 0) {
    return
  }
  const checkedKeys = buildEchoCheckedKeys(editData.scopeList, treeData.value)
  if (treeRef.value) {
    treeRef.value.setCheckedKeys(checkedKeys)
    // 同步 formData.accountHierarchy，便于后续提交时复用
    const checkedNodes = treeRef.value.getCheckedNodes(true) || []
    formData.accountHierarchy = checkedNodes.map((node: any) => ({
      type: node.type,
      refId: node.id
    }))
  }
  // 回显时机选择与业务场景
  if (editData.businessTriggerId !== undefined) {
    formData.timeSelection = editData.businessTriggerId
  }
}

// 获取树形数据中所有节点的ID
const getAllNodeIds = (nodes: TreeNode[]): number[] => {
  let ids: number[] = []
  for (const node of nodes) {
    ids.push(node.id)
    if (node.children && node.children.length > 0) {
      ids = ids.concat(getAllNodeIds(node.children))
    }
  }
  return ids
}

// 查找树上指定 type 的组节点 id
const findNodeIdByType = (nodes: TreeNode[], targetType: number): number | null => {
  for (const node of nodes) {
    if (node.type === targetType) return node.id
    if (node.children && node.children.length > 0) {
      const found = findNodeIdByType(node.children, targetType)
      if (found) return found
    }
  }
  return null
}

// 根据已保存的 scopeList 构建回显所需的选中节点 id 列表
// - type=2 且 refId∈{-901,0}（全选值账户）：勾选组节点，el-tree 联动自动勾选其全部后代（含新建的）
// - 其余：按 refId 还原
const buildEchoCheckedKeys = (scopeList: any[], treeNodes: TreeNode[]): number[] => {
  if (!scopeList || !Array.isArray(scopeList)) return []
  return scopeList
    .map((scope) => {
      if (scope.type === 2 && (scope.refId === -901 || scope.refId === 0)) {
        return findNodeIdByType(treeNodes, 2)
      }
      return scope.refId
    })
    .filter((key): key is number => key !== null && key !== undefined)
}

// 收集 type=2 组节点（所有值账户）下全部后代的原始 id
// 子账户的 type 与组节点不同（组为 type=2，子账户为 type=3），无法按 type 过滤，需按 id 精准移除
const collectValueAccountChildIds = (treeNodes: TreeNode[]): number[] => {
  const ids: number[] = []
  const collect = (node: TreeNode) => {
    if (node.children && Array.isArray(node.children)) {
      node.children.forEach((child) => {
        ids.push(child.id)
        collect(child)
      })
    }
  }
  const walk = (nodes: TreeNode[]) => {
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
const collapseAllValueAccountsToGroup = (scopeList: any[], checkedKeys: number[], treeNodes: TreeNode[]): any[] => {
  if (!scopeList || !Array.isArray(scopeList)) return scopeList
  const groupId = findNodeIdByType(treeNodes, 2)
  if (groupId === null || !checkedKeys || !checkedKeys.includes(groupId)) return scopeList
  // 全选：移除组节点下全部子账户条目
  const childIds = collectValueAccountChildIds(treeNodes)
  const rest = scopeList.filter((item) => !childIds.includes(item.refId))
  // 确保存在单个组节点条目（getCheckedNodes 可能已带入组节点，去重）
  if (!rest.some((item) => item.type === 2 && (item.refId === -901 || item.refId === 0))) {
    rest.push({ type: 2, refId: -901 })
  }
  return rest
}

// 关闭对话框
const handleClose = () => {
  dialogVisible.value = false
  resetForm()
}

// 重置表单
const resetForm = () => {
  formData.timeSelection = undefined
  formData.accountHierarchy = []
  formData.businessScenarios = []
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

.placeholder-text {
  color: #909399;
  font-style: italic;
}

.scenario-switches {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.scenario-switches .el-switch {
  margin-bottom: 8px;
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

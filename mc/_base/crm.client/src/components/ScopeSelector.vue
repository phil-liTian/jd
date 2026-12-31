<template>
  <div class="scope-selector">
    <!-- 范围类型：项目组/集团/单项目（业务池仅基准版放开） -->
    <el-select
      :model-value="scopeType"
      :disabled="disabled"
      class="scope-type-select"
      placeholder="范围类型"
      @change="handleTypeChange"
    >
      <el-option v-for="option in typeOptions" :key="option.value" :label="option.label" :value="option.value" />
    </el-select>

    <!-- 范围类型=集团且已定位当前集团：自动使用当前集团，禁用输入框统一显示真实集团名（解析失败时暂显「当前集团」兜底），无需再选择 -->
    <el-input
      v-if="scopeType === 'GROUP' && currentGroupId !== null"
      :model-value="currentGroupName || '当前集团'"
      class="scope-value-input"
      disabled
    />
    <!-- 范围对象下拉（项目组/业务池/单项目按当前集团过滤；集团类型在「未定位到集团」时退回全集团下拉手动选） -->
    <el-select
      v-else
      :model-value="scopeId ? String(scopeId) : ''"
      :disabled="disabled"
      filterable
      class="scope-value-input"
      :placeholder="scopeType === 'GROUP' && currentGroupId === null ? '未在链接中定位到集团，请手动选择' : placeholder"
      :loading="optionsLoading"
      @change="handleLocalSelect"
    >
      <!-- 展示文本用 displayLabel：纯名称在当前列表内重名（>1 次）时补「（ID：xxx）」消歧；保存值仍取纯 label，不受影响 -->
      <el-option v-for="item in displayOptions" :key="item.id" :label="item.displayLabel" :value="String(item.id)" />
      <template v-if="!optionsLoading && localOptions.length === 0" #empty>
        <span class="scope-empty-tip">当前集团下暂无可选主数据</span>
      </template>
    </el-select>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { getScopeGroupList, getScopeProjectGroupList, getScopeProjectList, getScopeBusinessPoolList } from '@/api/scope'
import { DEFAULT_SCOPE_TYPE, getScopeTypeOptions, businessPoolVisible, loadDeployEdition, type ScopeType } from '@/utils/scope'
import { getCurrentGroupId } from '@/utils/group'

interface LocalOption {
  id: string | number
  label: string
  /** 归属集团ID（主数据接口回带，用于按当前集团过滤下拉） */
  groupId?: number
  /** 纯展示用文本：重名时补 ID 后缀消歧；千万别拿它做保存值，保存值一律用纯 label */
  displayLabel?: string
}

interface Props {
  /** 范围类型（GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT），空值按项目组处理 */
  scopeType?: string | null
  /** 范围目标 ID（按类型分别为集团ID/项目组ID/业务池ID/项目ID） */
  scopeId?: string | number | null
  /** 范围目标名称（仅作展示回显，选择后由组件同步刷新） */
  scopeName?: string
  disabled?: boolean
  placeholder?: string
}

const props = withDefaults(defineProps<Props>(), {
  scopeType: DEFAULT_SCOPE_TYPE,
  scopeId: null,
  scopeName: '',
  disabled: false,
  placeholder: '请选择业务适用范围'
})

const emit = defineEmits<{
  (e: 'update:scopeType', value: ScopeType): void
  (e: 'update:scopeId', value: string): void
  (e: 'update:scopeName', value: string): void
  (e: 'change', value: { scopeType: ScopeType; scopeId: string; scopeName: string }): void
}>()

// 当前集团（外层框定）：集团型范围自动使用当前集团，不再让用户从下拉中选择
const currentGroupId = getCurrentGroupId()
// 当前集团真实名称（集团型范围统一回显真实集团名）
const currentGroupName = ref<string>('')

// 部署形态开关由后端统一下发，加载完成后选项联动
const typeOptions = computed(() => {
  void businessPoolVisible.value
  return getScopeTypeOptions()
})
loadDeployEdition()

// 主数据下拉（四类范围：选项均为用户中心同步镜像）
const optionsLoading = ref(false)
const groupOptions = ref<LocalOption[]>([])
const projectGroupOptions = ref<LocalOption[]>([])
const projectOptions = ref<LocalOption[]>([])
const businessPoolOptions = ref<LocalOption[]>([])

const localOptions = computed<LocalOption[]>(() => {
  // 主数据下拉按当前集团过滤（接口全量返回且每条带归属集团ID；未定位到集团时不过滤）
  const filterByGroup = (options: LocalOption[]) =>
    currentGroupId === null ? options : options.filter((item) => item.groupId === currentGroupId)
  if (props.scopeType === 'GROUP') {
    // 集团型：已定位当前集团时不走下拉里（固定当前集团）；未定位时全量集团供手动选择
    return groupOptions.value
  }
  if (props.scopeType === 'BUSINESS_POOL') {
    return filterByGroup(businessPoolOptions.value)
  }
  if (props.scopeType === 'PROJECT') {
    return filterByGroup(projectOptions.value)
  }
  return filterByGroup(projectGroupOptions.value)
})

// 重名消歧（方案 B 定稿）：对实际渲染的 localOptions 按纯名称统计，名称出现 >1 次的选项
// 展示为「名称（ID：xxx）」（全角括号+中文冒号），不重名仍显示纯名称；四类范围类型统一生效。
// 只影响下拉展示，emit 的 scopeName 继续取纯 label，保存不受影响
const displayOptions = computed<LocalOption[]>(() => {
  const nameCount = new Map<string, number>()
  localOptions.value.forEach((item) => {
    nameCount.set(item.label, (nameCount.get(item.label) || 0) + 1)
  })
  return localOptions.value.map((item) => ({
    ...item,
    displayLabel: (nameCount.get(item.label) || 0) > 1 ? `${item.label}（ID：${item.id}）` : item.label
  }))
})

const loadLocalOptions = async (type: string | null | undefined) => {
  const load = async (target: typeof groupOptions, fetched: boolean, apiCall: () => Promise<any>, pick: (item: any) => LocalOption) => {
    if (fetched) {
      return
    }
    optionsLoading.value = true
    try {
      const res = await apiCall()
      if (res.bizCode === 1 && Array.isArray(res.data)) {
        target.value = res.data.map(pick)
      }
    } finally {
      optionsLoading.value = false
    }
  }
  if (type === 'GROUP') {
    // 集团列表：已定位集团时用于解析真实集团名（统一回显用）；未定位时作为手动选择兜底下拉
    await load(groupOptions, groupOptions.value.length > 0, getScopeGroupList, (item: any) => ({ id: item.groupId, label: item.groupName, groupId: item.groupId }))
    // 解析当前集团名称；列表中未返回当前集团时保持空串，画面暂显「当前集团」兜底
    const mine = groupOptions.value.find((item) => item.groupId === currentGroupId)
    if (mine) {
      currentGroupName.value = mine.label
    }
  } else if (type === 'BUSINESS_POOL') {
    await load(businessPoolOptions, businessPoolOptions.value.length > 0, getScopeBusinessPoolList, (item: any) => ({ id: item.businessPoolId, label: item.businessPoolName, groupId: item.groupId }))
  } else if (type === 'PROJECT') {
    await load(projectOptions, projectOptions.value.length > 0, getScopeProjectList, (item: any) => ({ id: item.projectId, label: item.projectName, groupId: item.groupId }))
  } else {
    await load(projectGroupOptions, projectGroupOptions.value.length > 0, getScopeProjectGroupList, (item: any) => ({ id: item.projectGroupId, label: item.projectGroupName, groupId: item.groupId }))
  }
}

// 范围类型=集团且已定位到集团时自动使用当前集团（禁用输入框显示真实集团名）；未定位到集团时不自动赋值，避免绑错集团
const applyCurrentGroupIfNeeded = (type: string | null | undefined) => {
  if (type !== 'GROUP' || currentGroupId === null) {
    return
  }
  const currentId = String(currentGroupId)
  if (String(props.scopeId || '') !== currentId) {
    // 对外同步的范围名称与控件展示口径一致（真实集团名，解析失败时兜底「当前集团」）
    emitChange(currentId, currentGroupName.value || '当前集团')
  }
}

const emitChange = (scopeId: string, scopeName: string) => {
  emit('update:scopeId', scopeId)
  emit('update:scopeName', scopeName)
  emit('change', { scopeType: (props.scopeType || DEFAULT_SCOPE_TYPE) as ScopeType, scopeId, scopeName })
}

const handleLocalSelect = (value: string) => {
  const option = localOptions.value.find((item) => String(item.id) === value)
  emitChange(value, option?.label || '')
}

const handleTypeChange = (type: ScopeType) => {
  emit('update:scopeType', type)
  // 类型切换后原选择失效，清空等待重新选择
  emit('update:scopeId', '')
  emit('update:scopeName', '')
  emit('change', { scopeType: type, scopeId: '', scopeName: '' })
  loadLocalOptions(type).then(() => applyCurrentGroupIfNeeded(type))
}

// 初始回显集团/业务池时预载下拉，保证名称可在选项中匹配；集团类型初始化后自动使用当前集团
loadLocalOptions(props.scopeType).then(() => applyCurrentGroupIfNeeded(props.scopeType))

// 范围类型可能是表单数据异步加载后才到位（编辑页回显）：监听变化补载对应下拉与集团名解析，
// 否则初始加载发生时类型尚未传入，集团名永久解析不到、只能显示「当前集团」兜底
watch(
  () => props.scopeType,
  (type, prev) => {
    if (!type || type === prev) {
      return
    }
    loadLocalOptions(type).then(() => applyCurrentGroupIfNeeded(type))
  }
)
</script>

<style scoped>
.scope-selector {
  display: flex;
  gap: 8px;
  align-items: center;
}

.scope-type-select {
  width: 120px;
  flex-shrink: 0;
}

.scope-value-input {
  width: 260px;
}

.scope-empty-tip {
  color: #909399;
  font-size: 13px;
}
</style>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>忠诚度计划{{isViewMode?'详情':'编辑'}}</h2>
      <el-button type="primary" plain @click="goToEdit">{{isViewMode?'编辑':'查看'}}</el-button>
    </div>
    
    <!-- 加载状态 -->
    <div element-loading-text="数据加载中..." class="loading-container">
      <!-- 头部信息区域 -->
      <div class="scheme-header-info" v-if="!loading">
        <!-- 方案名称和状态行 -->
        <div class="header-row name-status-row">
          <div class="scheme-name-wrapper">
            <span class="scheme-name">{{ schemeInfo.progName?.zh_CN || '--' }}</span>
          </div>
          <div class="status-wrapper">
            <span class="label">状态：</span>
            <el-tag :type="getStatusType(schemeInfo.versionStatus)" size="small">
              {{ getStatusText(schemeInfo.versionStatus) }}
            </el-tag>
          </div>
        </div>
        
        <!-- 其他信息行 -->
        <div class="header-row other-info-row">
          <div class="info-item">
            <span class="label">计划ID：</span>
            <span class="value">{{ schemeInfo.progNo || '--' }}</span>
          </div>
          <div class="info-item">
            <span class="label">创建时间：</span>
            <span class="value">{{ formatTime(schemeInfo.createTime) }}</span>
          </div>
          <div class="info-item">
            <span class="label">最后修改：</span>
            <span class="value">{{ formatTime(schemeInfo.updateTime) }}</span>
          </div>
          <div class="info-item">
            <span class="label">修改人：</span>
            <span class="value">{{ schemeInfo.updator || '--' }}</span>
          </div>
        </div>
        
        <!-- 业务适用范围行 -->
        <div class="header-row scope-row">
          <div class="info-item full-width">
            <span class="label">选择的业务适用范围：</span>
            <span class="value">{{ formatScopeText(schemeInfo.scopeType, poolNameText === '--' ? '' : poolNameText) }}</span>
          </div>
        </div>
      </div>

      <!-- Tab切换区域 -->
      <el-tabs v-model="activeTab" class="scheme-tabs" @tab-change="handleTabChange" v-if="!loading">
        <el-tab-pane label="基础信息" name="basic">
          <BasicInfoTab :form-data="formData" :isViewMode="isViewMode" @business-scope-change="handleBusinessScopeChange" ref="basicInfoRef" />
        </el-tab-pane>

        <el-tab-pane label="层级体系" name="level">
          <LevelSystemTab :form-data="formData" :isViewMode="isViewMode" ref="levelSystemRef" />
        </el-tab-pane>

        <el-tab-pane label="数值账户" name="account">
          <NumberAccountTab :form-data="formData" :isViewMode="isViewMode" ref="numberAccountRef" />
        </el-tab-pane>

        <el-tab-pane label="权益体系" name="equity">
          <EquityManageTab :form-data="formData" :isViewMode="isViewMode" ref="equityManageRef" />
        </el-tab-pane>

        <el-tab-pane label="时机管理" name="timing">
          <TimingChanceTab :form-data="formData" :isViewMode="isViewMode" ref="timingChanceRef" />
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import BasicInfoTab from './components/BasicInfoTab.vue'
import LevelSystemTab from './components/LevelSystemTab.vue'
import NumberAccountTab from './components/NumberAccountTab.vue'
import EquityManageTab from './components/EquityManageTab.vue'
import TimingChanceTab from './components/TimingChanceTab.vue'
import { updateLoyaltyProgram, getLoyaltyProgramDetail,getLoyaltyProgramdraftDetail } from '@/api/loyalty'
import { formatScopeText, DEFAULT_SCOPE_TYPE } from '@/utils/scope'
import { resolveTabFromQuery, syncSelectionToQuery, getQueryValue, resolveTreeSelection } from '@/utils/routeParams'
import { tierSettingTree } from '@/api/operation/level'
import { getLocalesKey } from '@/i18n'
import { ElMessage } from 'element-plus'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  poolId: string
  poolName?: I18nValue
  scopeType?: string
  scopeUnified?: string // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（子体系 Tab 以此为依据隐藏范围配置区）
  refId: string
  refModel: string
  refPoolSource: string
  poolScopeOption?: number
  hadVersion: boolean
  versionStatus?: string
  versionType?: string
}

interface SchemeInfo {
  progName?: I18nValue
  id?: string
  versionStatus?: string
  createTime?: string
  updateTime?: string
  updator?: string
  poolId?: string
  poolName?: I18nValue
  scopeType?: string
}

interface Props {
  modelValue?: boolean
  progId?: string
  type?: 1 | 2
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  progId: '',
  type: 1
})

const route = useRoute()
const router = useRouter()

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

// 去编辑
const goToEdit = () => {
  if (isViewMode.value) {
    router.push({ 
      query: { 
        ...route.query, 
        mode: 'edit' 
      } 
    })
  } else {
    router.push({ 
      query: { 
        ...route.query, 
        mode: 'view' 
      } 
    })
  }
}

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value: boolean) => emit('update:modelValue', value)
})

const loading = ref(true) // 初始化为true，页面加载时显示loading
const formRef = ref<any>(null)
const basicInfoRef = ref<any>(null)
const levelSystemRef = ref<any>(null)
const numberAccountRef = ref<any>(null)
const equityManageRef = ref<any>(null)
const timingChanceRef = ref<any>(null)
const isViewMode = computed(() => route.query.mode === 'view')

// Tab相关
// 支持 URL 参数 tab 直达指定页签（basic/level/account/equity/timing），供用户中心等外部系统直连；
// 携带 tierSettingId 且未指定 tab 时，默认开层级体系页签以展示子体系编辑
const defaultTab = getQueryValue(route.query, 'tierSettingId') ? 'level' : 'basic'
const activeTab = ref(resolveTabFromQuery(route.query, ['basic', 'level', 'account', 'equity', 'timing'], defaultTab))
const loadedTabs = ref(new Set([activeTab.value])) // 已加载数据的 tab

// 方案信息
const schemeInfo = ref<SchemeInfo>({})

// 业务项目组相关数据
const businessGroupList = ref([])
const selectedGroupsInfo = ref([])

const formData = reactive<FormData>({
  progName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  progDesc: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  poolId: '1',
  scopeType: DEFAULT_SCOPE_TYPE,
  refId: '',
  refModel: '',
  refPoolSource: '',
  poolScopeOption: 1,
  scopeUnified: '', // 后端未发版时取不到，子体系按未开启处理
  hadVersion: false,
  versionStatus: '',
  versionType: ''
})

// 处理业务适用范围变化
const handleBusinessScopeChange = (value: string) => {
  formData.poolId = value
}

// 格式化时间
const formatTime = (time?: string) => {
  if (!time) return '--'
  return new Date(time).toLocaleString('zh-CN')
}

const getStatusInfo = (status: string | number) => {
  if (status === undefined || status === null || status === '') {
    return { text: '未知', type: 'info' }
  }
  
  const statusMap: Record<string, { text: string; type: string }> = {
    '10': { text: '草稿', type: 'info' },
    '11': { text: '创建中', type: 'primary' },
    '12': { text: '创建失败', type: 'danger' },
    '13': { text: '创建成功', type: 'success' },
    '20': { text: '待审批', type: 'warning' },
    '21': { text: '审核中', type: 'primary' },
    '22': { text: '审核通过', type: 'success' },
    '23': { text: '审批不通过', type: 'danger' },
    '40': { text: '发布中', type: 'primary' },
    '41': { text: '发布失败', type: 'danger' },
    '42': { text: '已发布', type: 'success' }
  }
  
  return statusMap[status.toString()] || { text: '未知', type: 'info' }
}

const getStatusType = (status: string | number) => {
  return getStatusInfo(status).type
}

const getStatusText = (status: string | number) => {
  return getStatusInfo(status).text
}

// 获取业务适用范围文本
const getPoolNameText = (poolName?: I18nValue, poolId?: string) => {
  // 优先使用接口返回的poolName
  if (poolName) {
    return poolName.zh_CN || Object.values(poolName)[0] || '--'
  }
  // 如果没有poolName，返回poolId
  return poolId || '--'
}

const poolNameText = computed(() => getPoolNameText(schemeInfo.value.poolName, schemeInfo.value.poolId))

// 获取计划详情
const loadSchemeInfo = async () => {
  try {
    loading.value = true // 开始加载数据，显示loading
    let res;
    if (isViewMode.value) {
      // 查看模式下调用正式详情接口
      res = await getLoyaltyProgramDetail({id: route.query.progId})
    } else {
      // 编辑模式下调用草稿详情接口
      res = await getLoyaltyProgramdraftDetail({id: route.query.progId})
    }
    if (res.bizCode === 1 && res.data) {
      schemeInfo.value = {
        ...res.data,
        versionStatus: res.data.versionStatus || '0' // 设置默认状态值
      }

      // 批量处理表单数据
      Object.keys(formData).forEach(key => {
        if (res.data[key] !== undefined) {
          formData[key] = res.data[key]
        }
      })

      // 确保 poolId 是字符串类型，以便与 businessScopeOptions 匹配
      if (res.data.poolId !== undefined) {
        formData.poolId = String(res.data.poolId)
      }

      // 范围类型兼容：未回传时按项目组处理
      if (!formData.scopeType) {
        formData.scopeType = DEFAULT_SCOPE_TYPE
      }

      // 确保poolName被正确赋值
      if (res.data.poolName !== undefined) {
        formData.poolName = res.data.poolName
      }
    }
  } catch (error) {
    console.error('获取方案详情失败:', error)
  } finally {
    loading.value = false // 数据加载完成，隐藏loading
  }
}

// 处理 tab 切换事件，每次切换都刷新对应 tab 的列表数据
const handleTabChange = async (tabName: string) => {
  // 标记该 tab 为已加载（保留集合用于其他逻辑判断）
  loadedTabs.value.add(tabName)
  // 同步当前页签到 URL，用户复制地址即可直达
  syncSelectionToQuery(router, route, { tab: tabName })

  // 根据不同的 tab 调用对应的子组件加载方法，每次切换都重新拉取
  try {
    switch (tabName) {
      case 'level':
        if (levelSystemRef.value?.loadData) {
          await levelSystemRef.value.loadData()
        }
        break
      case 'account':
        if (numberAccountRef.value?.loadData) {
          await numberAccountRef.value.loadData()
        }
        break
      case 'equity':
        if (equityManageRef.value?.loadData) {
          await equityManageRef.value.loadData()
        }
        break
      case 'timing':
        if (timingChanceRef.value?.loadData) {
          await timingChanceRef.value.loadData()
        }
        break
    }
  } catch (error) {
    console.error(`加载 ${tabName} tab 数据失败:`, error)
  }
}

// 暴露方法
defineExpose({
  open
})

// 监听模式切换（查看/编辑），重新调用对应接口获取数据
watch(isViewMode, async () => {
  const progId = route.query.progId
  if (progId) {
    await loadSchemeInfo()
    // 重新加载当前激活tab的数据
    if (activeTab.value !== 'basic') {
      await handleTabChange(activeTab.value)
    }
  }
})

// 仅携带子体系 ID 时，从体系树反查所属计划并回写 URL（供用户中心等外部系统直连）
const ensureProgIdFromQuery = async (): Promise<void> => {
  if (route.query.progId) return
  const queryTierSettingId = getQueryValue(route.query, 'tierSettingId')
  if (!queryTierSettingId) return
  try {
    const response: any = await tierSettingTree({ langCode: getLocalesKey() })
    if (response && response.bizCode === 1) {
      const hit = resolveTreeSelection(response.data || [], queryTierSettingId)
      if (hit) {
        await router.replace({
          query: { ...route.query, progId: String(hit.parent.id ?? '') }
        })
      } else {
        ElMessage.warning(`未找到层级体系 [${queryTierSettingId}]，请确认后重试`)
      }
    }
  } catch (error) {
    console.error('反查层级体系所属计划失败:', error)
  }
}

onMounted(async() => {
  // 缺省 progId 时先按子体系 ID 反查补齐，详情读取依赖 route.query.progId
  await ensureProgIdFromQuery()
  const progId = route.query.progId
  // 获取方案详情
  if (progId) {
    await loadSchemeInfo()
    // URL 指定了非默认页签时，直接加载对应 tab 数据
    if (activeTab.value !== 'basic') {
      await handleTabChange(activeTab.value)
    }
  }
})
</script>

<style scoped>
.page-main {
  padding: 20px;
}

.loading-container {
  min-height: 400px;
  position: relative;
}
.page-header {
  display: flex;
  justify-content: space-between;
}
.page-header h2 {
  margin: 0 0 20px 0;
}
.scheme-header-info {
  background-color: #ffffff;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
  border: 1px solid #ebeef5;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.header-row {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 24px;
  margin-bottom: 16px;
}

.header-row:last-child {
  margin-bottom: 0;
}

.name-status-row {
  padding-bottom: 16px;
  border-bottom: 1px solid #ebeef5;
}

.scheme-name-wrapper {
  display: flex;
  align-items: center;
  flex: 1;
  min-width: 300px;
}

.scheme-name {
  font-size: 20px;
  font-weight: 600;
  color: #303133;
  margin-left: 8px;
}

.status-wrapper {
  display: flex;
  align-items: center;
  min-width: 120px;
}

.other-info-row {
  padding: 16px 0;
  border-bottom: 1px solid #f5f7fa;
}

.scope-row {
  padding-top: 16px;
}

.info-item {
  display: flex;
  align-items: center;
  margin-right: 20px;
}

.info-item.full-width {
  flex: 1;
  min-width: 100%;
}

.info-item .label {
  font-weight: 500;
  color: #606266;
  margin-right: 8px;
  white-space: nowrap;
  font-size: 14px;
}

.info-item .value {
  color: #303133;
  word-break: break-all;
  font-size: 14px;
}

.scheme-tabs {
  margin-top: 20px;
}

.tab-content {
  padding: 20px 0;
}
</style>

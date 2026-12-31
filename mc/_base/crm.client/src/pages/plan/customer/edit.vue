<route lang="json">
{
  "name": "customerTypeSchemeEdit",
  "meta": {
    "auth": true,
    "title": "客户方案编辑"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>客户方案{{ isViewMode ? '详情' : '编辑' }}</h2>
      <el-button type="primary" plain @click="goToEdit">{{ isViewMode ? '编辑' : '查看' }}</el-button>
    </div>
    <!-- 头部信息区域 -->
    <div class="scheme-header-info">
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
          <span class="label">方案ID：</span>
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
          <span class="value">{{ formatScopeText(schemeInfo.scopeType, schemeInfo.poolName?.[getLocalesKey()]) }}</span>
        </div>
      </div>
    </div>

    <!-- Tab切换区域 -->
    <el-tabs v-model="activeTab" class="scheme-tabs">
      <el-tab-pane label="基础信息" name="basic">
        <div class="tab-content">
          <!-- 方案基本信息区块 -->
          <div class="info-section">
            <h3 class="section-title">方案基本信息</h3>
            <el-form ref="basicFormRef" :model="formData" :rules="basicRules" label-width="140px">
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item label="方案名称" prop="progName">
                    <el-input-i18n v-model="formData.progName" placeholder="请输入方案名称" :maxlength="50" show-word-limit :disabled="isViewMode" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item label="业务适用范围" prop="poolId">
                    <ScopeSelector
                      v-model:scope-type="formData.scopeType"
                      v-model:scope-id="formData.poolId"
                      v-model:scope-name="scopeName"
                      :disabled="isViewMode || formData.hadVersion"
                    />
                    <div v-if="isViewMode || formData.hadVersion" class="scope-tip">如需修改，请在业务项目组管理功能中修改</div>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item label="方案描述" prop="progDesc">
                    <el-input-i18n v-model="formData.progDesc" type="textarea" placeholder="请输入方案描述" :rows="4" :maxlength="500" show-word-limit :disabled="isViewMode" />
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </div>

          <!-- 客户数据模型区块 -->
          <div class="info-section">
            <h3 class="section-title">客户数据模型</h3>
            <div class="model-display" v-loading="modelLoading" :element-loading-text="modelLoadingText">
              <!-- 显示模型数据 -->
              <template v-if="schemeInfo.models && schemeInfo.models.length > 0">
                <el-row :gutter="20" v-for="model in schemeInfo.models" :key="model.modelCode" class="model-row">
                  <el-col :span="8">
                    <div class="model-info-item">
                      <span class="label">客户{{ model.modelType == 1 ? '主模型' : '资料模型' }}名称：</span>
                      <div class="model-name-value">
                        <span class="name-text">{{ model.modelName[getLocalesKey()] }}</span>
                        <el-button type="primary" link size="small" @click="openModelDetail(model)">查看详情</el-button>
                      </div>
                    </div>
                  </el-col>
                  <el-col :span="8">
                    <div class="model-info-item">
                      <span class="label">模型标识：</span>
                      <span class="value">{{ model.modelCode }}</span>
                    </div>
                  </el-col>
                </el-row>
              </template>

              <!-- 只有在非loading状态下且确定没有数据时才显示暂无数据 -->
              <div v-if="!modelLoading && !modelInitTimeout && schemeInfo.models !== undefined && schemeInfo.models.length === 0" class="no-models">
                <el-empty description="暂无模型数据" />
              </div>

              <!-- 初始化超时态：给用户一个明确的出口，可以手动重查 -->
              <div v-if="modelInitTimeout" class="model-timeout">
                <el-empty description="模型初始化耗时较长，暂未就绪，可稍后手动重查">
                  <el-button type="primary" @click="restartLoadModels">重新检查</el-button>
                </el-empty>
              </div>
            </div>
          </div>
        </div>
      </el-tab-pane>

      <el-tab-pane label="管理规则" name="rules">
        <div class="tab-content">
          <!-- 管理规则子tab -->
          <el-tabs v-model="activeRulesTab" class="rules-sub-tabs">
            <el-tab-pane label="客户判重规则" name="duplicate" :disabled="true">
              <div class="sub-tab-content">
                <div class="disabled-content">
                  <el-empty description="客户判重规则功能暂未开放" />
                </div>
              </div>
            </el-tab-pane>

            <el-tab-pane label="客户业务动作管理" name="business-action">
              <div class="sub-tab-content">
                <!-- <div class="action-header">
                  <el-button type="primary" :icon="Plus" @click="handleAddCustomAction">新建自定义动作</el-button>
                </div> -->

                <div class="action-table-container">
                  <el-table :data="businessActionList" style="width: 100%" border>
                    <el-table-column prop="actionName" label="业务动作名称" min-width="150">
                      <template #default="{ row }">
                        <div>{{ row.actionName[getLocalesKey()] }}</div>
                      </template>
                    </el-table-column>
                    <el-table-column prop="actionCode" label="动作code" min-width="120" />
                    <el-table-column prop="actionType" label="预置/自定义" min-width="100">
                      <template #default="{ row }">
                        <el-tag :type="row.actionType == 1 ? 'success' : 'info'" size="small">
                          {{ row.actionType === 1 ? '预置' : '未知' }}
                        </el-tag>
                      </template>
                    </el-table-column>
                    <el-table-column prop="updateTime" label="最后修改" min-width="150">
                      <template #default="{ row }">
                        {{ formatTime(row.updateTime) }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="bizStatus" label="启用状态" min-width="100">
                      <template #default="{ row }">
                        <el-tag :type="row.bizStatus == 2 ? 'danger' : 'success'" size="small">
                          {{ row.bizStatus === 2 ? '禁用' : '启用' }}
                        </el-tag>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作" min-width="150" fixed="right" v-if="!isViewMode">
                      <template #default="{ row }">
                        <el-button :type="row.bizStatus == 2 ? 'success' : 'danger'" link size="small" @click="handleToggleActionStatus(row)">
                          {{ row.bizStatus === 2 ? '启用' : '禁用' }}
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </div>
              </div>
            </el-tab-pane>
          </el-tabs>
        </div>
      </el-tab-pane>
    </el-tabs>

    <div class="dialog-footer" v-if="!isViewMode && activeTab == 'basic'">
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSubmit" :loading="loading">保存修改</el-button>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, nextTick, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { getLocalesKey } from '@/i18n'
import { editCustProgram, getCustProgramDetail, getCustDataModel, updateCustActions, getTenantInfo } from '@/api/customer'
import { formatScopeText, DEFAULT_SCOPE_TYPE } from '@/utils/scope'
import { resolveTabFromQuery } from '@/utils/routeParams'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  poolId: string
  scopeType: string
  refProgId: string
  refModel: string
  refPoolSource: string
  hadVersion: boolean
}

interface BusinessGroup {
  id: string
  name: string
  projectCount?: number
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface BusinessAction {
  id: string
  actionName: string
  actionCode: string
  actionType: 1 | 0
  updateTime: string
  bizStatus: 2 | 1
}

interface SchemeInfo {
  id?: string | number
  progName?: I18nValue
  progNo?: string
  versionStatus?: string
  createTime?: string
  updateTime?: string
  updator?: string
  businessScope?: string
  poolName?: I18nValue
  poolId?: string | number
  scopeType?: string
  models?: ModelInfo[]
}

interface ModelInfo {
  modelName: string
  modelCode: string
  modelType: '1' | '2' // 1: 主模型, 2: 资料模型
}

interface Props {
  modelValue?: boolean
  progId?: string
  type?: 1 | 2
}

const router = useRouter()
const route = useRoute()

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  progId: '',
  type: 1
})

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'update:modelValue', value: boolean): void
}>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value: boolean) => emit('update:modelValue', value)
})

const loading = ref(false)
const modelLoading = ref(false)
// 加载文案分阶段：短时间走通用文案，超过几轮轮询后换成明确的初始化说明
const modelLoadingText = ref('正在加载模型数据...')
// 初始化超时标志：超时后给用户展示内联重查入口
const modelInitTimeout = ref(false)
const formRef = ref<any>(null)
const basicFormRef = ref<any>(null)
const showAddGroupDialog = ref(false)

// Tab相关
// 支持 URL 参数 tab 直达指定页签（basic/rules），供用户中心等外部系统直连
const activeTab = ref(resolveTabFromQuery(route.query, ['basic', 'rules'], 'basic'))
const activeRulesTab = ref('business-action')
const isViewMode = computed(() => route.query.mode === 'view')

// 范围名称回显
const scopeName = ref('')

// 方案信息
const schemeInfo = ref<SchemeInfo>({
  models: undefined // 初始状态为undefined，确保loading能正确显示
})

// 业务项目组相关数据
const businessGroupList = ref<BusinessGroup[]>([])
const selectedGroupsInfo = ref<BusinessGroup[]>([])

// 业务动作列表
const businessActionList = ref<BusinessAction[]>([])

// 租户信息
const tenantInfo = ref<{ tenantId: string; applicationId: string; custBusinessId: string; loyaltyBusinessId: string } | null>(null)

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
  poolId: '',
  scopeType: DEFAULT_SCOPE_TYPE,
  refProgId: '',
  refModel: '',
  refPoolSource: '',
  hadVersion: false
})

const basicRules = {
  progName: [{ required: true, message: '请输入方案名称', trigger: 'blur' }],
  poolId: [{ required: true, message: '请选择业务适用范围', trigger: 'change' }]
}

// 去编辑模式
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

// 格式化时间
const formatTime = (time?: string) => {
  if (!time) return '--'
  return new Date(time).toLocaleString('zh-CN')
}

// 获取状态类型
const getStatusInfo = (status: string | number) => {
  // 修正这个判断条件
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

// 获取业务项目组列表
const getBusinessGroupList = () => {
  // 这里应该调用API获取业务项目组列表
  // 暂时使用模拟数据
  businessGroupList.value = [
    {
      id: '1',
      name: '电商业务组',
      projectCount: 5
    },
    {
      id: '2',
      name: '金融业务组',
      projectCount: 3
    }
  ]
}
// 切换动作状态
const handleToggleActionStatus = async (row: BusinessAction) => {
  try {
    const newStatus = row.bizStatus === 2 ? 1 : 2
    const action = newStatus === 1 ? '启用' : '禁用'

    // 调用接口更新状态
    const res = await updateCustActions({
      progId: route.query.progId as string,
      progAction: {
        actionCode: row.actionCode,
        bizStatus: newStatus
      }
    })

    if (res.bizCode === 1) {
      ElMessage.success(`${action}动作成功`)

      // 只更新业务动作列表，不重新加载整个方案详情（避免清空models数据）
      const detailRes = await getCustProgramDetail({ progId: route.query.progId, edit: !isViewMode.value })
      if (detailRes.bizCode === 1 && detailRes.data) {
        businessActionList.value = detailRes.data.actions || []
      }
    } else {
      ElMessage.error(res.msg || `${action}动作失败`)
    }
  } catch (error) {
    ElMessage.error('操作失败')
    console.error('更新动作状态失败:', error)
  }
}

// 模型就绪轮询上限：2 秒 × 150 次 = 5 分钟（基准版异步建表实测约 3 分钟，留足余量）
const MODEL_POLL_MAX_COUNT = 150
const MODEL_POLL_INTERVAL = 2000

// 获取客户数据模型
// 契约：创建方案后分表与数据模型由后台任务异步收尾，未就绪时接口返回 ready=false，
// 前端必须按 ready 持续轮询，不能按「models 为空」重试两三次就放弃
const loadCustDataModels = async (retryCount = 0) => {
  // 第一次调用时设置loading，轮询时保持loading状态
  if (retryCount === 0) {
    modelLoading.value = true
    modelInitTimeout.value = false
    modelLoadingText.value = '正在加载模型数据...'
  }
  // 轮询几轮后仍未就绪，换成明确的初始化说明，避免用户盯着空白加载不明所以
  if (retryCount >= 3) {
    modelLoadingText.value = '模型初始化中，通常需要几分钟，完成后将自动展示，无需刷新页面'
  }

  try {
    const res = await getCustDataModel({
      progId: route.query.progId,
      edit: true
    })

    // 检查接口返回的数据结构
    if (res.bizCode === 1 && res.data) {
      const responseData = res.data

      if (responseData.ready === false) {
        // 模型尚未就绪（后台建表任务执行中），继续轮询直到就绪或达到上限
        if (retryCount < MODEL_POLL_MAX_COUNT) {
          setTimeout(() => {
            loadCustDataModels(retryCount + 1)
          }, MODEL_POLL_INTERVAL)
        } else {
          // 超过轮询上限仍未就绪，进入超时态，给用户内联重查入口
          modelLoading.value = false
          modelInitTimeout.value = true
        }
        return
      }

      // ready=true：就绪，models 为空代表确实没有模型数据，直接更新并结束 loading
      schemeInfo.value = {
        ...schemeInfo.value,
        models: responseData.models || []
      }
      modelLoading.value = false
    } else {
      ElMessage.error('获取客户数据模型失败')
      modelLoading.value = false
    }
  } catch (error) {
    ElMessage.error('获取客户数据模型失败')
    console.error('获取客户数据模型失败:', error)
    modelLoading.value = false
  }
}

// 超时态手动重查：重新开始一轮轮询
const restartLoadModels = () => {
  loadCustDataModels(0)
}

// 获取方案详情
const loadSchemeInfo = async () => {
  try {
    const res = await getCustProgramDetail({ progId: route.query.progId, edit: !isViewMode.value })
    if (res.bizCode === 1 && res.data) {
      // 处理方案信息数据（保留已加载的models数据，不覆盖）
      schemeInfo.value = {
        ...res.data,
        versionStatus: res.data.versionStatus || '0',
        models: schemeInfo.value.models // 保留已有的models数据，避免切换tab后丢失
      }
      businessActionList.value = res.data.actions || []

      // 批量处理表单数据
      Object.keys(formData).forEach((key) => {
        if (res.data[key] !== undefined) {
          ;(formData as any)[key] = res.data[key]
        }
      })

      // 确保业务适用范围字段正确映射（范围类型兼容：未回传时按项目组处理）
      formData.scopeType = res.data.scopeType || DEFAULT_SCOPE_TYPE
      if (res.data.poolId) {
        await nextTick()
        formData.poolId = String(res.data.poolId)
        if (res.data.poolName) {
          scopeName.value = res.data.poolName[getLocalesKey()] || res.data.poolName.zh_CN || ''
        }
      }
    } else {
      ElMessage.error(res.msg || '获取方案详情失败')
    }
  } catch (error) {
    ElMessage.error('获取方案详情失败')
    console.error('获取方案详情失败:', error)
  }
}

// 提交表单
const handleSubmit = async () => {
  try {
    const basicValid = await basicFormRef.value?.validate()

    if (!basicValid) return

    loading.value = true

    const res = await editCustProgram({ ...formData, progId: route.query.progId })

    if (res.bizCode === 1) {
      ElMessage.success('修改成功')
      handleClose()
    } else {
      ElMessage.error(res.msg || '修改失败')
    }
  } catch (error) {
    ElMessage.error('修改失败')
  } finally {
    loading.value = false
  }
}

const handleClose = () => {
  router.push('/plan/customer/list')
}

// 获取租户信息
const loadTenantInfo = async () => {
  try {
    const res = await getTenantInfo({})
    if (res.bizCode === 1 && res.data) {
      tenantInfo.value = res.data
    }
  } catch (error) {
    console.error('获取租户信息失败:', error)
  }
}

// 打开模型详情
const openModelDetail = (model:any) => {
  const sbase = import.meta.env.VITE_META_URL
  const base = `${sbase}/model/dbForm/detail`
  const applicationId = tenantInfo.value?.applicationId ?? ''
  const tenantId = tenantInfo.value?.tenantId ?? ''
  const url = `${base}?type=view&applicationId=${applicationId}&tenantId=${tenantId}&id=${model.modelId}`
  window.open(url, '_blank')
}

onMounted(async () => {
  // 获取业务项目组列表
  getBusinessGroupList()
  // 获取租户信息
  loadTenantInfo()
  const progId = route.query.progId
  // 获取方案详情
  if (progId) {
    // 先加载基础方案信息
    await loadSchemeInfo()
    // 再独立加载客户数据模型（支持重试机制）
    await loadCustDataModels()
  }
})
</script>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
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

.info-section {
  margin-bottom: 32px;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 20px;
  padding-bottom: 8px;
  border-bottom: 2px solid #409eff;
}

.rules-sub-tabs {
  margin-top: 16px;
}

.sub-tab-content {
  padding: 16px 0;
}

.disabled-content {
  text-align: center;
  padding: 40px 0;
}

.action-header {
  margin-bottom: 20px;
  display: flex;
  justify-content: flex-start;
}

.action-table-container {
  margin-top: 16px;
}

.business-scope-container {
  width: 100%;
}

.business-group-container {
  width: 100%;
}

.add-group-section {
  margin-bottom: 16px;
  display: flex;
  align-items: center;
}

.selected-groups-info {
  background-color: #f5f7fa;
  padding: 12px;
  border-radius: 4px;
  border: 1px solid #e4e7ed;
}

.info-title {
  font-weight: 500;
  margin-bottom: 8px;
  color: #606266;
}

.group-info-item {
  display: flex;
  align-items: center;
  padding: 4px 0;
}

.group-name {
  font-weight: 500;
  color: #303133;
}

.project-count {
  color: #909399;
  margin-left: 8px;
}

/* 禁用tab的样式 */
:deep(.el-tabs__item.is-disabled) {
  color: #c0c4cc !important;
  cursor: not-allowed !important;
}

:deep(.el-tabs__item.is-disabled:hover) {
  color: #c0c4cc !important;
}

.model-display {
  /* padding: 16px; */
  background-color: #f5f7fa;
  border-radius: 4px;
  border: 1px solid #e4e7ed;
  min-height: 200px; /* 添加默认高度，避免loading时布局跳动 */
  position: relative;
}

.model-row {
  margin: 0 !important;
  margin-bottom: 16px;
  padding: 12px;
  background-color: #ffffff;
  border-radius: 4px;
}

.model-row:last-child {
  margin-bottom: 0;
}

.model-info-item {
  display: flex;
  flex-direction: column;
  margin-bottom: 8px;
  width: 100%;
}

.model-info-item .label {
  font-weight: 500;
  color: #606266;
  margin-bottom: 4px;
  white-space: nowrap;
  align-self: flex-start;
}

.model-info-item .value {
  color: #303133;
  word-break: break-all;
  padding: 8px 12px;
  background-color: #f5f7fa;
  border-radius: 4px;
  max-width: 100%;
}

.model-name-value {
  display: flex;
  align-items: center;
  padding: 8px 12px;
  background-color: #f5f7fa;
  border-radius: 4px;
}

.model-name-value .name-text {
  flex: 1;
  min-width: 0;
  color: #303133;
  word-break: break-all;
}

/* 优化loading遮罩样式 */
:deep(.el-loading-mask) {
  border-radius: 4px;
}

.no-models {
  text-align: center;
  padding: 80px 0; /* 增加padding，使暂无数据在loading区域居中显示 */
}

.wd-320 {
  width: 320px;
}

.scope-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
  margin-left: 10px;
}
</style>

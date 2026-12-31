<template>
  <div class="equity-quota-page">
    <div class="page-header">
      <div class="breadcrumb">
        <h2>权益额度规则</h2>
      </div>
      <template v-if="!isConfigExist && !isInSettingMode">
        <el-button type="primary" v-if="checkPermission('BenefitQuotaruleQuery')" @click="handleSettingsClick">设置</el-button>
      </template>
      <template v-else-if="isInSettingMode">
        <div class="btns">
          <el-button @click="handleCancelSetting">取消</el-button>
          <el-button type="primary" v-if="checkPermission('BenefitQuotaruleEdit')" @click="handleSubmitSetting">提交</el-button>
        </div>
      </template>
      <template v-else-if="isConfigExist && !isInEditMode">
        <el-button type="primary" v-if="checkPermission('BenefitQuotaruleEdit')" @click="handleEditClick">去修改</el-button>
      </template>
      <template v-else-if="isConfigExist && isInEditMode">
        <div class="btns">
          <el-button @click="handleCancelEdit">取消</el-button>
          <el-button @click="handleReset">重置</el-button>
          <el-button style="color: red" v-if="checkPermission('BenefitQuotarulePublish')" @click="handleSaveAndPublish">保存并发布</el-button>
          <el-button type="primary" v-if="checkPermission('BenefitQuotaruleEdit')" @click="handleSaveDraft">保存草稿</el-button>
        </div>
      </template>
    </div>
    <div class="update-info">
      <div class="info-text">
        <span v-if="updateInfo.updateTime">最近更新：{{ updateInfo.updateTime }}</span>
        <span v-if="updateInfo.updateTime && updateInfo.updator" class="dot-divider"></span>
        <span v-if="updateInfo.updator">修改人：{{ updateInfo.updator }}</span>
      </div>
      <!-- <el-button link type="primary">历史更新记录</el-button> -->
    </div>

    <div class="card owner-card" v-if="isInSettingMode || isInEditMode || isConfigExist">
      <div class="card-header">
        <div class="card-title">
          <el-icon class="title-icon"><UserFilled /></el-icon>
          <div class="title-text">Owner 主体额度配置</div>
        </div>
        <el-radio-group v-model="bocPeriod" size="small" class="mode-switch" :disabled="!isInEditMode && !isInSettingMode">
          <el-radio-button :label="1">统一额度</el-radio-button>
          <el-radio-button :label="2" disabled>分层额度</el-radio-button>
          <el-radio-button :label="3">不限制</el-radio-button>
        </el-radio-group>
      </div>
      <div v-if="bocPeriod === 3" class="no-limit-info">
        <el-icon class="info-icon"><InfoFilled /></el-icon>
        <span class="info-text">当前权益不需要对Owner主体进行额度控制</span>
      </div>
      <div v-else class="form-grid">
        <div class="form-item">
          <p class="label">额度周期</p>
          <el-select v-model="ownerConfig.cycle" placeholder="请选择额度周期" :disabled="!isInEditMode && !isInSettingMode">
            <el-option label="每年" :value="1" />
            <el-option label="每季度" :value="2" />
            <el-option label="每月" :value="3" />
            <el-option label="每周" :value="4" />
            <el-option label="每日" :value="5" />
            <el-option label="永久" :value="6" />
          </el-select>
        </div>
        <div class="form-item">
          <p class="label">周期内额度</p>
          <el-input v-model.number="ownerConfig.quotaLimit" :min="1" :max="999999" placeholder="请输入次数" :disabled="!isInEditMode && !isInSettingMode">
            <template #append>次</template>
          </el-input>
        </div>
      </div>
    </div>

    <div class="card auth-card">
      <div class="card-header">
        <div class="card-title">
          <el-icon class="title-icon purple"><Share /></el-icon>
          <div class="title-block">
            <div class="title-text">额度授权规则</div>
            <p class="subtitle">将 Owner 的额度权益授权给关联主体使用</p>
          </div>
        </div>
        <el-button v-if="(isInEditMode || isInSettingMode) && checkPermission('BenefitQuotaruleEdit')" type="primary" plain @click="showAddDialog">新增授权</el-button>
      </div>
      <el-table :data="authorizationRules.data" border stripe class="quota-table" header-cell-class-name="table-header" fit>
        <el-table-column prop="relation" label="授权对象关系" min-width="120" show-overflow-tooltip>
          <template #default="{ row }">
            <span class="link-text">{{ row.relation }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="mode" label="授权模式" width="100">
          <template #default="{ row }">
            <el-link type="primary" :underline="false">{{ row.mode }}</el-link>
          </template>
        </el-table-column>
        <el-table-column prop="quotaSetting" label="额度设定" min-width="90" show-overflow-tooltip>
          <template #default="{ row }">
            <span class="primary-strong">{{ row.quotaSetting }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="enableStatus" label="状态" width="90">
          <template #default="{ row }">
            <span class="status-badge" :class="row.enableStatus === 0 ? 'status-active' : 'status-inactive'">
              <span class="dot"></span>
              {{ row.enableStatus === 0 ? '启用' : '禁用' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" align="center">
          <template #default="{ row, $index }">
            <div class="action-buttons">
              <!-- 未编辑状态时，显示编辑、查看、启用/禁用按钮 -->
              <template v-if="!isInEditMode">
                <el-button link type="primary" size="small" v-if="checkPermission('BenefitQuotaruleQuery')" @click="handleViewDetail(row)">查看</el-button>
                <el-button link type="primary" size="small" @click="handleToggleStatus(row, $index)">
                  {{ row.enableStatus === 0 ? '禁用' : '启用' }}
                </el-button>
                <el-button link type="danger" size="small" @click="deleteAuthorization($index)">删除</el-button>
              </template>
              <template v-else>
                <el-button link type="primary" size="small" v-if="checkPermission('BenefitQuotaruleEdit')" @click="handleEditClickAsync($index)">编辑</el-button>
              </template>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!--新增授权规则弹框-->
    <el-dialog :title="dialogTitle" v-model="dialogVisible" width="520px" @close="resetForm">
      <el-form :model="currentRule" :rules="ruleFormRules" ref="ruleFormRef" label-width="140px">
        <el-form-item label="选择关联主体" prop="relation">
          <el-select v-model="currentRule.relation" placeholder="请选择关联主体" :loading="subjectLoading" @visible-change="handleSubjectSelectVisible" :disabled="isViewing">
            <el-option v-for="subject in subjectList" :key="subject.relation.metaCode" :label="getSubjectOptionLabel(subject)" :value="subject.relation.metaCode" />
          </el-select>
        </el-form-item>

        <el-form-item label="授权模式" prop="authGrantType">
          <el-radio-group v-model="currentRule.authGrantType" :disabled="isViewing">
            <el-radio :label="1">共享 Owner 额度</el-radio>
            <el-radio :label="2">单独设置额度</el-radio>
          </el-radio-group>
        </el-form-item>

        <!-- 当选择单独设置额度时显示额度模式选择 -->
        <el-form-item v-if="currentRule.authGrantType === 2" label="额度模式" prop="authPeriod">
          <el-radio-group v-model="currentRule.authPeriod" size="small" :disabled="isViewing">
            <el-radio-button :label="1">统一额度</el-radio-button>
            <el-radio-button :label="2" disabled>分层额度</el-radio-button>
            <el-radio-button :label="3">不限制</el-radio-button>
          </el-radio-group>
        </el-form-item>

        <!-- 单独设置额度时的配置 -->
        <div v-if="currentRule.authGrantType === 2" class="dialogcontent">
          <div v-if="currentRule.authPeriod === 3" class="no-limit-info">
            <el-icon class="info-icon"><InfoFilled /></el-icon>
            <span class="info-text">当前权益不需要对授权主体进行额度控制</span>
          </div>
          <div v-else class="form-grid">
            <div class="form-item">
              <p class="label">额度周期</p>
              <el-select v-model="currentRule.authPeriodType" placeholder="请选择额度周期" :disabled="isViewing">
                <el-option label="每年" :value="1" />
                <el-option label="每季度" :value="2" />
                <el-option label="每月" :value="3" />
                <el-option label="每周" :value="4" />
                <el-option label="每日" :value="5" />
                <el-option label="永久" :value="6" />
              </el-select>
            </div>
            <div class="form-item">
              <p class="label">周期内额度</p>
              <el-input v-model.number="currentRule.authPeriodValue" :min="1" :max="999999" placeholder="请输入次数" :disabled="isViewing">
                <template #append>次</template>
              </el-input>
            </div>
          </div>
        </div>
      </el-form>

      <template #footer v-if="!isViewing">
        <span class="dialog-footer">
          <el-button @click="cancelDialog">取消</el-button>
          <el-button type="primary" @click="confirmDialog">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { UserFilled, Share, InfoFilled } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import {
  queryBenefitQuotaConfig,
  getBenefitSubjectList,
  pageBenefitQuotaConfig,
  createBenefitQuotaConfig,
  resetBenefitQuotaConfig,
  saveBenefitQuotaConfig,
  savePublishBenefitQuotaConfig,
  editBenefitQuotaConfig,
  deleteBenefitQuotaConfig,
  enableBenefitQuotaConfig
} from '@/api/operation/equity'
import checkPermission from '@/utils/permission'

// 定义props
const props = defineProps<{
  progId: string
  benefitId: string
  bocId: string
  pno: string
}>()

const router = useRouter()
const bocPeriod = ref<number>(1)

// 存储接口返回的更新信息
const updateInfo = reactive({
  updateTime: '',
  updator: '',
  id: '',
  versionStatus: 0 // 0:草稿, 1:已发布
})

const loading = ref(false)

// 控制按钮显示状态
const isConfigExist = ref(false) // 配置是否存在（接口返回是否为null）
const isInSettingMode = ref(false) // 是否处于设置模式（点击设置后显示提交/取消）
const isInEditMode = ref(false) // 是否处于编辑模式（点击去修改后显示重置/保存并发布/保存草稿）

// 定义关联主体选项类型
interface SubjectOption {
  id: number
  benefitId: number
  relModelId: number
  modelRelFqn: string
  ruleType: number
  relation: {
    metaCode: string
    businessSemanticsType: number
    businessSemantics: {
      zh_CN: string
      zh_HK: string
      en_US: string
    }
    associateTableId: number
    associateTableName: {
      zh_CN: string
      zh_HK: string
      en_US: string
    }
    enableStatus: number
  }
  updator: string
  updateTime: string
  bizStatus: number
}

// 关联主体列表
const subjectList = ref<SubjectOption[]>([])
const subjectLoading = ref(false)

const ownerConfig = reactive({
  cycle: 1, // 默认每年 (1)
  quotaLimit: 12
})

const dialogVisible = ref(false)
const isEditing = ref(false)
const isViewing = ref(false)
const editIndex = ref(-1)

const currentRule = reactive({
  relation: '',
  authGrantType: 1, // 默认选择'共享 Owner 额度' (integer类型)
  authPeriodValue: null as number | null,
  authPeriodType: 1, // 默认每年 (1)
  enableStatus: 0,
  authPeriod: 1 as 1 | 2 | 3 // 添加额度模式字段 (integer类型)
})

const dialogTitle = computed(() => {
  if (isViewing.value) return '查看授权规则'
  return isEditing.value ? '编辑授权规则' : '新增授权规则'
})

const ruleFormRules: FormRules = {
  relation: [{ required: true, message: '请选择关联主体', trigger: 'change' }]
}

const ruleFormRef = ref<FormInstance>()
const saving = ref(false)

const authorizationRules = reactive({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: [] as any[]
})

const showAddDialog = () => {
  isEditing.value = false
  resetForm()
  dialogVisible.value = true
}

// 获取周期文本
const getPeriodText = (periodType: number) => {
  const periodMap: Record<number, string> = {
    1: '年',
    2: '季度',
    3: '月',
    4: '周',
    5: '日',
    6: '永久'
  }
  return periodMap[periodType] || '月'
}

// 获取关联主体显示文本
const getRelationDisplay = (metaCode: string) => {
  const subject = subjectList.value.find((item) => item.relation.metaCode === metaCode)
  if (subject) {
    return getSubjectOptionLabel(subject)
  }
  return metaCode
}

// 根据authModelRelFqn获取对应的metaCode
const getMetaCodeByAuthModelRelFqn = (authModelRelFqn: string) => {
  const subject = subjectList.value.find((item) => item.modelRelFqn === authModelRelFqn)
  if (subject) {
    return subject.relation.metaCode
  }
  return authModelRelFqn
}

const confirmDialog = async () => {
  // 如果是查看模式，直接关闭弹框
  if (isViewing.value) {
    dialogVisible.value = false
    resetForm()
    return
  }

  if (!ruleFormRef.value) return
  await ruleFormRef.value.validate(async (valid) => {
    if (valid) {
      // 获取选中的关联主体信息
      const selectedSubject = subjectList.value.find((item) => item.relation.metaCode === currentRule.relation)
      if (!selectedSubject) {
        ElMessage.error('未找到选中的关联主体信息')
        return
      }

      // 构建授权规则数据
      const authRule = {
        authModelRelFqn: selectedSubject.modelRelFqn, // 关联主体模型关系全限定名
        authGrantType: currentRule.authGrantType, // 授权模式：1-共享Owner额度，2-单独设置额度
        authPeriod: currentRule.authPeriod, // 授权额度模式：1-统一额度，2-分层额度，3-不限制
        authPeriodType: currentRule.authPeriodType, // 授权额度周期类型：1-年，2-季度，3-月，4-周，5-日，6-永久
        authPeriodValue: currentRule.authPeriodValue // 授权额度值
      }

      // 构建表格显示数据
      const tableData = {
        mode: currentRule.authGrantType === 1 ? '共享 Owner 额度' : '单独设置额度',
        quotaSetting: currentRule.authGrantType === 1 ? '共享 Owner 额度' : currentRule.authPeriod === 3 ? '不限制' : `${currentRule.authPeriodValue}次/${getPeriodText(currentRule.authPeriodType)}`,
        enableStatus: currentRule.enableStatus,
        relation: getRelationDisplay(currentRule.relation),
        ...authRule
      }

      if (isEditing.value) {
        // 编辑模式
        authorizationRules.data[editIndex.value] = tableData
      } else {
        // 新增模式
        authorizationRules.data.push(tableData)
      }

      dialogVisible.value = false
      resetForm()
    }
  })
}

const cancelDialog = () => {
  dialogVisible.value = false
  resetForm()
}

const resetForm = () => {
  currentRule.relation = ''
  currentRule.authGrantType = 1 // 重置为默认选择'共享 Owner 额度'
  currentRule.authPeriodValue = null
  currentRule.authPeriodType = 1
  currentRule.authPeriod = 1 // 重置为默认统一额度
  currentRule.enableStatus = 0
  isEditing.value = false
  isViewing.value = false // 重置查看模式
  editIndex.value = -1
  if (ruleFormRef.value) {
    ruleFormRef.value.clearValidate()
  }
}

const showEditDialog = async (index: number) => {
  const rule = authorizationRules.data[index]
  if (!rule) return

  isEditing.value = true
  editIndex.value = index

  // 确保关联主体列表已加载
  if (subjectList.value.length === 0) {
    await loadSubjectList()
  }

  // 映射关联主体关系 - 根据authModelRelFqn获取对应的metaCode
  if (rule.authModelRelFqn) {
    currentRule.relation = getMetaCodeByAuthModelRelFqn(rule.authModelRelFqn)
  }

  // 修复authGrantType映射 - 使用数字类型
  currentRule.authGrantType = rule.mode === '共享 Owner 额度' ? 1 : 2

  if (rule.mode === '共享 Owner 额度') {
    // 共享额度模式，不需要设置具体额度值
    currentRule.authPeriodValue = null
    currentRule.authPeriodType = 1
  } else {
    // 单独设置额度模式，需要解析额度模式
    if (rule.quotaSetting === '统一额度') {
      currentRule.authPeriod = 1
    } else if (rule.quotaSetting === '分层额度') {
      currentRule.authPeriod = 2
    } else if (rule.quotaSetting === '不限制') {
      currentRule.authPeriod = 3
    } else {
      // 解析具体的额度数值
      const parts = rule.quotaSetting?.split('/') ?? []
      if (parts.length > 0) {
        const numberPart = parseInt(parts[0]?.replace(/[^\d]/g, '') || '0', 10)
        const periodPart = parts[1]?.replace('次', '') || '月'
        const periodType = periodPart === '年' ? 1 : 2
        currentRule.authPeriodValue = Number.isNaN(numberPart) ? null : numberPart
        currentRule.authPeriodType = periodType
        currentRule.authPeriod = 1 // 默认统一额度
      }
    }
  }

  currentRule.enableStatus = rule.enableStatus
  dialogVisible.value = true
}

// 加载关联主体列表
const loadSubjectList = async () => {
  if (!props.benefitId) {
    console.warn('benefitId 为空，无法加载关联主体列表')
    return
  }
  try {
    const response = await getBenefitSubjectList({
      benefitId: props.benefitId,
      pageSize: 999,
      pageIndex: 1
    })
    if (response.bizCode === 1) {
      subjectList.value = response.data?.data || []
    }
  } catch (error) {
    console.error('加载关联主体列表失败:', error)
    subjectList.value = []
  } finally {
    subjectLoading.value = false
  }
}

// 获取下拉选项标签
const getSubjectOptionLabel = (option: SubjectOption) => {
  const localeKey = getLocalesKey() as 'zh_CN' | 'zh_HK' | 'en_US'
  const associateTableName = option.relation.associateTableName[localeKey] || option.relation.associateTableName.zh_CN
  const businessSemantics = option.relation.businessSemantics[localeKey] || option.relation.businessSemantics.zh_CN
  const metaCode = option.relation.metaCode

  return `${associateTableName}-${businessSemantics}（${metaCode}）`
}

// 加载额度授权规则列表
const loadRuleList = async () => {
  if (!props.bocId) {
    console.warn('benefitId 为空，无法加载额度授权列表')
    return
  }

  try {
    const response = await pageBenefitQuotaConfig({
      progId: props.progId,
      bocId: props.bocId,
      benefitId: props.benefitId,
      pageSize: authorizationRules.pageSize,
      pageIndex: authorizationRules.pageIndex
    })
    if (response && response.data) {
      const rawData = response.data.data || []

      // 将原始数据映射为表格需要的格式
      authorizationRules.data = rawData.map((config: any) => {
        // 解析授权模式
        const authGrantType = config.authGrantType == 1 ? '共享 Owner 额度' : '单独设置额度'

        // 构建额度设置显示文本
        let quotaSetting = '共享 Owner 额度'
        if (config.authGrantType == 2) {
          if (config.authPeriod == 3) {
            quotaSetting = '不限制'
          } else if (config.authPeriodValue && config.authPeriodType) {
            const periodText = getPeriodText(config.authPeriodType)
            quotaSetting = `${config.authPeriodValue}次/${periodText}`
          }
        }

        // 保持原始的enableStatus数字值，不转换为字符串
        // enableStatus: 0为启用，1为禁用

        return {
          relation: getRelationDisplay(config.authModelRelFqn),
          mode: authGrantType,
          quotaSetting: quotaSetting,
          enableStatus: config.enableStatus,
          authModelRelFqn: config.authModelRelFqn,
          authGrantType: config.authGrantType,
          authPeriod: config.authPeriod,
          authPeriodType: config.authPeriodType,
          authPeriodValue: config.authPeriodValue,
          id: config.id,
          quotaId: config.quotaId,
          versionNo: config.versionNo,
          versionStatus: config.versionStatus !== undefined ? config.versionStatus : 0
        }
      })

      // 更新versionStatus（如果接口返回了配置信息）
      if (response.data.versionStatus !== undefined) {
        updateInfo.versionStatus = response.data.versionStatus
      }
    } else {
      authorizationRules.data = []
      console.warn('额度授权规则列表返回数据为空')
    }
  } catch (error) {
    authorizationRules.data = []
    console.error('加载额度授权规则列表失败:', error)
  } finally {
    // 可以添加加载状态处理
  }
}

// 处理关联主体选择器显示/隐藏事件
const handleSubjectSelectVisible = (visible: boolean) => {
  if (visible && subjectList.value.length === 0) {
    loadSubjectList()
  }
}

const deleteAuthorization = async (index: number) => {
  const rule = authorizationRules.data[index]
  if (!rule || !rule.id) {
    ElMessage.error('未找到要删除的授权规则或规则ID不存在')
    return
  }

  ElMessageBox.confirm('确定要删除这条授权规则吗？', '确认删除')
    .then(async () => {
      try {
        // 调用API删除后台数据
        const response = await deleteBenefitQuotaConfig({
          id: rule.id,
          benefitId: props.benefitId
        })

        if (response && response.bizCode === 1) {
          // API删除成功后，再移除本地数据
          authorizationRules.data.splice(index, 1)
          ElMessage.success('删除成功')
        } else {
          ElMessage.error(response?.message || '删除失败')
        }
      } catch (error) {
        console.error('删除授权规则失败:', error)
        ElMessage.error('删除失败，请稍后重试')
      }
    })
    .catch(() => {})
}

// 处理编辑按钮点击（异步版本）
const handleEditClickAsync = async (index: number) => {
  await showEditDialog(index)
}

// 处理设置按钮点击
const handleSettingsClick = () => {
  isInSettingMode.value = true
}

// 处理去修改按钮点击
const handleEditClick = async () => {
  try {
    loading.value = true

    // 检查必要的参数
    if (!updateInfo.id) {
      ElMessage.error('配置ID不存在，无法获取编辑数据')
      return
    }

    // 调用编辑接口获取配置数据
    const response = await editBenefitQuotaConfig({
      id: updateInfo.id,
      benefitId: props.benefitId
    })

    if (response && response.bizCode === 1 && response.data) {
      const configData = response.data

      // 保存editBenefitQuotaConfig返回的id，用于后续操作
      if (configData.id) {
        updateInfo.id = configData.id
      }

      // 映射Owner主体配置
      if (configData.bocPeriodType) {
        ownerConfig.cycle = configData.bocPeriodType
      }
      if (configData.bocPeriodValue) {
        ownerConfig.quotaLimit = configData.bocPeriodValue
      }
      if (configData.bocPeriod) {
        bocPeriod.value = configData.bocPeriod
      }

      // 映射授权规则 - 根据实际返回的字段名benefitQuotaConfigList
      if (configData.benefitQuotaConfigList && Array.isArray(configData.benefitQuotaConfigList)) {
        authorizationRules.data = configData.benefitQuotaConfigList.map((config: any) => {
          // 解析授权模式
          const authGrantType = config.authGrantType == 1 ? '共享 Owner 额度' : '单独设置额度'

          // 构建额度设置显示文本
          let quotaSetting = '共享 Owner 额度'
          if (config.authGrantType == 2) {
            if (config.authPeriod == 3) {
              quotaSetting = '不限制'
            } else if (config.authPeriodValue && config.authPeriodType) {
              const periodText = getPeriodText(config.authPeriodType)
              quotaSetting = `${config.authPeriodValue}次/${periodText}`
            }
          }

          // 保持原始的enableStatus数字值，不转换为字符串
          // enableStatus: 0为启用，1为禁用

          return {
            relation: getRelationDisplay(config.authModelRelFqn),
            mode: authGrantType,
            quotaSetting: quotaSetting,
            enableStatus: config.enableStatus,
            authModelRelFqn: config.authModelRelFqn,
            authGrantType: config.authGrantType,
            authPeriod: config.authPeriod,
            authPeriodType: config.authPeriodType,
            authPeriodValue: config.authPeriodValue,
            id: config.id,
            quotaId: config.quotaId,
            versionNo: config.versionNo,
            versionStatus: config.versionStatus !== undefined ? config.versionStatus : 0
          }
        })
      } else {
        console.log('未获取到授权规则数据，清空表格')
        authorizationRules.data = []
      }

      // 进入编辑模式
      isInEditMode.value = true
    }
  } catch (error) {
    console.error('调用编辑接口失败:', error)
  } finally {
    loading.value = false
  }
}

// 处理取消编辑按钮点击
const handleCancelEdit = () => {
  isInEditMode.value = false
  // 重新刷新当前页面接口
  fetchBenefitQuotaConfig()
  loadRuleList()
}

// 处理取消设置按钮点击
const handleCancelSetting = () => {
  isInSettingMode.value = false
  // 重置表单数据到初始状态
  resetForm()
}

// 处理提交设置按钮点击
const handleSubmitSetting = async () => {
  try {
    // 构建授权规则数据
    const authRules = authorizationRules.data.map((rule) => {
      // 解析授权模式
      const authGrantType = rule.mode === '共享 Owner 额度' ? '1' : '2'

      // 解析额度设置
      let authPeriod = 1
      let authPeriodType = 1
      let authPeriodValue = null

      if (rule.quotaSetting === '不限制') {
        authPeriod = 3
      } else if (rule.quotaSetting === '分层额度') {
        authPeriod = 2
      } else if (rule.quotaSetting !== '共享 Owner 额度') {
        // 解析 "X次/周期" 格式
        const parts = rule.quotaSetting.split('/')
        if (parts.length === 2) {
          const numberPart = parseInt(parts[0].replace(/[^\d]/g, ''), 10)
          const periodPart = parts[1].replace('次', '')

          authPeriodValue = Number.isNaN(numberPart) ? null : numberPart

          // 转换周期类型
          const periodMap: Record<string, number> = {
            永久: 6,
            年: 1,
            季度: 2,
            月: 3,
            周: 4,
            日: 5
          }
          authPeriodType = periodMap[periodPart] || 1
        }
      }

      return {
        authModelRelFqn: rule.authModelRelFqn,
        authGrantType,
        authPeriod,
        authPeriodType,
        authPeriodValue,
        enableStatus: rule.enableStatus
      }
    })

    // 调用创建权益额度配置接口
    const response = await createBenefitQuotaConfig({
      progId: props.progId,
      progNo: props.pno,
      benefitId: props.benefitId,
      bocId: props.bocId,
      bocPeriod: bocPeriod.value,
      bocPeriodType: ownerConfig.cycle,
      bocPeriodValue: ownerConfig.quotaLimit,
      benefitQuotaConfigs: authRules
    })

    if (response && response.bizCode === 1) {
      ElMessage.success('设置已保存')
      // 保存成功后退出设置模式
      isInSettingMode.value = false
      // 更新配置存在状态
      isConfigExist.value = true
      // 重新加载数据
      fetchBenefitQuotaConfig()
      loadRuleList()
    } else {
      ElMessage.error('设置保存失败')
    }
  } catch (error) {
    console.error('设置保存失败:', error)
    ElMessage.error('设置保存失败')
  }
}

// 处理重置按钮点击
const handleReset = async () => {
  try {
    await ElMessageBox.confirm('确定要重置所有配置吗？', '确认重置')

    // 调用重置接口
    const response = await resetBenefitQuotaConfig({
      progId: props.progId,
      bocId: props.bocId,
      id: updateInfo.id,
      benefitId: props.benefitId
    })

    if (response && response.bizCode === 1) {
      // 重置owner配置
      ownerConfig.cycle = 1
      ownerConfig.quotaLimit = 12
      bocPeriod.value = 1

      // 清空授权规则
      authorizationRules.data = []

      // 重置更新信息
      updateInfo.updateTime = ''
      updateInfo.updator = ''
      updateInfo.id = ''

      ElMessage.success('配置已重置')
      isInEditMode.value = false
      // 重新加载数据
      fetchBenefitQuotaConfig()
      loadRuleList()
    } else {
      ElMessage.error('配置重置失败')
    }
  } catch (error) {
    console.error('配置重置失败:', error)
    if (error !== 'cancel') {
      ElMessage.error('配置重置失败')
    }
  }
}

// 处理保存并发布按钮点击
const handleSaveAndPublish = async () => {
  try {
    const authRules = authorizationRules.data.map((rule) => {
      // 解析授权模式
      const authGrantType = rule.mode === '共享 Owner 额度' ? '1' : '2'

      // 解析额度设置
      let authPeriod = '1'
      let authPeriodType = 1
      let authPeriodValue = null

      if (rule.quotaSetting === '不限制') {
        authPeriod = '3'
      } else if (rule.quotaSetting === '分层额度') {
        authPeriod = '2'
      } else if (rule.quotaSetting !== '共享 Owner 额度') {
        // 解析 "X次/周期" 格式
        const parts = rule.quotaSetting?.split('/') ?? []
        if (parts.length === 2) {
          const numberPart = parseInt(parts[0]?.replace(/[^\d]/g, '') || '0', 10)
          const periodPart = parts[1]?.replace('次', '') || '月'

          authPeriodValue = Number.isNaN(numberPart) ? null : numberPart

          // 转换周期类型
          const periodMap: Record<string, number> = {
            永久: 6,
            年: 1,
            季度: 2,
            月: 3,
            周: 4,
            日: 5
          }
          authPeriodType = periodMap[periodPart] || 1
        }
      }

      return {
        authModelRelFqn: rule.authModelRelFqn,
        authGrantType,
        authPeriod,
        authPeriodType,
        authPeriodValue,
        enableStatus: rule.enableStatus
      }
    })

    // 调用保存并发布权益额度配置接口
    const response = await savePublishBenefitQuotaConfig({
      progId: props.progId,
      progNo: props.pno,
      benefitId: props.benefitId,
      bocId: props.bocId,
      id: updateInfo.id, // 添加从editBenefitQuotaConfig获取的id
      bocPeriod: bocPeriod.value,
      bocPeriodType: ownerConfig.cycle,
      bocPeriodValue: ownerConfig.quotaLimit,
      benefitQuotaConfigs: authRules,
      publishStatus: 'published' // 标记为发布状态
    })

    if (response && response.bizCode === 1) {
      ElMessage.success('权益额度规则保存并发布成功')
      // 保存成功后更新状态
      isConfigExist.value = true
      isInEditMode.value = false
      // 重新加载数据
      fetchBenefitQuotaConfig()
      loadRuleList()
    } else {
      ElMessage.error('权益额度规则保存并发布失败')
    }
  } catch (error) {
    console.error('权益额度规则保存并发布失败:', error)
    ElMessage.error('权益额度规则保存并发布失败')
  }
}

// 处理保存草稿按钮点击
const handleSaveDraft = async () => {
  try {
    const authRules = authorizationRules.data.map((rule) => {
      // 解析授权模式
      const authGrantType = rule.mode === '共享 Owner 额度' ? '1' : '2'

      // 解析额度设置
      let authPeriod = '1'
      let authPeriodType = 1
      let authPeriodValue = null

      if (rule.quotaSetting === '不限制') {
        authPeriod = '3'
      } else if (rule.quotaSetting === '分层额度') {
        authPeriod = '2'
      } else if (rule.quotaSetting !== '共享 Owner 额度') {
        // 解析 "X次/周期" 格式
        const parts = rule.quotaSetting?.split('/') ?? []
        if (parts.length === 2) {
          const numberPart = parseInt(parts[0]?.replace(/[^\d]/g, '') || '0', 10)
          const periodPart = parts[1]?.replace('次', '') || '月'

          authPeriodValue = Number.isNaN(numberPart) ? null : numberPart

          // 转换周期类型
          const periodMap: Record<string, number> = {
            永久: 6,
            年: 1,
            季度: 2,
            月: 3,
            周: 4,
            日: 5
          }
          authPeriodType = periodMap[periodPart] || 1
        }
      }

      return {
        authModelRelFqn: rule.authModelRelFqn,
        authGrantType,
        authPeriod,
        authPeriodType,
        authPeriodValue,
        enableStatus: rule.enableStatus
      }
    })

    // 调用保存草稿权益额度配置接口
    const response = await saveBenefitQuotaConfig({
      progId: props.progId,
      progNo: props.pno,
      benefitId: props.benefitId,
      bocId: props.bocId,
      id: updateInfo.id, // 添加从editBenefitQuotaConfig获取的id
      bocPeriod: bocPeriod.value,
      bocPeriodType: ownerConfig.cycle,
      bocPeriodValue: ownerConfig.quotaLimit,
      benefitQuotaConfigs: authRules
    })

    if (response && response.bizCode === 1) {
      ElMessage.success('权益额度规则保存为草稿成功')
      // 保存成功后更新状态
      isConfigExist.value = true
      isInEditMode.value = false
      // 重新加载数据
      fetchBenefitQuotaConfig()
      loadRuleList()
    } else {
      // ElMessage.error('权益额度规则保存草稿失败')
    }
  } catch (error) {
    console.error('权益额度规则保存草稿失败:', error)
    // ElMessage.error('权益额度规则保存草稿失败')
  }
}

// 查询权益额度配置信息
const fetchBenefitQuotaConfig = async () => {
  loading.value = true
  try {
    const response = await queryBenefitQuotaConfig({
      progId: props.progId,
      bocId: props.bocId,
      benefitId: props.benefitId
    })

    if (response && response.data) {
      updateInfo.updateTime = response.data.updateTime || ''
      updateInfo.updator = response.data.updator || ''
      updateInfo.id = response.data.id
      updateInfo.versionStatus = response.data.versionStatus || 0 // 0:草稿, 1:已发布
      isConfigExist.value = true // 配置已存在

      // 映射Owner主体配置数据
      if (response.data.bocPeriod !== undefined && response.data.bocPeriod !== null) {
        bocPeriod.value = response.data.bocPeriod
      }
      if (response.data.bocPeriodType !== undefined && response.data.bocPeriodType !== null) {
        ownerConfig.cycle = response.data.bocPeriodType
      }
      if (response.data.bocPeriodValue !== undefined && response.data.bocPeriodValue !== null) {
        ownerConfig.quotaLimit = response.data.bocPeriodValue
      }
    } else {
      // 接口返回null或data为空，表示配置不存在
      isConfigExist.value = false
      updateInfo.updateTime = ''
      updateInfo.updator = ''
      updateInfo.id = ''
      updateInfo.versionStatus = 0
      // 重置配置数据
      bocPeriod.value = 1
      ownerConfig.cycle = 1
      ownerConfig.quotaLimit = 12
    }
  } catch (error) {
    console.error('查询权益额度配置失败:', error)
    isConfigExist.value = false
    updateInfo.versionStatus = 0
  } finally {
    loading.value = false
  }
}
watch(
  () => [props.progId, props.bocId],
  ([newProgId, newBocId]) => {
    // 只有当两个关键参数都有效时才执行 API 调用
    if (newProgId && newBocId) {
      fetchBenefitQuotaConfig()
      loadRuleList()
    }
  },
  { immediate: true, deep: true }
)

// 关联主体懒加载不依赖挂载时机：深链/菜单进入时父级在 onMounted 才注入 benefitId，
// 而子组件 onMounted 早于父级执行，预载被静默跳过，首个下拉首显「无数据」。
// 改为 watch benefitId：就位即拉（immediate 覆盖父级先注入完毕的场景）。
watch(
  () => props.benefitId,
  (benefitId) => {
    if (benefitId) {
      loadSubjectList()
    }
  },
  { immediate: true }
)

// 构建保存数据
const buildSaveData = () => {
  const authRules = authorizationRules.data.map((rule) => {
    // 解析授权模式
    const authGrantType = rule.mode === '共享 Owner 额度' ? '1' : '2'

    // 解析额度设置
    let authPeriod = '1'
    let authPeriodType = 1
    let authPeriodValue = null

    if (rule.quotaSetting === '不限制') {
      authPeriod = '3'
    } else if (rule.quotaSetting === '分层额度') {
      authPeriod = '2'
    } else if (rule.quotaSetting !== '共享 Owner 额度') {
      // 解析 "X次/周期" 格式
      const parts = rule.quotaSetting.split('/')
      if (parts.length === 2) {
        const numberPart = parseInt(parts[0].replace(/[^\d]/g, ''), 10)
        const periodPart = parts[1].replace('次', '')

        authPeriodValue = Number.isNaN(numberPart) ? null : numberPart

        // 转换周期类型
        const periodMap: Record<string, number> = {
          永久: 6,
          年: 1,
          季度: 2,
          月: 3,
          周: 4,
          日: 5
        }
        authPeriodType = periodMap[periodPart] || 1
      }
    }

    return {
      authModelRelFqn: rule.authModelRelFqn,
      authGrantType,
      authPeriod,
      authPeriodType,
      authPeriodValue
    }
  })

  return {
    ownerConfig: {
      bocPeriod: bocPeriod.value,
      cycle: ownerConfig.cycle,
      quotaLimit: ownerConfig.quotaLimit
    },
    authorizationRules: authRules
  }
}

// 处理启用/禁用状态切换
const handleToggleStatus = async (row: any, index: number) => {
  if (!row.id) {
    ElMessage.error('规则ID不存在，无法更新状态')
    return
  }

  const currentStatus = row.enableStatus
  const newStatus = currentStatus === 0 ? 1 : 0 // 0为启用，1为禁用
  const actionText = currentStatus === 0 ? '禁用' : '启用'

  try {
    await ElMessageBox.confirm(`确定要${actionText}这条授权规则吗？`, '确认操作')

    // 调用启用/禁用接口
    const response = await enableBenefitQuotaConfig({
      id: row.id,
      benefitId: props.benefitId
    })

    if (response && response.bizCode === 1) {
      // 更新本地数据
      authorizationRules.data[index] = {
        ...row,
        enableStatus: newStatus
      }
      ElMessage.success(`${actionText}成功`)
    }
  } catch (error) {
    console.error(`${actionText}授权规则失败:`, error)
  }
}

// 处理查看详情
const handleViewDetail = (row: any) => {
  if (!row) return

  // 设置查看模式并显示弹框
  isViewing.value = true
  isEditing.value = false
  editIndex.value = -1

  // 确保关联主体列表已加载
  if (subjectList.value.length === 0) {
    loadSubjectList()
  }

  // 填充当前规则数据 - 根据authModelRelFqn获取对应的metaCode
  currentRule.relation = getMetaCodeByAuthModelRelFqn(row.authModelRelFqn) || ''
  currentRule.authGrantType = row.authGrantType || 1
  currentRule.authPeriod = row.authPeriod || 1
  currentRule.authPeriodType = row.authPeriodType || 1
  currentRule.authPeriodValue = row.authPeriodValue || null
  currentRule.enableStatus = row.enableStatus || 0

  dialogVisible.value = true
}

defineExpose({
  save: async () => {
    try {
      const saveData = buildSaveData()

      // 调用创建权益额度配置接口
      const response = await createBenefitQuotaConfig({
        progId: props.progId,
        bocId: props.bocId,
        ...saveData
      })

      if (response && response.bizCode === 1) {
        ElMessage.success('权益额度规则保存成功')
        // 保存成功后更新状态
        isConfigExist.value = true
        isInSettingMode.value = false
        return Promise.resolve()
      } else {
        ElMessage.error('权益额度规则保存失败')
        return Promise.reject(new Error('保存失败'))
      }
    } catch (error) {
      console.error('权益额度规则保存失败:', error)
      ElMessage.error('权益额度规则保存失败')
      return Promise.reject(error)
    }
  }
})
</script>

<style scoped>
.equity-quota-page {
  min-height: 100%;
  max-width: 100%;
  box-sizing: border-box;
  overflow-x: hidden;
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

.update-info {
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-size: 13px;
  color: #7a808c;
  margin-bottom: 16px;
}

.update-info .dot-divider {
  margin: 0 15px;
}

.card {
  background: #fff;
  border-radius: 12px;
  padding: 18px 20px 20px;
  box-shadow: 0 6px 18px rgba(31, 45, 61, 0.05);
  border: 1px solid #eef1f6;
  width: 100%;
  box-sizing: border-box;
}

.card + .card {
  margin-top: 16px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}

.card-title {
  display: flex;
  align-items: center;
  gap: 10px;
}

.title-icon {
  font-size: 20px;
  color: #0e7aff;
}

.title-icon.purple {
  color: #6e7bff;
}

.title-text {
  font-size: 16px;
  color: #1f2d3d;
  font-weight: 600;
}

.title-block {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.subtitle {
  margin: 0;
  color: #8a8f99;
  font-size: 13px;
}

.mode-switch :deep(.el-radio-button__inner) {
  padding: 8px 16px;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 12px 20px;
}

.form-item .label {
  margin: 0 0 8px;
  font-size: 14px;
  color: #5c6470;
}

.auth-card {
  margin-top: 16px;
  width: 100%;
  max-width: 100%;
  overflow-x: auto;
  box-sizing: border-box;
}

.quota-table {
  width: 100%;
  min-width: 600px;
}

.action-buttons {
  display: flex;
  gap: 4px;
  justify-content: center;
  flex-wrap: nowrap;
}

.action-buttons .el-button {
  padding: 0 2px;
  font-size: 12px;
  min-width: auto;
}

/* 表格响应式优化 */
@media screen and (max-width: 1200px) {
  .quota-table {
    font-size: 11px;
  }

  .action-buttons {
    flex-direction: column;
    gap: 2px;
  }

  .action-buttons .el-button {
    margin: 0;
    padding: 0 1px;
    font-size: 11px;
  }
}

@media screen and (max-width: 768px) {
  .quota-table {
    min-width: 500px;
  }

  .el-table-column--selection {
    width: 40px !important;
  }
}

:deep(.table-header) {
  background: #f7f8fb !important;
  color: #6a7280;
  font-weight: 600;
}

.link-text {
  color: #1f2d3d;
  cursor: pointer;
}

.link-text:hover {
  color: #0e7aff;
}

.primary-strong {
  color: #0e7aff;
  font-weight: 600;
}

.status-badge {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  color: #606a78;
}

.status-badge .dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: #18c161;
}

.status-badge.status-inactive .dot {
  background: #c0c4cc;
}

.save-action {
  margin-top: 20px;
  text-align: right;
}

.input-with-select :deep(.el-input-group__append) {
  padding: 0;
}

.quota-cycle-select {
  width: 120px;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 8px;
}

.no-limit-info {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 16px;
  background: #f0f9ff;
  border-radius: 8px;
  border: 1px solid #b3d8ff;
}

.info-icon {
  font-size: 16px;
  color: #0e7aff;
}

.info-text {
  font-size: 14px;
  color: #1f2d3d;
}
.dialogcontent {
  margin-left: 140px;
}

/* 响应式表格样式 */
@media screen and (max-width: 1200px) {
  .quota-table {
    font-size: 12px;
  }

  .action-buttons {
    flex-direction: column;
    gap: 4px;
  }

  .action-buttons .el-button {
    margin: 0;
  }
}
</style>

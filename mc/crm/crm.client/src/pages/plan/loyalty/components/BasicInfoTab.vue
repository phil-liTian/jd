<template>
  <div class="tab-content">
    <!-- 计划基本信息区块 -->
    <div class="info-section">
      <h3 class="marb10">计划基本信息</h3>
      <el-form ref="basicFormRef" :model="formData" :rules="basicRules" label-width="140px">
        <el-row :gutter="20">
          <el-col :span="24">
            <el-form-item label="计划名称" prop="progName">
              <el-input-i18n v-model="formData.progName" placeholder="请输入方案名称" :maxlength="50" show-word-limit :disabled="isViewMode" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="24">
            <el-form-item label="计划描述" prop="progDesc">
              <el-input-i18n v-model="formData.progDesc" type="textarea" placeholder="请输入方案描述" :rows="4" :maxlength="500" show-word-limit :disabled="isViewMode" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="24">
            <el-form-item label="业务主体" prop="refId">
              <div class="business-subject-container">
                <!-- Tab 选择 -->
                <div class="subject-type-buttons">
                  <el-button type="primary" plain size="small"> {{ formData.refPoolSource === 1 ? '客户方案' : '数据模型' }} </el-button>
                </div>

                <!-- 模糊搜索下拉框 -->
                <div class="select-with-id">
                  <el-select v-model="formData.refId" placeholder="请选择业务主体" filterable remote :remote-method="remoteMethod" :loading="subjectLoading" class="wd-400" disabled>
                    <el-option v-for="item in businessSubjectOptions" :key="item.value" :label="item.label" :value="item.value">
                      <div class="busibar">
                        <span>{{ item.label }}</span>
                        <span class="rightcon">{{ item.code }}</span>
                      </div>
                    </el-option>
                  </el-select>
                  <div v-if="formData.refId" class="selected-id-display-inline">
                    <span v-if="formData.refPoolSource === 2">数据模型ID: {{ getSelectedItemById(String(formData.refId))?.id }}</span>
                    <span v-else-if="formData.refPoolSource === 1">客户方案ID: {{ getSelectedItemById(String(formData.refId))?.progCode }}</span>
                  </div>
                </div>

                <!-- 提示文案 -->
                <div class="warning-text">业务主体不能修改</div>
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20" v-if="formData.refPoolSource === 1">
          <el-col :span="24">
            <el-form-item label="业务适用范围" prop="poolScopeOption">
              <div class="business-scope-container">
                <el-radio-group v-model="formData.poolScopeOption" :disabled="isViewMode || formData.hadVersion">
                  <el-radio :value="1">同客户方案</el-radio>
                  <el-radio :value="2">自定义选择</el-radio>
                </el-radio-group>
                <div class="warning-text">业务主体为客户方案时，忠诚度计划的项目适用范围必须与客户方案相同，或为客户方案的子集。</div>
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20" v-if="formData.poolScopeOption === 2 || formData.refPoolSource === 2">
          <el-col :span="24">
            <el-form-item label="选择业务适用范围" prop="poolId">
              <div class="business-scope-container">
                <ScopeSelector
                  v-model:scope-type="formData.scopeType"
                  v-model:scope-id="formData.poolId"
                  v-model:scope-name="selectedBusinessScopeName"
                  :disabled="isViewMode || formData.hadVersion"
                  @change="handleScopeChange"
                />
                <div class="warning-text" v-if="formData.refPoolSource === 2">如需修改，请在业务项目组管理功能中修改</div>
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="24">
            <el-form-item label="统一设置" prop="scopeUnified">
              <div class="business-scope-container unified-row">
                <!-- 已发布过的计划与适用范围控件一样禁改（沿用 hadVersion 判断） -->
                <el-switch v-model="scopeUnifiedChecked" :disabled="isViewMode || formData.hadVersion" />
                <span class="unified-tip">业务适用范围统一设置：开启后，本计划下所有子体系（层级体系、数值账户体系、权益体系）的业务适用范围一律跟随本计划，子体系不可再单独配置。</span>
              </div>
            </el-form-item>
          </el-col>
        </el-row>
        
        <el-row :gutter="20" v-if="!isViewMode">
          <el-col :span="24">
            <div class="form-actions">
              <el-button type="primary" @click="saveBasicInfo" :loading="basicInfoLoading">保存修改</el-button>
            </div>
          </el-col>
        </el-row>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage } from 'element-plus'
import { getModelList, updateLoyaltyProgram } from '@/api/loyalty'
import { getSelectDataCustActions } from '@/api/customer'
import { getLocalesKey } from '@/i18n'
import { DEFAULT_SCOPE_TYPE, SCOPE_UNIFIED, SCOPE_INDEPENDENT, isScopeUnified } from '@/utils/scope'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  refPoolSource?: number
  refId?: number
  poolId?: string
  poolName?: I18nValue
  poolScopeOption?: number
  scopeType?: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，空值按项目组兜底
  scopeUnified?: string // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（默认）；未回传按未开启处理
  hadVersion: boolean
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface BusinessSubjectOption {
  label: string
  value: number
  code?: string
}

interface ModelItem {
  id: string
  tableName: I18nValue
  tableCode: string
}

interface CustomerPlanItem {
  progName: I18nValue
  progId: string
  progCode: string
}
const route = useRoute()
const router = useRouter()

const props = defineProps<{
  formData: FormData
  businessScopeOptions?: BusinessScopeOption[]
  isViewMode: boolean
}>()

const emit = defineEmits<{
  (e: 'save', data: FormData): void
  (e: 'businessScopeChange', value: string): void
}>()

const basicFormRef = ref<any>(null)
const basicInfoLoading = ref(false)
const subjectLoading = ref(false)
const businessSubjectOptions = ref<BusinessSubjectOption[]>([])
const isLoadingBusinessOptions = ref(false) // 防止重复加载
const originalData = ref<(ModelItem | CustomerPlanItem)[]>([])

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

// 「业务适用范围统一设置」开关（el-switch 用布尔双向绑定，提交时映射为契约字符串）
const scopeUnifiedChecked = computed({
  get: () => isScopeUnified(props.formData.scopeUnified),
  set: (value: boolean) => {
    props.formData.scopeUnified = value ? SCOPE_UNIFIED : SCOPE_INDEPENDENT
  }
})

const basicRules = {
  progName: [{ required: true, message: '请输入方案名称', trigger: 'blur' }],
  poolId: [
    {
      validator: (rule: any, value: any, callback: any) => {
        if (props.formData.poolScopeOption === 2 && !value) {
          callback(new Error('请选择业务适用范围'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ],
  refProgId: [{ required: true, message: '请选择业务主体', trigger: 'change' }]
}

// 远程搜索方法
const remoteMethod = async (query: string) => {
  if (query) {
    subjectLoading.value = true
    try {
      let response
      // refPoolSource 是数字类型，1 表示客户方案，其他表示数据模型
      if (props.formData.refPoolSource === 1) {
        response = await getSelectDataCustActions({ query })
        originalData.value = response.data || []
        businessSubjectOptions.value = response.data.map((item: any) => ({
          label: item.progName[getLocalesKey()],
          value: Number(item.progId),
          code: item.progCode
        }))
      } else {
        response = await getModelList({ query })
        originalData.value = response.data || []
        businessSubjectOptions.value = response.data.map((item: any) => ({
          label: item.tableName[getLocalesKey()],
          value: Number(item.id),
          code: item.tableCode
        }))
      }
    } catch (error) {
      console.error('获取业务主体列表失败:', error)
    } finally {
      subjectLoading.value = false
    }
  } else {
    // 如果没有查询条件，加载所有选项
    await loadBusinessSubjectOptions()
  }
}

// 加载业务主体选项
const loadBusinessSubjectOptions = async () => {
  // 防止重复加载
  if (isLoadingBusinessOptions.value) {
    return
  }

  isLoadingBusinessOptions.value = true
  subjectLoading.value = true
  try {
    let response
    // refPoolSource 是数字类型，1 表示客户方案，其他表示数据模型
    if (props.formData.refPoolSource === 1) {
      response = await getSelectDataCustActions({})
      originalData.value = response.data || []
      businessSubjectOptions.value = response.data.map((item: any) => ({
        label: item.progName[getLocalesKey()],
        value: Number(item.progId),
        code: item.progCode
      }))
    } else {
      response = await getModelList({})
      originalData.value = response.data || []
      businessSubjectOptions.value = response.data.map((item: any) => ({
        label: item.tableName[getLocalesKey()],
        value: Number(item.id),
        code: item.tableCode
      }))
    }
  } catch (error) {
    console.error('获取业务主体列表失败:', error)
  } finally {
    subjectLoading.value = false
    isLoadingBusinessOptions.value = false
  }
}

// 适用范围选择变化：同步多语言名称（与旧版选择器回显口径一致）并触发校验
const handleScopeChange = ({ scopeId, scopeName }: { scopeType: string; scopeId: string; scopeName: string }) => {
  props.formData.poolName = scopeName ? { zh_CN: scopeName, zh_HK: scopeName, en_US: scopeName } : undefined
  emit('businessScopeChange', scopeId)
  basicFormRef.value?.validateField('poolId')
}

// 根据ID获取选中项的完整信息
const getSelectedItemById = (id: string) => {
  return originalData.value.find((item) => {
    if (props.formData.refPoolSource !== 1) {
      return Number((item as ModelItem).id) === Number(id)
    } else {
      return Number((item as CustomerPlanItem).progId) === Number(id)
    }
  })
}

const saveBasicInfo = async () => {
  try {
    const valid = await basicFormRef.value?.validate()
    if (!valid) return

    basicInfoLoading.value = true

    // 构建请求数据
    const submitData: any = {
      id: route.query.progId,
      ...props.formData
    }

    // poolScopeOption=1 保持相同，不传 poolId/scopeType 让后端保持原值
    // poolScopeOption=2 自定义选择，传递选中的 poolId 与范围类型
    if (props.formData.poolScopeOption === 2) {
      submitData.poolId = props.formData.poolId
      submitData.scopeType = props.formData.scopeType || DEFAULT_SCOPE_TYPE
    } else {
      delete submitData.poolId
      delete submitData.scopeType
    }

    // 业务适用范围统一设置：始终按契约字符串提交（未回传过则按默认 INDEPENDENT）
    submitData.scopeUnified = isScopeUnified(props.formData.scopeUnified) ? SCOPE_UNIFIED : SCOPE_INDEPENDENT

    // 调用 updateLoyaltyProgram 接口保存修改
    const response = await updateLoyaltyProgram(submitData)

    emit('save', props.formData)
    ElMessage.success('基础信息保存成功')
    router.push('/plan/loyalty/list')
  } catch (error) {
    console.error('保存失败:', error)
    basicInfoLoading.value = false
  }
}

watch(
  () => props.formData,
  (newData) => {
    // formData 变化监听
  },
  { deep: true }
)

// 监听formData变化，当refPoolSource和refId准备好后加载业务主体选项
watch(
  () => ({ refPoolSource: props.formData.refPoolSource, refId: props.formData.refId }),
  async (newVal, oldVal) => {
    if (newVal.refPoolSource !== undefined && newVal.refId !== undefined) {
      // immediate 首次触发时 oldVal 为 undefined，或值真正变化时重新加载
      if (!oldVal || oldVal.refPoolSource !== newVal.refPoolSource || oldVal.refId !== newVal.refId) {
        await loadBusinessSubjectOptions()
      }
    }
  },
  { immediate: true }
)

// 监听formData中的poolId和poolName变化，更新显示名称
watch(
  () => [props.formData.poolId, props.formData.poolName],
  () => {
    // 优先使用接口返回的 poolName
    if (props.formData.poolName) {
      selectedBusinessScopeName.value = props.formData.poolName[getLocalesKey()] || Object.values(props.formData.poolName)[0] || ''
    } else if (props.formData.poolId && props.businessScopeOptions) {
      const selectedOption = props.businessScopeOptions.find((opt: BusinessScopeOption) => opt.value === props.formData.poolId)
      if (selectedOption) {
        selectedBusinessScopeName.value = selectedOption.label
      }
    }
  },
  { immediate: true }
)

defineExpose({
  validate: () => basicFormRef.value?.validate()
})
</script>

<style scoped>
.marb10 {
  margin-bottom: 20px;
}

.info-section {
  margin-bottom: 32px;
}

.form-actions {
  display: flex;
  justify-content: center;
  margin-top: 20px;
  padding-top: 20px;
  border-top: 1px solid #eee;
}

.warning-text {
  font-size: 12px;
  color: #e6a23c;
  margin-top: 8px;
}

.unified-row {
  display: flex;
  align-items: center;
  gap: 10px;
}

.unified-tip {
  flex: 1;
  font-size: 12px;
  color: #909399;
  line-height: 1.5;
}

.business-scope-container {
  margin-top: 5px;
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

.busibar {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.rightcon {
  color: #909399;
  font-size: 12px;
}

.wd-400 {
  width: 400px;
}
</style>

<template>
  <el-dialog v-model="dialogVisible" title="新建权益体系" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="140px">
      <el-form-item label="体系名称" prop="benefitName">
        <el-input-i18n v-model="formData.benefitName" placeholder="请输入权益体系名称" :maxlength="50" show-word-limit />
      </el-form-item>

      <el-form-item label="权益体系显示名称" prop="benefitDisplayName">
        <div class="display-name-container">
          <el-input-i18n v-model="formData.benefitDisplayName" placeholder="请输入权益体系显示给客户的名称" :maxlength="15" show-word-limit />
          <div class="quick-options">
            <el-button type="success" plain @click="setDisplayName('会员权益')" size="small">会员权益</el-button>
            <el-button type="success" plain @click="setDisplayName('付费会员权益')" size="small">付费会员权益</el-button>
          </div>
        </div>
      </el-form-item>

      <el-form-item label="体系描述" prop="benefitDesc">
        <el-input-i18n v-model="formData.benefitDesc" type="textarea" placeholder="请输入体系描述" :rows="4" class="wd-500" :maxlength="500" show-word-limit />
      </el-form-item>

      <!-- 计划为「统一设置」时整块隐藏：子体系一律跟随计划范围，创建按「同忠诚度计划」提交 -->
      <el-form-item v-if="!scopeUnifiedPlan" label="业务适用范围" prop="poolSource">
        <div class="business-scope-container">
          <div class="toggle-buttons">
            <el-button :type="useSamePlan ? 'primary' : 'default'" @click="useSamePlan = true" size="small"> 同忠诚度计划 </el-button>
            <el-button :type="!useSamePlan ? 'primary' : 'default'" @click="useSamePlan = false" size="small"> 自定义 </el-button>
          </div>

          <ScopeSelector
            v-if="!useSamePlan"
            v-model:scope-type="formData.scopeType"
            v-model:scope-id="formData.poolId"
            v-model:scope-name="selectedBusinessScopeName"
            style="margin-top: 8px"
            @change="handleScopeChange"
          />
        </div>
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">创建体系</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { getModelList, createBenefit } from '@/api/loyalty'
import { getSelectDataCustActions } from '@/api/customer'
import { DEFAULT_SCOPE_TYPE } from '@/utils/scope'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  benefitName: I18nValue
  benefitDesc: I18nValue
  businessSubject: string // 新增业务主体字段
  poolId: string // 修改字段名，与下拉框v-model对应
  scopeType: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，默认项目组
  businessGroupIds: string[]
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

interface BusinessSubjectOption {
  label: string
  value: string
}

interface ModelItem {
  id: string
  tableName: I18nValue
  tableCode: string
}

interface CustomerPlanItem {
  benefitName: I18nValue
  progId: string
  progCode: string
}

interface Props {
  modelValue?: boolean
  /** 所属计划是否开启「业务适用范围统一设置」：开启时不展示范围配置区，创建按同计划提交 */
  scopeUnifiedPlan?: boolean
}

const route = useRoute()

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  scopeUnifiedPlan: false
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
const isSubmitting = ref(false) // 提交防抖标志
const showAddGroupDialog = ref(false)
const useSamePlan = ref(true) // 默认使用同忠诚度计划

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

// 业务主体相关数据
const businessSubjectType = ref<'1' | '2'>('2') // '2'对应数据模型，'1'对应客户方案
const businessSubjectOptions = ref<BusinessSubjectOption[]>([])
const subjectLoading = ref(false)
const originalData = ref<(ModelItem | CustomerPlanItem)[]>([])

// 业务项目组相关数据
const selectedGroupsInfo = ref<BusinessGroup[]>([])

const formData = reactive<FormData>({
  benefitName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  benefitDisplayName: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  benefitDesc: {
    zh_CN: '',
    zh_HK: '',
    en_US: ''
  },
  businessSubject: '', // 新增业务主体初始值
  poolId: '', // 修改字段名
  scopeType: DEFAULT_SCOPE_TYPE,
  businessGroupIds: []
})

const rules = {
  benefitName: [{ required: true, message: '请输入体系名称', trigger: 'blur' }],
  benefitDisplayName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入体系显示名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  poolId: [
    {
      required: false, // 默认不强制验证
      validator: (rule: any, value: any, callback: any) => {
        if (!useSamePlan.value && (!value || value === '')) {
          callback(new Error('请选择业务适用范围'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
}

// 打开弹窗
const open = async () => {
  // 重置表单数据
  Object.assign(formData, {
    benefitName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDisplayName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    businessSubject: '', // 重置业务主体
    poolId: '', // 修改字段名
    scopeType: DEFAULT_SCOPE_TYPE,
    businessGroupIds: []
  })

  // 重置业务主体相关
  businessSubjectType.value = '2'
  businessSubjectOptions.value = []

  selectedGroupsInfo.value = []
  selectedBusinessScopeName.value = ''
  useSamePlan.value = true // 默认选中第一个 tab：同忠诚度计划

  // 加载默认类型的数据
  await loadSubjectOptions('dataModel')

  emit('update:modelValue', true)
}

// 快捷选项
const setDisplayName = (value: string) => {
  formData.benefitDisplayName.zh_CN = value
  formData.benefitDisplayName.zh_HK = value
  formData.benefitDisplayName.en_US = value
}

// 适用范围选择变化后触发校验（custom 组件不会自动接入 el-form 的 change 触发）
const handleScopeChange = () => {
  if (formRef.value) {
    formRef.value.validateField('poolId')
  }
}

// 提交表单（带防抖）
const handleSubmit = async () => {
  // 防抖处理：防止重复提交
  if (isSubmitting.value) return
  isSubmitting.value = true
  
  try {
    const valid = await formRef.value?.validate()
    if (!valid) return

    loading.value = true

    // 计划为「统一设置」时强制走「同忠诚度计划」分支（范围区已隐藏，不携带自定义范围参数）
    const finalUseSamePlan = props.scopeUnifiedPlan ? true : useSamePlan.value

    // 构建请求参数
    const submitData = {
      progId: route.query.progId,
      benefitDisplayName: formData.benefitDisplayName,
      benefitName: formData.benefitName,
      benefitDesc: formData.benefitDesc,
      poolSource: finalUseSamePlan ? '1' : '2',
      poolId: finalUseSamePlan ? '' : formData.poolId,
      scopeType: finalUseSamePlan ? undefined : formData.scopeType || DEFAULT_SCOPE_TYPE
    }
    const res = await createBenefit(submitData)

    if (res.bizCode === 1) {
      ElMessage.success('新增成功')
      handleClose()
      emit('confirm')
    } else {
      ElMessage.error(res.msg)
    }
  } catch (error) {
    // 只有当错误是有效的字符串且不是用户取消时才显示
    if (typeof error === 'string' && error !== 'cancel') {
      ElMessage.error(error)
    } else if (error?.message && error !== 'cancel') {
      ElMessage.error(error.message)
    }
  } finally {
    loading.value = false
    isSubmitting.value = false
  }
}

// 关闭弹窗
const handleClose = () => {
  emit('update:modelValue', false)
  formRef.value?.resetFields()

  // 重置表单数据
  Object.assign(formData, {
    benefitName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDisplayName: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    benefitDesc: {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    },
    businessSubject: '', // 重置业务主体
    poolId: '', // 修改字段名
    scopeType: DEFAULT_SCOPE_TYPE
  })

  // 重置业务主体相关
  businessSubjectType.value = '2'
  businessSubjectOptions.value = []

  selectedGroupsInfo.value = []
  selectedBusinessScopeName.value = ''
  useSamePlan.value = true // 默认选中第一个 tab：同忠诚度计划
  showAddGroupDialog.value = false
}

// 暴露方法
defineExpose({
  open
})
</script>

<style scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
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

.business-subject-container {
  width: 100%;
}

.tip-text {
  font-size: 12px;
  color: #909399;
  margin-bottom: 8px;
}

.subject-type-buttons {
  margin-bottom: 8px;
  display: flex;
  gap: 8px;
}

.warning-text {
  font-size: 12px;
  color: #e6a23c;
  margin-top: 8px;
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

.wd-320 {
  width: 320px;
}
</style>

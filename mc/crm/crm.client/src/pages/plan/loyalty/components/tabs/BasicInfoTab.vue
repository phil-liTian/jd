<template>
  <el-form ref="basicInfoFormRef" :model="formData" :rules="formRules" label-width="120px" class="level-basic-form">
    <el-form-item label="体系ID" prop="id">
      <span>{{ formData.benefitNo }}</span>
    </el-form-item>

    <el-form-item label="体系名称" prop="benefitName">
      <el-input-i18n v-model="formData.benefitName" placeholder="请输入体系名称" :disabled="isViewMode" />
    </el-form-item>

    <el-form-item label="体系显示名称" prop="benefitDisplayName">
      <el-input-i18n v-model="formData.benefitDisplayName" placeholder="请输入体系显示名称" :disabled="isViewMode" />
    </el-form-item>

    <el-form-item label="体系描述" prop="benefitDesc">
      <el-input-i18n v-model="formData.benefitDesc" type="textarea" :rows="4" placeholder="请输入体系描述" :disabled="isViewMode" />
    </el-form-item>

    <!-- 计划为「统一设置」时整块隐藏：子体系一律跟随计划范围，不展示也不提交自定义范围 -->
    <el-form-item v-if="!planScopeUnified" label="业务适用范围" prop="poolSource">
      <div class="business-scope-container">
        <div class="toggle-buttons">
          <el-button :type="Number(formData.poolSource) === 1 ? 'primary' : 'default'" size="small" :disabled="isViewMode || hadVersion" @click="handlePoolSourceChange(1)"> 同忠诚度计划 </el-button>
          <el-button :type="Number(formData.poolSource) === 2 ? 'primary' : 'default'" size="small" :disabled="isViewMode || hadVersion" @click="handlePoolSourceChange(2)"> 自定义 </el-button>
        </div>

        <div v-if="Number(formData.poolSource) === 2" style="margin-top: 8px">
          <ScopeSelector
            v-model:scope-type="formData.scopeType"
            v-model:scope-id="formData.poolId"
            v-model:scope-name="selectedBusinessScopeName"
            :disabled="isViewMode || hadVersion"
            @change="handleScopeChange"
          />
        </div>
      </div>
    </el-form-item>

    <el-form-item v-if="!isViewMode">
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import { getModelList, updateBenefit } from '@/api/loyalty'
import { getSelectDataCustActions } from '@/api/customer'
import { DEFAULT_SCOPE_TYPE } from '@/utils/scope'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface BusinessScopeOption {
  label: string
  value: string
}

interface ModelItem {
  id: string
  tableName: I18nValue
  tableCode: string
}

interface CustomerPlanItem {
  progId: string
  progName: I18nValue
  progCode: string
}

interface FormData {
  benefitName: I18nValue
  benefitDisplayName: I18nValue
  benefitDesc: I18nValue
  benefitNo: string
  businessSubject: string
  poolId: string
  poolName?: I18nValue
  poolSource?: number | string // 业务适用范围：1=同忠诚度计划 2=自定义
  scopeType?: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，空值按项目组兜底
  bizSubjectSource?: number
  bizStatus?: number
  id?: string  // 权益方案配置ID
  progId?: string  // 忠诚度计划ID
}

const props = withDefaults(defineProps<{
  formData: FormData
  isViewMode: boolean
  hadVersion?: boolean
  /** 所属计划是否开启「业务适用范围统一设置」：开启时不展示范围配置区，保存按同计划提交 */
  planScopeUnified?: boolean
  businessScopeOptions: BusinessScopeOption[]
  businessSubjectType: string
  businessSubjectOptions: any[]
  subjectLoading: boolean
  originalData: (ModelItem | CustomerPlanItem)[]
}>(), {
  planScopeUnified: false
})

const route = useRoute()

const emit = defineEmits<{
  (e: 'save', data: FormData): void
  (e: 'cancel'): void
}>()

const basicInfoFormRef = ref<any>(null)

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

// 表单规则
const formRules = {
  benefitName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入权益体系名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  benefitDisplayName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value.zh_CN) {
          callback(new Error('请输入权益体系显示名称'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  bizSubjectSource: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!props.formData.businessSubject) {
          callback(new Error('请选择业务主体'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ],
  poolSource: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        // 自定义（2）时必须选择业务池；同忠诚度计划（1）无需选择
        if (Number(value) === 2 && !props.formData.poolId) {
          callback(new Error('请选择业务适用范围'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
}

const handleSave = async () => {
  try {
    await basicInfoFormRef.value.validate()
    // 计划为「统一设置」时，保存强制按「同忠诚度计划」分支（不携带自定义范围参数，后端按计划范围执行）
    const finalPoolSource = props.planScopeUnified ? 1 : Number(props.formData.poolSource)
    const params = {
      ...props.formData,
      id: props.formData.id,
      progId: route.query.progId,
      poolSource: finalPoolSource,
      poolId: finalPoolSource === 2 ? props.formData.poolId : '',
      // 自定义（2）时带上范围类型；同忠诚度计划（1）不传让后端执行计划范围
      scopeType: finalPoolSource === 2 ? props.formData.scopeType || DEFAULT_SCOPE_TYPE : undefined
    }
    const response = await updateBenefit(params)

    if (response.bizCode == 1) {
      // 显示成功消息
      ElMessage.success('权益体系更新成功')
      // 保存成功后通知父组件刷新列表并同步表单数据
      emit('save', props.formData)
    }
  } catch (error) {
    console.error('表单验证失败或保存错误:', error)
  }
}

const handleCancel = () => {
  emit('cancel')
}

// 切换业务适用范围类型（同忠诚度计划 / 自定义）
// 仅针对未发布过的草稿（!hadVersion）且非查看模式允许修改类型
const handlePoolSourceChange = (source: number) => {
  // 已发布过或查看模式不允许修改类型
  if (props.hadVersion || props.isViewMode) return

  // 类型未变化时无需处理
  if (Number(props.formData.poolSource) === source) return

  props.formData.poolSource = source

  if (source === 1) {
    // 切换为"同忠诚度计划"：清空自定义选择的适用范围
    props.formData.poolId = ''
    props.formData.poolName = undefined
    props.formData.scopeType = DEFAULT_SCOPE_TYPE
    selectedBusinessScopeName.value = ''
  }

  // 触发表单验证，清除可能存在的报错红框
  if (basicInfoFormRef.value) {
    basicInfoFormRef.value.validateField('poolSource')
  }
}

// 适用范围选择变化：同步多语言名称（与旧版选择器回显口径一致）并触发校验
const handleScopeChange = ({ scopeName }: { scopeType: string; scopeId: string; scopeName: string }) => {
  props.formData.poolName = scopeName ? { zh_CN: scopeName, zh_HK: scopeName, en_US: scopeName } : undefined

  // 触发表单验证，清除可能存在的报错红框
  if (basicInfoFormRef.value) {
    basicInfoFormRef.value.validateField('poolSource')
  }
}

// 监听formData中的poolName和poolId变化，更新显示的业务适用范围名称
watch(
  () => [props.formData.poolId, props.formData.poolName],
  () => {
    // 如果接口返回了poolName，优先使用接口返回的名称（取当前语言的值）
    if (props.formData.poolName) {
      selectedBusinessScopeName.value = props.formData.poolName[getLocalesKey()] || Object.values(props.formData.poolName)[0] || ''
    }
    // 否则从businessScopeOptions中查找对应的名称
    else if (props.formData.poolId && props.businessScopeOptions) {
      const selectedOption = props.businessScopeOptions.find((opt: BusinessScopeOption) => opt.value === String(props.formData.poolId))
      if (selectedOption) {
        selectedBusinessScopeName.value = selectedOption.label
      }
    }
  },
  { immediate: true }
)

// 暴露表单验证方法
defineExpose({
  validate: () => basicInfoFormRef.value?.validate()
})
</script>

<style scoped>
.level-basic-form {
  padding: 20px 0;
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

.business-scope-container {
  margin-top: 5px;
}

.toggle-buttons {
  display: flex;
  gap: 8px;
}

.wd-400 {
  width: 400px;
}

.wd-320 {
  width: 320px;
}
</style>

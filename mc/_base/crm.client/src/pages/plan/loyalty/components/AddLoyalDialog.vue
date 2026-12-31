<template>
  <el-dialog v-model="dialogVisible" title="新建忠诚度计划" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="140px">
      <el-form-item label="计划名称" prop="progName">
        <el-input-i18n v-model="formData.progName" placeholder="请输入计划名称" :maxlength="50" show-word-limit />
      </el-form-item>

      <el-form-item label="计划描述" prop="progDesc">
        <el-input-i18n v-model="formData.progDesc" type="textarea" placeholder="请输入计划描述" :rows="4" class="wd-500" :maxlength="500" show-word-limit />
      </el-form-item>

      <el-form-item label="业务主体" prop="businessSubject">
        <div class="business-subject-container">
          <div class="tip-text">选择一个数据模型或客户方案，作为这个忠诚度计划的业务主体</div>

          <!-- Tab 选择 -->
          <div class="subject-type-buttons">
            <el-button :type="businessSubjectType === '2' ? 'primary' : 'default'" :plain="businessSubjectType !== '2'" size="small" @click="handleSubjectTypeChange('2' as const)"> 数据模型 </el-button>
            <el-button :type="businessSubjectType === '1' ? 'primary' : 'default'" :plain="businessSubjectType !== '1'" size="small" @click="handleSubjectTypeChange('1' as const)"> 客户方案 </el-button>
          </div>

          <!-- 模糊搜索下拉框 -->
          <div class="select-with-id">
            <el-select v-model="formData.businessSubject" :placeholder="businessSubjectType === '1' ? '请选择客户方案' : '请选择数据模型'" filterable remote :remote-method="remoteMethod" :loading="subjectLoading" class="wd-400">
              <el-option v-for="item in businessSubjectOptions" :key="item.value" :label="item.label" :value="item.value">
                <div class="busibar">
                  <span>{{ item.label }}</span>
                  <span class="rightcon">{{ item.code }}</span>
                </div>
              </el-option>
            </el-select>
            <div v-if="formData.businessSubject" class="selected-id-display-inline">
              <span v-if="businessSubjectType === '2'">数据模型ID: {{ getSelectedItemById(formData.businessSubject)?.id }}</span>
              <span v-else-if="businessSubjectType === '1'">客户方案ID: {{ getSelectedItemById(formData.businessSubject)?.progCode }}</span>
            </div>
          </div>

          <!-- 提示文案 -->
          <div class="warning-text">选择后不能修改，请仔细确认后再保存</div>
        </div>
      </el-form-item>

      <el-form-item v-if="businessSubjectType === '1'" label="业务适用范围" prop="poolScopeOption">
        <div class="business-scope-container">
          <el-radio-group v-model="formData.poolScopeOption" @change="handlePoolScopeOptionChange">
            <el-radio value="1">同客户方案</el-radio>
            <el-radio value="2">自定义选择</el-radio>
          </el-radio-group>
          <div class="tip-text-subset">
            业务主体为客户方案时，忠诚度计划的项目适用范围必须与客户方案相同，或为客户方案的子集。
          </div>
        </div>
      </el-form-item>

      <el-form-item v-if="formData.poolScopeOption === '2' || businessSubjectType === '2'" label="业务适用范围" prop="poolId">
        <div class="business-scope-container">
          <ScopeSelector
            v-model:scope-type="formData.scopeType"
            v-model:scope-id="formData.poolId"
            v-model:scope-name="selectedBusinessScopeName"
            @change="handleScopeChange"
          />
        </div>
      </el-form-item>

      <el-form-item label="统一设置" prop="scopeUnified">
        <div class="business-scope-container unified-row">
          <el-switch v-model="scopeUnifiedChecked" />
          <span class="unified-tip">业务适用范围统一设置：开启后，本计划下所有子体系（层级体系、数值账户体系、权益体系）的业务适用范围一律跟随本计划，子体系不可再单独配置。</span>
        </div>
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">创建计划</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, nextTick } from 'vue'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { getModelList, LoyaltyProgramCreate } from '@/api/loyalty'
import { getSelectDataCustActions } from '@/api/customer'
import { DEFAULT_SCOPE_TYPE, SCOPE_UNIFIED, SCOPE_INDEPENDENT } from '@/utils/scope'
import { useRouter } from 'vue-router'

const router = useRouter()

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface FormData {
  progName: I18nValue
  progDesc: I18nValue
  businessSubject: string // 新增业务主体字段
  poolScopeOption: string // 业务适用范围选项：1-保持相同，2-自定义选择
  poolId: string // 仅在poolScopeOption=2时必填
  scopeType: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，默认项目组
  scopeUnified: string // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（默认）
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
  progName: I18nValue
  progId: string
  progCode: string
}

interface Props {
  modelValue?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false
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
const showAddGroupDialog = ref(false)

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

// 「业务适用范围统一设置」开关（el-switch 用布尔双向绑定，提交时映射为契约字符串）
const scopeUnifiedChecked = computed({
  get: () => formData.scopeUnified === 'UNIFIED',
  set: (value: boolean) => {
    formData.scopeUnified = value ? SCOPE_UNIFIED : SCOPE_INDEPENDENT
  }
})

// 业务主体相关数据
const businessSubjectType = ref<'1' | '2'>('2') // '2'对应数据模型，'1'对应客户方案
const businessSubjectOptions = ref<BusinessSubjectOption[]>([])
const subjectLoading = ref(false)
const originalData = ref<(ModelItem | CustomerPlanItem)[]>([])

// 业务项目组相关数据
const selectedGroupsInfo = ref<BusinessGroup[]>([])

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
  businessSubject: '', // 新增业务主体初始值
  poolScopeOption: '1', // 默认保持相同
  poolId: '', // 修改字段名
  scopeType: DEFAULT_SCOPE_TYPE,
  scopeUnified: SCOPE_INDEPENDENT, // 默认子体系各自设置
  businessGroupIds: []
})

const rules = {
  progName: [{ required: true, message: '请输入方案名称', trigger: 'blur' }],
  businessSubject: [{ required: true, message: '请选择业务主体', trigger: 'change' }], // 新增业务主体验证规则
  poolScopeOption: [{ required: true, message: '请选择业务适用范围', trigger: 'change' }],
  poolId: [
    {
      required: true,
      message: '请选择业务适用范围',
      trigger: 'change',
      validator: (rule: any, value: string[], callback: Function) => {
        // 数据模型时固定为自定义选择，poolId必填
        // 客户方案选择"自定义选择"时，poolId必填
        if ((formData.poolScopeOption === '2' || businessSubjectType.value === '2') && !value) {
          callback(new Error('请选择业务适用范围'))
        } else {
          callback()
        }
      }
    }
  ],
  businessGroupIds: [
    {
      required: true,
      message: '请选择业务项目组',
      trigger: 'change',
      validator: (rule: any, value: string[], callback: Function) => {
        if (formData.poolId === 'specific' && (!value || value.length === 0)) {
          callback(new Error('请选择业务项目组'))
        } else {
          callback()
        }
      }
    }
  ]
}

// 处理业务适用范围选项变化
const handlePoolScopeOptionChange = () => {
  // 当选择"保持相同"时，清空poolId
  if (formData.poolScopeOption === '1') {
    formData.poolId = ''
    formData.scopeType = DEFAULT_SCOPE_TYPE
    selectedBusinessScopeName.value = ''
  }
  // 触发表单验证
  if (formRef.value) {
    formRef.value.validateField('poolId')
  }
}

// 切换业务主体类型时加载数据
const handleSubjectTypeChange = (type: string) => {
  // 确保类型是 '1' 或 '2'
  const validatedType = type === '1' ? '1' : '2'
  businessSubjectType.value = validatedType as '1' | '2'
  // 重置业务主体选择
  formData.businessSubject = ''
  // 数据模型类型时，业务适用范围固定为"自定义选择"
  if (validatedType === '2') {
    formData.poolScopeOption = '2'
  } else {
    formData.poolScopeOption = '1'
  }
  // 加载对应类型的数据
  const subjectType = validatedType === '2' ? 'dataModel' : 'customerPlan'
  loadSubjectOptions(subjectType)
}

// 加载业务主体选项
const loadSubjectOptions = async (type: 'dataModel' | 'customerPlan') => {
  subjectLoading.value = true
  try {
    let data: any[] = []
    if (type === 'dataModel') {
      // 调用getModelList接口
      const response = await getModelList({})
      data = response.data || []
      originalData.value = [...data]
      // 转换为下拉选项格式
      businessSubjectOptions.value = data.map((item: ModelItem) => ({
        value: item.id,
        label: item.tableName[getLocalesKey()],
        code: item.tableCode
      }))
    } else {
      const response = await getSelectDataCustActions({})
      data = response.data || []
      originalData.value = [...data]
      // 转换为下拉选项格式
      businessSubjectOptions.value = data.map((item: CustomerPlanItem) => ({
        value: item.progId,
        label: item.progName[getLocalesKey()],
        code: item.progCode
      }))
    }
  } catch (error) {
    ElMessage.error(`获取${type === 'dataModel' ? '数据模型' : '客户方案'}列表失败`)
    businessSubjectOptions.value = []
    originalData.value = []
  } finally {
    subjectLoading.value = false
  }
}

// 根据ID获取选中项的完整信息
const getSelectedItemById = (id: string) => {
  return originalData.value.find((item) => {
    if (businessSubjectType.value === '2') {
      return (item as ModelItem).id === id
    } else {
      return (item as CustomerPlanItem).progId === id
    }
  })
}

// 模糊搜索方法
const remoteMethod = (query: string) => {
  if (query) {
    subjectLoading.value = true
    // 模拟异步请求，实际应用中这里应该调用API
    setTimeout(() => {
      const filteredOptions = businessSubjectOptions.value.filter((item) => item.label.toLowerCase().includes(query.toLowerCase()))
      subjectLoading.value = false
    }, 200)
  } else {
    // 重新加载所有选项 - 修正这里
    const subjectType = businessSubjectType.value === '2' ? 'dataModel' : 'customerPlan'
    loadSubjectOptions(subjectType)
  }
}

// 处理业务适用范围变化
const handleBusinessScopeChange = (value: string) => {
  if (value !== 'specific') {
    formData.businessGroupIds = []
    selectedGroupsInfo.value = []
  }
}

// 处理业务适用范围清空
const handleBusinessScopeClear = () => {
  formData.businessGroupIds = []
  selectedGroupsInfo.value = []
}

// 适用范围选择变化后触发校验（custom 组件不会自动接入 el-form 的 change 触发）
const handleScopeChange = () => {
  if (formRef.value) {
    formRef.value.validateField('poolId')
  }
}

// 打开弹窗
const open = async () => {
  // 重置表单数据
  Object.assign(formData, {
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
    businessSubject: '', // 重置业务主体
    poolScopeOption: '1', // 默认保持相同
    poolId: '', // 修改字段名
    scopeType: DEFAULT_SCOPE_TYPE,
    scopeUnified: SCOPE_INDEPENDENT,
    businessGroupIds: []
  })

  // 重置业务主体相关
  businessSubjectType.value = '2'
  businessSubjectOptions.value = []

  selectedGroupsInfo.value = []
  selectedBusinessScopeName.value = ''

  // 加载默认类型的数据
  await loadSubjectOptions('dataModel')

  emit('update:modelValue', true)
}

// 提交表单 - 首次点击显示二次确认
const handleSubmit = async () => {
  try {
    // 验证表单，使用回调方式处理验证结果
    const isValid = await new Promise((resolve, reject) => {
      formRef.value?.validate((valid: boolean) => {
        if (valid) {
          resolve(true)
        } else {
          resolve(false)
        }
      })
    })

    if (!isValid) {
      return // 验证失败，直接返回
    }

    // 获取计划名称
    const planName = formData.progName?.zh_CN || formData.progName?.zh_HK || formData.progName?.en_US || '未命名'

    // 二次确认弹框
    await ElMessageBox.confirm(`确认创建忠诚度计划"${planName}"吗？计划状态为草稿。`, '确认创建计划', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    // 用户确认后执行创建
    await doCreateProgram()
  } catch (error) {
    // 用户取消操作
    if (error !== 'cancel') {
      ElMessage.error(typeof error === 'string' ? error : error?.message || '')
    }
  }
}

// 执行创建计划
const doCreateProgram = async () => {
  try {
    loading.value = true

    // 获取选中的业务主体完整信息
    const selectedItem = getSelectedItemById(formData.businessSubject)

    // 构建请求参数
    // 数据模型时固定为自定义选择(poolScopeOption=2)，客户方案时使用用户选择的值
    const finalPoolScopeOption = businessSubjectType.value === '2' ? '2' : formData.poolScopeOption
    const submitData = {
      progName: formData.progName,
      progDesc: formData.progDesc,
      refId: selectedItem?.id || selectedItem?.progId,
      refPoolSource: businessSubjectType.value, // 使用数字值表示类型
      poolScopeOption: finalPoolScopeOption,
      poolId: finalPoolScopeOption === '2' ? formData.poolId : '',
      scopeType: finalPoolScopeOption === '2' ? formData.scopeType || DEFAULT_SCOPE_TYPE : undefined,
      // 业务适用范围统一设置：UNIFIED=统一设置 / INDEPENDENT=子体系各自设置（默认）
      scopeUnified: formData.scopeUnified === 'UNIFIED' ? SCOPE_UNIFIED : SCOPE_INDEPENDENT
    }
    const res = await LoyaltyProgramCreate(submitData)

    if (res.bizCode === 1) {
      ElMessage.success('计划创建成功')

      // 短暂延迟后跳转到方案编辑页
      setTimeout(() => {
        const progId = res.data.id
        if (progId) {
          router.push({
            path: '/plan/loyalty/edit',
            query: {
              progId: progId,
              mode: 'edit'
            }
          })
        }
        handleClose()
        emit('success')
      }, 500)
    } else {
      ElMessage.error(res.msg)
    }
  } catch (error: any) {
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

// 关闭弹窗
const handleClose = () => {
  emit('update:modelValue', false)
  formRef.value?.resetFields()

  // 重置表单数据
  Object.assign(formData, {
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
    businessSubject: '', // 重置业务主体
    poolScopeOption: '1', // 默认保持相同
    poolId: '', // 修改字段名
    scopeType: DEFAULT_SCOPE_TYPE,
    scopeUnified: SCOPE_INDEPENDENT
  })

  // 重置业务主体相关
  businessSubjectType.value = '2'
  businessSubjectOptions.value = []

  selectedGroupsInfo.value = []
  selectedBusinessScopeName.value = ''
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

.scope-fixed-text {
  color: #606266;
  font-size: 14px;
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

.tip-text-subset {
  font-size: 12px;
  color: #e6a23c;
  margin-top: 8px;
  line-height: 1.5;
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
</style>

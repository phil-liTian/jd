<template>
  <el-dialog v-model="dialogVisible" title="新建数值账户" width="800px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="140px">
      <el-form-item label="账户名称" prop="accountName">
        <el-input-i18n v-model="formData.accountName" placeholder="请输入层级体系名称" :maxlength="50" show-word-limit />
      </el-form-item>

      <el-form-item label="账户类型" prop="accountUnit">
        <div class="display-name-container">
          <el-input-i18n v-model="formData.accountUnit" placeholder="请输入账户数值单位名称" :maxlength="15" show-word-limit />
          <div class="account-type-buttons">
            <el-button @click="setAccountType('积分')" type="success" plain size="small"> 积分 </el-button>
            <el-button @click="setAccountType('成长值')" type="success" plain size="small"> 成长值 </el-button>
          </div>
        </div>
      </el-form-item>

      <el-form-item label="账户描述" prop="accountDesc">
        <el-input-i18n v-model="formData.accountDesc" type="textarea" :rows="4" placeholder="请输入账户描述" :maxlength="500" show-word-limit />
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
          />
        </div>
      </el-form-item>

      <!-- 更多设置配置 -->
      <div class="more-settings">
        <h4>更多设置</h4>

        <el-form-item label="数值精度" prop="digitsPrecision">
          <el-select v-model="formData.digitsPrecision" placeholder="请选择数值精度" class="wd-320">
            <el-option v-for="item in precisionOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>

        <el-form-item label="舍入方法" prop="roundingType">
          <el-select v-model="formData.roundingType" placeholder="请选择舍入方法" class="wd-320">
            <el-option v-for="item in roundingMethodOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>

        <el-form-item label="扣除优先级" required>
          <div class="deduction-priority-list">
            <div v-for="(item, index) in formData.valueDeductionRules" :key="index" class="priority-item" :class="{ 'first-item': index === 0 }">
              <span class="priority-label">{{ item.priorityLabel }}</span>
              <el-select v-model="item.field" placeholder="请选择字段" class="field-select" :disabled="item.isFixed" @change="(val) => handleFieldChange(val, index)">
                <el-option v-for="option in getAvailableFieldOptions(index)" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
              <el-select v-model="item.order" placeholder="请选择顺序" class="order-select" :disabled="item.isFixed">
                <el-option v-for="option in getOrderOptions(item.field)" :key="option.value" :label="option.label" :value="option.value" />
              </el-select>
              <!-- 第一条添加"的积分"文本 -->
              <span v-if="index === 0" class="integral-text">的积分</span>
              <el-button v-if="index > 0" type="danger" link @click="removeDeductionPriority(index)" class="delete-btn">
                <el-icon><Delete /></el-icon>
              </el-button>
            </div>
            <el-button type="primary" link @click="addDeductionPriority" class="add-priority-btn"> + 添加条件 </el-button>
          </div>
        </el-form-item>

        <el-form-item label="是否支持负值" prop="allowNegative">
          <el-select v-model="formData.allowNegative" placeholder="请选择是否支持负值" class="wd-320">
            <el-option label="是" value="1" />
            <el-option label="否" value="0" />
          </el-select>
        </el-form-item>
      </div>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">创建数值账户</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import ElInputI18n from '@/components/ElInputI18n.vue'
import ScopeSelector from '@/components/ScopeSelector.vue'
import { ElMessage } from 'element-plus'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import { createVASetting } from '@/api/loyalty'
import { DEFAULT_SCOPE_TYPE } from '@/utils/scope'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

interface DeductionPriorityItem {
  priorityLabel: string
  field: string
  order: string
  isFixed?: boolean
  ruleType?: string
  rulePriority?: string
  rank?: number
}

interface FormData {
  accountName: I18nValue
  accountUnit: I18nValue
  accountDesc: I18nValue
  businessScope: string
  digitsPrecision: string
  roundingType: string
  valueDeductionRules: DeductionPriorityItem[]
  allowNegative: string
  poolSource: string
  poolId?: string
  scopeType?: string // 范围类型：GROUP/PROJECT_GROUP/BUSINESS_POOL/PROJECT，默认项目组
}

interface Props {
  modelValue: boolean
  formData: FormData
  /** 所属计划是否开启「业务适用范围统一设置」：开启时不展示范围配置区，创建按同计划提交 */
  scopeUnifiedPlan?: boolean
}

interface Emits {
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm', value: FormData): void
  (e: 'cancel'): void
}

const route = useRoute()
const router = useRouter()

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  scopeUnifiedPlan: false
})

const emit = defineEmits<Emits>()
const useSamePlan = ref(true) // 默认使用同忠诚度计划

// 业务适用范围回显名称
const selectedBusinessScopeName = ref('')

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value) => emit('update:modelValue', value)
})

const loading = ref(false)
const formRef = ref()
const isSubmitting = ref(false) // 提交防抖标志

// 数值精度选项
const precisionOptions = [
  { label: '小数点后0位小数', value: '0' },
  { label: '小数点后1位小数', value: '1' },
  { label: '小数点后2位小数', value: '2' },
  { label: '小数点后3位小数', value: '3' }
]

// 舍入方法选项
const roundingMethodOptions = [
  { label: '四舍五入', value: '1' },
  { label: '向0取整', value: '2' },
  { label: '背0取整', value: '3' },
  { label: '向正无穷取整', value: '4' },
  { label: '向负无穷取整', value: '5' },
  { label: '银行家舍入法', value: '6' }
]

// 扣除字段选项
const deductionFieldOptions = [
  { label: '过期时间', value: 'expireTime' },
  { label: '发放时间', value: 'issueTime' }
]

const mapDeductionFields = () => {
  props.formData.valueDeductionRules.forEach((item, index) => {
    // 将field映射为ruleType (过期时间: 1, 发放时间: 2)
    if (item.field === 'expireTime') {
      item.ruleType = '1'  // 过期时间对应1
    } else if (item.field === 'issueTime') {
      item.ruleType = '2'  // 发放时间对应2
    }
    
    // 将order映射为rulePriority (更早: 1, 更晚: 2)
    if (item.order === 'earlier') {
      item.rulePriority = '1'  // 更早对应1
    } else if (item.order === 'later') {
      item.rulePriority = '2'  // 更晚对应2
    }
    
    // 设置rank为索引+1
    item.rank = index + 1
  })
}

// 排序选项根据字段变化
const getOrderOptions = (field: string) => {
  if (field === 'expireTime') {
    return [
      { label: '更早', value: 'earlier' },
      { label: '更晚', value: 'later' }
    ]
  } else if (field === 'issueTime') {
    return [
      { label: '更早', value: 'earlier' },
      { label: '更晚', value: 'later' }
    ]
  }
  return []
}

// 表单验证规则
const rules = {
  accountName: [
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value[getLocalesKey()]) {
          callback(new Error('请输入账户名称'))
        } else if (value[getLocalesKey()].length > 50) {
          callback(new Error('账户名称最多不能超过50个字符'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  accountUnit: [  // 修正为 accountUnit
    {
      required: true,
      validator: (rule: any, value: any, callback: any) => {
        if (!value || !value[getLocalesKey()]) {
          callback(new Error('请输入账户类型'))
        } else if (value[getLocalesKey()].length > 15) {
          callback(new Error('账户类型名称最多不能超过15个字符'))
        } else {
          callback()
        }
      },
      trigger: 'blur'
    }
  ],
  accountDesc: [
    {
      validator: (rule: any, value: any, callback: any) => {
        if (value && value[getLocalesKey()] && value[getLocalesKey()].length > 500) {
          callback(new Error('账户描述最多不能超过500个字符'))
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
  ],
  allowNegative: [{ required: true, message: '请选择是否支持负值', trigger: 'change' }], // 添加这一行
  digitsPrecision: [{ required: true, message: '请选择数值精度', trigger: 'change' }],
  roundingType: [{ required: true, message: '请选择舍入方法', trigger: 'change' }]
}

// 获取可用的字段选项（排除当前已选择的字段）
const getAvailableFieldOptions = (currentIndex: number) => {
  const usedFields = props.formData.valueDeductionRules
    .filter((_, index) => index !== currentIndex)
    .map(rule => rule.field)
  return deductionFieldOptions.filter(option => !usedFields.includes(option.value))
}

// 处理字段变更
const handleFieldChange = (field: string, index: number) => {
  const rule = props.formData.valueDeductionRules[index]
  rule.field = field
  rule.order = field === 'expireTime' ? 'earlier' : 'later'
}

// 获取规则类型（根据字段）
const getRuleTypeByField = (field: string) => {
  const typeMap: Record<string, string> = {
    expireTime: '1', // 过期时间对应规则类型1
    issueTime: '2' // 发放时间对应规则类型2
  }
  return typeMap[field] || '1'
}

// 添加扣除优先级项
const addDeductionPriority = () => {
  const nextIndex = props.formData.valueDeductionRules.length
  const priorityLabels = ['优先扣除', '其次扣除', '再次扣除', '然后扣除', '最后扣除']
  
  // 检查是否所有字段都已被使用
  const usedFields = props.formData.valueDeductionRules.map(rule => rule.field)
  const availableFields = deductionFieldOptions.filter(option => !usedFields.includes(option.value))
  
  if (availableFields.length === 0) {
    ElMessage.warning('所有字段都已被选择，无法添加更多条件')
    return
  }
  
  // 默认选择第一个可用字段
  const defaultField = availableFields[0].value
  const defaultOrder = defaultField === 'expireTime' ? 'earlier' : 'later'
  
  const newItem: DeductionPriorityItem = {
    priorityLabel: priorityLabels[nextIndex] || `第${nextIndex + 1}优先`,
    field: defaultField,
    order: defaultOrder,
    ruleType: getRuleTypeByField(defaultField),
    rulePriority: String(nextIndex + 1),
    rank: nextIndex + 1
  }
  props.formData.valueDeductionRules.push(newItem)
}

// 设置账户类型
const setAccountType = (type: string) => {
  // 更新当前语言环境的值
  const currentLocale = getLocalesKey()
  if (!props.formData.accountUnit) {
    props.formData.accountUnit = {
      zh_CN: '',
      zh_HK: '',
      en_US: ''
    }
  }
  // 为当前语言环境设置值
  props.formData.accountUnit[currentLocale] = type

  if (formRef.value) {
    formRef.value.validateField('accountUnit')
  }
}

// 删除扣除优先级项
const removeDeductionPriority = (index: number) => {
  if (props.formData.valueDeductionRules.length > 1) {
    props.formData.valueDeductionRules.splice(index, 1)
  } else {
    ElMessage.warning('至少需要一个扣除优先级')
  }
}

// 处理提交（带防抖）
const handleSubmit = async () => {
  // 防抖处理：防止重复提交
  if (isSubmitting.value) return
  isSubmitting.value = true
  
  // 先进行表单验证
  if (formRef.value) {
    try {
      await formRef.value.validate()
      
      // 计划为「统一设置」时强制走「同忠诚度计划」分支（范围区已隐藏，不携带自定义范围参数）
      const finalUseSamePlan = props.scopeUnifiedPlan ? true : useSamePlan.value

      // 创建提交数据的副本，只保留接口需要的字段
      const submitData = { ...props.formData, progId:route.query.progId}
      submitData.poolSource = finalUseSamePlan ? '1' : '2'
      submitData.poolId = finalUseSamePlan ? '' : props.formData.poolId
      // 范围类型：仅自定义分支显式传递，同忠诚度计划分支由后端按计划范围默认处理
      submitData.scopeType = finalUseSamePlan ? undefined : props.formData.scopeType || DEFAULT_SCOPE_TYPE

      // 重新映射扣除优先级规则，只保留接口需要的字段
      submitData.valueDeductionRules = props.formData.valueDeductionRules.map((item, index) => {
        // 将field映射为ruleType (过期时间: 1, 发放时间: 2)
        let ruleType = ''
        if (item.field === 'expireTime') {
          ruleType = '1'  // 过期时间对应1
        } else if (item.field === 'issueTime') {
          ruleType = '2'  // 发放时间对应2
        }
        
        // 将order映射为rulePriority (更早: 1, 更晚: 2)
        let rulePriority = ''
        if (item.order === 'earlier') {
          rulePriority = '1'  // 更早对应1
        } else if (item.order === 'later') {
          rulePriority = '2'  // 更晚对应2
        }
        
        return {
          ruleType,
          rulePriority,
          rank: index + 1
        }
      })
      
      // 表单验证通过后，调用API
      loading.value = true
      const response = await createVASetting(submitData)
      if (response.bizCode ==1) { // 根据实际API返回格式调整
        ElMessage.success('数值账户配置创建成功')
        dialogVisible.value = false // 关闭弹窗
        emit('confirm', response.data) // 触发confirm事件
      } else {
        ElMessage.error(response.message || '创建失败')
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
}

// 从接口数据映射回表单数据
const mapFromApiData = (apiData: any[]) => {
  if (!apiData) return []
  
  return apiData.map((item, index) => {
    let field = ''
    let order = ''
    
    // 将ruleType映射回field
    if (item.ruleType === '1') {
      field = 'expireTime'
    } else if (item.ruleType === '2') {
      field = 'issueTime'
    }
    
    // 将rulePriority映射回order
    if (item.rulePriority === '1') {
      order = 'earlier'
    } else if (item.rulePriority === '2') {
      order = 'later'
    }
    
    return {
      priorityLabel: index === 0 ? '首先' : '其次',
      field,
      order,
      isFixed: item.isFixed,
      ruleType: item.ruleType,
      rulePriority: item.rulePriority,
      rank: item.rank
    }
  })
}

// 处理关闭
const handleClose = () => {
  dialogVisible.value = false
  emit('cancel')
}

// 监听弹窗关闭，重置表单
watch(
  () => props.modelValue,
  (newVal) => {
    if (newVal) {
      // 弹窗打开时，业务适用范围默认选中第一个tab（同忠诚度计划）
      useSamePlan.value = true
    }
    if (!newVal && formRef.value) {
      formRef.value?.resetFields()
      // 重置业务适用范围回显数据
      selectedBusinessScopeName.value = ''
    }
  }
)
watch(
  () => props.formData,
  (newData) => {
    if (newData) {
      // 设置默认值
      if (!newData.allowNegative) {
        newData.allowNegative = '0'  // 默认为'否'
      }
      
      if (!newData.digitsPrecision) {
        newData.digitsPrecision = '0'  // 默认为0位小数
      }
      
      if (!newData.roundingType) {
        newData.roundingType = '1'  // 默认为四舍五入
      }
      
      if (!newData.valueDeductionRules || newData.valueDeductionRules.length === 0) {
        newData.valueDeductionRules = [{
          priorityLabel: '首先',
          field: 'expireTime',
          order: 'earlier'
        }]
      }
    }
  },
  { immediate: true, deep: true }
)

onMounted(()=>{
})
</script>

<style scoped>
.wd-320 {
  width: 320px;
}

.more-settings h4 {
  margin-bottom: 16px;
  color: #606266;
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 8px;
}

.deduction-priority-list {
  width: 100%;
}

.priority-item {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
  padding: 12px;
  background-color: #f8f9fa;
  border-radius: 4px;
}

.priority-item.first-item {
  background-color: #e8f4ff;
}

.priority-label {
  width: 120px;
  font-weight: 500;
}

.field-select,
.order-select {
  width: 120px;
}

.delete-btn {
  margin-left: 12px;
  padding: 0;
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.add-priority-btn {
  margin-top: 8px;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.display-name-container {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.display-name-container .el-input {
  margin-bottom: 8px;
}

.quick-options {
  display: flex;
  gap: 12px;
}

.quick-options .el-button {
  padding: 8px 16px;
}

.business-scope-container {
  margin-top: 5px;
}
</style>

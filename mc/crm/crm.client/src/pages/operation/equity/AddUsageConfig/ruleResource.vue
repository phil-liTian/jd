<template>
  <div class="rule-resource">
    <div class="header">
      <h3>规则计算设置</h3>
    </div>
    <div class="type-select">
      <span class="label">选择使用规则计算类型</span>
      <el-select v-model="ruleForm.discountActionType" class="type-dropdown" placeholder="请选择">
        <el-option v-for="item in discountActionTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
      </el-select>
    </div>
    <!-- 资格判断提示框 -->
    <el-card v-if="ruleForm.discountActionType === '1'" shadow="never" class="resource-card">
      <div class="card-title">资格判断</div>
      <div class="notice-subtitle">满足上方条件，当前对象拥有权益使用资格。</div>
    </el-card>
    <!-- 买单折扣设置 -->
    <el-card v-if="ruleForm.discountActionType === '2'" shadow="never" class="resource-card">
      <div class="card-title">买单折扣设置</div>
      <el-form ref="formRef" :model="ruleForm" :rules="rules" label-width="140px" class="resource-form">
        <el-form-item label="折扣比例" prop="discountRate">
          <el-input v-model="ruleForm.discountRate" type="number" placeholder="请输入折扣比例" style="width: 460px">
            <template #append>%</template>
          </el-input>
        </el-form-item>

        <el-form-item label="单笔最大优惠金额" prop="discountMaxAmount">
          <el-input v-model="ruleForm.discountMaxAmount" type="number" placeholder="请输入单笔最大优惠金额" style="width: 460px">
            <template #append>元</template>
          </el-input>
        </el-form-item>
      </el-form>
    </el-card>
    <!-- 积分(值账户)兑换规则 -->
    <el-card v-if="ruleForm.discountActionType === '3'" shadow="never" class="resource-card">
      <div class="card-title">兑换规则设置</div>
      <PointExchangeRule ref="pointExchangeRef" :prop-info="props.propInfo" :triggerId="triggerId" />
    </el-card>

    <!-- 积分(值账户)兑换值计算 -->
    <el-card v-if="ruleForm.discountActionType === '4'" shadow="never" class="resource-card">
      <div class="card-title">兑换规则设置</div>
      <div class="card-title2">所需兑换值设置</div>
      <PointExchangeValue ref="pointExchangeValueRef" :prop-info="props.propInfo" :triggerId="triggerId" />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
// @ts-ignore
import dateTime from '@/components/dateTime/index.vue'
import PointExchangeRule from './PointExchangeRule.vue'
import PointExchangeValue from './PointExchangeValue.vue'
import { DATA_TYPES } from '@/scripts/staticData'
import storGlobal from '@/stores'

const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

const props = defineProps<{
  propInfo?: {
    discountActionType?: string
    discountRate?: string
    discountMaxAmount?: string
    discountActionDsl?: object
    calcMode?: string
    calcExpression?: string
  }
  triggerId?: any
}>()

const formRef = ref<FormInstance>()
const pointExchangeRef = ref<any>(null)
const pointExchangeValueRef = ref<any>(null)

const activeTab = ref<'fixed' | 'formula'>('fixed')

const discountActionTypeOptions = [
  { label: '资格判断', value: '1' },
  { label: '买单折扣', value: '2' },
  { label: '积分(值账户)兑换规则', value: '3' },
  { label: '积分(值账户)兑换值计算', value: '4' }
]

const ruleForm = reactive({
  discountActionType: '1',
  discountRate: '',
  discountMaxAmount: '',
  discountActionDsl: {}
})

const rules: FormRules = {}

const calcExpression = ref('')
const fieldsdata = ref<any[]>([])
fieldsdata.value = subjectTriggerProperty?.propertyFields?.filter((x: any) => [3, 4, 5, 6, 11].includes(x.fieldType)) || []

// 监听propInfo变化，及时更新表单数据
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      const { discountActionType, calcMode, calcExpression: ce, shopDiscountDsl } = newPropInfo as any
      if (calcMode) {
        activeTab.value = calcMode === 'formula' ? 'formula' : 'fixed'
      }

      if (ce !== undefined && ce !== null) {
        calcExpression.value = String(ce)
      }

      if (discountActionType !== undefined && discountActionType !== null) {
        ruleForm.discountActionType = String(discountActionType)
      }

      // 解析discountActionDsl数据
      if (shopDiscountDsl) {
        try {
          let dslData: any
          // 支持字符串和对象两种格式
          if (typeof shopDiscountDsl === 'string') {
            dslData = JSON.parse(shopDiscountDsl)
          } else {
            dslData = shopDiscountDsl
          }
          if (dslData.discountRate !== undefined) {
            ruleForm.discountRate = String(dslData.discountRate)
          }
          if (dslData.discountMaxAmount !== undefined) {
            ruleForm.discountMaxAmount = String(dslData.discountMaxAmount)
          }
        } catch (e) {
          console.warn('解析discountActionDsl失败:', e)
        }
      }
    }
  },
  { deep: true, immediate: true }
)

const exportParam = async () => {
  // 买单折扣模式
  let rule = {}
  if (ruleForm.discountActionType === '2') {
    // 折扣比例必须 1-100，最大优惠金额不允许负数；0/负/超 100 均为资损方向（2026-09-15 横查）
    const rate = Number(ruleForm.discountRate)
    if (!rate || rate <= 0 || rate > 100) {
      ElMessage.error('折扣比例必须为 1-100 之间的数值！')
      return null
    }
    const maxAmount = Number(ruleForm.discountMaxAmount || 0)
    if (maxAmount < 0) {
      ElMessage.error('单笔最大优惠金额不能为负数！')
      return null
    }
    rule.shopDiscountDsl = {
      discountRate: rate,
      discountMaxAmount: maxAmount
    }
  }

  // 积分(值账户)兑换规则
  if (ruleForm.discountActionType === '3') {
    const exchangeRule = await pointExchangeRef.value?.exportParam()
    if (!exchangeRule) return null
    rule.valueExchangeRuleDsl = exchangeRule
  }

  // 积分(值账户)兑换值计算
  if (ruleForm.discountActionType === '4') {
    const valueExchangeRule = await pointExchangeValueRef.value?.exportParam()
    if (!valueExchangeRule) return null
    rule.valueExchangeValueDsl = valueExchangeRule
  }

  return {
    discountActionType: ruleForm.discountActionType,
    ...rule
  }
}

onMounted(() => {
  // 初始数据已通过watch处理
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-resource {
  .header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 16px;

    .title {
      display: flex;
      align-items: center;
      font-size: 18px;
      font-weight: 600;
      color: #1f2b46;

      .title-dot {
        width: 4px;
        height: 18px;
        background: #4f8cf7;
        border-radius: 2px;
        margin-right: 8px;
      }
    }
  }

  .type-select {
    display: flex;
    align-items: center;
    gap: 12px;
    font-size: 14px;
    color: #6a7587;
    margin-bottom: 16px;

    .label {
      white-space: nowrap;
    }

    .type-dropdown {
      width: 180px;
    }
  }

  .rule-tabs {
    margin-bottom: 16px;
  }

  .formula-wrap {
    margin-top: 8px;
  }

  :deep(.resource-card) {
    border: 1px solid #dbe7ff;
    border-radius: 14px;
    .el-card__body {
      border: 1px solid #dbe7ff;
      border-radius: 14px;
      background: #f6f9ff;
    }
    .card-title {
      font-size: 16px;
      font-weight: 600;
      color: #1f2b46;
      margin-bottom: 16px;
    }

    .resource-form {
      padding-right: 60px;

      :deep(.el-form-item) {
        margin-bottom: 18px;

        .el-form-item__label {
          color: #6a7587;
        }

        .el-form-item__content {
          max-width: 460px;
          width: 100%;
        }

        .el-input {
          width: 100%;
        }
      }

      :deep(.el-radio-group) {
        display: grid;
        grid-template-columns: repeat(2, minmax(160px, 1fr));
        row-gap: 10px;
      }
    }

    .qualification-notice {
      padding: 20px;

      .notice-title {
        font-size: 18px;
        font-weight: 600;
        color: #1f2b46;
        margin-bottom: 8px;
      }

      .notice-subtitle {
        font-size: 14px;
        color: #6a7587;
      }
    }
  }
}
</style>

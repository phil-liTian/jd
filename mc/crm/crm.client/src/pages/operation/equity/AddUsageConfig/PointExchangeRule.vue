<template>
  <el-form ref="formRef" :model="form" :rules="rules" label-position="top" class="exchange-form">
    <div class="row two-cols">
      <el-form-item label="单笔最小兑换值" prop="minExchangeValue">
        <el-input v-model.number="form.minExchangeValue" :min="0" :max="99999" :maxlength="5" placeholder="请输入正整数" />
      </el-form-item>
      <el-form-item label="单笔最大兑换值" prop="maxExchangeValue">
        <el-input v-model.number="form.maxExchangeValue" :min="1" :max="99999" :maxlength="5" placeholder="请输入正整数" />
      </el-form-item>
    </div>

    <div class="section-label">积分（值账户）部分抵扣占比</div>
    <div class="row two-cols">
      <el-form-item label="最小比例" prop="minDeductionRate">
        <el-input v-model.number="form.minDeductionRate" :min="0" :max="100" placeholder="请输入0-100正整数">
          <template #append>%</template>
        </el-input>
      </el-form-item>
      <el-form-item label="最大比例" prop="maxDeductionRate">
        <el-input v-model.number="form.maxDeductionRate" :min="0" :max="100" placeholder="请输入0-100正整数">
          <template #append>%</template>
        </el-input>
      </el-form-item>
    </div>

    <div class="section-label">兑换折扣优惠</div>
    <div class="discount-tabs">
      <div class="d-tab" :class="{ active: form.discountMode === 'NONE' }" @click="form.discountMode = 'NONE'"><span class="dot">—</span> 无折扣</div>
      <div class="d-tab" :class="{ active: form.discountMode === 'UNIFIED' }" @click="form.discountMode = 'UNIFIED'">
        <el-icon v-if="form.discountMode === 'UNIFIED'"><Files /></el-icon>
        <span v-else class="dot">—</span>
        统一设置
      </div>
      <div class="d-tab" :class="{ active: form.discountMode === 'GROUP' }" @click="form.discountMode = 'GROUP'">
        <el-icon v-if="form.discountMode === 'GROUP'"><Files /></el-icon>
        <span v-else class="dot">—</span>
        分组设置
      </div>
    </div>

    <!-- 统一设置 -->
    <div v-if="form.discountMode === 'UNIFIED'" class="unified-wrap">
      <el-form-item label="兑换折扣" prop="unifiedDiscount">
        <el-input v-model="form.unifiedDiscount" :min="0" :max="10" class="discount-input" placeholder="请输入1-10之间的数字，最多1位小数" @input="onUnifiedDiscountInput" @blur="onUnifiedDiscountBlur">
          <template #append>折</template>
        </el-input>
      </el-form-item>
    </div>

    <!-- 分组设置 -->
    <div v-if="form.discountMode === 'GROUP'" class="group-wrap">
      <groupSet ref="groupSetRef" :propRuleInfo="form.groupRows" unit="折（兑换折扣）" />
    </div>
  </el-form>
</template>

<script setup lang="ts">
import { reactive, ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { CirclePlus, Delete, Files } from '@element-plus/icons-vue'
import groupSet from './groupSetRule.vue'

interface DimensionOption {
  code: string
  label: string
  options: { label: string; value: string | number }[]
}

interface GroupRow {
  dimValues: Record<string, (string | number)[]>
  discount: number | string
}

const props = defineProps<{
  propInfo?: any
}>()

const formRef = ref<FormInstance>()

const form = reactive({
  minExchangeValue: 0 as number | string,
  maxExchangeValue: 99999 as number | string,
  minDeductionRate: 0 as number | string,
  maxDeductionRate: 100 as number | string,
  discountMode: 'NONE' as 'NONE' | 'UNIFIED' | 'GROUP',
  unifiedDiscount: 10 as number | string,
  dimensions: [] as DimensionOption[],
  groupRows: [] as GroupRow[]
})

const validateMinMax = (rule: any, value: any, cb: any) => {
  if (form.maxExchangeValue !== '' && Number(form.maxExchangeValue) <= Number(form.minExchangeValue)) {
    return cb(new Error('单笔最大兑换值必须大于最小兑换值'))
  }
  cb()
}
const validateMinMax2 = (rule: any, value: any, cb: any) => {
  if (form.maxDeductionRate !== '' && Number(form.maxDeductionRate) <= Number(form.minDeductionRate)) {
    return cb(new Error('最大比例必须大于最小比例'))
  }
  cb()
}

// 正整数校验（大于0的整数）
const validatePositiveInteger = (rule: any, value: any, cb: any) => {
  if (value === '' || value === null || value === undefined) {
    return cb()
  }
  const num = Number(value)
  if (!Number.isInteger(num) || num <= 0) {
    return cb(new Error('请输入正整数'))
  }
  cb()
}

// 非负整数校验（大于等于0的整数，适用于最小值类字段）
const validateNonNegativeInteger = (rule: any, value: any, cb: any) => {
  if (value === '' || value === null || value === undefined) {
    return cb()
  }
  const num = Number(value)
  if (!Number.isInteger(num) || num < 0) {
    return cb(new Error('请输入正整数'))
  }
  cb()
}

// 0-100 正整数校验
const validateRatePositiveInteger = (rule: any, value: any, cb: any) => {
  if (value === '' || value === null || value === undefined) {
    return cb()
  }
  const num = Number(value)
  if (!Number.isInteger(num) || num < 0 || num > 100) {
    return cb(new Error('请输入0-100的正整数'))
  }
  cb()
}

// 0-10 正数校验（最多1位小数）
const validateRatePositiveInteger2 = (rule: any, value: any, cb: any) => {
  if (value === '' || value === null || value === undefined) {
    return cb()
  }
  const str = String(value).trim()
  // 必须是数字，最多1位小数
  if (!/^\d+(\.\d)?$/.test(str)) {
    return cb(new Error('请输入1-10之间的数字，最多1位小数'))
  }
  const num = Number(str)
  if (Number.isNaN(num) || num < 1 || num > 10) {
    return cb(new Error('请输入1-10之间的数字，最多1位小数'))
  }
  cb()
}

// 输入时实时限制：仅数字 + 最多1位小数
const onUnifiedDiscountInput = (val: string) => {
  if (val === '' || val === null || val === undefined) {
    form.unifiedDiscount = ''
    return
  }
  let v = String(val)
  // 去除非数字与多余的小数点
  v = v.replace(/[^\d.]/g, '')
  // 只保留第一个小数点
  const firstDot = v.indexOf('.')
  if (firstDot !== -1) {
    v = v.slice(0, firstDot + 1) + v.slice(firstDot + 1).replace(/\./g, '')
  }
  // 限制小数位数为1位
  const m = v.match(/^(\d*)(\.\d{0,1})?/)
  if (m) {
    v = (m[1] || '') + (m[2] || '')
  }
  form.unifiedDiscount = v
}

// 失焦时进行边界修正
const onUnifiedDiscountBlur = () => {
  const str = String(form.unifiedDiscount ?? '').trim()
  if (str === '') return
  // 移除末尾的小数点
  let v = str.replace(/\.$/, '')
  const num = Number(v)
  if (Number.isNaN(num)) {
    form.unifiedDiscount = ''
    return
  }
  // 截断到1位小数
  v = (Math.floor(num * 10) / 10).toString()
  form.unifiedDiscount = v
}

const rules: FormRules = {
  minExchangeValue: [
    { required: true, message: '请输入单笔最小兑换值', trigger: 'blur' },
    { validator: validateNonNegativeInteger, trigger: 'blur' },
    { validator: validateMinMax, trigger: 'blur' }
  ],
  maxExchangeValue: [
    { required: true, message: '请输入单笔最大兑换值', trigger: 'blur' },
    { validator: validatePositiveInteger, trigger: 'blur' },
    { validator: validateMinMax, trigger: 'blur' }
  ],
  minDeductionRate: [
    { required: true, message: '请输入最小比例', trigger: 'blur' },
    { validator: validateRatePositiveInteger, trigger: 'blur' },
    { validator: validateMinMax2, trigger: 'blur' }
  ],
  maxDeductionRate: [
    { required: true, message: '请输入最大比例', trigger: 'blur' },
    { validator: validateRatePositiveInteger, trigger: 'blur' },
    { validator: validateMinMax2, trigger: 'blur' }
  ],
  unifiedDiscount: [
    { required: true, message: '请输入折扣', trigger: 'blur' },
    { validator: validateRatePositiveInteger2, trigger: 'blur' }
  ]
}

watch(
  () => props.propInfo,
  (info) => {
    if (!info) return
    const p = info.valueExchangeRuleDsl || info
    if (p.minExchangeValue !== undefined) form.minExchangeValue = p.minExchangeValue
    if (p.maxExchangeValue !== undefined) form.maxExchangeValue = p.maxExchangeValue
    if (p.minDeductionRate !== undefined) form.minDeductionRate = p.minDeductionRate
    if (p.maxDeductionRate !== undefined) form.maxDeductionRate = p.maxDeductionRate
    if (p.discountMode) form.discountMode = p.discountMode
    if (p.unifiedDiscount !== undefined) form.unifiedDiscount = p.unifiedDiscount
    if (Array.isArray(p.dimensions)) form.dimensions = p.dimensions
    if (p.discountMode == 'GROUP') form.groupRows = p.ruleCondition.filters[0].rules[0].rule
  },
  { immediate: true, deep: true }
)

const groupSetRef = ref(null)
const exportParam = async () => {
  const f = formRef.value
  if (f) {
    const valid = await f.validate().catch(() => false)
    if (!valid) {
      ElMessage.warning('请完善兑换规则设置')
      return null
    }
  }
  let discountParam = {}
  if (form.discountMode === 'UNIFIED') {
    discountParam.unifiedDiscount = Number(form.unifiedDiscount || 0)
  }
  if (form.discountMode === 'GROUP') {
    const groupSetRule = groupSetRef.value?.exportParam()
    if (!groupSetRule) {
      ElMessage.error('请添加至少一条分组规则！')
      return
    }
    if (groupSetRule && groupSetRule.rule) {
      if (!groupSetRule.rule.length) {
        ElMessage.error('请添加至少一条分组规则！')
        return
      }
    }
    discountParam.ruleCondition = { filters: [{ rules: groupSetRule }] }
  }

  return {
    minExchangeValue: Number(form.minExchangeValue || 0),
    maxExchangeValue: Number(form.maxExchangeValue || 0),
    minDeductionRate: Number(form.minDeductionRate || 0),
    maxDeductionRate: Number(form.maxDeductionRate || 0),
    discountMode: form.discountMode,
    ...discountParam
  }
}

defineExpose({ exportParam })
</script>

<style scoped lang="scss">
.exchange-form {
  .row.two-cols {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 24px;
  }

  :deep(.el-form-item__label) {
    color: #6a7587;
    padding: 0 0 4px;
  }

  .section-label {
    font-size: 14px;
    color: #6a7587;
    margin: 8px 0 8px;
  }
}

.discount-tabs {
  display: inline-flex;
  background: #fff;
  border: 1px solid #e3eaff;
  border-radius: 8px;
  padding: 4px;
  gap: 4px;
  margin-bottom: 12px;

  .d-tab {
    display: flex;
    align-items: center;
    gap: 4px;
    padding: 6px 14px;
    border-radius: 6px;
    cursor: pointer;
    color: #6a7587;
    font-size: 14px;

    .dot {
      color: #b6c1d6;
    }

    &.active {
      background: #2563eb;
      color: #fff;
      .dot {
        color: #fff;
      }
    }
  }
}

.unified-wrap {
  margin-top: 4px;
  .discount-input {
    width: 240px;
  }
}

.group-wrap {
  margin-top: 4px;
  background: #fff;
  border: 1px solid #e3eaff;
  border-radius: 10px;
  padding: 12px;

  .group-table {
    width: 100%;

    .gt-header,
    .gt-row {
      display: grid;
      grid-template-columns: 50px repeat(var(--dim-count, 0), minmax(160px, 1fr)) 110px 160px 80px;
      align-items: center;
      gap: 12px;
      padding: 8px 0;
    }

    .gt-header {
      color: #6a7587;
      font-size: 13px;
      border-bottom: 1px dashed #e3eaff;
    }

    .gt-th,
    .gt-td {
      display: flex;
      align-items: center;
    }

    .gt-discount {
      justify-content: flex-start;
    }

    .discount-cell {
      width: 140px;
    }

    .add-dim {
      display: flex;
      align-items: center;
      gap: 4px;
      color: #2563eb;
      cursor: pointer;
      font-size: 13px;
    }

    .del-icon {
      color: #b6c1d6;
      cursor: pointer;
      &:hover {
        color: #f56c6c;
      }
    }
  }

  .add-row {
    margin-top: 8px;
    display: inline-flex;
    align-items: center;
    gap: 4px;
    color: #2563eb;
    cursor: pointer;
    font-size: 14px;
  }
}

.dim-options {
  .dim-opt {
    padding: 8px 6px;
    cursor: pointer;
    border-radius: 4px;
    &:hover {
      background: #f0f5ff;
      color: #2563eb;
    }
  }
  .dim-empty {
    padding: 8px 6px;
    color: #a0a8b6;
    text-align: center;
  }
}
</style>

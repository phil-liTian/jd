<template>
  <div class="integral-box1" v-if="actionType == 1">
    <label>比例计算模式公式：</label>
    <span>
      Value = 基础数值字段 <el-icon><Close /></el-icon> 兑换比例 <el-icon><Close /></el-icon> 倍率系数
    </span>
  </div>
  <div class="integral-box2" v-if="actionType == 2">
    <formula ref="formulaRef" v-model="calcExpression" :fieldsdata="fieldsdata" :triggerId="triggerId" />
  </div>
  <div class="integral-box3" v-if="actionType == 3">
    <div class="integral-box3-top">
      <span>发放</span>
      <div class="ipt-box">
        <el-input type="number" v-model.number="baseFqn" :max="999999" :min="0" @input="handleBaseFqnInput" @keypress="handleBaseFqnKeypress" />
        <b>积分</b>
      </div>
    </div>
    <div class="integral-box3-bottom">
      满足条件 固定发放 <span>{{ baseFqn }}积分</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { DATA_TYPES } from '@/scripts/staticData'
import formula from '@/components/formula/index.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propInfo?: object
  accountInfo?: object
  actionType?: number
  triggerId?: any
}>()
const pointCalcType = ref(props.actionType)

const calcExpression = ref('')
const baseFqn = ref(1)

// 限制输入：只允许大于等于0的正数（小数点后最多一位）
const handleBaseFqnInput = (val: string | number) => {
  let str = String(val ?? '')
  // 移除非数字和小数点之外的字符（含负号）
  str = str.replace(/[^\d.]/g, '')
  // 只保留第一个小数点
  const firstDot = str.indexOf('.')
  if (firstDot !== -1) {
    str = str.slice(0, firstDot + 1) + str.slice(firstDot + 1).replace(/\./g, '')
  }
  // 小数点后最多保留一位
  if (firstDot !== -1) {
    str = str.slice(0, firstDot + 2)
  }
  if (str === '' || str === '.') {
    baseFqn.value = 0
    return
  }
  let num = Number(str)
  if (isNaN(num) || num < 0) num = 0
  if (num > 999999) num = 999999
  // 强制保留一位小数精度
  num = Math.floor(num * 10) / 10
  baseFqn.value = num
}

// 禁止输入负号、加号、字母 e（科学计数法）等
const handleBaseFqnKeypress = (e: KeyboardEvent) => {
  const invalidKeys = ['-', '+', 'e', 'E']
  if (invalidKeys.includes(e.key)) {
    e.preventDefault()
  }
}
const fieldsdata = ref([])
fieldsdata.value = subjectTriggerProperty.propertyFields.filter((x) => [3, 4, 5, 6, 11].includes(x.fieldType))

const init = () => {
  if (props.propInfo && props.propInfo) {
    pointCalcType.value = props.propInfo.pointCalcType || 1
    // baseFqn 在比例计算模式下存的是数值来源字段标识（格式如 biztrigger.…:order_amount 的字段编码），不是数值；
    // 固定值模式直接回显会把字段编码渲染进摘要文案且数字输入框显示为空（测试反馈 2026-09-17），故非数值一律回退默认 1
    const fixedValue = Number(props.propInfo.baseFqn)
    baseFqn.value = Number.isFinite(fixedValue) ? fixedValue : 1
    if (pointCalcType.value == 2) {
      // 函数模式 DSL 可能未回写，缺失时保持空公式而不是抛错导致整块不回显
      calcExpression.value = props.propInfo.vgrCaDsl?.filters?.[0]?.expressions?.find((x) => x.type == 'calculation')?.calcExpression || ''
    }
  }
}

const formulaRef = ref(null)
const exportParam = () => {
  if (props.actionType == 2) {
    const formulaParam = formulaRef.value?.exportParam()
    if (!calcExpression.value) {
      ElMessage.error('函数不能为空！')
      return
    }
    return {
      calcExpression: calcExpression.value,
      calcFields: formulaParam.calcFields
    }
  } else if (props.actionType == 3) {
    // 固定值模式：发放积分数额必须大于 0，空输入会被钳成 0，与兑换比例同类问题（2026-09-15 横查）
    if (!Number(baseFqn.value) || Number(baseFqn.value) <= 0) {
      ElMessage.error('固定发放积分必须为大于 0 的数值！')
      return
    }
    return {
      baseFqn: baseFqn.value
    }
  }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.integral-box1 {
  width: 500px;
  margin: 15px 0;
  padding: 15px;
  border: 1px solid #ebeef5;
  background: #f7fbff;
  border-radius: 8px;
  display: flex;
  align-items: center;
  > label {
    font-size: 16px;
    color: #2563eb;
  }
  span {
    display: flex;
    align-items: center;
  }
  .el-icon {
    line-height: 20px;
  }
}
.integral-box2 {
}
.integral-box3 {
  .integral-box3-top {
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 20px 0;
    span {
      color: #606266;
    }
  }
  .integral-box3-bottom {
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 20px 0;
    color: #606266;
    span {
      color: #2563eb;
      margin-left: 5px;
    }
  }
  .ipt-box {
    height: 34%;
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 0 4px;

    border: 1px solid #ebeef5;
    border-radius: 4px;
    padding: 0 5px;
    :deep(.el-input) {
      width: 100px;
      .el-input__wrapper {
        border: none;
        box-shadow: none;
      }
    }
    b {
      width: 40px;
      color: #606266;
    }
  }
}
</style>

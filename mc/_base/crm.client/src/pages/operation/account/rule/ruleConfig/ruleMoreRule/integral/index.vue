<template>
  <div class="morerule-integral">
    <div class="integral-tit">
      <h3>积分计算（Action）</h3>
      <ul class="tabs">
        <li :class="{ active: actionType == 1 }" @click="actionType = 1">比例计算模式</li>
        <li :class="{ active: actionType == 2 }" @click="actionType = 2">函数计算模式</li>
        <li :class="{ active: actionType == 3 }" @click="actionType = 3">固定值</li>
      </ul>
    </div>
    <integral ref="integralRef" :actionType="actionType" :propInfo="props.propInfo" :triggerId="triggerId" />
    <div class="step-item step-item1" v-if="actionType == 1">
      <div class="step-tit">
        <h4><b>1</b>选择基数数值字段</h4>
        <span>积分计算的基础乘数，通常为订单金额</span>
      </div>
      <div class="step-main">
        <span><i style="color: #f56c6c; margin-right: 4px">*</i>数值来源</span>
        <el-select v-model="baseFqn" placeholder="请选择计算逻辑" clearable>
          <el-option v-for="item in propertyList.filter((x) => [3, 4, 5, 6, 11].includes(x.fieldType))" :label="item.fieldName[getLocalesKey()]" :value="item.metaCode" />
        </el-select>
      </div>
    </div>
    <div class="step-item step-item2" v-if="actionType == 1">
      <div class="step-tit">
        <h4><b>2</b>配置基础兑换比例</h4>
        <ul class="tabs">
          <li :class="{ active: baseExchangeType == 1 }" @click="baseExchangeType = 1">简单模式</li>
          <li :class="{ active: baseExchangeType == 2 }" @click="baseExchangeType = 2">阶梯分组模式</li>
        </ul>
      </div>
      <div class="step-main">
        <div class="simple" v-if="baseExchangeType == 1">
          <ul>
            <li>
              <span>基数（每）</span>
              <div class="ipt-box">
                <el-input
                  type="number"
                  v-model.number="exchangeRule.numerator"
                  :min="0"
                  :max="999999"
                  :maxlength="4"
                  @input="(val) => (exchangeRule.numerator = Math.min(999999, Math.max(0, parseInt(String(val).replace(/[^0-9]/g, '') || '0'))))"
                />
                <b>元</b>
              </div>
            </li>
            <li>
              <span style="display: inline-block; width: 10px; height: 10px"></span>
              <div class="ipt-box" style="border: none">=></div>
            </li>
            <li>
              <span>基数（每）</span>
              <div class="ipt-box">
                <el-input
                  type="number"
                  v-model.number="exchangeRule.denominator"
                  :min="0"
                  :max="999999"
                  :maxlength="4"
                  @input="(val) => (exchangeRule.denominator = val === '' ? '' : Math.min(999999, Math.max(0, parseInt(String(val).replace(/[^0-9]/g, '') || '0'))))"
                />
                <b>积分</b>
              </div>
            </li>
          </ul>
          <span class="tips"
            >示例：每消费<b>{{ exchangeRule.numerator }}元</b>获得<i>{{ exchangeRule.denominator }}积分</i></span
          >
        </div>
        <div class="complex" v-if="baseExchangeType == 2">
          <step2 ref="step2Ref" :propInfo="props.propInfo" :accountInfo="props.accountInfo" :triggerId="triggerId" />
        </div>
      </div>
    </div>
    <div class="step-item step-item3" v-if="actionType == 1">
      <div class="step-tit">
        <h4><b>3</b>积分倍率设定</h4>
        <span>在此基础上叠加倍数奖励</span>
      </div>
      <div class="step-main" v-if="loadOK">
        <step3 ref="step3Ref" :propRuleInfo="ruleInfo" :triggerId="triggerId" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import integral from './integral.vue'
import step2 from './step2.vue'
import step3 from './step3.vue'
import { DATA_TYPES } from '@/scripts/staticData'

const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propInfo?: object
  triggerId?: any
  accountInfo?: any
}>()

const loadOK = ref(false)
const expressions = ref('')
const exchangeRule = ref({
  numerator: 1,
  denominator: 1
})
const ruleInfo = ref()
const baseFqn = ref('')

const propertyList = ref([])
const actionType = ref(1)
const baseExchangeType = ref(1)

// 兑换比例口径：numerator=每 X 元（金额基数），denominator=得 Y 积分。积分 = (金额÷numerator) × denominator × 倍率
// 除数用 CONVERTDOUBLE 小数透传，禁止 CONVERTINT/INTNUM：比例填小数（如每 0.5 元）会被截成 0 导致除零酵默 0 分（2026-09-14 实踩）
const defaultExpressions = () => [
  {
    type: 'variable',
    name: '积分兑换比例',
    calcResult: 'rate',
    calcExpression: 'DIVIDE(CONVERTDOUBLE(amount),CONVERTDOUBLE(numerator))',
    calcFields: {}
  },
  {
    type: 'calculation',
    name: '积分计算结果',
    calcResult: 'result',
    calcExpression: 'rate * denominator * ratio'
  }
]

const init = () => {
  // 固定值/函数模式保存时不回写比例计算 DSL，计算模式页签必须按存储值点亮，不能依赖 DSL 是否存在，
  // 否则固定值规则会被误显为比例模式（数值来源空白并被「请选择数值来源」校验拦截）
  actionType.value = props.propInfo?.pointCalcType || 1
  if (actionType.value == 1) {
    // 数值来源与 DSL 解耦回显：DSL 缺失时至少保证已保存的数值来源可见
    baseFqn.value = props.propInfo?.baseFqn || ''
  }
  const vgrCaDsl = props.propInfo?.vgrCaDsl
  if (vgrCaDsl && actionType.value == 1) {
    expressions.value = vgrCaDsl.filters[0].expressions
    const ratioRule = vgrCaDsl.filters[0].rules?.[1]?.rule?.[0]
    if (ratioRule) {
      exchangeRule.value.numerator = ratioRule.actions[0].value
      exchangeRule.value.denominator = ratioRule.actions[1].value
      baseExchangeType.value = ratioRule.condition?.conditions?.length ? 2 : 1
    }
    ruleInfo.value = vgrCaDsl.filters[0].rules?.[0]?.rule
  } else {
    expressions.value = defaultExpressions()
  }
  loadOK.value = true
}

const integralRef = ref(null)
const step2Ref = ref(null)
const step3Ref = ref(null)
const exportParam = () => {
  if (actionType.value == 1) {
    if (!baseFqn.value) {
      ElMessage.error('请选择数值来源！')
      return
    }

    // 基础兑换比例金额与积分均需大于 0，填 0 无业务意义且金额为 0 会除零（2026-09-15 测试反馈）
    if (!Number(exchangeRule.value.numerator) || Number(exchangeRule.value.numerator) <= 0) {
      ElMessage.error('基础兑换比例的金额必须为大于 0 的数值！')
      return
    }
    if (!Number(exchangeRule.value.denominator) || Number(exchangeRule.value.denominator) <= 0) {
      ElMessage.error('基础兑换比例的积分必须为大于 0 的数值！')
      return
    }

    let rule2 = {
      name: '兑换比例',
      rule: [
        {
          condition: {
            operator: 'AND',
            conditions: []
          },
          actions: [
            {
              field: 'numerator',
              value: exchangeRule.value.numerator
            },
            {
              field: 'denominator',
              value: exchangeRule.value.denominator
            }
          ]
        }
      ]
    }
    if (baseExchangeType.value == 2) {
      rule2 = step2Ref.value?.exportParam()
      if (!rule2) {
        return
      }
    }
    const step3Rule = step3Ref.value?.exportParam()
    // step3 校验失败时已自行弹中文提示（含未添加倍率规则），这里不再重复报错（2026-09-15）
    if (!step3Rule) {
      return
    }
    if (step3Rule && step3Rule.rule) {
      if (!step3Rule.rule.length) {
        return
      }
    }
    // expressions 积分兑换比例公式要根据基础字段动态修改。
    // result 表达式必须一并重生成：编辑旧规则时 init 会把修复前的旧公式（rate * numerator * ratio）带进
    // expressions，若只重生成 rate 表达式，重存后新旧公式混用会继续按反方向计算（2026-09-14 修复实踩）。
    // 除数必须用 CONVERTDOUBLE 小数透传，禁止 CONVERTINT：每 X 元填小数会被截成 0 导致除零酵默 0 分（2026-09-14 实踩）。
    const findBase = propertyList.value.find((item) => item.metaCode === baseFqn.value)
    expressions.value[0].calcExpression = `DIVIDE(CONVERTDOUBLE(${baseFqn.value}),CONVERTDOUBLE(numerator))`
    expressions.value[1].calcExpression = 'rate * denominator * ratio'
    if (findBase) {
      expressions.value[0].calcFields = {
        fqn: findBase.metaCode,
        dataType: DATA_TYPES[findBase.fieldType]
      }
    }
    return {
      rules: [step3Rule, rule2],
      expressions: expressions.value,
      baseFqn: baseFqn.value,
      pointCalcType: actionType.value
    }
  }
  if (actionType.value == 2) {
    let integralRule = integralRef.value?.exportParam()
    if (!integralRule) {
      return
    }
    const findEnums = integralRule.calcFields
    let enumList = findEnums
      .filter((x) => {
        return x.outputParam && x.name
      })
      .map((x) => {
        return {
          type: 'variable',
          name: '指标数值',
          calcResult: x.fqn,
          calcExpression: x.fqn
        }
      })
    // let newcalcExpression = integralRule.calcExpression
    // enumList.forEach((x) => {
    //   newcalcExpression = newcalcExpression.split(x.calcExpression).join(x.calcResult)
    // })
    return {
      expressions: [
        {
          type: 'calculation',
          name: '函数计算模式',
          calcResult: 'result',
          calcExpression: integralRule.calcExpression,
          calcFields: integralRule.calcFields
        }
      ],
      baseFqn: '1',
      pointCalcType: actionType.value
    }
  }
  if (actionType.value == 3) {
    let integralRule = integralRef.value?.exportParam()
    baseFqn.value = integralRule.baseFqn
    return {
      baseFqn: baseFqn.value,
      pointCalcType: actionType.value
    }
  }
}

onMounted(async () => {
  if (props.triggerId) {
    await globalStore.getSubjectProperty({ progId: subjectTriggerProperty.progId, triggerId: props.triggerId, triggerTypeList: [1, 2, 3], accountId: props.accountInfo.id, accountType: 1 })
    propertyList.value = globalStore.subjectTriggerProperty.propertyFields
    init()
  }
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.morerule-integral {
  margin-top: 20px;
  .integral-tit {
    display: flex;
    align-items: center;
    justify-content: space-between;
    position: relative;
    h3 {
      padding-left: 5px;
      border-left: 3px solid #2563eb;
    }
  }
  ul.tabs {
    display: flex;
    background: #e5e7ed;
    padding: 2px 0;
    border-radius: 5px;
    position: absolute;
    right: 0;
    li {
      color: #333;
      cursor: pointer;
      padding: 0 10px;
      margin: 0 2px;
      line-height: 32px;
      &:hover,
      &.active {
        background: #fff;
        border-radius: 4px;
        color: #409eff;
      }
    }
  }
  .step-item {
    margin-bottom: 15px;
    padding: 15px 15px 20px;
    border: 1px solid #ebeef5;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
    .step-tit {
      display: flex;
      align-items: center;
      position: relative;
      margin-bottom: 20px;
      h4 {
        margin-right: 10px;
      }
      > span {
        font-size: 12px;
        color: #606266;
        margin-top: 2px;
      }
      b {
        display: inline-block;
        width: 24px;
        height: 24px;
        line-height: 24px;
        border-radius: 24px;
        background: #2563eb;
        color: #fff;
        margin-right: 5px;
        text-align: center;
        font-weight: normal;
        font-size: 16px;
      }
    }
  }
  .step-item1 {
    .step-main {
      > span {
        margin-right: 10px;
      }
      .el-select {
        width: 200px;
      }
    }
  }
  .step-item2 {
    .step-main {
      .simple {
        display: flex;
        flex-direction: column;
        align-items: center;
        color: #606266;
        ul {
          display: flex;
          margin-bottom: 10px;
          li {
            text-align: center;
            margin: 0 10px;
            .ipt-box {
              height: 34px;
              display: flex;
              align-items: center;
              justify-content: center;
              margin-top: 4px;
              margin-bottom: 4px;

              border: 1px solid #ebeef5;
              border-radius: 4px;
              padding: 0 5px;
              :deep(.el-input) .el-input__wrapper {
                border: none;
                box-shadow: none;
              }
              b {
                width: 40px;
                color: #606266;
              }
            }
          }
        }
        .tips {
          b {
            margin: 0 3px;
            color: #333;
          }
          i {
            margin: 0 3px;
            color: #2563eb;
            font-style: normal;
          }
        }
      }
    }
  }
}
</style>

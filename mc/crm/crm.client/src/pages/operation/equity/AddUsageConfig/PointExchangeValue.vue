<template>
  <el-tabs v-model="activeTab" class="rule-tabs">
    <!-- 固定值 -->
    <el-tab-pane label="%  固定值" name="FIXED">
      <div class="integral-box3">
        <div class="integral-box3-top">
          <span>需要</span>
          <div class="ipt-box">
            <el-input type="number" v-model.number="fixedValue" :max="999999" :min="0" />
            <b>积分</b>
          </div>
        </div>
        <div class="integral-box3-bottom">
          使用 <span>{{ fixedValue }}积分</span> 可兑换对应物品
        </div>
      </div>
    </el-tab-pane>
    <!-- 函数计算模式 -->
    <el-tab-pane label="%  分组设置" name="GROUP">
      <div class="formula-wrap">
        <groupSet ref="groupSetRef" :propRuleInfo="rulepInfo" unit="" />
      </div>
    </el-tab-pane>
    <!-- 函数计算模式 -->
    <el-tab-pane label="</>  函数计算模式" name="EXPRESSION">
      <div class="formula-wrap">
        <formula ref="formulaRef" v-model="calcExpression" :fieldsdata="fieldsdata" :triggerId="triggerId" />
      </div>
    </el-tab-pane>
  </el-tabs>
</template>

<script setup lang="ts">
import { reactive, ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { CirclePlus, Delete, Files } from '@element-plus/icons-vue'
import { DATA_TYPES } from '@/scripts/staticData'

import formula from '@/components/formula/index.vue'
import groupSet from './groupSetValue.vue'

import storGlobal from '@/stores'
const globalStore = storGlobal()

const subjectTriggerProperty = globalStore.subjectTriggerProperty

const props = defineProps<{
  propInfo?: any
  triggerId?: any
}>()

const activeTab = ref('FIXED')
const fixedValue = ref(0)
const rulepInfo = ref('')
const calcExpression = ref('')
const fieldsdata = ref([])
fieldsdata.value = subjectTriggerProperty.propertyFields.filter((x) => [3, 4, 5, 6, 11].includes(x.fieldType))

watch(
  () => props.propInfo,
  (info) => {
    if (!info) return
    const p = info.valueExchangeValueDsl || info
    if (p.calcMode) activeTab.value = p.calcMode
    if (p.fixedValue) fixedValue.value = p.fixedValue
    if (activeTab.value == 'GROUP') rulepInfo.value = p.valueCondition.filters[0].rules[0].rule

    if (activeTab.value == 'EXPRESSION') calcExpression.value = p.valueCondition.filters[0].expressions.find((x) => x.type == 'calculation').calcExpression
  },
  { immediate: true, deep: true }
)

const groupSetRef = ref(null)
const formulaRef = ref(null)
const exportParam = async () => {
  let rule = {}
  if (activeTab.value === 'FIXED') {
    rule.fixedValue = Number(fixedValue.value || 0)
  }
  if (activeTab.value === 'GROUP') {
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
    rule.valueCondition = { filters: [{ rules: groupSetRule }] }
  }
  if (activeTab.value === 'EXPRESSION') {
    const formulaParam = formulaRef.value?.exportParam()

    let enumList = formulaParam.calcFields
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
    rule.valueCondition = {
      filters: [
        {
          operator: 'AND',
          expressions: [
            {
              type: 'calculation',
              name: '函数计算模式',
              calcResult: 'result',
              calcExpression: calcExpression.value,
              calcFields: formulaParam.calcFields
            }
          ]
        }
      ]
    }
  }
  return {
    calcMode: activeTab.value,
    ...rule
  }
}

defineExpose({ exportParam })
</script>

<style scoped lang="scss">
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

    background: #fff;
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

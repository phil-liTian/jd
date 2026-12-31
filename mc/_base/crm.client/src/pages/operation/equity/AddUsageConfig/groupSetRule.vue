<template>
  <div class="integral-step3">
    <div class="step3-rules">
      <div class="rule-item" v-for="(item, index) in showRules" :key="showRuleKey">
        <groupFilterItem ref="groupFilterRef" :propertyFields="(subjectTriggerProperty && subjectTriggerProperty.propertyFields) || []" :groupItem="item.condition" />
        <div class="rule-r">
          <el-icon><Close /></el-icon><el-input v-model="item.actions[0].value" placeholder="请输入0-10之间数值" @input="(val) => handleDiscountInput(val, item)" @blur="() => handleDiscountBlur(item)" /><el-icon /><span>{{ unit }}</span>
        </div>
        <el-icon><Close @click="delRule(index)" /></el-icon>
      </div>
      <el-button class="addbtn" type="primary" link @click="addRule"><i class="plusicon">+</i>添加分组规则</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Delete } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import groupFilterItem from '@/components/groupFilter/groupFilterItem.vue'
const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propRuleInfo?: any
  unit?: any
}>()

// 折扣输入处理：限制 1-10，小数点后最多 1 位
const handleDiscountInput = (val: string, item: any) => {
  if (val === '' || val === null || val === undefined) {
    item.actions[0].value = ''
    return
  }
  // 仅允许数值与小数点，并限制小数点后 1 位
  let v = String(val).replace(/[^\d.]/g, '')
  // 只保留第一个小数点
  const firstDot = v.indexOf('.')
  if (firstDot !== -1) {
    v = v.slice(0, firstDot + 1) + v.slice(firstDot + 1).replace(/\./g, '')
  }
  // 小数点后最多 1 位
  const match = v.match(/^(\d+)(\.\d{0,1})?/)
  if (match) {
    v = match[0]
  }
  // 限制最大值为 10（输入过程中允许 "10."、"10.0" 等中间态）
  if (v && !v.endsWith('.')) {
    const num = Number(v)
    if (!Number.isNaN(num) && num > 10) {
      v = '10'
    }
  }
  item.actions[0].value = v
}

// 失焦校验：必须在 0-10 之间
const handleDiscountBlur = (item: any) => {
  const v = item.actions[0].value
  if (v === '' || v === null || v === undefined) return
  const num = Number(v)
  if (Number.isNaN(num) || num < 0 || num > 10) {
    ElMessage.warning('请输入0-10之间的数值，最多1位小数')
    item.actions[0].value = ''
  }
}

// 规则条件
const showRuleKey = ref(0)
const showRules = ref([])
// fields 列表
const eventFields = ref([])
const init = () => {
  if (subjectTriggerProperty && subjectTriggerProperty.propertyFields) {
    eventFields.value = subjectTriggerProperty.propertyFields
  }
  if (props.propRuleInfo) {
    showRules.value = props.propRuleInfo
  }
}

const addRule = () => {
  showRules.value.push({
    condition: { conditions: [], operator: 'and' },
    actions: [
      {
        field: 'ratio',
        value: ''
      }
    ]
  })
}
const delRule = (idx) => {
  showRules.value.splice(idx, 1)
  showRuleKey.value++
}

const exportParam = () => {
  let rule = showRules.value
    .map((x, i) => {
      const conditions = x.condition.conditions
        .map((cc) => {
          let outputParam = {}
          if (cc.subjectType == 3) {
            outputParam = {
              name: cc.name,
              path: cc.path,
              outputParam: cc.outputParam,
              targets: cc.targets
            }
          }
          return {
            fqn: cc.fqn,
            dataType: cc.dataType,
            operator: cc.operator,
            values: cc.values,
            ...outputParam
          }
        })
        .filter((cc) => ['EMPTY', 'NOT_EMPTY', 'IS_TRUE', 'IS_FALSE'].includes(cc.operator) || (cc.values && cc.values.length && cc.values[0]))

      const actions = x.actions.filter((item) => item.value && item.field !== 'sortNo')
      actions.push({ field: 'sortNo', value: i + 1 })
      return {
        sortNo: i + 1,
        condition: {
          operator: x.condition.operator,
          conditions: conditions
        },
        actions: actions
      }
    })
    .filter((x) => {
      return x.condition.conditions.length && x.actions.length
    })

  return rule && rule.length && rule.length == showRules.value.length
    ? {
        name: '积分倍率',
        rule
      }
    : null
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.integral-step3 {
  .fields-list {
    display: flex;
    align-items: center;
    .el-tag {
      margin-right: 10px;
    }
  }
  .step3-rules {
    .rule-item {
      display: flex;
      align-items: center;
      background: #fff;
      .rule-r {
        display: flex;
        align-items: center;
        .el-icon {
          color: #606266;
        }
        .el-input {
          width: 200px;
          margin: 0 5px;
        }
        > span {
          flex-shrink: 0;
          width: 90px;
          font-size: 12px;
          color: #606266;
        }
      }
      > .el-icon {
        height: 32px;
        line-height: 32px;
        color: #f56c6c;
        font-size: 16px;
        margin-left: 10px;
        cursor: pointer;
      }
    }
  }
}
</style>

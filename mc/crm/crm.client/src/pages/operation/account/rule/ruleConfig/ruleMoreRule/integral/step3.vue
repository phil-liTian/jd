<template>
  <div class="integral-step3">
    <!-- <div class="fields-list">
      <el-tag :key="tag" v-for="tag in showEventFields" closable :disable-transitions="false" @close="handleClose(tag)">
        {{ tag.fieldName[getLocalesKey()] }}
      </el-tag>
      <el-dropdown @command="command">
        <el-button class="addbtn" type="primary" link><i class="plusicon">+</i>添加维度</el-button>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item v-for="tag in eventFields" :command="tag" :disabled="showEventFields.find((x) => x.id == tag.id)">{{ tag.fieldName[getLocalesKey()] }}</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div> -->
    <div class="step3-rules">
      <div class="rule-item" v-for="(item, index) in showRules" :key="showRuleKey">
        <groupFilterItem ref="groupFilterRef" :propertyFields="(subjectTriggerProperty && subjectTriggerProperty.propertyFields) || []" :groupItem="item.condition" :triggerId="triggerId" />
        <div class="rule-r">
          <el-icon><Close /></el-icon><el-input v-model.number="item.actions[0].value" placeholder="请输入积分倍率" :min="0" :max="999999" :maxlength="6" /><el-icon /><span>（积分倍率）</span>
        </div>
        <el-icon><Close @click="delRule(index)" /></el-icon>
      </div>
      <el-button class="addbtn" type="primary" link @click="addRule"><i class="plusicon">+</i>添加倍率规则</el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import groupFilterItem from '@/components/groupFilter/groupFilterItem.vue'
const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propRuleInfo?: any
  triggerId?: any
}>()

// fields 列表
const eventFields = ref([])
const showEventFields = ref([])
const init = () => {
  if (subjectTriggerProperty && subjectTriggerProperty.propertyFields) {
    eventFields.value = subjectTriggerProperty.propertyFields
  }
  if (props.propRuleInfo) {
    showRules.value = props.propRuleInfo
  }
}
const command = (item) => {
  showEventFields.value.push(item)
}
const handleClose = (item) => {}

// 规则条件
const showRuleKey = ref(0)
const showRules = ref([])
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
  if (!showRules.value.length) {
    ElMessage.error('积分倍率设定不能为空，请至少添加一条倍率规则！')
    return
  }
  // 倍率必须为大于 0 的数值：负倍率会产生负积分，0 倍率无意义且下方 filter 会静默丢弃误导（2026-09-15 横查）
  for (const x of showRules.value) {
    if (!Number(x.actions[0].value) || Number(x.actions[0].value) <= 0) {
      ElMessage.error('积分倍率必须为大于 0 的数值！')
      return
    }
  }
  let rule = showRules.value
    .map((x) => {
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
      return {
        condition: {
          operator: x.condition.operator,
          conditions: conditions
        },
        actions: x.actions.filter((cc) => cc.value)
      }
    })
    .filter((x) => {
      return x.condition.conditions.length && x.actions.length
    })

  if (!(rule && rule.length && rule.length == showRules.value.length)) {
    ElMessage.error('积分倍率规则条件不完整，请补全条件与倍率数值后保存！')
    return
  }
  return {
    name: '积分倍率',
    rule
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
      .rule-r {
        display: flex;
        align-items: center;
        .el-icon {
          color: #606266;
        }
        .el-input {
          width: 130px;
          margin: 0 5px;
        }
        > span {
          flex-shrink: 0;
          width: 80px;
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

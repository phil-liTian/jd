<template>
  <div class="rule-level">
    <div class="fields-table">
      <div class="field-choice">
        <div class="choice-l">
          <div>
            <el-tag :key="tag" v-for="(tag, index) in showFieldsList" closable @close="delTag(index)">
              {{ tag.fieldName[getLocalesKey()] }}
            </el-tag>

            <el-dropdown @command="commandField">
              <el-button type="text" style="border: none; line-height: 24px; height: 24px"><i class="plusicon">+</i>添加指标</el-button>
              <template #dropdown>
                <el-dropdown-menu style="max-height: 200px">
                  <el-dropdown-item v-for="item in subjectTriggerProperty.propertyFields" :command="item.metaCode" :disabled="showFieldsList.find((x) => x.metaCode == item.metaCode)">{{ item.fieldName[getLocalesKey()] }}</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </div>
        <!-- <div class="choice-r">
          <p>指标关系</p>
          <div>
            <el-radio v-model="tagOperator" label="and" @change="changeRadio">且（满足所有）</el-radio>
            <el-radio v-model="tagOperator" label="or" @change="changeRadio">或（满足任一）</el-radio>
          </div>
        </div> -->
      </div>
      <el-table :data="showRuleTable" border>
        <el-table-column type="index" label="序号" width="60"> </el-table-column>
        <el-table-column label="" min-width="450">
          <template #default="{ row, $index }">
            <groupFilterItem
              :ref="(el: any) => setRef(el, 'groupFilterRef' + $index)"
              :propertyFields="(subjectTriggerProperty && subjectTriggerProperty.propertyFields) || []"
              :groupItem="row.condition"
              :triggerId="triggerId"
              filterType="levelrule"
            />
          </template>
        </el-table-column>
        <el-table-column label="积分比例（每消耗：获得）" width="400">
          <template #default="{ row, $index }">
            <div class="complex-ipt">
              <span>每</span>
              <div class="ipt-box">
                <el-input type="number" v-model.number="row.actions[0].value" :min="0" :max="999999" :maxlength="7" />
                <b>元</b>
              </div>
              <span class="ope-span">=></span>
              <span>得</span>
              <div class="ipt-box">
                <el-input type="number" v-model.number="row.actions[1].value" :min="0" :max="999999" :maxlength="7" />
                <b>积分</b>
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="80" fixed="right">
          <template #default="{ $index }">
            <el-button type="warning" link @click="handleDelete($index)" icon="Delete">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="addrule-btn">
        <el-button type="primary" link @click="handleAddRule"><i class="plusicon">+</i>添加阶梯规则</el-button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import groupFilterItem from '@/components/groupFilter/groupFilterItem.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propInfo?: object
  accountInfo?: object
  triggerId?: any
}>()

const init = () => {
  const rules = props.propInfo.vgrCaDsl?.filters[0]?.rules
  if (props.propInfo && rules) {
    const rule = props.propInfo.vgrCaDsl.filters[0]?.rules[1]?.rule || []
    showRuleTable.value = rule.map((x, i) => {
      return {
        // sortNo: i + 1,
        condition: x.condition,
        actions: x.actions.filter((item) => item.field !== 'sortNo')
      }
    })
    showRuleTable.value[0].condition.conditions.map((x) => {
      const findItem = subjectTriggerProperty.propertyFields.find((c) => c.metaCode == x.fqn) || {}
      showFieldsList.value.push(findItem)
    })
  }
}
const handleDelete = (idx) => {
  showRuleTable.value.splice(idx, 1)
}

// 阶梯规则
const showRuleTable = ref([])
const handleAddRule = () => {
  let newitem = {
    condition: { conditions: [], operator: 'and' },
    actions: [
      { field: 'numerator', value: '' },
      { field: 'denominator', value: '' }
    ]
  }
  if (showRuleTable.value.length) {
    newitem.condition = _.cloneDeep(showRuleTable.value[showRuleTable.value.length - 1].condition)
  }
  showRuleTable.value.push(newitem)
  setTimeout(async () => {
    if (showRuleTable.value.length == 1 && showFieldsList.value.length) {
      for (const x of showFieldsList.value) {
        ;(await refs['groupFilterRef0']) && refs['groupFilterRef0'].addFilterRow(x.metaCode)
      }
    }
  }, 100)
}
// 升级指标选择
const showFieldsList = ref([])
const tagOperator = ref('and')
const commandField = (item) => {
  const findItem = subjectTriggerProperty.propertyFields.find((x) => x.metaCode == item) || {}
  showFieldsList.value.push(findItem)

  showRuleTable.value.forEach((x, i) => {
    refs['groupFilterRef' + i].addFilterRow(findItem.metaCode)
  })
}
const delTag = (idx) => {
  showFieldsList.value.splice(idx, 1)
  showRuleTable.value.forEach((x, i) => {
    refs['groupFilterRef' + i].delFilterColum(idx)
  })
}
const changeRadio = () => {
  showRuleTable.value.forEach((x, i) => {
    refs['groupFilterRef' + i].setSwitch(tagOperator.value)
  })
}

// 组件 refs
const refs: any = reactive({})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}

const exportParam = () => {
  // 金额与积分均需大于 0，填 0 无业务意义且金额为 0 会除零（2026-09-15 测试反馈）
  for (const x of showRuleTable.value) {
    if (!Number(x.actions[0].value) || Number(x.actions[0].value) <= 0) {
      ElMessage.error('阶梯兑换比例的金额必须为大于 0 的数值！')
      return
    }
    if (!Number(x.actions[1].value) || Number(x.actions[1].value) <= 0) {
      ElMessage.error('阶梯兑换比例的积分必须为大于 0 的数值！')
      return
    }
  }
  const rule = showRuleTable.value.map((x, i) => {
    const filters = refs['groupFilterRef' + i].exportfilter()
    // x.actions = x.actions.filter((item) => item.field !== 'sortNo')
    // x.actions.push({ field: 'sortNo', value: i + 1 })
    return {
      // sortNo: i + 1,
      condition: filters,
      actions: x.actions
    }
  })
  return { name: '兑换比例', rule }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-level {
  h3 {
    display: flex;
    justify-content: space-between;
    span {
      font-size: 12px;
      font-weight: normal;
      padding: 2px 8px;
      background: #e5e7ed;
      color: #606266;
      border-radius: 5px;
    }
  }
  .fields-table {
    margin-top: 20px;
  }
  .addrule-btn {
    width: 100%;
    text-align: left;
    padding-top: 10px;
  }
}
.field-choice {
  display: flex;
  border: 1px solid #dcdfe6;
  background: #fafcff;
  margin-bottom: 15px;
  padding: 10px 10px;
  border-radius: 8px;
  .choice-l {
    flex: 1;
    .el-tag {
      margin-right: 10px;
      margin-bottom: 5px;
    }
  }
  .choice-r {
    flex-shrink: 0;
    width: 300px;
    border-left: 1px solid #dcdfe6;
    padding-left: 10px;
  }
  p {
    color: #909399;
    margin-bottom: 10px;
  }
}
.complex-ipt {
  display: flex;
  align-items: center;
  .el-input {
    width: 100px;
    margin: 0 10px;
  }
  span {
    color: #606266;
  }
  .ope-span {
    border-left: 1px solid #dcdfe6;
    border-right: 1px solid #dcdfe6;
    margin: 0 10px;
    padding: 0 10px;
  }
}
</style>

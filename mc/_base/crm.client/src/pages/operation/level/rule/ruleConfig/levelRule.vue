<template>
  <div class="rule-level">
    <h3>升级规则</h3>
    <div class="fields-table">
      <div class="field-choice">
        <div class="choice-l">
          <p>升级指标选择</p>
          <div>
            <el-tag :key="tag" v-for="(tag, index) in showFieldsList" :closable="!isDisabled" @close="delTag(index)">
              {{ tag && tag.fieldName && tag.fieldName[getLocalesKey()] }}
            </el-tag>

            <el-dropdown @command="commandField" v-if="!isDisabled">
              <el-button type="text" style="border: none; line-height: 24px; height: 24px"><i class="plusicon">+</i>添加指标</el-button>
              <template #dropdown>
                <el-dropdown-menu style="max-height: 200px">
                  <el-dropdown-item v-for="item in subjectProperty.propertyFields" :command="item.metaCode" :disabled="showFieldsList.find((x) => x.metaCode == item.metaCode)">{{ item.fieldName[getLocalesKey()] }}</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </div>
        <div class="choice-r">
          <p>指标关系</p>
          <div>
            <el-radio v-model="tagOperator" label="and" :disabled="isDisabled" @change="changeRadio">且（满足所有）</el-radio>
            <el-radio v-model="tagOperator" label="or" :disabled="isDisabled" @change="changeRadio">或（满足任一）</el-radio>
          </div>
        </div>
      </div>
      <el-table :data="showRuleTable" border>
        <el-table-column type="index" label="序号" width="60"> </el-table-column>
        <el-table-column label="当前等级" width="200">
          <template v-slot="scope">
            <el-select v-model="scope.row.actions[0].value" placeholder="请选择当前等级" clearable :disabled="isDisabled">
              <el-option v-for="item in tierLevelList.filter((x) => (targetLevel && targetLevel.cardLevel ? x.tlcCardLevel < targetLevel.cardLevel : x))" :label="item.tlcTitle" :value="item.levelId" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="目标等级" width="200" v-if="!targetLevel">
          <template v-slot="scope">
            <div style="display: flex; align-items: center">
              <el-icon style="margin-right: 10px"><Right /></el-icon>
              <el-select v-model="scope.row.actions[1].value" placeholder="请选择目标等级" clearable :disabled="isDisabled">
                <el-option v-for="item in tierLevelList" :label="item.tlcTitle" :value="item.levelId" />
              </el-select>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="" min-width="400">
          <template #default="{ row, $index }">
            <groupFilterItem
              :ref="(el: any) => setRef(el, 'groupFilterRef' + $index)"
              :propertyFields="(subjectProperty && subjectProperty.propertyFields) || []"
              :isDisabled="isDisabled"
              :triggerId="triggerId"
              :groupItem="row.condition"
              filterType="levelrule"
            />
          </template>
        </el-table-column>
        <el-table-column label="等级有效期" width="300">
          <template #default="{ row, $index }">
            <div class="radio-item">
              <el-radio v-model="row.expireTime.mode" label="RELATIVE" :disabled="isDisabled">相对时间有效</el-radio>
              <dateTime v-if="row.expireTime.mode == 'RELATIVE'" :propItem="row.expireTime" :config="{ timeType: 'relative', isPassTimeSelect: false, isDisabled: isDisabled }" @change-time="(v) => changeTime(v, $index)" />
            </div>
            <div class="radio-item">
              <el-radio v-model="row.expireTime.mode" label="PERMANENT_EFFECT" :disabled="isDisabled">永久有效</el-radio>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" fixed="right" v-if="!isDisabled">
          <template #default="{ $index }">
            <el-button type="danger" link @click="handleDelete($index)" icon="Delete">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="addrule-btn" v-if="!isDisabled">
        <el-button type="primary" link @click="handleAddRule"><i class="plusicon">+</i>添加新阶梯</el-button>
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
import dateTime from '@/components/dateTime/index.vue'
import { queryTierLevelList } from '@/api/operation/level'
import storGlobal from '@/stores'
const globalStore = storGlobal()

let subjectProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  isDisabled?: boolean
  ruleType?: string
  propInfo?: object
  accountInfo?: object
  targetLevel?: any
  triggerId?: any
}>()

// fields 列表
const eventFields = ref([])
const init = () => {
  if (subjectProperty && subjectProperty.propertyFields) {
    eventFields.value = subjectProperty.propertyFields
  }

  const propCondition = props.propInfo && (props.ruleType == 'basicRule' ? props.propInfo.condition : props.propInfo.tucAction)
  if (propCondition) {
    const rule = propCondition.filters[0].rules[0].rule
    const expireTimeDsl = props.ruleType == 'basicRule' ? props.propInfo.expireTimeDsl : props.propInfo.tucExpireTimeDsl
    showRuleTable.value = rule.map((x, i) => {
      return {
        sortNo: i + 1,
        condition: x.condition,
        actions: x.actions.filter((item) => item.field !== 'sortNo'),
        expireTime: expireTimeDsl[i].vecExpireTimeDsl
      }
    })
    if (showRuleTable.value[0]) {
      showRuleTable.value[0].condition.conditions.map((x) => {
        const findItem = subjectProperty.propertyFields.find((c) => c.metaCode == x.fqn) || {}
        showFieldsList.value.push(findItem)
      })
    }
    if (rule[0] && rule[0].condition) {
      tagOperator.value = rule[0] && rule[0].condition.operator
    }
  }
}
const handleDelete = (idx) => {
  showRuleTable.value.splice(idx, 1)
}

// 阶梯规则
const tierLevelList = ref([])
const showRuleTable = ref([])
const handleAddRule = () => {
  let newitem = {
    sortNo: '',
    condition: { conditions: [], operator: 'and' },
    actions: [
      { field: 'source', value: '' },
      { field: 'target', value: props.targetLevel ? props.targetLevel.levelId : '' },
      { field: 'sortNo', value: '' }
    ],
    expireTime: { mode: 'PERMANENT_EFFECT' }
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
const changeTime = (item, idx) => {
  showRuleTable.value[idx].expireTime.defines = item
}
// 升级指标选择
const showFieldsList = ref([])
const tagOperator = ref('and')
const commandField = (item) => {
  const findItem = subjectProperty.propertyFields.find((x) => x.metaCode == item) || {}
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
  // 提交前校验（与后端 validateTierUpgradeConfig 语义一致）
  if (props.ruleType === 'rule' && !showRuleTable.value.length) {
    ElMessage.error('请至少添加一条升级规则')
    return
  }
  const levelCardMap = new Map(tierLevelList.value.map((x) => [String(x.levelId), Number(x.tlcCardLevel)]))
  const pairs = new Set()
  for (let i = 0; i < showRuleTable.value.length; i++) {
    const row = showRuleTable.value[i]
    const sourceValue = row.actions && row.actions.find((a) => a.field === 'source') && row.actions.find((a) => a.field === 'source').value
    const targetValue = row.actions && row.actions.find((a) => a.field === 'target') && row.actions.find((a) => a.field === 'target').value
    if (!sourceValue) {
      ElMessage.error(`升级规则第${i + 1}行：请选择当前等级`)
      return
    }
    // 特殊规则模式额外校验目标等级（基础规则模式的目标等级固定，由页面约束）
    if (props.ruleType === 'rule') {
      if (!targetValue) {
        ElMessage.error(`升级规则第${i + 1}行：请选择目标等级`)
        return
      }
      if (String(sourceValue) === String(targetValue)) {
        ElMessage.error(`升级规则第${i + 1}行：当前等级不能与目标等级相同`)
        return
      }
      const sourceCard = levelCardMap.get(String(sourceValue))
      const targetCard = levelCardMap.get(String(targetValue))
      if (sourceCard !== undefined && targetCard !== undefined && targetCard <= sourceCard) {
        ElMessage.error(`升级规则第${i + 1}行：目标等级必须比当前等级级别高`)
        return
      }
      const pairKey = `${sourceValue}->${targetValue}`
      if (pairs.has(pairKey)) {
        ElMessage.error(`升级条件重复设置：第${i + 1}行的当前等级到目标等级组合与前面重复`)
        return
      }
      pairs.add(pairKey)
    }
    // 所有模式：选择相对时间有效时必须设置有效期时长
    if (row.expireTime && row.expireTime.mode === 'RELATIVE' && (!row.expireTime.defines || !row.expireTime.defines.length)) {
      ElMessage.error(`升级规则第${i + 1}行：选择了相对时间有效，请设置有效期时长`)
      return
    }
  }
  const rule = showRuleTable.value.map((x, i) => {
    const filters = refs['groupFilterRef' + i].exportfilter()
    x.actions = x.actions.filter((item) => item.field !== 'sortNo')
    x.actions.push({ field: 'sortNo', value: i + 1 })
    return {
      sortNo: i + 1,
      condition: filters,
      actions: x.actions
    }
  })
  const tucExpireTimeDsl = showRuleTable.value.map((x, i) => {
    return {
      sortNo: i + 1,
      vecExpireTimeDsl: {
        mode: x.expireTime.mode,
        type: 1,
        defines: x.expireTime.defines
      }
    }
  })
  return {
    tucAction: {
      filters: [
        {
          operator: 'and',
          rules: [{ name: '升级规则', rule }]
        }
      ]
    },
    tucExpireTimeDsl: tucExpireTimeDsl
  }
}

onMounted(async () => {
  if (!props.accountInfo) {
    init()
    return
  }
  const param = {
    pageIndex: 1,
    pageSize: 1000,
    progId: (props.accountInfo as any).progId || (props.accountInfo as any).parentId || (props.accountInfo as any).id,
    tierSettingId: (props.accountInfo as any).id
  }
  const response: any = await globalStore.getQueryTierLevelList(param)
  tierLevelList.value = response?.data.filter((x: any) => x.bizStatus == 1) || []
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
    text-align: center;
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
</style>

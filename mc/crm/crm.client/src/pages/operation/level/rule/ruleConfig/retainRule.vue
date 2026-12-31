<template>
  <div class="retain-rule">
    <!-- 最低等级：只展示保级规则 + 等级有效期 -->
    <template v-if="isLowest">
      <div class="section-title">
        <el-icon class="section-icon retain-icon"><GoldMedal /></el-icon>保级规则
      </div>
      <div class="lowest-tip">最低等级到期后，无需设置保级条件，需设置等级有效期。</div>
      <div class="expire-row" style="width: 400px">
        <span class="expire-label">等级有效期</span>
        <dateTime :propItem="lowestExpire" :config="{ timeType: 'relative', isPassTimeSelect: false, isDisabled: isDisabled }" @change-time="(v) => (lowestExpire.defines = v)" />
      </div>
    </template>

    <!-- 其他等级：保级规则 + 降级规则 -->
    <template v-else>
      <!-- 保级规则 -->
      <div class="sub-section">
        <div class="section-title">
          <el-icon class="section-icon retain-icon"><GoldMedal /></el-icon>保级规则
        </div>
        <div class="fields-table">
          <div class="field-choice">
            <div class="choice-l">
              <p>保级指标选择</p>
              <div>
                <el-tag v-for="(tag, index) in showFieldsList" :key="index" :closable="!isDisabled" @close="delTag(index)">
                  {{ tag.fieldName && tag.fieldName[getLocalesKey()] }}
                </el-tag>
                <el-dropdown @command="commandField" v-if="!isDisabled">
                  <el-button type="text" style="border: none; line-height: 24px; height: 24px"> <i class="plusicon">+</i>添加指标 </el-button>
                  <template #dropdown>
                    <el-dropdown-menu style="max-height: 200px">
                      <el-dropdown-item v-for="item in subjectProperty.propertyFields" :key="item.metaCode" :command="item.metaCode" :disabled="!!showFieldsList.find((x) => x.metaCode === item.metaCode)">
                        {{ item.fieldName && item.fieldName[getLocalesKey()] }}
                      </el-dropdown-item>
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

          <el-table :data="retainRuleTable" border>
            <el-table-column type="index" label="序号" width="60" />
            <el-table-column label="" min-width="400">
              <template #default="{ row, $index: idx }">
                <groupFilterItem :ref="(el: any) => setRef(el, 'retainFilterRef' + idx)" :isDisabled="isDisabled" :propertyFields="subjectProperty.propertyFields" :groupItem="row.condition" filterType="levelrule" />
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
                <el-button type="warning" link icon="Delete" @click="handleDeleteRetain($index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>

          <div class="addrule-btn" v-if="!isDisabled">
            <el-button type="primary" link @click="handleAddRetain"><i class="plusicon">+</i>添加新阶梯</el-button>
          </div>
        </div>
      </div>

      <!-- 降级规则 -->
      <div class="sub-section">
        <div class="section-title">
          <el-icon class="section-icon downgrade-icon"><Bottom /></el-icon>降级规则（若保级失败）
        </div>
        <div class="downgrade-config">
          <div class="handle-row">
            <span class="handle-label">处理方式</span>
            <el-radio-group v-model="downgradeType" class="downgrade-radio-group" :disabled="isDisabled">
              <el-radio label="DIRECT_DOWNGRADE">直接降级</el-radio>
              <el-radio label="NEXT_LEVEL_CHECK">执行下一级保级规则计算</el-radio>
            </el-radio-group>
          </div>

          <!-- 直接降级：目标等级 + 降级后有效期 -->
          <div v-if="downgradeType === 'DIRECT_DOWNGRADE'" class="direct-downgrade">
            <div class="form-row">
              <span class="form-label">降级至目标等级</span>
              <el-select v-model="directDowngrade.downgradeTargetLevelId" placeholder="请选择目标等级" clearable style="width: 200px" :disabled="isDisabled">
                <el-option v-for="item in lowerLevels" :key="item.levelId" :label="item.levelTitle" :value="item.levelId" />
              </el-select>
            </div>
            <div class="form-row" style="width: 400px">
              <span class="form-label">降级后有效期</span>
              <dateTime :propItem="directDowngrade.expireValue" :config="{ timeType: 'relative', isPassTimeSelect: false, isDisabled: isDisabled }" @change-time="(v) => (directDowngrade.expireValue.defines = v)" style="max-width: 400px" />
            </div>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, reactive } from 'vue'
import _ from 'lodash'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import groupFilterItem from '@/components/groupFilter/groupFilterItem.vue'
import dateTime from '@/components/dateTime/index.vue'
import storGlobal from '@/stores'

const globalStore = storGlobal()
let subjectProperty = globalStore.subjectTriggerProperty

const props = defineProps<{
  isDisabled?: boolean
  isLowest?: boolean
  currentLevelIndex?: number
  tierLevelList?: any[]
  propInfo?: any
}>()

// 当前等级以下的等级列表（可降级目标）
const lowerLevels = computed(() => {
  if (!props.tierLevelList || props.currentLevelIndex === undefined) return []
  return props.tierLevelList.slice(0, props.currentLevelIndex)
})

// 最低等级有效期
const lowestExpire = ref({ mode: 'RELATIVE', type: 1 })

// 保级规则表格
const retainRuleTable = ref<any[]>([])
const showFieldsList = ref<any[]>([])
const tagOperator = ref('and')

const refs: any = reactive({})
const setRef = (el: any, key: string) => {
  if (el) refs[key] = el
}

const init = () => {
  if (props.propInfo && props.propInfo.condition) {
    const rule = props.propInfo.condition.filters[0].rules[0].rule
    const expireTimeDsl = props.propInfo.retentionExpireTimeDsl
    retainRuleTable.value = rule.map((x, i) => {
      return {
        sortNo: i + 1,
        condition: x.condition,
        actions: x.actions.filter((item) => item.field !== 'sortNo'),
        expireTime: expireTimeDsl[i].vecExpireTimeDsl
      }
    })
    if (retainRuleTable.value[0]) {
      retainRuleTable.value[0].condition.conditions.map((x) => {
        const findItem = (subjectProperty.propertyFields && subjectProperty.propertyFields.find((c) => c.metaCode == x.fqn)) || {}
        showFieldsList.value.push(findItem)
      })
    }
    directDowngrade.value.expireValue = props.propInfo.downgradeExpireTimeDsl || { mode: 'RELATIVE', type: 1 }

    directDowngrade.value.downgradeTargetLevelId = props.propInfo.downgradeTargetLevelId
    downgradeType.value = props.propInfo.downgradeType
  } else if (props.propInfo && props.propInfo.retentionExpireTimeDsl) {
    lowestExpire.value = (props.propInfo.retentionExpireTimeDsl[0] && props.propInfo.retentionExpireTimeDsl[0].vecExpireTimeDsl) || { mode: 'RELATIVE', type: 1 }
  }
}

const handleAddRetain = () => {
  let newitem = {
    sortNo: '',
    condition: { conditions: [], operator: 'and' },
    actions: [],
    expireTime: { mode: 'PERMANENT_EFFECT' }
  }
  if (retainRuleTable.value.length) {
    newitem.condition = _.cloneDeep(retainRuleTable.value[retainRuleTable.value.length - 1].condition)
  }
  retainRuleTable.value.push(newitem)
  setTimeout(async () => {
    if (retainRuleTable.value.length == 1 && showFieldsList.value.length) {
      const rowIdx = retainRuleTable.value.length - 1
      for (const x of showFieldsList.value) {
        await refs['retainFilterRef' + rowIdx]?.addFilterRow(x.metaCode)
      }
    }
  }, 100)
}

const handleDeleteRetain = (idx: number) => {
  retainRuleTable.value.splice(idx, 1)
}

const commandField = (metaCode: string) => {
  const item = subjectProperty.propertyFields.find((x) => x.metaCode === metaCode)
  if (!item) return
  showFieldsList.value.push(item)
  retainRuleTable.value.forEach((_, i) => {
    refs['retainFilterRef' + i]?.addFilterRow(item.metaCode)
  })
}

const delTag = (idx: number) => {
  showFieldsList.value.splice(idx, 1)
  retainRuleTable.value.forEach((_, i) => {
    refs['retainFilterRef' + i]?.delFilterColum(idx)
  })
}

const changeRadio = () => {
  retainRuleTable.value.forEach((_, i) => {
    refs['retainFilterRef' + i]?.setSwitch(tagOperator.value)
  })
}

const changeTime = (item, idx: any) => {
  retainRuleTable.value[idx].expireTime.defines = item
}

// 降级规则
const downgradeType = ref<'DIRECT_DOWNGRADE' | 'NEXT_LEVEL_CHECK'>('DIRECT_DOWNGRADE')
const directDowngrade = ref({
  downgradeTargetLevelId: '',
  downgradeTargetCardLevel: '',
  downgradeTargetLevelTitle: '',
  expireValue: { mode: 'RELATIVE', type: 1 }
})

const getretainRules = () => {
  const rule = retainRuleTable.value.map((x, i) => {
    const filters = refs['retainFilterRef' + i].exportfilter()
    x.actions = x.actions.filter((item) => item.field !== 'sortNo')
    x.actions.push({ field: 'sortNo', value: i + 1 })
    return {
      sortNo: i + 1,
      condition: filters,
      actions: x.actions
    }
  })
  const tucExpireTimeDsl = retainRuleTable.value.map((x, i) => {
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
          rules: [{ name: '保级规则', rule }]
        }
      ]
    },
    tucExpireTimeDsl: tucExpireTimeDsl
  }
}

const exportParam = () => {
  const currentLevel = {
    currentLevelId: props.tierLevelList[props.currentLevelIndex].levelId,
    currentCardLevel: props.tierLevelList[props.currentLevelIndex].cardLevel,
    currentLevelTitle: props.tierLevelList[props.currentLevelIndex].levelTitle
  }
  if (props.isLowest) {
    // 最低等级有效期为相对时间，必须设置时长
    if (!lowestExpire.value.defines || !lowestExpire.value.defines.length) {
      ElMessage.error('请设置等级有效期时长')
      return
    }
    return {
      ...currentLevel,
      retentionExpireTimeDsl: [
        {
          sortNo: 1,
          vecExpireTimeDsl: {
            ...lowestExpire.value,
            type: 1
          }
        }
      ]
    }
  }
  // 保级规则阶梯行：选择相对时间有效时必须设置有效期时长
  for (let i = 0; i < retainRuleTable.value.length; i++) {
    const row = retainRuleTable.value[i]
    if (row.expireTime && row.expireTime.mode === 'RELATIVE' && (!row.expireTime.defines || !row.expireTime.defines.length)) {
      ElMessage.error(`保级规则第${i + 1}行：选择了相对时间有效，请设置有效期时长`)
      return
    }
  }
  // 直接降级模式：目标等级必选（后端无防御，空值会导致后续处理异常）；降级后有效期必须设置时长
  if (downgradeType.value === 'DIRECT_DOWNGRADE' && !directDowngrade.value.downgradeTargetLevelId) {
    ElMessage.error('请选择降级至目标等级')
    return
  }
  if (downgradeType.value === 'DIRECT_DOWNGRADE' && (!directDowngrade.value.expireValue.defines || !directDowngrade.value.expireValue.defines.length)) {
    ElMessage.error('请设置降级后有效期时长')
    return
  }
  const findLevel = lowerLevels.value.find((x) => x.levelId == directDowngrade.value.downgradeTargetLevelId)
  const retainRules = getretainRules()
  if (downgradeType.value === 'DIRECT_DOWNGRADE') {
    return {
      ...currentLevel,
      condition: retainRules.tucAction,
      retentionExpireTimeDsl: retainRules.tucExpireTimeDsl,
      downgradeType: downgradeType.value,
      downgradeTargetLevelId: findLevel.levelId,
      downgradeTargetCardLevel: findLevel.cardLevel,
      downgradeTargetLevelTitle: findLevel.levelTitle,
      downgradeExpireTimeDsl: directDowngrade.value.expireValue
    }
  } else {
    return {
      ...currentLevel,
      condition: retainRules.tucAction,
      retentionExpireTimeDsl: retainRules.tucExpireTimeDsl,
      downgradeType: downgradeType.value
    }
  }
}

onMounted(() => {
  init()
})
defineExpose({ exportParam })
</script>

<style scoped lang="scss">
.retain-rule {
  .section-title {
    display: flex;
    align-items: center;
    font-size: 14px;
    font-weight: 600;
    color: #303133;
    margin-bottom: 12px;

    .section-icon {
      margin-right: 6px;
      font-size: 15px;
    }

    .retain-icon {
      color: #67c23a;
    }

    .downgrade-icon {
      color: #e6a23c;
    }
  }

  .lowest-tip {
    color: #606266;
    font-size: 13px;
    margin-bottom: 14px;
  }

  .expire-row {
    display: flex;
    align-items: center;

    .expire-label {
      font-size: 13px;
      color: #606266;
      margin-right: 12px;
      white-space: nowrap;
    }
  }

  .sub-section {
    margin-bottom: 24px;

    &:last-child {
      margin-bottom: 0;
    }
  }

  .fields-table {
    .addrule-btn {
      width: 100%;
      text-align: center;
      padding-top: 10px;
      padding-bottom: 10px;
      border-bottom: 1px solid #ebeef5;
    }
  }

  .expire-inline {
    display: flex;
    align-items: center;
  }

  .downgrade-config {
    padding: 16px;
    border: 1px solid #dcdfe6;
    border-radius: 6px;
    background: #fafafa;

    .handle-row {
      display: flex;
      align-items: center;
      margin-bottom: 16px;

      .handle-label {
        font-size: 13px;
        color: #606266;
        width: 70px;
        flex-shrink: 0;
      }

      .downgrade-radio-group {
        display: flex;
        flex-direction: row;
        gap: 24px;
      }
    }

    .direct-downgrade {
      padding-left: 24px;
      display: flex;
      flex-direction: column;
      gap: 12px;

      .form-row {
        display: flex;
        align-items: center;

        .form-label {
          font-size: 13px;
          color: #606266;
          width: 110px;
          flex-shrink: 0;
        }
      }
    }
  }
}

.field-choice {
  display: flex;
  border: 1px solid #dcdfe6;
  background: #fafcff;
  margin-bottom: 15px;
  padding: 10px;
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

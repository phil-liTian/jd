<template>
  <!-- 条件组 -->
  <div class="group-filter-item">
    <div class="filtList" v-if="groupItem && groupItem.conditions && groupItem.conditions.length > 0" :style="{ 'margin-left': groupItem && groupItem.conditions.length > 1 ? '' : '-40px' }">
      <div class="qiebox" style="display: none" v-show="groupItem && groupItem.conditions && groupItem.conditions.length > 1">
        <div class="qieboxin">
          <span v-if="!(filterType || isDisabled)" @click="andSwitch" v-text="groupItem.operator == 'and' ? '且' : '或'"></span>
          <span v-if="filterType || isDisabled" v-text="groupItem.operator == 'and' ? '且' : '或'"></span>
        </div>
      </div>
      <template v-for="(row, rowidx) in groupItem.conditions" :key="rowidx">
        <div class="rowitem">
          <div class="colitem">
            <el-select v-model="row.fqn" placeholder="选择字段" style="width: 160px" @change="(val) => changeField(val, rowidx)" :disabled="filterType || isDisabled">
              <el-option v-for="fieldItem in propertyFields" :label="fieldItem.fieldName[getLocalesKey()]" :value="fieldItem.metaCode" />
            </el-select>
          </div>
          <el-select
            class="operator"
            v-model="row.operator"
            placeholder="请选择"
            @change="
              (val) => {
                operatorChange(val, rowidx)
              }
            "
            :disabled="isDisabled"
          >
            <el-option v-for="ope in row.availableComparisons" :key="ope.code" :label="ope.name[getLocalesKey()]" :value="ope.code"></el-option>
          </el-select>
          <filterComp :key="row.rowKey" :row="row" :isDisabled="isDisabled" />
          <!-- <extFilter :row="row" :rowidx="rowidx" :eventids="initeventid()" :enumsdata="initenums(row)" @changeitem="(i, item) => changeitem(groupidx, i, item)"></extFilter> -->

          <span class="filt-unit" v-if="row.unit">{{ row.unit }}</span>
          <el-icon v-if="!filterType"><Close @click="delFilterColum(rowidx)" /></el-icon>
        </div>
        <div class="rowitem" v-if="row.subjectType == 3 && row.requestParams && row.requestParams.find((x) => !x.paramFQN)" style="margin-bottom: 10px">
          <label style="color: #606266; line-height: 32px">入参：</label>
          <ul>
            <li v-for="(pam, pamidx) in row.requestParams" v-show="!pam.paramFQN" :key="pam.paramName" style="margin-bottom: 10px">
              <el-button style="width: 150px">{{ pam.paramDesc }}</el-button>
              <i style="margin: 0 10px; color: #606266">=></i>

              <el-select v-model="row.targets[pamidx].inputFqn" placeholder="选择字段" style="width: 150px" @change="(val) => changeField2(val, rowidx, pamidx)" :disabled="filterType || isDisabled">
                <el-option v-for="fieldItem in propertyFields.filter((x) => x.fieldType == pam.paramType && x.subjectType != 3)" :label="fieldItem.fieldName[getLocalesKey()]" :value="fieldItem.metaCode" />
              </el-select>
            </li>
          </ul>
        </div>
      </template>
    </div>
    <div v-if="isDisabled && !(groupItem && groupItem.conditions && groupItem.conditions.length)" style="color: #909399">暂无数据</div>
    <el-button v-if="!(filterType || isDisabled)" class="addbtn" type="primary" link @click="addFilterRow()" :style="{ 'margin-left': groupItem && groupItem.conditions.length > 1 ? '' : '-40px' }"
      ><i class="plusicon">+</i>添加条件</el-button
    >
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { getLocalesKey } from '@/i18n'
import filterComp from './filter/index.vue'
import filterJS from './filter'
import { postClyMateGetMetricsParam } from '@/api/operation/account'
import storGlobal from '@/stores'

const globalStore = storGlobal()
let subjectProperty = _.cloneDeep(globalStore.subjectTriggerProperty)

const props = defineProps<{
  isDisabled?: any
  propertyFields: any
  groupItem: any
  filterType?: any
  triggerId?: any
}>()
const emit = defineEmits([''])

const groupItem = ref(props.groupItem)

const init = () => {
  if (!groupItem.value) {
    groupItem.value = {
      operator: 'and',
      conditions: []
    }
  } else {
    groupItem.value.conditions.forEach((x, i) => {
      const metaCode = x.fqn || x.metaCode
      changeField(metaCode, i, x)
    })
  }
}

const andSwitch = () => {
  if (groupItem.value.operator == 'and') {
    groupItem.value.operator = 'or'
  } else {
    groupItem.value.operator = 'and'
  }
}
const setSwitch = (item) => {
  groupItem.value.operator = item
}

const changeField = async (metaCode, idx, item) => {
  let rowlist = filterJS.getFilterItem({ propertyFields: props.propertyFields, metaCode, item })
  if (rowlist && rowlist.subjectType == 3) {
    const getParam = await postClyMateGetMetricsParam({ interfaceId: rowlist.metricsInterfaceId, progId: subjectProperty.progId, triggerId: props.triggerId })
    const { requestParams, responseParams, interfaceId } = getParam.data
    rowlist.requestParams = rowlist.requestParams || requestParams
    rowlist.path = rowlist.path || interfaceId
    rowlist.name = rowlist.name || interfaceId
    rowlist.outputParam = rowlist.outputParam || (responseParams[0] && responseParams[0].paramName)
    rowlist.targets =
      rowlist.targets ||
      rowlist.requestParams.map((x) => {
        return {
          paramFQN: x.paramFQN, // 临时显示 提交参数时去掉
          inputParam: x.paramName,
          inputFqn: x.paramFQN,
          inputDataType: x.paramType ? (typeof x.paramType == 'string' ? x.paramType : filterJS.fieldEnums[x.paramType]) : ''
        }
      })
  }
  groupItem.value.conditions[idx] = rowlist
}

const changeField2 = (metaCode, idx, pamidx, item) => {
  groupItem.value.conditions[idx].targets[pamidx].inputFqn = metaCode
}

const operatorChange = (val, rowidx) => {
  groupItem.value.conditions[rowidx].values = []
  groupItem.value.conditions[rowidx].rowKey++
}

const addFilterRow = async (metaCode) => {
  const rowlist = filterJS.getFilterItem({ propertyFields: props.propertyFields, metaCode })
  if (rowlist && rowlist.subjectType == 3) {
    const getParam = await postClyMateGetMetricsParam({ interfaceId: rowlist.metricsInterfaceId, progId: subjectProperty.progId, triggerId: props.triggerId })
    const { requestParams, responseParams, interfaceId } = getParam.data
    rowlist.requestParams = rowlist.requestParams || requestParams
    rowlist.path = rowlist.path || interfaceId
    rowlist.name = rowlist.name || interfaceId
    rowlist.outputParam = rowlist.outputParam || (responseParams[0] && responseParams[0].paramName)
    rowlist.targets =
      rowlist.targets ||
      rowlist.requestParams.map((x) => {
        return {
          paramFQN: x.paramFQN, // 临时显示 提交参数时去掉
          inputParam: x.paramName,
          inputFqn: x.paramFQN,
          inputDataType: x.paramType ? (typeof x.paramType == 'string' ? x.paramType : filterJS.fieldEnums[x.paramType]) : ''
        }
      })
  }
  groupItem.value.conditions.push(rowlist)
  // emit('eventchange', showFilter.value)
}
const delFilterColum = (idx) => {
  groupItem.value.conditions.splice(idx, 1)
}

const exportfilter = () => {
  const conditions =
    groupItem.value &&
    groupItem.value.conditions.map((x) => {
      let outputParam = {}
      if (x.subjectType == 3) {
        outputParam = {
          name: x.name,
          path: x.path,
          outputParam: x.outputParam,
          targets: x.targets.map((t) => {
            return {
              inputParam: t.inputParam,
              inputFqn: t.inputFqn,
              inputDataType: t.inputDataType
            }
          })
        }
      }
      return {
        fqn: x.fqn,
        dataType: x.dataType,
        operator: x.operator,
        values: x.values,
        ...outputParam
      }
    })
  return conditions && conditions.length
    ? {
        operator: groupItem.value.operator,
        conditions
      }
    : null
}

onMounted(() => {
  init()
})

defineExpose({ exportfilter, addFilterRow, delFilterColum, andSwitch, setSwitch })
</script>
<style lang="scss" scoped>
.group-filter-item {
  height: auto;
  width: 100%;
  margin-left: 40px;
  padding: 10px;
  .qiebox {
    width: 30px;
    height: 100%;
    position: absolute;
    box-sizing: border-box;
    top: 0;
    left: -25px;
    .qieboxin {
      width: 100%;
      height: 100%;
      border-left: 1px solid #e9ecef;
      span {
        width: 30px;
        height: 30px;
        display: inline-block;
        text-align: center;
        line-height: 30px;
        font-size: 12px;
        background: #efefef;
        border: 1px solid #e9ecef;
        position: absolute;
        top: 50%;
        left: -15px;
        margin-top: -15px;
        cursor: pointer;
      }
    }
  }
  .filtList {
    position: relative;
    .rowitem {
      margin: 5px 0;
      display: flex;
      flex-wrap: wrap;
      .colitem {
        margin-right: 10px;
        margin-bottom: 10px;
      }
      .operator {
        width: 120px;
        margin-right: 10px;
      }
      .el-select {
        flex-shrink: 0;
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

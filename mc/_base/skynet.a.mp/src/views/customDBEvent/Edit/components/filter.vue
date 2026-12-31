<template>
  <div class="nodefilter" :class="{ hasqiefilter: showFilter.length > 1 }">
    <div class="filter">
      <div class="filterBox">
        <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
          <div class="qieboxin">
            <span @click="andSwitch" v-text="andText == 'AND' ? '且' : '或'"></span>
          </div>
        </div>
        <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '-24px' }">
          <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="rowidx">
            <div class="colitem">
              <el-button class="groupshowname" :class="{ noname: !(row.left && row.left.showname) }" @click="editformula(rowidx, 'left')">
                <DataTypeIcon v-if="row.left && row.left.dataType" :type="typeToNumber[row.left.dataType]" />
                {{ (row.left && row.left.showname) || '请选择'
                }}<el-icon class="el-icon--right">
                  <Edit />
                </el-icon>
              </el-button>
            </div>
            <template v-if="row.left && row.left.showname">
              <el-select class="operator" v-model="row.operator" placeholder="请选择" @change="(item) => opechange(item, row)">
                <el-option v-for="ope in row.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
              </el-select>
              <div v-if="row.quantity" class="colitem">
                <el-button class="groupshowname" :class="{ noname: !(row.right && row.right.showname) }" @click="editformula(rowidx, 'right')">
                  <DataTypeIcon v-if="row.right && row.right.dataType" :type="typeToNumber[row.right.dataType]" />
                  {{ (row.right && row.right.showname) || '请选择'
                  }}<el-icon class="el-icon--right">
                    <Edit />
                  </el-icon>
                </el-button>
              </div>
            </template>
            <el-icon size="18" @click="delFilterColum(rowidx)">
              <Close />
            </el-icon>
          </div>
        </div>
      </div>
      <el-button class="addbtn" type="text" @click="addFilterRow"> <i class="plusicon">+</i>添加条件 </el-button>
    </div>
  </div>
  <!-- 字段编辑 -->
  <formula
    v-if="formulaVisible"
    :formulaopts="formulaopts"
    :propdata="formulapropdata"
    :fieldsdata="fieldsdata"
    :visible="formulaVisible"
    @cancel="formulaVisible = false"
    @submitField="submitField" />
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted, nextTick, inject } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import formula from './formula.vue'
import DataTypeIcon from '@/views/Event/dataTypeIcon.vue'
import dataTypes from '@/scripts/dataType'
const store = useStore()
const typeToNumber = dataTypes.typeToNumber

const props = defineProps<{
  propdata: Array<{}>
  filterdata: any
}>()
// 元数据
let operatordata = store.state.etloperator
let dbdatasourceData = store.state.dbdatasourceData
let instanceTables: any = ref({})
dbdatasourceData.forEach((x: any) => {
  x.children &&
    x.children.forEach((c: any) => {
      c.children &&
        c.children.forEach((t: any) => {
          instanceTables[t.value] = t
        })
    })
})

let andText = ref('AND')
let showFilter: any = ref([])

const andSwitch = () => {
  if (andText.value == 'AND') {
    andText.value = 'OR'
  } else {
    andText.value = 'AND'
  }
}
const addFilterRow = () => {
  let first = {
    left: null,
    right: null,
  }

  showFilter.value.push(first)
}
const initFilter = () => {
  if (props.filterdata && props.filterdata.filter) {
    andText.value = props.filterdata.filter.combineType || 'AND'
    props.filterdata.filter.conditions.forEach((x) => {
      if (x.left && x.left.dataType) {
        const findope = operatordata.filter((op: any) => {
          return op.dataTypes.includes(x.left.dataType)
        })[0]
        const ope = (findope && findope.modes) || []
        let operators = _.cloneDeep(ope[0].operators)
        x['operators'] = operators
        const findoperator = operators.find((op: any) => op.code === x.operator)
        x['quantity'] = findoperator.quantity
      }
      showFilter.value.push(x)
    })
  }
}

const delFilterColum = (rowidx: number) => {
  showFilter.value.splice(rowidx, 1)
}
let formulaVisible = ref(false)
let formulapropdata = ref()
let formulaopts = ref({})
let fieldsdata = ref([])
const editformula = (rowidx: number, leftOrrRight: string) => {
  fieldsdata.value = props.propdata
  formulaopts.value = {
    rowidx,
    leftOrrRight,
  }
  formulapropdata.value = showFilter.value[rowidx][leftOrrRight]
  formulaVisible.value = true
}

const submitField = (item: any) => {
  const { rowidx, leftOrrRight } = item.formulaopts
  let filterItem = showFilter.value[rowidx]
  filterItem[leftOrrRight] = item.formulaValue
  if (leftOrrRight === 'left') {
    const findope = operatordata.filter((x: any) => {
      return x.dataTypes.includes(item.formulaValue.dataType)
    })[0]
    const ope = (findope && findope.modes) || []
    let operators = _.cloneDeep(ope[0].operators)
    filterItem['dataType'] = item.formulaValue.dataType
    if (filterItem.dataType == 'Date') {
      filterItem.dataOperators = ope
      filterItem['operators'] = operators
    } else {
      filterItem['operators'] = operators
    }
    filterItem.quantity = operators[0].quantity
    filterItem.operator = operators[0].code
  }
  if (leftOrrRight === 'right') {
  }
}
const opechange = (item: any, row: any) => {
  const findope = row.operators.find((x) => x.code === item)
  row['quantity'] = findope.quantity
}

const exportparam = () => {
  const conditions = showFilter.value.map((x: any) => {
    const left =
      x.left && x.left.showname
        ? {
            alias: x.left.alias,
            dataType: x.left.dataType,
            name: x.left.name,
            expr: x.left.expr,
          }
        : null
    const right =
      x.right && x.right.showname
        ? {
            alias: x.right.alias,
            dataType: x.right.dataType,
            name: x.right.name,
            expr: x.right.expr,
          }
        : null
    return {
      left,
      right,
      operator: x.operator,
    }
  })
  const param = {
    combineType: andText.value,
    conditions,
  }
  return param
}
defineExpose({ exportparam })

onMounted(() => {
  initFilter()
})
window.onresize = function () {}
</script>

<style lang="scss">
@import '@/assets/style/pages/filterCom.scss';
</style>
<style lang="scss" scoped>
.nodefilter {
  padding-left: 40px;
  .groupshowname {
    &:hover {
      .el-icon {
        color: #5f99ff;
      }
    }
  }
  .groupshowname.noname {
    color: #ccc;
    &:hover {
      color: #ccc !important;
    }
  }
}
</style>

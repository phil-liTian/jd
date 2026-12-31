<template>
  <div class="filter">
    <div class="filterBox">
      <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
        <div class="qieboxin">
          <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'" />
        </div>
      </div>
      <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '' }">
        <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="row.id">
          <div class="colitem">
            <el-popover popper-class="grouppopover" placement="right" :width="660" trigger="click" @show="popshow(rowidx)" @hide="pophide(rowidx)">
              <div class="filterpop-main">
                <filterPopper
                  v-if="row.popVisible"
                  :groupdata="groupData"
                  @change-filtermame="changeFilterName"
                  :rowindex="rowidx"
                  :filterTemp="showFilter"
                  :operator="activeOperator" />
              </div>
              <template #reference>
                <el-button class="groupshowname" placeholder="请选择">
                  {{ row.showname }}
                  <el-icon>
                    <CaretBottom />
                  </el-icon>
                </el-button>
              </template>
            </el-popover>
          </div>
          <extFilter :row="row" :rowidx="rowidx" :operator="activeOperator" :enumsdata="initenums(row)" @changeitem="(idx, item) => changeitem(idx, item)" />
          <span class="filt-unit" v-if="row.unit">{{ row.unit }}</span>
          <el-icon class="color_hign" @click="delFilterColum(rowidx)">
            <Close />
          </el-icon>
        </div>
      </div>
    </div>
    <el-button class="addbtn" type="text" @click="addFilterRow"> <i class="plusicon">+</i>添加条件 </el-button>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import filterPopper from './filterPopper.vue'
import { extFilterv3 as extFilter, commlogicjs } from '@mcmidend/bi-common-v3'
import commonJS from './common'
const store = useStore()
const props = defineProps<{
  paramfilter: object
  eventlist: Array<{}>
  enumsdata: Array<{}>
}>()

// 初始数据
let showFilter: any = ref([])
let groupData: any = ref([])
let activeMeta = store.state.activeeventMetadata
let activeOperator = store.state.activeOperator
let allEvent = ref([])
activeMeta.forEach((x: any) => {
  allEvent.value = allEvent.value.concat(x.events)
})
const findEvent: any = allEvent.value.find((x: any) => x.code === props.paramfilter.code)
groupData.value = commonJS.getgroupData(findEvent, props.paramfilter)

// 切换
let andText = ref('or')
const andSwitch = () => {
  if (andText.value == 'and') {
    andText.value = 'or'
  } else {
    andText.value = 'and'
  }
}
// 初始渲染
const addProper = (item?: any) => {
  const findfirst = item
    ? groupData.value[0].child[0].properties.find((x) => x.code === item.code) || groupData.value[0].child[1].properties.find((x) => x.code === item.code)
    : groupData.value[0].child[0].properties[0]

  let first: any = _.cloneDeep(findfirst)
  const findope = activeOperator.find((x) => {
    return x.dataTypes.includes(first.dataType)
  })
  if (!findope) {
    ElMessage.error('没有当前字段类型')
    return
  }
  const modes = findope.modes
  const findmode = item ? modes.find((x) => x.modeCode === item.mode) : modes[0]
  let operator = _.cloneDeep(findmode.operators)
  if (first.dataType == 'Date') {
    first.dataOperators = modes
    first.operators = operator
  } else {
    first.operators = operator
  }
  const findoperator = item ? operator.find((x) => x.code === item.operator) : operator[0]
  first['modeCode'] = findmode.modeCode
  first['operator'] = findoperator.code
  first['canAutoComplete'] = findoperator.canAutoComplete
  first['canMultiple'] = findoperator.canMultiple
  first['quantity'] = findoperator.quantity
  first['values'] = (item && item.values) || []
  first['tags'] = []
  first.showname = first.name

  let vals = []
  if (item) {
    if (first.operator == 'day_inrange') {
      item.values.forEach((va: any) => {
        let list1 = typeof va == 'string' ? [va.substring(0, 2), va.substring(2, 4)] : []
        vals.push(list1)
      })
    } else {
      vals = item.values
    }
  }
  // 如果是枚举属性 从枚举列表查找是否有对应code 组成 enumsvalues
  if (first.enums && first.enums.length > 0) {
    const enumsDatas = commlogicjs.initEnumsData(first.enums, props.enumsdata)
    let enumsvals = _.cloneDeep(vals)
    const newvals = vals.map((val: any, validx: number) => {
      const findval = enumsDatas.find((fd: { code: string }) => {
        const fdcodes = fd.code.split(',')
        return fdcodes.includes(val)
      })
      if (findval) {
        enumsvals[validx] = findval.code
        return findval.nameCN
      } else {
        return val
      }
    })
    first['enumsvalues'] = enumsvals
    first['values'] = newvals
  } else {
    first['values'] = vals
  }

  showFilter.value.push(first)
}
const initFilterRow = () => {
  const filter = props.paramfilter.filter
  andText.value = filter.operator
  filter.conditions.forEach((x) => {
    addProper(x)
  })
}
if (props.paramfilter.filter) {
  initFilterRow()
}
const addFilterRow = () => {
  if (!groupData.value[0] || !groupData.value[0].child[0]) return
  addProper()
}

const initenums = (row) => {
  const enumsDatas = commlogicjs.initEnumsData(row.enums, props.enumsdata)
  return enumsDatas
}
const changeitem = (idx, item) => {}
const delFilterColum = (idx: number) => {
  showFilter.value.splice(idx, 1)
}

// 弹框操作
const changeFilterName = (item: any) => {
  showFilter.value = item
}
const popshow = (idx: number) => {
  showFilter.value[idx].popVisible = true
}
const pophide = (idx: number) => {
  showFilter.value[idx].popVisible = false
}

const exportFilter = () => {
  let conditions = []
  let copyshowFilter = JSON.parse(JSON.stringify(showFilter.value)) || []
  conditions = copyshowFilter.map((x) => {
    if (x.operator == 'day_inrange') {
      let day_val = x.values.map((v) => {
        let value = v[0] + '' + v[1]
        return value
      })
      x.values = day_val
    }
    let vals = x.values && x.values.filter((v) => v !== 'undefined' && v !== null && v !== '')
    let values =
      vals &&
      vals.map((v) => {
        return typeof v == 'number' ? v : v.trim()
      })
    if (x.enumsvalues && x.enumsvalues.length) {
      values = x.enumsvalues.map((v) => {
        const valcodes = v.split(',')
        return valcodes[0]
      })
    }
    return {
      code: x.code,
      dataType: x.dataType,
      mode: x.modeCode,
      operator: x.operator,
      quantity: x.quantity,
      values: values,
    }
  })
  conditions = conditions.filter((x) => {
    if (x.quantity == 0) {
      return true
    }
    if (['Tag', 'Medal', 'TagEx'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
    if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
    return x.values.length >= x.quantity
  })

  let filter = null
  if (conditions.length > 0) {
    filter = {
      operator: andText.value,
      conditions,
    }
  }
  return filter
}
defineExpose({
  exportFilter,
})
</script>
<style lang="scss">
.filter {
  .filterBox {
    height: auto;
    width: auto;
    position: relative;
    .filtList {
      .rowitem {
        margin-bottom: 10px;
        display: flex;
        .colitem {
          margin-right: 10px;
        }
        .operator {
          width: 180px;
          margin-right: 10px;
        }
        > .el-input,
        .el-date-editor {
          max-width: 180px;
        }
        > .el-icon {
          display: inline-block;
          height: 32px;
          line-height: 32px;
          color: #5f99ff;
          font-size: 14px;
          margin-left: 10px;
          cursor: pointer;
        }
      }
      .filt-r {
        .canMultiple {
          display: flex;
          line-height: 30px;
          ul {
            // max-width: 420px;
            flex-wrap: wrap;
            li {
              min-width: 90px;
              border-radius: 20px;
              background: #e9f3ff;
              border: 1px solid #cdd6e1;
              font-size: 14px;
              color: #666;
              position: relative;
              margin-right: 5px;
              margin-bottom: 5px;
              padding: 0 8px;
              overflow: hidden;
              text-overflow: ellipsis;
              white-space: nowrap;
              cursor: pointer;
              text-align: center;
              &:hover {
                > span {
                  visibility: visible;
                }
              }
              > span {
                display: flex;
                align-items: center;
                justify-content: center;
                visibility: hidden;
                position: absolute;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                line-height: 32px;
                -moz-border-radius: 30px;
                border-radius: 30px;
                background: #929daa;
                border: 1px solid #929daa;
                color: #fff;
                i {
                  margin: 0 5px;
                }
              }
            }
          }
        }
        .el-autocomplete {
          width: 250px;
        }
        .filt-r-tag {
          margin: 0 10px;
        }
      }
      .filt-unit {
        margin-left: 10px;
      }
      .el-date-editor {
        margin-right: 10px;
      }

      .day_inrange {
        .el-select {
          width: 100px;
        }
        .filt-r-tag {
          margin-left: 0;
        }
      }
    }
  }
  .qiebox {
    width: 30px;
    height: 100%;
    position: absolute;
    // padding: 20px 0;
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
  .addbtn {
    font-size: 14px;
    margin-bottom: 5px;
    margin-left: 0;
  }
}
.filterpop-main {
  min-width: 500px;
  min-height: 300px;
}
</style>

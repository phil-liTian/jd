<template>
  <el-drawer v-model="drawer" direction="rtl" :close-on-click-modal="false" :destroy-on-close="true" @close="cancle" size="700px">
    <template #header>
      <el-text class="drawer-title">数据筛选</el-text>
    </template>
    <template #default>
      <div class="filtercontent" :class="{ ismore: showFilter && showFilter.length > 1 }">
        <div class="filterBox">
          <div class="qiebox" style="display: none" v-show="showFilter.length > 1">
            <div class="qieboxin">
              <span @click="andSwitch" v-text="andText == 'and' ? '且' : '或'"></span>
            </div>
          </div>
          <div class="filtList" :style="{ 'margin-left': showFilter.length > 1 ? '' : '-24px' }">
            <div class="rowitem" v-show="showFilter.length > 0" v-for="(row, rowidx) in showFilter" :key="row.tableFieldId">
              <el-popover :visible="row.popovervisible" placement="bottom-start" :width="350" trigger="click">
                <div v-if="row.popovervisible" class="treelist">
                  <el-tree :data="treedata" @node-click="(treenode) => treeclick(treenode, rowidx)"></el-tree>
                </div>
                <template #reference>
                  <el-button class="tablefieldname" @click="row.popovervisible = !row.popovervisible">{{ row.label }}({{ row.tableFieldId }})</el-button>
                </template>
              </el-popover>

              <el-select v-model="row.operator" class="m-2" placeholder="请选择" @change="(vl) => operatorChange(vl, rowidx)">
                <el-option v-for="ope in operatesList" :key="ope.code" :label="ope.label" :value="ope.code" />
              </el-select>
              <div class="rowvalues">
                <template v-if="['in', 'not_in'].includes(row.operator)">
                  <div class="valuesList">
                    <div class="value-item" v-for="(val, validx) in row.values" :key="validx">
                      {{ val.value }} <span @click="removeValues(rowidx, validx)">删除</span>
                    </div>
                  </div>
                  <el-autocomplete
                    class="autocomplete"
                    v-model="row.inputvalue"
                    :fetch-suggestions="
                      (que, cb) => {
                        autocompleteSearch(que, cb, row)
                      }
                    "
                    placeholder=""
                    :select-when-unmatched="true"
                    @select="blurchange(rowidx)" />
                </template>
                <template v-else-if="['is_not_null', 'is_null'].includes(row.operator)"> </template>
                <template v-else> <el-input v-model="row.values[0].value"></el-input></template>
              </div>
              <el-icon><Close @click="delrow(rowidx)" /></el-icon>
            </div>
          </div>
        </div>
      </div>
      <el-popover v-model:visible="popvisible" placement="bottom-start" :width="350" trigger="click">
        <div v-if="popvisible" class="treelist">
          <el-tree :data="treedata" @node-click="(treenode) => treeclick(treenode)">
            <template #default="{ node, data }">
              <div class="typeiconbox">
                <i
                  v-if="data.dbType || data.dbType === 0"
                  class="iconfont typeicon"
                  :class="typesColor[data.dbType].icon"
                  :style="{ color: typesColor[data.dbType].color }"></i>
                <span>{{ node.label }}</span>
              </div>
            </template>
          </el-tree>
        </div>
        <template #reference>
          <el-button type="text">+添加条件</el-button>
        </template>
      </el-popover>
    </template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取消</el-button>
        <el-button type="primary" round @click="submit">保存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import type { FormInstance, FormRules, ElTreeV2 } from 'element-plus'
import dataType from '@/scripts/dataType'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  fitlerVisible: boolean
  checkedFields: any
  checkedValues: any
  relationfilter: any
}>()
const emit = defineEmits(['cancle', 'submit'])

// 字段类型字段字典
const operatesList = dataType.operatesList
let dataTypes_color: any = dataType.dataTypes_color
let typesColor: any = ref({})
dataTypes_color.forEach((x: any) => {
  typesColor.value[x.id] = x
})

let drawer = ref(false)
drawer.value = props.fitlerVisible
let relationfilter = ref()
relationfilter.value = props.relationfilter
if (relationfilter.value.conditions) {
  relationfilter.value.conditions = relationfilter.value.conditions.map((x) => {
    x.tableFieldId = `${x.tableFieldId}_${x.tableJoinSequence}`
    x.tableId = `${x.tableId}_${x.tableJoinSequence}`
    return x
  })
}

let andText = ref('and')
let showFilter: any = ref([])

const andSwitch = () => {
  if (andText.value == 'and') {
    andText.value = 'or'
  } else {
    andText.value = 'and'
  }
}
const initfilter = () => {
  andText.value = relationfilter.value.operator
  showFilter.value = relationfilter.value.conditions.map((x: any) => {
    const item = props.checkedFields[x.tableId].children.find((c: any) => c.tableFieldId == x.tableFieldId)
    x.label = item.desc
    x.popovervisible = false
    return x
  })
}
if (relationfilter.value) {
  initfilter()
}

let popvisible = ref(false)
let treedata = ref([])
treedata.value = props.checkedValues.map((x: any) => {
  const children = props.checkedFields[x].children.map((c: any) => {
    return {
      value: c.tableFieldId,
      label: c.desc,
      tableId: c.tableId,
      dbType: c.dbType,
    }
  })
  return {
    value: props.checkedFields[x].value,
    label: props.checkedFields[x].label,
    children,
  }
})
const treeclick = (node: any, rowidx: number) => {
  if (node.tableId) {
    const item: any = reactive({
      tableFieldId: node.value,
      tableId: node.tableId,
      label: node.label,
      operator: '=',
      values: [
        {
          value: '',
        },
      ],
    })
    if (rowidx || rowidx === 0) {
      showFilter.value[rowidx] = item
    } else {
      showFilter.value.push(item)
      popvisible.value = false
    }
  }
}
const operatorChange = (item: any, rowidx: number) => {
  if (['in', 'not_in'].includes(item)) {
    showFilter.value[rowidx].values = []
  } else if (['is_not_null', 'is_null'].includes(item)) {
    showFilter.value[rowidx].values = []
  } else {
    showFilter.value[rowidx].values = [
      {
        value: '',
      },
    ]
  }
}
const autocompleteSearch = () => {}
const blurchange = (rowidx: number) => {
  const newval = {
    value: showFilter.value[rowidx].inputvalue,
  }
  showFilter.value[rowidx].values.push(newval)
  showFilter.value[rowidx].inputvalue = ''
}
const removeValues = (rowidx: number, validx: number) => {}
const delrow = (idx: number) => {
  showFilter.value.splice(idx, 1)
}

const cancle = () => {
  drawer.value = false
  emit('cancle')
}
const submit = () => {
  const conditions = showFilter.value.map((x: any) => {
    const valarr = x.tableFieldId.split('_')
    return {
      operator: x.operator,
      tableFieldId: Number(valarr[0]),
      tableId: Number(x.tableId.split('_')[0]),
      values: x.values,
      tableJoinSequence: Number(valarr[1]),
    }
  })
  const param = {
    operator: andText.value,
    conditions,
  }
  emit('submit', param)
}
</script>

<style lang="scss" scoped>
.filtercontent {
  margin-left: 30px;
  &.ismore {
    margin-left: 40px;
  }
  .filterBox {
    height: auto;
    width: auto;
    position: relative;
    .filtList {
      .rowitem {
        margin-bottom: 10px;
        display: flex;
        align-items: center;
        .tablefieldname {
          flex-shrink: 0;
          width: 200px;
          border-radius: 5px !important;
          margin-right: 10px;
          color: #244159;
        }
        > .el-select {
          flex-shrink: 0;
          width: 100px;
          margin-right: 10px;
        }
        .rowvalues {
          margin-right: 10px;
          display: flex;
          .valuesList {
            flex: 1;
            display: flex;
            flex-wrap: wrap;
            .value-item {
              flex-shrink: 0;
              line-height: 30px;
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
        .colitem {
          margin-right: 10px;
        }
        > .el-input {
          max-width: 180px;
        }
        > .el-icon {
          cursor: pointer;
        }
        .autocomplete {
          flex-shrink: 0;
          width: 150px;
          height: 32px;
          line-height: 32px;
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
}
</style>

<style lang="scss">
.treelist {
  max-height: 300px;
  overflow-y: auto;
  .typeiconbox {
    .typeicon {
      display: inline-block;
      font-size: 12px;
      transform: scale(0.7);
      margin-right: 3px;
      width: 20px;
      text-align: center;
    }
  }
}
</style>

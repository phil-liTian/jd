<template>
  <div class="combine">
    <!-- <img :src="require('@/assets/images/icon/combinefull.png')" /> -->

    <div class="bridge-img">
      <el-popover :visible="bridgevisible" popper-class="bridge-popper" trigger="click" width="650">
        <div v-if="bridgevisible" class="bridge">
          <ul>
            <li v-for="(img, imgidx) in bridgeImgs" :class="{ active: img.join == bridge.join }" @click="checkimg(img.join, 1)" :key="imgidx">
              <img :src="img.url" />
              <span style="color: #244159">{{ img.name }}</span>
            </li>
          </ul>
          <div class="bridge-list">
            <ul>
              <li>
                <span class="datasource">事件源</span>
                <span class="equal">运算符</span>
                <span class="relation">关联字段(条件)</span>
                <span class="delete">操作</span>
              </li>
              <li v-for="(list, listidx) in bridge.conditions" :key="listidx">
                <div class="datasource">
                  <el-tree-select
                    v-model="list.tableFieldId"
                    class="datasource-tree"
                    :data="leftSourceData"
                    filterable
                    clearable
                    placeholder="输入关键字搜索"
                    @node-click="(nodetree) => changeLeftSource(nodetree, listidx)"
                    @filter-node-method="filterMethod">
                    <template #default="{ data: { label, dbType, value } }">
                      <div class="typeiconbox">
                        <i
                          v-if="dbType || dbType === 0"
                          class="iconfont typeicon"
                          :class="typesColor[dbType].icon"
                          :style="{ color: typesColor[dbType].color }"></i>
                        <span v-if="String(value).includes('_')" v-text="initlabel(label, value)"></span>
                        <span v-if="!String(value).includes('_')">{{ label }}</span>
                      </div>
                    </template>
                  </el-tree-select>
                </div>
                <div class="equal">
                  <el-select v-model="list.operator" class="m-2" placeholder="Select">
                    <el-option v-for="ope in operatesList" :key="ope.code" :label="ope.label" :value="ope.code" />
                  </el-select>
                </div>
                <div class="relation">
                  <template v-if="list.tableId != bridge.value && !['is_not_null', 'is_null'].includes(list.operator)">
                    <el-tree-select
                      class="datasource-tree datasource-right-tree"
                      v-model="list.values[0].value"
                      :data="list.filterRightSourceData"
                      filterable
                      clearable
                      placeholder="输入关键字搜索"
                      @node-click="(nodetree) => changeRightSource(nodetree, listidx)">
                      <template #default="{ data: { label, dbType, value } }">
                        <div class="typeiconbox">
                          <i
                            v-if="dbType || dbType === 0"
                            class="iconfont typeicon"
                            :class="typesColor[dbType].icon"
                            :style="{ color: typesColor[dbType].color }"></i>
                          <span v-if="String(value).includes('_')" v-text="initlabel(label, value)"></span>
                          <span v-if="!String(value).includes('_')">{{ label }}</span>
                        </div>
                      </template>
                    </el-tree-select>
                  </template>
                  <template v-else-if="!['is_not_null', 'is_null'].includes(list.operator)">
                    <el-input v-model="list.showvalues" @blur="blurRightValue"></el-input>
                  </template>
                </div>
                <div v-if="listidx < bridge.conditions.length - 1" class="delete">
                  <el-icon><Delete @click="del(listidx)" /></el-icon>
                </div>
              </li>
            </ul>
            <div class="btns">
              <el-button class="cancel" round @click="cancel">取消</el-button>
              <el-button type="primary" round @click="save">确定</el-button>
            </div>
          </div>
        </div>
        <template #reference>
          <img v-if="bridge.join" @click="bridgevisible = !bridgevisible" :src="require('@/assets/images/icon/combine' + bridge.join + '.png')" />
          <img v-else @click="bridgevisible = !bridgevisible" :src="require('@/assets/images/icon/combine.png')" />
        </template>
      </el-popover>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, unref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox, ClickOutside as vClickOutside } from 'element-plus'
import dataType from '@/scripts/dataType'

const props = defineProps<{
  conditions: any
  checkedFields: any
}>()
const emit = defineEmits(['savecombine', 'cancel'])
let bridge: any = ref({})
let oldbridge: any = ref({})
oldbridge.value = _.cloneDeep(props.conditions)
oldbridge.value.conditions = oldbridge.value.conditions.map((x: any) => {
  const inputVals = x.values.filter((val: any) => !val.tableId)
  let showvalues = ''
  if (inputVals && inputVals.length > 0) {
    inputVals.forEach((ipt: any) => {
      showvalues += ipt.value + ','
    })
    x.showvalues = showvalues.substring(0, showvalues.length - 1)
  }
  return x
})
const newconditions = {
  tableId: null,
  lefttable: null,
  tableFieldId: null,
  operator: '=',
  values: [
    {
      value: '',
    },
  ],
}
oldbridge.value.conditions.push(newconditions)

let rightSourceData: any = ref([]) //右侧相关数据
const curField = props.checkedFields[oldbridge.value.value]
const curFieldchildren = curField.children.map((c: any) => {
  return {
    value: c.tableFieldId,
    label: c.desc,
    dbType: c.dbType,
  }
})
rightSourceData.value = [
  {
    label: curField.label,
    value: curField.value,
    children: curFieldchildren,
  },
]
oldbridge.value.conditions = oldbridge.value.conditions.map((x: any) => {
  x.filterRightSourceData = rightSourceData.value
  return x
})

bridge.value = _.cloneDeep(oldbridge.value)
const bridgeImgs = dataType.bridgeImgs
const checkimg = (join: any, idx: number) => {
  bridge.value.join = join
}

// 字段类型字段字典
const operatesList = dataType.operatesList
let dataTypes_color: any = dataType.dataTypes_color
let typesColor: any = ref({})
dataTypes_color.forEach((x: any) => {
  typesColor.value[x.id] = x
})

// 数据源数据
let bridgevisible = ref(false)
const sourcetreeprops = {
  value: 'id',
  label: 'label',
  children: 'children',
}
let leftSourceData = ref([]) //左侧相关数据
let fieldsarr: any = ref([])
let leftids = props.conditions.frontValues
if (props.conditions.frontValues.length > 2) {
  leftids = [props.conditions.leftid, props.conditions.value]
}
leftids.forEach((x: number) => {
  fieldsarr.value.push(props.checkedFields[x])
})
leftSourceData.value = fieldsarr.value.map((x: any) => {
  const children = x.children.map((c: any) => {
    return {
      value: c.tableFieldId,
      label: c.desc,
      tableId: x.value,
      dbType: c.dbType,
    }
  })
  return {
    value: x.value,
    label: x.label,
    children,
  }
})
// 格式化 label
const initlabel = (label: any, val: any) => {
  const valarr = val.split('_')
  return Number(valarr[1]) ? label + valarr[1] : label
}

const filterMethod = (query: string, node: any) => {}
const changeLeftSource = (item: any, idx: number) => {
  if (item.children && item.children.length >= 0) {
    return
  }
  bridge.value.conditions[idx].tableId = item.tableId
  bridge.value.conditions[idx].tableFieldId = item.value
  bridge.value.conditions[idx].values = [{ tableId: bridge.value.value, value: '' }]
  bridge.value.conditions[idx].filterRightSourceData = rightSourceData.value.map((x: any) => {
    const changechildren = x.children.filter((c: any) => item.dbType === c.dbType)
    return {
      label: x.label,
      value: x.value,
      children: changechildren,
    }
  })
}
const changeRightSource = (item: any, idx: number) => {
  if (item.children && item.children.length >= 0) {
    return
  }
  bridge.value.conditions[idx].values = [{ tableId: bridge.value.value, value: item }]
  isaddrow()
}
const blurRightValue = (item: any, idx: number) => {
  isaddrow()
}
const isaddrow = () => {
  const newrow = {
    tableId: null,
    lefttable: null,
    tableFieldId: null,
    operator: '=',
    values: [
      {
        value: '',
      },
    ],
    filterRightSourceData: rightSourceData.value,
  }
  const lastrow = bridge.value.conditions[bridge.value.conditions.length - 1]
  if (lastrow && lastrow.tableFieldId && lastrow.values && lastrow.values[0].value) {
    bridge.value.conditions.push(newrow)
  } else if (lastrow.tableId === bridge.value.value && lastrow.showvalues) {
    bridge.value.conditions.push(newrow)
  }
}

const del = (idx: any) => {
  bridge.value.conditions.splice(idx, 1)
}
const cancel = () => {
  // bridge.value = _.cloneDeep(oldbridge.value)
  emit('cancel')
  bridgevisible.value = false
}
const save = () => {
  let copybridge = _.cloneDeep(bridge.value)
  // emit('savecombine', copybridge)
  let condits = copybridge.conditions.map((x: any) => {
    let values = x.values
    if (x.tableId === copybridge.value) {
      values =
        x.showvalues &&
        x.showvalues.split(',').map((s: any) => {
          return {
            tableId: copybridge.value == x.tableId ? null : x.tableId,
            value: s,
          }
        })
    }
    return {
      tableId: x.tableId,
      tableFieldId: x.tableFieldId,
      operator: x.operator,
      values: values,
    }
  })
  condits = condits.filter((x: any) => {
    return x.tableFieldId
  })
  // 校验
  if (!copybridge.join) {
    ElMessage.error('关联关系不能为空')
    return
  }
  let isconditsOK = true
  condits.forEach((x: any) => {
    if (['is_not_null', 'is_null'].includes(x.operator)) {
      delete x.values
    }
    if (x.tableFieldId && x.values && (x.values.length == 0 || (x.values.length == 1 && !x.values[0].value))) {
      isconditsOK = false
    }
  })
  if (condits.length === 0 || !isconditsOK) {
    ElMessage.error('关联字段不能为空')
    return
  }
  copybridge.conditions = condits

  // 保存
  emit('savecombine', copybridge)
  bridgevisible.value = false
}

//
</script>

<style lang="scss" scoped>
.combine {
  display: flex;
  align-items: center;
  justify-content: center;
}
.bridge-popper {
  .bridge {
    > ul {
      display: flex;
      justify-content: center;
      li {
        width: 60px;
        height: 60px;
        text-align: center;
        margin: 0 31px;
        padding-top: 10px;
        cursor: pointer;
        img {
          margin: 0 auto;
        }
        span {
          display: block;
          text-align: center;
          margin-top: 4px;
        }
        &.active {
          background: rgba(64, 158, 255, 0.1);
          border-radius: 9px;
        }
      }
    }
    .bridge-list {
      margin-top: 10px;
      ul {
        border: 1px solid #ebeef5;
        li {
          border-bottom: 1px solid #ebeef5;
          position: relative;
          display: flex;
          line-height: 32px;
          margin-bottom: 5px;
          &:last-of-type {
            border-bottom: 0;
          }
          > span {
            color: #244159;
            display: inline-block;
            height: 32px;
            padding: 0 10px;
          }
          .datasource {
            width: 250px;
            border-right: 1px solid #ebeef5;
            > .el-select {
              width: 100%;
            }
          }
          .equal {
            width: 120px;
            border-right: 1px solid #ebeef5;
            text-align: center;
          }
          .relation {
            width: 250px;
            border-right: 1px solid #ebeef5;
            > .el-select {
              width: 100%;
            }
          }
          .delete {
            width: 70px;
            text-align: center;
            i {
              color: #738ba7;
              cursor: pointer;
              font-style: normal;
            }
          }
        }
      }
    }
    .btns {
      text-align: right;
      margin-top: 20px;
      .el-button {
        width: 80px;
        border-radius: 20px;
      }
    }
  }
}
</style>

<style lang="scss">
.datasource-tree {
  > .el-tree-node {
    > .el-tree-node__children {
      .el-icon {
        display: none;
      }
    }
  }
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

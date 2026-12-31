<template>
  <div class="outputtable">
    <el-table :data="tableData" border>
      <el-table-column prop="alias" label="表字段">
        <template #default="scope">
          <el-button class="groupshowname" :class="{ noname: !scope.row.name }" @click="editformula(scope.row, scope.$index)">
            <DataTypeIcon :type="typeToNumber[scope.row.dataType]" />{{ scope.row.showname || '请定义字段' }}
            <el-icon class="el-icon--right">
              <Edit />
            </el-icon>
          </el-button>
        </template>
      </el-table-column>
      <el-table-column prop="name" label="中文描述" />
      <el-table-column label="DB字段">
        <template #default="scope">
          <template v-if="scope.row.outputField">
            <div class="showname">
              <DataTypeIcon :type="typeToNumber[scope.row.dataType]" />
              <span v-text="scope.row.dict ? `${scope.row.outputField}（${scope.row.dict}）` : scope.row.outputField" />
              <span class="delfield">
                <i @click="delEnum(scope.row)" v-if="scope.row.dict"> 删除枚举 </i>
                <EnumPop v-if="!scope.row.dict" @onSelected="(dict) => onSetDict(dict, scope.row)" />
                <i @click="deleteBizdbfield(scope.row)">删除</i>
              </span>
            </div>
          </template>
          <template v-else>
            <baseFieldPop @selectedBaseField="(fieldid) => selectedBaseField(fieldid, scope.row)" />
          </template>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="120">
        <template #default="scope">
          <el-icon class="color_hign" style="margin-left: 10px" @click="del(scope.$index, scope.row)">
            <Delete />
          </el-icon>
        </template>
      </el-table-column>
    </el-table>
    <el-button type="text" @click="addField">+ 添加表字段</el-button>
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
import { ref, reactive, onMounted } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import baseFieldPop from './popovers/baseFieldPop.vue'
import EnumPop from './popovers/enumPop.vue'
import DataTypeIcon from '@/views/Event/dataTypeIcon.vue'
import dataTypes from '@/scripts/dataType'
import formula from './formula.vue'
import componentJS from './common'
import { getEtlEventdbfields } from '@/api/etl'
const store = useStore()
const typeToNumber = dataTypes.typeToNumber
const props = defineProps<{
  propfieldsdata: []
  nodejson: {}
}>()
// 元数据
let eventdbfields = ref([])
getEtlEventdbfields().then((v) => {
  eventdbfields.value = v.map((x) => {
    return {
      value: x.field,
      label: x.field,
    }
  })
})
// 筛选业务表属性，根据数据源节点获取所有业务表，根据列筛选筛选业务表属性
let tableData = ref([])
// 元数据
let dbEventNodeData: any = ref({})
const init = () => {
  // 如果输出节点有数据 显示输出节点数据 否则显示前一个节点带过来的数据
  dbEventNodeData.value = store.state.dbEventNodeData
  const findNodeData = dbEventNodeData.value[props.nodejson.id]
  if (findNodeData && findNodeData.fields) {
    tableData.value = findNodeData.fields
  } else {
    tableData.value = componentJS.getOutputData(props.propfieldsdata, props.nodejson)
  }
}

let fieldsdata: any = ref(props.propfieldsdata)
const addField = () => {
  formulaVisible.value = true
  formulapropdata.value = []
  formulaopts.value = {
    type: 'add',
  }
}
const editformula = (row: any, idx: number) => {
  formulaopts.value = {
    rowidx: idx,
    type: 'edit',
  }
  formulapropdata.value = row
  formulaVisible.value = true
}
const submitField = (item: any) => {
  const { rowidx, type } = item.formulaopts
  if (type === 'add') {
    const newitem = {
      ...item.formulaValue,
      outputField: '',
      dict: '',
    }
    tableData.value.push(newitem)
  } else if (type === 'edit') {
    let row = tableData.value[rowidx]
    row.alias = item.formulaValue.alias
    row.dataType = item.formulaValue.dataType
    row.expr = item.formulaValue.expr
    row.name = item.formulaValue.name
  }
}

// 字段编辑
let formulaVisible = ref(false)
let formulapropdata = ref()
let formulaopts = ref({})

const del = (idx: number, row: any) => {
  tableData.value.splice(idx, 1)
}

const selectedBaseField = (field: number, row: any) => {
  row.outputField = field
}
const onSetDict = (dict: any, row: any) => {
  row.dict = dict
}
const delEnum = (row: any) => {
  row.dict = ''
}
const deleteBizdbfield = (row: any) => {
  row.dict = ''
  row.outputField = ''
}

const exportParam = () => {
  const fields = tableData.value
  return fields
}

onMounted(() => {
  init()
})
window.onresize = function () {}

defineExpose({ exportParam })
</script>

<style lang="scss" scoped>
.outputtable {
  width: 741px;
  height: 100%;
  padding-left: 40px;
  .groupshowname {
    min-width: 170px !important;
  }
}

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
.showname {
  text-align: center;
  position: relative;
  &:hover {
    .delfield {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      background: #aaaaaa;
      border-radius: 20px;
      position: absolute;
      left: 0;
      top: 0;
      i {
        margin: 0 3px;
        cursor: pointer;
        color: white;
      }
    }
  }
  .delfield {
    display: none;
  }
}
:deep(.el-table-v2) {
  .el-table-v2__header {
    border-top: 1px solid #dfe3e8;
    border-bottom: 1px solid #dfe3e8;
    border-left: 1px solid #dfe3e8;
    .el-table-v2__header-cell {
      border-right: 1px solid #dfe3e8;
    }
  }
  .el-table-v2__row {
    border-left: 1px solid #dfe3e8;
    .el-table-v2__row-cell {
      border-right: 1px solid #dfe3e8;
    }
  }
}
</style>

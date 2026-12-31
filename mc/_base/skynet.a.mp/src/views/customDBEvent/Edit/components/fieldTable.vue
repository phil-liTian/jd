<template>
  <el-table :data="tableData" border>
    <el-table-column label="表字段">
      <template #default="scope">
        <div style="display: flex; align-items: center">
          <DataTypeIcon :type="typeToNumber[scope.row.dataType]" />
          <span style="margin-left: 10px">{{ scope.row.alias || scope.row.showname }}</span>
        </div>
      </template>
    </el-table-column>
    <el-table-column prop="name" label="中文描述" />
    <el-table-column label="操作" width="120">
      <template #default="scope">
        <el-icon class="color_hign" @click="edit(scope.$index, scope.row)"><EditPen /></el-icon>
        <el-icon class="color_hign" style="margin-left: 10px" @click="del(scope.$index, scope.row)"><Delete /></el-icon>
      </template>
    </el-table-column>
  </el-table>
  <el-button type="text" @click="addField">+ 添加表字段</el-button>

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
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import formula from './formula.vue'
import DataTypeIcon from '@/views/Event/dataTypeIcon.vue'
import dataTypes from '@/scripts/dataType'
const typeToNumber = dataTypes.typeToNumber

const props = defineProps<{
  propdata: []
  propfieldsdata: []
}>()
let tableData: any = ref(props.propdata)
let fieldsdata: any = ref(props.propfieldsdata)

const addField = () => {
  formulaVisible.value = true
  formulapropdata.value = []
  formulaopts.value = {
    type: 'add',
  }
}
const submitField = (item: any) => {
  const { rowidx, type } = item.formulaopts
  if (type === 'add') {
    tableData.value.push(item.formulaValue)
  } else if (type === 'edit') {
    tableData.value[rowidx] = item.formulaValue
  }
}
const edit = (idx: number, row: any) => {
  formulaVisible.value = true
  formulapropdata.value = row
  formulaopts.value = {
    rowidx: idx,
    type: 'edit',
  }
}
const del = (idx: number, row: any) => {
  tableData.value.splice(idx, 1)
}

// 字段编辑
let formulaVisible = ref(false)
let formulapropdata = ref()
let formulaopts = ref({})
const exportParam = () => {
  return tableData.value
}

onMounted(() => {})
window.onresize = function () {}

defineExpose({ exportParam })
</script>

<style lang="scss" scoped></style>

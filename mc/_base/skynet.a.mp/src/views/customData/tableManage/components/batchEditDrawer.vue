<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle" :close-on-click-modal="false" size="800px">
    <template #header>
      <el-text class="drawer-title">编辑字段信息</el-text>
    </template>
    <template #default>
      <el-table :data="tabledata" :max-height="maxHeight" border style="width: 100%">
        <el-table-column prop="fieldNameEn" label="字段名称" />
        <el-table-column label="中文描述">
          <template #default="scope">
            <el-input v-model="scope.row.fieldNameZh" />
          </template>
        </el-table-column>
        <el-table-column label="字段分区" width="150px">
          <template #default="scope">
            <el-select style="width: 100%" v-model="scope.row.partitionType">
              <el-option label="非分区字段" :value="0"></el-option>
              <el-option label="项目分区" :value="1"></el-option>
              <el-option label="Mall分区" :value="2"></el-option>
              <el-option label="集团分区" :value="3"> </el-option> </el-select
          ></template>
        </el-table-column>
        <el-table-column label="备注">
          <template #default="scope">
            <el-input v-model="scope.row.remark" />
          </template>
        </el-table-column>
      </el-table>
    </template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取 消</el-button>
        <el-button type="primary" round @click="submit">保 存</el-button>
      </div>
    </template>
  </el-drawer>
</template>
<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { batchpostDatasetTableField } from '@/api/dataGather'
import dataType from '@/scripts/dataType'

const route = useRoute()
const props = defineProps<{
  editdrawer: boolean
  editdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])
let drawer = ref(false)
drawer.value = props.editdrawer

let maxHeight = ref(0)
let getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 170
}
getMaxHeight()

// 字段类型字段字典
let typeToNumber: any = ref({})
typeToNumber.value = dataType.typeToNumber

const tabledata = _.cloneDeep(props.editdata).map((x) => {
  x.partitionType = x.partitionType || 0
  return x
})
const cancle = () => {
  emit('cancle')
}
const submit = async () => {
  let param: any = tabledata.map((x: any) => {
    return {
      fieldNameEn: x.fieldNameEn,
      fieldNameZh: x.fieldNameZh,
      remark: x.remark,
      dbType: x.dbType,
      tableId: Number(route.query.tableId),
      fieldId: x.fieldId,
      partitionType: x.partitionType || 0,
    }
  })
  await batchpostDatasetTableField(param)
  emit('submit')
}
window.onresize = function () {
  getMaxHeight()
}
</script>

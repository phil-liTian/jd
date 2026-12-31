<template>
  <el-dialog custom-class="sqldialog" v-model="dialogVisible" @close="cancle" title="添加业务字段" width="70%">
    <el-table :data="tableData" :max-height="maxHeight" ref="multipleTableRef" @selection-change="handleSelectionChange" border>
      <el-table-column type="selection" width="55" />
      <el-table-column property="fieldNameEn" label="字段名称" />
      <el-table-column property="fieldNameZh">
        <template #header> *<span>中文描述</span> </template>
        <template #default="scope">
          <el-input v-model="scope.row.fieldNameZh" />
        </template>
      </el-table-column>
      <el-table-column property="partitionType" label="字段分区">
        <template #default="scope">
          <el-select style="width: 100%" v-model="scope.row.partitionType">
            <el-option label="非分区字段" :value="0"></el-option>
            <el-option label="项目分区" :value="1"></el-option>
            <el-option label="Mall分区" :value="2"></el-option>
            <el-option label="集团分区" :value="3"> </el-option> </el-select
        ></template>
      </el-table-column>
      <el-table-column property="remark" label="备注">
        <template #default="scope">
          <el-input v-model="scope.row.remark" />
        </template>
      </el-table-column>
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button round @click="cancle">取消</el-button>
        <el-button round type="primary" @click="submit">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { getDatasetTableDescriber, getDatasetTableFields, batchpostDatasetTableField } from '@/api/dataGather'
import _ from 'lodash'
import { ElTable, ElMessage, ElLoading } from 'element-plus'

const props = defineProps<{
  tableId: any
}>()
const emit = defineEmits(['cancle', 'submit'])
const dialogVisible = ref(true)
let tableData: any = reactive([])
let maxHeight = ref(0)
const multipleTableRef = ref<InstanceType<typeof ElTable>>()

let getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 400
}
getMaxHeight()
const multipleSelection = ref<[]>([])
const heightChange = ref(false)
const handleSelectionChange = (val: []) => {
  if (heightChange.value == true) {
    toggleSelection(multipleSelection.value)
    heightChange.value = false
    return
  } else {
    multipleSelection.value = val
  }
}
const toggleSelection = (rows: any) => {
  if (rows) {
    rows.forEach((row: any) => {
      try {
        multipleTableRef.value!.toggleRowSelection(row, true)
      } catch (error) {}
    })
  } else {
    multipleTableRef.value!.clearSelection()
  }
}

// 获取表字段信息
const getTableFields = async () => {
  if (!props.tableId) return
  const describerRes: any = await getDatasetTableDescriber({ tableId: props.tableId })
  const tableFieldRes: any = await getDatasetTableFields({ tableId: props.tableId })
  let selectedRows: any = []
  describerRes.forEach((x: any) => {
    let matched = tableFieldRes.find((t: any) => t.fieldNameEn == x.fieldNameEn)
    if (matched != null) {
      Object.assign(x, matched)
      selectedRows.push(x)
    }
  })
  tableData.push(...describerRes)
  setTimeout(() => {
    toggleSelection(selectedRows)
  }, 10)
}

const cancle = () => {
  emit('cancle', false)
  dialogVisible.value = false
}

const submit = _.debounce(async () => {
  let selectedRows: any = multipleTableRef.value!.getSelectionRows()
  let param: any = selectedRows.map((x: any) => {
    return {
      fieldNameEn: x.fieldNameEn,
      fieldNameZh: x.fieldNameZh,
      remark: x.remark,
      dbType: x.dbType,
      tableId: props.tableId,
      fieldId: x.fieldId,
      partitionType: x.partitionType || 0,
    }
  })
  if (param.length == 0) {
    ElMessage.info('请选择业务字段')
    return
  }
  await batchpostDatasetTableField(param)
  emit('submit', false)
  dialogVisible.value = false
}, 300)

window.onresize = function () {
  getMaxHeight()
  heightChange.value = true
}
onMounted(async () => {
  const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  try {
    await getTableFields()
    loadingInstance.close()
  } catch {
    loadingInstance.close()
  }
})
</script>

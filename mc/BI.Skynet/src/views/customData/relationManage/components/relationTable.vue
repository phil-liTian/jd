<template>
  <div class="table-top">
    <div class="table-top-left">
      <div v-show="activeName == 'baseField'">
        <el-select v-model="tablevalue" class="m-2" placeholder="Select" @change="changeTable">
          <el-option v-for="ope in tablesList" :key="ope.value" :label="ope.label" :value="ope.value" />
        </el-select>
        <el-checkbox v-model="isVisible" label="仅显示可见字段" size="large" @change="filterVisible" />
      </div>
    </div>
    <el-button type="text" v-show="activeName == 'baseField'" @click="batchEdit">批量操作</el-button>
    <el-button type="text" @click="showpreview">数据预览</el-button>
  </div>
  <div class="relationtable">
    <el-tabs v-model="activeName">
      <el-tab-pane label="基础字段" name="baseField">
        <el-table v-if="activeName == 'baseField'" :data="showTableData" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="bizField" label="BI显示字段" min-width="300">
            <template #default="scope">
              <div class="typeiconbox">
                <i class="iconfont typeicon" :class="typesColor[scope.row.biType].icon" :style="{ color: typesColor[scope.row.biType].color }"></i>
                <span>{{ scope.row.bizField }}</span>
                <i style="cursor: pointer" class="iconfont" @click="setVisible(scope.row)" :class="scope.row.visible ? 'icon-xianshi' : 'icon-yincang'"></i>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="tableNameZh" label="存储业务表" min-width="150" />
          <el-table-column prop="dbField" label="业务存储字段" min-width="300">
            <template #default="scope">
              <div class="typeiconbox">
                <i class="iconfont typeicon" :class="typesColor[scope.row.dbType].icon" :style="{ color: typesColor[scope.row.dbType].color }"></i>
                <span>{{ scope.row.dbField }}</span>
                <span class="dict_tag" v-if="scope.row.dict">({{ scope.row.dict }})</span>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="desc" label="中文描述" min-width="150" />
          <el-table-column prop="descEn" label="英文描述" min-width="150" />
          <el-table-column prop="position" label="显示顺序" width="100" />
          <el-table-column prop="joinKey" label="joinKey" width="100" />
          <el-table-column class-name="operate" label="操作" fixed="right" width="70">
            <template #default="scope">
              <el-button type="text" v-if="scope.row.fieldId > 0" @click="edit(scope.row)">编辑</el-button>
              <!-- <el-icon class="color_hign">
                <Edit @click="edit(scope.row)" />
              </el-icon> -->
            </template>
          </el-table-column>
          <template v-slot:append>
            <span
              class="loadbtn"
              v-if="tableData.length > 15 && showTableData.length < tableData.length"
              @click="appendTable"
              style="display: block; text-align: center"
              >加载更多</span
            >
            <span class="loadbtn" v-if="tableData.length > 15 && showTableData.length == tableData.length" style="display: block; text-align: center"
              >已经到底部了</span
            >
          </template>
        </el-table></el-tab-pane
      >
      <el-tab-pane label="自定义表达式" name="expressionField">
        <expressionFieldList v-if="activeName == 'expressionField'" />
      </el-tab-pane>
    </el-tabs>
  </div>

  <!-- 编辑字段信息 -->
  <editDrawer v-if="activeName == 'baseField' && editdrawer" :editdrawer="editdrawer" :editdata="editdata" @cancle="cancle" @submit="submit" />

  <!--自定义表达式-->
  <expressionFieldDrawer v-if="activeName == 'expressionField' && editdrawer" />

  <!-- 批量编辑字段信息 -->
  <batchEditDrawer v-if="batchDrawer" :editdrawer="batchDrawer" :editdata="batchEditData" @cancle="cancle" @submit="batchsubmit" />

  <!-- 数据预览 -->
  <!-- <previewDialog v-if="previewVisible" :previewVisible="previewVisible" :relation="relation" @cancle="canclepreview" /> -->
  <dataPreview
    v-if="previewVisible"
    :previewVisible="previewVisible"
    :projectsList="projectsList"
    :viewId="viewId"
    isEdit="true"
    :getRelation="getpropRelation"
    @cancle="canclepreview" />
</template>

<script lang="ts" setup>
import { ref, unref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import editDrawer from './editDrawer'
import expressionFieldDrawer from './expressionFieldDrawer.vue'
import expressionFieldList from './expressionFieldList.vue'
import batchEditDrawer from './batchEditDrawer'
import previewDialog from '../../customData/preview.vue'
import dataPreview from '@/views/customData/dataPreview/index.vue'
import dataType from '@/scripts/dataType'
import { deleteDatasetViewField, displayDatasetViewField } from '@/api/dataGather'

const route = useRoute()
const props = defineProps<{
  checkedValues: any
  checkedFields: any
  checksheet: any
  relationfilter: any
  getRelation: () => any
}>()
const emit = defineEmits(['delTableField', 'reload'])

// 字段类型字段字典
let dataTypes_color: any = dataType.dataTypes_color
let typesColor: any = ref({})
dataTypes_color.forEach((x: any) => {
  typesColor.value[x.id] = x
})

let maxHeight = ref(0)

const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 520 > 300 ? height - 520 : 300
}
getMaxHeight()

let activeName = ref('baseField')
let isVisible = ref(false)
let tablevalue = ref(-1)
let allTableData = ref([])
let tableData = ref([])
let showTableData = ref([])
let relation = ref()
let paging = reactive({
  type: -1,
  index: 1,
  size: 15,
})
let tablesList = props.checkedValues.map((x: any) => {
  const valarr = String(x).split('_')
  return {
    label: valarr[1] && Number(valarr[1]) ? props.checkedFields[x].label + valarr[1] : props.checkedFields[x].label,
    value: x,
  }
})
const getTableData = () => {
  props.checkedValues.forEach((x: any) => {
    allTableData.value = allTableData.value.concat(props.checkedFields[x].children)
  })
}
const deleteField = (row: any) => {
  if (isFieldChecked(row)) {
    ElMessage.error('关联关系或者筛选条件已选无法删除')
    return
  }
  ElMessageBox.confirm(`确认删除该字段：${row.desc || row.descEn}？`, { roundButton: true })
    .then(async () => {
      let fieldId = row.fieldId
      if (fieldId) {
        try {
          deleteDatasetViewField(fieldId)
        } catch (error) {
          return
        }
      }
      //源头集合 也要删除该字段 ，生成sql和预览时 参数字段列表排除删除的字段，查看sql 首次默认 “内部”
      let index: any = allTableData.value.findIndex((x: any) => x.bizField == row.bizField)
      if (index >= 0) {
        allTableData.value.splice(index, 1)
      }
      let index1: any = showTableData.value.findIndex((x: any) => x.bizField == row.bizField)
      if (index >= 0) {
        showTableData.value.splice(index1, 1)
      }

      let index2: any = tableData.value.findIndex((x: any) => x.bizField == row.bizField)
      if (index2 >= 0) {
        tableData.value.splice(index2, 1)
      }

      emit('delTableField', row)
      ElMessage.success('删除成功')
    })
    .catch(() => {})
}
// 是否在关系和筛选条件中
const isFieldChecked = (row: any) => {
  let sheetFieldIds: any = []
  getFields(props.checksheet[0].children, sheetFieldIds)
  let filterFieldIds = props.relationfilter.conditions.map((cond: any) => cond.tableFieldId)
  return sheetFieldIds.includes(row.tableFieldId) || filterFieldIds.includes(row.tableFieldId)
}
const getFields = (children: any, sheetFieldIds: any) => {
  if (children.length > 0) {
    children.forEach((c: any) => {
      c.conditions.forEach((f: any) => {
        sheetFieldIds.push(f.tableFieldId)
        if (f.values && f.values.length == 1) {
          sheetFieldIds.push(f.values[0].value)
        }
      })
      if (c.children && c.children.length > 0) {
        getFields(c.children, sheetFieldIds)
      }
    })
  }
}

getTableData()
tablesList.unshift({
  label: '全部业务表',
  value: -1,
})
const changeTable = (item: any) => {
  const copydata = _.cloneDeep(allTableData.value)
  paging.type = item
  paging.index = 1
  if (item == -1) {
    tableData.value = copydata
  } else {
    tableData.value = copydata.filter((x: any) => x.tableId == item)
  }
  initTableData()
}
const initTableData = () => {
  let copydata = _.cloneDeep(tableData.value)
  if (isVisible.value) {
    copydata = copydata.filter((x: any) => x.visible)
  }
  copydata.sort((a: any, b: any) => b.position - a.position)
  copydata = copydata.filter((x: any) => x.joinKey).concat(copydata.filter((x: any) => !x.joinKey))
  showTableData.value = copydata.splice(0, paging.index * paging.size)
}
changeTable(-1)
const appendTable = () => {
  paging.index++
  initTableData()
}
const filterVisible = () => {
  initTableData()
}

const editdrawer = ref(false)
let editdata = ref({})
const edit = (row: any) => {
  editdata.value = row
  editdrawer.value = true
}
const cancle = () => {
  editdrawer.value = false
  batchDrawer.value = false
}
const submit = (item?: any) => {
  editdrawer.value = false
  let findrow: any = allTableData.value.find(
    (x: any) => x.tableFieldId == item[0].tableFieldId || x.tableFieldId == `${item[0].tableFieldId}_${item[0].tableJoinSequence}`
  )
  let findrow1: any = tableData.value.find(
    (x: any) => x.tableFieldId == item[0].tableFieldId || x.tableFieldId == `${item[0].tableFieldId}_${item[0].tableJoinSequence}`
  )
  let findrow2: any = showTableData.value.find(
    (x: any) => x.tableFieldId == item[0].tableFieldId || x.tableFieldId == `${item[0].tableFieldId}_${item[0].tableJoinSequence}`
  )
  findrow = Object.assign(findrow, item[0])
  if (findrow1) {
    findrow1 = Object.assign(findrow1, item[0])
  }
  findrow2 = Object.assign(findrow2, item[0])
  initTableData()
}
const batchsubmit = (item?: any) => {
  // emit('reload')
  // batchDrawer.value = false

  batchDrawer.value = false
  item.forEach((row: any) => {
    let findrow: any = allTableData.value.find(
      (x: any) => x.tableFieldId == row.tableFieldId || x.tableFieldId == `${row.tableFieldId}_${row.tableJoinSequence}`
    )
    let findrow1: any = tableData.value.find((x: any) => x.tableFieldId == row.tableFieldId || x.tableFieldId == `${row.tableFieldId}_${row.tableJoinSequence}`)
    let findrow2: any = showTableData.value.find(
      (x: any) => x.tableFieldId == row.tableFieldId || x.tableFieldId == `${row.tableFieldId}_${row.tableJoinSequence}`
    )

    if (findrow) {
      findrow = Object.assign(findrow, row)
    }
    if (findrow1) {
      findrow1 = Object.assign(findrow1, row)
    }
    if (findrow2) {
      findrow2 = Object.assign(findrow2, row)
    }
  })
  initTableData()
}

const batchDrawer = ref(false)
const batchEditData = ref([])
const batchEdit = () => {
  batchEditData.value = allTableData.value
  batchDrawer.value = true
}
const previewVisible = ref(false)
const showpreview = () => {
  relation.value = props.getRelation()
  if (!relation.value) {
    ElMessage.error('关联关系不能为空')
    return
  }
  previewVisible.value = true
}
const canclepreview = () => {
  previewVisible.value = false
}

const viewId = Number(route.query.viewId)
const exportParam = () => {
  const param = allTableData.value.map((x: any) => {
    const tableIdarr = String(x.tableId).split('_')
    const tableFieldIdarr = String(x.tableFieldId).split('_')
    return {
      biType: x.biType,
      bizType: x.bizType,
      defaultZh: x.defaultZh,
      desc: x.desc || '中文描述',
      descEn: x.descEn,
      displayType: x.displayType,
      bizField: x.bizField,
      fieldId: x.fieldId,
      dbType: x.dbType,
      partitionType: x.partitionType,
      position: Number(x.position) || 0,
      remark: x.remark,
      tableFieldId: Number(tableFieldIdarr[0]),
      tableId: Number(tableIdarr[0]),
      tableJoinSequence: x.tableJoinSequence,
      unit: x.unit,
      unitEn: x.unitEn,
      usages: x.usages || [4, 2, 1],
      viewId: viewId,
      visible: x.visible,
      isPercent: x.isPercent,
      isCommon: x.isCommon,
    }
  })
  return param
}
defineExpose({ exportParam })

const getpropRelation = () => {
  return props.getRelation()
}

const setVisible = async (row: any) => {
  await displayDatasetViewField(row.fieldId)
  let findrow: any = allTableData.value.find((x: any) => x.bizField == row.bizField)
  let findrow1: any = tableData.value.find((x: any) => x.bizField == row.bizField)
  if (findrow) findrow.visible = !findrow.visible
  if (findrow1) findrow1.visible = !findrow1.visible
  initTableData()
}

window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss" scoped>
.color_hign {
  margin-right: 8px;
}
.dict_tag {
  margin-left: 5px;
  color: #5f99ff;
}
.table-top {
  margin: 0 10px;
  display: flex;
  .table-top-left {
    flex: 1;
    height: 45px;
    :deep(.el-checkbox) {
      margin-left: 10px;
      .el-checkbox__label {
        padding-left: 2px;
      }
    }
  }
}
.relationtable {
  margin-top: 10px;
  margin-left: 10px;
  .el-table {
    min-height: 300px;
  }
  .typeiconbox {
    display: flex;
    .typeicon {
      display: inline-block;
      font-size: 12px;
      transform: scale(0.7);
      margin-right: 3px;
      width: 20px;
      text-align: center;
    }
    span {
      margin: 0 5px;
    }
  }
  .loadbtn {
    padding: 10px 0;
    cursor: pointer;
    font-size: 12px;
    color: #7b829e;
  }
}
.previewtable {
  > span {
    display: block;
    margin-bottom: 10px;
  }
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
<style lang="scss">
.preview-dialog {
  margin-top: 40px !important;
}
</style>

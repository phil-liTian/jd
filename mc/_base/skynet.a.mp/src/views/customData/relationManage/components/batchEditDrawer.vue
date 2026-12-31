<template>
  <el-drawer v-model="drawer" title="" custom-class="batch-edit-table" direction="rtl" @close="cancle" size="95%">
    <!-- <template #title>
      <h4>编辑</h4>
    </template> -->
    <template #header>
      <el-text class="drawer-title">编辑</el-text>
    </template>
    <template #default>
      <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
        <el-table-column type="index" width="50" />
        <el-table-column prop="desc" label="所属业务表" width="120" />
        <el-table-column prop="bizField" label="BI显示字段" width="200">
          <template #header>
            <i class="redicon">*</i>
            <span>BI显示字段</span>
          </template>
          <template #default="scope">
            <el-input v-model="scope.row.bizField" />
          </template>
        </el-table-column>
        <el-table-column prop="dbField" label="业务存储字段" width="150" />
        <el-table-column prop="desc" label="中文描述" width="130">
          <template #header>
            <i class="redicon">*</i>
            <span>中文描述</span>
          </template>
          <template #default="scope">
            <el-input v-model="scope.row.desc" />
          </template>
        </el-table-column>
        <el-table-column prop="descEn" label="英文描述" width="130">
          <template #default="scope">
            <el-input v-model="scope.row.descEn" />
          </template>
        </el-table-column>
        <el-table-column prop="biType" label="BI显示字段类型" width="130">
          <template #default="scope">
            <el-select v-model="scope.row.biType">
              <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </template>
        </el-table-column>
        <el-table-column prop="bizType" label="BI业务字段类型" width="130">
          <template #default="scope">
            <el-select v-model="scope.row.bizType">
              <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </template>
        </el-table-column>
        <el-table-column prop="dbType" label="业务存储字段类型" width="140">
          <template #default="scope">
            <el-select disabled v-model="scope.row.dbType">
              <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </template>
        </el-table-column>
        <el-table-column prop="unit" label="单位（中文）" width="140">
          <template #default="scope">
            <el-input v-if="[0, 2].includes(scope.row.biType)" v-model="scope.row.unit" />
          </template>
        </el-table-column>
        <el-table-column prop="unitEn" label="单位（英文）" width="140">
          <template #default="scope">
            <el-input v-if="[0, 2].includes(scope.row.biType)" v-model="scope.row.unitEn" />
          </template>
        </el-table-column>
        <el-table-column prop="isPercent" label="百分比" width="180">
          <template #default="scope">
            <el-radio v-if="[0, 2].includes(scope.row.biType)" v-model="scope.row.isPercent" :label="true">开启</el-radio>
            <el-radio v-if="[0, 2].includes(scope.row.biType)" v-model="scope.row.isPercent" :label="false">关闭</el-radio>
            <span v-else></span>
          </template>
        </el-table-column>
        <el-table-column prop="displayType" label="保留小数" width="140">
          <template #default="scope">
            <el-select v-if="[0, 2].includes(scope.row.biType)" v-model="scope.row.displayType" style="width: 100%">
              <el-option key="0" :value="0" label="不保留" />
              <el-option key="1" :value="1" label="两位小数" />
              <el-option key="2" :value="2" label="两位小数 有则显示 无则不显示" />
            </el-select>
            <span v-else></span>
          </template>
        </el-table-column>
        <el-table-column prop="defaultZh" label="缺省值（中文）" width="140">
          <template #default="scope">
            <el-input v-model="scope.row.defaultZh" />
          </template>
        </el-table-column>
        <el-table-column prop="usages" label="字段用途" width="260">
          <template #header>
            <i class="redicon">*</i>
            <span>字段用途</span>
          </template>
          <template #default="scope">
            <el-checkbox-group v-model="scope.row.usages">
              <el-checkbox :label="4">指标</el-checkbox>
              <el-checkbox :label="2">分组</el-checkbox>
              <el-checkbox :label="1">筛选</el-checkbox>
            </el-checkbox-group>
          </template>
        </el-table-column>
        <el-table-column prop="visible" label="是否可见" width="140">
          <template #default="scope">
            <el-radio v-model="scope.row.visible" :label="true">是</el-radio>
            <el-radio v-model="scope.row.visible" :label="false">否</el-radio>
          </template>
        </el-table-column>
        <el-table-column prop="isCommon" label="是否常用字段" width="140">
          <template #default="scope">
            <el-radio v-model="scope.row.isCommon" :label="true">是</el-radio>
            <el-radio v-model="scope.row.isCommon" :label="false">否</el-radio>
          </template>
        </el-table-column>
        <el-table-column prop="position" label="显示顺序" width="140">
          <template #header>
            <i class="redicon">*</i>
            <span>显示顺序</span>
          </template>
          <template #default="scope">
            <el-input v-model="scope.row.position" @input="correctPosition(scope.row)" maxlength="6" />
          </template>
        </el-table-column>
        <el-table-column prop="joinKey" label="joinKey" width="130">
          <template #default="scope">
            <el-input v-model="scope.row.joinKey" />
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" width="150">
          <template #default="scope">
            <el-input v-model="scope.row.remark" />
          </template>
        </el-table-column>
        <template v-slot:append>
          <span
            class="loadbtn"
            v-if="editdata.length > 15 && showTableData.length < editdata.length"
            @click="appendTable"
            style="display: block; text-align: center"
            >加载更多</span
          >
          <span class="loadbtn" v-if="editdata.length >= 15 && showTableData.length == editdata.length" style="display: block; text-align: center"
            >已经到底部了</span
          >
        </template>
      </el-table>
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
import { ref, reactive, computed, watch, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import { putViewField } from '@/api/dataGather'
import dataType from '@/scripts/dataType'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  editdrawer: boolean
  editdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])

let stateeditdata = _.cloneDeep(props.editdata)
let drawer = ref(false)
drawer.value = props.editdrawer

let maxHeight = ref(0)
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 155
}
getMaxHeight()
// 字段类型字段字典
let datasetTypesList: any = dataType.datasetTypesList

const viewId = Number(route.query.viewId)
let showTableData: any = ref([])
let paging = {
  index: 1,
  size: 15,
}
const initTableDate = () => {
  showTableData.value = stateeditdata.slice(0, paging.index * paging.size)
}
initTableDate()
const appendTable = () => {
  paging.index++
  initTableDate()
}

const cancle = () => {
  emit('cancle')
}
const submit = async () => {
  let isOK = true
  const param = showTableData.value.map((x: any) => {
    const tableIdarr = x.tableId.split('_')
    const tableFieldId = x.tableFieldId.split('_')
    let param = {
      biType: x.biType,
      bizType: x.bizType,
      bizField: x.bizField,
      defaultZh: x.defaultZh,
      desc: x.desc || '中文描述',
      descEn: x.descEn,
      partitionType: x.partitionType || 0,
      displayType: x.displayType,
      fieldId: x.fieldId,
      // joinKey: '',
      position: Number(x.position) || 0,
      remark: x.remark,
      tableFieldId: Number(tableFieldId[0]),
      tableId: Number(tableIdarr[0]),
      tableJoinSequence: Number(tableIdarr[1]),
      unit: x.unit,
      unitEn: x.unitEn,
      usages: x.usages || [4, 2, 1],
      viewId: viewId,
      visible: x.visible,
      isCommon: x.isCommon,
      joinKey: x.joinKey,
      isPercent: x.isPercent || false,
    }
    if (![0, 2].includes(param.biType)) {
      param.displayType = null
      param.isPercent = false
    }
    return param
  })
  if (!isOK) {
    ElMessage.error('必填数据不能为空')
    return
  }
  await putViewField(param.filter((x: any) => x.fieldId))
  emit('submit', param)
}
const correctPosition = (row: any) => {
  if (row.position) {
    row.position = row.position.toString().replace(/[^\d]/g, '')
    if (/^0{2,}/.test(row.position)) {
      row.position = row.position.replace(/^0{2,}/, '') || '0'
    }
    if (/^0[1-9]+/.test(row.position)) {
      row.position = row.position.replace(/^0/, '') || '0'
    }
  }
}
window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss">
.batch-edit-table {
  .el-drawer__header {
    margin-bottom: 10px;
  }
  .redicon {
    color: red;
    margin-right: 3px;
    font-size: 14px;
  }
  .loadbtn {
    padding: 10px 0;
    cursor: pointer;
    font-size: 12px;
    color: #7b829e;
  }
}
</style>

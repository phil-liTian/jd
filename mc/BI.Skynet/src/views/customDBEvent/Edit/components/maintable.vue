<template>
  <el-drawer
    class="drawer-maintable"
    v-model="drawer"
    :append-to-body="true"
    :close-on-click-modal="false"
    title="数据主表"
    direction="rtl"
    size="850px"
    @close="formcancel">
    <div v-if="drawer" class="drawer-main">
      <el-form ref="ruleFormRef" :model="fieldInfo" :rules="rules" label-width="145">
        <el-form-item prop="table" label="业务表名：">
          <el-input v-model="fieldInfo.table" placeholder="请输入业务表名" />
        </el-form-item>
        <el-form-item prop="tableName" label="中文描述：">
          <el-input v-model="fieldInfo.tableName" placeholder="请输入中文描述" />
        </el-form-item>
        <el-form-item prop="tableId" label="主表Id：">
          <el-input v-model="fieldInfo.tableId" placeholder="请输入主表Id" />
        </el-form-item>
        <el-form-item prop="fullTable" label="全量表名：">
          <el-input v-model="fieldInfo.fullTable" placeholder="请输入全量表名" />
        </el-form-item>
        <el-form-item label="">
          <nodefilter class="maintablefilter" ref="fullTableFilteRef" :propdata="propdata" :filterdata="{ filter: fieldInfo.fullTableFilter }" />
        </el-form-item>
        <el-form-item prop="incrementTable" label="增量表名：">
          <el-input v-model="fieldInfo.incrementTable" placeholder="请输入增量表名" />
        </el-form-item>
        <el-form-item label="">
          <nodefilter class="maintablefilter" ref="incrementTableFilteRef" :propdata="propdata" :filterdata="{ filter: fieldInfo.incrementTableFilter }" />
        </el-form-item>
        <el-form-item prop="importSource" label="数据导入来源：">
          <el-radio-group v-model="fieldInfo.importSource">
            <el-radio label="MP">MP</el-radio>
            <el-radio label="DP">DP</el-radio>
            <el-radio label="API">API</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item prop="eventId" label="事件ID生成规则：">
          <el-button class="groupshowname" :class="{ noname: !fieldInfo.eventId.showname }" @click="editformula('eventId', 'left')">
            <DataTypeIcon v-if="fieldInfo.eventId && fieldInfo.eventId.dataType" :type="typeToNumber[fieldInfo.eventId.dataType]" />
            {{ fieldInfo.eventId.showname || '请定义事件ID生成规则' }}
            <el-icon class="el-icon--right">
              <Edit />
            </el-icon>
          </el-button>
        </el-form-item>
        <el-form-item prop="eventTime" label="事件发生时间：">
          <el-button class="groupshowname" :class="{ noname: !fieldInfo.eventTime.showname }" @click="editformula('eventTime', 'left')">
            <DataTypeIcon v-if="fieldInfo.eventTime && fieldInfo.eventTime.dataType" :type="typeToNumber[fieldInfo.eventTime.dataType]" />
            {{ fieldInfo.eventTime.showname || '请定义事件发生时间' }}
            <el-icon class="el-icon--right">
              <Edit />
            </el-icon>
          </el-button>
        </el-form-item>
        <!-- 临时 添加表字段 -->
        <el-form-item label="添加表字段：">
          <fieldTable ref="fieldTableRef" :propdata="fieldInfo.columns || []" />
        </el-form-item>
      </el-form>
    </div>
    <div class="footbtns">
      <el-button @click="formcancel">取消</el-button>
      <el-button type="primary" @click="formsubmit(ruleFormRef)">确定</el-button>
    </div>
  </el-drawer>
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
import _ from 'lodash'
import type { FormInstance, FormRules } from 'element-plus'
import formula from './formula.vue'
import nodefilter from './filter.vue'
import fieldTable from './fieldTable.vue'
import DataTypeIcon from '@/views/Event/dataTypeIcon.vue'
import componentJS from '../components/common'
import dataTypes from '@/scripts/dataType'
const typeToNumber = dataTypes.typeToNumber

const props = defineProps<{
  drawer: boolean
  nodeinfo: any
}>()
const drawer = ref(props.drawer)
const emit = defineEmits(['cancle', 'submit'])

// 数据
let propdata: any = ref([])
let filterdata = ref({})
let fieldTableData: any = ref([])

let fullTableFilteRef = ref(null)
let incrementTableFilteRef = ref(null)
let fieldTableRef = ref(null)

// form
const ruleFormRef = ref<FormInstance>()
const rules = reactive<FormRules>({
  table: [{ required: true, message: '业务表名不能为空', trigger: 'red' }],
  tableName: [{ required: true, message: '中文描述不能为空', trigger: 'red' }],
  tableId: [{ required: true, message: '主表Id不能为空', trigger: 'red' }],
  fullTable: [{ required: true, message: '全量表名不能为空', trigger: 'red' }],
  incrementTable: [{ required: true, message: '增量表名不能为空', trigger: 'red' }],
  eventId: [{ required: true, message: '规则定义不能为空', trigger: 'red' }],
  eventTime: [{ required: true, message: '事件发生时间不能为空', trigger: 'red' }],
})
let fieldInfo = ref({
  table: '',
  tableName: '',
  tableId: '',
  fullTable: '',
  incrementTable: '',
  importSource: 'MP',
  fullTableFilter: '',
  incrementTableFilter: '',
  columns: [],
  eventId: {
    alias: '',
    name: '',
    dataType: '',
    expr: '',
  },
  eventTime: {
    alias: '',
    name: '',
    dataType: '',
    expr: '',
  },
})

const initinfo = (info: any) => {
  if (info.eventId) {
    info.eventId.showname = componentJS.getshowname(info.eventId)
  }
  if (info.eventTime) {
    info.eventTime.showname = componentJS.getshowname(info.eventTime)
  }
  if (info.fullTableFilter) {
    info.fullTableFilter.conditions.forEach((x) => {
      if (x.left) {
        x.left.showname = componentJS.getshowname(x.left)
      }
      if (x.right) {
        x.right.showname = componentJS.getshowname(x.right)
      }
    })
  }
  if (info.incrementTableFilter) {
    info.incrementTableFilter.conditions.forEach((x) => {
      if (x.left) {
        x.left.showname = componentJS.getshowname(x.left)
      }
      if (x.right) {
        x.right.showname = componentJS.getshowname(x.right)
      }
    })
  }

  return info
}

if (props.nodeinfo) {
  fieldInfo.value = initinfo(props.nodeinfo)
}

const formcancel = () => {
  drawer.value = false
  emit('cancle')
}
const formsubmit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      const fullTfilter = fullTableFilteRef.value.exportparam()
      fieldInfo.value.fullTableFilter = fullTfilter
      const incrementfilter = incrementTableFilteRef.value.exportparam()
      fieldInfo.value.incrementTableFilter = incrementfilter
      const newtable = fieldTableRef.value.exportParam()
      fieldInfo.value.columns = newtable
      drawer.value = false
      emit('submit', fieldInfo.value)
    }
  })
}

// 字段编辑
let formulaVisible = ref(false)
let formulapropdata = ref()
let formulaopts = ref({})
let fieldsdata = ref([])
const editformula = (type: string, leftOrrRight: string) => {
  fieldsdata.value = []
  formulaopts.value = {
    rowidx: 1,
    type,
    leftOrrRight,
  }
  formulapropdata.value = fieldInfo.value[type]
  formulaVisible.value = true
}
const submitField = (item: any) => {
  const { type } = item.formulaopts
  fieldInfo.value[type] = item.formulaValue
}

const exportParam = () => {}

onMounted(() => {})
window.onresize = function () {}

defineExpose({ exportParam })
</script>

<style lang="scss" scoped>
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
</style>
<style lang="scss">
.drawer-maintable {
  .nodefilter {
    padding-left: 25px;
    &.hasqiefilter {
      padding-left: 40px;
    }
  }
}
</style>

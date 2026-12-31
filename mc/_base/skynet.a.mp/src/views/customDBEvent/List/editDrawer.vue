<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #title>
      <h4>新建基础事件_DB</h4>
    </template>
    <template #default>
      <el-form ref="formref" v-if="drawer" :rules="rules" :model="ruleForm" label-width="120px">
        <el-form-item label="事件ID" prop="baseEvent">
          <el-input
            v-model.number="ruleForm.baseEvent"
            maxlength="6"
            type="number"
            :disabled="copydata.baseEvent"
            placeholder="请输入事件ID，6位数字" />
        </el-form-item>
        <el-form-item label="事件名称" prop="name">
          <el-input v-model="ruleForm.name" placeholder="请输入事件名称" />
        </el-form-item>
        <el-form-item label="中文描述" prop="nameZh">
          <el-input v-model="ruleForm.nameZh" placeholder="请输入中文描述" />
        </el-form-item>
        <el-form-item label="英文描述" prop="nameEn">
          <el-input v-model="ruleForm.nameEn" placeholder="请输入英文描述" />
        </el-form-item>
        <el-form-item label="事件表" prop="table">
          <el-input v-model="ruleForm.table" placeholder="请输入事件表" />
        </el-form-item>
        <el-form-item label="污点表"><el-input v-model="ruleForm.invalidEventTable" /></el-form-item>
        <el-form-item label="实时表"><el-input v-model="ruleForm.realtimeTable" /></el-form-item>
        <addProjectTable ref="addProjectRef" :tables="ruleForm.tables" />
        <el-form-item label="实时更新"><el-switch v-model="ruleForm.isRealtime" /></el-form-item>
      </el-form>
    </template>
    <template #footer>
      <div>
        <el-button class="cancle" @click="cancle">取 消</el-button>
        <el-button type="primary" @click="submit(formref)">保 存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules, ElTreeV2 } from 'element-plus'
import addProjectTable from './addProjectTable.vue'
import { postEtlEvent, putEtlEvent } from '@/api/etl'
import { getEnums } from '@/api/eventfield'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  editdrawer: boolean
  editdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])

let drawer = ref(false)
drawer.value = props.editdrawer
const formref = ref<FormInstance>()

const validateBaseEvent = (rule: any, value: any, callback: any) => {
  if (value === '') {
    callback(new Error('不能为空'))
  } else {
    if (String(value).length != 6) {
      callback(new Error('请输入6位数字'))
    }
    callback()
  }
}
const rules = reactive<FormRules>({
  // baseEvent: [{ required: true, message: '不能为空', trigger: 'blur' }],
  baseEvent: [
    { validator: validateBaseEvent, required: true, trigger: 'blur' },
    { type: 'number', message: '请输入6位数字' },
  ],
  name: [{ required: true, message: '不能为空', trigger: 'blur' }],
  nameZh: [{ required: true, message: '不能为空', trigger: 'blur' }],
  table: [{ required: true, message: '不能为空', trigger: 'blur' }],
})
const copydata = _.cloneDeep(props.editdata)
let ruleForm: any = reactive({
  baseEvent: copydata.baseEvent || '',
  name: copydata.name || '',
  nameZh: copydata.nameZh || '',
  nameEn: copydata.nameEn || '',
  isRealtime: copydata.isRealtime || false,
  table: '',
  invalidEventTable: '',
  realtimeTable: '',
  tables: [],
  tableId: 0,
})
if (copydata.tables && copydata.tables.length > 0) {
  let matched: any = copydata.tables.find((x: any) => x.scope == 'COMMON')
  if (matched) {
    ruleForm.table = matched.table
    ruleForm.invalidEventTable = matched.invalidEventTable
    ruleForm.realtimeTable = matched.realtimeTable
    ruleForm.tableId = matched.id
    ruleForm.tables = copydata.tables.filter((x: any) => x.scope == 'CUSTOM')
  }
}
const cancle = () => {
  emit('cancle', false)
}

const addProjectRef = ref(null)
const submit = _.debounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      console.log('submit!')

      const tables = [
        {
          id: ruleForm.tableId,
          scope: 'COMMON',
          table: ruleForm.table,
          invalidEventTable: ruleForm.invalidEventTable,
          realtimeTable: ruleForm.realtimeTable,
          projects: [],
        },
      ]
      const list = addProjectRef.value.exportParam()
      list.forEach((x: any) => {
        tables.push({
          id: x.id,
          scope: 'CUSTOM',
          table: x.table,
          invalidEventTable: x.invalidEventTable,
          realtimeTable: x.realtimeTable,
          projects: x.projects,
        })
      })
      if (tables.some((x: any) => !x.table || x.table.length == 0)) {
        ElMessage.warning('事件表必填')
        return
      }
      if (tables.filter((x) => x.scope == 'CUSTOM').some((x: any) => !x.projects || x.projects.length == 0)) {
        ElMessage.warning('指定项目必填')
        return
      }
      let param: any = {
        baseEvent: ruleForm.baseEvent,
        name: ruleForm.name,
        nameZh: ruleForm.nameZh,
        nameEn: ruleForm.nameEn,
        tables,
        isRealtime: ruleForm.isRealtime,
        dataSource: 0,
      }
      if (copydata && copydata.baseEvent) {
        await putEtlEvent(param)
        ElMessage.success('更新成功')
      } else {
        await postEtlEvent(param)
        ElMessage.success('创建成功')
      }
      emit('submit', false)
    } else {
      console.log('error submit!', fields)
    }
  })
}, 300)

onMounted(() => {})
</script>

<style lang="scss" scoped>
.addcustombtn {
  margin-left: 0;
  padding-left: 0;
}
</style>

<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #header>
      <el-text class="drawer-title">{{ formdata ? '编辑业务表' : '添加业务表' }}</el-text>
    </template>
    <template #default>
      <el-form ref="formref" v-if="drawer" :rules="rules" :model="ruleForm" label-width="120px" status-icon>
        <el-form-item label="数据库实例" prop="instance"> <el-input v-model.trim="ruleForm.instance" /> </el-form-item
        ><el-form-item label="数据库" prop="database"> <el-input v-model.trim="ruleForm.database" /> </el-form-item
        ><el-form-item label="业务表" prop="tableNameEn"> <el-input v-model.trim="ruleForm.tableNameEn" @input="correctValue('tableNameEn')" /> </el-form-item
        ><el-form-item label="中文名" prop="tableNameZh"> <el-input v-model="ruleForm.tableNameZh" /> </el-form-item
        ><el-form-item label="ODS表" prop="odsTable"> <el-input v-model.trim="ruleForm.odsTable" @input="correctValue('odsTable')" /> </el-form-item
        ><el-form-item label="产品负责人" prop="productManager"> <el-input v-model.trim="ruleForm.productManager" /> </el-form-item
        ><el-form-item label="研发负责人" prop="developer"> <el-input v-model.trim="ruleForm.developer" /> </el-form-item
        ><el-form-item label="备注说明" prop="remark">
          <el-input v-model="ruleForm.remark" type="textarea" :autosize="{ minRows: 6 }" placeholder="200字以内" />
        </el-form-item> </el-form
    ></template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取 消</el-button>
        <el-button type="primary" round @click="debounce(formref)">保 存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import _ from 'lodash'
import { FormInstance, FormRules, ElTreeV2, ElLoading } from 'element-plus'
import { postDatasetTable, putDatasetTable } from '@/api/dataGather'

const props = defineProps<{
  adddrawer: boolean
  formdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])

let drawer = ref(false)
drawer.value = props.adddrawer
const formref = ref<FormInstance>()
const rules = reactive<FormRules>({
  instance: [{ required: true, message: '请输入数据库实例', trigger: 'blur' }],
  database: [{ required: true, message: '请输入数据库', trigger: 'blur' }],
  tableNameEn: [
    { required: true, message: '请输入业务表', trigger: 'blur' },
    {
      validator: (rule: any, value: any, callback: any) => {
        if (!value || value.trim().length == 0) {
          callback('请输入ODS表名')
          return
        }
        callback()
      },
      required: true,
      trigger: 'blur',
    },
  ],
  tableNameZh: [
    { required: true, message: '请输入中文名', trigger: 'blur' },
    {
      validator: (rule: any, value: any, callback: any) => {
        if (!value || value.trim().length == 0) {
          callback('请输入ODS表名')
          return
        }
        callback()
      },
      required: true,
      trigger: 'blur',
    },
  ],
  odsTable: [
    { required: true, message: '请输入ODS表名', trigger: 'blur' },
    {
      validator: (rule: any, value: any, callback: any) => {
        if (!value || value.trim().length == 0) {
          callback('请输入ODS表名')
          return
        }
        callback()
      },
      required: true,
      trigger: 'blur',
    },
  ],
})
let ruleForm: any = reactive({
  instance: '',
  database: '',
  tableNameEn: '',
  tableNameZh: '',
  odsTable: '',
  productManager: '',
  developer: '',
  remark: '',
})
if (props.formdata) {
  ruleForm = Object.assign(ruleForm, props.formdata)
}

const cancle = () => {
  emit('cancle', false)
}
const debounce = _.debounce((formEl: FormInstance | undefined) => {
  submit(formEl)
}, 200)
const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      console.log('submit!')
      try {
        let param: any = {
          instance: ruleForm.instance,
          database: ruleForm.database,
          tableNameEn: ruleForm.tableNameEn,
          tableNameZh: ruleForm.tableNameZh,
          odsTable: ruleForm.odsTable,
          productManager: ruleForm.productManager,
          developer: ruleForm.developer,
          remark: ruleForm.remark,
        }
        if (ruleForm.tableId) {
          param.tableId = ruleForm.tableId
          await putDatasetTable(param)
          emit('submit', false)
          drawer.value = false
          loadingInstance.close()
        } else {
          await postDatasetTable(param)
          emit('submit', false)
          drawer.value = false
          loadingInstance.close()
        }
      } catch (error) {
        loadingInstance.close()
      }
    } else {
      console.log('error submit!', fields)
      loadingInstance.close()
    }
  })
}
let correctValue = (key: any) => {
  if (ruleForm[key]) {
    ruleForm[key] = ruleForm[key].replace(/[^A-Za-z0-9\._-]/g, '')
  }
}
</script>

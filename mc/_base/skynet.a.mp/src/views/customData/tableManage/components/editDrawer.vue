<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #header>
      <el-text class="drawer-title">编辑字段信息</el-text>
    </template>
    <template #default>
      <el-form ref="formref" v-if="drawer" :rules="rules" :model="ruleForm" label-width="120px">
        <el-form-item label="fieldId" prop="fieldId"> <el-input disabled v-model="ruleForm.fieldId" /> </el-form-item>
        <el-form-item label="字段名称" prop="fieldNameEn"> <el-input disabled v-model="ruleForm.fieldNameEn" /> </el-form-item
        ><el-form-item label="中文描述" prop="fieldNameZh"> <el-input v-model="ruleForm.fieldNameZh" /> </el-form-item>
        <el-form-item label="字段类型" prop="typeValue">
          <el-input disabled v-model="ruleForm.typeValue" />
        </el-form-item>
        <el-form-item label="字段分区" prop="partitionType">
          <el-select style="width: 100%" v-model="ruleForm.partitionType">
            <el-option label="非分区字段" :value="0"></el-option>
            <el-option label="项目分区" :value="1"></el-option>
            <el-option label="Mall分区" :value="2"></el-option>
            <el-option label="集团分区" :value="3"> </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="配置枚举" prop="dict">
          <el-select style="width: 100%" placeholder="请选择枚举" clearable v-model="ruleForm.dict">
            <el-option v-for="(item, index) in enumList" :key="index" :label="item.name" :value="item.code">
              {{ item.id }}.{{ item.code }}<span>({{ item.name }})</span>
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="备注说明" prop="remark">
          <el-input v-model="ruleForm.remark" type="textarea" placeholder="200字以内" />
        </el-form-item> </el-form
    ></template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取 消</el-button>
        <el-button type="primary" round @click="submit(formref)">保 存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import type { FormInstance, FormRules, ElTreeV2 } from 'element-plus'
import { postDatasetTableField } from '@/api/dataGather'
import dataType from '@/scripts/dataType'
import { getEnums } from '@/api/eventfield'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  editdrawer: boolean
  editdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])

// 字段类型字段字典
let typeDictionary: any = dataType.typeDictionary

let drawer = ref(false)
drawer.value = props.editdrawer
const formref = ref<FormInstance>()
const enumList: any = reactive([])
const rules = reactive<FormRules>({
  desc: [{ required: true, message: '不能为空', trigger: 'blur' }],
  name: [{ required: true, message: '不能为空', trigger: 'blur' }],
  type: [{ required: true, message: '不能为空', trigger: 'blur' }],
})
const copydata = _.cloneDeep(props.editdata)
let ruleForm: any = reactive({
  fieldId: copydata.fieldId,
  fieldNameEn: copydata.fieldNameEn,
  fieldNameZh: copydata.fieldNameZh,
  remark: copydata.remark,
  dbType: copydata.dbType,
  typeValue: typeDictionary[copydata.dbType],
  partitionType: copydata.partitionType || 0,
  dict: copydata.dict,
})
const cancle = () => {
  emit('cancle', false)
}

const getEnumsList = async () => {
  const enumres: any = await getEnums('')
  enumList.push(...enumres)
}

const submit = _.debounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      console.log('submit!')
      let param: any = {
        fieldNameEn: ruleForm.fieldNameEn,
        fieldNameZh: ruleForm.fieldNameZh,
        remark: ruleForm.remark,
        dbType: ruleForm.dbType,
        tableId: copydata.tableId,
        fieldId: copydata.fieldId,
        partitionType: ruleForm.partitionType || 0,
        dict: ruleForm.dict,
      }
      await postDatasetTableField(param)
      emit('submit', false)
    } else {
      console.log('error submit!', fields)
    }
  })
}, 300)

onMounted(() => {
  getEnumsList()
})
</script>

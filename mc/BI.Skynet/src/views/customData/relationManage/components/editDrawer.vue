<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #header>
      <el-text class="drawer-title">编辑</el-text>
    </template>
    <template #default>
      <el-form ref="formref" v-if="drawer" :rules="rules" :model="ruleForm" label-width="130px" status-icon>
        <el-form-item label="所属业务表" prop="tableId"> <el-input disabled v-model="ruleForm.realtableId" /> </el-form-item
        ><el-form-item label="BI显示字段" prop="bizField">
          <el-input v-model="ruleForm.bizField" />
        </el-form-item>
        <el-form-item label="业务存储字段" prop="dbField"> <el-input disabled v-model="ruleForm.dbField" /> </el-form-item
        ><el-form-item label="中文描述" prop="desc"> <el-input v-model="ruleForm.desc" /> </el-form-item>
        <el-form-item label="英文描述" prop="descEn"> <el-input v-model="ruleForm.descEn" /> </el-form-item>
        <el-form-item label="BI显示字段类型" prop="biType">
          <el-select v-model="ruleForm.biType">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="BI业务字段类型" prop="bizType"
          ><el-select v-model="ruleForm.bizType">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="业务存储字段类型" prop="dbType">
          <el-select disabled v-model="ruleForm.dbType">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item v-if="[0, 2].includes(ruleForm.biType)" label="单位（中文）" prop="unit">
          <el-input v-model="ruleForm.unit" />
        </el-form-item>
        <el-form-item v-if="[0, 2].includes(ruleForm.biType)" label="单位（英文）" prop="unitEn">
          <el-input v-model="ruleForm.unitEn" />
        </el-form-item>
        <el-form-item label="百分比" v-if="[0, 2].includes(ruleForm.biType)" prop="isPercent">
          <el-radio v-model="ruleForm.isPercent" :label="true">开启</el-radio>
          <el-radio v-model="ruleForm.isPercent" :label="false">关闭</el-radio>
        </el-form-item>
        <el-form-item label="保留小数" v-if="[0, 2].includes(ruleForm.biType)" prop="displayType">
          <el-select v-model="ruleForm.displayType" style="width: 100%">
            <el-option key="0" :value="0" label="不保留" />
            <el-option key="1" :value="1" label="两位小数" />
            <el-option key="2" :value="2" label="两位小数 有则显示 无则不显示" />
          </el-select>
        </el-form-item>
        <el-form-item label="缺省值（中文）" prop="defaultZh"> <el-input v-model="ruleForm.defaultZh" /> </el-form-item>
        <el-form-item label="字段用途" prop="usages">
          <el-checkbox-group v-model="ruleForm.usages">
            <el-checkbox :label="4">指标</el-checkbox>
            <el-checkbox :label="2">分组</el-checkbox>
            <el-checkbox :label="1">筛选</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="是否可见" prop="visible">
          <el-radio v-model="ruleForm.visible" :label="true">是</el-radio>
          <el-radio v-model="ruleForm.visible" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="是否常用字段" prop="isCommon">
          <el-radio v-model="ruleForm.isCommon" :label="true">是</el-radio>
          <el-radio v-model="ruleForm.isCommon" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="显示顺序" prop="position">
          <el-input v-model="ruleForm.position" maxlength="6" @input="correctNumber('position')" />
        </el-form-item>
        <el-form-item label="joinKey" prop="joinKey">
          <el-input v-model="ruleForm.joinKey" />
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input v-model="ruleForm.remark" type="textarea" placeholder="200字以内" />
        </el-form-item> </el-form
    ></template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取消</el-button>
        <el-button type="primary" round @click="submit(formref)">保存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import type { FormInstance, FormRules, ElTreeV2 } from 'element-plus'
import { putViewField } from '@/api/dataGather'
import dataType from '@/scripts/dataType'

const router = useRouter()
const route = useRoute()
const props = defineProps<{
  editdrawer: boolean
  editdata: object
}>()
const emit = defineEmits(['cancle', 'submit'])

// 字段类型字段字典
let datasetTypesList: any = dataType.datasetTypesList

const viewId = Number(route.query.viewId)
let drawer = ref(false)
drawer.value = props.editdrawer
const formref = ref<FormInstance>()
const rules = reactive<FormRules>({
  bizField: [{ required: true, message: '不能为空', trigger: 'blur' }],
  desc: [{ required: true, message: '不能为空', trigger: 'blur' }],
  position: [{ required: true, message: '不能为空', trigger: 'blur' }],
  usages: [{ required: true, message: '不能为空', trigger: 'blur' }],
})
const copydata = _.cloneDeep(props.editdata)
let ruleForm: any = reactive({
  ...copydata,
})
ruleForm.displayType = ruleForm.displayType || 0
ruleForm.position = ruleForm.position || 0
const cancle = () => {
  emit('cancle')
}
const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      const tableIdarr = ruleForm.tableId.split('_')
      const tableFieldIdarr = ruleForm.tableFieldId.split('_')
      let param: any = [
        {
          biType: ruleForm.biType,
          bizType: ruleForm.bizType,
          bizField: ruleForm.bizField,
          defaultZh: ruleForm.defaultZh,
          desc: ruleForm.desc,
          descEn: ruleForm.descEn,
          displayType: ruleForm.displayType || 0,
          fieldId: ruleForm.fieldId,
          position: ruleForm.position,
          remark: ruleForm.remark,
          tableFieldId: ruleForm.tableFieldId,
          tableId: ruleForm.tableId,
          tableJoinSequence: Number(tableIdarr[1]),
          unit: ruleForm.unit,
          unitEn: ruleForm.unitEn,
          usages: ruleForm.usages,
          viewId: viewId,
          visible: ruleForm.visible,
          isCommon: ruleForm.isCommon,
          joinKey: ruleForm.joinKey,
          isPercent: ruleForm.isPercent || false,
        },
      ]
      param.forEach((x: any) => {
        if (![0, 2].includes(x.biType)) {
          x.displayType = null
          x.isPercent = false
        }
      })
      let putparam = _.cloneDeep(param)
      putparam[0].tableFieldId = Number(tableFieldIdarr[0])
      putparam[0].tableId = Number(tableIdarr[0])
      if (putparam[0].fieldId) {
        await putViewField(putparam)
      }
      emit('submit', param)
    } else {
      console.log('error submit!', fields)
    }
  })
}
const correctNumber = (key: any) => {
  if (ruleForm[key]) {
    ruleForm[key] = ruleForm[key].toString().replace(/[^\d]/g, '')
    if (/^0{2,}/.test(ruleForm[key])) {
      ruleForm[key] = ruleForm[key].replace(/^0{2,}/, '') || '0'
    }
    if (/^0[1-9]+/.test(ruleForm[key])) {
      ruleForm[key] = ruleForm[key].replace(/^0/, '') || '0'
    }
  }
}
</script>

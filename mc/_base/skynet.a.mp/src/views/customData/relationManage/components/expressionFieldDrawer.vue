<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancle">
    <template #header>
      <el-text class="drawer-title">{{ drawerTitle }}</el-text>
    </template>
    <template #default>
      <el-form ref="formref" :rules="rules" :model="modelForm" label-width="140px" status-icon>
        <el-form-item label="BI显示字段" prop="bizField">
          <el-input v-model="modelForm.bizField" />
        </el-form-item>
        <el-form-item label="业务存储字段" prop="dbField">
          <el-input v-model="modelForm.dbField" />
        </el-form-item>
        <el-form-item label="表达式" prop="expression"> <el-input v-model="modelForm.expression" type="textarea" /></el-form-item
        ><el-form-item label="中文描述" prop="desc"> <el-input v-model="modelForm.desc" /> </el-form-item>
        <el-form-item label="英文描述" prop="descEn"> <el-input v-model="modelForm.descEn" /> </el-form-item>
        <el-form-item label="BI显示字段类型" prop="biType">
          <el-select v-model="modelForm.biType" style="width: 100%">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="BI业务字段类型" prop="bizType"
          ><el-select v-model="modelForm.bizType" style="width: 100%">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="业务存储字段类型" prop="dbType">
          <el-select v-model="modelForm.dbType" style="width: 100%">
            <el-option v-for="item in datasetTypesList" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item v-if="[0, 2].includes(modelForm.biType)" label="单位（中文）" prop="unit">
          <el-input v-model="modelForm.unit" />
        </el-form-item>
        <el-form-item v-if="[0, 2].includes(modelForm.biType)" label="单位（英文）" prop="unitEn">
          <el-input v-model="modelForm.unitEn" />
        </el-form-item>
        <el-form-item label="百分比" v-if="[0, 2].includes(modelForm.biType)" prop="isPercent">
          <el-radio v-model="modelForm.isPercent" :label="true">开启</el-radio>
          <el-radio v-model="modelForm.isPercent" :label="false">关闭</el-radio>
        </el-form-item>
        <el-form-item label="保留小数" v-if="[0, 2].includes(modelForm.biType)" prop="displayType">
          <el-select v-model="modelForm.displayType" style="width: 100%">
            <el-option key="0" :value="0" label="不保留" />
            <el-option key="1" :value="1" label="两位小数" />
            <el-option key="2" :value="2" label="两位小数 有则显示 无则不显示" />
          </el-select>
        </el-form-item>
        <el-form-item label="缺省值（中文）" prop="defaultZh">
          <el-input v-model="modelForm.defaultZh" />
        </el-form-item>
        <el-form-item label="字段用途" prop="usages">
          <el-checkbox-group v-model="modelForm.usages">
            <el-checkbox :label="4">指标</el-checkbox>
            <el-checkbox :label="2">分组</el-checkbox>
            <el-checkbox :label="1">筛选</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="是否可见" prop="visible">
          <el-radio v-model="modelForm.visible" :label="true">是</el-radio>
          <el-radio v-model="modelForm.visible" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="是否常用字段" prop="isCommon">
          <el-radio v-model="modelForm.isCommon" :label="true">是</el-radio>
          <el-radio v-model="modelForm.isCommon" :label="false">否</el-radio>
        </el-form-item>
        <el-form-item label="显示顺序" prop="position">
          <el-input v-model="modelForm.position" maxlength="6" @input="correctNumber('position')" />
        </el-form-item>
        <el-form-item label="joinKey" prop="joinKey">
          <el-input v-model="modelForm.joinKey" />
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input v-model="modelForm.remark" type="textarea" placeholder="200字以内" />
        </el-form-item> </el-form
    ></template>
    <template #footer>
      <div>
        <el-button class="cancle" round @click="cancle">取消</el-button>
        <el-button type="primary" round @click="submit()">保存</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts">
import { ref, reactive, defineComponent, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import type { FormInstance, FormRules } from 'element-plus'
import dataType from '@/scripts/dataType'
import { upsertexpression } from '@/api/eventfield'
export default defineComponent({
  name: 'expressionFieldDrawer',
  props: {
    field: {
      type: Object,
    },
  },
  setup(props, context) {
    const drawer = ref(true)
    const modelForm: any = reactive({})
    const rules = reactive<FormRules>({
      bizField: [{ required: true, message: '不能为空', trigger: 'blur' }],
      dbField: [{ required: true, message: '不能为空', trigger: 'blur' }],
      expression: [{ required: true, message: '不能为空', trigger: 'blur' }],
      biType: [{ required: true, message: '不能为空', trigger: 'blur' }],
      bizType: [{ required: true, message: '不能为空', trigger: 'blur' }],
      dbType: [{ required: true, message: '不能为空', trigger: 'blur' }],
      desc: [{ required: true, message: '不能为空', trigger: 'blur' }],
      position: [{ required: true, message: '不能为空', trigger: 'blur' }],
      usages: [{ required: true, message: '不能为空', trigger: 'blur' }],
    })
    const cancle = () => {
      context.emit('colse')
    }
    const formref = ref(null)
    const drawerTitle = ref('新增')
    const datasetTypesList = ref(dataType.datasetTypesList)
    const route = useRoute()
    const viewId = Number(route.query.viewId)
    const submit = async (formEl: FormInstance | undefined) => {
      let from = formref.value as any
      await from.validate(async (valid: boolean) => {
        if (valid) {
          let param: any = {
            dbType: modelForm.dbType,
            biType: modelForm.biType,
            bizType: modelForm.bizType,
            bizField: modelForm.bizField,
            dbField: modelForm.dbField,
            defaultZh: modelForm.defaultZh,
            desc: modelForm.desc,
            expression: modelForm.expression,
            descEn: modelForm.descEn,
            displayType: modelForm.displayType || 0,
            fieldId: modelForm.fieldId,
            viewId: viewId,
            position: modelForm.position,
            remark: modelForm.remark,
            unit: modelForm.unit,
            unitEn: modelForm.unitEn,
            usages: modelForm.usages,
            visible: modelForm.visible,
            isCommon: modelForm.isCommon,
            joinKey: modelForm.joinKey,
            isPercent: modelForm.isPercent || false,
          }
          if (![0, 2].includes(param.biType)) {
            param.displayType = null
            param.isPercent = false
          }
          await upsertexpression(param)
          context.emit('refresh')
        } else {
          console.log('error submit!')
        }
      })
    }
    const correctNumber = (key: any) => {
      if (modelForm[key]) {
        modelForm[key] = modelForm[key].toString().replace(/[^\d]/g, '')
        if (/^0{2,}/.test(modelForm[key])) {
          modelForm[key] = modelForm[key].replace(/^0{2,}/, '') || '0'
        }
        if (/^0[1-9]+/.test(modelForm[key])) {
          modelForm[key] = modelForm[key].replace(/^0/, '') || '0'
        }
      }
    }
    onMounted(() => {
      Object.assign(modelForm, props.field)
      modelForm.usages = modelForm.usages || [4, 2, 1]
      modelForm.displayType = modelForm.displayType || 0
      modelForm.isPercent = modelForm.isPercent || false
      modelForm.position = modelForm.position || 0
      if (!modelForm.id) {
        modelForm.visible = true
        modelForm.isCommon = true
      }
    })
    return { drawer, drawerTitle, datasetTypesList, modelForm, rules, formref, correctNumber, submit, cancle }
  },
})
</script>

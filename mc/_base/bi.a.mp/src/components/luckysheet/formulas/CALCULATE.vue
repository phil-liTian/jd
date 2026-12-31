<template>
  <div class="formula-item">
    <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" label-width="65" @submit.prevent>
      <el-form-item label="公式内容" prop="formula" required>
        <el-input v-model="ruleForm.formula" />
      </el-form-item>
    </el-form>
    <div class="notes">
      <b><span>fx</span>(CALCULATE) 说明</b>
      <p>可作用于当前使用公式的单元格进行跨格之间的计算</p>
      <br />
      <b>公式内容</b>
      <p>支持使用Excel公式，例如 IF、ISERROR、SUM等条件、逻辑、运算等函数</p>
      <p>公式内容同时支持使用层次坐标，如：{列序号}{行序号} + 运算符 + {列序号}{行序号}</p>
      <p>运算符支持包括常见的+ - * / 等</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, reactive, inject, computed, watch } from 'vue'
import _ from 'lodash'
import type { FormInstance, FormRules } from 'element-plus'

/*------------------------------------ 初始 start --------------------------------------------*/
const props = defineProps<{
  propFormulasInfo?: any
}>()
const emit = defineEmits(['submit', 'close', 'update'])

interface RuleForm {
  formula: string
}

const ruleFormRef = ref<FormInstance>()
const ruleForm = reactive<RuleForm>({
  formula: '',
})
const rules = reactive<FormRules<RuleForm>>({
  formula: [{ required: true, message: '公式内容不能为空', trigger: 'blur' }],
})

const init = async () => {
  if (props.propFormulasInfo) {
    const parameter = typeof props.propFormulasInfo.parameter == 'string' ? JSON.parse(props.propFormulasInfo.parameter) : props.propFormulasInfo.parameter
    ruleForm.formula = parameter.formula
  }
}
/*------------------------------------ 初始 end --------------------------------------------*/

const exportParam = async () => {
  if (!ruleFormRef.value) return
  let param = null
  await ruleFormRef.value.validate((valid) => {
    if (valid) {
      param = {
        type: 'CALCULATE',
        parameter: ruleForm,
      }
    } else {
      console.log('error submit!')
      return false
    }
  })
  return param
}
const exportInitParam = () => {
  return {
    type: 'CALCULATE',
    parameter: { formula: '' },
  }
}
watch(
  () => _.cloneDeep(ruleForm),
  (newLen, oldLen) => {
    if (JSON.stringify(newLen) != JSON.stringify(oldLen)) {
      emit('update')
    }
  },
  { deep: true },
)
onMounted(() => {
  init()
})
defineExpose({ exportParam, exportInitParam })
</script>

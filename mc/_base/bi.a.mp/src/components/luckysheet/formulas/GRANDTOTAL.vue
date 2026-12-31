<template>
  <div class="formula-item">
    <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" label-width="65">
      <el-form-item label="计算函数" prop="aggregation" required>
        <el-select v-model="ruleForm.aggregation" placeholder="请选择">
          <el-option label="SUM" value="SUM" />
          <el-option label="AVERAGE" value="AVERAGE" />
        </el-select>
      </el-form-item>
      <el-form-item label="指标单元格" prop="valueCellPos" required>
        <el-input v-model="ruleForm.valueCellPos" placeholder="如 A1" />
      </el-form-item>
      <el-form-item label="计算方式" prop="type" required>
        <el-radio-group v-model="ruleForm.type">
          <el-radio value="Col">列计算</el-radio>
          <el-radio value="Row">行计算</el-radio>
          <el-radio value="Grand">数组计算</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
    <div class="notes">
      <b><span>fx</span>(GRANDTOTAL) 说明</b>
      <p>对某一个数据指标使用指定的计算函数，返回一系列纵向、横向单元格的汇总计算</p>
      <br />
      <b>计算函数</b>
      <p>用于计算分类汇总的函数</p>
      <b>指标单元格</b>
      <p>汇总指标（度量）字段所在的单元格位置</p>
      <b>计算方式</b>
      <p>指定指标汇总的方向，包括列计算、列计算、数组计算</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, reactive, inject, computed, watch } from 'vue'
import _ from 'lodash'
import type { FormInstance, FormRules } from 'element-plus'

// 注入响应式的值

/*------------------------------------ 初始 start --------------------------------------------*/
const props = defineProps<{
  propFormulasInfo?: any
}>()
const emit = defineEmits(['submit', 'close', 'update'])

interface RuleForm {
  aggregation: string
  valueCellPos: string
  type: string
  displayCellPos: string
}
const ruleFormRef = ref<FormInstance>()
const ruleForm = reactive<RuleForm>({
  aggregation: 'SUM',
  valueCellPos: '',
  type: 'Col',
  displayCellPos: '',
})
const rules = reactive<FormRules<RuleForm>>({
  aggregation: [{ required: true, message: '计算函数不能为空', trigger: 'blur' }],
  valueCellPos: [{ required: true, message: '指标单元格不能为空', trigger: 'blur' }],
  type: [{ required: true, message: '总计方式不能为空', trigger: 'blur' }],
})

const init = async () => {
  if (props.propFormulasInfo) {
    const parameter = typeof props.propFormulasInfo.parameter == 'string' ? JSON.parse(props.propFormulasInfo.parameter) : props.propFormulasInfo.parameter
    ruleForm.aggregation = parameter.aggregation
    ruleForm.valueCellPos = parameter.valueCellPos
    ruleForm.type = parameter.type
    ruleForm.displayCellPos = parameter.displayCellPos || ''
  }
}
const getEchoValue = () => {
  if (ruleForm.valueCellPos) {
    const types = {
      Grand: 'G',
      Row: 'R',
      Col: 'C',
    }
    return `=GRANDTOTAL(${ruleForm.aggregation},${ruleForm.valueCellPos},${types[ruleForm.type]})`
  } else {
    return `=GRANDTOTAL(${ruleForm.aggregation})`
  }
}

/*------------------------------------ 初始 end --------------------------------------------*/

const exportParam = async () => {
  if (!ruleFormRef.value) return
  let param = null
  await ruleFormRef.value.validate((valid) => {
    if (valid) {
      const echoValue = getEchoValue()
      param = {
        type: 'GRANDTOTAL',
        parameter: ruleForm,
        echoValue,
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
    type: 'GRANDTOTAL',
    parameter: { aggregation: 'SUM', valueCellPos: '', type: 'Col', displayCellPos: '' },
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
<style lang="scss" scoped>
.el-radio-group {
  display: block;
  .el-radio {
    display: block;
  }
}
</style>

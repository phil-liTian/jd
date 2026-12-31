<template>
  <div class="formula-item">
    <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" label-width="65">
      <el-form-item label="计算函数" prop="aggregation" required>
        <el-select v-model="ruleForm.aggregation" placeholder="请选择">
          <el-option label="SUM" value="SUM" />
          <el-option label="AVERAGE" value="AVERAGE" />
        </el-select>
      </el-form-item>
      <el-form-item label="分组字段单元格" prop="sectionCellPos" required>
        <el-input v-model="ruleForm.sectionCellPos" placeholder="如 A1" />
      </el-form-item>
      <el-form-item label="指标单元格" prop="valueCellPos" required>
        <el-input v-model="ruleForm.valueCellPos" placeholder="如 B1" />
      </el-form-item>
    </el-form>
    <div class="notes">
      <b><span>fx</span>(SUBTOTAL) 说明</b>
      <p>对某一个数据指标使用指定的计算函数，返回一系列纵向、横向单元格的分类汇总计算</p>
      <br />
      <b>计算函数</b>
      <p>用于计算分类汇总的函数</p>
      <b>分组字段单元格</b>
      <p>指定计算小计的分组（维度）字段所在的单元格位置</p>
      <b>指标单元格</b>
      <p>指定计算小计的指标（度量）字段所在的单元格位置</p>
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
  aggregation: string
  sectionCellPos: string
  valueCellPos: string
  displayCellPos: string
}

const ruleFormRef = ref<FormInstance>()
const ruleForm = reactive<RuleForm>({
  aggregation: 'SUM',
  sectionCellPos: '',
  valueCellPos: '',
  displayCellPos: '',
})
const rules = reactive<FormRules<RuleForm>>({
  aggregation: [{ required: true, message: '计算函数不能为空', trigger: 'blur' }],
  sectionCellPos: [{ required: true, message: '分组字段单元格不能为空', trigger: 'blur' }],
  valueCellPos: [{ required: true, message: '指标单元格不能为空', trigger: 'blur' }],
})

const init = async () => {
  if (props.propFormulasInfo) {
    const parameter = typeof props.propFormulasInfo.parameter == 'string' ? JSON.parse(props.propFormulasInfo.parameter) : props.propFormulasInfo.parameter
    ruleForm.aggregation = parameter.aggregation
    ruleForm.sectionCellPos = parameter.sectionCellPos
    ruleForm.valueCellPos = parameter.valueCellPos
    ruleForm.displayCellPos = parameter.displayCellPos || ''
  }
}

const getEchoValue = () => {
  if (ruleForm.sectionCellPos && ruleForm.valueCellPos) {
    return `=SUBTOTAL(${ruleForm.aggregation},${ruleForm.sectionCellPos},${ruleForm.valueCellPos})`
  } else {
    return `=SUBTOTAL(${ruleForm.aggregation})`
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
        type: 'SUBTOTAL',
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
    type: 'SUBTOTAL',
    parameter: { aggregation: 'SUM', sectionCellPos: '', valueCellPos: '', displayCellPos: '' },
  }
}
watch(
  () => _.cloneDeep(ruleForm),
  (newLen, oldLen) => {
    if (JSON.stringify(newLen) != JSON.stringify(oldLen) && (ruleForm.sectionCellPos || ruleForm.valueCellPos)) {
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

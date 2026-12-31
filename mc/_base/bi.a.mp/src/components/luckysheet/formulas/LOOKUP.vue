<template>
  <div class="formula-item">
    <el-form ref="ruleFormRef" :model="ruleForm" :rules="rules" label-width="65">
      <el-form-item label="计算函数" prop="aggregation" required>
        <el-select popper-class="" v-model="ruleForm.aggregation" placeholder="请选择">
          <el-option label="SUM" value="SUM" />
          <el-option label="AVERAGE" value="AVERAGE" />
        </el-select>
      </el-form-item>
      <el-form-item prop="alias" label="查找值" required>
        <div style="flex: 1">
          <el-form-item>
            <el-select popper-class="" v-model="ruleForm.datasetID" placeholder="请选择" @change="changeDataset">
              <el-option
                v-for="datasetItem in cardList"
                :label="(datasetItem.chartSetting && datasetItem.chartSetting.nameCN) || datasetItem.name"
                :value="datasetItem.customid"
              />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-select popper-class="" v-model="ruleForm.alias" placeholder="请选择">
              <el-option v-for="columnItem in columnsList" :label="columnItem.title" :value="columnItem.fullAlias" />
            </el-select>
          </el-form-item>
        </div>
      </el-form-item>
      <el-form-item label="条件字段及位置" prop="conditions" required>
        <div class="conditions-item" :class="{ 'last-conditions-item': idx == ruleForm.conditions.length - 1 }" v-for="(item, idx) in ruleForm.conditions">
          <el-select popper-class="" v-model="item.alias" placeholder="请选择">
            <el-option v-for="columnItem in conditionsList" :label="columnItem.title" :value="columnItem.fullAlias" />
          </el-select>
          <el-input v-model="item.cellPos" placeholder="如 A1" />
          <el-icon v-if="ruleForm.conditions.length > 1" class="del-icon" @click="delItem(idx)"><Close /></el-icon>
        </div>
      </el-form-item>
      <el-button class="addcondition-btn" type="primary" link @click="addItem"><i class="plusicon">+</i>条件字段</el-button>
    </el-form>
    <div class="notes">
      <b><span>fx</span>(LOOKUP) 说明</b>
      <p>在指定的视图中按照一个或者多个搜索条件查找视图内某个指标并按照指定的计算函数进行分类汇总,计算结果返回到与搜索所在单元格内</p>
      <br />
      <b>计算函数</b>
      <p>用于计算分类汇总的函数</p>
      <b>查找值</b>
      <p>查找卡片内某个字段的值</p>
      <b>条件字段及位置</b>
      <p>要搜索的条件字段以及字段所在的单元格位置</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, reactive, inject, computed, watch } from 'vue'
import _ from 'lodash'
import type { FormInstance, FormRules } from 'element-plus'

// 注入响应式的值
const cardList = inject('cardList')
const sheetAllData = inject('sheetAllData')

/*------------------------------------ 初始 start --------------------------------------------*/
const props = defineProps<{
  propFormulasInfo?: any
}>()
const emit = defineEmits(['submit', 'close', 'update'])

interface RuleForm {
  aggregation: string
  datasetID: string
  alias: string
  conditions: []
}
const validatorConditions = (rule: any, value: any, callback: any) => {
  const findEmpty = value.find((x) => !x.cellPos)
  if (findEmpty) {
    callback(new Error('条件字段及位置不能为空'))
  } else {
    callback()
  }
}

const ruleFormRef = ref<FormInstance>()
const ruleForm = reactive<RuleForm>({
  aggregation: 'SUM',
  datasetID: '',
  alias: '',
  conditions: [],
})
const rules = reactive<FormRules<RuleForm>>({
  aggregation: [{ required: true, message: '计算函数不能为空', trigger: 'blur' }],
  datasetID: [{ required: true, message: '查找值不能为空', trigger: 'blur' }],
  alias: [{ required: true, message: '查找值不能为空', trigger: 'blur' }],
  conditions: [{ required: true, validator: validatorConditions, trigger: 'blur' }],
})

const columnsList = ref([]) // 查找值字段
const conditionsList = ref([]) // 条件字段
const allColumnsList = ref([])

const init = async () => {
  allColumnsList.value = cardList.value.flatMap((x) => x.columns || [])
  if (props.propFormulasInfo) {
    const parameter = typeof props.propFormulasInfo.parameter == 'string' ? JSON.parse(props.propFormulasInfo.parameter) : props.propFormulasInfo.parameter
    ruleForm.aggregation = parameter.aggregation
    ruleForm.datasetID = parameter.datasetID
    ruleForm.alias = parameter.alias
    ruleForm.conditions = parameter.conditions
    if (!ruleForm.conditions.length) {
      addItem()
    }

    const findcard = cardList.value.find((x) => x.customid == ruleForm.datasetID)
    columnsList.value = (findcard && findcard.columns.filter((x) => !['Group', 'Rate'].includes(x.usage))) || []
  } else {
    addItem()
    columnsList.value = []
  }

  let sheetFields = []
  sheetAllData.value[0].celldata.forEach((x) => {
    if (x.v && x.v.myv) {
      const { formulaSettings } = JSON.parse(x.v.myv)
      const alias = formulaSettings?.parameter?.alias || ''
      if (formulaSettings && formulaSettings.type == 'HOOK' && alias) {
        sheetFields.push(alias)
      }
    } else {
      return false
    }
  })
  conditionsList.value = allColumnsList.value.filter((x) => x.usage === 'Group' && x.customid == ruleForm.datasetID)
}
/*------------------------------------ 初始 end --------------------------------------------*/

const changeDataset = (item) => {
  ruleForm.alias = ''
  columnsList.value = cardList.value.find((x) => x.customid == item).columns.filter((x) => !['Group', 'Rate'].includes(x.usage))
  conditionsList.value = allColumnsList.value.filter((x) => x.usage === 'Group' && x.customid == item)
}
const addItem = async () => {
  const newitem = {
    alias: '',
    cellPos: '',
  }
  ruleForm.conditions.push(newitem)
}
const delItem = (idx: number) => {
  ruleForm.conditions.splice(idx, 1)
}
const getEchoValue = () => {
  const findCard = cardList.value.find((x) => x.customid == ruleForm.datasetID)
  const findAlias = columnsList.value.find((x) => x.fullAlias == ruleForm.alias)
  const findConditions = ruleForm.conditions.map((x) => {
    const findItem = conditionsList.value.find((c) => c.fullAlias == x.alias)
    return {
      ...findItem,
      ...x,
    }
  })
  let conditionsName = ''
  findConditions.forEach((x) => {
    conditionsName += `,${x.title}:${x.cellPos}`
  })
  if (findCard && findAlias) {
    return `=LOOKUP(${(ruleForm.aggregation, findCard.chartSetting.nameCN)}.${findAlias.title}${conditionsName})`
  } else {
    return `=LOOKUP(${ruleForm.aggregation})`
  }
}

const exportParam = async () => {
  if (!ruleFormRef.value) return
  let param = null
  await ruleFormRef.value.validate((valid) => {
    if (valid) {
      const echoValue = getEchoValue()
      param = {
        type: 'LOOKUP',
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
    type: 'LOOKUP',
    parameter: { aggregation: 'SUM', datasetID: '', alias: '', conditions: [] },
  }
}

watch(
  () => _.cloneDeep(ruleForm),
  (newLen, oldLen) => {
    if (JSON.stringify(newLen) != JSON.stringify(oldLen) && ruleForm.datasetID) {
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

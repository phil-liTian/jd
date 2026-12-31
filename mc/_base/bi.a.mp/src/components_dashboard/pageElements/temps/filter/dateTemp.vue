<template>
  <el-form ref="ruleFormRef" :model="formData.filterConfig" :rules="rules" label-width="80px" style="margin-top: 50px" v-if="filterStep === 2">
    <el-form-item label="字段名称" prop="fieldName">
      <el-input v-model="formData.filterConfig.fieldName" placeholder="请输入字段名称" style="width: 60%" clearable></el-input>
    </el-form-item>
    <el-form-item label="默认值" prop="dateType" style="margin-top: -10px">
      <div class="my-4 flex items-center text-sm">
        <extDatetime
          :key="JSON.stringify(formData.filterConfig.chartTime) + '1357'"
          :proptimeidx="0"
          :showType="1"
          :propDate="formData.filterConfig.chartTime"
          :undefault="true"
          @timechange="
            (item) => {
              timechange(item)
            }
          "
        />
      </div>
    </el-form-item>
    <el-form-item label="显示名称" prop="showName" style="margin-top: -10px">
      <el-switch v-model="formData.filterConfig.showName" class="ml-2" style="--el-switch-on-color: #ff8500" />
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import extDatetime from '@/components/datetime/index.vue'

const ruleFormRef = ref()
const props = defineProps({
  propcontent: {
    type: String,
    default: '',
  },
  filterStep: Number,
})
const formData = reactive({
  filterType: 'date',
  filterConfig: {
    fieldName: '', //字段名称
    chartTime: [
      {
        mode: 'Relative',
        relative: {
          unit: 'Day',
          defines: [
            {
              unitValue: '0',
            },
          ],
        },
      },
    ],
    showName: false, //显示名称
    filterWidth: '',
  },
  reportRelate: [], //关联报表及字段
  location: 'Dashboard',
})
const timechange = (item) => {
  formData.filterConfig.chartTime = (item && [item]) || []
}
const rules = reactive({
  fieldName: [{ required: true, trigger: 'change', message: '请输入字段名称' }],
})

const validate = async () => {
  await ruleFormRef.value.validate((valid: boolean, fields: any) => {
    emit('validate', valid)
  })
}

const emit = defineEmits(['update:modelValue', 'update:filterType', 'update:filterStep', 'validate'])

onMounted(() => {
  if (props.propcontent) {
    Object.assign(formData, JSON.parse(JSON.stringify(props.propcontent)))
  }
})

const exportParam = () => {
  return formData
}

const initReportRelate = (data) => {
  formData.reportRelate = JSON.parse(JSON.stringify(data))
}
const reductionFormData = () => {
  Object.assign(formData, {
    filterType: 'date',
    filterConfig: {
      fieldName: '', //字段名称
      chartTime: [
        {
          mode: 'Relative',
          relative: {
            unit: 'Day',
            defines: [
              {
                unitValue: '0',
              },
            ],
          },
        },
      ],
      showName: false, //显示名称
      filterWidth: '',
    },
    reportRelate: [], //关联报表及字段
    location: 'Dashboard',
  })
}
defineExpose({ exportParam, validate, initReportRelate, reductionFormData })
</script>

<style lang="scss" scoped>
.custom-tree-node {
  flex: 1;
  display: flex;
  align-items: center;
  font-size: 14px;
  padding-right: 8px;
}
</style>

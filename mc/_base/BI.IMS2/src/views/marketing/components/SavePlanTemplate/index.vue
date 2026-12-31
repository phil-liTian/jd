<template>
  <el-dialog v-model="dialogVisible" align-center :title="options.title" width="600" style="max-width: 90%">
    <el-form ref="ruleformDataRef" :model="formData" :rules="rulesformData" label-width="auto" style="width: 100%">
      <el-form-item label="模板名称：" prop="name">
        <el-input v-model.trim="formData.name" placeholder="请输入模板名称" clearable style="width: 320px"></el-input>
      </el-form-item>
      <el-form-item label="模板属性：" prop="property">
        <el-select v-model="formData.property" style="width: 320px" placeholder="请选择">
          <el-option v-for="item in propertyList" :key="item.value" :label="item.label" :value="item.value"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="执行方式：" prop="type">
        {{ getTypeName(formData.type) }}
      </el-form-item>
      <el-form-item v-if="formData.type === 3 && formData.remark" label="执行时间：" prop="remark">
        {{ getRemark(formData.remark) }}
      </el-form-item>
      <el-form-item label="营销场景：" prop="categoryID">
        <el-select v-model="formData.categoryID" style="width: 320px" placeholder="请选择">
          <el-option v-for="(item, index) in categoryList" :key="index" :label="item.label" :value="item.value"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="模板描述：" prop="desc">
        <el-input type="textarea" v-model.trim="formData.desc" maxlength="100" placeholder="100个字以内" :rows="8" clearable style="width: 420px"></el-input>
      </el-form-item>
      <el-form-item label="显示顺序：" prop="sortWeight">
        <el-input v-model.number="formData.sortWeight" placeholder="请输入" v-input.int clearable style="width: 320px"></el-input>
        <el-popover placement="bottom-start" :width="200" content="数字越大越靠前">
          <template #reference>
            <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
          </template>
        </el-popover>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancelDialog">取消</el-button>
        <el-button round type="primary" @click="handleConfirmDialog">确认</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'

const rulesformData = reactive<FormRules<RuleForm>>({
  name: [{ required: true, message: '请输入模板名称', trigger: 'blur' }],
  categoryID: [
    {
      required: true,
      message: '请选择营销场景',
      trigger: 'change',
      validator: (rule, value, callback) => {
        if (value === '') {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  desc: [
    { required: true, message: '请输入模板描述', trigger: 'blur' },
    { max: 100, message: '模板描述最多100字', trigger: 'blur' },
  ],
  sortWeight: [{ required: true, message: '请输入', trigger: 'blur' }],
})

const sendCycleList = reactive([
  {
    label: '每日',
    value: 'day',
  },
  {
    label: '每周',
    value: 'week',
  },
  {
    label: '每月',
    value: 'month',
  },
])

const sendCycleValueList = reactive([
  {
    label: '一',
    value: 1,
  },
  {
    label: '二',
    value: 2,
  },
  {
    label: '三',
    value: 3,
  },
  {
    label: '四',
    value: 4,
  },
  {
    label: '五',
    value: 5,
  },
  {
    label: '六',
    value: 6,
  },
  {
    label: '日',
    value: 7,
  },
])

const typeList = reactive([
  {
    label: '事件触发',
    value: 2,
  },
  {
    label: '周期执行',
    value: 3,
  },
  {
    label: '单次执行',
    value: 1,
  },
])

const categoryList = ref([])

const propertyList = reactive([
  {
    label: '非固定',
    value: 0,
  },
  {
    label: '固定',
    value: 1,
  },
])

const formData = ref({
  id: null,
  name: '',
  desc: '',
  remark: '',
  categoryID: '',
  planID: 0,
  projectID: 0,
  type: 0,
  sortWeight: 0,
  property: 0,
})

const ruleformDataRef = ref(null)
const dialogVisible = ref(false)
const options = ref({})

const resetForm = (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  formEl.resetFields()
  callback && callback()
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const handleCancelDialog = () => {
  resetForm(ruleformDataRef.value, () => {
    dialogVisible.value = false
  })
}
const handleConfirmDialog = () => {
  submitForm(ruleformDataRef.value, () => {
    options.value?.success({
      result: formData.value,
      done: () => {
        dialogVisible.value = false
      },
    })
  })
}

const init = (e) => {
  options.value = e
  formData.value = { ...formData.value, ...e.data }
  dialogVisible.value = true
  getCategoryList()
}

const getCategoryList = async () => {
  const res: any = await getPlanTempCategories({})
  if (res?.bizCode === 1 && res.data) {
    let result = res.data.map((item) => {
      return {
        label: item.name,
        value: +item.id,
      }
    })
    categoryList.value = result
  }
}

const getSendCycleName = (value) => {
  return sendCycleList.find((item) => item.value === value)?.label || ''
}

const getSendCycleValueName = (type, value) => {
  if (type === 'week') {
    return sendCycleValueList.find((item) => item.value === value)?.label || ''
  } else if (type === 'month') {
    return value + '号'
  } else {
    return ''
  }
}

const getRemark = (remark) => {
  if (!remark) return ''
  const d = remark.split('|')
  const sendCycle = d[0]
  const sendCycleValue = d[1]
  const sendCycleHour = d[2]

  const sendCycleName = getSendCycleName(sendCycle)
  const sendCycleValueName = sendCycleValue ? getSendCycleValueName(sendCycle, sendCycleValue) : ''
  const sendCycleHourName = sendCycleHour + ':00'

  return `${sendCycleName}${sendCycleValueName ? ' ' + sendCycleValueName + ' ' : ' '}${sendCycleHourName}`
}

const getTypeName = (value) => {
  return typeList.find((item) => item.value === value)?.label
}

defineExpose({
  init,
})
</script>

<style class="scss" scope></style>

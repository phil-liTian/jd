<template>
  <el-dialog @close="handleClose" v-model="dialogVisible" :title="title" :append-to-body="true" width="50%" align-center style="max-width: 90%">
    <div>
      <el-table :data="tableData" stripe border style="width: 100%">
        <el-table-column prop="ruleNo" label="券编号" min-width="150" />
        <el-table-column prop="name" label="券名称" min-width="150" />
        <el-table-column prop="storeOverCount" label="可用库存" min-width="80"></el-table-column>
        <el-table-column prop="lockCount" label="投放量" min-width="80" />
        <el-table-column label="剩余量" min-width="80">
          <template #header>
            <label> 剩余量 </label>
          </template>
          <template #default="scope">
            {{ scope.row.couponsDosage || 0 }}
          </template>
        </el-table-column>
      </el-table>
      <el-form ref="formDataRef" class="count-item" :model="formData" :rules="rulesformData">
        <el-form-item prop="countType">
          <el-radio-group v-if="type === 'lockCount'" v-model="formData.countType">
            <el-radio :value="1" label="增加"></el-radio>
            <el-radio :value="2" label="减少"></el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item prop="inputValue">
          <el-input v-model.number="formData.inputValue" v-input.int clearable :placeholder="type === 'lockCount' ? '大于0的整数' : '输入多少则更改为多少'" />
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button round @click="dialogVisible = false">取消</el-button>
        <el-button round type="primary" @click="save"> 确定 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
const route = useRoute()
const planID = ref(Number(route.query.planID) || 0)

const dialogVisible = ref(false)
const title = ref('')
const tableData = ref([])
const formData = reactive({
  countType: 0,
  inputValue: '',
})
const formDataRef = ref(null)
const validate = {
  validatorInputValue: (rule, value, callback) => {
    if (value === '') {
      callback(new Error('输入值不能为空'))
    } else if (value < 1) {
      callback(new Error('输入值最小为1'))
    } else {
      callback()
    }
  },
}
const rulesformData = reactive<FormRules<RuleForm>>({
  inputValue: [{ required: true, trigger: 'blur', validator: validate.validatorInputValue }],
})
const type = ref('')
const defaultOptions = ref({})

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

const save = () => {
  submitForm(formDataRef.value, () => {
    let value = 0
    let value2 = 0

    if (type.value == 'lockCount') {
      value = formData.inputValue
      if (formData.countType === 1) {
        value2 = tableData.value[0][type.value] + formData.inputValue
      } else {
        value2 = tableData.value[0][type.value] - formData.inputValue
      }
    } else if (type.value == 'everyoneCount') {
      value = formData.inputValue
    } else if (type.value == 'weight') {
      value = formData.inputValue
    }

    if (type.value == 'lockCount') {
      if (formData.countType === 1) {
        // 如果是编辑状态，总库存=剩余库存+投放量，如果是新增总库存=剩余库存
        let storeOverCount = tableData.value[0].storeOverCount
        if (planID.value) {
          if (formData.inputValue > storeOverCount) {
            ElMessage.error('超过可用库存! ')
            return
          }
        } else {
          if (value2 > storeOverCount) {
            ElMessage.error('超过可用库存! ')
            return
          }
        }
      }
      if (value2 < 0) {
        ElMessage.error('不能为负数！')
        return
      }
    }

    if (type.value == 'lockCount') {
      tableData.value[0][type.value] = value2
    } else {
      tableData.value[0][type.value] = value
    }

    dialogVisible.value = false

    // 执行回调
    defaultOptions.value?.success({
      value,
      data: tableData.value[0],
      type: formData.countType,
    })
  })
}

const showData = (options: any) => {
  const { data, name } = options
  if (name == 'lockCount') {
    title.value = '更改剩余投放数量'
    formData.countType = 1
  } else if (name == 'everyoneCount') {
    title.value = '更改每人每次发放数量'
  } else if (name == 'weight') {
    title.value = '更改随机发券概率'
  }
  type.value = name
  tableData.value = [data]
  if (type.value === 'everyoneCount' || type.value === 'weight') {
    formData.inputValue = data[type.value]
  }
  dialogVisible.value = true
  defaultOptions.value = options
}

const handleClose = () => {
  formData.inputValue = ''
  formData.countType = 0
  type.value = ''
  tableData.value = []
}

defineExpose({
  showData,
})
</script>
<style lang="scss" scoped>
.editlock {
  color: var(--el-color-primary);
  font-size: 14px;
  cursor: pointer;
  .el-icon {
    margin-right: 5px;
  }
}
.count-item {
  .el-radio-group {
    display: block;
    margin-top: 10px;
  }
  .el-input {
    width: 200px;
    margin-top: 10px;
  }
}
</style>

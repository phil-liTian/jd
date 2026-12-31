<template>
  <el-dialog v-model="dialogVisible" align-center :title="options.title" width="600" style="max-width: 90%;">
    <el-form ref="ruleformDataRef" inline :model="formData" :rules="rulesformData" label-width="auto" style="width: 100%">
      <div v-if="options.desc" style="margin-bottom: 15px">{{ options.desc }}</div>
      <el-form-item label="" prop="categoryID">
        <el-select v-model="formData.categoryID" style="width: 200px" @change="handleChangeFormData">
          <el-option v-for="(item, index) in mainList" :key="item.id" :label="item.name" :value="item.id"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="" prop="subCategoryID">
        <el-select v-model="formData.subCategoryID" style="width: 200px">
          <el-option v-for="(item, index) in subList" :key="item.id" :label="item.name" :value="item.id"></el-option>
        </el-select>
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
const route = useRoute()

const rulesformData = reactive<FormRules<RuleForm>>({
  categoryID: [{ required: true, message: '请选择一级分类', trigger: 'change' }],
  subCategoryID: [{ required: true, message: '请选择二级分类', trigger: 'change' }],
})

const formData = reactive({
  categoryID: '',
  subCategoryID: '',
})
const projectID = ref(route.query.projectID)
const atype = ref(route.query.atype || 0)
const ruleformDataRef = ref(null)
const dialogVisible = ref(false)

const options = ref({})
const mainList = ref([])
const subList = ref([])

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
      result: {
        categoryID: formData.categoryID,
        subCategoryID: formData.subCategoryID,
      },
      done: () => {
        dialogVisible.value = false
      },
    })
  })
}

const init = (e) => {
  options.value = e
  formData.categoryID = e.categoryID || ''
  formData.subCategoryID = e.subCategoryID || ''
  dialogVisible.value = true
  getCategoryListData()
}

const getCategoryListData = async () => {
  const res: any = await getCategoryList({
    projectID: projectID.value,
    atype: atype.value,
  })
  if (res.bizCode === 1 && res.data) {
    let children: any = res.data
      .filter((item) => item.parentID === 0)
      .map((item) => {
        return {
          id: item.id,
          name: item.name,
          children: [],
        }
      })

    res.data.forEach((item) => {
      let target = children.find((cItem) => cItem.id === item.parentID)
      if (target) {
        target.children.push({
          id: item.id,
          name: item.name,
        })
      }
    })

    mainList.value = children

    if (!formData.categoryID) {
      subList.value = children[0]?.children || []
      formData.categoryID = children[0]?.id || ''
      formData.subCategoryID = children[0]?.children[0]?.id || ''
    } else {
      subList.value = mainList.value.find((item) => item.id === formData.categoryID)?.children || []
      if (!formData.subCategoryID) {
        formData.subCategoryID = subList.value[0]?.id || ''
      }
    }
  }
}

const handleChangeFormData = (e) => {
  if (e) {
    subList.value = mainList.value.find((item) => item.id === e)?.children || []
    formData.subCategoryID = ''
  } else {
    subList.value = []
    formData.subCategoryID = ''
  }
}

defineExpose({
  init,
})
</script>

<style class="scss" scope></style>

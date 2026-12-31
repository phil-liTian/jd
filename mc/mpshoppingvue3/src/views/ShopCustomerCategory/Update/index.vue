<template>
  <el-form ref="formRef" :model="formData" label-width="120px" :rules="rules">
    <el-form-item label="名称：" prop="Name">
      <el-input v-model="formData.Name" placeholder="请输入名称" style="width: 400px" :disabled="formData.ID > 0" />
    </el-form-item>

    <el-form-item label="描述：" prop="Description">
      <el-input v-model="formData.Description" type="textarea" :rows="3" placeholder="请输入描述" style="width: 400px" maxlength="200" show-word-limit />
      <el-col><el-text type="info">最多200字</el-text></el-col>
    </el-form-item>

    <el-form-item>
      <el-button type="primary" @click="handleSubmit" :loading="submitting">提交</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </el-form-item>
  </el-form>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { getCustomerCategoryAPI, addUpdateCustomerCategoryAPI } from './api'
import type { CustomerCategoryModel } from './etypes'

const emit = defineEmits<{
  saved: []
  cancel: []
}>()

const props = defineProps<{
  categoryData: CustomerCategoryModel
}>()

const formRef = ref()
const submitting = ref(false)

const formData = reactive<CustomerCategoryModel>({
  Name: '',
  Description: '',
})

const rules = {
  Name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  Description: [{ required: true, message: '请输入描述', trigger: 'blur' }],
}

const handleSubmit = async () => {
  if (!formRef.value) return

  try {
    const valid = await formRef.value.validate()
    if (!valid) return

    submitting.value = true

    const data = {
      ...formData,
      Description: formData.Description?.trim() || '',
    }

    const result: any = await addUpdateCustomerCategoryAPI(data)

    if (result.Code === 1) {
      ElMessage.success('更新成功')
      emit('saved')
      handleCancel()
    } else {
      ElMessage.error(result.Message || '更新失败')
    }
  } catch (error: any) {
    console.error('提交异常:', error)
    ElMessage.error('提交异常')
  } finally {
    submitting.value = false
  }
}

const handleCancel = () => {
  emit('cancel')
}

if (props.categoryData) {
  Object.assign(formData, props.categoryData)
}
</script>

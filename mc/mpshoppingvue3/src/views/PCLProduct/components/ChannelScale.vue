<template>
  <el-form ref="formRef" :model="formData" label-width="120px" :rules="rules">
    <el-form-item label="渠道ID：">
      <el-input-number v-model="formData.channelID" :min="1" :disabled="formData.ID > 0" style="width: 200px" />
    </el-form-item>

    <el-form-item label="调整比例：">
      <el-input-number v-model="formData.scale" :min="0.01" :max="100" :precision="2" style="width: 200px" controls-position="right" />
      <el-col><el-text type="info">填写0.01-100之间的小数，例如：1.20表示上浮20%</el-text></el-col>
    </el-form-item>

    <el-form-item>
      <el-button type="primary" @click="handleSubmit" :loading="submitting">确定修改</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </el-form-item>
  </el-form>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { batchChange3TPPriceAPI } from '../api'

const emit = defineEmits<{
  close: []
}>()

const formRef = ref()
const submitting = ref(false)

const formData = reactive({
  channelID: 0,
  scale: 0,
  ID: 0,
})

const rules = {
  channelID: [{ required: true, message: '请输入渠道ID', trigger: 'blur' }],
  scale: [{ required: true, message: '请输入调整比例', trigger: 'blur' }],
}

const handleSubmit = async () => {
  if (!formRef.value) return

  try {
    const valid = await formRef.value.validate()
    if (!valid) return

    submitting.value = true

    const data = {
      channelID: formData.channelID,
      scale: formData.scale,
    }

    const result: any = await batchChange3TPPriceAPI(data)

    if (result.Code === 1) {
      ElMessage.success('修改成功')
      emit('close')
    } else {
      ElMessage.error(result.Message || '修改失败')
    }
  } catch (error: any) {
    console.error('提交异常:', error)
    ElMessage.error('提交异常')
  } finally {
    submitting.value = false
  }
}

const handleCancel = () => {
  emit('close')
}

if (props.channelData) {
  Object.assign(formData, props.channelData)
}
</script>

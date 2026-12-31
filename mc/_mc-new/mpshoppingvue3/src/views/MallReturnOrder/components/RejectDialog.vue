<template>
  <el-dialog v-model="dialogVisible" title="退款申请驳回" width="500px" @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px">
      <el-form-item label="驳回原因" prop="reason">
        <el-input
          v-model="formData.reason"
          type="textarea"
          :rows="3"
          placeholder="请输入退款申请驳回原因"
          maxlength="30"
          show-word-limit
          style="width: 400px"
        />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'

interface Props {
  visible: boolean
  returnId: number
  mallId: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', data: { id: number; mallId: number; reason: string }): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const formRef = ref()
const dialogVisible = ref(false)
const formData = reactive({
  id: 0,
  mallId: 0,
  reason: '',
})

const rules = {
  reason: [{ required: true, message: '请输入驳回原因', trigger: 'blur' }],
}

// 监听visible变化
watch(
  () => props.visible,
  (val) => {
    dialogVisible.value = val
    if (val) {
      formData.id = props.returnId
      formData.mallId = props.mallId
      formData.reason = ''
    }
  }
)

// 监听dialogVisible变化
watch(dialogVisible, (val) => {
  if (!val) {
    emit('update:visible', false)
  }
})

// 确认驳回
const handleConfirm = async () => {
  try {
    await formRef.value?.validate()
    emit('confirm', {
      id: formData.id,
      mallId: formData.mallId,
      reason: formData.reason,
    })
  } catch (error) {
    console.error('表单验证失败:', error)
  }
}

// 关闭对话框
const handleClose = () => {
  formRef.value?.resetFields()
  dialogVisible.value = false
}
</script>
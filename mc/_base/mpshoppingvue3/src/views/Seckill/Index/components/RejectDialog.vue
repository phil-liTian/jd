<template>
  <el-dialog v-model="dialogVisible" :title="isViewMode ? '驳回理由' : '驳回商户活动上线申请'" width="500px" @close="handleClose">
    <el-form :model="formData" label-width="100px">
      <el-form-item label="驳回理由">
        <el-input
          v-model="formData.rejectReason"
          type="textarea"
          :rows="5"
          :placeholder="isViewMode ? '' : '请输入驳回理由，限50个字'"
          maxlength="50"
          :show-word-limit="!isViewMode"
          :readonly="isViewMode"
          :disabled="isViewMode"
        />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button v-if="isViewMode" type="primary" @click="dialogVisible = false">关闭</el-button>
      <template v-else>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </template>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch, computed } from 'vue'

interface Props {
  visible: boolean
  id: number
  /** 已有驳回理由（仅查看模式使用） */
  existingReason?: string
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', data: { id: number; rejectReason: string }): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const formData = ref({
  id: 0,
  rejectReason: ''
})

/** 查看模式：传入了已有驳回理由时，弹框为只读展示 */
const isViewMode = computed(() => !!props.existingReason)

watch(() => props.visible, (val) => {
  dialogVisible.value = val
  if (val) {
    formData.value.id = props.id
    // 查看模式时回填已有驳回理由；新驳回时清空
    formData.value.rejectReason = props.existingReason || ''
  }
})

watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

const handleClose = () => {
  dialogVisible.value = false
}

const handleConfirm = () => {
  if (!formData.value.rejectReason) {
    ElMessage.warning('请输入驳回理由')
    return
  }
  emit('confirm', { 
    id: formData.value.id, 
    rejectReason: formData.value.rejectReason 
  })
  dialogVisible.value = false
}
</script>
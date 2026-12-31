<template>
  <el-dialog v-model="dialogVisible" title="修改排序权重" width="500px" @close="handleClose">
    <el-form :model="formData" label-width="100px">
      <el-form-item label="排序权重">
        <el-input-number v-model="formData.rank" :min="0" :max="9999" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'

interface Props {
  visible: boolean
  rank: number
  id: number
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', data: { id: number; rank: number }): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const formData = ref({
  id: 0,
  rank: 0
})

watch(() => props.visible, (val) => {
  dialogVisible.value = val
  if (val) {
    formData.value.id = props.id
    formData.value.rank = props.rank
  }
})

watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

const handleClose = () => {
  dialogVisible.value = false
}

const handleConfirm = () => {
  if (formData.value.rank < 0 || formData.value.rank > 9999) {
    ElMessage.warning('权重必须大于等于0且小于等于9999')
    return
  }
  emit('confirm', { id: formData.value.id, rank: formData.value.rank })
  dialogVisible.value = false
}
</script>
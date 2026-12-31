<template>
  <el-dialog
    :title="title"
    v-model="dialogVisible"
    width="30%"
    @close="handleClose"
  >
    <div class="dialog-content">
      <p class="warning-text">{{ warningText }}</p>
      <el-input
        v-model="remark"
        type="textarea"
        :rows="3"
        placeholder="请输入备注"
      />
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm" :loading="loading">
          确定
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, withDefaults } from 'vue'
import { ElMessage } from 'element-plus'

defineOptions({
  name: 'OperateDialog'
})

const props = withDefaults(defineProps<{
  visible: boolean
  title: string
  warningText: string
}>(), {
  visible: false,
  title: '',
  warningText: ''
})

const emit = defineEmits(['update:visible', 'confirm'])

const dialogVisible = computed({
  get: () => props.visible,
  set: (value) => emit('update:visible', value)
})

const remark = ref('')
const loading = ref(false)

const handleClose = () => {
  remark.value = ''
  dialogVisible.value = false
}

const handleConfirm = async () => {
  if (!remark.value) {
    ElMessage.warning('请输入备注')
    return
  }
  
  loading.value = true
  try {
    await emit('confirm', remark.value)
    handleClose()
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.dialog-content {
  padding: 20px 0;
}
.warning-text {
  color: #E6A23C;
  margin-bottom: 15px;
}
</style>
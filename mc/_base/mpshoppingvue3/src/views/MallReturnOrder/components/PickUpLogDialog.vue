<template>
  <el-dialog v-model="dialogVisible" title="日志记录" width="800px" @close="handleClose">
    <el-table :data="logs" border stripe>
      <el-table-column prop="Remark" label="说明" />
      <el-table-column prop="OperatorID" label="操作人编号" width="120" />
      <el-table-column prop="OperatorName" label="操作人" width="120" />
      <el-table-column prop="OperationTime" label="操作时间" width="180">
        <template #default="{ row }">
          {{ formatTime(row.OperationTime) }}
        </template>
      </el-table-column>
    </el-table>
    <template #footer>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import dayjs from 'dayjs'

interface Props {
  visible: boolean
  deliveryLogs: any[]
}

interface Emits {
  (e: 'update:visible', value: boolean): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const dialogVisible = ref(false)
const logs = ref<any[]>([])

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return '--'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 监听visible变化
watch(
  () => props.visible,
  (val) => {
    dialogVisible.value = val
    if (val && props.deliveryLogs && props.deliveryLogs.length > 0) {
      // 按时间倒序排序
      logs.value = [...props.deliveryLogs].sort(
        (a, b) => new Date(b.createTime).getTime() - new Date(a.createTime).getTime()
      )
    }
  }
)

// 监听dialogVisible变化
watch(dialogVisible, (val) => {
  if (!val) {
    emit('update:visible', false)
  }
})

// 关闭对话框
const handleClose = () => {
  dialogVisible.value = false
}
</script>
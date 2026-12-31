<template>
  <table class="table table-striped table-bordered table-hover">
    <thead>
      <tr>
        <th>任务ID</th>
        <th>商品组名称</th>
        <th>导入状态</th>
        <th>导入数量</th>
        <th>成功数量</th>
        <th>失败数量</th>
        <th>导入时间</th>
        <th>操作</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in data" :key="item.TaskID">
        <td>{{ item.TaskID }}</td>
        <td>{{ item.SkuGroupName }}</td>
        <td>
          <el-tag :type="getStatusType(item.ImportStatus)">
            {{ importStatusDict[item.ImportStatus] }}
          </el-tag>
        </td>
        <td>{{ item.ImportCount }}</td>
        <td>{{ item.SuccessCount }}</td>
        <td>{{ item.FailCount }}</td>
        <td>{{ formatTime(item.CreatedOn) }}</td>
        <td>
          <el-button type="primary" size="small" plain @click="handleRetry(item.TaskID)">
            重试
          </el-button>
          <el-button type="primary" size="small" plain @click="handleViewFail(item.TaskID)">
            查看异常
          </el-button>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<script setup lang="ts">
import { defineProps } from 'vue'
import dayjs from 'dayjs'

interface Props {
  data: any[]
}

const props = defineProps<Props>()

// 导入状态字典
const importStatusDict: Record<number, string> = {
  0: '待导入',
  1: '导入中',
  2: '导入成功',
  3: '导入失败'
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取状态类型
const getStatusType = (status: number) => {
  const typeMap: Record<number, any> = {
    0: 'info',
    1: 'warning',
    2: 'success',
    3: 'danger'
  }
  return typeMap[status] || 'info'
}

const emit = defineEmits(['retry', 'viewFail'])

const handleRetry = (taskId: string) => {
  emit('retry', taskId)
}

const handleViewFail = (taskId: string) => {
  emit('viewFail', taskId)
}
</script>

<style scoped lang="scss">
.table {
  width: 100%;
  
  th, td {
    padding: 8px 12px;
    text-align: left;
    border: 1px solid #ddd;
  }
  
  thead {
    background-color: #f5f7fa;
  }
}
</style>
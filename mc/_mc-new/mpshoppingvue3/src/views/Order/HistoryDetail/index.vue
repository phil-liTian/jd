<template>
  <el-card >
    <template #header>
      <span>订单变更历史明细</span>
    </template>

    <el-table
      :data="changeList"
      border
      v-loading="loading"
      stripe
    >
      <el-table-column
        label="字段"
        prop="fieldName"
        min-width="200"
        align="center"
      />
      <el-table-column
        label="变更前"
        prop="oldValue"
        min-width="200"
        align="center"
      >
        <template #default="{ row }">
          <el-tooltip
            v-if="row.oldValue && String(row.oldValue).length > 50"
            :content="String(row.oldValue)"
            placement="top"
          >
            <span>{{ String(row.oldValue).substring(0, 50) }}...</span>
          </el-tooltip>
          <span v-else>{{ row.oldValue || '-' }}</span>
        </template>
      </el-table-column>
      <el-table-column
        label="变更后"
        prop="newValue"
        min-width="200"
        align="center"
      >
        <template #default="{ row }">
          <el-tooltip
            v-if="row.newValue && String(row.newValue).length > 50"
            :content="String(row.newValue)"
            placement="top"
          >
            <span>{{ String(row.newValue).substring(0, 50) }}...</span>
          </el-tooltip>
          <span v-else>{{ row.newValue || '-' }}</span>
        </template>
      </el-table-column>
    </el-table>

    <div v-if="!loading && changeList.length === 0" class="empty-text">
      暂无变更记录
    </div>
  </el-card>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as api from '../api'
import store from '@/store'

defineOptions({
  name: 'HistoryDetail'
})

const route = useRoute()
const router = useRouter()

const historyID = computed(() => route.query.historyID as string || '')
const mallId = computed(() => route.query.mallId as string || store.getters.mallId || '')

const loading = ref(false)
const changeList = ref<{ fieldName: string; oldValue: any; newValue: any }[]>([])

// 关闭页面
const handleClose = () => {
  window.close()
}

// 格式化值显示
const formatValue = (value: any): string => {
  if (value === null || value === undefined) {
    return ''
  }
  if (typeof value === 'object') {
    try {
      return JSON.stringify(value)
    } catch {
      return String(value)
    }
  }
  return String(value)
}

// 获取历史详情
const fetchHistoryDetail = async () => {
  if (!historyID.value) {
    ElMessage.error('缺少历史记录ID')
    return
  }

  try {
    loading.value = true
    const res = await api.OrderGetHistoryDetailAPI({
      historyId: historyID.value,
      mallId: Number(mallId.value)
    })
    
    if (res.Code === 1) {
      const data = res.Data
      if (data?.OldOrder && data?.NewOrder) {
        // 遍历 OldOrder 对象的所有属性
        const list: { fieldName: string; oldValue: any; newValue: any }[] = []
        
        Object.keys(data.OldOrder).forEach(key => {
          const oldValue = data.OldOrder[key]
          const newValue = data.NewOrder[key]
          
          list.push({
            fieldName: key,
            oldValue: formatValue(oldValue),
            newValue: formatValue(newValue)
          })
        })
        
        changeList.value = list
      } else {
        changeList.value = []
      }
    } else {
      ElMessage.error(res.Message || '获取历史详情失败')
    }
  } catch (error) {
    ElMessage.error('获取历史详情失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchHistoryDetail()
})
</script>

<style scoped lang="scss">
.empty-text {
  text-align: center;
  padding: 40px 0;
  color: #909399;
}
</style>
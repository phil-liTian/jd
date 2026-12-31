<template>
  <div>
    <el-table :data="tableData" v-loading="loading" stripe style="width: 100%">
      <el-table-column prop="Name" label="产品名称" min-width="200" align="center" />
      <el-table-column prop="Pirce" label="金额" min-width="120" align="center" />
      <el-table-column prop="Quantity" label="数量" min-width="120" align="center" />
    </el-table>
  </div>
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getOrderProductDatasAPI } from '../api'
import store from '@/store'

const props = defineProps<{
  dateRange: [string, string]
  shopId?: number
  mallId?: number
}>()

const loading = ref(false)
const tableData = ref<any[]>([])

const loadData = async () => {
  // if (!props.dateRange?.[0] || !props.dateRange?.[1]) return
  loading.value = true
  try {
    const params = {
      StartTime: props.dateRange?.[0] || null,
      EndTime: props.dateRange?.[1] || null,
      ShopID:  store.getters.shopId,
      MallID:  store.getters.mallId,
    }
    const result: any = await getOrderProductDatasAPI(params)
    if (result.Code === 1) {
      tableData.value = result.Data?.ProductReports || []
    } else {
      ElMessage.error(result.Message || '加载数据失败')
    }
  } catch (error) {
    console.error('加载数据失败:', error)
    ElMessage.error('加载数据失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadData()
})
</script>
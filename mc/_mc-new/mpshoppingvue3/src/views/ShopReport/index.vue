<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="订单时间：">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD"
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleOrderStatusDataSearch">订单状态数据查询</el-button>
        <el-button type="primary" :icon="Search" @click="handleOrderStatusSearch">订单状态图形查询</el-button>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleOrderProductDataSearch">商品销售统计查询</el-button>
        <el-button type="primary" :icon="Search" @click="handleOrderProductSearch">商品销售统计图形查询</el-button>
      </el-form-item>
    </el-form>

    <el-divider />

    <div v-show="showChart">
      <OrderStatusChart
        v-if="activeTab === 'orderStatus'"
        :key="'statusChart_' + searchKey"
        :date-range="dateRange"
        :shop-id="shopId"
        :mall-id="mallId"
      />
      <OrderProductChart
        v-if="activeTab === 'orderProduct'"
        :key="'productChart_' + searchKey"
        :date-range="dateRange"
        :shop-id="shopId"
        :mall-id="mallId"
      />
    </div>

    <div v-show="showData">
      <div class="action-bar">
        <span class="stat-title">数据列表</span>
      </div>
      <div v-if="activeTab === 'orderStatus'" class="data-content">
        <OrderStatusDatas :key="'statusData_' + searchKey" :date-range="dateRange" :shop-id="shopId" :mall-id="mallId" />
      </div>
      <div v-if="activeTab === 'orderProduct'" class="data-content">
        <OrderProductDatas :key="'productData_' + searchKey" :date-range="dateRange" :shop-id="shopId" :mall-id="mallId" />
      </div>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import OrderStatusChart from './components/OrderStatusChart.vue'
import OrderProductChart from './components/OrderProductChart.vue'
import OrderStatusDatas from './components/OrderStatusDatas.vue'
import OrderProductDatas from './components/OrderProductDatas.vue'
import store from '@/store'

const dateRange = ref<[string, string]>(['', ''])
const showChart = ref(false)
const showData = ref(false)
const activeTab = ref<'orderStatus' | 'orderProduct'>('orderStatus')
const searchKey = ref(0)

const shopId = computed(() => store.getters.shopId ? Number(store.getters.shopId) : undefined)
const mallId = computed(() => store.getters.mallId ? Number(store.getters.mallId) : undefined)

const validateDateRange = () => {
  // if (!dateRange.value || !dateRange.value[0] || !dateRange.value[1]) {
  //   ElMessage.warning('请选择时间范围')
  //   return false
  // }
  return true
}

const handleOrderStatusSearch = () => {
  // if (!validateDateRange()) return
  activeTab.value = 'orderStatus'
  showData.value = false
  showChart.value = true
  searchKey.value++
}

const handleOrderStatusDataSearch = () => {
  // if (!validateDateRange()) return
  activeTab.value = 'orderStatus'
  showChart.value = false
  showData.value = true
  searchKey.value++
}

const handleOrderProductSearch = () => {
  // if (!validateDateRange()) return
  activeTab.value = 'orderProduct'
  showData.value = false
  showChart.value = true
  searchKey.value++
}

const handleOrderProductDataSearch = () => {
  // if (!validateDateRange()) return
  activeTab.value = 'orderProduct'
  showChart.value = false
  showData.value = true
  searchKey.value++
}
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
  padding: 12px 0;
  border-bottom: 1px solid #ebeef5;
}

.stat-title {
  font-size: 16px;
  font-weight: 500;
  color: #303133;
}

.data-content {
  margin-top: 16px;
}
</style>
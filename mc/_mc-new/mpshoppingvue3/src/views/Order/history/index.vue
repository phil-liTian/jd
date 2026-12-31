<template>
  <el-card >
    <template #header>
      <span>订单历史记录</span>
    </template>

    <el-table :data="historyList" border v-loading="loading">
      <el-table-column label="序号" width="80" align="center">
        <template #default="{ $index }">
          {{ $index + 1 }}
        </template>
      </el-table-column>
      <el-table-column label="说明" width="150" align="center">
        <template #default="{ row }">
          <span v-if="row.OldOrder && row.NewOrder">实体变更</span>
          <span v-else>{{ getOrderOperateTypeText(row.OrderOperateType) }}</span>
        </template>
      </el-table-column>
      <el-table-column label="日志" min-width="200" align="center">
        <template #default="{ row }">
          <a v-if="row.OldOrder && row.NewOrder" href="#" class="detail-link" @click.prevent="handleViewDetail(row)">
            查询变更明细
          </a>
          <span v-else>{{ row.OrderLogContent }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="Creator" label="创建人" width="150" align="center" />
      <el-table-column label="创建时间" width="170" align="center">
        <template #default="{ row }">
          {{ formatTime(row.CreateTime) }}
        </template>
      </el-table-column>
    </el-table>
  </el-card>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import * as api from '../api'
import type { OrderHistory } from '../etypes'
import store from '@/store'
defineOptions({
  name: 'OrderHistory'
})
const router = useRouter()
const route = useRoute()

const orderId = computed(() => route.query.orderId as string || '')
const mallId = computed(() => store.getters.mallId || '')
const groupId = computed(() => Number(route.query.groupId) || 0)
const isPCL = computed(() => route.query.ispcl==='1' ? 1:0)

const loading = ref(false)
const historyList = ref<OrderHistory[]>([])

// 订单操作类型文本
const getOrderOperateTypeText = (type: number) => {
  const typeMap: Record<number, string> = {
    0: '',
    1: '创建猫酷订单',
    2: '创建第三方订单',
    3: '取消猫酷订单',
    4: '取消第三方订单',
    5: '创建猫酷支付单',
    6: '创建第三方支付单',
    7: '支付中心支付',
    8: '支付第三方订单',
    9: '猫酷订单受理',
    10: '第三方订单受理',
    11: '猫酷订单后台发货',
    12: '第三方订单发货',
    13: '用户确认收货',
    14: '创建猫酷退款单',
    15: '创建第三方退款单',
    16: '取消猫酷退款单',
    17: '取消第三方退款单',
    18: '驳回猫酷退款单',
    19: '驳回第三方退款单',
    20: '支付中心退款',
    21: '第三方退款',
    22: '退还猫酷库存',
    23: '退还猫酷积分',
    24: '重置审核通过',
    25: '修改订单收货地址',
    26: '抖音退款',
  }
  return typeMap[type] ?? '其他操作'
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return '-'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 查看变更明细
const handleViewDetail = (row: OrderHistory) => {
  if (row.OldOrder && row.NewOrder) {
    const historyID = row.ID
    const mallId = row.NewOrder.MallID
    if (groupId.value > 0) {
      // 跳转到团购历史详情
      router.push({
        name:'Order-HistoryDetail',
        query:{
          historyID,
          mallId,
          groupId:groupId.value
        }
      })
    } else if (isPCL.value === 1) {
      // 跳转到PCL历史详情
      router.push({
        name:'Order-HistoryDetail',
        query:{
          historyID,
          mallId,
          isPCL:isPCL.value
        }
      })
    } else {
      // 跳转到普通历史详情
      router.push({
        name:'Order-HistoryDetail',
        query:{
          historyID,
          mallId,
          shopID:store.getters.shopId
        }
      })
    }

  }
}

// 获取订单历史记录
const fetchHistory = async () => {
  if (!orderId.value) return

  try {
    loading.value = true
    let res: any = null
    if (groupId.value > 0) {
      res = await api.OrderGetGroupHistoryAPI({
        historyID: orderId.value,
        groupId: groupId.value,
        mallId:mallId.value,
      })
    } else if (isPCL.value === 1) {
      res = await api.OrderGetPCLHistoryAPI({
        orderId: orderId.value,
        mallId: mallId.value
      })
    } else {
      res = await api.OrderGetOrderHistoryAPI({
        orderID: orderId.value,
        mallId: mallId.value
      })
    }
    if (res.Code === 1) {
      historyList.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取历史记录失败')
    }
  } catch (error) {
    ElMessage.error('获取历史记录失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchHistory()
})
</script>

<style scoped lang="scss">
.detail-link {
  color: #409eff;
  text-decoration: none;

  &:hover {
    text-decoration: underline;
  }
}
</style>
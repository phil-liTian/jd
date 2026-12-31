<template>
  <el-dialog v-model="dialogVisible" title="分销订单详情" width="90%" :close-on-click-modal="false">
    <el-table :data="detailList" stripe border style="width: 100%" max-height="600">
      <el-table-column prop="ProductName" label="商品名称" min-width="200" show-overflow-tooltip />
      <el-table-column prop="ShopName" label="商品所属商户" min-width="200" show-overflow-tooltip />
      <el-table-column prop="OrderNo" label="订单编号" min-width="200" show-overflow-tooltip />
      <el-table-column prop="DAName" label="分销活动名称" min-width="200" show-overflow-tooltip />
      <el-table-column prop="Quantity" label="下单数量" min-width="120" align="center" />
      <el-table-column prop="BackQuantity" label="退款数量" min-width="120" align="center" />
      <el-table-column prop="Distributor" label="分销员账号" min-width="150" align="center" />
      <el-table-column prop="DistributerMobile" label="分销员手机号" min-width="150" align="center" />
      <el-table-column prop="UserMobile" label="用户手机号" min-width="150" align="center" />
      <el-table-column prop="SumPrice" label="销售价" min-width="100" align="center" />
      <el-table-column label="总价" min-width="100" align="center">
        <template #default="scope">
          {{ (scope.row.SumPrice * scope.row.Quantity).toFixed(2) }}
        </template>
      </el-table-column>
      <el-table-column label="佣金金额(比例)" min-width="200" align="center">
        <template #default="scope">
          <template v-if="scope.row.CommissionType === 1">
            {{ scope.row.DItemRate }}%
          </template>
          <template v-else-if="scope.row.CommissionType === 2">
            {{ scope.row.DItemAmount }}
          </template>
          <template v-else>
            --
          </template>
        </template>
      </el-table-column>
      <el-table-column prop="TotalDisAmount" label="佣金总计" min-width="100" align="center" />
      <el-table-column prop="SubDisAmount" label="实付佣金" min-width="100" align="center" />
      <el-table-column label="发放状态" min-width="120" align="center">
        <template #default="scope">
          <span :style="{ color: getStatusColor(scope.row.DOrderDetailStatus) }">
            {{ getStatusName(scope.row.DOrderDetailStatus) }}
          </span>
        </template>
      </el-table-column>
      <el-table-column prop="Comment" label="说明" min-width="300" show-overflow-tooltip />
    </el-table>
    <template #footer>
      <el-button @click="dialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { getDisOrderDetailAPI } from '../api'
import type { DisOrderDetailModel } from '../etypes'

const dialogVisible = ref(false)
const detailList = ref<DisOrderDetailModel[]>([])
const loading = ref(false)
const mallId = store.getters.mallId

// 获取状态名称
const getStatusName = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '待发放',
    3: '已发放',
    4: '发放失败',
    5: '已取消',
    6: '已提现',
  }
  return statusMap[status] || '--'
}

// 获取状态颜色
const getStatusColor = (status: number) => {
  if (status === 4) return 'red'
  if (status === 6) return 'green'
  return 'black'
}

// 打开弹窗
const open = async (id: number) => {
  dialogVisible.value = true
  loading.value = true
  try {
    const res: any = await getDisOrderDetailAPI({
      DOrderID: id,
      MallID: mallId,
    })
    if (res?.Code === 1) {
      detailList.value = res.Data?.DisOrderDetails || []
    } else {
      ElMessage.error(res?.Message || '获取详情失败')
    }
  } catch (error) {
    console.error('获取详情失败:', error)
    ElMessage.error('获取详情失败')
  } finally {
    loading.value = false
  }
}

// 暴露方法给父组件
defineExpose({
  open,
})
</script>

<style scoped lang="scss"></style>
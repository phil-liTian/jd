<template>
  <el-dialog v-model="visible" title="调整售价" width="800px" :close-on-click-modal="false" @close="handleClose">
    <el-table :data="specList" border stripe v-loading="loading" max-height="500">
      <el-table-column prop="SkuName" label="SKU名称" min-width="120" align="center" />
      <el-table-column label="价格" min-width="500">
        <template #default="{ row }">
          <div class="price-row">
            <div class="price-item">
              <span class="label">划线价：</span>
              <el-input-number v-model="row.MarketPrice" :min="0" :max="9999999" :precision="2" :step="0.01" :disabled="!isMall" size="small" class="price-input" />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">成本价：</span>
              <el-input-number v-model="row.CostPrice" :min="0" :max="9999999" :precision="2" :step="0.01" disabled size="small" class="price-input" />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">销售价：</span>
              <el-input-number v-model="row.SumPrice" :min="0" :max="9999999" :precision="2" :step="0.01" :disabled="!isMall" size="small" class="price-input" @change="handleSumPriceChange(row)" />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">需支付：</span>
              <el-input-number v-model="row.Price" :min="0" :max="9999999" :precision="2" :step="0.01" size="small" class="price-input" @change="handlePriceChange(row)" />
              <span class="unit">元 +</span>
              <el-input-number v-model="row.Points" :min="0" :precision="0" disabled size="small" class="price-input" />
              <span class="unit">积分</span>
            </div>
          </div>
        </template>
      </el-table-column>
    </el-table>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="submitting">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { getSpecInfoByProductIDAPI, adjustPriceAPI } from '../api'
import { calcPriceAndBonus, setPointConfig } from '@/utils/priceUtil'

const visible = ref(false)
const loading = ref(false)
const submitting = ref(false)
const specList = ref<any[]>([])
const productId = ref(0)
const mallId = ref(0)
const isMall = ref(true)

const open = (id: number, mall: number, isMallFlag: boolean) => {
  productId.value = id
  mallId.value = mall
  isMall.value = isMallFlag
  // 初始化积分换算比例
  const mallConfig = store.getters.mallConfig || {}
  setPointConfig(1, mallConfig.ProductBonus || 100)
  visible.value = true
  loadSpecInfo()
}

const loadSpecInfo = async () => {
  loading.value = true
  try {
    const res: any = await getSpecInfoByProductIDAPI({ mallID: mallId.value, productID: productId.value, isMall: isMall.value })
    if (res?.Code === 1) {
      specList.value = (res.Data || []).map((item: any) => ({
        ...item,
        MarketPrice: item.MarketPrice ?? null,
        CostPrice: item.CostPrice ?? 0,
        SumPrice: item.SumPrice ?? 0,
        Price: item.Price ?? 0,
        Points: item.Points ?? 0,
      }))
    } else {
      ElMessage.error(res?.Message || '获取规格信息失败')
    }
  } catch (error) {
    ElMessage.error('获取规格信息失败')
  } finally {
    loading.value = false
  }
}

// 需支付变化 → 重算积分
const handlePriceChange = (row: any) => {
  const result = calcPriceAndBonus(row.SumPrice || 0, row.Price || 0)
  if (result === null) {
    row.Price = row.SumPrice
    row.Points = 0
    ElMessage.warning('需支付金额不能大于销售价')
    return
  }
  row.Price = result.price
  row.Points = result.points
}

// const handleSumPriceChange = (row: any) => {
//   handlePriceChange(row)
// }
//   row.Points = points
// }

// 销售价变化 → 需支付联动重算积分
const handleSumPriceChange = (row: any) => {
  handlePriceChange(row)
}

const handleConfirm = async () => {
  submitting.value = true
  try {
    const params = {
      MallID: mallId.value,
      ProductID: productId.value,
      AdjustPriceInfoList: specList.value.map((item: any) => ({
        ProductSpecExpensesID: item.ProductSpecExpensesID,
        SkuName: item.SkuName || '',
        MarketPrice: item.MarketPrice || 0,
        SumPrice: item.SumPrice || 0,
        Price: item.Price || 0,
        Points: item.Points || 0,
      })),
    }
    const res: any = await adjustPriceAPI(params)
    if (res?.Code === 1) {
      ElMessage.success('调整售价成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '调整售价失败')
    }
  } catch (error) {
    ElMessage.error('调整售价失败')
  } finally {
    submitting.value = false
  }
}

const handleClose = () => {
  visible.value = false
  specList.value = []
}

const emit = defineEmits(['success'])

defineExpose({ open })
</script>

<style scoped lang="scss">
.price-row {
  display: flex;
  flex-direction: row;
  gap: 16px;
  flex-wrap: wrap;
  align-items: center;
  margin: 8px 0;
}
.price-item {
  display: flex;
  align-items: center;
  gap: 6px;
  .label {
    white-space: nowrap;
    color: #606266;
    font-size: 14px;
  }
  .price-input {
    width: 150px;
  }
  .unit {
    color: #f56c6c;
    white-space: nowrap;
    font-size: 13px;
  }
}
</style>

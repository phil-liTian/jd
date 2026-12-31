<template>
  <el-dialog
    v-model="showProxy"
    title="以下信息请确保是否填写有误"
    width="70%"
    :close-on-click-modal="false"
  >
    <div class="cfm-body">
      <!-- 商品名称 -->
      <div class="cfm-row">
        <label class="cfm-label">商品名称：</label>
        <span class="cfm-product-name">{{ productName || '-' }}</span>
      </div>

      <!-- 商品规格 -->
      <div class="cfm-row">
        <label class="cfm-label">商品规格：</label>
      </div>
      <div class="cfm-sku-count">共计 <span class="cfm-num">{{ skuList.length }}</span> 个sku</div>
      <el-table :data="skuList" border size="small" class="cfm-table">
        <el-table-column label="Sku名称" min-width="140">
          <template #default="{ row }">
            {{ row.skuName || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="价格" min-width="320">
          <template #default="{ row }">
            <span class="cfm-price-item">划线价：{{ row.marketPrice || 0 }}元</span>
            <span class="cfm-price-item">成本价：{{ row.costPrice || 0 }}元</span>
            <span class="cfm-price-item">销售价：{{ row.sumPrice || 0 }}元</span>
            <span class="cfm-price-item" :style="{ color: Number(row.price) > 0 ? 'red' : '' }">
              需支付：{{ row.price || 0 }}元
            </span>
            <span class="cfm-price-item" :style="{ color: Number(row.point) > 0 ? 'red' : '' }">
              + {{ row.point || 0 }}积分
            </span>
          </template>
        </el-table-column>
        <el-table-column label="库存" width="100" align="center">
          <template #default="{ row }">
            {{ row.stock || 0 }}
          </template>
        </el-table-column>
      </el-table>

      <!-- 提货点 -->
      <div v-if="showPickUp" class="cfm-row cfm-mt">
        <label class="cfm-label">提货点：</label>
        <div class="cfm-value" v-html="pickUpAddr"></div>
      </div>

      <!-- 提货有效期 -->
      <div v-if="showPickUp" class="cfm-row">
        <label class="cfm-label">提货有效期：</label>
        <div class="cfm-value" v-html="pickUpTimeHtml"></div>
      </div>

      <!-- 兑换点 -->
      <div v-if="showExchange" class="cfm-row cfm-mt">
        <label class="cfm-label">兑换点：</label>
        <div class="cfm-value" v-html="exchangeAddr"></div>
      </div>
    </div>

    <template #footer>
      <el-button @click="showProxy = false">再看看</el-button>
      <el-button type="primary" :loading="loading" @click="handleConfirm">确定无误</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { useVModel } from '@vueuse/core'

export interface SkuRow {
  skuName: string
  marketPrice: number | string
  costPrice: number | string
  sumPrice: number | string
  price: number | string
  point: number | string
  stock: number | string
}

interface Props {
  show: boolean
  productName?: string
  skuList?: SkuRow[]
  showPickUp?: boolean
  pickUpAddr?: string
  pickUpTimeHtml?: string
  showExchange?: boolean
  exchangeAddr?: string
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  productName: '',
  skuList: () => [],
  showPickUp: false,
  pickUpAddr: '',
  pickUpTimeHtml: '',
  showExchange: false,
  exchangeAddr: '',
  loading: false
})

const emit = defineEmits(['update:show', 'confirm'])
const showProxy = useVModel(props, 'show', emit)

const handleConfirm = () => {
  emit('confirm')
}
</script>

<style scoped lang="scss">
.cfm-body {
  font-size: 16px;
}

.cfm-row {
  display: flex;
  align-items: flex-start;
  margin-bottom: 8px;
}

.cfm-label {
  flex-shrink: 0;
  color: #303133;
}

.cfm-value {
  color: #f56c6c;
  font-size: 14px;
}

.cfm-product-name {
  color: red;
  font-size: 14px;
}

.cfm-sku-count {
  text-align: right;
  font-size: 14px;
  color: #726a6a;
  padding-bottom: 8px;

  .cfm-num {
    color: #303133;
    font-weight: 600;
  }
}

.cfm-table {
  max-height: 450px;
  overflow-y: auto;
}

.cfm-price-item {
  display: inline-block;
  margin-right: 8px;
  font-size: 13px;
}

.cfm-mt {
  margin-top: 12px;
}
</style>

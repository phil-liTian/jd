<template>
  <el-dialog v-model="proxyShow" :title="dialogTitle" width="90%" @close="handleClose">
    <el-table :data="specList" stripe style="width: 100%" max-height="500">
      <el-table-column label="SKU名称" width="200">
        <template #default="{ row }">
          {{ row.SkuName }}
        </template>
      </el-table-column>
      <el-table-column label="价格配置">
        <template #default="{ row }">
          <div class="price-config">
            <div class="price-item">
              <span class="label">划线价:</span>
              <el-input-number 
                v-model="row.MarketPrice" 
                :min="0.01" 
                :max="9999999" 
                :precision="2" 
                :disabled="!isMall"
                class="price-input"
              />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">成本价:</span>
              <el-input-number 
                v-model="row.CostPrice" 
                :min="0.01" 
                :max="9999999" 
                :precision="2" 
                :disabled="true"
                class="price-input"
              />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">销售价:</span>
              <el-input-number 
                v-model="row.SumPrice" 
                :min="0.01" 
                :max="9999999" 
                :precision="2" 
                :disabled="!isMall"
                class="price-input"
                @change="handleSumPriceChange(row)"
              />
              <span class="unit">元</span>
            </div>
            <div class="price-item highlight">
              <span class="label">需支付:</span>
              <el-input-number 
                v-model="row.Price" 
                :min="0" 
                :max="9999999" 
                :precision="2" 
                class="price-input"
                @change="handlePriceChange(row)"
              />
              <span class="unit">元</span>
            </div>
            <div class="price-item">
              <span class="label">积分:</span>
              <el-input-number 
                v-model="row.Points" 
                :min="0" 
                :max="9999999" 
                :precision="0" 
                :disabled="true"
                class="price-input"
              />
              <span class="unit">积分</span>
            </div>
          </div>
        </template>
      </el-table-column>
    </el-table>
    <template #footer>
      <el-button type="primary" @click="handleSave">确定</el-button>
      <el-button @click="handleClose">取消</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useStore } from 'vuex'
import { getSpecInfo } from '../api'
import type { AdjustPriceInfo, GetPubSpecInfoByProductIDModel } from '../etypes'
import { calcPriceAndBonus, setPointConfig } from '@/utils/priceUtil'

const store = useStore()

interface Props {
  show: boolean
  productId: number
  mallId?: number
  shopId?: number
  isMall?: boolean
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'save', data: AdjustPriceInfo[]): void
}

const props = withDefaults(defineProps<Props>(), {
  show: false,
  productId: 0,
  mallId: 0,
  shopId: 0,
  isMall: false
})

const emit = defineEmits<Emits>()

const proxyShow = computed({
  get: () => props.show,
  set: (val) => emit('update:show', val)
})

const dialogTitle = computed(() => {
  if (props.isMall) {
    return '售价调整'
  }
  if (props.shopId > 0) {
    return '售价调整'
  }
  return '售价调整（猫酷商品库商品仅支持修改支付金额，商品总价不变）'
})

const specList = ref<GetPubSpecInfoByProductIDModel[]>([])

watch(
  () => props.show,
  async (val) => {
    if (val && props.productId) {
      await loadSpecInfo()
    }
  }
)

const loadSpecInfo = async () => {
  try {
    const mallId = props.mallId || store.getters.mallId
    
    // 获取商场配置,设置积分换算比例
    // 对应原始 ShowSpecInfo.cshtml: var productMoney = parseFloat(@mallConfig.ProductMoney); var productBonus = parseFloat(@mallConfig.ProductBonus);
    const mallConfig = store.getters.mallConfig || {}
    const productMoney = parseFloat(mallConfig.ProductMoney) || 1
    const productBonus = parseFloat(mallConfig.ProductBonus) || 100
    setPointConfig(productMoney, productBonus)
    
    const res: any = await getSpecInfo({
      mallID: mallId,
      productID: props.productId,
      shopID: props.shopId,
      isMall: props.isMall
    })

    if (res?.Code === 1) {
      // 直接使用返回的数据
      specList.value = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取规格信息失败')
    }
  } catch (error) {
    ElMessage.error('获取规格信息失败')
  }
}

/**
 * 用户修改「需支付」时触发
 * 使用 calcPriceAndBonus 同时修正 Price 小数对齐 + 计算积分，
 * 确保 row.Price 始终是经过 setPrice 对齐后的值，与实际计算结果一致。
 */
const handlePriceChange = (row: GetPubSpecInfoByProductIDModel) => {
  const sumPrice = row.SumPrice || 0
  const price = row.Price || 0

  const result = calcPriceAndBonus(sumPrice, price)

  if (result === null) {
    // price > sumPrice，钳回销售价，积分清零
    ElMessage.warning('需支付金额不能大于销售价')
    row.Price = sumPrice
    row.Points = 0
    return
  }

  // 同步修正后的 Price（小数对齐）和积分
  row.Price = result.price
  row.Points = result.points
}

/**
 * 用户修改「销售价」时触发
 * SumPrice 变化后，旧 Price 可能已超出新 SumPrice，
 * 统一将 Price 重置为新 SumPrice 再重算，保证三者一致。
 */
const handleSumPriceChange = (row: GetPubSpecInfoByProductIDModel) => {
  row.Price = row.SumPrice || 0
  handlePriceChange(row)
}

const handleSave = () => {
  if (specList.value.length === 0) {
    ElMessage.warning('没有可调整的规格')
    return
  }

  // 保存前对每行补算一次，防止用户绕过 change 事件直接提交未对齐值
  for (const item of specList.value) {
    const result = calcPriceAndBonus(item.SumPrice || 0, item.Price || 0)
    if (result === null) {
      // 理论上不会出现（handlePriceChange 已拦截），保险兜底
      item.Price = item.SumPrice || 0
      item.Points = 0
    } else {
      item.Price = result.price
      item.Points = result.points
    }
  }

  const adjustPriceList: AdjustPriceInfo[] = specList.value.map(item => ({
    ProductSpecExpensesID: item.ProductSpecExpensesID,
    SkuName: item.SkuName,
    Price: item.Price,
    Points: item.Points
  }))

  emit('save', adjustPriceList)
}

const handleClose = () => {
  specList.value = []
  emit('update:show', false)
}
</script>

<style scoped lang="scss">
.price-config {
  display: flex;
  flex-direction: row;
  gap: 16px;
  padding: 8px 0;
  flex-wrap: wrap;
  align-items: center;
}

.price-item {
  display: flex;
  align-items: center;
  gap: 4px;
  flex-shrink: 0;

  .label {
    min-width: 50px;
    font-size: 14px;
    color: #606266;
  }

  .price-input {
    width: 160px;
    max-width: 160px;
  }

  .unit {
    color: #f56c6c;
    font-size: 12px;
    min-width: 20px;
  }

  &.highlight {
    .label {
      font-weight: 500;
    }
  }
}


:deep(.el-input-number.is-disabled) {
  .el-input__inner {
    background-color: #f5f7fa;
    color: #909399;
  }
}
</style>
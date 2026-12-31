<template>
  <div class="coupon-config">
    <!-- 券兑换地点 -->
    <el-form-item label="券兑换地点：">
      <el-select
        v-model="selectedStorePickUpConfigID"
        placeholder="请选择自提点"
        style="width: 400px"
        :disabled="disabled"
      >
        <el-option
          v-for="item in pickUpList"
          :key="item.ID"
          :label="`${item.PText}${item.CText}${item.AText}${item.Address}`"
          :value="item.ID"
        />
      </el-select>
    </el-form-item>

    <!-- 规格券配置（抖音码时不展示） -->
    <template v-if="hasSpec && specCoupons.length && !(isDouYin && isTiktokCode)">
      <div
        v-for="(specItem, specIndex) in specCoupons"
        :key="specIndex"
        class="spec-coupon-card"
      >
        <!-- 规格标题 -->
        <div class="spec-coupon-card__header" >
          商品规格：{{ specItem?.specValues.join(' ') }}
        </div>

        <!-- 券列表 -->
        <div class="spec-coupon-card__body" >
          <el-form-item label="券列表：" required>
            <div class="coupon-table-wrapper">
              <el-table :data="specItem?.coupons" border stripe size="small">
                <el-table-column label="类型" width="80">
                  <template #default="{ row }">
                    {{ row.TypeName || '-' }}
                  </template>
                </el-table-column>
                <el-table-column label="券编号" width="110" prop="RuleNo" />
                <el-table-column label="券名称" min-width="120" prop="Name" />
                <el-table-column label="库存" width="70" prop="Stock" />
                <el-table-column label="发放方" width="80" prop="Issuer" />
                <el-table-column label="支持口令验证" width="110">
                  <template #default="{ row }">
                    {{ row.SupportPassword ? '是' : '否' }}
                  </template>
                </el-table-column>
                <el-table-column label="是否第三方券" width="110">
                  <template #default="{ row }">
                    {{ row.IsThirdParty ? '是' : '否' }}
                  </template>
                </el-table-column>
                <el-table-column label="有效期" min-width="120" prop="ValidityPeriod" />
                <el-table-column label="" width="100" align="center">
                  <template #header>
                    <el-button
                      type="success"
                      size="small"
                      :icon="Plus"
                      @click="addCoupon(specIndex)"
                      :disabled="disabled || !canModifyCoupon(specIndex)"
                    >
                      选择券
               </el-button>
                  </template>
                  <template #default="{ $index }">
                    <el-button
                      type="danger"
                      link
                      :icon="Delete"
                      @click="removeCoupon(specIndex, $index)"
                      :disabled="disabled || !canModifyCoupon(specIndex)"
                    />
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </el-form-item>

          <!-- 退款方式 -->
          <el-form-item label="退款方式：">
            <el-checkbox
              v-model="specItem.isExpireAutoRefund"
              :disabled="disabledRefund || isDouYin"
              @change="onSpecRefundChange"
            >
              过期自动退
            </el-checkbox>
            <el-checkbox
              v-model="specItem.isAnyRefund"
              :disabled="disabledRefund || isDouYin"
              @change="onSpecRefundChange"
            >
              随意退
            </el-checkbox>
            <el-text v-if="isDouYin" type="info" style="margin-left: 8px">
              抖音商品不支持修改退款方式
            </el-text>
          </el-form-item>
        </div>
      </div>
    </template>

    <!-- 优惠券选择对话框 -->
    <CouponIframe ref="couponIframeRef" :multiple="false" :extra-query="extraQuery" @confirm="handleSelectCoupon" />
  </div>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { Plus, Delete } from '@element-plus/icons-vue'
import CouponIframe from '@/components/CouponIframe/index.vue'
import type { StorePickUpConfigResponse } from '../etypes'

interface Coupon {
  CVRID: number
  Type: number
  TypeName: string
  RuleNo: string
  Name: string
  Stock: number
  Issuer: string
  SupportPassword: boolean
  IsThirdParty: boolean
  ValidityPeriod: string
}

interface SpecCoupon {
  specValues: string[]
  coupons: Coupon[]
  isExpireAutoRefund: boolean
  isAnyRefund: boolean
}

interface SpecCombination {
  stock: number | string
  [key: string]: any
}

interface Props {
  storePickUpConfigID?: number
  isExpireAutoRefund?: boolean
  isAnyRefund?: boolean
  specCoupons?: SpecCoupon[]
  specCombinations?: SpecCombination[]
  hasSpec?: boolean
  pickUpList?: StorePickUpConfigResponse[]
  isDouYin?: boolean
  isTiktokCode?: boolean // 是否抖音码
  disabled?: boolean
  disabledRefund?: boolean
  mallID?: number
  shopID?: number
  groupID?: number
  couponControlUrl?: string
  /** 额外查询参数，透传给 CouponIframe 拼接到 iframeUrl 末尾 */
  extraQuery?: string
  editMode?: boolean // 编辑模式：已有规格组合的券不可添加/删除
  originalSpecKeys?: string[] // 编辑模式下原始规格组合的specValues标识列表
}

const props = withDefaults(defineProps<Props>(), {
  isExpireAutoRefund: true,
  isAnyRefund: true,
  hasSpec: false,
  specCombinations: () => [],
  isDouYin: false,
  isTiktokCode: false,
  disabled: false,
  disabledRefund: false,
  mallID: 0,
  shopID: 0,
  groupID: 0,
  editMode: false,
  originalSpecKeys: () => []
})

const emit = defineEmits<{
  'update:storePickUpConfigID': [value: number]
  'update:isExpireAutoRefund': [value: boolean]
  'update:isAnyRefund': [value: boolean]
  'update:specCoupons': [value: SpecCoupon[]]
}>()

const selectedStorePickUpConfigID = ref<number | undefined>(props.storePickUpConfigID)
const specCoupons = ref<SpecCoupon[]>(props.specCoupons || [])
const couponIframeRef = ref<InstanceType<typeof CouponIframe> | null>(null)
const currentSpecIndex = ref(0)

// 判断某个规格组合的券是否可操作（添加/删除）
// 编辑模式下，父组件传入的 originalSpecKeys 标识了老的规格组合，这些不可操作
const canModifyCoupon = (specIndex: number): boolean => {
  if (!props.editMode) return true
  if (!props.originalSpecKeys || props.originalSpecKeys.length === 0) return true
  const specItem = specCoupons.value[specIndex]
  if (!specItem) return true
  const key = (specItem.specValues || []).join(',')
  return !props.originalSpecKeys.includes(key)
}

// 确保每个规格项都有退款方式字段
const ensureRefundFields = (items: SpecCoupon[]) => {
  return items.map(item => ({
    ...item,
    isExpireAutoRefund: item.isExpireAutoRefund ?? props.isExpireAutoRefund,
    isAnyRefund: item.isAnyRefund ?? props.isAnyRefund
  }))
}

// 添加券
const addCoupon = (specIndex: number) => {
  const combo = props.specCombinations?.[specIndex]
  const stock = Number(combo?.stock ?? '')
  if (!combo || combo.stock === '' || combo.stock === null || combo.stock === undefined || isNaN(stock)) {
    ElMessage.warning('请先设置库存，再添加券')
    return
  }
  currentSpecIndex.value = specIndex
  couponIframeRef.value?.showData()
}

// 删除券
const removeCoupon = (specIndex: number, couponIndex: number) => {
  specCoupons.value[specIndex].coupons.splice(couponIndex, 1)
  emit('update:specCoupons', [...specCoupons.value])
}

// 处理选择券（CouponIframe confirm 回调）- 每次选一个，追加到列表
const handleSelectCoupon = (data: any) => {
  const raw = data?.returnItem
  if (!raw) return

  // 单选返回对象，多选返回数组，统一取第一个
  const item = Array.isArray(raw) ? raw[0] : raw
  if (!item) return

  const specIdx = currentSpecIndex.value
  const existingCoupons = specCoupons.value[specIdx]?.coupons || []

  // 重复检查
  if (existingCoupons.some((c: any) => c.CVRID === (item.ID || 0))) {
    ElMessage.warning(`券「${item.Name || item.RuleNo}」已存在，不能重复添加`)
    return
  }

  // 券库存校验：当前规格stock + 其他所有已引用该券的规格stock之和 <= item.StoreOverCount
  const storeOverCount = Number(item.StoreOverCount ?? 0)
  const currentStock = Number(props.specCombinations?.[specIdx]?.stock ?? 0)
  let totalStockNeed = currentStock
  specCoupons.value.forEach((specItem, j) => {
    if (j === specIdx) return
    const alreadyUsed = specItem.coupons.some((c: any) => c.CVRID === (item.ID || 0))
    if (alreadyUsed) {
      totalStockNeed += Number(props.specCombinations?.[j]?.stock ?? 0)
    }
  })
  if (storeOverCount < totalStockNeed) {
    ElMessage.warning('所选券库存不足!')
    return
  }

  const coupon: Coupon = {
    CVRID: item.ID || 0,
    Type: item.Type || 0,
    TypeName: item.TypeName || '',
    RuleNo: item.RuleNo || '',
    Name: item.Name || '',
    Stock: storeOverCount,
    Issuer: item.JoinMallList?.[0]?.Name || '',
    SupportPassword: !!item.SupportPassword,
    IsThirdParty: !!item.IsThirdParty,
    ValidityPeriod: item.YXQ || ''
  }

  // 追加到当前规格的券列表
  specCoupons.value[specIdx].coupons.push(coupon)
  emit('update:specCoupons', [...specCoupons.value])
}

// 规格退款方式变更
const onSpecRefundChange = () => {
  emit('update:specCoupons', [...specCoupons.value])
}

// 监听props变化
watch(() => props.storePickUpConfigID, (newVal) => {
  selectedStorePickUpConfigID.value = newVal
})

watch(() => props.specCoupons, (newVal) => {
  if (newVal) {
    specCoupons.value = ensureRefundFields([...newVal])
  }
}, { deep: true })

// 监听内部状态变化
watch(selectedStorePickUpConfigID, (newVal) => {
  if (newVal !== undefined) {
    emit('update:storePickUpConfigID', newVal)
  }
})
</script>

<style scoped lang="scss">
.coupon-config {
  .spec-coupon-card {
    border: 1px solid #dcdfe6;
    border-radius: 8px;
   margin-bottom: 16px;
    overflow: hidden;

    &__header {
      padding: 10px 16px;
      font-size: 14px;
      font-weight: 500;
      color: #303133;
      border-bottom: 1px solid #ebeef5;
      background: #fafafa;
    }

    &__body {
      padding: 12px 16px 4px;

      .coupon-table-wrapper {
        width: 100%;
      }
    }
  }
}
</style>
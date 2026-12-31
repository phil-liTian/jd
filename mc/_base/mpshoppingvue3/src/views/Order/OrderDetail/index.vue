<template>
  <el-card >
    <template #header>
      <div class="card-header">
        <h3>订单详情</h3>
        <el-button type="primary" :icon="Printer" @click="handlePrint">打印订单</el-button>
      </div>
    </template>
    <!-- 订单基本信息 -->
    <el-card shadow="never" class="mb-4">
      <template #header>
        <span>订单基本信息</span>
      </template>
      <el-descriptions :column="3" border>
        <el-descriptions-item label="订单编号">{{ orderData.Order.OrderNo }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ formatTime(orderData.Order.CreateTime) }}</el-descriptions-item>
        <el-descriptions-item label="付款时间">{{ orderData.Order.PayTime ? formatTime(orderData.Order.PayTime) : '-' }}</el-descriptions-item>
        <el-descriptions-item label="运费">{{ orderData.Order.PostFee }} 元</el-descriptions-item>
        <el-descriptions-item label="包装费">{{ orderData.Order.ParkingFee }} 元</el-descriptions-item>
        <el-descriptions-item label="运输方式">{{ getDeliverTypeDesc(orderData.Order.DeliverType) }}</el-descriptions-item>
        <el-descriptions-item label="运单号码">
          <template v-if="orderData.Order.ExpressNumber">
            {{ orderData.Order.ExpressNumber }}
            <el-link type="primary" :underline="false" @click="handleViewExpress">查看物流信息</el-link>
          </template>
          <template v-else>-</template>
        </el-descriptions-item>
        <el-descriptions-item label="收货地址" :span="2">{{ orderAddress }}</el-descriptions-item>
        <el-descriptions-item label="收货人">{{ orderData.Order.Receiver || '-' }}</el-descriptions-item>
        <el-descriptions-item label="联系电话">{{ orderData.Order.ReceiverPhone || '-' }}</el-descriptions-item>
        <el-descriptions-item label="用户名">{{ orderData.Order.UserName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="手机号">{{ orderData.Order.Mobile || '-' }}</el-descriptions-item>
        <el-descriptions-item v-if="orderData.Order.InvoiceTitle" label="发票">{{ orderData.Order.InvoiceTitle }}</el-descriptions-item>
        <el-descriptions-item label="备注1">{{ orderData.Order.ClientRemark || '-' }}</el-descriptions-item>
        <el-descriptions-item label="备注2">{{ orderData.Order.UserRemark || '-' }}</el-descriptions-item>
      </el-descriptions>
    </el-card>

    <!-- 订单明细列表 -->
    <el-card shadow="never" class="mb-4">
      <template #header>
        <span>订单明细列表</span>
      </template>
      <el-table :data="orderDetails" border>
        <el-table-column prop="ProductName" label="商品名称" min-width="150" align="center" />
        <el-table-column prop="PropertyValueNames" label="规格" min-width="120" align="center" />
        <el-table-column label="价格" width="120" align="center">
          <template #default="{ row }">
            {{ getPriceDesc(row.SalePrice, row.Points) }}
          </template>
        </el-table-column>
        <el-table-column prop="Quantity" label="下单数量" width="100" align="center" />
        <el-table-column prop="BackQuantity" label="退款数量(含退款中)" width="160" align="center" />
        <el-table-column label="剩余数量" width="100" align="center">
          <template #default="{ row }">
            {{ row.Quantity - row.BackQuantity }}
          </template>
        </el-table-column>
        <!-- 动态促销列（与后端 GetPromotionCatetoryList 顺序一致，跳过 PointsCashForPoints 和 MemberPromoton） -->
        <template v-for="promotionType in promotionCategoryList" :key="promotionType">
          <template v-if="promotionType !== PromotionCatetory.PointsCashForPoints && promotionType !== PromotionCatetory.MemberPromoton">
          <el-table-column :label="getPromotionTypeDesc(promotionType)" width="120" align="center">
            <template #default="{ row }">
          <span v-if="promotionType === PromotionCatetory.Member">
              <template v-if="getPromotionPrice(row, promotionType) !== '0'">
                {{ getPromotionPrice(row, promotionType) }}<br /><span style="color: gray; font-size: 12px">(会员折扣)</span>
              </template>
              <template v-else>0</template>
            </span>
            <span v-else-if="promotionType === PromotionCatetory.PointsCash">{{ getPromotionPriceCash(row) }}</span>
              <span v-else>{{ getPromotionPrice(row, promotionType) }}</span>
            </template>
          </el-table-column>
          <!-- 积分抵现后额外增加一列消耗积分 -->
          <el-table-column v-if="promotionType === PromotionCatetory.PointsCash" label="积分抵现消耗积分" width="140" align="center">
            <template #default="{ row }">
              {{ getPromotionPoints(row, PromotionCatetory.PointsCash) }}
            </template>
          </el-table-column>
          </template>
        </template>
        <el-table-column label="包装费" width="100" align="center">
          <template #default="{ row }"> {{ row.ParkingFee }} 元 </template>
        </el-table-column>
        <el-table-column label="总计金额" width="120" align="center">
          <template #default="{ row }">
            {{ getPriceDesc(row.SubTotalPrice2, row.SubTotalPoints2) }}
          </template>
        </el-table-column>
        <el-table-column label="合计金额" width="120" align="center" :rowspan="orderDetails.length">
          <template #default>
            <div>
              <div>{{ getPriceDesc(orderTotalPrice, orderTotalPoints) }}</div>
              <div v-if="orderData.Order.DeliverType & 2" style="font-size: 12px; color: #666">(运费: {{ orderData.Order.PostFee }} 元)</div>
            </div>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 订单日志 -->
    <el-card shadow="never" class="mb-4">
      <template #header>
        <span>订单日志</span>
      </template>
      <el-table :data="orderData.OrderDetails" border>
        <el-table-column label="创建时间" width="170" align="center">
          <template #default="{ row }">
            {{ formatTime(row.CreateTime) }}
          </template>
        </el-table-column>
        <el-table-column label="类型" width="100" align="center">
          <template #default="{ row }">
            <span :style="{ color: row.OrderMode === 2 ? 'red' : '' }">
              {{ getOrderModeText(row.OrderMode) }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="退款状态" width="120" align="center">
          <template #default="{ row }">
            {{ getOrderDetailStatusText(row.OrderDetailStatus) }}
          </template>
        </el-table-column>
        <el-table-column prop="ProductName" label="商品名称" min-width="150" align="center" />
        <el-table-column prop="PropertyValueNames" label="规格" min-width="120" align="center" />
        <el-table-column label="下单数量(退单数量)" width="150" align="center">
          <template #default="{ row }">
            <span :style="{ color: row.OrderMode === 2 ? 'red' : '' }">
              {{ row.OrderMode === 2 ? row.BackQuantity : row.Quantity }}
            </span>
          </template>
        </el-table-column>
      </el-table>

      <div style="text-align: right; padding: 20px 100px 0 0">
        <span style="font-size: 18px; font-weight: bold">
          订单合计：{{ getPriceDesc(orderData.Order.TotalPrice3, orderData.Order.TotalPoints3) }} (包含运费)
        </span>
        <template v-if="hasRefundOrder">
          &nbsp;&nbsp;&nbsp;&nbsp;
          <span>已退：{{ getPriceDesc(refundedPrice, refundedPoints) }}</span>
          &nbsp;&nbsp;&nbsp;&nbsp;
          <span>剩余可退：{{ getPriceDesc(refundingPrice, refundingPoints) }}</span>
        </template>
      </div>
    </el-card>

    <!-- 打印区域 -->
    <div v-show="false" ref="printArea">
      <div class="print-content">
        <div class="merchant-copy">
          <div class="print-title">商户联</div>
          <div class="print-row">订单编号:{{ orderData.Order.OrderNo }}</div>
          <div class="print-row">运输方式:{{ getDeliverTypeDesc(orderData.Order.DeliverType) }}</div>
          <div class="divider-line"></div>
          <div class="address">{{ orderAddress }}</div>
          <div class="divider-line"></div>
          <div class="print-row">收货人:{{ maskReceiver(orderData.Order.Receiver) }}</div>
          <div class="print-row">联系电话：{{ maskPhone(orderData.Order.ReceiverPhone) }}</div>
          <div class="divider-line"></div>
          <template v-for="(detail, index) in printOrderDetails" :key="index">
            <div class="product-item">
              <div class="product-name">{{ detail.ProductName }}</div>
              <table class="product-table">
                <tr>
                  <td>规格</td>
                  <td>下单数量</td>
                  <td>价格</td>
                </tr>
                <tr>
                  <td>{{ detail.PropertyValueNames }}</td>
                  <td>{{ detail.Quantity - detail.BackQuantity }}</td>
                  <td>{{getPriceDesc(detail.SalePrice + detail.DiscountPrice, detail.Points + detail.DiscountPoints) }}</td>
                </tr>
              </table>
            </div>
          </template>
          <div class="dashed-line"></div>
          <div class="print-row-right">
            <template v-for="(item, index) in promotionCategoryList" :key="index">
              <div v-if="getTotalPromotionPrice(item) > 0 || getTotalPromotionPoints(item) > 0" class="promotion-item">
                {{ getPromotionTypeDesc(item) }}：{{ getPriceDesc(getTotalPromotionPrice(item), getTotalPromotionPoints(item)) }}
              </div>
            </template>
          </div>
          <div class="print-row-right">总计金额：{{ getPriceDesc(getSubTotalPrice, getSubTotalPoints) }}</div>
          <div class="print-row-right total-amount">
            合计金额({{ orderData.Order.DeliverType & 2 ? '含运费' : '自提' }})：
            {{ getPriceDesc(orderData.Order.TotalPrice3, orderData.Order.TotalPoints3) }}
          </div>
          <div class="divider-line"></div>
          <div class="print-row">创建时间：{{ formatTime(orderData.Order.CreateTime) }}</div>
          <div class="print-row">付款时间：{{ orderData.Order.PayTime ? formatTime(orderData.Order.PayTime) : '' }}</div>
        </div>

        <div class="customer-copy">
          <div class="print-title">顾客联</div>
          <div class="print-row">订单编号:{{ orderData.Order.OrderNo }}</div>
          <div class="print-row">运输方式:{{ getDeliverTypeDesc(orderData.Order.DeliverType) }}</div>
          <div class="divider-line"></div>
          <div class="address">{{ orderAddress }}</div>
          <div class="divider-line"></div>
          <div class="print-row">收货人:{{ maskReceiver(orderData.Order.Receiver) }}</div>
          <div class="print-row">联系电话：{{ maskPhone(orderData.Order.ReceiverPhone) }}</div>
          <div class="divider-line"></div>
          <template v-for="(detail, index) in printOrderDetails" :key="`cust-${index}`">
            <div class="product-item">
              <div class="product-name">{{ detail.ProductName }}</div>
              <table class="product-table">
                <tr>
                  <td>规格</td>
                  <td>下单数量</td>
                  <td>价格</td>
                </tr>
                <tr>
                  <td>{{ detail.PropertyValueNames }}</td>
                  <td>{{ detail.Quantity - detail.BackQuantity }}</td>
                  <td>{{ getPriceDesc(detail.SalePrice + detail.DiscountPrice, detail.Points + detail.DiscountPoints) }}</td>
                </tr>
              </table>
            </div>
          </template>
          <div class="dashed-line"></div>
          <div class="print-row-right">
            <template v-for="(item, index) in promotionCategoryList" :key="`cust-promo-${index}`">
              <div v-if="getTotalPromotionPrice(item) > 0 || getTotalPromotionPoints(item) > 0" class="promotion-item">
                {{ getPromotionTypeDesc(item) }}：{{ getPriceDesc(getTotalPromotionPrice(item), getTotalPromotionPoints(item)) }}
              </div>
            </template>
          </div>
          <div class="print-row-right">总计金额：{{ getPriceDesc(getSubTotalPrice, getSubTotalPoints) }}</div>
          <div class="print-row-right total-amount">
            合计金额({{ orderData.Order.DeliverType & 2 ? '含运费' : '自提' }})：
            {{ getPriceDesc(orderData.Order.TotalPrice3, orderData.Order.TotalPoints3) }}
          </div>
          <div class="divider-line"></div>
          <div class="print-row">创建时间：{{ formatTime(orderData.Order.CreateTime) }}</div>
          <div class="print-row">付款时间：{{ orderData.Order.PayTime ? formatTime(orderData.Order.PayTime) : '' }}</div>
        </div>
      </div>
    </div>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Printer } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import * as api from './api'
import type { OrderRoot, OrderDetailInfo, PromotionItem } from './etypes'
import { PromotionCatetory, PromotionType, OrderMode, OrderDetailStatus } from './etypes'
import store from '@/store'
defineOptions({
  name: 'OrderDetail',
})

const route = useRoute()
const router = useRouter()

const ispcl = computed(() => route.query.ispcl === '1')

const printArea = ref<HTMLElement>()
const loading = ref(false)
const orderData = ref<OrderRoot>({
  Order: {} as any,
  OrderDetails: [],
  OrderPromotionDetails: [],
})

// 收货地址（与后端 Address() 方法逻辑一致）
const orderAddress = computed(() => {
  const order = orderData.value.Order
  if (order.HomeAddress) {
    return order.HomeAddress
  }
  if (order.DeliverType & 2) {
    const arr: string[] = []
    if (order.Province) arr.push(order.Province)
    if (order.City) arr.push(order.City)
    if (order.District) arr.push(order.District)
    if (order.Town) arr.push(order.Town)
    if (order.ReceiveAddress) arr.push(order.ReceiveAddress)
    return arr.join(',')
  }
  return ''
})

// 正常订单详情列表
const orderDetails = computed(() => {
  return orderData.value.OrderDetails.filter((item) => item.OrderMode === 1 && item.Status === 1)
})

// 打印用的订单明细（排除已退完的）
const printOrderDetails = computed(() => {
  return orderDetails.value.filter((item) => item.BackQuantity < item.Quantity)
})

// 订单总价
const orderTotalPrice = computed(() => {
  const total = orderData.value.Order.TotalPrice + orderData.value.Order.PostFee - orderData.value.Order.BackTotalPrice
  return total
})

const orderTotalPoints = computed(() => {
  return orderData.value.Order.TotalPoints3 || 0
})

// 促销类型列表（与后端 GetPromotionCatetoryList 一致，排除 None、AgentNone、StaffNone）
const promotionCategoryList = computed(() => {
  const excludeList = [PromotionCatetory.None, PromotionCatetory.AgentNone, PromotionCatetory.StaffNone]
  const allValues: PromotionCatetory[] = [
    PromotionCatetory.Member,
    PromotionCatetory.Seckill,
    PromotionCatetory.Promotion,
    PromotionCatetory.MoneyOff,
    PromotionCatetory.Group,
    PromotionCatetory.Medal,
    PromotionCatetory.Distribution,
    PromotionCatetory.PointsCash,
    PromotionCatetory.PointsCashForPoints,
    PromotionCatetory.TiktokAcitvity,
    PromotionCatetory.MemberPromoton,
  ]
  return allValues.filter((v) => !excludeList.includes(v))
})

// 是否有退款订单
const hasRefundOrder = computed(() => {
  return orderData.value.OrderDetails.filter((item) => item.OrderMode === 2 && item.Status === 1).length > 0
})

// 已退款
const refundedPrice = computed(() => {
  const refundedList = orderData.value.OrderDetails.filter((item) => item.OrderMode === 2 && item.Status === 1 && item.OrderDetailStatus === OrderDetailStatus.Refunded)
  let price = refundedList.reduce((sum, item) => sum + (item.BackPrice || 0), 0)

  // 如果是物流订单且无运单号且全部退款，运费也要退
  if (
    orderData.value.Order.DeliverType & 2 &&
    !orderData.value.Order.ExpressNumber &&
    orderData.value.Order.PostFee > 0 &&
    orderData.value.Order.IsAllRefund
  ) {
    price += orderData.value.Order.PostFee
  }

  return price
})

const refundedPoints = computed(() => {
  const refundedList = orderData.value.OrderDetails.filter((item) => item.OrderMode === 2 && item.Status === 1 && item.OrderDetailStatus === OrderDetailStatus.Refunded)
  return refundedList.reduce((sum, item) => sum + (item.BackPoints || 0), 0)
})

// 剩余可退
const refundingPrice = computed(() => {
  const refundingList = orderData.value.OrderDetails.filter(
    (item) => item.OrderMode === 2 && item.Status === 1 && (item.OrderDetailStatus === OrderDetailStatus.RefundAudited || item.OrderDetailStatus === OrderDetailStatus.Refunding),
  )
  return refundingList.reduce((sum, item) => sum + (item.BackPrice || 0), 0)
})

const refundingPoints = computed(() => {
  const refundingList = orderData.value.OrderDetails.filter(
    (item) => item.OrderMode === 2 && item.Status === 1 && (item.OrderDetailStatus === OrderDetailStatus.RefundAudited || item.OrderDetailStatus === OrderDetailStatus.Refunding),
  )
  return refundingList.reduce((sum, item) => sum + (item.BackPoints || 0), 0)
})

// 小计金额
const getSubTotalPrice = computed(() => {
  return orderData.value.Order.TotalPrice2 + getTotalPromotionPrice()
})

const getSubTotalPoints = computed(() => {
  return (orderData.value.Order.TotalPoints2 || 0) + getTotalPromotionPoints()
})

// 获取订单详情
const fetchOrderDetail = async () => {
  try {
    loading.value = true
    const orderId = route.query.orderID as string
    const mallId = (store.getters.mallId || store.getters.mallId) as string
    const shopId = store.getters.shopId || '0'

    if (!orderId) {
      ElMessage.error('订单ID不能为空')
      return
    }

    const res: any = await api.OrderGetAPI({
      orderID: Number(orderId),
      mallId: mallId ? Number(mallId) : undefined,
      shopId: shopId ? Number(shopId) : undefined,
    })

    if (res.Code === 1 && res.Data) {
      orderData.value = res.Data
    } else {
      ElMessage.error(res.Message || '获取订单详情失败')
    }
  } catch (error) {
    ElMessage.error('获取订单详情失败')
  } finally {
    loading.value = false
  }
}

// 运输方式描述（对应 .NET DeliverType 枚举 Description）
const getDeliverTypeDesc = (deliverType: number) => {
  const t = Number(deliverType)
  if (t === 4) return '卡券'
  if (t === 5) return '虚拟商品'
  if (t === 10) return '堂食'
  if (t === 11) return '及时送'
  if (t & 2) return '物流'
  if (t & 1) return '自提'
  return '-'
}

// 格式化时间
const formatTime = (time: string | null) => {
  if (!time) return '-'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 价格描述
const getPriceDesc = (price: number, points: number) => {
  if (price > 0 && points > 0) {
    return `${price}元 + ${points}积分`
  } else if (price > 0) {
    return `${price}元`
  } else if (points > 0) {
    return `${points}积分`
  }
  return '0'
}

// 对应 .NET ProductHelper.GetPromotion：将 PromotionItems 按 PromotionCatetory 分组求和
const buildPromotionList = (promotionItems: PromotionItem[]): Map<PromotionCatetory, { price: number; points: number; scAmount: number }> => {
  const map = new Map<PromotionCatetory, { price: number; points: number; scAmount: number }>()
  for (const item of promotionItems) {
    const category = getPromotionCategoryFromType(item.Type)
    const existing = map.get(category)
    if (existing) {
      existing.price += item.SubPromotionPrice
      existing.points += item.SubPromotionPoints
      existing.scAmount += item.SubSCAmount || 0
    } else {
      map.set(category, { price: item.SubPromotionPrice, points: item.SubPromotionPoints, scAmount: item.SubSCAmount || 0 })
    }
  }
  return map
}

// 获取促销价格
const getPromotionPrice = (detail: OrderDetailInfo, promotionType: PromotionCatetory) => {
  const promotionDetail = orderData.value.OrderPromotionDetails.find((pd) => pd.OrderDetailId === detail.ID)
  if (!promotionDetail || !promotionDetail.PromotionItems) return '0'

  const promotionMap = buildPromotionList(promotionDetail.PromotionItems)
  let matched = promotionMap.get(promotionType)
  if (!matched && promotionType === PromotionCatetory.Member) {
    matched = promotionMap.get(PromotionCatetory.MemberPromoton)
  }
  if (!matched) return '0'

  const price = matched.price
  const points = promotionType === PromotionCatetory.PointsCash ? 0 : matched.points
  return price > 0 || points > 0 ? getPriceDesc(price, points) : '0'
}

// 获取积分抵现消耗积分列
const getPromotionPoints = (detail: OrderDetailInfo, promotionType: PromotionCatetory) => {
  const promotionDetail = orderData.value.OrderPromotionDetails.find((pd) => pd.OrderDetailId === detail.ID)
  if (!promotionDetail || !promotionDetail.PromotionItems) return '-'

  const promotionMap = buildPromotionList(promotionDetail.PromotionItems)
  const matched = promotionMap.get(promotionType)
  if (!matched) return '-'
  return Math.abs(matched.points).toString()
}

// 获取总计促销价格（与后端 total_PromotionList 逻辑一致，直接按 category 匹配）
const getTotalPromotionPrice = (promotionType?: PromotionCatetory) => {
  let total = 0
  orderDetails.value.forEach((detail) => {
    const promotionDetail = orderData.value.OrderPromotionDetails.find((pd) => pd.OrderDetailId === detail.ID)
    if (!promotionDetail || !promotionDetail.PromotionItems) return
    const promotionMap = buildPromotionList(promotionDetail.PromotionItems)
    if (promotionType !== undefined) {
      const matched = promotionMap.get(promotionType)
      total += matched?.price ?? 0
    } else {
      promotionMap.forEach((val) => { total += val.price })
    }
  })
  return total
}

// 获取总计促销积分（与后端 total_PromotionList 逻辑一致，直接按 category 匹配）
const getTotalPromotionPoints = (promotionType?: PromotionCatetory) => {
  let total = 0
  orderDetails.value.forEach((detail) => {
    const promotionDetail = orderData.value.OrderPromotionDetails.find((pd) => pd.OrderDetailId === detail.ID)
    if (!promotionDetail || !promotionDetail.PromotionItems) return
    const promotionMap = buildPromotionList(promotionDetail.PromotionItems)
    if (promotionType !== undefined) {
      const matched = promotionMap.get(promotionType)
      total +=matched?.points ?? 0
    } else {
      promotionMap.forEach((val) => { total += val.points })
    }
  })
  return total
}

// 对应 .NET ProductHelper.GetPromotionType：将 PromotionType 转为 PromotionCatetory
const getPromotionCategoryFromType = (type: number): PromotionCatetory => {
  switch (type) {
    case PromotionType.Member:
      return PromotionCatetory.Member
    case PromotionType.Vouchers:
    case PromotionType.DiscountCoupon:
      return PromotionCatetory.Promotion
    case PromotionType.Seckill:
      return PromotionCatetory.Seckill
    case PromotionType.FullMoney:
    case PromotionType.FullQuantity:
      return PromotionCatetory.MoneyOff
    case PromotionType.Group:
      return PromotionCatetory.Group
    case PromotionType.Medal:
      return PromotionCatetory.Medal
    case PromotionType.TiktokAcitvityDiscount:
      return PromotionCatetory.TiktokAcitvity
    case PromotionType.PointsCash:
      return PromotionCatetory.PointsCash
    case PromotionType.MemberPromotion:
      return PromotionCatetory.MemberPromoton
    default:
      return PromotionCatetory.None
  }
}

// 获取促销类型描述（与 .NET ProductHelper.GetPromotionTypeDesc 一致）
const getPromotionTypeDesc = (type: PromotionCatetory) => {
  const map: Record<number, string> = {
    [PromotionCatetory.Member]: '会员权益优惠',
    [PromotionCatetory.Seckill]: '秒杀优惠',
    [PromotionCatetory.Promotion]: '优惠券优惠',
    [PromotionCatetory.MoneyOff]: '满减优惠',
    [PromotionCatetory.Group]: '拼团优惠',
    [PromotionCatetory.Medal]: '勋章优惠',
    [PromotionCatetory.Distribution]: '推广优惠',
    [PromotionCatetory.PointsCash]: '积分抵现优惠',
    [PromotionCatetory.PointsCashForPoints]: '积分消耗优惠',
    [PromotionCatetory.TiktokAcitvity]: '抖音活动优惠',
    [PromotionCatetory.MemberPromoton]: '会员优惠优惠',
  }
  return map[type] || '-'
}

// 积分抵现列：只显示金额（与 cshtml PointsCash 处理一致）
const getPromotionPriceCash = (detail: OrderDetailInfo) => {
  const promotionDetail = orderData.value.OrderPromotionDetails.find((pd) => pd.OrderDetailId === detail.ID)
  if (!promotionDetail || !promotionDetail.PromotionItems) return '-'
  const promotionMap = buildPromotionList(promotionDetail.PromotionItems)
  const matched = promotionMap.get(PromotionCatetory.PointsCash)
  if (!matched) return '-'
  return matched.price > 0 ? `${matched.price}元` : '0'
}

// 获取订单模式描述
const getOrderModeText = (mode: OrderMode) => {
  const map: Record<OrderMode, string> = {
    [OrderMode.Order]: '下单',
    [OrderMode.ReplenishOrder]: '退款',
  }
  return map[mode] || '0'
}

// 获取订单详情状态描述（与 .NET OrderDetailStatus 枚举 Description 一致）
const getOrderDetailStatusText = (status: OrderDetailStatus) => {
  const map: Record<number, string> = {
    [OrderDetailStatus.Normal]: '正常交易',
    [OrderDetailStatus.Refunding]: '申请退款中',
    [OrderDetailStatus.RefundAudited]: '退款已审核',
    [OrderDetailStatus.Refunded]: '退款已完成',
    [OrderDetailStatus.SystemClose]: '退款驳回或失败作废',
  }
  return map[status] || '-'
}

// 遮盖收货人
const maskReceiver = (receiver: string) => {
  if (!receiver) return ''
  if (receiver.length > 2) {
    return receiver[0] + '*'.repeat(receiver.length - 1)
  }
  return receiver[0] + (receiver[1] ? '*' : '')
}

// 遮盖电话
const maskPhone = (phone: string) => {
  if (!phone) return ''
  return phone.substring(0, 3) + '****' + phone.substring(phone.length - 4)
}

// 打印
const handlePrint = () => {
  if (!printArea.value) return
  const printContent = printArea.value.innerHTML
  const printWindow = window.open('', '_blank')
  if (printWindow) {
    printWindow.document.write(`
      <html>
        <head>
          <style>
            @page {
              size: 80mm auto;
              margin: 0;
            }
            * { box-sizing: border-box; margin: 0; padding: 0; }
            body { font-family: 宋体, SimSun, sans-serif; font-size: 12px; padding: 8px; width: 80mm; max-width: 80mm; overflow: hidden; }
            .print-content { width: 100%; }
            .print-title { font-size: 18px; text-align: center; font-weight: bold; margin-bottom: 6px; }
            .print-row { margin-top: 6px; font-size: 12px; word-break: break-all; }
            .print-row-right { margin-top: 8px; text-align: right; font-size: 12px; }
            .divider-line { margin-top: 8px; height: 1px; border-top: 1px solid black; }
            .dashed-line { margin-top: 10px; height: 1px; border-top: 1px dashed black; }
            .address { margin-top: 8px; font-size: 13px; word-break: break-all; line-height: 1.4; }
            .product-item { margin-top: 8px; }
            .product-name { font-size: 12px; word-break: break-all; line-height: 1.3; }
            .product-table { width: 100%; margin-top: 4px; border-collapse: collapse; font-size: 11px; }
            .product-table td { text-align: right; padding: 2px 0; }
            .product-table td:first-child { text-align: left; width: 35%; }
            .product-table td:nth-child(2) { width: 25%; text-align: center; }
            .product-table td:nth-child(3) { width: 40%; }
            .merchant-copy { margin-bottom: 30px; padding-bottom: 20px; border-bottom: 2px dashed black; }
            .customer-copy { margin-top: 10px; }
            .total-amount { font-weight: bold; font-size: 13px; }
            .promotion-item { font-size: 11px; margin-top: 4px; }
            @media print {
              body { width: 80mm; max-width: 80mm; }
              .merchant-copy { page-break-after: auto; }
            }
          </style>
        </head>
        <body>${printContent}</body>
      </html>
    `)
    printWindow.document.close()
    printWindow.print()
    printWindow.close()
  }
}

// 查看物流信息
const handleViewExpress = () => {
  if (!orderData.value.Order.ExpressNumber) return

  router.push({
    name: 'Order-OrderExpress',
    query: {
      orderID: orderData.value.Order.ID,
      shopID: store.getters.shopId,
      mallId: orderData.value.Order.MallID,
      ispcl: ispcl.value ? 1 : '',
    },
  })
}

onMounted(() => {
  fetchOrderDetail()
})
</script>

<style scoped lang="scss">
.mb-4 {
  margin-bottom: 16px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.print-content {
  font-family: 宋体, SimSun, sans-serif;
  font-size: 12px;
  padding: 8px;
  width: 80mm;
  max-width: 80mm;
}

.print-title {
  font-size: 18px;
  text-align: center;
  font-weight: bold;
  margin-bottom: 6px;
}

.print-row {
  margin-top: 6px;
  font-size: 12px;
  word-break: break-all;
}

.print-row-right {
  margin-top: 8px;
  text-align: right;
  font-size: 12px;
}

.divider-line {
  margin-top: 8px;
  height: 1px;
  border-top: 1px solid black;
}

.dashed-line {
  margin-top: 10px;
  height: 1px;
  border-top: 1px dashed black;
}

.address {
  margin-top: 8px;
  font-size: 13px;
  word-break: break-all;
  line-height: 1.4;
}

.product-item {
  margin-top: 8px;
}

.product-name {
  font-size: 12px;
  word-break: break-all;
  line-height: 1.3;
}

.product-table {
  width: 100%;
  margin-top: 4px;
  border-collapse: collapse;
  font-size: 11px;

  td {
    text-align: right;
    padding: 2px 0;

    &:first-child {
      text-align: left;
      width: 35%;
    }

    &:nth-child(2) {
      width: 25%;
      text-align: center;
    }

    &:nth-child(3) {
      width: 40%;
    }
  }
}

.merchant-copy {
  margin-bottom: 30px;
  padding-bottom: 20px;
  border-bottom: 2px dashed black;
}

.customer-copy {
  margin-top: 10px;
}

.total-amount {
  font-weight: bold;
  font-size: 13px;
}

.promotion-item {
  font-size: 11px;
  margin-top: 4px;
}
</style>

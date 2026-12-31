<template>
  <el-card >
    <template #header>
      <span>评价列表</span>
    </template>

    <!-- 订单信息 -->
    <el-card shadow="never" class="mb-4">
      <template #header>
        <span class="text-primary">订单详情</span>
      </template>
      <el-form label-width="100px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="订单编号：">
              <span>{{ orderInfo.OrderNo || '-' }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建时间：">
              <span>{{ formatTime(orderInfo.CreateTime) }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="付款时间：">
              <span>{{ formatTime(orderInfo.PayTime) }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="运输方式：">
              <span>{{ orderInfo.DeliverType === 1 ? '自提' : '物流' }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="运单号码：">
              <span v-if="orderInfo.ExpressNumber">{{ orderInfo.ExpressNumber }}</span>
              <span v-else>-</span>
              <el-button v-if="orderInfo.ExpressNumber" plain size="small" type="primary" @click="handleViewExpress">
                查看快递
              </el-button>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="收货地址：">
              <span>{{ orderInfo.ReceiveAddress || '-' }}</span>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </el-card>

    <!-- 评价详情列表 -->
    <el-card shadow="never">
      <template #header>
        <span class="text-primary">评价详情列表</span>
      </template>
      <el-table :data="commentList" border>
        <el-table-column prop="ProductName" label="商品名称" min-width="200" align="center" />
        <el-table-column label="评价" min-width="300" align="center">
          <template #default="{ row }">
            <div v-if="row.Comments && row.Comments.length > 0">
              <div v-for="(comment, index) in row.Comments" :key="index" class="comment-item">
                {{ comment.Content }}
              </div>
            </div>
            <span v-else>无</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </el-card>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import dayjs from 'dayjs'
import * as api from '../api'
import type { Order, OrderDetailItem, OrderCommentItem } from '../etypes'

defineOptions({
  name: 'OrderComment'
})

interface CommentDetail {
  ProductName: string
  PropertyValueNames: string
  Comments: OrderCommentItem[]
}
import store from '@/store'
const route = useRoute()
const router = useRouter()

const orderId = computed(() => route.query.orderId as string || '')
const mallId = computed(() => store.getters.mallId )

const orderInfo = ref<Order>({
  ID: 0,
  OrderNo: '',
  TradeRebateNo: '',
  CreateTime: '',
  PayTime: null,
  ReceiptTime: null,
  MallID: 0,
  ShopID: 0,
  UID: 0,
  UserName: '',
  Mobile: '',
  Receiver: '',
  ReceiverPhone: '',
  ReceiveAddress: '',
  OrderStatus: 0,
  OrderPayStatus: 0,
  PayType: 0,
  OrderType: 0,
  DeliverType: 0,
  DeliveryMethod: 0,
  TransportFormType: 0,
  ProductSource3TP: 0,
  JDSendStatus: 0,
  JDSendMark: '',
  PostFee: 0,
  ParkingFee: 0,
  TotalPrice: 0,
  TotalPoints: 0,
  TotalPrice2: 0,
  TotalPoints2: 0,
  TotalPrice3: 0,
  TotalPoints3: 0,
  BackTotalPrice: 0,
  ExpressNumber: '',
  ExpressCompanyName: '',
  InvoiceTitle: '',
  ClientRemark: '',
  UserRemark: '',
  IsComment: false,
  IsRefunding: false,
  IsAllRefund: false,
  SBDTimeStart: null,
  SBDTimeEnd: null,
  Note: '',
  IdentityName: '',
  IdentityNo: '',
  shopId:store.getters.shopId
})

const commentList = ref<CommentDetail[]>([])

// 格式化时间
const formatTime = (time: string | null) => {
  if (!time) return '-'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 查看快递
const handleViewExpress = () => {
  router.push({
    name: 'Order-OrderExpress',
    query: { 
      orderId: orderInfo.value.ID, 
      mallId: mallId.value, 
      shopId:store.getters.shopId,
      expressNumber: orderInfo.value.ExpressNumber 
    }
  })
}

// 获取订单评价
const fetchOrderComment = async () => {
  try {
    const res: any = await api.OrderGetOrderCommentAPI({
      orderId: orderId.value,
      mallId: mallId.value,
      shopId:store.getters.shopId
    })
    if (res.Code === 1 && res.Data) {
      orderInfo.value = res.Data.Order || orderInfo.value
      
      // 组装评价列表
      const details = res.Data.OrderDetails || []
      const comments = res.Data.Comments || []
      
      commentList.value = details.map((detail: OrderDetailItem) => ({
        ProductName: detail.ProductName,
        PropertyValueNames: detail.PropertyValueNames,
        Comments: comments.filter((c: OrderCommentItem) => c.OrderDetailID === detail.ID)
      }))
    } else {
      ElMessage.error(res.Message || '获取评价信息失败')
    }
  } catch (error) {
    ElMessage.error('获取评价信息失败')
  }
}

onMounted(() => {
  if (orderId.value) {
    fetchOrderComment()
  }
})
</script>

<style scoped lang="scss">
.mb-4 {
  margin-bottom: 16px;
}

.text-primary {
  color: #409eff;
}

.comment-item {
  padding: 4px 0;
  border-bottom:1px dashed #eee;
  
  &:last-child {
    border-bottom: none;
  }
}
</style>
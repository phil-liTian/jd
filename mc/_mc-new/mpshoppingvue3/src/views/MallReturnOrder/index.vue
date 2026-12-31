<template>
  <el-card  >
    <!-- <h3>退单统计</h3>
    <el-divider /> -->
    
    <!-- 统计图表区域 -->
    <!-- <el-card style="margin-bottom: 20px">
      <div ref="chartRef" style="width: 100%; height: 400px;"></div>
    </el-card> -->
    
    <h3>退单列表</h3>
    <el-divider />
    <el-form ref="searchFormRef" :model="searchForm" label-width="140px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="订单编号" prop="OrderNo">
            <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable style="width: 400px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="订单状态" prop="ReturnOrderStatus">
            <el-select v-model="searchForm.ReturnOrderStatus" placeholder="全部" filterable clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option label="申请退款" :value="1" />
              <el-option label="退款驳回" :value="2" />
              <el-option label="审核通过待退款" :value="6" />
              <el-option label="打款中" :value="3" />
              <el-option label="退款完成" :value="4" />
              <el-option label="退款失败" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="申请时间" prop="StartTime">
            <el-date-picker
              v-model="applyDateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              clearable
              style="width: 400px"
            />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="退款成功时间" prop="ReturnedTimeStart">
            <el-date-picker
              v-model="returnDateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="defaultTime"
              clearable
              style="width: 400px"
            />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="关键字" prop="SearchWords">
            <el-input v-model="searchForm.SearchWords" placeholder="下单人ID、手机号" clearable style="width: 400px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="支付方式" prop="OwnPayType">
            <el-select v-model="searchForm.OwnPayType" placeholder="全部" filterable clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option
                v-for="type in payTypeList"
                :key="type.value"
                :label="type.label"
                :value="type.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleSearchReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button v-if="canExport" type="primary" icon="Download" @click="handleExport">导出Excel订单</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData" v-loading="loading" stripe style="width: 100%">
          <el-table-column prop="orderNo" label="订单编号" width="260" >
            <template #default="{ row }">
              <div>{{ row.ReturnOrder?.OrderNo }}</div>
              <div>（{{ row.ReturnOrder?.RefundNo }}）</div>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="所属渠道" label="所属渠道" width="120">
            <template #default="{ row }">
              {{ getChannelDesc(row.Order?.Channel) || '--' }}
            </template>
          </el-table-column> -->
          <el-table-column prop="deliverType" label="收货方式" width="120">
            <template #default="{ row }">
              {{ getDeliverTypeDesc(row.Order?.DeliverType) || '--' }}
            </template>
          </el-table-column>

          <el-table-column prop="payType" label="支付方式" width="120">
            <template #default="{ row }">
              {{ getPayDesc(row.Order) }}
            </template>
          </el-table-column>

          <el-table-column prop="returnAmount" label="退款金额" width="120">
            <template #default="{ row }">
              {{ getPriceDesc(row.ReturnOrder?.ReturnAmount, row.ReturnOrder?.ReturnBonus) }}
            </template>
          </el-table-column>

          <el-table-column prop="returnReason" show-overflow-tooltip label="退款原因" min-width="250">
            <template #default="{ row }">
              <el-tooltip :content="row.ReturnOrder?.ReturnReason || '--'" placement="top" :show-after="200">
                <span class="text-ellipsis" style="display: inline-block; max-width: 150px;">{{ row.ReturnOrder?.ReturnReason || '--' }}</span>
              </el-tooltip>
            </template>
          </el-table-column>

          <el-table-column prop="returnNote" label="退款说明" min-width="150">
            <template #default="{ row }">
              <el-tooltip :content="row.ReturnOrder?.ReturnNote || '--'" placement="top" :show-after="200">
                <span class="text-ellipsis" style="display: inline-block; max-width: 150px;">{{ row.ReturnOrder?.ReturnNote || '--' }}</span>
              </el-tooltip>
            </template>
          </el-table-column>

          <el-table-column prop="applyReturnTime" label="申请时间" width="170">
            <template #default="{ row }">
              {{ formatTime(row.ReturnOrder?.ApplyReturnTime) }}
            </template>
          </el-table-column>

          <el-table-column prop="checkReturnTime" label="审核时间" width="170">
            <template #default="{ row }">
              {{ row.ReturnOrder?.CheckReturnTime ? formatTime(row.ReturnOrder?.CheckReturnTime) : '--' }}
            </template>
          </el-table-column>

          <el-table-column prop="returnedTime" label="完成时间" width="170">
            <template #default="{ row }">
              {{ row.ReturnOrder?.ReturnedTime ? formatTime(row.ReturnOrder?.ReturnedTime) : '--' }}
            </template>
          </el-table-column>

          <el-table-column prop="userInfo" label="下单人ID/名称/手机" width="180">
            <template #default="{ row }">
              <div>{{ row.Order?.UID }}</div>
              <div>{{ row.Order?.UserName || '--' }}</div>
              <div>{{ row.Order?.Mobile || '--' }}</div>
            </template>
          </el-table-column>

          <el-table-column prop="returnOrderStatus" label="退款状态" width="150">
            <template #default="{ row }">
              {{ getReturnOrderStatusDesc(row.ReturnOrder?.ReturnOrderStatus) || '--' }}
            </template>
          </el-table-column>

          <el-table-column prop="rejectReason" label="驳回/失败原因" min-width="150">
            <template #default="{ row }">
              <el-tooltip
                :content="
                  row.ReturnOrder?.ReturnOrderStatus === 5
                    ? row.ReturnOrder?.ReturnFailReason || '--'
                    : row.ReturnOrder?.RejectReason || '--'
                "
                placement="top"
                :show-after="200"
              >
                <span class="text-ellipsis" style="display: inline-block; max-width: 150px;">{{
                  row.ReturnOrder?.ReturnOrderStatus === 5
                    ? (row.ReturnOrder?.ReturnFailReason || '--')
                    : (row.ReturnOrder?.RejectReason || '--')
                }}</span>
              </el-tooltip>
            </template>
          </el-table-column>

          <el-table-column prop="receiverInfo" label="收货人信息" width="180">
            <template #default="{ row }">
              <div v-if="row.Order?.Receiver">{{ row.Order.Receiver }}</div>
              <div v-if="row.Order?.ReceiverPhone">{{ row.Order.ReceiverPhone }}</div>
              <div v-if="!row.Order?.Receiver && !row.Order?.ReceiverPhone">--</div>
            </template>
          </el-table-column>

          <el-table-column prop="pickUpCount" label="自提商品核销" width="140">
            <template #default="{ row }">
              <div v-if="row.Order?.DeliverType === 1">
                <el-button type="primary" link size="small" @click="showPickUpLog(row)">
                  {{ getPickUpCount(row) }}/{{ row.OrderDetailInfo?.Quantity || 0 }}
                </el-button>
              </div>
              <div v-else>--</div>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:8px 0">
                <el-button
                  v-if="checkCanApprove(row)"
                  type="primary"
                  plain
                  size="small"
                  @click="handleApprove(row)"
                >
                  审核通过
                </el-button>
                <el-button
                  v-if="checkCanReject(row)"
                  type="danger"
                  plain
                  size="small"
                  @click="handleReject(row)"
                >
                  审核驳回
                </el-button>
                <el-button
                  v-if="checkCanReset(row)"
                  type="primary"
                  plain
                  size="small"
                  @click="handleResetAudit(row)"
                >
                  重置审核
                </el-button>
                <el-button
                  v-if="checkCanDeliver(row)"
                  type="primary"
                  plain
                  size="small"
                  @click="handleDeliver(row)"
                >
                  确认退款
                </el-button>
                <el-button
                  type="primary"
                  plain
                  size="small"
                  @click="handleViewDetail(row)"
                >
                  详情
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <tablePagination v-model:page="pagination.pageIndex" v-model:limit="pagination.pageSize" :total="pagination.total"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 驳回对话框 -->
  <RejectDialog
    v-model:visible="rejectDialogVisible"
    :return-id="rejectForm.id"
    :mall-id="rejectForm.mallId"
    @confirm="handleRejectConfirm"
  />

  <!-- 部分退单审核通过 - 退货地址选择对话框 -->
  <ApproveDialog
    v-model:visible="approveDialogVisible"
    :return-id="approveDialogForm.returnId"
    :mall-id="approveDialogForm.mallId"
    :shop-id="approveDialogForm.shopId"
    :is-pcl-order="approveDialogForm.isPclOrder"
    @confirm="handleApproveConfirm"
  />

  <!-- 自提核销记录对话框 -->
  <PickUpLogDialog
    v-model:visible="pickUpLogDialogVisible"
    :delivery-logs="deliveryLogs"
  />
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, nextTick, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import store from '@/store'
import dayjs from 'dayjs'
import * as api from './api'
import { returnOrderStatusOptions, returnOrderStatusTextMap, deliverTypeTextMap, ReturnOrderStatus, ProductSource3TP } from './etypes'
import RejectDialog from './components/RejectDialog.vue'
import ApproveDialog from './components/ApproveDialog.vue'
import PickUpLogDialog from './components/PickUpLogDialog.vue'
import { getPayTypeOptions } from '@/utils/payType'
import checkPermission from '@/utils/permission'
import tablePagination from '@/components/Pagination/index.vue'
import router from '@/router'
import * as echarts from 'echarts'
defineOptions({
  name: 'MallReturnOrderIndex',
})

// 获取 mallId
const mallId = computed(() => store.getters.mallId)

// 权限检查
const canExport = computed(() => checkPermission('OrderMallExport'))
const canProcessReturn = computed(() => checkPermission('ReturnOrderProcessMall'))
const canDeliveredReturn = computed(() => checkPermission('ReturnOrderDeliveredMall'))
const canReturn = computed(() => checkPermission('ReturnOrderReturn'))

// 搜索表单
const searchFormRef = ref()
const searchForm = reactive({
  MallID: mallId.value,
  OrderNo: '',
  ReturnOrderStatus: 0,
  StartTime: '',
  EndTime: '',
  ReturnedTimeStart: '',
  ReturnedTimeEnd: '',
  SearchWords: '',
  OwnPayType: 0,
  PageIndex: 1,
  PageSize: 20,
})



// 日期选择器的默认时间
const defaultTime = [
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 1, 1, 23, 59, 59)
]

// 日期范围 - 申请时间（去掉默认值）
const applyDateRange = ref<[string, string] | null>(null)
const returnDateRange = ref<[string, string] | null>(null)

// 监听日期范围变化，点击x清除时同步清空searchForm中的时间字段
watch(applyDateRange, (val) => {
  if (!val) {
    searchForm.StartTime = ''
    searchForm.EndTime = ''
  }
})
watch(returnDateRange, (val) => {
  if (!val) {
    searchForm.ReturnedTimeStart = ''
    searchForm.ReturnedTimeEnd = ''
  }
})

// 支付方式列表（使用统一方法获取）
const payTypeList = getPayTypeOptions()

// 表格数据
const tableData = ref<any[]>([])
const loading = ref(false)
const pagination = reactive({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
})

// 驳回对话框
const rejectDialogVisible = ref(false)
const rejectForm = reactive({
  id: 0,
  mallId: mallId.value,
  reason: '',
})

// 部分退单审核通过 - 地址选择对话框
const approveDialogVisible = ref(false)
const approveDialogForm = reactive({
  returnId: 0,
  mallId: 0,
  shopId: 0,
  isPclOrder: false,
})
const pendingApproveRow = ref<any>(null)

// 自提核销记录对话框
const pickUpLogDialogVisible = ref(false)
const deliveryLogs = ref<any[]>([])
const shopList = ref<any[]>([])

onMounted(() => {
  fetchReturnOrderList()
  initChart()
})

// 图表相关
const chartRef = ref<HTMLElement>()
let chartInstance: echarts.ECharts | null = null

// 示例统计数据（实际应该从API获取）
const chartData = {
  dates: [
    "2022-10-27", "2022-10-28", "2022-10-29", "2022-10-31", "2022-11-01", 
    "2022-11-02", "2022-11-03", "2022-11-04", "2022-11-07", "2022-11-08"
  ].slice(0, 10), // 只显示前10个数据点作为示例
  orders: [107, 97, 3, 26, 71, 90, 14, 17, 35, 37],
  payOrders: [68, 75, 2, 21, 61, 80, 12, 17, 30, 25]
}

// 初始化图表
const initChart = async () => {
  await nextTick()
  
  if (!chartRef.value) return
  
  chartInstance = echarts.init(chartRef.value)
  
  const option: echarts.EChartsOption = {
    title: {
      text: '退单统计趋势图',
      left: 'center'
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'cross',
        label: {
          backgroundColor: '#6a7985'
        }
      }
    },
    legend: {
      data: ['退单数量', '支付退单数量'],
      top: 'bottom'
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '10%',
      containLabel: true
    },
    xAxis: {
      type: 'category',
      boundaryGap: false,
      data: chartData.dates,
      axisLabel: {
        rotate: 45
      }
    },
    yAxis: {
      type: 'value',
      name: '订单数量'
    },
    series: [
      {
        name: '退单数量',
        type: 'line',
        data: chartData.orders,
        smooth: true,
        itemStyle: {
          color: '#5470c6'
        },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(84, 112, 198, 0.3)' },
            { offset: 1, color: 'rgba(84, 112, 198, 0.05)' }
          ])
        }
      },
      {
        name: '支付退单数量',
        type: 'line',
        data: chartData.payOrders,
        smooth: true,
        itemStyle: {
          color: '#91cc75'
        },
        areaStyle: {
          color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
            { offset: 0, color: 'rgba(145, 204, 117, 0.3)' },
            { offset: 1, color: 'rgba(145, 204, 117, 0.05)' }
          ])
        }
      }
    ]
  }
  
  chartInstance.setOption(option)
  
  // 响应式调整图表大小
  window.addEventListener('resize', handleResize)
}

// 处理图表大小调整
const handleResize = () => {
  chartInstance?.resize()
}

// 获取支付方式描述（参考C#页面OrderHelper.GetPayDesc逻辑）
const getPayDesc = (order: any) => {
  return order.PayTypeDesc || '--'
  
}

// 获取价格描述
const getPriceDesc = (returnAmount: number, returnBonus: number) => {
  let desc = `¥${returnAmount?.toFixed(2) || '0.00'}`
  if (returnBonus > 0) {
    desc += ` + ${returnBonus?.toFixed(2) || '0.00'}积分`
  }
  return desc
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return '--'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取收货方式描述
const getDeliverTypeDesc = (deliverType: number) => {
  return deliverTypeTextMap[deliverType] || '--'
}

// 获取退款状态描述
const getReturnOrderStatusDesc = (status: number) => {
  return returnOrderStatusTextMap[status] || '--'
}

// 获取核销数量
const getPickUpCount = (row: any) => {
  if (
    row?.OrderDetailPickUp?.PickUpRecords?.length > 0
  ) {
    return row.OrderDetailPickUp.PickUpRecords[0]?.Quantity || 0
  }
  return 0
}

const checkCanApprove = (row: any) => {
  if (!canProcessReturn.value) return false
  if (row.ReturnOrder?.ReturnOrderStatus !== ReturnOrderStatus.Request) return false
  if (row.AutoRefund) return false

  const shop = shopList.value.find(
    (s: any) => s.ShopID === row.ReturnOrder.ShopID && s.MallID === row.ReturnOrder.MallID
  )
  return !!(shop?.CanApproveReturn)
}

const checkCanReject = (row: any) => {
  if (!canProcessReturn.value) return false
  if (row.ReturnOrder?.ReturnOrderStatus !== ReturnOrderStatus.Request) return false
  if (row.AutoRefund) return false

  const shop = shopList.value.find(
    (s: any) => s.ShopID === row.ReturnOrder.ShopID && s.MallID === row.ReturnOrder.MallID
  )
  return !!(shop?.CanApproveReturn)
}

const checkCanReset = (row: any) => {
  if (!canDeliveredReturn.value) return false
  if (
    row.ReturnOrder?.ReturnOrderStatus !== ReturnOrderStatus.Approved &&
    row.ReturnOrder?.ReturnOrderStatus !== ReturnOrderStatus.Delivering
  ) return false
  if (row.AutoRefund) return false

  const shop = shopList.value.find(
    (s: any) => s.ShopID === row.ReturnOrder.ShopID && s.MallID === row.ReturnOrder.MallID
  )
  if (!shop?.CanApproveReturn) return false

  return (
    row.Order?.ProductSource3TP === ProductSource3TP.JDCPT ||
    row.Order?.ProductSource3TP === ProductSource3TP.JDWorldwide
  )
}

const checkCanDeliver = (row: any) => {
  if (!canDeliveredReturn.value) return false
  if (row.ReturnOrder?.ReturnOrderStatus !== ReturnOrderStatus.Approved) return false
  if (row.AutoRefund) return false

  const shop = shopList.value.find(
    (s: any) => s.ShopID === row.ReturnOrder.ShopID && s.MallID === row.ReturnOrder.MallID
  )
  return !!(shop?.CanApproveReturn)
}

// 获取列表数据
const fetchReturnOrderList = async () => {
  loading.value = true
  try {
    const params: any = {
      ...searchForm,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
    }

    if (applyDateRange.value && applyDateRange.value.length === 2) {
      params.StartTime = applyDateRange.value[0]
      params.EndTime = applyDateRange.value[1]
    }

    if (returnDateRange.value && returnDateRange.value.length === 2) {
      params.ReturnedTimeStart = returnDateRange.value[0]
      params.ReturnedTimeEnd = returnDateRange.value[1]
    }

    const result: any = await api.getReturnOrderListAPI(params)
    if (result?.Code === 1) {
      tableData.value = result.Data?.ReturnOrderRoot || []
      pagination.total = result.Data?.ReturnOrderCount || 0
      shopList.value = result.Data?.Shops || []
    } else {
      ElMessage.error(result?.Message || '获取列表失败')
    }
  } catch (error) {
    console.error('获取列表失败:', error)
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  pagination.pageIndex = 1
  fetchReturnOrderList()
}

// 搜索重置
const handleSearchReset = () => {
  searchFormRef.value?.resetFields()
  applyDateRange.value = null
  returnDateRange.value = null
  searchForm.OrderNo = ''
  searchForm.ReturnOrderStatus = 0
  searchForm.SearchWords = ''
  searchForm.OwnPayType = 0
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  searchForm.ReturnedTimeStart = ''
  searchForm.ReturnedTimeEnd = ''
  pagination.pageIndex = 1
  fetchReturnOrderList()
}

// 刷新
const handleRefresh = () => {
  fetchReturnOrderList()
}

// 导出
const handleExport = async () => {
    const params: any = {
      ...searchForm,
    }
    if (applyDateRange.value && applyDateRange.value.length === 2) {
      params.StartTime = applyDateRange.value[0]
      params.EndTime = applyDateRange.value[1]
    }
    if (returnDateRange.value && returnDateRange.value.length === 2) {
      params.ReturnedTimeStart = returnDateRange.value[0]
      params.ReturnedTimeEnd = returnDateRange.value[1]
    }
  const res: any = await api.exportReturnOrderAPI(params)
  
  handlerExportCommon(res)

}

// 审核通过
const handleApprove = async (row: any) => {
  // 部分退单分支：OrderStatus===Accomplished(8) 且 非JDCPT 且 DeliverType非卡券
  // 对应 cshtml 第213行：order.OrderStatus == Accomplished && order.ProductSource3TP != JDCPT && order.DeliverType != Coupon
  const isPartialReturn =
    Number(row.Order?.OrderStatus) === 8 &&
    row.Order?.ProductSource3TP !== 1 &&
    row.Order?.DeliverType !== 4

  if (isPartialReturn) {
    const isPclOrder = row.ReturnOrder?.ShopID > 0 &&
      (row.ReturnOrder?.SourceMallID > 0 || row.ReturnOrder?.SourceShopID > 0)
    const effectiveMallId = isPclOrder ? row.ReturnOrder.SourceMallID : row.ReturnOrder.MallID
    const effectiveShopId = isPclOrder ? row.ReturnOrder.SourceShopID : row.ReturnOrder.ShopID

    pendingApproveRow.value = row
    approveDialogForm.returnId = row.ReturnOrder.ID
    approveDialogForm.mallId = effectiveMallId
    approveDialogForm.shopId = effectiveShopId
    approveDialogForm.isPclOrder = isPclOrder
    approveDialogVisible.value = true
    return
  }

  const showSpecTips =
    row.promotionItems && row.promotionItems.some((item: any) => item.PromotionType === 2)
      ? 1
      : 0

  let msg = '确认要审核通过吗？'
  if (showSpecTips === 1) {
    msg +=
      '<br/> <div style=\'color:#609ffe;font-size:12px;margin-top: 5px;\'>友情提示：退款后会同步撤销核销优惠券，券撤销核销后依然会触发发券业务（如团购）的过期自动退，请知悉</div>'
  }

  try {
    await ElMessageBox.confirm(msg, '提示', {
      dangerouslyUseHTMLString: true,
      confirmButtonText: '确定',
      cancelButtonText: '取消',
    })

    await doApproveRequest(row.ReturnOrder.ID, row.ReturnOrder.MallID, false, 0)
  } catch (error) {
    if (error !== 'cancel') {
      console.error('审核失败:', error)
    }
  }
}

// 执行审核通过请求（含 force 重试逻辑）
const doApproveRequest = async (id: number, mallId: number, isForce: boolean, shopAddressID: number) => {
  const result: any = await api.approveReturnOrderAPI({ id, mallId, isForce, shopAddressID })

  if (result?.AlertMessage) {
    await ElMessageBox.confirm(result.AlertMessage, '提示', {
      confirmButtonText: '退款审核通过',
      cancelButtonText: '关闭',
    })
    await api.approveReturnOrderAPI({ id, mallId, isForce: true, shopAddressID })
  }

  ElMessage.success('审核成功')
  fetchReturnOrderList()
}

// 部分退单审核通过确认（地址选择弹框回调）
const handleApproveConfirm = async (data: { shopAddressID: number; addressType: number }) => {
  const row = pendingApproveRow.value
  if (!row) return
  approveDialogVisible.value = false
  try {
    await doApproveRequest(row.ReturnOrder.ID, row.ReturnOrder.MallID, false, data.shopAddressID)
  } catch (error) {
    if (error !== 'cancel') {
      console.error('审核失败:', error)
    }
  }
  pendingApproveRow.value = null
}

// 审核驳回
const handleReject = (row: any) => {
  rejectForm.id = row.ReturnOrder.ID
  rejectForm.mallId = row.ReturnOrder.MallID
  rejectForm.reason = ''
  rejectDialogVisible.value = true
}

// 确认驳回
const handleRejectConfirm = async (data: any) => {
  try {
    const result: any = await api.rejectReturnOrderAPI(
      data.id,
      data.mallId,
      data.reason
    )

    if (result?.Code === 1) {
      ElMessage.success(result.Message || '驳回成功')
      rejectDialogVisible.value = false
      fetchReturnOrderList()
    } else {
      ElMessage.error(result?.Message || '驳回失败')
    }
  } catch (error) {
    console.error('驳回失败:', error)
  }
}

// 重置审核
const handleResetAudit = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认重置到未审核状态吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
    })

    const result: any = await api.approveResetReturnOrderAPI(
      row.ReturnOrder.ID,
      row.ReturnOrder.MallID
    )

    if (result?.AlertMessage) {
      ElMessage.error(result.AlertMessage)
    } else {
      ElMessage.success('重置审核成功')
      fetchReturnOrderList()
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('重置审核失败:', error)
    }
  }
}

// 确认退款
const handleDeliver = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认退款给买家吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
    })

    const result: any = await api.deliveredReturnOrderAPI(
      row.ReturnOrder.ID,
      row.ReturnOrder.MallID
    )

    if (result?.AlertMessage) {
      ElMessage.error(result.AlertMessage)
    } else {
      ElMessage.success('确认退款成功')
      fetchReturnOrderList()
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('确认退款失败:', error)
    }
  }
}

// 查看详情
const handleViewDetail = (row: any) => {
  const isPclOrder = row.ReturnOrder.ShopID === 7777777
  // const orderDetailUrl = isPclOrder
  //   ? `/Order/OrderDetail/${row.ReturnOrder.OrderID}?mallID=${row.ReturnOrder.MallID}`
  //   : `/Order/OrderDetail/${row.ReturnOrder.OrderID}?mallID=${row.ReturnOrder.MallID}&shopID=${row.ReturnOrder.ShopID}`
  router.push({
    name: 'Order-OrderDetail',
    query: { mallID: row.ReturnOrder.MallID, shopID: row.ReturnOrder.ShopID,orderID:row.ReturnOrder.OrderID,ispcl:isPclOrder?1:'' },
  })
  // window.open(orderDetailUrl, '_blank')
}

// 显示自提核销记录
const showPickUpLog = (row: any) => {
  if (
    row?.DeliveryLogs.length > 0
  ) {
    // 按时间倒序排序
    deliveryLogs.value = [...row.DeliveryLogs].sort(
      (a, b) => new Date(b.CreateTime).getTime() - new Date(a.CreateTime).getTime()
    )
    pickUpLogDialogVisible.value = true
  } else {
    ElMessage.info('暂无核销记录')
  }
}

// 分页
const doPagination = (e: any) => {
  pagination.pageIndex = e.page
  pagination.pageSize = e.limit
  fetchReturnOrderList()
}
</script>

<style scoped lang="scss">
</style>
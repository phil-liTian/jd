<template>
  <el-card >
    <h3>订单概览</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="下单时间" prop="timeType">
            <el-select v-model="searchForm.timeType" placeholder="请选择时间类型" @change="handleTimeTypeChange">
              <el-option label="近7天" :value="1" />
              <el-option label="近30天" :value="2" />
              <el-option label="自然月" :value="3" />
              <el-option label="自然日" :value="4" />
              <el-option label="自定义时段" :value="5" />
            </el-select>
            <el-col :span="24" v-if="searchForm.timeType === 1 || searchForm.timeType === 2">
              <el-text type="info">{{ timeRangeText }}</el-text>
            </el-col>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单状态" prop="OrderStatus">
            <el-select v-model="searchForm.OrderStatus" placeholder="全部" clearable filterable>
              <el-option label="全部" :value="0" />
              <el-option label="已支付" :value="2" />
              <el-option label="已受理" :value="3" />
              <el-option label="已发货" :value="4" />
              <el-option label="成功交易订单" :value="8" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户" prop="ShopID">
            <el-select v-model="searchForm.ShopID" placeholder="全部" clearable filterable>
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopList" :key="shop.ShopID" :label="shop.ShopName" :value="shop.ShopID" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="searchForm.timeType === 3" :gutter="20">
        <el-col :span="8">
          <el-form-item label="选择月份" prop="monthDate">
            <el-date-picker v-model="monthDate" type="month" placeholder="选择月份" format="YYYY-MM"
              value-format="YYYY-MM" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="searchForm.timeType === 4" :gutter="20">
        <el-col :span="8">
          <el-form-item label="选择日期" prop="dayDate">
            <el-date-picker v-model="dayDate" type="date" placeholder="选择日期" format="YYYY-MM-DD"
              value-format="YYYY-MM-DD" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="searchForm.timeType === 5" :gutter="20">
        <el-col :span="12">
          <el-form-item label="自定义时段" prop="dateRange">
            <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期"
              end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-text type="info">统计周期仅限90天以内</el-text>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-space>
          <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
          <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
          <el-button type="primary">全部交易总额:{{ summary.totalAmount }}元</el-button>
          <el-button type="primary">全部实收总额:{{ summary.actualAmount }}元</el-button>
          <el-button type="primary">全部退款总额:{{ summary.refundAmount }}元</el-button>
          <el-button type="primary">全部优惠总额:{{ summary.discountAmount }}元</el-button>
        </el-space>
        <div style="color:#909399;font-size:12px;margin-top:4px">注：以上总额统计为符合查询条件的全部数据，非当前页</div>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData" border stripe v-loading="loading" style="width: 100%" :row-class-name="tableRowClassName">
          <el-table-column label="商户名称" align="center" width="150">
            <template #default="{ row }">
              <el-tooltip :content="row.ShopName" placement="top">
                <span class="shop-name">{{ row.ShopName }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="订单应付总额" align="center" width="140">
            <template #header>
              <el-tooltip content="下单付款总金额，包含运费、退款金额" placement="top">
                 <el-col alient="center">
                  <span>订单应付总额</span>
                  <el-icon><QuestionFilled /></el-icon>
                </el-col>
              </el-tooltip>
            </template>
            <template #default="{ row }">
              {{ formatNumber(row.TotalPrice) }}
            </template>
          </el-table-column>
          <el-table-column label="订单实付总额" align="center" width="140">
            <template #header>
              <el-tooltip content="订单最终支付总额，不包含退款金额，若全额退款同样包含运费" placement="top">
                <el-col align="center">
                  <span>订单实付总额</span>
                  <el-icon><QuestionFilled /></el-icon>
                </el-col>
              </el-tooltip>
            </template>
            <template #default="{ row }">
              {{ formatNumber(row.TotalPrice - row.ReturnTotalPrice) }}
            </template>
          </el-table-column>
          <el-table-column label="订单笔数" align="center" width="140">
            <template #header>
              <el-tooltip content="支付成功的订单笔数，不包含取消订单和超时自动关闭的订单" placement="top">
                <el-col align="center">
                  <span>订单笔数</span>
                  <el-icon><QuestionFilled /></el-icon>
                </el-col>
              </el-tooltip>
            </template>
            <template #default="{ row }">
              {{ row.OrderCount }}
            </template>
          </el-table-column>
          <el-table-column prop="OrderPerson" label="订单人数" align="center" width="100" />
          <el-table-column prop="ReturnTotalPrice" label="成功退款金额" align="center" width="120">
            <template #default="{ row }">
              {{ formatNumber(row.ReturnTotalPrice) }}
            </template>
          </el-table-column>
          <el-table-column prop="ReturnOrderCount" label="成功退单笔数" align="center" width="120" />
          <el-table-column prop="ReturnOrderPerson" label="成功退单人数" align="center" width="120" />
          <el-table-column label="优惠总额" align="center" width="140">
            <template #header>
              <el-tooltip content="所有订单参与优惠的金额总和，如优惠券、秒杀等优惠" placement="top">
                <el-col align="center">
                  <span>优惠总额</span>
                  <el-icon><QuestionFilled /></el-icon>
                </el-col>
              </el-tooltip>
            </template>
            <template #default="{ row }">
              {{ formatNumber(calculateDiscount(row)) }}
            </template>
          </el-table-column>
          <el-table-column label="补差总额" align="center" width="140">
            <template #header>
              <el-tooltip content="所有订单参与商场补差的金额总和，如优惠券、秒杀等优惠补差" placement="top">
                <el-col align="center">
                  <span>补差总额</span>
                  <el-icon><QuestionFilled /></el-icon>
                </el-col>
              </el-tooltip>
            </template>
            <template #default="{ row }">
              {{ formatNumber(row.SC_Price) }}
            </template>
          </el-table-column>
          <el-table-column prop="ShopTotalPrice" label="商户实收总额" align="center" width="120">
            <template #default="{ row }">
              {{ formatNumber(row.ShopTotalPrice) }}
            </template>
          </el-table-column>
          <el-table-column label="运费总额" align="center" width="120">
            <template #default="{ row }">
              {{ formatNumber(row.JDPaidPostFee + row.PostFee) }}
            </template>
          </el-table-column>
          <el-table-column prop="ReturnPostFee" label="运费退款" align="center" width="120">
            <template #default="{ row }">
              {{ formatNumber(row.ReturnPostFee) }}
            </template>
          </el-table-column>
          <el-table-column prop="CostPrice" label="成本总价" align="center" width="120">
            <template #default="{ row }">
              {{ formatNumber(row.CostPrice) }}
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="searchForm.pageIndex" v-model:page-size="searchForm.pageSize"
          :total="total" :page-sizes="[10, 20, 50, 80]" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handleCurrentChange" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, Refresh, RefreshLeft, Download } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import { getOrderStatisticsListAPI, exportOrderStatisticsAPI,getShopByMallIdAPI } from './api'
import type { SearchForm, OrderStatistics, Summary } from './etypes'

const router = useRouter()
const formRef = ref()
const searchForm = reactive<SearchForm>({
  MallID: store.getters.mallId || 0,
  timeType: 1,
  orderDate: '',
  completeDate: '',
  OrderStatus: 0,
  ShopID: store.getters.shopId || 0,
  pageIndex: 1,
  pageSize: 10
})

const monthDate = ref<string>('')
const dayDate = ref<string>('')
const dateRange = ref<[string, string] | []>([])
const timeRangeText = ref<string>('')
const loading = ref(false)
const orderList = ref<OrderStatistics[]>([])
const total = ref(0)
const summary = reactive<Summary>({
  totalAmount: '0',
  actualAmount: '0',
  refundAmount: '0',
  discountAmount: '0'
})

const shopList = ref<any[]>([])

// 接口返回的全量总计行数据（非当前页汇总）
const totalRowData = ref<(OrderStatistics & { ShopName: string }) | null>(null)

// 表格行样式类名
const tableRowClassName = ({ row, rowIndex }: { row: any; rowIndex: number }) => {
  if (row && row.ShopName === '总计') {
    return 'total-row'
  }
  return ''
}

// 格式化数字为保留两位小数
const formatNumber = (value: number): string => {
  if (value === null || value === undefined) return '0.00'
  return value.toFixed(2)
}

// 表格数据源,包含总计行
const tableData = computed(() => {
  if (totalRowData.value) {
    return [...orderList.value, totalRowData.value]
  }
  return orderList.value
})

const getDay = (day: number): string => {
  const today = new Date()
  const targetDay = new Date(today.getTime() + 1000 * 60 * 60 * 24 * day)
  const year = targetDay.getFullYear()
  const month = String(targetDay.getMonth() + 1).padStart(2, '0')
  const date = String(targetDay.getDate()).padStart(2, '0')
  return `${year}-${month}-${date}`
}

const handleTimeTypeChange = () => {
  monthDate.value = ''
  dayDate.value = ''
  dateRange.value = []

  if (searchForm.timeType === 1) {
    timeRangeText.value = `${getDay(-7)} 至 ${getDay(-1)}`
  } else if (searchForm.timeType === 2) {
    timeRangeText.value = `${getDay(-30)} 至 ${getDay(-1)}`
  }
}

const calculateDiscount = (row: OrderStatistics): number => {
  return (
    row.CouponPromotion_Price +
    row.SeckillPromotion_Price +
    row.MoneyOffPromotion_Price +
    row.GroupPromotion_Price +
    row.MemberPromotion_Price +
    row.MedalPromotion_Price +
    row.TiktokPromotion_Price +
    row.PointsCashPromotion_Price
  )
}

const buildSearchData = (): SearchForm | null => {
  const data = { ...searchForm }

  if (searchForm.timeType === 3 && monthDate.value) {
    data.orderDate = monthDate.value
  } else if (searchForm.timeType === 4 && dayDate.value) {
    data.orderDate = dayDate.value
  } else if (searchForm.timeType === 5 && dateRange.value.length === 2) {
    data.orderDate = dateRange.value[0]
    data.completeDate = dateRange.value[1]

    const startDate = new Date(data.orderDate)
    const endDate = new Date(data.completeDate)
    const dateDiff = endDate.getTime() - startDate.getTime()

    if (dateDiff < 0) {
      ElMessage.error('开始时间必须小于结束时间')
      return null
    }

    const dayDiff = Math.floor(dateDiff / (24 * 3600 * 1000))
    if (dayDiff > 90) {
      ElMessage.error('统计周期仅限90天以内')
      return null
    }
  } else if (searchForm.timeType === 1) {
    data.orderDate = getDay(-7)
    data.completeDate = getDay(-1)
  } else if (searchForm.timeType === 2) {
    data.orderDate = getDay(-30)
    data.completeDate = getDay(-1)
  }

  return data
}

const getList = async () => {
  const data = buildSearchData()
  if (!data) return

  loading.value = true
  try {
    const res: any = await getOrderStatisticsListAPI(data)
    if (res.Code === 1) {
      orderList.value = res.Data?.PageList || []
      total.value = res.Data?.Count || 0

      if (res.Data?.TotalData) {
        const td = res.Data.TotalData
        summary.totalAmount = td.TotalPrice?.toFixed(2) || '0.00'
        summary.actualAmount = (td.TotalPrice - td.ReturnTotalPrice)?.toFixed(2) || '0.00'
        summary.refundAmount = td.ReturnTotalPrice?.toFixed(2) || '0.00'
        summary.discountAmount = calculateDiscount(td)?.toFixed(2) || '0.00'
        // 使用接口返回的全量 TotalData 作为表格底部总计行（非当前页汇总）
        totalRowData.value = { ...td, ShopName: '总计' }
      } else {
        totalRowData.value = null
      }
    } else {
      ElMessage.error(res.Message || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  searchForm.pageIndex = 1
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.timeType = 1
  searchForm.OrderStatus = 0
  searchForm.ShopID = 0
  searchForm.pageIndex = 1
  monthDate.value = ''
  dayDate.value = ''
  dateRange.value = []
  handleTimeTypeChange()
  getList()
}

const handleSizeChange = (val: number) => {
  searchForm.pageSize = val
  getList()
}

const handleCurrentChange = (val: number) => {
  searchForm.pageIndex = val
  getList()
}

const handleExport = async () => {
  const data = buildSearchData()
  if (!data) return
  const res: any = await exportOrderStatisticsAPI(data)
  handlerExportCommon(res)

}

const getShopList = async () => {
  try {
    const res: any = await getShopByMallIdAPI({ MallID: store.getters.mallId || 0 })
    if (res.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商户列表失败', error)
  }
}

onMounted(() => {
  getShopList()
  handleTimeTypeChange()
  getList()
})
</script>

<style scoped lang="scss">
.summary-card {
  text-align: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;

  :deep(.el-card__body) {
    padding: 20px;
  }
}

.summary-label {
  font-size: 14px;
  margin-bottom: 10px;
  opacity: 0.9;
}

.summary-value {
  font-size: 24px;
  font-weight: bold;
}

.shop-name {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
}

:deep(.total-row) {
  background-color: #f5f7fa !important;
  font-weight: bold;
  
  td {
    background-color: #f5f7fa !important;
  }
}
</style>
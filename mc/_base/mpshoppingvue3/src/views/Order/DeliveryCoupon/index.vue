<template>
  <el-card>
    <h3>提货券管理</h3>
    <el-divider />
    <!-- 提货券验证 -->
    <el-card v-if="canVerify" shadow="never" class="mb-4">
      <template #header>
        <span>
          提货券验证
          <el-tooltip content="输入提货券的验证码进行验证，如果配有二维码扫描设备，直接扫描二维码即可" placement="top">
            <el-icon>
              <QuestionFilled />
            </el-icon>
          </el-tooltip>
        </span>
      </template>
      <el-form :model="verifyForm" label-width="100px" @submit.prevent="handleVerify">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="验证码：" required>
              <el-input v-model="verifyForm.VCode" placeholder="请输入验证码" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="4">
            <el-button icon="View" type="primary" @click="handleViewCouponDetail">查看券详情</el-button>
          </el-col>
        </el-row>
      </el-form>
    </el-card>

    <!-- 搜索表单 -->
    <el-card shadow="never" class="mb-4">
      <template #header>
        <span>查询条件</span>
      </template>
      <el-form :model="searchForm" label-width="100px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="生成时间：">
              <el-date-picker v-model="dateRange" type="daterange" range-separator="-" start-placeholder="开始时间"
                end-placeholder="结束时间" value-format="YYYY-MM-DD" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="提货券状态：">
              <el-select v-model="searchForm.Status" placeholder="全部" clearable style="width: 100%">
                <el-option label="全部" :value="0" />
                <el-option label="待验证" :value="1" />
                <el-option label="部分验证" :value="3" />
                <el-option label="已验证" :value="2" />
                <el-option label="部分验证(部分自动退款)" :value="4" />
                <el-option label="部分验证(部分已过期)" :value="5" />
                <el-option label="已过期" :value="-1" />
                <el-option label="不可用" :value="-2" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号：">
              <el-input v-model="searchForm.Mobile" placeholder="请输入手机号" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="订单编号：">
              <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="验证码：">
              <el-input v-model="searchForm.SVCode" placeholder="请输入验证码" clearable />
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
          <el-button round plain type="primary" icon="RefreshLeft" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 提货券列表 -->
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span>
            提货券列表
            <el-tooltip content="列出所有已领取的提货券，用户信息以及使用状态" placement="top">
              <el-icon>
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </span>
          <div>
            <el-button v-if="canExport" type="primary" :icon="Download" @click="handleExport">Excel导出提货券</el-button>
            <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
          </div>
        </div>
      </template>
      <el-table :data="couponList" border v-loading="loading">
        <el-table-column prop="OrderNo" label="订单编号" width="220" align="center" />
        <el-table-column prop="Name" label="提货券名称" width="150" align="center" />
        <el-table-column label="生成时间" width="170" align="center">
          <template #default="{ row }">
            {{ formatTime(row.CreateTime) }}
          </template>
        </el-table-column>
        <el-table-column prop="VCode" label="验证码" width="160" align="center" />
        <el-table-column prop="UMobile" label="手机号" width="130" align="center" />
        <el-table-column label="商品名称(规格)" min-width="200" align="center">
          <template #default="{ row }">
            <div v-for="(item, index) in row.deliveryCouponItems" :key="index">{{ item.ProductName }}({{
              item.PropertyValueNames }})</div>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="150" align="center">
          <template #default="{ row }">
            <div v-for="(item, index) in row.deliveryCouponItems" :key="index">
              {{ getPickUpStatusText(item.PickUpStatus, row.UseStatus) }}
            </div>
          </template>
        </el-table-column>
        <el-table-column label="已验证数量/总数" width="130" align="center">
          <template #default="{ row }">
            <div v-for="(item, index) in row.deliveryCouponItems" :key="index">{{ item.PickUpQuantity }} / {{
              item.Quantity }}</div>
          </template>
        </el-table-column>
        <el-table-column label="最后验证时间" width="170" align="center">
          <template #default="{ row }">
            <div v-for="(item, index) in row.deliveryCouponItems" :key="index">
              {{  row.UsedTime ? formatTime(row.UsedTime) : '-' }}
            </div>
          </template>
        </el-table-column>
        <el-table-column label="验证人名称" width="120" align="center">
          <template #default="{ row }">
            <div v-for="(item, index) in row.deliveryCouponItems" :key="index">
              {{ item.Creator || row.OperatorName || '-' }}
            </div>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button icon="View" plain size="small" type="primary" @click="handleViewLog(row)">查看日志</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination v-model:current-page="pagination.page" v-model:page-size="pagination.size"
        :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange" @current-change="handleCurrentChange" class="mt-4" />
    </el-card>

    <!-- 日志弹窗 -->
    <el-dialog v-model="logVisible" title="日志信息" width="800px">
      <el-table :data="logList" border>
        <el-table-column prop="Remark" label="说明" min-width="150" />
        <el-table-column prop="OperatorID" label="操作人编号" width="100" align="center" />
        <el-table-column prop="OperatorName" label="操作人" width="140" align="center" />
        <el-table-column label="操作时间" width="170" align="center">
          <template #default="{ row }">
            {{ formatTime(row.OperationTime) }}
          </template>
        </el-table-column>
      </el-table>
      <!-- <el-empty v-if="logList.length === 0" description="暂无数据" /> -->
    </el-dialog>

    <!-- 提货券详情弹窗 -->
    <el-dialog v-model="detailVisible" title="提货券信息详情" width="900px" :close-on-click-modal="false">
      <div v-if="couponDetail">
        <div class="mb-4">
          <span>订单编号：</span>
          <span class="font-bold">{{ couponDetail.OrderRoot.Order.OrderNo }}</span>
        </div>

        <el-table ref="detailTableRef" :data="detailTableData" border @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" align="center" :selectable="isRowSelectable" />
          <el-table-column prop="productName" label="商品名称(规格)" min-width="200" align="center" />
          <el-table-column prop="price" label="单价(元)" width="120" align="center" />
          <el-table-column label="待验证数量" width="130" align="center">
            <template #default="{ row }">
              <el-input-number v-if="row.canSelect" v-model="row.pickUpQuantity" :min="1" :max="row.maxQuantity"
                size="small" controls-position="right" style="width: 100px" />
              <span v-else>{{ row.remainingQuantity }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="verifiedQuantity" label="已验证数量" width="120" align="center" />
          <el-table-column prop="totalPrice" label="总价" width="120" align="center" />
          <el-table-column prop="status" label="验证状态" width="180" align="center" />
        </el-table>
      </div>

      <template #footer>
        <el-button type="primary" @click="handleVerifyCoupon">验证</el-button>
        <el-button @click="detailVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import type { ElTable } from 'element-plus'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Download, Refresh, QuestionFilled, RefreshLeft } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import * as api from '../api'
import type { DeliveryCoupon, DeliveryLog, DeliveryCouponDetail, VerifyProductItem } from './etypes'
import {
  PickUpStatusEnum,
  DeliveryCouponUseStatus,
  PickUpStatusTextMap,
  DeliveryCouponUseStatusTextMap,
  isPickUpSelectable,
} from './etypes'

defineOptions({
  name: 'DeliveryCoupon',
})

const route = useRoute()
const router = useRouter()
const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => String(store.getters.shopId || '0'))

// 权限控制
const canVerify = computed(() => checkPermission('DeliveryCouponDetail'))
const canExport = computed(() => checkPermission('DeliveryCouponExport'))

const dateRange = ref<string[]>([dayjs().subtract(1, 'month').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')])

const searchForm = reactive({
  ShopID: shopId.value,
  StartTime: '',
  EndTime: '',
  Status: 0,
  Mobile: '',
  OrderNo: '',
  SVCode: '',
  PageIndex: 1,
  PageSize: 20,
  MallID:store.getters.mallId
})

const verifyForm = reactive({
  VCode: '',
})

const pagination = reactive({ page: 1, size: 20, total: 0 })
const loading = ref(false)
const couponList = ref<DeliveryCoupon[]>([])
const logVisible = ref(false)
const logList = ref<DeliveryLog[]>([])
const detailVisible = ref(false)
const couponDetail = ref<DeliveryCouponDetail | null>(null)
const detailTableRef = ref<InstanceType<typeof ElTable>>()
const detailTableData = ref<any[]>([])
const selectedRows = ref<any[]>([])

// 表格选择变更
const handleSelectionChange = (rows: any[]) => {
  selectedRows.value = rows
}


// 提货券状态文本（列表中使用，基于 PickUpStatusEnum）
const getPickUpStatusText = (pickUpStatus: number, useStatus: number) => {
  if (PickUpStatusTextMap[pickUpStatus]) {
    return PickUpStatusTextMap[pickUpStatus]
  }
  // 降级：根据券整体 UseStatus 判断
  return DeliveryCouponUseStatusTextMap[useStatus] || '未知'
}

// 格式化时间
const formatTime = (time: string | null) => {
  if (!time) return '-'
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 查询
const handleSearch = () => {
  pagination.page = 1
  searchForm.PageIndex = 1
  fetchCouponList()
}

// 重置
const handleReset = () => {
  Object.assign(searchForm, {
    ShopID: shopId.value,
    StartTime: '',
    EndTime: '',
    Status: 0,
    Mobile: '',
    OrderNo: '',
    SVCode: '',
    PageIndex: 1,
    PageSize: 20,
    MallID:store.getters.mallId
  })
  dateRange.value = [dayjs().subtract(1, 'month').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  fetchCouponList()
}

// 分页
const handleSizeChange = (size: number) => {
  pagination.size = size
  searchForm.PageSize = size
  fetchCouponList()
}

const handleCurrentChange = (page: number) => {
  pagination.page = page
  searchForm.PageIndex = page
  fetchCouponList()
}

// 导出
const handleExport = async () => {
  const params: any = { ...searchForm }
  if (dateRange.value && dateRange.value.length === 2) {
    params.StartTime = dateRange.value[0]
    params.EndTime = dateRange.value[1]
  }
  const res: any = await api.OrderDeliveryCouponExportAPI(params)
  handlerExportCommon(res)

}

// 查看券详情
const handleViewCouponDetail = async () => {
  if (!verifyForm.VCode) {
    ElMessage.warning('请输入验证码')
    return
  }

  try {
    const res: any = await api.OrderGetDeliveryCouponDetailByVCodeAPI({
      mallID: mallId.value,
      shopID: shopId.value,
      sVCode: verifyForm.VCode,
    })

    if (res.Code === 1 && res.Data) {
      couponDetail.value = res.Data
      buildDetailTableData()
      selectedRows.value = []
      detailVisible.value = true
    } else {
      ElMessage.error(res.Message || '获取提货券详情失败')
    }
  } catch (error) {
    ElMessage.error('获取提货券详情失败')
  }
}

// 构建详情表格数据
const buildDetailTableData = () => {
  if (!couponDetail.value) return

  const { OrderRoot, DeliveryCoupon } = couponDetail.value
  const tableData: any[] = []

  OrderRoot.OrderDetails.forEach((orderDetail) => {
    // 只处理订单类型的商品
    if (orderDetail.OrderMode === 1) {
      const pickUpInfo = OrderRoot.orderDetailPickUps.find((p) => p.OrderDetailID === orderDetail.ID) || null

      let status = ''
      let canSelect = false

      if (pickUpInfo) {
        // 根据 PickUpStatusEnum 正确值判断状态
        status = PickUpStatusTextMap[pickUpInfo.PickUpStatus] || '未知'
        canSelect = isPickUpSelectable(pickUpInfo.PickUpStatus)

        // 如果是固定时间间隔且时间未到，则不可选
        if (pickUpInfo.TimeType === 2 && pickUpInfo.PickUpStartDate && new Date(pickUpInfo.PickUpStartDate) > new Date()) {
          canSelect = false
          status = '提货时间未到'
        }
      } else {
        // 没有 pickUpInfo，根据券整体 UseStatus 判断
        status = DeliveryCouponUseStatusTextMap[DeliveryCoupon.UseStatus] || '未知'
        canSelect =
          DeliveryCoupon.UseStatus !== DeliveryCouponUseStatus.NotUse &&
          DeliveryCoupon.UseStatus !== DeliveryCouponUseStatus.Used &&
          DeliveryCoupon.UseStatus !== DeliveryCouponUseStatus.Out
      }

      const remainingQuantity = pickUpInfo ? pickUpInfo.Quantity - pickUpInfo.PickUpQuantity : 0

      tableData.push({
        orderDetailId: orderDetail.ID,
        productName: `${orderDetail.ProductName}(${orderDetail.PropertyValueNames})`,
        price: formatPrice(orderDetail.SalePrice, orderDetail.Points, orderDetail.ExpensesType),
        pickUpQuantity: remainingQuantity,
        maxQuantity: pickUpInfo ? pickUpInfo.Quantity - pickUpInfo.PickUpQuantity : 0,
        verifiedQuantity: pickUpInfo ? pickUpInfo.PickUpQuantity : 0,
        remainingQuantity,
        totalPrice: formatPrice(orderDetail.SubTotalPrice2, orderDetail.SubTotalPoints2, orderDetail.ExpensesType),
        status,
        canSelect,
        pickUpInfo,
      })
    }
  })

  detailTableData.value = tableData
}

// 格式化价格显示
const formatPrice = (price: number, points: number, _expensesType: number) => {
  const roundedPrice = Math.round(price * 100) / 100
  const ceilPoints = Math.ceil(points)
  let priceDesc = ''
  if (roundedPrice > 0) {
    priceDesc += `${roundedPrice}元`
  }
  if (roundedPrice > 0 && ceilPoints > 0) {
    priceDesc += '+'
  }
  if (ceilPoints > 0) {
    priceDesc += `${ceilPoints}积分`
  }
  if (!priceDesc) {
    priceDesc = '0'
  }
  return priceDesc
}

// 判断行是否可选择
const isRowSelectable = (row: any) => {
  return row.canSelect
}

// 验证提货券
const handleVerifyCoupon = async () => {
  const verifyProducts: VerifyProductItem[] = []
  let needConfirm = false

  // 使用 el-table selection API 获取真实选中行
  const checkedRows = selectedRows.value

  if (checkedRows.length === 0) {
    ElMessage.warning('请选择需要核销的商品')
    return
  }

  checkedRows.forEach((row) => {
    if (row.pickUpQuantity > 0) {
      // 检查是否过期
      if (row.pickUpInfo?.PickUpExpire && new Date(row.pickUpInfo.PickUpExpire) < new Date()) {
        needConfirm = true
      }

      verifyProducts.push({
        orderDetailId: row.orderDetailId,
        quantity: row.pickUpQuantity,
      })
    }
  })

  let confirmMessage = `确认验证提货券${verifyForm.VCode}吗?`
  if (needConfirm) {
    confirmMessage = '存在提货有效期已过的商品,是否需要继续验证?'
  }

  ElMessageBox.confirm(confirmMessage, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      try {
        const res: any = await api.OrderVerifyDeliveryCouponAPI({
          mallID: mallId.value,
          shopID: shopId.value,
          sVCode: verifyForm.VCode,
          verifyProducts,
        })

        if (res.Code === 1) {
          ElMessage.success('验证成功')
          detailVisible.value = false
          // 刷新列表
          fetchCouponList()
        } else {
          ElMessage.error(res.Message || '验证失败')
        }
      } catch (error) {
        ElMessage.error('验证失败')
      }
    })
    .catch(() => {
      // 用户取消
    })
}

// 验证提货券
const handleVerify = () => {
  if (!verifyForm.VCode) {
    ElMessage.warning('请输入验证码')
    return
  }
  // 调用验证接口
}

// 查看日志
const handleViewLog = async (row: DeliveryCoupon) => {
  if (row.deliveryCouponItems && row.deliveryCouponItems.length > 0) {
    const orderDetailId = row.deliveryCouponItems[0].OrderDetailId
    try {
      const res: any = await api.OrderGetDeliveryLogAPI({
        orderId: row.OrderID,
        orderDetailId: orderDetailId,
        mallID: store.getters.mallId,
      })
      if (res.Code === 1) {
        logList.value = res.Data || []
        logVisible.value = true
      } else {
        ElMessage.error(res.Message || '获取日志失败')
      }
    } catch (error) {
      ElMessage.error('获取日志失败')
    }
  }
}

// 获取提货券列表
const fetchCouponList = async () => {
  try {
    loading.value = true
    const params: any = { ...searchForm }
    if (dateRange.value && dateRange.value.length === 2) {
      params.StartTime = dateRange.value[0]
      params.EndTime = dateRange.value[1]
    }

    const res: any = await api.OrderGetDeliveryCouponListAPI({...params,mallId:store.getters.mallId})
    if (res.Code === 1 && res.Data) {
      couponList.value = res.Data.DeliveryCoupons || []
      pagination.total = res.Data.Count || 0
    } else {
      ElMessage.error(res.Message || '获取提货券列表失败')
    }
  } catch (error) {
    ElMessage.error('获取提货券列表失败')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchCouponList()
})
</script>

<style scoped lang="scss">
.mb-4 {
  margin-bottom: 16px;
}

.mt-4 {
  margin-top: 16px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.font-bold {
  font-weight: bold;
}
</style>

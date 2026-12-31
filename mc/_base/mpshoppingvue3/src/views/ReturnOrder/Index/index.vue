<template>
  <el-card >
    <h3>退单列表</h3>
    <el-divider />
    <el-form ref="searchFormRef" :model="searchForm" label-width="100px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="订单编号">
            <el-input v-model="searchForm.orderNo" placeholder="请输入订单编号" clearable />
          </el-form-item>
        </el-col>

        <el-col :span="8" v-if="isPCL">
          <el-form-item label="商场">
            <el-select v-model="searchForm.mallIDs" placeholder="全部" filterable clearable @change="handleMallChange">
              <el-option label="全部" :value="0" />
              <el-option v-for="mall in mallList" :key="mall.MallID" :label="`[${mall.MallID}]${mall.MallName}`"
                :value="mall.MallID" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :span="8" v-if="isPCL">
          <el-form-item label="商铺">
            <el-select v-model="searchForm.shopIDs" placeholder="全部" filterable clearable
              :disabled="!searchForm.mallIDs">
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopList" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :span="8" v-if="isPCL">
          <el-form-item label="订单类型">
            <el-select v-model="searchForm.orderLevel" placeholder="全部" clearable>
              <el-option label="全部" :value="0" />
              <el-option v-if="!isGroup" label="公共库商品订单" :value="1" />
              <el-option v-if="!isGroup" label="商场自建商品订单" :value="2" />
              <el-option v-if="isGroup" label="集团自建商品订单" :value="1" />
              <el-option v-if="isGroup" label="商场同步商品订单" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="订单状态">
            <el-select v-model="searchForm.returnOrderStatus" placeholder="全部" clearable>
              <el-option label="全部" :value="0" />
              <el-option label="申请退款中" :value="1" />
              <el-option label="退款驳回" :value="2" />
              <el-option label="打款中" :value="3" />
              <el-option label="退款完成" :value="4" />
              <el-option label="退款失败" :value="5" />
              <el-option label="审核通过" :value="6" />
              <el-option label="退货中" :value="7" />
              <el-option label="取消退款" :value="8" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="申请时间">
            <el-date-picker v-model="applyDateRange" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" clearable />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="退款成功时间">
            <el-date-picker v-model="returnDateRange" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" clearable />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="关键字">
            <el-input v-model="searchForm.searchWords" placeholder="下单人ID、手机号" clearable />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="支付方式">
            <el-select v-model="searchForm.ownPayType" placeholder="全部" filterable clearable>
              <el-option label="全部" :value="0" />
              <el-option v-for="type in payTypeList" :key="type.value" :label="type.label" :value="type.value" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="canExport" type="primary" :icon="Download" @click="handleExport">导出Excel订单</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table ref="tableRef" :data="tableData" v-loading="loading" border stripe :span-method="arraySpanMethod" center @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" v-if="canBatchDeliver" />
          <el-table-column prop="orderNo" label="订单编号" width="250">
            <template #default="{ row }">
              <div>{{ row.orderNo }}</div>
              <div>({{ row.refundNo }})</div>
            </template>
          </el-table-column>
          <el-table-column prop="deliverType" label="收货方式" width="100">
            <template #default="{ row }">
              {{ getDeliverTypeText(row.deliverType) }}
            </template>
          </el-table-column>
          <el-table-column prop="PayTypeDesc" label="支付方式" width="180">
            <!-- <template #default="{ row }">
              {{ getPayDesc(row) }}
            </template> -->
          </el-table-column>
          <el-table-column prop="returnAmount" label="退款金额" width="180">
            <template #default="{ row }">
              {{ getPriceDesc(row.returnAmount, row.returnBonus) }}
            </template>
          </el-table-column>
          <el-table-column prop="returnReason" label="退款原因" width="150" show-overflow-tooltip />
          <el-table-column prop="returnNote" label="退款说明" width="150" show-overflow-tooltip />
          <el-table-column prop="applyReturnTime" label="申请时间" width="180" />
          <el-table-column prop="checkReturnTime" label="审核时间" width="160" />
          <el-table-column prop="returnedTime" label="完成时间" width="160" />
          <el-table-column prop="productName" label="商品名称" width="200" show-overflow-tooltip />
          <el-table-column prop="propertyValueNames" label="商品规格" width="150" />
          <el-table-column v-if="isPCL" prop="mallName" label="商场名称" width="150" />
          <el-table-column v-if="isPCL" prop="shopName" label="商铺名称" width="150" />
          <el-table-column v-if="isPCL" prop="channelName" label="所属渠道" width="120" />
          <el-table-column prop="salePrice" label="价格" width="180">
            <template #default="{ row }">
              {{ getPriceDesc(row.salePrice, row.points) }}
            </template>
          </el-table-column>
          <el-table-column prop="quantity" label="数量" width="80" />
          <el-table-column prop="userInfo" label="下单人ID/名称/手机" width="180">
            <template #default="{ row }">
              <div>{{ row.uid }}</div>
              <div>{{ row.userName }}</div>
              <div>{{ row.mobile }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="returnOrderStatus" label="退款状态" width="120">
            <template #default="{ row }">
              <span>{{ getReturnOrderStatusText(row.returnOrderStatus) }}</span>
              <!-- 退款失败：显示重试和标记（参考cshtml：ReturnFail=5 且 MallID匹配，无hideBtn限制） -->
              <template v-if="row.returnOrderStatus === 5 && canRetryOrMark(row)">
                <br />
                <el-button type="primary" link size="small" @click="handleRetry(row)">重试</el-button>
                <el-button type="primary" link size="small" @click="handleMark(row)">标记</el-button>
              </template>
              <!-- 退款完成且线下退款：显示查看标记 -->
              <template v-if="row.returnOrderStatus === 4 && row.isOffline">
                <br />
                <span>（线下）</span>
                <br />
                <el-button type="primary" link size="small" @click="handleViewRemark(row)">查看标记</el-button>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="returnAddressDetail" label="商家回寄地址" width="200" show-overflow-tooltip />
          <el-table-column prop="rejectReason" label="驳回/失败原因" width="150" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.returnOrderStatus === 5 ? row.returnFailReason : row.rejectReason }}
            </template>
          </el-table-column>
          <el-table-column prop="receiverInfo" label="收货人信息" width="180">
            <template #default="{ row }">
              <div v-if="row.receiver">{{ row.receiver }}</div>
              <div v-if="row.receiverPhone">{{ row.receiverPhone }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="pickUpCount" label="自提商品核销" width="120">
            <template #default="{ row }">
              <!-- DeliverType.StorePickup=1 才是自提，才显示核销信息，可点击查看日志 -->
              <el-button
                v-if="row.deliverType === 1"
                type="primary"
                link
                size="small"
                @click="handleViewPickUpLogs(row)"
              >{{ row.pickUpCount }} / {{ row.pickUpQuantity }}</el-button>
              <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="220" fixed="right">
            <template #default="{ row }">
              <el-space wrap>
                <el-button type="primary" plain size="small" :icon="View" @click="handleView(row)">详情</el-button>
                <!-- 审核通过：分两个分支，与 cshtml 保持一致 -->
                <el-button v-if="canApprove(row)" type="success" plain size="small" icon="Check"
                  @click="handleApprove(row)">审核通过</el-button>
                <el-button v-if="canReject(row)" type="warning" plain size="small" icon="Close"
                  @click="handleReject(row)">审核驳回</el-button>
                <!-- 重置审核：仅 JDCPT(3) 或 JDWorldwide(8) 来源且状态为 Approved(6)/Delivering(7) 时显示 -->
                <el-button v-if="canApproveReset(row)" type="warning" plain size="small" icon="RefreshLeft"
                  @click="handleApproveReset(row)">重置审核</el-button>
                <el-button v-if="canDeliver(row)" type="primary" plain size="small" icon="CircleCheck"
                  @click="handleDeliver(row)">确认退款</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0" v-if="canBatchDeliver">
        <el-checkbox v-model="isSelectAll" @change="handleSelectAll">全选</el-checkbox>
        <el-button type="primary" :disabled="selectedRows.length === 0" @click="handleBatchDeliver" style="margin-left: 12px">批量确认退款</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
          :page-sizes="[10, 20, 50, 100]" :total="pagination.total" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handleCurrentChange" />
      </el-form-item>
    </el-form>

    <!-- 审核通过 - 商户回寄地址选择弹框（分支A：已完成订单审核需选地址） -->
    <el-dialog v-model="approveAddressDialogVisible" title="退款审核" width="50%" :close-on-click-modal="false">
      <el-form label-width="100px">
        <el-form-item label-width="0">
          <el-text type="info">确认审核通过么？确认前请先选择用户退货地址：</el-text>
        </el-form-item>

        <el-form-item label="退货地址">
          <el-radio-group v-model="addressType">
            <el-radio :label="1">选择已有地址</el-radio>
          </el-radio-group>
          <el-link
            v-if="addressType === 1"
            type="success"
            :href="shopAddressUrl"
            target="_blank"
            style="margin-left: 10px"
          >地址库管理</el-link>
        </el-form-item>

        <el-form-item v-if="addressType === 1">
          <el-select
            v-model="selectedShopAddressID"
            placeholder="请选择"
            filterable
            style="width: 100%"
          >
            <el-option
              v-for="addr in shopAddressList"
              :key="addr.id"
              :label="addr.label"
              :value="addr.id"
            />
          </el-select>
        </el-form-item>

        <el-form-item label=" ">
          <el-radio-group v-model="addressType">
            <el-radio :label="2">使用新地址</el-radio>
          </el-radio-group>
        </el-form-item>

        <template v-if="addressType === 2">
          <el-form-item label="联系人" required>
            <el-input v-model="newAddress.contact" placeholder="请输入联系人" maxlength="15" style="width: 400px" />
          </el-form-item>

          <el-form-item label="联系方式" required>
            <el-select v-model="newAddress.contactType" placeholder="请选择" style="width: 100px">
              <el-option label="手机" :value="1" />
              <el-option label="座机" :value="2" />
            </el-select>
            <el-input v-model="newAddress.contactNumber" placeholder="区号、座机号、分机号之前请用&quot;-&quot;隔开" maxlength="20" style="width: 290px; margin-left: 10px" />
          </el-form-item>

          <el-form-item label="地址" required>
            <el-select v-model="newAddress.provinceID" placeholder="请选择" filterable style="width: 120px" @change="handleProvinceChange">
              <el-option v-for="p in provinceList" :key="p.ID" :label="p.Name" :value="p.ID" />
            </el-select>
            <el-select v-if="newAddress.provinceID" v-model="newAddress.cityID" placeholder="请选择" filterable style="width: 120px; margin-left: 10px" @change="handleCityChange">
              <el-option v-for="c in cityList" :key="c.ID" :label="c.Name" :value="c.ID" />
            </el-select>
            <el-select v-if="newAddress.cityID" v-model="newAddress.districtID" placeholder="请选择" filterable style="width: 120px; margin-left: 10px" @change="handleDistrictChange">
              <el-option v-for="d in districtList" :key="d.ID" :label="d.Name" :value="d.ID" />
            </el-select>
            <el-select v-if="newAddress.districtID" v-model="newAddress.townID" placeholder="请选择" filterable style="width: 120px; margin-left: 10px">
              <el-option v-for="t in townList" :key="t.ID" :label="t.Name" :value="t.ID" />
            </el-select>
          </el-form-item>

          <el-form-item label="详细地址" required>
            <el-input v-model="newAddress.address" placeholder="请输入详细地址" maxlength="50" style="width: 400px" />
          </el-form-item>
        </template>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="confirmApproveWithAddress">确定</el-button>
        <el-button @click="approveAddressDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>

    <!-- 驳回对话框 -->
    <el-dialog v-model="rejectDialogVisible" title="退款申请驳回" width="500px">
      <el-form ref="rejectFormRef" :model="rejectForm" :rules="rejectRules" label-width="100px">
        <el-form-item label="驳回原因" prop="reason">
          <el-input v-model="rejectForm.reason" type="textarea" :rows="3" placeholder="请输入退款申请驳回原因" maxlength="30"
            show-word-limit />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="confirmReject">确定</el-button>
        <el-button @click="rejectDialogVisible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 处理手动退款单对话框 -->
    <el-dialog v-model="remarkDialogVisible" title="处理手动退款单" width="500px">
      <el-form ref="remarkFormRef" :model="remarkForm" :rules="remarkRules" label-width="100px">
        <el-form-item label="处理方式" prop="dealMethod">
          <el-input v-model="remarkForm.dealMethod" type="textarea" :rows="3"
            placeholder="请输入该笔退款单线下处理方式：退款渠道（微信、支付宝、银行等）、买家账号、退款账号等信息，以便于后期对账。限100个字" maxlength="100" show-word-limit />
        </el-form-item>
        <el-form-item label="处理时间" prop="dealTime">
          <el-date-picker v-model="remarkForm.dealTime" type="datetime" placeholder="退款时间"
            value-format="YYYY-MM-DD HH:mm:ss" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="confirmRemark">线下退款完成</el-button>
        <el-button @click="remarkDialogVisible = false">取消</el-button>
      </template>
    </el-dialog>

    <!-- 自提核销日志记录对话框 -->
    <el-dialog v-model="pickUpLogsDialogVisible" title="日志记录" width="700px">
      <el-table :data="currentPickUpLogs" border stripe>
        <el-table-column prop="remark" label="说明" min-width="200" show-overflow-tooltip />
        <el-table-column prop="operatorID" label="操作人编号" width="120" />
        <el-table-column prop="operatorName" label="操作人" width="120" />
        <el-table-column prop="operationTime" label="操作时间" width="180" />
      </el-table>
      <template #footer>
        <el-button @click="pickUpLogsDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>

    <!-- 查看退款标记对话框 -->
    <el-dialog v-model="viewRemarkDialogVisible" title="查看退款标记" width="500px">
      <el-form label-width="100px">
        <el-form-item label="处理方式">
          <div>{{ currentRemark.dealMethod }}</div>
        </el-form-item>
        <el-form-item label="处理时间">
          <div>{{ currentRemark.dealTime }}</div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="viewRemarkDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search, RefreshLeft, Download, View, Refresh } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import * as api from '../api'
import { RegionGetProvincesAPI } from '@/api/general'
import checkPermission from '@/utils/permission'
import { getPayTypeOptions } from '@/utils/payType'
import type { ReturnOrderItem } from '../etypes'

defineOptions({
  name: 'ReturnOrderIndex',
})

const router = useRouter()
const route = useRoute()

const searchFormRef = ref()
const tableRef = ref()
const loading = ref(false)
const tableData = ref<ReturnOrderItem[]>([])
const selectedRows = ref<ReturnOrderItem[]>([])
const isSelectAll = ref(false)
const shopLoading = ref(false)
const mallLoading = ref(false)

const mallList = ref<Array<{ mallID: number; mallName: string }>>([])
const shopList = ref<Array<{ shopID: number; shopName: string }>>([])
const payTypeList = ref<Array<{ value: number; label: string }>>([])

const applyDateRange = ref<[string, string] | null>(null)
const returnDateRange = ref<[string, string] | null>(null)

const searchForm = reactive({
  orderNo: '',
  shopID: store.getters.shopId || (route.query.ispcl === '1'? 7777777 :0),
  mallID: store.getters.mallId,
  groupID: store.getters.groupId,
  isPCL: route.query.ispcl === '1',
  mallIDs: 0,
  shopIDs: 0,
  orderLevel: 0,
  returnOrderStatus: 0,
  startTime: '',
  endTime: '',
  returnedTimeStart: '',
  returnedTimeEnd: '',
  searchWords: '',
  ownPayType: 0,
})

const isPCL = computed(() => route.query.ispcl === '1')
const isGroup = computed(() => (store.getters.groupId || 0) > 0)

const pagination = reactive({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
})

const returnOrderStatusOptions = [
  { label: '全部', value: 0 },
  { label: '申请退款中', value: 1 },
  { label: '退款驳回', value: 2 },
  { label: '打款中', value: 3 },
  { label: '退款完成', value: 4 },
  { label: '退款失败', value: 5 },
  { label: '审核通过', value: 6 },
  { label: '退货中', value: 7 },
  { label: '取消退款', value: 8 },
]

const canExport = computed(() => {
  if (isGroup.value) {
    return checkPermission('GroupOrder')
  }
  return isPCL.value ? checkPermission('PCL_OperateTool') : checkPermission('OrderExport')
})

const canBatchDeliver = computed(() => {
  if (isGroup.value) {
    return checkPermission('GroupOrder')
  }
  return !isPCL.value ? checkPermission('ReturnOrderDelivered') : checkPermission('PCL_OperateTool')
})

const fetchData = async () => {
  loading.value = true
  try {
    const params: any = {
      MallID: searchForm.mallID,
      ShopID: searchForm.shopID,
      GroupID: searchForm.groupID,
      IsPCL: searchForm.isPCL ? 1 : 0,
      MallIDs: searchForm.mallIDs,
      ShopIDs: searchForm.shopIDs,
      OrderLevel: searchForm.orderLevel,
      ReturnOrderStatus: searchForm.returnOrderStatus,
      OrderNo: searchForm.orderNo,
      // 后端字段名为 Keyword（对应搜索关键字）
      Keyword: searchForm.searchWords,
      OwnPayType: searchForm.ownPayType,
      StartTime: (applyDateRange.value && applyDateRange.value[0]) || '',
      EndTime: (applyDateRange.value && applyDateRange.value[1]) || '',
      ReturnedTimeStart: (returnDateRange.value && returnDateRange.value[0]) || '',
      ReturnedTimeEnd: (returnDateRange.value && returnDateRange.value[1]) || '',
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
    }

    const res: any = await api.ReturnOrderIndexAPI(params)
    if (res.Code === 1) {
      const rawData = res.Data?.ReturnOrderRoot || []
      tableData.value = processReturnOrderData(rawData)
      pagination.total = res.Data?.ReturnOrderCount || 0
    } else {
      ElMessage.error(res.Message || '获取退单列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取退单列表失败')
  } finally {
    loading.value = false
  }
}

const processReturnOrderData = (rawData: any[]) => {
  const result: any[] = []

  rawData.forEach((returnOrder: any) => {
    const returnOrderData = returnOrder.ReturnOrder || {}
    const orderData = returnOrder.Order || {}
    const orderDetails = returnOrder.OrderDetails || []
    const orderDetailInfo = returnOrder.OrderDetailInfo || {}
    const orderDetailPickUp = returnOrder.OrderDetailPickUp || {}
    const autoRefund = returnOrder.AutoRefund || false
    // deliveryLogs：核销日志，��应 cshtml DeliveryLogs
    const deliveryLogs = returnOrder.DeliveryLogs || returnOrder.deliveryLogs || []
    // OrderDetailChannel: { [detailId]: channelName } 按订单明细ID索引渠道名称
    const orderDetailChannel = returnOrder.OrderDetailChannel || {}

    // 从 OrderDetails 数组中获取商品明细
    const detailsList = orderDetails.length > 0 ? orderDetails : []
    const count = detailsList.length > 0 ? detailsList.length : 1

    if (count > 0 && detailsList[0]) {
      detailsList.forEach((detail: any, index: number) => {
        const detailId = detail.ID || detail.id
        // 渠道名称按明细ID从 OrderDetailChannel 取，为空时默认"自建"
        const channelName = (detailId && orderDetailChannel[detailId]) ? orderDetailChannel[detailId] : '自建'
        const row = {
          id: returnOrderData.ID || returnOrderData.id,
          orderID: returnOrderData.OrderID || returnOrderData.orderID,
          orderNo: returnOrderData.OrderNo || returnOrderData.orderNo || '',
          refundNo: returnOrderData.RefundNo || returnOrderData.refundNo || '',
          deliverType: orderData.DeliverType || orderData.deliverType,
          payType: orderData.PayType || orderData.payType,
          payTypeDesc:orderData.PayTypeDesc || orderData.payTypeDesc,
          orderPayStatus: orderData.OrderPayStatus || orderData.orderPayStatus,
          memberPay: orderData.MemberPay || orderData.memberPay,
          returnAmount: returnOrderData.ReturnAmount || returnOrderData.returnAmount,
          returnBonus: returnOrderData.ReturnBonus || returnOrderData.returnBonus,
          returnReason: returnOrderData.ReturnReason || returnOrderData.returnReason,
          returnNote: returnOrderData.ReturnNote || returnOrderData.returnNote,
          applyReturnTime: returnOrderData.ApplyReturnTime || returnOrderData.applyReturnTime,
          checkReturnTime: returnOrderData.CheckReturnTime || returnOrderData.checkReturnTime,
          returnedTime: returnOrderData.ReturnedTime || returnOrderData.returnedTime,
          productName: detail.ProductName || detail.productName || '',
          propertyValueNames: detail.PropertyValueNames || detail.propertyValueNames || '',
          mallID: returnOrderData.MallID || returnOrderData.mallID,
          shopID: returnOrderData.ShopID || returnOrderData.shopID,
          mallName: returnOrderData.MallName || returnOrderData.mallName || '',
          shopName: returnOrderData.ShopName || returnOrderData.shopName || '',
          channelName,
          salePrice: detail.SalePrice || detail.salePrice || '',
          points: detail.Points || detail.points || 0,
          quantity: returnOrderData.OrderDetailID > 0 ? (detail.BackQuantity || detail.backQuantity) : (detail.Quantity || detail.quantity),
          uid: orderData.UID || orderData.uid,
          userName: orderData.UserName || orderData.userName || '',
          mobile: orderData.Mobile || orderData.mobile,
          returnOrderStatus: returnOrderData.ReturnOrderStatus || returnOrderData.returnOrderStatus,
          returnAddressDetail: returnOrder.ReturnAddressDetail || returnOrder.returnAddressDetail || '',
          rejectReason: returnOrderData.RejectReason || returnOrderData.rejectReason || '',
          returnFailReason: returnOrderData.ReturnFailReason || returnOrderData.returnFailReason || '',
          receiver: orderData.Receiver || orderData.receiver || '',
          receiverPhone: orderData.ReceiverPhone || orderData.receiverPhone || '',
          pickUpCount: (() => {
            const records = orderDetailPickUp.PickUpRecords
            if (records && records.length > 0) {
              const sorted = [...records].sort((a: any, b: any) => {
                const ta = new Date(a.CreateTime || a.createTime).getTime()
                const tb = new Date(b.CreateTime || b.createTime).getTime()
                return tb - ta
              })
              return sorted[0].Quantity ?? sorted[0].quantity ?? 0
            }
            return 0
          })(),
          pickUpQuantity: orderDetailInfo.Quantity || orderDetailInfo.quantity || 0,
          productSource3TP: orderData.ProductSource3TP || orderData.productSource3TP || 0,
          autoRefund: autoRefund,
          orderDetailID: returnOrderData.OrderDetailID || returnOrderData.orderDetailID,
          isFirstRow: index === 0,
          returnOrderId: returnOrderData.ID || returnOrderData.id,
          rowspan: index === 0 ? count : 0,
          // 参考cshtml hideBtn: groupID>0 && returnOrder.GroupID>0 && sourceMallID>0
          hideBtn: (isGroup.value && (returnOrderData.GroupID || returnOrderData.groupID) > 0 && (returnOrderData.SourceMallID || returnOrderData.sourceMallID) > 0),
          isOffline: returnOrderData.IsOffline || returnOrderData.isOffline || false,
          sourceMallID: returnOrderData.SourceMallID || returnOrderData.sourceMallID || 0,
          orderStatus: orderData.OrderStatus || orderData.orderStatus || 0,
          groupID: returnOrderData.GroupID || returnOrderData.groupID || 0,
          sourceShopID: returnOrderData.SourceShopID || returnOrderData.sourceShopID || 0,
          // promotionItems 用于判断 showSpecTips（是否有 Promotion 类型优惠券）
          promotionItems: returnOrder.PromotionItems || returnOrder.promotionItems || [],
          deliveryLogs,
        }
        result.push(row)
      })
    } else {
      const row = {
        id: returnOrderData.ID || returnOrderData.id,
        orderID: returnOrderData.OrderID || returnOrderData.orderID,
        orderNo: returnOrderData.OrderNo || returnOrderData.orderNo || '',
        refundNo: returnOrderData.RefundNo || returnOrderData.refundNo || '',
        deliverType: orderData.DeliverType || orderData.deliverType,
        payType: orderData.PayType || orderData.payType,
        payTypeDesc:orderData.PayTypeDesc || orderData.payTypeDesc,
        orderPayStatus: orderData.OrderPayStatus || orderData.orderPayStatus,
        memberPay: orderData.MemberPay || orderData.memberPay,
        returnAmount: returnOrderData.ReturnAmount || returnOrderData.returnAmount,
        returnBonus: returnOrderData.ReturnBonus || returnOrderData.returnBonus,
        returnReason: returnOrderData.ReturnReason || returnOrderData.returnReason,
        returnNote: returnOrderData.ReturnNote || returnOrderData.returnNote,
        applyReturnTime: returnOrderData.ApplyReturnTime || returnOrderData.applyReturnTime,
        checkReturnTime: returnOrderData.CheckReturnTime || returnOrderData.checkReturnTime,
        returnedTime: returnOrderData.ReturnedTime || returnOrderData.returnedTime,
        productName: orderDetailInfo.ProductName || orderDetailInfo.productName || '',
        propertyValueNames: '',
        mallID: returnOrderData.MallID || returnOrderData.mallID,
        shopID: returnOrderData.ShopID || returnOrderData.shopID,
        mallName: returnOrderData.MallName || returnOrderData.mallName || '',
        shopName: returnOrderData.ShopName || returnOrderData.shopName || '',
        channelName: '自建',
        salePrice: orderDetailInfo.SalePrice || orderDetailInfo.salePrice || '',
        points: orderDetailInfo.Points || orderDetailInfo.points || 0,
        quantity: returnOrderData.OrderDetailID > 0 ? (orderDetailInfo.BackQuantity || orderDetailInfo.backQuantity) : (orderDetailInfo.Quantity || orderDetailInfo.quantity),
        uid: orderData.UID || orderData.uid,
        userName: orderData.UserName || orderData.userName || '',
        mobile: orderData.Mobile || orderData.mobile,
        returnOrderStatus: returnOrderData.ReturnOrderStatus || returnOrderData.returnOrderStatus,
        returnAddressDetail: returnOrder.ReturnAddressDetail || returnOrder.returnAddressDetail || '',
        rejectReason: returnOrderData.RejectReason || returnOrderData.rejectReason || '',
        returnFailReason: returnOrderData.ReturnFailReason || returnOrderData.returnFailReason || '',
        receiver: orderData.Receiver || orderData.receiver || '',
        receiverPhone: orderData.ReceiverPhone || orderData.receiverPhone || '',
        pickUpCount: (() => {
          const records = orderDetailPickUp.PickUpRecords
          if (records && records.length > 0) {
            const sorted = [...records].sort((a: any, b: any) => {
              const ta = new Date(a.CreateTime || a.createTime).getTime()
              const tb = new Date(b.CreateTime || b.createTime).getTime()
              return tb - ta
            })
            return sorted[0].Quantity ?? sorted[0].quantity ?? 0
          }
          return 0
        })(),
        pickUpQuantity: orderDetailInfo.Quantity || orderDetailInfo.quantity || 0,
        productSource3TP: orderData.ProductSource3TP || orderData.productSource3TP || 0,
        autoRefund: autoRefund,
        orderDetailID: returnOrderData.OrderDetailID || returnOrderData.orderDetailID,
        isFirstRow: true,
        returnOrderId: returnOrderData.ID || returnOrderData.id,
        rowspan: 1,
        hideBtn: (isGroup.value && (returnOrderData.GroupID || returnOrderData.groupID) > 0 && (returnOrderData.SourceMallID || returnOrderData.sourceMallID) > 0),
        isOffline: returnOrderData.IsOffline || returnOrderData.isOffline || false,
        sourceMallID: returnOrderData.SourceMallID || returnOrderData.sourceMallID || 0,
        orderStatus: orderData.OrderStatus || orderData.orderStatus || 0,
        groupID: returnOrderData.GroupID || returnOrderData.groupID || 0,
        sourceShopID: returnOrderData.SourceShopID || returnOrderData.sourceShopID || 0,
        promotionItems: returnOrder.PromotionItems || returnOrder.promotionItems || [],
        deliveryLogs,
      }
      result.push(row)
    }
  })

  return result
}

const arraySpanMethod = ({ row, column, rowIndex, columnIndex }: any) => {
  // 基础需要合并的列（不包含选择列）
  // 订单编号, 收货方式, 支付方式, 退款金额, 退款原因, 退款说明, 申请时间, 审核时间, 完成时间, 下单人信息, 退款状态, 商家回寄地址, 驳回原因, 收货人信息, 自提商品核销, 操作
  let columnsNeedSpan = [0, 1, 2, 3, 4, 5, 6, 7, 8, 13, 14, 15, 16, 17, 18, 19]

  // 如果是 PCL，需要调整索引（因为商场名称、商铺名称、渠道名称列在中间）
  if (isPCL.value) {
    columnsNeedSpan = [0, 1, 2, 3, 4, 5, 6, 7, 8, 16, 17, 18, 19, 20, 21, 22]
  }

  // 如果有选择列，需要将所有索引 +1
  if (canBatchDeliver.value) {
    columnsNeedSpan = columnsNeedSpan.map(idx => idx + 1)
  }

  if (row.rowspan === 0) {
    if (columnsNeedSpan.includes(columnIndex)) {
      return {
        rowspan: 0,
        colspan: 0,
      }
    }
  } else if (row.rowspan > 1) {
    if (columnsNeedSpan.includes(columnIndex)) {
      return {
        rowspan: row.rowspan,
        colspan: 1,
      }
    }
  }

  return {
    rowspan: 1,
    colspan: 1,
  }
}

const handleMallChange = async (mallID: number) => {
  searchForm.shopIDs = 0
  shopList.value = []

  if (mallID > 0) {
    shopLoading.value = true
    try {
      const res: any = await api.MallShopGetShopsAPI({ MallId: mallID })
      if (res.Code === 1) {
        shopList.value = res.Data || []
      } else {
        shopList.value = []
        ElMessage.error(res.Message || '获取商铺列表失败')
      }
    } catch (error: any) {
      shopList.value = []
      ElMessage.error(error?.message || '获取商铺列表失败')
    } finally {
      shopLoading.value = false
    }
  }
}

const handleSearch = () => {
  pagination.pageIndex = 1
  fetchData()
}

const handleReset = () => {
  searchFormRef.value?.resetFields()
  applyDateRange.value = undefined
  returnDateRange.value = undefined
  searchForm.mallIDs = 0
  searchForm.shopIDs = 0
  searchForm.orderLevel = 0
  searchForm.returnOrderStatus = 0
  searchForm.ownPayType = 0
  handleSearch()
}

const handleRefresh = () => {
  fetchData()
}

const handleExport = async () => {
  const params = {
    MallID: searchForm.mallID,
    ShopID: searchForm.shopID,
    GroupID: searchForm.groupID,
    IsPCL: searchForm.isPCL ? 1 : 0,
    MallIDs: searchForm.mallIDs,
    ShopIDs: searchForm.shopIDs,
    OrderLevel: searchForm.orderLevel,
    ReturnOrderStatus: searchForm.returnOrderStatus,
    OrderNo: searchForm.orderNo,
    Keyword: searchForm.searchWords,
    OwnPayType: searchForm.ownPayType,
    StartTime: applyDateRange.value?.[0] || '',
    EndTime: applyDateRange.value?.[1] || '',
    ReturnedTimeStart: returnDateRange.value?.[0] || '',
    ReturnedTimeEnd: returnDateRange.value?.[1] || '',
    PageIndex: 1,
    PageSize: 1,
  }
  let exportApiFn = api.ReturnOrderExportAPI as Function
  if (isGroup.value) {
    exportApiFn = api.PCLReturnOrderGroupExportAPI
  } else if (isPCL.value) {
    exportApiFn = api.ReturnOrderPCLExportAPI
  }
  const res: any = await exportApiFn(params)
  handlerExportCommon(res)
}

const handleSizeChange = (size: number) => {
  pagination.pageSize = size
  fetchData()
}

const handleCurrentChange = (page: number) => {
  pagination.pageIndex = page
  fetchData()
}

const getReturnOrderStatusText = (status: number): string => {
  const option = returnOrderStatusOptions.find(opt => opt.value === status)
  return option?.label || ''
}

// 对应后端 OrderHelper.GetPayDesc(OrderPayStatus, PayType, memberPay)
// OrderPayStatus.Unpay=1 时不展示支付方式
// 接口返回的 PayType 字段实际为 OwnPayType 枚举值（与 Order/Index 页面保持一致）
// OwnPayType: AliPay=1, WeChatPay=2, UnionPayAllWay=3, PaPay=4, MemberPoint=5,
//             MoneyAndPoint=6, WxPayNew=7, XinHeValueCard=8, TiktokPay=9, Injoyminwallet=10
const getPayDesc = (row: any): string => {
  // 未支付不展示支付方式（OrderPayStatus.Unpay=1）
  if (Number(row.orderPayStatus) === 1) {
    return ''
  }
  const payTypeMap: Record<number, string> = {
    1: '支付宝',
    2: '微信',
    3: '银联全渠道',
    4: '平安付',
    5: '会员积分',
    6: '钱+积分混合',
    7: '微信电商收付通',
    8: '星河提货卡',
    9: '抖音支付',
    10: '卓悦汇小程序钱包支付',
  }
  const payDesc = payTypeMap[Number(row.payType)] || (row.payType ? `支付方式${row.payType}` : '')
  if (!payDesc) return ''
  if (row.memberPay) {
    return `${payDesc}+会员积分`
  }
  return payDesc
}

// 对应后端 DeliverType 枚举 GetDescription()
// StorePickup=1(自提), Logistics=2(物流), Coupon=4(卡券), Virtual=5(虚拟商品), DineIn=10(堂食), JustInTime=11(及时送)
const getDeliverTypeText = (deliverType: number): string => {
  const deliverTypeMap: any = {
    1: '自提',
    2: '物流',
    4: '卡券',
    5: '虚拟商品',
    10: '堂食',
    11: '及时送',
  }
  return deliverTypeMap[deliverType] || `配送方式${deliverType}`
}

const getPriceDesc = (price: number, points: number = 0): string => {
  let result = ''
  if (price && price > 0) {
    result = `¥${price.toFixed(2)}`
  }
  if (points && points > 0) {
    result += (result ? '+' : '') + `${points}积分`
  }
  return result || '--'
}

const canApprove = (row: any) => {
  if (row.hideBtn) return false
  if (row.productSource3TP === 7) return false // JDJingXuan
  if (row.autoRefund) return false
  if (row.returnOrderStatus !== 1) return false // Request=1
  if (isGroup.value) return checkPermission('GroupOrder')
  if (isPCL.value) return checkPermission('PCL_OperateTool')
  return checkPermission('ReturnOrderProcess')
}

const canReject = (row: any) => {
  if (row.hideBtn) return false
  if (row.productSource3TP === 7) return false // JDJingXuan
  if (row.autoRefund) return false
  if (row.returnOrderStatus !== 1) return false // Request=1
  if (isGroup.value) return checkPermission('GroupOrder')
  if (isPCL.value) return checkPermission('PCL_OperateTool')
  return checkPermission('ReturnOrderProcess')
}

const canDeliver = (row: any) => {
  if (row.hideBtn) return false
  if (row.productSource3TP === 7) return false // JDJingXuan
  if (row.autoRefund) return false
  // 状态6=审核通过(Approved)，状态7=退货中(Delivering)
  // 打款中(3)/退款完成(4)/退款失败(5)/其他 均不显示确认退款按钮
  const status = Number(row.returnOrderStatus)
  if (status !== 6 && status !== 7) return false
  if (isGroup.value) return checkPermission('GroupOrder')
  if (isPCL.value) return checkPermission('PCL_OperateTool')
  return checkPermission('ReturnOrderDelivered')
}

// 重置审核：来源为 JDCPT(3) 或 JDWorldwide(8)，且状态为 Approved(6)/Delivering(7)
const canApproveReset = (row: any) => {
  if (row.hideBtn) return false
  if (row.productSource3TP === 7) return false // JDJingXuan
  if (row.autoRefund) return false
  const status = Number(row.returnOrderStatus)
  if (status !== 6 && status !== 7) return false
  // 仅 JDCPT=3 或 JDWorldwide=8 来源时才有重置审核
  if (row.productSource3TP !== 3 && row.productSource3TP !== 8) return false
  if (isGroup.value) return checkPermission('GroupOrder')
  if (isPCL.value) return checkPermission('PCL_OperateTool')
  return checkPermission('ReturnOrderDelivered')
}

// 退款失败时，退款状态列中的重试/标记显示条件（需 MallID 匹配）
const canRetryOrMark = (row: any) => {
  const currentMallId = store.getters.mallId
  const groupId = store.getters.groupId || 0
  // 参考cshtml：(sourceMallID==0 && groupID>0) || mallID==MallID || sourceMallID==MallID
  if (groupId > 0 && (row.sourceMallID === 0 || !row.sourceMallID)) return true
  if (row.mallID === currentMallId) return true
  if (row.sourceMallID && row.sourceMallID === currentMallId) return true
  return false
}

const handleView = (row: any) => {
  router.push({
    name:'Order-OrderDetail',
    query: {
      orderID: row.orderID,
      mallID: row.mallID,
      shopId:row.ShopID === 7777777 ?0:row.ShopID || store.getters.shopId,
      ispcl:isPCL.value ? 1:''
    },
  })
}

const rejectDialogVisible = ref(false)
const rejectFormRef = ref()
const rejectForm = reactive({
  returnid: 0,
  mallId: 0,
  reason: '',
})
const rejectRules = {
  reason: [{ required: true, message: '请输入驳回原因', trigger: 'blur' }],
}

const remarkDialogVisible = ref(false)
const remarkFormRef = ref()
const remarkForm = reactive({
  returnOrderId: 0,
  dealMethod: '',
  dealTime: '',
})
const remarkRules = {
  dealMethod: [{ required: true, message: '请输入处理方式', trigger: 'blur' }],
  dealTime: [{ required: true, message: '请选择处理时间', trigger: 'change' }],
}

const viewRemarkDialogVisible = ref(false)
const currentRemark = reactive({
  dealMethod: '',
  dealTime: '',
})

// 自提核销日志对话框
const pickUpLogsDialogVisible = ref(false)
const currentPickUpLogs = ref<Array<{
  remark: string
  operatorID: number | string
  operatorName: string
  operationTime: string
}>>([])

const handleViewPickUpLogs = (row: any) => {
  const logs: any[] = row.deliveryLogs || []
  if (logs.length === 0) {
    currentPickUpLogs.value = []
  } else {
    currentPickUpLogs.value = logs.map((item: any) => ({
      remark: item.Remark || item.remark || '',
      operatorID: item.OperatorID ?? item.operatorID ?? '',
      operatorName: item.OperatorName || item.operatorName || '',
      operationTime: item.OperationTime || item.operationTime || '',
    }))
  }
  pickUpLogsDialogVisible.value = true
}

// 地址选择弹框（审核通过分支A）
const approveAddressDialogVisible = ref(false)
const currentApproveRow = ref<any>(null)
const shopAddressList = ref<Array<{ id: number; label: string }>>([])
const selectedShopAddressID = ref(null)
const addressType = ref(1)
const shopAddressUrl = ref('')

const newAddress = reactive({
  contact: '',
  contactType: 1,
  contactNumber: '',
  provinceID: 0,
  cityID: 0,
  districtID: 0,
  townID: 0,
  address: '',
})

const provinceList = ref<Array<{ ID: number; Name: string }>>([])
const cityList = ref<Array<{ ID: number; Name: string }>>([])
const districtList = ref<Array<{ ID: number; Name: string }>>([])
const townList = ref<Array<{ ID: number; Name: string }>>([])

const loadProvinces = async () => {
  try {
    const res: any = await RegionGetProvincesAPI({ depth: 1, parentID: '-1' })
    if (res?.Code === 1) {
      provinceList.value = res.Data?.Shens || []
    }
  } catch { /* ignore */ }
}

const handleProvinceChange = async () => {
  newAddress.cityID = 0
  newAddress.districtID = 0
  newAddress.townID = 0
  cityList.value = []
  districtList.value = []
  townList.value = []
  if (newAddress.provinceID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: newAddress.provinceID })
      if (res?.Code === 1) {
        cityList.value = res.Data?.Shens || []
      }
    } catch { /* ignore */ }
  }
}

const handleCityChange = async () => {
  newAddress.districtID = 0
  newAddress.townID = 0
  districtList.value = []
  townList.value = []
  if (newAddress.cityID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 3, parentID: newAddress.cityID })
      if (res?.Code === 1) {
        districtList.value = res.Data?.Qus || []
      }
    } catch { /* ignore */ }
  }
}

const handleDistrictChange = async () => {
  newAddress.townID = 0
  townList.value = []
  if (newAddress.districtID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 4, parentID: newAddress.districtID })
      if (res?.Code === 1) {
        townList.value = res.Data?.Towns || []
      }
    } catch { /* ignore */ }
  }
}

const resetNewAddress = () => {
  addressType.value = 1
  newAddress.contact = ''
  newAddress.contactType = 1
  newAddress.contactNumber = ''
  newAddress.provinceID = 0
  newAddress.cityID = 0
  newAddress.districtID = 0
  newAddress.townID = 0
  newAddress.address = ''
  cityList.value = []
  districtList.value = []
  townList.value = []
}

// 审核通过入口：分两个分支（与 cshtml ReturnOrders.cshtml 操作列逻辑完全对应）
const handleApprove = async (row: any) => {
  // 分支A：OrderStatus==Accomplished(8) 且 productSource3TP != JDCPT(3)/JDWorldwide(8)/JDVOP(6) 且 DeliverType != Coupon(4)
  // → 弹出商户回寄地址选择弹框（对应 ReturnUtil.approveCheck + approveReturnModal）
  const isApproveCheckBranch =
    Number(row.orderStatus) === 8
    && row.productSource3TP !== 3
    && row.productSource3TP !== 8
    && row.productSource3TP !== 6
    && row.deliverType !== 4

  if (isApproveCheckBranch) {
    currentApproveRow.value = row
    selectedShopAddressID.value = null
    shopAddressList.value = []
    resetNewAddress()
    // 设置地址库管理链接
    const shopId = row.sourceShopID || row.shopID || store.getters.shopId
    shopAddressUrl.value = `${config.local}/a/shopping/ShopAddress/Index?shopID=${shopId}&mallID=${store.getters.mallId}`
    // isPclOrder==1 时不加载地址库（公共商品库订单不支持地址库管理）
    const isPclOrder = row.shopID > 0 && (row.sourceMallID > 0 || row.sourceShopID > 0)
    if (!isPclOrder) {
      const mallId = row.sourceMallID || row.mallID
      try {
        const res: any = await api.ReturnOrderGetShopAddressListAPI({
          mallID: mallId,
          shopID: shopId,
          groupId: store.getters.groupId || 0,
        })
        if (res?.Code === 1 && res?.Data?.ShopAddressList) {
          shopAddressList.value = res.Data.ShopAddressList.map((a: any) => ({
            id: a.ID,
            label: `【${a.Contact} 收】${a.Province || ''}${a.City || ''}${a.District || ''}${a.Town || ''}${a.Address || ''}  ${a.Mobile || a.Phone || ''}`,
          }))
        } else if (res?.shopAddressList) {
          shopAddressList.value = res.shopAddressList.map((a: any) => ({
            id: a.ID,
            label: `【${a.Contact} 收】${a.Province || ''}${a.City || ''}${a.District || ''}${a.Town || ''}${a.Address || ''}  ${a.Mobile || a.Phone || ''}`,
          }))
        }
      } catch { /* 加载失败也可弹框 */ }
    }
    // 加载省份数据
    await loadProvinces()
    approveAddressDialogVisible.value = true
    return
  }

  // 分支B：直��弹确认框（对应 Order.approve 逻辑）
  // showSpecTips：promotionItems 中是否有 Promotion(PromotionCatetory.Promotion=200) 类型优惠
  const showSpecTips = Array.isArray(row.promotionItems)
    && row.promotionItems.some((item: any) => {
      const t = Number(item.PromotionType ?? item.promotionType ?? item.type ?? 0)
      return t === 200 || t === 2 || t === 3
    })
  let msg = '确认要审核通过吗？'
  if (showSpecTips) {
    msg += '\n友情提示：退款后会同步撤销核销优惠券，券撤销核销后依然会触发发券业务（如团购）的过期自动退，请知悉'
  }
  try {
    await ElMessageBox.confirm(msg, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
      dangerouslyUseHTMLString: false,
    })
  } catch {
    return
  }
  await approveAjax(row, false, 0)
}

// 地址选择弹框确认（分支A）
const confirmApproveWithAddress = async () => {
  if (addressType.value === 1) {
    if (!selectedShopAddressID.value || selectedShopAddressID.value <= 0) {
      ElMessage.warning('请选择已有地址')
      return
    }
  } else {
    // 验证新地址必填项
    if (!newAddress.contact) {
      ElMessage.warning('请输入联系人')
      return
    }
    if (!newAddress.contactNumber) {
      ElMessage.warning('请输入联系方式')
      return
    }
    if (!newAddress.provinceID || !newAddress.cityID || !newAddress.districtID) {
      ElMessage.warning('请选择完整的省市区信息')
      return
    }
    if (!newAddress.address) {
      ElMessage.warning('请输入详细地址')
      return
    }
  }
  try {
    await ElMessageBox.confirm('确认要审核通过吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
  } catch {
    return
  }
  approveAddressDialogVisible.value = false

  const extraParams: any = {}
  if (addressType.value === 2) {
    extraParams.contact = newAddress.contact
    extraParams.contactType = newAddress.contactType
    extraParams.contactNumber = newAddress.contactNumber
    extraParams.provinceID = newAddress.provinceID
    extraParams.cityID = newAddress.cityID
    extraParams.districtID = newAddress.districtID
    extraParams.townID = newAddress.townID
    extraParams.address = newAddress.address
  }

  await approveAjax(
    currentApproveRow.value,
    false,
    addressType.value === 1 ? selectedShopAddressID.value : null,
    extraParams,
  )
}

// 审核通过 Ajax（支持 isForce 二次确认、shopAddressID 回寄地址、extraParams 新地址信息）
const approveAjax = async (row: any, isForce: boolean, shopAddressID: number, extraParams: any = {}) => {
  const mallId = store.getters.mallId || row.mallID
  const groupId = store.getters.groupId || 0

  let approveApiFn = api.ReturnOrderApproveAPI as Function
  if (isGroup.value) {
    approveApiFn = api.ReturnOrderApproveForGroupAPI
  } else if (isPCL.value) {
    approveApiFn = api.ReturnOrderApproveForPCLAPI
  }

  try {
    const res: any = await approveApiFn({
      id: row.id,
      mallId,
      isForce,
      shopAddressID,
      mgroupId: groupId,
      ...extraParams,
    })

    if (res.AlertMessage) {
      try {
        await ElMessageBox.confirm(res.AlertMessage, '提示', {
          confirmButtonText: '退款审核通过',
          cancelButtonText: '关闭',
          type: 'warning',
        })
        await approveAjax(row, true, shopAddressID, extraParams)
      } catch {
        // 用户点关闭，不做处理
      }
    } else {
      ElMessage.success('审核成功')
      fetchData()
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '操作失败')
  }
}

// 重置审核（对应 Order.approveReset，仅 JDCPT/JDWorldwide 来源时显示）
const handleApproveReset = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认重置到未审核状态吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
  } catch {
    return
  }
  const mallId = store.getters.mallId || row.mallID
  let approveResetApiFn = api.ReturnOrderApproveResetAPI as Function
  if (isPCL.value) {
    approveResetApiFn = api.ReturnOrderApproveResetForPCLAPI
  }
  try {
    const res: any = await approveResetApiFn({ id: row.id, mallId })
    if (res.AlertMessage) {
      ElMessage.warning(res.AlertMessage)
    } else {
      ElMessage.success('重置审核成功')
      fetchData()
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '操作失败')
  }
}

const handleReject = (row: any) => {
  rejectForm.returnid = row.id
  // mallId 优先使用 store 页面级 mallId（参考 JS 使用 _mallID），为空时用 row.mallID
  rejectForm.mallId = store.getters.mallId || row.mallID
  rejectForm.reason = ''
  rejectDialogVisible.value = true
}

const confirmReject = async () => {
  try {
    await rejectFormRef.value?.validate()

    const groupId = store.getters.groupId || 0

    // 根据场景选择对应接口（参考 ReturnOrderController Reject/RejectPCL/RejectGroup）
    let rejectApiFn = api.ReturnOrderRejectAPI as Function
    if (isGroup.value) {
      rejectApiFn = api.ReturnOrderRejectForGroupAPI
    } else if (isPCL.value) {
      rejectApiFn = api.ReturnOrderRejectForPCLAPI
    }

    const res: any = await rejectApiFn({
      returnid: rejectForm.returnid,
      mallId: rejectForm.mallId,
      reason: rejectForm.reason,
      mgroupId: groupId,
    })

    if (res.Code === 1) {
      ElMessage.success(res.Message || '操作成功')
      rejectDialogVisible.value = false
      fetchData()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    if (error?.message) {
      ElMessage.error(error.message)
    }
  }
}

const handleDeliver = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认退款给买家吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
  } catch {
    return
  }

  // mallId 优先使用 store 页面级 mallId（参考 JS _mallID 逻辑），为空时用 row.mallID
  const mallId = store.getters.mallId || row.mallID
  const groupId = store.getters.groupId || 0

  // 根据场景选择对应接口（参考 ReturnOrderController Delivered/DeliveredPCL/DeliveredGroup）
  let deliveredApiFn = api.ReturnOrderDeliveredAPI as Function
  if (isGroup.value) {
    deliveredApiFn = api.ReturnOrderDeliveredForGroupAPI
  } else if (isPCL.value) {
    deliveredApiFn = api.ReturnOrderDeliveredForPCLAPI
  }

  try {
    const res: any = await deliveredApiFn({
      id: row.id,
      mallId,
      mgroupId: groupId,
    })

    if (res.AlertMessage) {
      ElMessage.warning(res.AlertMessage)
    } else {
      // 无 AlertMessage 即视为成功（与原 JS 逻辑一致）
      ElMessage.success('确认退款')
      fetchData()
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '操作失败')
  }
}

const handleSelectionChange = (rows: ReturnOrderItem[]) => {
  selectedRows.value = rows
  isSelectAll.value = rows.length > 0 && rows.length === tableData.value.length
}

const handleSelectAll = (val: boolean) => {
  if (val) {
    tableData.value.forEach((row) => {
      tableRef.value?.toggleRowSelection(row, true)
    })
  } else {
    tableRef.value?.clearSelection()
  }
}

const handleBatchDeliver = async () => {
  // 筛选出符合确认退款条件的行（去重，以 returnOrderId 为准）
  const validRows = selectedRows.value.filter((row: any) => canDeliver(row))
  const uniqueRows = Array.from(new Map(validRows.map((row: any) => [row.id, row])).values())

  if (uniqueRows.length === 0) {
    ElMessage.warning('请选择可确认退款的退单（状态为审核通过或退货中）')
    return
  }

  try {
    await ElMessageBox.confirm(`确认批量退款 ${uniqueRows.length} 笔订单吗？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
  } catch {
    return
  }

  const mallId = store.getters.mallId
  const groupId = store.getters.groupId || 0

  let deliveredApiFn = api.ReturnOrderDeliveredAPI as Function
  if (isGroup.value) {
    deliveredApiFn = api.ReturnOrderDeliveredForGroupAPI
  } else if (isPCL.value) {
    deliveredApiFn = api.ReturnOrderDeliveredForPCLAPI
  }

  let successCount = 0
  let failCount = 0
  const failMessages: string[] = []

  for (const row of uniqueRows) {
    try {
      const res: any = await deliveredApiFn({
        id: (row as any).id,
        mallId,
        mgroupId: groupId,
      })
      if (res.AlertMessage) {
        failCount++
        failMessages.push(`订单${(row as any).orderNo}: ${res.AlertMessage}`)
      } else {
        successCount++
      }
    } catch (error: any) {
      failCount++
      failMessages.push(`订单${(row as any).orderNo}: ${error?.message || '操作失败'}`)
    }
  }

  if (successCount > 0) {
    ElMessage.success(`成功退款 ${successCount} 笔`)
  }
  if (failCount > 0) {
    ElMessage.warning(`${failCount} 笔退款失败：${failMessages.join('；')}`)
  }

  tableRef.value?.clearSelection()
  isSelectAll.value = false
  fetchData()
}

const handleRetry = async (row: any) => {
  try {
    await ElMessageBox.confirm('确认重试么？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
  } catch {
    return
  }

  // JS 中 reDelivered 使用页面级 _mallID（store.getters.mallId），而非 row.mallID
  const mallId = store.getters.mallId
  const groupId = store.getters.groupId || 0

  // 根据场景选择对应接口（参考 ReturnOrderController ReDelivered/ReDeliveredPCL/ReDeliveredGroup）
  let reDeliveredApiFn = api.ReturnOrderReDeliveredAPI as Function
  if (isGroup.value) {
    reDeliveredApiFn = api.ReturnOrderReDeliveredForGroupAPI
  } else if (isPCL.value) {
    reDeliveredApiFn = api.ReturnOrderReDeliveredForPCLAPI
  }

  try {
    const res: any = await reDeliveredApiFn({
      id: row.id,
      mallId,
      mgroupId: groupId,
    })

    if (res.AlertMessage) {
      ElMessage.warning(res.AlertMessage)
    } else {
      // 无 AlertMessage 即视为成功（与原 JS 逻辑一致）
      ElMessage.success('确认退款')
      fetchData()
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '操作失败')
  }
}

const handleMark = (row: any) => {
  remarkForm.returnOrderId = row.id
  remarkForm.dealMethod = ''
  remarkForm.dealTime = ''
  remarkDialogVisible.value = true
}

const handleViewRemark = async (row: any) => {
  try {
    const groupId = store.getters.groupId || 0

    // 根据场景选择对应接口（参考 ReturnOrderController GetRefundRemark/GetRefundRemarkPCL/GetRefundRemarkGroup）
    let getRemarkApiFn = api.ReturnOrderGetOrderRemarkAPI as Function
    if (isGroup.value) {
      getRemarkApiFn = api.ReturnOrderGetOrderRemarkForGroupAPI
    } else if (isPCL.value) {
      getRemarkApiFn = api.ReturnOrderGetOrderRemarkForPCLAPI
    }

    const res: any = await getRemarkApiFn({
      returnOrderId: row.id,
      mgroupId: groupId,
    })
    if (res.Code === 1 && res.Data) {
      currentRemark.dealMethod = res.Data.DealMethod || res.Data.dealMethod || ''
      currentRemark.dealTime = res.Data.DealTime || res.Data.dealTime || ''
      viewRemarkDialogVisible.value = true
    } else {
      ElMessage.error(res.Message || '获取标记信息失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取标记信息失败')
  }
}

const confirmRemark = async () => {
  try {
    await remarkFormRef.value?.validate()

    // 使用页面级 mallId（参考 JS _mallID 逻辑）
    const mallId = store.getters.mallId
    const groupId = store.getters.groupId || 0

    // 根据场景选择对应接口（参考 ReturnOrderController RefundRemark/RefundRemarkPCL/RefundRemarkGroup）
    let remarkApiFn = api.ReturnOrderOrderRemarkAPI as Function
    if (isGroup.value) {
      remarkApiFn = api.ReturnOrderRefundRemarkForGroupAPI
    } else if (isPCL.value) {
      remarkApiFn = api.ReturnOrderRefundRemarkForPCLAPI
    }

    const res: any = await remarkApiFn({
      returnOrderId: remarkForm.returnOrderId,
      dealMethod: remarkForm.dealMethod,
      dealTime: remarkForm.dealTime,
      groupId,
      mallid: mallId,
    })

    if (res.Code === 1) {
      ElMessage.success('操作成功！')
      remarkDialogVisible.value = false
      fetchData()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    if (error?.message) {
      ElMessage.error(error.message)
    }
  }
}

onMounted(async () => {
  payTypeList.value = getPayTypeOptions()
  fetchData()
  if (isPCL.value) {
    const res: any = await api.OrderGetMallsAPI({})
    if (res.Code === 1) {
      mallList.value = res.Data || []
    }
  }
})
</script>

<style scoped lang="scss"></style>
<template>
  <div class="settlement-detail">
    <!-- 页面头部 -->
    <div class="detail-header">
      <h2>结算单详情</h2>
      <el-button type="primary" icon="Download" @click="handleExport">导出</el-button>
    </div>

    <!-- 加载状态 -->
    <div v-loading="loading" class="detail-content">
      <!-- 基本信息区域 -->
      <div class="info-section">
        <div class="info-row">
          <div class="info-item">
            <label>结算单号</label>
            <span>{{ detailData.settlementNo }}</span>
          </div>
          <div class="info-item">
            <label>结算单名称</label>
            <span>{{ detailData.settlementName }}</span>
          </div>
        </div>
        <div class="info-row">
          <div class="info-item">
            <label>结算单创建时间</label>
            <span>{{ detailData.createTime }}</span>
          </div>
          <div class="info-item">
            <label>结算确认截止时间</label>
            <span>{{ detailData.confirmDeadline }}</span>
          </div>
        </div>
      </div>

      <!-- 商户结算明细表格 -->
      <div class="merchant-section">
        <div class="section-header">
          <h3>商户结算明细</h3>
        </div>
        <el-table v-loading="merchantLoading" :data="merchantDetailList" class="merchant-table"
          :span-method="handleSpanMethod">
          <el-table-column prop="shopName" label="商户名称" width="200" />
          <el-table-column prop="couponTemplateNo" label="券模板编号" width="150" />
          <el-table-column prop="couponName" label="券名称" width="150">
            <template #default="{ row }">
              <el-tooltip :content="row.couponName" placement="top"
                :disabled="!row.couponName || row.couponName.length <= 10" popper-class="custom-tooltip-400">
                <div class="coupon-name-cell">
                  {{ row.couponName }}
                </div>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="couponCostSum" label="券成本合计" width="120" align="right">
            <template #default="{ row }">
              ¥ {{ formatAmount(row.couponCostSum) }}
            </template>
          </el-table-column>
          <el-table-column prop="couponSubsidySum" label="券补贴总计" width="120" align="right">
            <template #default="{ row }">
              ¥ {{ formatAmount(row.couponSubsidySum) }}
            </template>
          </el-table-column>
          <el-table-column prop="verificationCount" label="券核销数量" width="100" align="right" />
          <el-table-column prop="statusName" label="确认状态" width="300" align="center">
            <template #default="{ row }">
              <el-tag :type="getConfirmStatusType(row.status)">
                {{ row.statusName }}
              </el-tag>
            </template>
          </el-table-column>
        </el-table>

        <!-- 商户明细分页 -->
        <el-pagination v-model:current-page="merchantPagination.page" v-model:page-size="merchantPagination.pageSize"
          :page-sizes="[10, 20, 50, 100]" :total="merchantPagination.total"
          layout="total, sizes, prev, pager, next, jumper" @size-change="handleMerchantSizeChange"
          @current-change="handleMerchantCurrentChange" style="margin-top: 20px; justify-content: flex-end" />

        <!-- 合计行 -->
        <div class="total-row">
          <div class="total-label">合计</div>
          <div class="total-template-no"></div>
          <div class="total-coupon-name"></div>
          <div class="total-amount">¥ {{ formatAmount(summation.couponCostSum) }}</div>
          <div class="total-settlement">¥ {{ formatAmount(summation.couponSubsidySum) }}</div>
          <div class="total-count">{{ summation.verificationCount }}</div>
          <div class="total-status"></div>
        </div>
      </div>

      <!-- 商户反馈信息 -->
      <div class="feedback-section">
        <div class="section-header">
          <h3>商户反馈信息</h3>
        </div>
        <div class="feedback-list">
          <div v-if="feedbackList.length > 0">
            <div v-for="(feedback,findex) in feedbackList" :key="findex" class="feedback-item">
              <div class="feedback-header">
                <span class="merchant-name">{{ feedback.shopName }}</span>
                <el-tag :type="getConfirmStatusType(feedback.status)">
                  {{ feedback.statusName }}
                </el-tag>
                <span v-if="feedback.status === 1" class="feedback-time">确认时间：{{ feedback.confirmTime }}</span>
              </div>
              <div class="feedback-content" v-if="feedback.status === 1">
                {{ feedback.merchantRemark }}
              </div>
            </div>
          </div>
          <div v-else class="empty-feedback">
            <el-empty description="暂无反馈信息" />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import {
  xdgGetCouponMerchantListApi,
  xdgGetCouponRecordDetailApi,
  xdgGetSettlementDetailApi,
  xdgGetCouponSummationApi
} from '@/api/customs/xdg'

// 定义API响应类型
interface ApiResponse<T = any> {
  code: number
  bizCode: number
  data: T
  message: string
  success: boolean
}

// 定义分页响应类型
interface PageResponse<T = any> {
  data: T[]
  totalCount: number
  pageIndex: number
  pageSize: number
}

// 定义结算单详情类型
interface SettlementDetail {
  id: string
  settlementNo: string
  settlementName: string
  createTime: string
  confirmDeadline: string
  status: number
}

// 定义商户明细类型
interface MerchantDetail {
  shopName: string
  couponCode: string
  couponName: string
  totalAmount: number
  settlementAmount: number
  couponCount: number
  confirmStatus: string
}

// 定义反馈信息类型
interface FeedbackItem {
  shopName: string
  status: string
  confirmTime: string
  feedback: string
}

const router = useRouter()
const route = useRoute()

//累计统计
const summation = ref<any>({
  verificationCount: 0,
  couponCostSum: 0,
  couponSubsidySum: 0
})
// 页面数据
const loading = ref(false)
const merchantLoading = ref(false)
const feedbackLoading = ref(false)
const detailData = ref<SettlementDetail>({} as SettlementDetail)
const merchantDetailList = ref<MerchantDetail[]>([])
const feedbackList = ref<FeedbackItem[]>([])

// 分页数据
const merchantPagination = reactive({
  page: 1,
  pageSize: 20,
  total: 0
})

const feedbackPagination = reactive({
  page: 1,
  pageSize: 20,
  total: 0
})


// 格式化金额
const formatAmount = (amount: number) => {
  // 千位分隔符
  const formatted = amount.toFixed(2)
  // 使用正则表达式添加千位分隔符
  const [integerPart, decimalPart] = formatted.split('.')
  const integerWithSeparator = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',')
  return `${integerWithSeparator}.${decimalPart}`
}


// 获取确认状态类型
const getConfirmStatusType = (status: number) => {
  return status == 1 ? 'success' : 'default'
}

// 表格合并方法 - 合并商户名称相同的连续行
const handleSpanMethod = ({ row, column, rowIndex, columnIndex }: any) => {
  // 只对商户名称列（第一列）进行合并
  if (columnIndex === 0) {
    const merchantName = row.shopName
    const data = merchantDetailList.value

    // 如果商户名称为空或未定义，不进行合并，正常显示
    if (!merchantName) {
      return {
        rowspan: 1,
        colspan: 1
      }
    }

    // 计算从当前行开始，连续相同商户名称的行数
    let count = 1
    let nextIndex = rowIndex + 1
    
    // 向下查找连续的相同商户名称
    while (nextIndex < data.length && data[nextIndex]?.shopName === merchantName) {
      count++
      nextIndex++
    }

    // 检查当前行是否是连续相同商户名称的第一行
    const isFirstInGroup = rowIndex === 0 || data[rowIndex - 1]?.shopName !== merchantName

    if (isFirstInGroup) {
      // 如果是第一行，显示合并的单元格
      return {
        rowspan: count,
        colspan: 1
      }
    } else {
      // 如果不是第一行，隐藏单元格
      return {
        rowspan: 0,
        colspan: 0
      }
    }
  }

  // 其他列不合并
  return {
    rowspan: 1,
    colspan: 1
  }
}

// 获取结算单基本信息
const getDetailData = async () => {
  const settlementId = route.query.id as string
  if (!settlementId) {
    ElMessage.error('缺少结算单ID参数')
    router.back()
    return
  }
  loading.value = true
  const detailResponse = await xdgGetSettlementDetailApi({
    id: settlementId, mallID: route.query.mallID
  }) as ApiResponse<SettlementDetail>
  if (detailResponse?.bizCode === 1 && detailResponse?.data) {
    detailData.value = detailResponse.data
  }
  loading.value = false
}

// 获取商户明细数据
const getMerchantDetailData = async () => {
  const settlementId = route.query.id as string
  if (!settlementId) return
  merchantLoading.value = true
  const params = {
    settlementId: settlementId,
    mallID: route.query.mallID,
    pageIndex: merchantPagination.page,
    pageSize: merchantPagination.pageSize
  }

  const merchantResponse = await xdgGetCouponRecordDetailApi(params) as ApiResponse<PageResponse<MerchantDetail>>
  if (merchantResponse?.bizCode === 1 && merchantResponse?.data?.data?.length) {
    // 对数据按商户名称进行排序，使相同商户名称的行聚集在一起
    const sortedData = (merchantResponse.data.data || []).sort((a, b) => {
      // 首先按商户名称排序
      if (a.shopName < b.shopName) return -1
      if (a.shopName > b.shopName) return 1
      // 如果商户名称相同，可以按其他字段排序（如券模板编号）
      if (a.couponTemplateNo < b.couponTemplateNo) return -1
      if (a.couponTemplateNo > b.couponTemplateNo) return 1
      return 0
    })
    
    merchantDetailList.value = sortedData
    merchantPagination.total = merchantResponse.data.totalCount || 0
  }
  merchantLoading.value = false
}

// 获取反馈信息数据
const getFeedbackData = async () => {
  const settlementId = route.query.id as string
  if (!settlementId) return
  feedbackLoading.value = true
  const params = {
    settlementId: settlementId,
    pageIndex: feedbackPagination.page,
    pageSize: feedbackPagination.pageSize,
    mallID: route.query.mallID
  }

  const feedbackResponse = await xdgGetCouponMerchantListApi(params) as ApiResponse<PageResponse<FeedbackItem>>
  if (feedbackResponse?.bizCode === 1 && feedbackResponse?.data?.length) {
    feedbackList.value = feedbackResponse.data || []
  }
  feedbackLoading.value = false

}

// 商户明细分页变化
const handleMerchantSizeChange = (size: number) => {
  merchantPagination.pageSize = size
  merchantPagination.page = 1
  getMerchantDetailData()
}

const handleMerchantCurrentChange = (page: number) => {
  merchantPagination.page = page
  getMerchantDetailData()
}



// 导出功能
const handleExport = async () => {
  let searchData = {
    pageIndex: merchantPagination.page,
    pageSize: merchantPagination.pageSize,
    mallID: route.query.mallID,
    settlementId: route.query.id as string
  }
  let data = { ...searchData };
  let dataList = Object.entries(data);
  let _resResult = dataList.map(item => {
    if (item[1]) {
      return item[0] + "=" + item[1];
    } else {
      return "";
    }
  });
  _resResult = _resResult.filter(item => item);
  let parm = _resResult.join("&");
  window.location.href = `${config.local}/api/customv3/XDG/ExportCouponRecord?${parm}`;
}
// 初始化
onMounted(() => {
  getDetailData()
  getMerchantDetailData()
  getFeedbackData()
  getCouponSummation()
})
const getCouponSummation = async () => {
  const res: any = await xdgGetCouponSummationApi({ settlementId: route.query.id as string, mallID: route.query.mallID })
  if (res.bizCode === 1) {
    summation.value = res.data
  }
}
</script>

<style scoped>
.settlement-detail {
  padding: 20px;
  background: #f5f5f5;
  min-height: 100vh;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding: 0 20px;
}

.detail-header h2 {
  margin: 0;
  font-size: 18px;
  font-weight: 500;
}

.detail-content {
  border-radius: 4px;
  overflow: hidden;
}

.info-section {
  padding: 20px;
  border-bottom: 1px solid #e8e8e8;
  margin-bottom: 12px;
  background: white;
  border-radius: 6px;
}

.info-row {
  display: flex;
  margin-bottom: 15px;
}

.info-row:last-child {
  margin-bottom: 0;
}

.info-item {
  flex: 1;
  display: flex;
  align-items: center;
}

.info-item label {
  min-width: 120px;
  color: #666;
  font-size: 14px;
}

.info-item span {
  color: #333;
  font-size: 14px;
}

.merchant-section,
.feedback-section {
  padding: 20px;
  background: white;
  border-radius: 6px;
  margin-bottom: 12px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
}

.section-header h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 500;
}

.merchant-table,
.feedback-table {
  width: 100%;
}

.merchant-table :deep(.el-table__header-wrapper),
.feedback-table :deep(.el-table__header-wrapper) {
  background: #fafafa;
}

.merchant-table :deep(.el-table th),
.feedback-table :deep(.el-table th) {
  background: #fafafa !important;
  font-weight: 500;
}

.feedback-content-cell {
  max-width: 300px;
  word-wrap: break-word;
  white-space: pre-wrap;
  line-height: 1.4;
}

.total-row {
  display: flex;
  align-items: center;
  padding: 15px 0;
  margin-top: 10px;
  border-top: 2px solid #e8e8e8;
  font-weight: 500;
}

.total-label {
  width: 200px;
  font-size: 14px;
  padding-left: 12px;
}

.total-template-no {
  width: 150px;
}

.total-coupon-name {
  width: 150px;
}

.total-amount,
.total-settlement {
  width: 120px;
  text-align: right;
  color: #f56c6c;
  font-size: 14px;
  padding-right: 12px;
}

.total-count {
  width: 100px;
  text-align: right;
  font-size: 14px;
  padding-right: 12px;
}

.total-status {
  width: 100px;
}

.coupon-name-cell {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  max-width: 130px;
}

.feedback-section {
  padding: 20px;
  border-top: 1px solid #e8e8e8;
  background: white;
  margin: 12px 0;
  border-radius: 6px;
}

.feedback-section h3 {
  margin: 0 0 15px 0;
  font-size: 16px;
  font-weight: 500;
}

.feedback-list {
  space-y: 15px;
}

.feedback-item {
  border: 1px solid #e8e8e8;
  border-radius: 4px;
  padding: 15px;
  margin-bottom: 15px;
}

.feedback-header {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
}

.merchant-name {
  font-weight: 500;
  margin-right: 15px;
}

.feedback-time {
  margin-left: auto;
  color: #666;
  font-size: 12px;
}

.feedback-content {
  color: #666;
  font-size: 14px;
  line-height: 1.5;
}
</style>

<style>
/* 全局样式，不使用 scoped */
.custom-tooltip-400 {
  width: 300px !important;
  height: 200px !important;
  max-width: 300px !important;
  max-height: 200px !important;
}

.custom-tooltip-400 .el-tooltip__popper {
  width: 300px !important;
  height: 200px !important;
  max-width: 300px !important;
  max-height: 200px !important;
  overflow-y: auto !important;
  word-wrap: break-word !important;
  white-space: pre-wrap !important;
  line-height: 1.5 !important;
  padding: 16px !important;
}
</style>
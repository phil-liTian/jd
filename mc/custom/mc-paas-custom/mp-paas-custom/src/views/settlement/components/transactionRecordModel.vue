<template>
  <el-dialog
    v-model="visible"
    title="缴款/收款记录"
    width="80%"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    @close="handleClose"
  >
    <el-tabs v-model="activeTab" @tab-change="handleTabChange">
      <el-tab-pane label="收款" name="receipt">
        <div class="summary-info">
          <span>已收款总额：{{ receiptSummary.paidAmount }}元，</span>
          <span>应收款：{{ receiptSummary.receivableAmount }}元</span>
        </div>
        <el-table :data="receiptData" stripe style="width: 100%">
          <el-table-column prop="settlementUnitName" label="收款所属企业" min-width="200" />
          <el-table-column prop="paymentAmount" label="收款金额" width="120">
            <template #default="scope">
              <span>{{ scope.row.paymentAmount }}元</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="录入时间" width="180" />
        </el-table>
        <div class="pagination-box">
          <el-pagination
            :current-page="receiptPagination.currentPage"
            :page-size="receiptPagination.pageSize"
            :page-sizes="[10, 20, 50, 100]"
            :total="receiptPagination.total"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleReceiptSizeChange"
            @current-change="handleReceiptCurrentChange"
          />
        </div>
      </el-tab-pane>
      
      <el-tab-pane label="缴款" name="payment">
        <div class="summary-info">
          <span>已缴纳总额：{{ paymentSummary.paidAmount }}元，</span>
          <span>应缴纳：{{ paymentSummary.receivableAmount }}元</span>
        </div>
        <el-table :data="paymentData" stripe style="width: 100%">
          <el-table-column prop="settlementUnitName" label="缴款所属企业" min-width="200" />
          <el-table-column prop="paymentAmount" label="缴款金额" width="120">
            <template #default="scope">
              <span>{{ scope.row.paymentAmount }}元</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="录入时间" width="180" />
        </el-table>
        <div class="pagination-box">
          <el-pagination
            :current-page="paymentPagination.currentPage"
            :page-size="paymentPagination.pageSize"
            :page-sizes="[10, 20, 50, 100]"
            :total="paymentPagination.total"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handlePaymentSizeChange"
            @current-change="handlePaymentCurrentChange"
          />
        </div>
      </el-tab-pane>
    </el-tabs>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getPaymentRecordList } from '@/api/settlement'

const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  },
  settlementData: {
    type: Object,
    default: () => ({})
  },
  isSettlementUnitView: {
    type: Boolean,
    default: false
  },
  paymentByType: {
    type: Number
  }
})

const emit = defineEmits(['update:modelValue'])

// 弹窗可见性
const visible = ref(false)

// 当前激活的标签页
const activeTab = ref('receipt')

// 收款数据
const receiptData = ref<any[]>([])
const receiptPagination = reactive({
  currentPage: 1,
  pageSize: 10,
  total: 0
})

// 缴款数据
const paymentData = ref<any[]>([])
const paymentPagination = reactive({
  currentPage: 1,
  pageSize: 10,
  total: 0
})

// 收款摘要信息
const receiptSummary = reactive({
  paidAmount: 0,
  receivableAmount: 0
})

// 缴款摘要信息
const paymentSummary = reactive({
  paidAmount: 0,
  receivableAmount: 0
})

// 监听modelValue变化
watch(() => props.modelValue, (newVal) => {
  visible.value = newVal
  if (newVal) {
    // 弹窗打开时加载数据
    loadData()
  }
})

// 监听visible变化
watch(visible, (newVal) => {
  emit('update:modelValue', newVal)
})

// 加载数据
const loadData = () => {
  if (activeTab.value === 'receipt') {
    loadReceiptData()
  } else {
    loadPaymentData()
  }
}

// 加载收款数据
const loadReceiptData = async () => {
  try {

    const params = {
      lastId: 0, // 上一次所在页的最后一条数据id
      pageIndex: receiptPagination.currentPage,
      pageSize: receiptPagination.pageSize,
      settlementId: props.settlementData.id || 0, // 结算单ID 
      settlementOrder: props.settlementData.settlementOrder || '', // 结算单编号
      paymentByType: props.paymentByType == 1 ? 1 : 2 // 付款方类型 1:结算主体付款 2:结算中心付款
    }

    const res = await getPaymentRecordList(params)
    if (res.m === 1 && res.d.bizCode == 1) {
      receiptData.value = res.d.data?.data || []
      receiptPagination.total = res.d.data?.totalCount || 0
      
      // 计算收款摘要信息
      receiptSummary.paidAmount = receiptData.value.reduce((sum, item) => sum + (item.paymentAmount || 0), 0)
      receiptSummary.receivableAmount = props.settlementData.receivableAmount || 0
    } else {
      ElMessage.error(res.d.msg || '获取收款记录失败')
    }
  } catch (error) {
    ElMessage.error('获取收款记录失败')
  }
}

// 加载缴款数据
const loadPaymentData = async () => {
  try {
    const params = {
      lastId: 0, // 上一次所在页的最后一条数据id
      pageIndex: paymentPagination.currentPage,
      pageSize: paymentPagination.pageSize,
      settlementId: props.settlementData.id || 0,
      settlementOrder: props.settlementData.settlementOrder || '',
      paymentByType: props.paymentByType == 1 ? 2 : 1 // 付款方类型 1:结算主体付款 2:结算中心付款
    }

    const res = await getPaymentRecordList(params)
    if (res.m === 1 && res.d.bizCode == 1) {
      paymentData.value = res.d.data?.data || []
      paymentPagination.total = res.d.data?.totalCount || 0
      
      // 计算缴款摘要信息
      paymentSummary.paidAmount = paymentData.value.reduce((sum, item) => sum + (item.paymentAmount || 0), 0)
      paymentSummary.receivableAmount = props.settlementData.payableAmount || 0
    } else {
      ElMessage.error(res.d.msg || '获取缴款记录失败')
    }
  } catch (error) {
    ElMessage.error('获取缴款记录失败')
  }
}

// 处理标签页切换
const handleTabChange = () => {
  if (activeTab.value === 'receipt') {
    loadReceiptData()
  } else {
    loadPaymentData()
  }
}

// 处理收款分页大小变化
const handleReceiptSizeChange = (val: number) => {
  receiptPagination.pageSize = val
  receiptPagination.currentPage = 1
  loadReceiptData()
}

// 处理收款分页当前页变化
const handleReceiptCurrentChange = (val: number) => {
  receiptPagination.currentPage = val
  loadReceiptData()
}

// 处理缴款分页大小变化
const handlePaymentSizeChange = (val: number) => {
  paymentPagination.pageSize = val
  paymentPagination.currentPage = 1
  loadPaymentData()
}

// 处理缴款分页当前页变化
const handlePaymentCurrentChange = (val: number) => {
  paymentPagination.currentPage = val
  loadPaymentData()
}

// 处理弹窗关闭
const handleClose = () => {
  // 重置数据
  receiptData.value = []
  paymentData.value = []
  receiptPagination.currentPage = 1
  paymentPagination.currentPage = 1
  activeTab.value = 'receipt'
}

onMounted(() => {
  visible.value = props.modelValue
})
</script>

<style scoped>
.summary-info {
  margin-bottom: 16px;
  padding: 12px;
  background-color: #f5f7fa;
  border-radius: 4px;
  font-size: 14px;
  color: #606266;
}

.pagination-box {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}

:deep(.el-dialog__body) {
  padding-top: 10px;
}
</style>
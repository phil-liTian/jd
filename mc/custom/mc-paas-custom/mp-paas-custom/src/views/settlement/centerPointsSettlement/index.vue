<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">中心积分结算单</div>
      
      <!-- 搜索栏 -->
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="所属企业：" prop="companyName">
                <el-input v-model="searchForm.companyName" clearable placeholder="请输入所属企业" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="结算主体：" prop="unitName">
                <el-input v-model="searchForm.unitName" clearable placeholder="请输入结算主体" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="结算期间：" prop="settlementPeriod">
                <el-date-picker
                  v-model="searchForm.settlementPeriod"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="出账时间：" prop="settlementTimeRange">
                <el-date-picker
                  v-model="searchForm.settlementTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="对账确认时间：" prop="reconciliationTimeRange">
                <el-date-picker
                  v-model="searchForm.reconciliationTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="结算确认时间：" prop="paymentConfirmTimeRange">
                <el-date-picker
                  v-model="searchForm.paymentConfirmTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="状态：" prop="auditStatus">
                <el-select v-model="searchForm.auditStatus" clearable placeholder="请选择状态">
                  <el-option label="未设置" value="0" />
                  <el-option label="已通过" value="1" />
                  <el-option label="已关闭" value="2" />
                  <el-option label="待审核" value="3" />
                  <el-option label="生成中" value="4" />
                  <el-option label="已生成" value="5" />
                  <el-option label="待确认" value="6" />
                  <el-option label="已撤回" value="7" />
                  <el-option label="审批中" value="8" />
                  <el-option label="未通过" value="9" />
                  <el-option label="已确认" value="10" />
                  <el-option label="部分结算" value="11" />
                  <el-option label="已结算" value="12" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询
            </el-button>
            <el-button size="default" plain @click="resetSearch">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <!-- 表格 -->
      <div class="mg-result-box">
        <el-table :data="tableData" stripe style="width: 100%">
          <el-table-column prop="settlementOrder" label="结算单编号" min-width="180" />
          <el-table-column prop="companyName" label="所属企业" min-width="150" />
          <el-table-column prop="unitName" label="结算主体" min-width="150" />
          <el-table-column label="结算期间" min-width="220">
            <template #default="scope">
              {{ scope.row.startTime }} 至 {{ scope.row.endTime }}
            </template>
          </el-table-column>
          <el-table-column prop="settlementTime" label="出账时间" width="180" />
          <el-table-column prop="reconciliationTime" label="对账确认时间" width="180" />
          <el-table-column prop="paymentConfirmTime" label="结算确认时间" width="180" />
          <el-table-column prop="auditStatus" label="状态" width="100">
            <template #default="scope">
              <el-tag :type="getStatusType(scope.row.auditStatus)">
                {{ getStatusText(scope.row.auditStatus) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="receivableAmount" label="应收金额" width="120" />
          <el-table-column prop="payableAmount" label="应付金额" width="120" />
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="scope">
              <!-- 根据状态显示操作按钮 -->
              <template v-if="!isSettlementCenterView()">
                <!-- 结算中心视角操作按钮 -->
                <el-button link type="primary" size="small" @click="viewStatement(scope.row)">查看对账单</el-button>
                <el-button link type="warning" size="small" @click="regenerate(scope.row)" v-if="getOperationButtons(scope.row).regenerate">重新生成</el-button>
                <el-button link type="success" size="small" @click="initiateReconciliationConfirm(scope.row)" v-if="getOperationButtons(scope.row).initiateReconciliationConfirm">发起确认</el-button>
                <el-button link type="primary" size="small" @click="reconciliationNotification(scope.row)" v-if="getOperationButtons(scope.row).initiateReconciliationNotification">发起对账通知</el-button>
                <el-button link type="warning" size="small" @click="withdrawReconciliationFun(scope.row)" v-if="getOperationButtons(scope.row).withdrawReconciliation">对账撤回</el-button>
                <el-button link type="info" size="small" @click="viewApprovalHistory(scope.row)" v-if="getOperationButtons(scope.row).approvalHistory">审批历史</el-button>
                <el-button link type="primary" size="small" @click="viewPaymentRecords(scope.row)" v-if="getOperationButtons(scope.row).paymentRecords">缴费/收款记录</el-button>
                <el-button link type="success" size="small" @click="settlementConfirm(scope.row)" v-if="getOperationButtons(scope.row).settlementConfirm">结算收款确认</el-button>
              </template>
              <template v-else>
                <!-- 结算主体视角操作按钮 -->
                <el-button link type="primary" size="small" @click="viewStatement(scope.row)">查看对账单</el-button>
                <el-button link type="warning" size="small" @click="withdrawReconciliationFun(scope.row)" v-if="getOperationButtons(scope.row).withdrawBill">撤回账单</el-button>
                <el-button link type="success" size="small" @click="confirmBillFun(scope.row)" v-if="getOperationButtons(scope.row).confirmBill">确认账单</el-button>
                <el-button link type="info" size="small" @click="viewApprovalFun(scope.row)" v-if="getOperationButtons(scope.row).approvalHistory">查看审核记录</el-button>
                <el-button link type="primary" size="small" @click="viewPaymentRecords(scope.row)" v-if="getOperationButtons(scope.row).paymentRecords">缴费/收款记录</el-button>
                <el-button link type="success" size="small" @click="settlementConfirm(scope.row)" v-if="getOperationButtons(scope.row).settlementConfirm">结算收款确认</el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <!-- 分页 -->
      <div class="mg-pagination-box">
        <el-pagination
          :current-page="currentPage"
          :page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>
    
    <!-- 缴费/收款记录弹窗 -->
    <TransactionRecordModel
      v-model="transactionRecordVisible"
      :settlement-data="currentSettlementData"
      :isSettlementUnitView="false"
      :paymentByType="2"
    />
    
    <!-- 结算收款确认弹窗 -->
    <ReceiptConfirmationModel
      v-model="receiptConfirmationVisible"
      :settlement-data="currentSettlementData"
      :paymentByType="2"
      @success="handleReceiptConfirmationSuccess"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getSettlementList, regenerateSettlement, initiateReconciliation, initiateReconciliationNotification, withdrawReconciliation, reconfirmReconciliation } from '@/api/settlement'
import { useRouter } from 'vue-router'
import type { FormInstance } from 'element-plus'
import TransactionRecordModel from '../components/transactionRecordModel.vue'
import ReceiptConfirmationModel from '../components/receiptConfirmationModel.vue'

// 搜索表单
const searchFormRef = ref<FormInstance>()
const searchForm = reactive({
  companyName: '',
  unitName: '',
  settlementPeriod: [],
  settlementTimeRange: [],
  reconciliationTimeRange: [],
  paymentConfirmTimeRange: [],
  auditStatus: ''
})

// 表格数据
const tableData = ref<any[]>([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 路由
const router = useRouter()


const transactionRecordVisible = ref(false) // 缴费/收款记录弹窗
const receiptConfirmationVisible = ref(false) // 结算收款确认
const currentSettlementData = ref<any>({})

// 获取列表数据
const getList = async () => {
  try {
    // 根据接口文档，严格使用接口定义的参数名称
    // 处理结算期间，添加时间部分
    let startTimeWithTime = '';
    let endTimeWithTime = '';
    
    if (searchForm.settlementPeriod?.[0]) {
      startTimeWithTime = searchForm.settlementPeriod[0] + ' 00:00:00';
    }
    
    if (searchForm.settlementPeriod?.[1]) {
      endTimeWithTime = searchForm.settlementPeriod[1] + ' 23:59:59';
    }
    
    // 处理对账确认时间范围
    let reconciliationStartTime = '';
    let reconciliationEndTime = '';
    if (searchForm.reconciliationTimeRange?.[0]) {
      reconciliationStartTime = searchForm.reconciliationTimeRange[0] + ' 00:00:00';
    }
    if (searchForm.reconciliationTimeRange?.[1]) {
      reconciliationEndTime = searchForm.reconciliationTimeRange[1] + ' 23:59:59';
    }
    
    // 处理结算确认时间范围
    let paymentConfirmStartTime = '';
    let paymentConfirmEndTime = '';
    if (searchForm.paymentConfirmTimeRange?.[0]) {
      paymentConfirmStartTime = searchForm.paymentConfirmTimeRange[0] + ' 00:00:00';
    }
    if (searchForm.paymentConfirmTimeRange?.[1]) {
      paymentConfirmEndTime = searchForm.paymentConfirmTimeRange[1] + ' 23:59:59';
    }
    
    // 处理出账时间范围
    let settlementStartTimeWithTime = '';
    let settlementEndTimeWithTime = '';
    if (searchForm.settlementTimeRange?.[0]) {
      settlementStartTimeWithTime = searchForm.settlementTimeRange[0] + ' 00:00:00';
    }
    if (searchForm.settlementTimeRange?.[1]) {
      settlementEndTimeWithTime = searchForm.settlementTimeRange[1] + ' 23:59:59';
    }
    
    const params = {
      groupId: 0, // 固定写死0
      // projectId: 0, // 固定写死0
      companyName: searchForm.companyName,
      unitName: searchForm.unitName,
      startTime: startTimeWithTime, // 结算期间开始，带时间部分
      endTime: endTimeWithTime, // 结算期间结束，带时间部分
      settlementStartTime: settlementStartTimeWithTime, // 出账时间开始
      settlementEndTime: settlementEndTimeWithTime, // 出账时间结束
      auditStatus: searchForm.auditStatus || 3, // 状态
      psuId: 0, // 清算主体ID，固定写死0
      isSettlementUnitView: false, // 是否为结算主体角色视角：true 结算主体角色视角，false 结算中心角色视角
      reconciliationStartTime: reconciliationStartTime, // 对账确认时间开始
      reconciliationEndTime: reconciliationEndTime, // 对账确认时间结束
      paymentConfirmStartTime: paymentConfirmStartTime, // 结算确认时间开始
      paymentConfirmEndTime: paymentConfirmEndTime, // 结算确认时间结束
      pageIndex: currentPage.value,
      pageSize: pageSize.value
    }

    const res = await getSettlementList(params)

    if (res.m === 1 && res.d.bizCode == 1) {
      tableData.value = res.d.data?.data || []
      total.value = res.d.data?.totalCount || 0
    } else {
      ElMessage.error(res.d.msg || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  }
}

// 查询
const handleSearch = () => {
  currentPage.value = 1
  getList()
}

// 重置搜索
const resetSearch = () => {
  searchFormRef.value?.resetFields()
  currentPage.value = 1
  getList()
}

// 分页
const handleSizeChange = (val: number) => {
  pageSize.value = val
  getList()
}

const handleCurrentChange = (val: number) => {
  currentPage.value = val
  getList()
}

// 获取状态文本（基于AuditStatusEnum和视角）
const getStatusText = (status: string | number) => {
  const isCenterView = isSettlementCenterView()
  
  // 中心账号状态映射（根据需求说明调整显示名称）
  const centerStatusMap: Record<string | number, string> = {
    0: '未设置',
    1: '已通过',
    2: '已关闭',
    3: '待审核',
    4: '生成中',
    5: '已生成',
    6: '待确认', // 中心视角：已生成
    7: '已撤回', // 中心视角：被撤回
    8: '审批中', // 中心视角：确认中
    9: '未通过',
    10: '已确认',
    11: '部分结算',
    12: '已结算'
  }
  
  // 结算主体状态映射（根据需求说明调整显示名称）
  const unitStatusMap: Record<string | number, string> = {
    0: '未设置',
    1: '已通过',
    2: '已关闭',
    3: '待审核',
    4: '生成中',
    5: '已生成',
    6: '待确认',
    7: '已撤回',
    8: '审批中',
    9: '未通过',
    10: '已确认',
    11: '部分结算',
    12: '已结算'
  }
  
  return isCenterView ? unitStatusMap[status] || status : centerStatusMap[status] || status
}

// 获取状态标签类型
const getStatusType = (status: string | number) => {
  const typeMap: Record<string | number, string> = {
    0: 'info',
    1: 'success',
    2: 'info',
    3: 'warning',
    4: 'warning',
    5: 'success',
    6: 'warning',
    7: 'danger',
    8: 'warning',
    9: 'danger',
    10: 'success',
    11: 'warning',
    12: 'success'
  }
  return typeMap[status] || 'info'
}

// 判断是否为结算中心角色视角
const isSettlementCenterView = () => {
  // 根据需求，这里返回true表示结算中心视角
  return false // 中心
  // return true // 主体
}

// 获取操作按钮显示规则
const getOperationButtons = (row: any) => {
  const status = row.auditStatus
  const isCenterView = isSettlementCenterView()
  
  // 中心账号操作规则
  // 根据需求说明：
  // 1.生成中(4) - 不可操作
  // 2.生成失败(5) - 可操作重新生成
  // 3.已生成(6) - 可操作查看对账单、重新生成、发起确认
  // 4.确认中(7) - 可操作查看对账单
  // 5.被撤回(8) - 可操作查看对账单、重新生成、发起确认
  // 6.已确认(10) - 可操作查看对账单、结算收款确认、查看缴款/收款记录
  // 7.部分结算(11) - 可操作查看对账单、结算收款确认、查看缴款/收款记录
  // 8.已结算(12) - 可操作查看对账单、查看缴款/收款记录
  if (!isCenterView) {
    return {
      viewStatement: true, // 查看对账单 - 所有状态都显示
      regenerate: status === 5 || status === 8, // 重新生成 - 生成失败(5)或被撤回(8)
      initiateReconciliationConfirm: status === 6 || status === 8, // 发起确认 - 已生成(6)或被撤回(8)
      initiateReconciliationNotification: status === 6 || status === 8, // 发起对账通知 - 已生成(6)或被撤回(8)
      withdrawReconciliation: status === 7, // 对账撤回 - 确认中(7)
      approvalHistory: status >= 7, // 审批历史 - 确认中(7)及以后状态
      paymentRecords: status >= 10, // 缴费/收款记录 - 已确认(10)及以后状态
      settlementConfirm: status === 10 || status === 11 // 结算收款确认 - 已确认(10)或部分结算(11)
    }
  }
  // 结算主体操作规则
  // 根据需求说明：
  // 1.待确认(6) - 可操作查看对账单、撤回账单、确认账单
  // 2.已撤回(7) - 可操作查看对账单、查看审核记录（若发起审核过）
  // 3.审批中(8) - 可操作查看对账单、查看审核记录（若发起审核过）
  // 4.未通过(9) - 可操作查看对账单、撤回账单、确认账单，查看审核记录
  // 5.已确认(10) - 可操作查看审核记录、查看对账单、结算收款确认（收款未达到时显示）、查看缴款/收款记录
  // 6.部分结算(11) - 可操作查看对账单、结算收款确认（收款未达到时显示）、查看缴款/收款记录、查看审核记录
  // 7.已结算(12) - 可操作查看审核记录、查看对账单、查看缴款/收款记录
  else {
    return {
      viewStatement: true, // 查看对账单 - 所有状态都显示
      withdrawBill: status === 6, // 撤回账单 - 待确认(6)
      confirmBill: [6, 9].includes(status), // 确认账单 - 待确认(6)或未通过(9)
      approvalHistory: status >= 8, // 查看审核记录 - 审批中(8)及以后状态
      settlementConfirm: [10, 11].includes(status), // 结算收款确认 - 已确认(10)或部分结算(11)
      paymentRecords: status >= 10 // 缴费/收款记录 - 已确认(10)及以后状态
    }
  }
}

// 查看对账单
const viewStatement = (row: any) => {
  // 跳转到对账单详情页面，携带主体psuId和结算id
  router.push({
    path: "/a/paas-custom/settlement/statementList",
    query: {
      psuId: row.psuId, // 主体id
      id: row.id, // 结算id
      unitName: row.unitName, // 清算主体名称
      settlementPeriod: row.settlementPeriod // 结算周期
    }
  })
}

// 重新生成
const regenerate = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要重新生成该结算单吗？', '确认重新生成', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res = await regenerateSettlement({ id: row.id })
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage.success('重新生成成功')
      getList() // 刷新列表
    } else {
      ElMessage.error(res.d.msg || '重新生成失败')
    }
  } catch (error) {
    ElMessage.error('重新生成失败')
  }
}

// 发起对账确认
const initiateReconciliationConfirm = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要发起对账确认吗？', '确认发起对账', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res = await initiateReconciliation({ id: row.id })
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage.success('发起对账成功')
      getList() // 刷新列表
    } else {
      ElMessage.error(res.d.msg || '发起对账失败')
    }
  } catch (error) {
    ElMessage.error('发起对账失败')
  }
}

// 发起对账通知
const reconciliationNotification = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要发起对账通知吗？', '确认发起对账通知', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res = await initiateReconciliationNotification({ id: row.id })
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage.success('发起对账通知成功')
      getList() // 刷新列表
    } else {
      ElMessage.error(res.d.msg || '发起对账通知失败')
    }
  } catch (error) {
    ElMessage.error('发起对账通知失败')
  }
}

// 对账撤回
const withdrawReconciliationFun = async (row: any) => {
  try {
    await ElMessageBox.confirm('确定要撤回对账吗？', '确认对账撤回', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    
    const res = await withdrawReconciliation({ id: row.id })
    if (res.m === 1 && res.d.bizCode == 1) {
      ElMessage.success('对账撤回成功')
      getList() // 刷新列表
    } else {
      ElMessage.error(res.d.msg || '对账撤回失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('对账撤回失败')
    }
  }
}

// 查看审批历史
const viewApprovalHistory = async (row: any) => {
  router.push({
    path: "/a/paas-custom/settlement/auditHistory",
    query: {
      id: row.id, // 结算id
    }
  })
}

// 查看审批记录
const viewApprovalFun = async (row: any) => {
  router.push({
    // path: "/a/paas-custom/settlement/auditRecord", // ，明天继续
    query: {
      id: row.id, // 结算id
    }
  })
}

// 查看缴费/收款记录
const viewPaymentRecords = async (row: any) => {
  currentSettlementData.value = row
  transactionRecordVisible.value = true
}

// 结算收款确认
const settlementConfirm = async (row: any) => {
  currentSettlementData.value = row
  receiptConfirmationVisible.value = true
}

// 处理结算收款确认成功
const handleReceiptConfirmationSuccess = () => {
  // 刷新列表数据
  getList()
}

// 确认账单（结算主体操作）
const confirmBillFun = async (row: any) => {
  // 跳转审核记录
  router.push({
    path: "/a/paas-custom/settlement/auditRecord",
    query: {
      id: row.id, // 结算id
    }
  })

  // try {
  //   await ElMessageBox.confirm('确定要确认账单吗？', '确认账单', {
  //     confirmButtonText: '确定',
  //     cancelButtonText: '取消',
  //     type: 'warning'
  //   })
    
  //   const res = await reconfirmReconciliation({ id: row.id })
  //   if (res.m === 1 && res.d.bizCode == 1) {
  //     ElMessage.success('确认账单成功')
  //     getList() // 刷新列表
  //   } else {
  //     ElMessage.error(res.d.msg || '确认账单失败')
  //   }
  // } catch (error) {
  //   if (error !== 'cancel') {
  //     ElMessage.error('确认账单失败')
  //   }
  // }
}

// 初始化
onMounted(() => {
  getList()
})
</script>

<style>
body {
  margin: 0;
}
</style>
<style scoped>
:deep(.el-button) {
  margin-left: 0;
  margin-right: 12px;
}
</style>
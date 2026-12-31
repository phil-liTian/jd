<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="子订单编号">
                <el-input v-model="searchData.orderItemNo" style="width: 80%" placeholder="请输入子订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.orderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="子订单状态">
                <el-select v-model="searchData.effectStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="待生效"></el-option>
                  <el-option :value="2" label="生效中"></el-option>
                  <el-option :value="3" label="已过期"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="产品">
                <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                  <el-option v-for="item in dataList.productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="服务开始时间">
                <el-date-picker
                  v-model="startTime"
                  @change="onDatePick($event, 0)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="服务结束时间">
                <el-date-picker
                  v-model="endTime"
                  @change="onDatePick($event, 1)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="合同名称">
                <el-input v-model="searchData.contractName" style="width: 80%" placeholder="请输入合同名称" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="合同编号">
                <el-input v-model="searchData.contractNo" style="width: 80%" placeholder="请输入合同编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="下单时间">
                <el-date-picker
                  v-model="applyTime"
                  @change="onDatePick($event, 2)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8" v-if="!customerid">
              <el-form-item label="下单人">
                <el-select-v2 v-model="searchData.applyId" :options="dataList.cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8" v-if="!customerid">
              <el-form-item label="下单人所属区域">
                <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col> -->
            <el-col :span="8">
              <el-form-item label="签约方式">
                <el-select v-model="searchData.signType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="双签"></el-option>
                  <el-option :value="2" label="无合同"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="!customerid">
              <el-form-item label="客户">
                <el-select-v2 v-model="searchData.customerId" :options="dataList.cmbList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button
          plain
          size="small"
          v-if="
            table.pageData.length &&
            ((checkPermission('CustomerOrderItemApplyGetExport') && !customerid) || (checkPermission('Customer_OrderItemApplyGetExport') && customerid))
          "
          type="primary"
          @click="listExport"
          >导出订单</el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="orderNo" width="200" label="子订单编号" />
          <el-table-column prop="customerOrderNo" width="200" label="主订单编号" />
          <el-table-column prop="prodId" width="100" label="产品ID" />
          <el-table-column prop="prodName" width="180" label="产品名称" />
          <el-table-column prop="customerId" width="100" label="客户ID" v-if="!customerid" />
          <el-table-column prop="customerName" width="180" label="客户名称" v-if="!customerid" />
          <el-table-column width="160" label="产品抵扣模式">
            <template v-slot="scope">
              <span v-if="scope.row.deductionAttribute == 0">资源包抵扣</span>
              <span v-else-if="scope.row.deductionAttribute == 3">记账抵扣</span>
            </template>
          </el-table-column>

          <el-table-column width="120" label="子订单状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.effectStatus == 1">待生效</el-text>
              <el-text v-else-if="scope.row.effectStatus == 2">生效中</el-text>
              <el-text v-else-if="scope.row.effectStatus == 3">已过期</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="startTime" min-width="180" label="服务激活日期" />
          <!-- <el-table-column prop="endTime" width="180" label="服务有效期" /> -->
          <el-table-column min-width="360" label="服务有效期">
            <template v-slot="scope">
              <span>{{ scope.row.startTime }} ~ {{ scope.row.endTime }}</span>
            </template>
          </el-table-column>
          <el-table-column min-width="100" label="签约方式">
            <template v-slot="scope">
              <span v-if="scope.row.signType == 1">双签</span>
              <span v-else-if="scope.row.signType == 2">无合同</span>
            </template>
          </el-table-column>
          <el-table-column min-width="160" label="合同名称">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.contractNames }}</template>
                <span class="table-colum-longtxt">{{ scope.row.contractNames }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column min-width="160" label="合同编号">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.contractNos }}</template>
                <span class="table-colum-longtxt">{{ scope.row.contractNos }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column min-width="120" label="合同审批状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.contractApStatus == 0">待录入</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 1">销管审批</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 2">审批通过</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 3">审批驳回</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 4">无需审批</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="applyName" min-width="160" label="下单人" v-if="!customerid" />
          <el-table-column prop="applyTime" min-width="160" label="下单时间" />
          <!-- <el-table-column width="160" label="下单人所属区域" v-if="!customerid">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optArea }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optArea }}</span>
              </el-tooltip>
            </template>
          </el-table-column> -->
          <el-table-column prop="orderApTime" min-width="160" label="订单审批时间" v-if="!customerid" />
          <el-table-column label="操作" width="220" fixed="right">
            <template v-slot="scope">
              <template v-for="(item, index) in scope.row.operate" :key="item.type">
                <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
              </template>
              <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                <div class="popover-bts">
                  <template v-for="(item, index) in scope.row.operate" :key="item.type">
                    <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                  </template>
                </div>
                <template #reference>
                  <el-button type="text" size="small"
                    >更多<el-icon class="el-icon--right"> <ArrowDown /> </el-icon
                  ></el-button>
                </template>
              </el-popover>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-if="table.emptyShow" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>
    <el-dialog v-model="paymentDialogVisible" title="充值金额" width="35%">
      <el-form :model="paymentForm" ref="paymentRuleFormRef" :rules="paymentRules" class="order-form">
        <el-form-item label="含税充值金额" prop="chargeAmount" label-width="220px">
          <el-input-number v-model="paymentForm.chargeAmount" placeholder="请输入充值金额" :controls="false" :min="0" style="width: 80%" />
        </el-form-item>
        <el-form-item label="" label-width="230px" style="margin: -10px 0 0">
          <el-text class="mx-1 red-text s">注：① 填写的预充值金额为含税价格</el-text>
          <el-text class="mx-1 red-text s" style="margin-left: 27px">
            ② 当您充值并确认收款后，系统会首先扣除该客户当前的信用时长欠费，然后将剩余的金额充值到客户的资金池中</el-text
          >
        </el-form-item>
        <el-form-item label="预计信用还款金额（元）" label-width="220px">
          <el-text>{{ paymentForm.creditArrearsAmount }}</el-text>
        </el-form-item>
        <el-form-item label="预计实际充值金额（元）" label-width="220px">
          <el-text>{{
            paymentForm.chargeAmount - paymentForm.creditArrearsAmount < 0 ? 0 : (paymentForm.chargeAmount * 100 - paymentForm.creditArrearsAmount * 100) / 100
          }}</el-text>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="paymentDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="payOut(paymentRuleFormRef)" :loading="loadingSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog v-model="timeDialogVisible" title="调整服务到期时间" width="35%">
      <el-form :model="timeForm" ref="timeRuleFormRef" :rules="timeRules" class="order-form">
        <el-form-item label="服务到期时间" prop="adjustTime" label-width="220px">
          <el-date-picker v-model="timeForm.adjustTime" type="date" style="width: 80%" value-format="YYYY-MM-DD"></el-date-picker>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="timeDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="timeEdit(timeRuleFormRef)" :loading="loadingSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="梯度重置节点" v-model="dialogGradientVisible" width="20%" @close="dialogGradientVisible = false">
      <el-table :data="gradientTable.pageData">
        <el-table-column prop="node" label="序号" width="120" />
        <el-table-column prop="nodeName" label="梯度重置日期" width="225" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogGradientVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" @click="dialogHistoryVisible = false">关闭</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { GetProductOrderList, AdjustTime, GetGradientNodeList, Recharge, GetOpList } from '@/api/customer'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'
const router = useRoute()
const customerid = router.query.customerid //客户层
defineProps(['dataList'])
const use_Router = useRouter()

const startTime = ref('')
const endTime = ref('')
const applyTime = ref('')
const paymentDialogVisible = ref(false)
const dialogHistoryVisible = ref(false)
const dialogGradientVisible = ref(false)
const timeDialogVisible = ref(false)
let loadingSubmit = ref(false)
const paymentRuleFormRef = ref()
const timeRuleFormRef = ref()
const searchData = reactive({
  applyId: '',
  applyTime1: '',
  applyTime2: '',
  contractName: '',
  contractNo: '',
  customerId: '',
  effectStatus: '',
  endTime1: '',
  endTime2: '',
  optAreaId: '',
  orderItemNo: '',
  orderNo: '',
  prodId: '',
  signType: '',
  startTime1: '',
  startTime2: '',
})

const paymentForm = reactive({
  id: '',
  creditArrearsAmount: '',
  repayAmount: '',
  chargeAmount: '',
})
const paymentRules = reactive({
  chargeAmount: [{ required: true, trigger: 'blur', message: '请填写充值金额' }],
})
const timeForm = reactive({
  itemId: '',
  adjustTime: '',
})
const timeRules = reactive({
  adjustTime: [{ required: true, trigger: 'blur', message: '请选择服务到期时间' }],
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

let historyTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
})
let gradientTable = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
})

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    applyId: '',
    applyTime1: '',
    applyTime2: '',
    contractName: '',
    contractNo: '',
    customerId: '',
    effectStatus: '',
    endTime1: '',
    endTime2: '',
    optAreaId: '',
    orderItemNo: '',
    orderNo: '',
    prodId: '',
    signType: '',
    startTime1: '',
    startTime2: '',
  })
  applyTime.value = ''
  startTime.value = ''
  endTime.value = ''
  searchFuc()
}

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 0:
      searchData.startTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.startTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 1:
      searchData.endTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.endTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.applyTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.applyTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

const payOut = async (paymentRuleFormRef: any) => {
  await paymentRuleFormRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      if (paymentForm.chargeAmount == 0) {
        ElMessage.error('金额不能为0')
        return
      }
      loadingSubmit.value = true
      let data = {
        id: paymentForm.id,
        chargeAmount: paymentForm.chargeAmount,
      }
      const res: any = await Recharge(data)
      loadingSubmit.value = false
      if (res.d.bizCode === 1) {
        paymentDialogVisible.value = false
        getList()
      } else {
        ElMessage.error(res.d.msg)
      }
      paymentForm.chargeAmount = ''
    } else {
      console.log('error submit!', fields)
    }
  })
}
const timeEdit = async (timeRuleFormRef: any) => {
  await timeRuleFormRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      loadingSubmit.value = true
      if (!timeForm.adjustTime.includes('23:59:59')) {
        timeForm.adjustTime += ' 23:59:59'
      }
      const res: any = await AdjustTime(timeForm)
      loadingSubmit.value = false
      if (res.d.bizCode === 1) {
        timeDialogVisible.value = false
        getList()
      } else {
        ElMessage.error(res.d.msg)
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customerChargeOrder/getProductOrderListExport${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.customerId = customerid ? customerid : searchData.customerId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  var res: any = await GetProductOrderList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(1, res.d.data.data, customerid)
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: any }) => {
  switch (name) {
    case '查看主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/customer/order/manage?orderNo=${scope.row.customerOrderNo}&orderType=1`)
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '充值金额':
      paymentForm.id = scope.row.id
      paymentForm.creditArrearsAmount = scope.row.creditArrearsAmount
      paymentDialogVisible.value = true
      break
    case '调整服务到期时间':
      timeForm.itemId = scope.row.id
      timeForm.adjustTime = scope.row.endTime
      timeDialogVisible.value = true
      break
    case '查看梯度重置节点':
      getGradientListData(scope.row.id)
      break
    case '关联充值单':
      let url = `${process.env.VUE_APP_LOCAL}a/pms2/customer/recharge/${customerid ? 'customer/' : ''}manage?orderNo=${scope.row.orderNo}`
      url += customerid ? `&customerid=${customerid}` : ''
      window.open(url)
      break
  }
}

//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await GetOpList({
    refId: id,
    refType: 2,
  })
  if (res.m === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d
  }
}
const getGradientListData = async (id: number) => {
  const res: any = await GetGradientNodeList({
    itemId: id,
  })
  if (res.d.bizCode === 1) {
    dialogGradientVisible.value = true
    gradientTable.pageData = res.d.data.items
  }
}
onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.orderNo = router.query.orderNo && router.query.orderType === '1' ? router.query.orderNo : searchData.orderNo
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>

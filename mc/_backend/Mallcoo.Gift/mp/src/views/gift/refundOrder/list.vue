<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">订单退单查询</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="申请时间：" prop="StartTime">
                <custom-date-time ref="CreateTime" v-model="searchForm" beginKey="StartTime" endKey="EndTime" :useTime="false" :checkTime="true"></custom-date-time>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="退款时间：" prop="RefundStartTime">
                <custom-date-time ref="RefundTime" v-model="searchForm" beginKey="RefundStartTime" endKey="RefundEndTime" :useTime="false" :checkTime="true"></custom-date-time>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="退款单号：" prop="RefundNo">
                <el-input v-model="searchForm.RefundNo" style="width: 240px" placeholder="请输入退款单号" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="库存来源：" prop="GiftType">
                <el-select v-model="searchForm.GiftType" placeholder="全部" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="Mallcoo CRM礼品" value="1" />
                  <el-option label="第三方CRM礼品" value="2" />
                  <el-option label="同步库存礼品" value="3" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="发券状态：" prop="SendCouponStatus">
                <el-select v-model="searchForm.SendCouponStatus" placeholder="全部" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="未发券" value="0" />
                  <el-option label="已发券" value="1" />
                  <el-option label="发券超时" value="2" />
                  <el-option label="部分已发券" value="4" />
                </el-select>
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="手机号：" prop="Mobile">
                <el-input v-model="searchForm.Mobile" style="width: 240px" placeholder="请输入会员手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="状态：" prop="Status">
                <el-select v-model="searchForm.Status" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="退款审核中" :value="10" />
                  <el-option label="取消退款" :value="20" />
                  <el-option label="退款审核驳回" :value="30" />
                  <!-- <el-option label="退款审核成功" :value="40" /> -->
                  <el-option label="退款中" :value="50" />
                  <el-option label="已退款" :value="60" />
                  <el-option label="退款失败" :value="70" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="订单号、会员卡号、礼品名称、手机号" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="扣积分状态：" prop="ReduceFeeStatus">
                <el-select v-model="searchForm.ReduceFeeStatus" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="未扣减" :value="0" />
                  <el-option label="扣减成功" :value="1" />
                  <el-option label="扣减超时" :value="2" />
                  <el-option label="已退还" :value="3" />
                  <el-option label="扣减失败" :value="4" />
                  <el-option label="部分已退还" :value="5" />
                  <el-option label="退还失败" :value="6" />
                </el-select>
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="支付方式：" prop="GiftPayType">
                <el-select v-model="searchForm.GiftPayType" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="全积分支付" :value="0" />
                  <el-option label="混合支付" :value="1" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="订单号：" prop="OrderNo">
                <el-input v-model="searchForm.OrderNo" style="width: 240px" placeholder="订单号" />
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
            <!-- <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button> -->
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="refreshData"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
        <el-button plain type="primary" @click="exportData()"
          ><el-icon><Download /></el-icon>&nbsp;&nbsp;导出</el-button
        >
        <el-button plain type="primary" @click="batchAuditData(1)"
          ><el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量审核通过</el-button
        >
        <el-button plain type="primary" @click="batchAuditData(-1)"
          ><el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量审核驳回</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe @sort-change="handleSortChange" v-loading="tableData.loading" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" :selectable="isRowSelectable" />
          <el-table-column label="订单单号" width="220" prop="OrderNo"></el-table-column>
          <el-table-column label="退单单号" width="270" prop="RefundNo"></el-table-column>
          <el-table-column label="退款内容" width="100">
            <template v-slot="scope">
              <template v-if="scope.row.ExpressType == 0">
                <el-link type="primary" @click="showOrderItem(scope.row)"
                  ><el-icon><Search /></el-icon>查看全部</el-link
                >
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="礼品编号" width="120" prop="GiftID"></el-table-column>
          <el-table-column label="礼品分类" width="150" prop="GiftCategoryName" show-overflow-tooltip></el-table-column>
          <el-table-column label="礼品名称" width="150" prop="GiftName" show-overflow-tooltip></el-table-column>
          <el-table-column label="用户名" width="120" prop="UserName"></el-table-column>
          <el-table-column label="手机号" width="120" prop="Mobile"></el-table-column>
          <el-table-column label="申请时间" width="180" prop="CreateTime"></el-table-column>
          <el-table-column label="退款数量" width="120" prop="Count"></el-table-column>
          <el-table-column label="退款金额(元)" width="120" prop="RefundAmount">
            <template v-slot="scope">
              <template v-if="scope.row.RefundAmount > 0">
                <el-link type="primary" @click="goPayCenter(scope.row)">{{ scope.row.RefundAmount }}</el-link>
              </template>
              <template v-else> 0 </template>
            </template>
          </el-table-column>
          <el-table-column label="退还积分" width="120" prop="RefundBonus"> </el-table-column>
          <el-table-column label="退还时间" width="180" prop="RefundTime">
            <template v-slot="scope">
              <template v-if="scope.row.ReturnBonusStatus != 3 || scope.row.RefundTime == null"> -- </template>
              <template v-else>
                {{ scope.row.RefundTime }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="支付渠道" width="180" prop="PayType">
            <template v-slot="scope">
              <template v-if="scope.row.PayType == 0 || scope.row.PayType == null"> -- </template>
              <template v-else>
                {{ scope.row.PayTypeName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="退款原因" width="180" prop="RefundReason"> </el-table-column>
          <el-table-column label="退款方式" width="180" prop="RefundOrderTypeName"> </el-table-column>
          <el-table-column label="状态" width="120" prop="StatusName" fixed="right" align="center"> </el-table-column>
          <el-table-column fixed="right" label="操作" width="100" align="center">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="showLog(scope.row)">
                <el-icon><View /></el-icon>&nbsp;&nbsp;查看日志
              </el-button>
              <br />
              <template v-if="scope.row.Status == 10">
                <el-button link type="primary" size="small" @click="auditData(scope.row, 1)">
                  <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;审核通过
                </el-button>
                <br />
                <el-button link type="primary" size="small" @click="auditData(scope.row, -1)">
                  <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;审核驳回
                </el-button>
                <br />
              </template>
              <template v-else-if="scope.row.Status == 70 || scope.row.Status == 50">
                <el-button link type="primary" size="small" @click="mark(scope.row)">
                  <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;标记
                </el-button>
                <br />
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--修改权重-->
      <el-dialog v-model="IsShowLog" title="日志详情" width="60%">
        <el-table :data="logData" stripe>
          <el-table-column prop="OperationDesc" label="说明" />
          <el-table-column prop="OperatorId" label="操作人ID" width="180" />
          <el-table-column prop="Operator" label="操作人姓名" width="180" />
          <el-table-column prop="CreateTime" label="时间" width="180" />
        </el-table>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowLog = !IsShowLog">取消</el-button>
          </span>
        </template>
      </el-dialog>
      <!--券信息-->
      <el-dialog v-model="IsShowOrder" title="券信息" width="60%" v-if="IsShowOrder">
        <el-tabs v-model="orderItemActive" class="demo-tabs">
          <el-tab-pane :label="`订单项:${item.OrderItemNo || item.ID}`" :name="index" v-for="(item, index) in orderItemData" :key="item.ID" :value="item.ID">
            <el-table :data="item.CouponList" stripe>
              <el-table-column prop="TypeStr" label="券类型" />
              <el-table-column prop="Name" label="券名称" width="180" />
              <el-table-column prop="UseStateStr" label="状态" width="180" />
              <el-table-column label="发券状态" width="180">
                <template v-slot="scope"> 发券成功 </template>
              </el-table-column>
            </el-table>
          </el-tab-pane>
        </el-tabs>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowOrder = !IsShowOrder">取消</el-button>
          </span>
        </template>
      </el-dialog>
      <!--修改金额-->
      <el-dialog v-model="IsShowMarkStatus" title="提示" width="800px" v-if="IsShowMarkStatus">
        <el-form ref="showMarkStatusFormDataRef" :model="markStatusForm" label-width="100px">
          <el-form-item label="处理方式：" prop="OperationDesc" :rules="[{ required: true, message: '请填写处理方式', trigger: 'blur' }]">
            <el-input v-model="markStatusForm.OperationDesc" style="width: 500px" :rows="4" type="textarea" />
          </el-form-item>
          <el-form-item label="退款时间：" prop="RefundTime" :rules="[{ required: true, message: '请选择退款时间', trigger: 'blur' }]">
            <el-date-picker v-model="markStatusForm.RefundTime" type="datetime" placeholder="退款时间" value-format="YYYY-MM-DD HH:mm:ss" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowMarkStatus = !IsShowMarkStatus">取消</el-button>
            <el-button type="primary" @click="doMark(showMarkStatusFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, h, createApp } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElDialog, ElInput } from 'element-plus'
import { getRefundOrderPageList, getLogsByOrderId, getOrderItem, refundRecordExport, auditRefund, markStatus } from '@/api/refundOrder'
import customDateTime from '@/components/customDateTime/index.vue'
import config from '@/utils/config'
import store from '@/store'
import moment from 'moment'
interface Category {
  ID: string | number
  Name: string
}
const components = {
  customDateTime,
}
const route = useRoute()
const changeRankFormDataRef = ref<FormInstance>()
const changeStockFormDataRef = ref<FormInstance>()
const changeBonusFormDataRef = ref<FormInstance>()
const changePayMoneyFormDataRef = ref<FormInstance>()
const showMarkStatusFormDataRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
const optionsReception = ref([])
let categorys: any = ref<Category[]>([])
let IsShowLog = ref(false)
let IsShowOrder = ref(false)
let IsShowMarkStatus = ref(false)
let orderItemActive: any = ref<Number>(undefined)
const end = new Date()
const start = new Date()
end.setTime(end.getTime())
start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)

const endStr = moment(end).format('YYYY-MM-DD')

const startStr = moment(start).format('YYYY-MM-DD')
const searchForm = reactive({
  StartTime: startStr, // 或者null
  EndTime: endStr, // 或者null
  SendCouponStatus: '',
  OrderStatus: '',
  ReduceFeeStatus: '',
  SortBy: '',
  SortDirection: '',
  RefundNo: '',
  PayType: '',
  Keyword: '',
  CateName: '',
  Status: '',
  IsMPGift: '',
  GiftCategoryID: '',
  OrderNo: '',
  Mobile: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})

let logData = reactive([])

let orderItemData: any = reactive([])

const markStatusForm = reactive({
  ID: 0, // 或者null
  MallID: mallId, // 或者null
  OperationDesc: '',
  RefundTime: undefined,
})
const mark = (row:any) => {

  Object.assign(markStatusForm,{
    ID: row.ID, // 或者null
    MallID: mallId, // 或者null
    OperationDesc: '',
    RefundTime: undefined,
  })

  IsShowMarkStatus.value = true
}
const doMark= async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      let res: any = await markStatus({ ...markStatusForm})
      if (res.m == 1) {
        getData()
        IsShowMarkStatus.value = false
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
//获取列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getRefundOrderPageList({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    Object.assign(tableData, {
      data: result,
      totalCount: res.c ? res.c : 0,
      loading: false,
    })
    batchIds.value = []
  } else {
    ElMessage.error(res.e || '操作失败')
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
      loading: false,
    })
    batchIds.value = []
  }
}
const exportData = async () => {
  const res: any = await refundRecordExport({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m) {
    goExportExcelList('已成功加入下载列表', '', 3000, () => {
      window.open(`${config.baseUrl}/Export/ExportExcelList?mallID=${mallId}&groupID=6`)
    })
  } else {
    ElMessage.error(res.e || '操作失败')
  }
}
// 显示 MessageBox 并设置自动关闭
const goExportExcelList = (message: any, title: any, duration: any, callback: Function) => {
  ElMessage({
    message: message,
    type: 'success',
  })

  // 设置定时器，在指定的 duration 时间后调用实例的 close 方法关闭对话框
  setTimeout(() => {
    callback()
  }, duration)
}
//点击查询
const submitForm = () => {
  getData()
}

//刷新
const refreshData = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
  getData()
}
//排序
const handleSortChange = (data: any) => {
  var prop = data.prop
  var order = data.order
  if (order == 'descending') {
    order = 'desc'
  } else if (order == 'ascending') {
    order = 'asc'
  }
  searchForm.SortBy = prop
  searchForm.SortDirection = order
  tableData.pageIndex = 1
  tableData.pageSize = 10
  getData()
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}
//获取状态的样式
const getStatusExtCss = (statusExt: number) => {
  if (statusExt == 0) {
    return 'label-warning'
  } else if (statusExt > 0) {
    return 'label-success'
  } else {
    return 'label-danger'
  }
}

const showLog = async (row: any) => {
  const res: any = await getLogsByOrderId({
    MallID: mallId,
    ID: row.ID,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    logData = result
  } else {
    logData = []
  }
  IsShowLog.value = true
}

const showOrderItem = async (row: any) => {
  const res: any = await getOrderItem({
    MallID: mallId,
    RefundId: row.ID,
  })
  if (res.m === 1) {
    var result = res.d ? res.d : []
    orderItemData = result
    orderItemActive.value = 0
  } else {
    orderItemData.value = []
  }
  console.log(orderItemData, 'orderItemData')
  IsShowOrder.value = true
}

const isRowSelectable = (row: any, index: number) => {
  // 根据行数据的状态判断是否可被选中
  // 例如，如果某个字段为 'disabled'，则不可选
  return row.Status == 10
}
const auditData = (row: any, status: number) => {
  var message = ''
  if (status == 1) {
    if (row.ExpressType == 0) {
      message = '确认审核通过并为用户退款么?'
    } else if (row.ExpressType == 1) {
      message = '确定已收到用户退货并为用户处理退款么？请谨慎操作，否则可能造成损失。'
    }
    if (!message) {
      ElMessage.error('参数异常')
      return
    }
    ElMessageBox.confirm(message, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
      .then(async () => {
        let res: any = await auditRefund({ MallID: mallId, ID: row.ID, Status: status })
        if (res.m == 1) {
          ElMessage.success('操作成功')
          getData()
        } else {
          ElMessage.error(res.e || '网络异常，请稍后重试')
        }
      })
      .catch(() => {})
  } else if (status == -1) {
    ElMessageBox.prompt('驳回原因', '退款申请驳回', {
      confirmButtonText: '提交',
      cancelButtonText: '关闭',
      inputErrorMessage: '请输入驳回原因',
    })
      .then(async ({ value }) => {
        if (!value) {
          ElMessage.success('请填写驳回原因')
          return
        }
        let res: any = await auditRefund({ MallID: mallId, ID: row.ID, Status: status, OperationDesc: value })
        if (res.m == 1) {
          ElMessage.success('操作成功')
          getData()
        } else {
          ElMessage.error(res.e || '网络异常，请稍后重试')
        }
      })
      .catch(() => {})
  } else {
    ElMessage.error('参数异常')
  }
}
let batchIds = ref([])
const handleSelectionChange = (val: any) => {
  batchIds.value = val.map((item: any) => item.ID)
  console.log(batchIds.value)
}
const batchAuditData = (status: number) => {
  if (batchIds.value && batchIds.value.length > 0) {
    if (status == 1) {
      var message = '确认审核通过并为用户退款么？如果订单已发货，请确保已收到用户退货?'
      if (!message) {
        ElMessage.error('参数异常')
        return
      }
      ElMessageBox.confirm(message, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          let res: any = await batchAuditRefund({ MallID: mallId, IDs: batchIds.value, Status: status })
          if (res.m == 1) {
            ElMessage.success('操作成功')
            getData()
          } else {
            ElMessage.error(res.e || '网络异常，请稍后重试')
          }
        })
        .catch(() => {})
    } else if (status == -1) {
      ElMessageBox.prompt('驳回原因', '退款申请驳回', {
        confirmButtonText: '提交',
        cancelButtonText: '关闭',
        inputErrorMessage: '请输入驳回原因',
      })
        .then(async ({ value }) => {
          if (!value) {
            ElMessage.success('请填写驳回原因')
            return
          }
          let res: any = await batchAuditRefund({ MallID: mallId, IDs: batchIds.value, Status: status, OperationDesc: value })
          if (res.m == 1) {
            ElMessage.success('操作成功')
            getData()
          } else {
            ElMessage.error(res.e || '网络异常，请稍后重试')
          }
        })
        .catch(() => {})
    } else {
      ElMessage.error('参数异常')
    }
  } else {
    ElMessage.error('请选择需要批量操作的退单')
  }
}
const goPayCenter = (row: any) => {
  window.open(`${config.pay_mp_baseUrl}/RefundOrder/List/?MallId=${mallId}&groupID=3&orderno=${row.OrderNo}`, '_blank')
}
onMounted(async () => {
  try {
    if(route.query.refundOrderStatus){
      Object.assign(searchForm, {
          OrderNo: route.query.orderNo || '',
          Status:parseInt(route.query.refundOrderStatus?.toString()??"")
        })
    }else{
      Object.assign(searchForm, {
        OrderNo: route.query.orderNo || '',
     })
    }
  } catch (error) {
        Object.assign(searchForm, {
        OrderNo: route.query.orderNo || '',
     })
  }

  getData()
})
</script>
<style lang="scss" scoped>
.label-info {
  background-color: #5bc0de;
}
.label-warning {
  background-color: #f0ad4e;
}
.label-danger {
  background-color: #dfba49;
}
.label-success {
  background-color: #5cb85c;
}
</style>

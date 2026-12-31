<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>专用金订单列表</h1>
      </div>
      <div class="mg-tabcon-box">
        <div class="mg-search-box">
          <el-form ref="searchFormRef" label-width="120px"  :model="listHeaders">
            <el-row :gutter="24">
              <el-col :span="6">
                <el-form-item label="订单编号" prop="orderNo">
                  <el-input class="wd-120" v-model="listHeaders.orderNo" placeholder="订单编号" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金模板名称" prop="templateName">
                  <el-input class="wd-120" v-model="listHeaders.templateName" clearable placeholder="专用金模板名称" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金模板ID" prop="templateId">
                  <el-input class="wd-120" type="number" v-model="listHeaders.templateId" clearable placeholder="专用金模板ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="支付宝钱包ID" prop="walletTemplateId">
                  <el-input class="wd-120" v-model="listHeaders.walletTemplateId" clearable placeholder="支付宝钱包ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金账号" prop="accountNo">
                  <el-input class="wd-120" v-model="listHeaders.accountNo" clearable placeholder="专用金账号" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="用户ID" prop="userId">
                  <el-input class="wd-120" type="number" v-model="listHeaders.userId" clearable placeholder="用户ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="手机号" prop="mobile">
                  <el-input class="wd-120" v-model="listHeaders.mobile" clearable placeholder="手机号" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态" prop="orderStatus">
                  <el-select v-model="listHeaders.orderStatus" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option v-for="item in orderStatusArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="订单类型" prop="orderType">
                  <el-select v-model="listHeaders.orderType" style="width: 100%" clearable placeholder="请选择订单类型">
                    <el-option v-for="item in orderTypeArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="服务模式" prop="serviceType">
                  <el-select v-model="listHeaders.serviceType" style="width: 100%" clearable placeholder="请选择服务模式">
                    <el-option v-for="item in serviceTypeArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金分类" prop="categoryId">
                  <el-select v-model="listHeaders.categoryId" class="wd-320" style="max-width: 100%" clearable placeholder="请选择专用金分类">
                    <el-option v-for="item in categoryList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="充值奖励" prop="payBonusSendStatus">
                  <el-select v-model="listHeaders.payBonusSendStatus" style="width: 100%" clearable placeholder="请选择充值奖励">
                    <el-option v-for="item in payBonusSendStatusArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付时间">
                  <!-- <el-date-picker
                    v-model="payTime"
                    type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    date-format="YYYY/MM/DD ddd"
                    time-format="A hh:mm:ss"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    @change="payTimePickHandle"
                  /> -->
                  <el-date-picker
                    v-model="payTime"
                    type="datetimerange"
                    range-separator="~"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    format="YYYY/MM/DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    @change="payTimePickHandle"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button  :icon="Search" type="primary" plain round @click="handleSearch">查询</el-button>
              <el-button  icon="RefreshLeft" round type="primary" plain @click="handleReset(searchFormRef)">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button  icon="Download"  type="primary" @click="handleExport()">导出</el-button>
          <el-button  icon="Refresh"  type="primary" @click="refresh()">刷新</el-button>
          <el-button   v-if="checkPermission('CancelCard')" type="primary" @click="showCardInvalideDialog">实体卡作废</el-button>
          <el-button   v-if="checkPermission('CancelCard')" type="primary" @click="cardInvalideListhandler">卡作废记录列表</el-button>
        </div>
        <div class="mg-result-box">
          <el-table :data="listTable.data" ref="multipleTable" stripe highlight-current-row>
            <el-table-column label="订单编号" width="220" prop="orderNo"></el-table-column>
            <el-table-column label="专用金账号" width="250" prop="accountNo"></el-table-column>
            <el-table-column label="支付宝钱包ID" width="250" prop="walletTemplateId" />
            <el-table-column label="专用金模板名称" width="180" prop="templateName"> </el-table-column>
            <el-table-column label="专用金模板编号" width="180" prop="templateId"></el-table-column>
            <el-table-column label="专用金分类" width="180" prop="categoryName"></el-table-column>
            <el-table-column label="用户ID" width="180" prop="userId"></el-table-column>
            <el-table-column label="手机号" width="180" prop="mobile"></el-table-column>
            <el-table-column label="订单类型" width="180" prop="orderTypeDesc"></el-table-column>
            <el-table-column label="服务模式" width="180" prop="serviceTypeDesc"></el-table-column>
            <el-table-column label="适用范围" width="180" >
              <template v-slot="scope">
                全集团通用
              </template>
            </el-table-column>
            <el-table-column label="充值所在项目" width="180" prop="mallName"></el-table-column>
            <el-table-column label="充值金额（元）" width="180" prop="amount"></el-table-column>
            <el-table-column label="下单时间" width="180" prop="createTime"></el-table-column>
            <el-table-column label="支付时间" width="180" prop="payTime"> </el-table-column>
            <el-table-column label="支付渠道" width="180" prop="payTypeDesc"></el-table-column>
            <el-table-column label="充值奖励" width="110" prop="payBonusSendStatusDesc"></el-table-column>
            <el-table-column label="状态" width="110" prop="orderStatusDesc"></el-table-column>

            <el-table-column fixed="right" min-width="180" label="操作">
              <template v-slot="scope">
                <el-button type="primary" link  @click="toFundInfoDetail(scope.row.accountNo)" v-if="scope.row.orderStatus == 5 || scope.row.orderStatus == 6 || scope.row.orderStatus == 7 || scope.row.orderStatus == 8"
                  >专用金明细</el-button
                >
                <el-button
                  type="primary"
                  link
                  
                  @click="toPaybonus(scope.row.id)"
                  v-if="scope.row.serviceType != 2 && (scope.row.orderStatus == 5 || scope.row.orderStatus == 6 || scope.row.orderStatus == 7 || scope.row.orderStatus == 8)"
                  >查看奖励</el-button
                >
                <el-button type="primary" link  @click="handleRefund(scope.row.id)" v-if="scope.row.orderStatus == 5 && scope.row.serviceType != 2">强制退款</el-button>
                <el-button type="primary" link  @click="getLogs(scope.row.id)">查看日志</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="listTable.totalCount > 0" v-model:page="listTable.pageIndex" v-model:limit="listTable.pageSize" :total="listTable.totalCount" @pagination="doPagination" />
        </div>
      </div>

      <!-- 订单日志弹窗 -->
      <el-dialog align-center title="订单日志" v-model="dialogFormVisible" width="70%">
        <el-table :data="logList" ref="multipleTable" stripe height="500" highlight-current-row>
          <el-table-column prop="createTime" label="时间" width="220"></el-table-column>
          <el-table-column prop="creatorId" label="操作人(UID)" width="100"></el-table-column>
          <el-table-column prop="creator" label="操作人(名称)" width="120" show-overflow-tooltip></el-table-column>
          <el-table-column prop="info" label="说明"></el-table-column>
        </el-table>
        <template #footer>
          <div class="dialog-footer">
            <el-button @click="dialogFormVisible = false">关闭</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
  </div>
  <el-dialog center :title="dialogObj.title" v-model="dialogObj.show" width="50%">
    <el-form v-if="dialogObj.title === '实体卡作废'" ref="ruleFormRef" :model="dialogObj.data" :rules="rules">
      <el-form-item prop="text">
        <el-input type="number" placeholder="请输入实体卡卡号" v-model="dialogObj.data.text"></el-input>
      </el-form-item>
    </el-form>
    <el-row v-else justify="center">
      <el-col :span="24"> <el-button style="width: 100%"  link>以下实体卡号将作废处理，作废后不可恢复，请谨慎操作</el-button> </el-col>
      <el-col :span="24">
        <el-button style="width: 100%; font-weight: 700; font-size: 32px" type="warning" link>{{ dialogObj.data.text }}</el-button>
      </el-col>
    </el-row>
    <template #footer>
      <el-button type="primary" :disabled="dialogObj.data.text === ''" @click="cardInvalideHandler(ruleFormRef)">确定作废</el-button>
      <el-button @click="dialogObj.show = false">取消</el-button>
    </template>
  </el-dialog>
  <el-dialog center title="卡作废记录列表" v-model="cardInvalideHeaders.show" width="70%">
    <el-form>
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item prop="fundCardNo" label="实体卡卡号：">
            <el-input type="number" placeholder="请输入实体卡卡号" v-model="cardInvalideHeaders.fundCardNo"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item prop="fundCardNo" label="操作人：">
            <el-input placeholder="请输入操作人：" v-model="cardInvalideHeaders.updator"></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button :icon="Search" type="primary" @click="cardInvalideBtns('search')">查询</el-button>
        <el-button :icon="Download" type="primary" @click="cardInvalideBtns('export')">导出</el-button>
      </el-form-item>
      <el-form-item>
        <el-table :data="cardInvalideList.data" ref="multipleTable" stripe highlight-current-row>
          <el-table-column label="编号" width="220" prop="recordNo"></el-table-column>
          <el-table-column label="作废卡号" width="220" prop="fundCardNo"></el-table-column>
          <el-table-column label="操作人" width="180" prop="updator"> </el-table-column>
          <el-table-column label="操作时间" width="180" prop="updateTime"></el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item>
        <pagination v-show="cardInvalideList.totalCount > 0" v-model:page="cardInvalideList.pageIndex" v-model:limit="cardInvalideList.pageSize" :total="cardInvalideList.totalCount" @pagination="doPagination2" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="cardInvalideHeaders.show = false">取消</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import { Search, Download } from '@element-plus/icons-vue'
import type { FormInstance, Action } from 'element-plus'
const route = useRoute()
const use_Router = useRouter()
const mallId = ref(route.query.mallID || 0)
const groupId = ref(route.query.mgroupID || 0)
const searchFormRef = ref<FormInstance>()
const ruleFormRef = ref<FormInstance>()
const dialogObj = ref<any>({
  show: false,
  type: 'card',
  title: '实体卡作废',
  data: { text: '' },
})
const orderStatusArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '待支付' },
  { id: 3, name: '已取消' },
  { id: 4, name: '充值中' },
  { id: 5, name: '已充值' },
  { id: 6, name: '退款中' },
  { id: 7, name: '已退款' },
  { id: 8, name: '退款失败' },
  { id: 99, name: '流程处理失败' },
])
const orderTypeArr = ref([
  { id: 0, name: '全部' },
  // { id: 1, name: '草稿' },
  { id: 2, name: '充值（首次）' },
  { id: 3, name: '充值' },
])
const serviceTypeArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '用户直充' },
  { id: 2, name: '商户代充' },
])
const payBonusSendStatusArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '待发放' },
  { id: 2, name: '发放中' },
  { id: 3, name: '已发放' },
  { id: 4, name: '已作废' },
])

let payTime = ref<any>([])
const dialogFormVisible = ref(false)
//订单列表
let listTable = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
//日志列表集合
let logList = ref<any>([])
//查询条件
let listHeaders = ref<any>({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  groupId:groupId.value,
  orderNo: '',
  accountNo: '',
  templateName: '',
  templateId: '',
  userId: '',
  mobile: '',
  orderStatus: '',
  orderType: '',
  serviceType: '',
  categoryId: '',
  payBonusSendStatus: '',
  startPayTime: '',
  endPayTime: '',
  walletTemplateId: '',
})
//分类列表
const categoryHeaders = ref<any>({
  bizStatus: 0,
  mallId: mallId.value,
  groupId:groupId.value,
  pageIndex: 1,
  pageSize: 1000,
})
//实体卡作废列表弹框相关
const cardInvalideHeaders = ref<any>({
  updator: '',
  fundCardNo: '',
  mallId: mallId.value,
  groupId: groupId.value,
  pageIndex: 1,
  pageSize: 10,
  show: false,
  recordNo: '',
})
const cardInvalideList = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
})

onMounted(() => {
  listHeaders.value.accountNo = route.query.accountNo
  listHeaders.value.orderNo = route.query.orderNo
  getList()
  getCategoryList()
})

//获取分类列表
const categoryList = ref<any>([])
async function getCategoryList() {
  const res: any = await getCategoryListAPI(categoryHeaders.value)
  if (res?.bizCode === 1) {
    categoryList.value = res.data.data
  }
}
//刷新
async function refresh(pageIndex = 1) {
  listHeaders.value.pageIndex = pageIndex
  getList()
}

//获取订单列表
async function getList() {
  const res: any = await getOrderList(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  }
}

//获取订单日志
async function getLogs(id: number) {
  logList.value = []

  const res: any = await getOrderLogs({
    id: id,
    mallId: mallId.value,
    groupId: groupId.value,
  })
  if (res?.bizCode === 1) {
    logList.value = res.data
    dialogFormVisible.value = true
  } else {
    dialogFormVisible.value = false
    ElMessage.error(res?.msg || '获取失败！')
  }
}

//强制退款
async function handleRefund(id: number) {
  ElMessageBox.confirm('确定此订单强制退款么？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '再想想',
    type: 'warning',
  })
    .then(async () => {
      //点击确认
      const res: any = await refund({
        id,
        mallId: mallId.value,
        groupId: groupId.value,
      })
      if (res?.bizCode === 1) {
        ElMessage.success('强制退款提交成功')
        getList()
      } else if (res.bizCode === 1057) {
        ElMessageBox({
          title: '提示',
          dangerouslyUseHTMLString: true,
          message: `确定此订单强制退款么?<strong><div style='color:#e6a23c'>剩余可退金额:${res.data}元</div></strong>`,
          type: 'warning',
          callback: async (Action: any) => {
            if (Action === 'confirm') {
              const res1: any = await refund({
                id,
                forceRefund: true,
                mallId: mallId.value,
                groupId: groupId.value,
              })
              if (res1?.bizCode === 1) {
                ElMessage.success('强制退款提交成功')
                getList()
              }
            }
          },
        })
      }
    })
    .catch((action: Action) => {
      //关闭弹框ation ==='cancel' 或者点击x关闭
    })
}

//导出
async function handleExport() {
  const res: any = await downloadOrderList({
    pageIndex: listHeaders.value.pageIndex,
    pageSize: listHeaders.value.pageSize,
    ...listHeaders.value,
  })
  let tipsObj = { type: 'success', text: '' }
  if (res?.bizCode === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?'
  } else if (res?.bizCode === 2000) {
    tipsObj = { type: 'error', text: res?.msg || '任务生成成功, 是否前往下载中心?' }
  } else {
    ElMessage.error(res?.msg || '导出失败，请重试！')
    return
  }
  ElMessageBox({
    title: '提示',
    message: tipsObj.text,
    type: tipsObj.type === 'error' ? 'error' : 'success',
    showCancelButton: true,
    center: true,
  }).then(() => {
    // 跳转到下载中心
    var url = `${config.local}/a/home/export/list?mgroupID=${groupId.value}`
    window.open(url)
    console.log('跳转到下载中心')
  })
}
function handleSearch() {
  listHeaders.value.pageIndex = 1
  listTable.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
async function handleReset(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
  handleSearch()
}
//专用金明细-跳转
function toFundInfoDetail(accountNo: any) {
  use_Router.push({
    name: 'alipayfund-group-userFundInfoList',
    query: {
      mallID: mallId.value,
      mgroupID:groupId.value,
      accountNo: accountNo,
    },
  })
}
//查看奖励-跳转
function toPaybonus(id: any) {
  use_Router.push({
    name: 'alipayfund-group-orderDetail',
    query: {
      mallID: mallId.value,
      mgroupID:groupId.value,
      id: id,
    },
  })
}

//时间选择
function payTimePickHandle(res: any) {
  listHeaders.value.startPayTime = (res && res[0]) || ''
  listHeaders.value.endPayTime = (res && res[1]) || ''
}

const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getList()
}
const doPagination2 = (e: any) => {
  cardInvalideHeaders.value.pageIndex = e.page
  cardInvalideHeaders.value.pageSize = e.limit
  getCardInvalideList()
}
/**
 * 实体卡作废
 */
const cardInvalideHandler = async (formEl: FormInstance | undefined) => {
  if (dialogObj.value.title === '确认作废') {
    const res: any = await alipayEntryCardCancelAPI({
      mallId: mallId.value,
      recordNo: dialogObj.value.data.text,
      groupId: groupId.value,
    })
    if (res?.bizCode === 1) {
      ElMessage.success('实体卡作废成功')
      dialogObj.value.show = false
      dialogObj.value.data.text = ''
    }
  } else {
    if (!formEl) return
    formEl.validate(async (valid: any) => {
      if (valid) {
        dialogObj.value.title = '确认作废'
      } else {
        // ElMessage.error('卡号填写错误')
      }
    })
  }
}
const showCardInvalideDialog = () => {
  dialogObj.value.show = true
  ruleFormRef.value?.clearValidate()
  dialogObj.value.title = '实体卡作废'
  dialogObj.value.data.text = ''
}
//实体卡作废列表
const cardInvalideListhandler = () => {
  cardInvalideHeaders.value.show = true
  getCardInvalideList()
}

const getCardInvalideList = async () => {
  const res: any = await alipayGetCancelRecordListAPI(cardInvalideHeaders.value)
  if (res?.bizCode === 1) {
    const result = res.data
    cardInvalideList.value = res.data
  }
}
const cardInvalideBtns = async (type: string) => {
  if (type === 'search') {
    //查询
    cardInvalideList.value = {
      data: [],
      pageIndex: 1,
      pageSize: 10,
      totalCount: 0,
      totalPage: 0,
    }
    getCardInvalideList()
  } else {
    // 导出
    const res: any = await alipaydownloadCancelCardRecordListAPI({
      pageIndex: cardInvalideList.value.pageIndex,
      pageSize: cardInvalideList.value.pageSize,
      ...cardInvalideHeaders.value,
    })
    if (res?.bizCode === 1) {
      ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'success',
      })
        .then(() => {
          // 跳转到下载中心
          var url = `${config.local}a/home/export/list?mgroupID=${groupId.value}`
          window.open(url)
        })
        .catch(() => {})
    }
  }
}
const validatePass = async (rule: any, value: any, callback: any) => {
  if (isNullOrEmpty(value)) {
    return callback(new Error('卡号不能为空'))
  } else {
    const res: any = await alipayCheckEntryCardStatusAPI({ certNo: value, mallId: mallId.value,  groupId: groupId.value,
    })
    if (res?.bizCode === 1) {
      cardInvalideHeaders.value.recordNo = res.data
      callback()
    } else {
      callback(new Error(res?.msg || '实体卡填写错误，请重新填写'))
    }
  }
}
const rules = reactive<FormRules<typeof dialogObj.value.data>>({
  text: [
    { required: true, message: '请输入卡号', trigger: 'blur' },
    { validator: validatePass, trigger: 'blur' },
  ],
})
</script>
<style lang="scss" scoped></style>

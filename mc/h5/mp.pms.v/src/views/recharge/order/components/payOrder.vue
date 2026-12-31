<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.orderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="签约方式">
                <el-select v-model="searchData.signType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="双签"></el-option>
                  <el-option :value="2" label="无合同"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="支付时间">
                <el-date-picker
                  v-model="payTime"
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
            <el-col :span="8">
              <el-form-item label="甲方合同主体">
                <el-select v-model="searchData.partyFirstId" style="width: 80%" filterable clearable placeholder="请选择">
                  <el-option v-for="item in dataList.partyFirstList" :key="item.PartyFirstID" :value="item.PartyFirstID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="乙方合同主体">
                <el-select v-model="searchData.partySecondId" style="width: 80%" filterable clearable placeholder="请选择">
                  <el-option v-for="item in dataList.partySecondList" :key="item.PartySecondID" :value="item.PartySecondID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户运营经理">
                <el-select-v2 v-model="searchData.custManagerId" :options="dataList.cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="合同编号">
                <el-input v-model="searchData.contractNo" style="width: 80%" placeholder="请输入合同编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="合同名称">
                <el-input v-model="searchData.contractName" style="width: 80%" placeholder="请输入合同名称" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="下单人">
                <el-select-v2 v-model="searchData.applyId" :options="dataList.cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="下单时间">
                <el-date-picker
                  v-model="applyTime"
                  @change="onDatePick($event, 0)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="!mallid">
              <el-form-item label="合同审批状态">
                <el-select v-model="searchData.contractApStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="0" label="待录入"></el-option>
                  <el-option :value="1" label="销管审核"></el-option>
                  <el-option :value="2" label="审批通过"></el-option>
                  <el-option :value="3" label="审批驳回"></el-option>
                  <!-- <el-option value="4" label="无需审批"></el-option> -->
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="!mallid">
              <el-form-item label="审批通过时间">
                <el-date-picker
                  v-model="approveTime"
                  @change="onDatePick($event, 1)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-if="!mallid">
            <el-col :span="8">
              <el-form-item label="客户主责区域">
                <el-select v-model="searchData.signAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.signAreaList" :key="item.SignAreaID" :value="item.SignAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户运营区域">
                <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单交易状态">
                <el-select v-model="searchData.orderPayStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="待支付"></el-option>
                  <el-option :value="2" label="交易成功"></el-option>
                  <el-option :value="3" label="交易取消"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-if="!mallid">
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单审核状态">
                <el-select v-model="searchData.orderApStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="0" label="待提交"></el-option>
                  <el-option :value="1" label="销管审核"></el-option>
                  <el-option :value="2" label="审批通过"></el-option>
                  <el-option :value="3" label="审批驳回"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目使用环境">
                <el-select v-model="searchData.mallEntType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="正式"></el-option>
                  <el-option :value="2" label="测试"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
            <el-button size="small" round @click="resetSearch">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain size="small" type="primary" v-if="checkPermission('CheckPmsChargeOrderSave') && !mallid" @click="apply">申请开通</el-button>
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('CheckPmsChargeOrderExport')" type="primary" @click="listExport"
          >导出订单</el-button
        >
        <el-button plain size="small" v-if="table.extensions.waitApCount > 0 && !mallid" type="primary" @click="waitApClick"
          >待销管审批订单数<span class="box-number">({{ table.extensions.waitApCount }})</span></el-button
        >
        <el-button plain size="small" v-if="table.extensions.contractWaitApCount > 0 && !mallid" type="primary" @click="waitContractApClick"
          >合同待销管审批订单数<span class="box-number">({{ table.extensions.contractWaitApCount }})</span></el-button
        >
        <el-button plain size="small" v-if="table.extensions.contractWaitPostCount > 0 && !mallid" type="primary" @click="contractWait"
          >无合同待录入订单数<span class="box-number">({{ table.extensions.contractWaitPostCount }})</span></el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="orderNo" width="200" label="主订单编号" />
          <el-table-column width="100" label="签约方式">
            <template v-slot="scope">
              <span v-if="scope.row.signType == 1">双签</span>
              <span v-else-if="scope.row.signType == 2">无合同</span>
            </template>
          </el-table-column>
          <el-table-column prop="mallId" width="100" label="项目ID" v-if="!mallid" />
          <el-table-column prop="mallName" width="180" label="项目名称" v-if="!mallid" />
          <el-table-column width="160" label="项目使用环境" v-if="!mallid">
            <template v-slot="scope">
              <span v-if="scope.row.mallEntType == 1">正式</span>
              <span v-else-if="scope.row.mallEntType == 2">测试</span>
            </template>
          </el-table-column>
          <el-table-column width="120" label="订单审批状态" v-if="!mallid">
            <template v-slot="scope">
              <el-text v-if="scope.row.orderApStatus == 0">待提交</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 1">销管审批</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 2">审批通过</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 3">审批驳回</el-text>
            </template>
          </el-table-column>
          <el-table-column width="120" label="订单交易状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.payStatus == 1">待支付</el-text>
              <el-text v-else-if="scope.row.payStatus == 2">交易成功</el-text>
              <el-text v-else-if="scope.row.payStatus == 3">交易取消</el-text>
            </template>
          </el-table-column>
          <el-table-column width="120" label="支付方式">
            <template v-slot="scope">
              <el-text v-if="scope.row.payType == 1">线下打款</el-text>
            </template>
          </el-table-column>
          <el-table-column width="160" label="合同编号">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.contractNos }}</template>
                <span class="table-colum-longtxt">{{ scope.row.contractNos }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="合同名称">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.contractNames }}</template>
                <span class="table-colum-longtxt">{{ scope.row.contractNames }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="120" label="合同审批状态" v-if="!mallid">
            <template v-slot="scope">
              <el-text v-if="scope.row.contractApStatus == 0">待录入</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 1">销管审批</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 2">审批通过</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 3">审批驳回</el-text>
              <!-- <el-text v-else-if="scope.row.contractApStatus == 4" type="info">无需审批</el-text> -->
            </template>
          </el-table-column>
          <el-table-column width="160" label="甲方合同主体">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.partyFirsts }}</template>
                <span class="table-colum-longtxt">{{ scope.row.partyFirsts }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="乙方合同主体">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.partySeconds }}</template>
                <span class="table-colum-longtxt">{{ scope.row.partySeconds }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="totalAmount" width="160" label="订单总额(元)" />
          <el-table-column width="160" label="客户主责区域" v-if="!mallid">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.signAreas }}</template>
                <span class="table-colum-longtxt">{{ scope.row.signAreas }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="客户运营区域" v-if="!mallid">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optAreas }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optAreas }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="custManager" width="160" label="客户运营经理" />
          <el-table-column prop="applyName" width="160" label="下单人" />
          <el-table-column prop="applyTime" width="160" label="下单时间" />
          <el-table-column prop="orderApTime" width="160" label="审批通过时间" v-if="!mallid" />
          <el-table-column prop="payTime" width="160" label="支付时间" />
          <el-table-column prop="payRemark" width="160" label="交易备注" v-if="!mallid" />
          <el-table-column label="操作" width="180" fixed="right">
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
    <el-dialog title="操作记录" v-model="dialogHistoryVisible" width="45%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column prop="opTime" label="操作时间" width="200" />
        <el-table-column prop="opName" label="操作人" width="200" />
        <el-table-column prop="opTypeName" label="操作类型" width="180" />
        <el-table-column prop="opRemark" label="操作内容" width="250" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogHistoryVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogHistoryVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog v-model="payDialogVisible" :title="payConfirmData.payStatus == 2 ? '确认收款' : '取消交易'" width="20%">
      <el-form-item label="备注">
        <el-input type="textarea" v-model="payConfirmData.payRemark" :rows="6" placeholder="填写备注" clearable maxlength="150" show-word-limit></el-input>
      </el-form-item>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="payDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="payConfirm" v-if="payConfirmData.payStatus == 2">确认</el-button>
          <el-button type="primary" @click="payCancel" v-else>确定取消交易</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getPagerList, orderPayConfirm, orderPayCancel, orderDelete, getPagerListMall } from '@/api/charge'
import { getBasicData } from '@/api/service/index'
import { getHistoryList } from '@/api/order/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'
const router = useRoute()
defineProps(['dataList'])
const use_Router = useRouter()
const mallid = router.query.mallID //项目层

let applyTime = ref('')
let approveTime = ref('')
let payTime = ref('')
let dialogHistoryVisible = ref(false)
let payDialogVisible = ref(false)

const payConfirmData = reactive({
  id: 0,
  payRemark: '',
  payStatus: 2,
})

const searchData = reactive({
  orderNo: '',
  signType: '',
  orderApStatus: '',
  orderPayStatus: '',
  contractNo: '',
  contractName: '',
  partyFirstId: '',
  partySecondId: '',
  contractApStatus: '',
  signAreaId: '',
  optAreaId: '',
  custManagerId: '',
  applyId: '',
  applyTime1: '',
  applyTime2: '',
  approveTime1: '',
  approveTime2: '',
  payTime1: '',
  payTime2: '',
  mallId: '',
  mallEntType: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  extensions: {
    waitApCount: 0,
    contractWaitApCount: 0,
    contractWaitPostCount: 0,
  },
  listLoading: false,
  emptyShow: false,
})

let historyTable = reactive({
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

const resetSearch = () => {
  resetSearchData()
  searchFuc()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    orderNo: '',
    signType: '',
    orderApStatus: '',
    orderPayStatus: '',
    contractNo: '',
    contractName: '',
    partyFirstId: '',
    partySecondId: '',
    contractApStatus: '',
    signAreaId: '',
    optAreaId: '',
    custManagerId: '',
    applyId: '',
    applyTime1: '',
    applyTime2: '',
    approveTime1: '',
    approveTime2: '',
    payTime1: '',
    payTime2: '',
    mallId: '',
    mallEntType: '',
  })
  applyTime.value = ''
  approveTime.value = ''
  payTime.value = ''
}

const waitApClick = () => {
  resetSearchData()
  searchData.orderApStatus = 1
  searchFuc()
}
const waitContractApClick = () => {
  resetSearchData()
  searchData.contractApStatus = 1
  searchFuc()
}
const contractWait = () => {
  resetSearchData()
  searchData.contractApStatus = 0
  searchFuc()
}

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 0:
      searchData.applyTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.applyTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 1:
      searchData.approveTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.approveTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.payTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.payTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

// 导出
const listExport = () => {
  searchData.mallId = mallid ? mallid : searchData.mallId
  searchData.orderApStatus = mallid ? 2 : searchData.orderApStatus
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/chargeorder/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.mallId = mallid ? mallid : searchData.mallId
  searchData.orderApStatus = mallid ? 2 : searchData.orderApStatus
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  var res: any = mallid ? await getPagerListMall(req) : await getPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(1, res.d.data.data, mallid)
    table.total = res.d.data.totalCount
    table.extensions = res.d.data.extensions
  }
  table.emptyShow = !table.pageData.length
}
const apply = () => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/recharge/applys/add?d=pay`)
}
const operate = (
  name: string,
  scope: { row: { id: number; orderNo: any; signType: number; orderType: any; orderApStatus: number; contractApStatus: number } }
) => {
  let d = ''
  switch (name) {
    case '编辑':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/recharge/applys/add?d=pay&id=${scope.row.id}`)
      break
    case '补录合同':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/recharge/applys/add?d=additional&id=${scope.row.id}`)
      break
    case '查看子订单':
      window.open(
        `${process.env.VUE_APP_LOCAL}a/pms2/recharge/subOrder${mallid ? `/mall` : ``}/manage${mallid ? `?mallID=${mallid}&` : `?`}orderNo=${
          scope.row.orderNo
        }&orderType=${scope.row.orderType}`
      )
      break
    case '销管审批':
      if (scope.row.orderApStatus === 1) {
        d = scope.row.signType == 1 ? 'sign' : 'nocontract'
      }
      if (scope.row.orderApStatus === 2 && scope.row.contractApStatus === 1) {
        d = 'additional'
      }
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/recharge/applys/affirm?id=${scope.row.id}&d=${d}`)
      break
    case '查看订单详情':
      d = scope.row.signType == 1 ? 'sign' : 'nocontract'
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/recharge/applys/affirm?id=${scope.row.id}&d=${d}&a=1`)
      break
    case '取消交易':
      payConfirmData.payStatus = 3
      payConfirmData.id = scope.row.id
      payConfirmData.payRemark = ''
      payDialogVisible.value = true
      break
    case '确认收款':
      payConfirmData.payStatus = 2
      payConfirmData.id = scope.row.id
      payConfirmData.payRemark = ''
      payDialogVisible.value = true
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '删除订单':
      ElMessageBox.confirm('主订单删除后，若该主订单下存在已生效子订单将同步删除', '订单删除', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        center: true,
      })
        .then(() => {
          orderDel(scope.row.id)
        })
        .catch(() => {})
      break
  }
}
//确认收款
const payConfirm = async () => {
  if (!payConfirmData.payRemark) {
    ElMessage.error('请填写备注')
    return
  }
  const res: any = await orderPayConfirm({
    id: payConfirmData.id,
    payStatus: payConfirmData.payStatus,
    payRemark: payConfirmData.payRemark,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
  payDialogVisible.value = false
}

//取消交易
const payCancel = async () => {
  if (!payConfirmData.payRemark) {
    ElMessage.error('请填写备注')
    return
  }
  const res: any = await orderPayCancel({
    id: payConfirmData.id,
    payStatus: payConfirmData.payStatus,
    payRemark: payConfirmData.payRemark,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
  payDialogVisible.value = false
}
//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await getHistoryList({
    refId: id,
    refType: 7,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}
//订单删除
const orderDel = async (id: number) => {
  const res: any = await orderDelete({
    orderId: id,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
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

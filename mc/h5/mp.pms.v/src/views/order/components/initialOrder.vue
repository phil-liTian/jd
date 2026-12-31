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
              <el-form-item label="订单审核状态">
                <el-select v-model="searchData.orderApStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="0" label="待提交"></el-option>
                  <el-option value="1" label="销管审核"></el-option>
                  <el-option value="3" label="审批驳回"></el-option>
                  <el-option value="2" label="审批通过"></el-option>
                  <el-option value="4" label="无需审批"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="合同审核状态">
                <el-select v-model="searchData.contractApStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="0" label="待录入"></el-option>
                  <el-option value="1" label="销管审核"></el-option>
                  <el-option value="3" label="审批驳回"></el-option>
                  <el-option value="2" label="审批通过"></el-option>
                  <el-option value="4" label="无需审批"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="实施节点">
                <el-select v-model="searchData.putStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="待开通确认"></el-option>
                  <el-option :value="2" label="开始开通确认"></el-option>
                  <el-option :value="3" label="开始上线确认"></el-option>
                  <el-option :value="4" label="开始终验确认"></el-option>
                  <el-option :value="5" label="完成终验确认"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="维保节点">
                <el-select v-model="searchData.maintStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="待维保确认"></el-option>
                  <el-option :value="2" label="部分维保确认"></el-option>
                  <el-option :value="3" label="完成维保确认"></el-option>
                  <el-option :value="99" label="无需维保"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="合同类型">
                <el-select v-model="searchData.contractType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="集团合同"></el-option>
                  <el-option :value="2" label="项目合同"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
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
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="关联项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联集团">
                <el-select-v2 v-model="searchData.groupId" :options="dataList.groupList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联BI项目组">
                <el-select-v2 v-model="searchData.projectId" :options="dataList.projectList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
            <el-button type="text" round @click="drawer = true">高级筛选</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain size="small" type="primary" @click="apply" v-if="checkPermission('AddFirstOrderManage')">申请开通</el-button>
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('ExportPmsOrder')" type="primary" @click="listExport">导出订单</el-button>
        <el-button plain size="small" @click="waitApClick" v-if="table.extensions.waitApCount > 0" type="primary"
          >待销管审批订单数<span class="box-number">({{ table.extensions.waitApCount }})</span></el-button
        >
        <el-button plain size="small" @click="waitContractApClick" v-if="table.extensions.waitApCount > 0" type="primary"
          >合同待审批订单数<span class="box-number">({{ table.extensions.contractWaitApCount }})</span></el-button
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
          <el-table-column prop="contractNos" width="160" label="合同编号" />
          <el-table-column prop="contractNames" width="160" label="合同名称" />
          <el-table-column width="100" label="合同类型">
            <template v-slot="scope">
              <span v-if="scope.row.contractType == 1">集团合同</span>
              <span v-else-if="scope.row.contractType == 2">项目合同</span>
            </template>
          </el-table-column>
          <el-table-column width="120" label="订单审批状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.orderApStatus == 0" type="warning">待提交</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 1" type="warning">销管审批</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 2" type="success">审批通过</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 3" type="danger">审批驳回</el-text>
              <el-text v-else-if="scope.row.orderApStatus == 4" type="info">无需审批</el-text>
            </template>
          </el-table-column>
          <el-table-column width="120" label="合同审批状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.contractApStatus == 0" type="warning">待录入</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 1" type="warning">销管审批</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 2" type="success">审批通过</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 3" type="danger">审批驳回</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 4" type="info">无需审批</el-text>
            </template>
          </el-table-column>
          <el-table-column width="140" label="实施节点">
            <template v-slot="scope">
              <el-text v-if="scope.row.putStatus == 0">未进入实施节点</el-text>
              <el-text v-else-if="scope.row.putStatus == 1" type="warning">待开通确认</el-text>
              <el-text v-else-if="scope.row.putStatus == 2" type="warning">开始开通确认</el-text>
              <el-text v-else-if="scope.row.putStatus == 3" type="warning">开始上线确认</el-text>
              <el-text v-else-if="scope.row.putStatus == 4" type="warning">开始终验确认</el-text>
              <el-text v-else-if="scope.row.putStatus == 5" type="success">完成终验确认</el-text>
              <el-text v-else-if="scope.row.putStatus == 99" type="success">无需实施</el-text>
            </template>
          </el-table-column>
          <el-table-column width="140" label="维保节点">
            <template v-slot="scope">
              <el-text v-if="scope.row.maintStatus == 0">未进入维保节点</el-text>
              <el-text v-else-if="scope.row.maintStatus == 1" type="warning">待维保确认</el-text>
              <el-text v-else-if="scope.row.maintStatus == 2" type="warning">部分维保确认</el-text>
              <el-text v-else-if="scope.row.maintStatus == 3" type="success">完成维保确认</el-text>
              <el-text v-else-if="scope.row.maintStatus == 99" type="success">无需维保</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="contractStart" width="160" label="订单期望开始时间" />
          <el-table-column prop="contractEnd" width="160" label="订单期望结束时间" />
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
          <el-table-column width="160" label="关联项目ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.malls }}</template>
                <span class="table-colum-longtxt">{{ scope.row.malls }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="关联集团ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.groups }}</template>
                <span class="table-colum-longtxt">{{ scope.row.groups }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="关联BI组项目组ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.projects }}</template>
                <span class="table-colum-longtxt">{{ scope.row.projects }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="signTime" width="160" label="系统归档时间" />
          <el-table-column prop="totalDecimal" width="160" label="订单总额（元）" />
          <el-table-column width="160" label="客户主责区域">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.signAreas }}</template>
                <span class="table-colum-longtxt">{{ scope.row.signAreas }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="运营区域">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optAreas }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optAreas }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="订单状态">
            <template v-slot="scope">
              <span v-if="scope.row.isEnable == 0">已作废</span>
              <span v-else-if="scope.row.isEnable == 1">正常</span>
            </template>
          </el-table-column>
          <el-table-column prop="relateOrderNo" width="160" label="关联集团合同订单号" />
          <el-table-column prop="applyName" width="160" label="下单人" />
          <el-table-column prop="applyTime" width="160" label="下单时间" />
          <el-table-column label="操作" width="210" fixed="right">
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
    <el-drawer title="首签订单-高级查询" v-model="drawer" direction="rtl">
      <div class="drawer-tit">合同信息</div>
      <el-form :model="searchSeniorData" label-width="150px" class="drawer-form">
        <el-form-item label="甲方合同主体">
          <el-select v-model="searchSeniorData.partyFirstId" style="width: 100%" filterable clearable placeholder="请选择">
            <el-option v-for="item in dataList.partyFirstList" :key="item.PartyFirstID" :value="item.PartyFirstID" :label="item.Name"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="乙方合同主体">
          <el-select v-model="searchSeniorData.partySecondId" style="width: 100%" filterable clearable placeholder="请选择">
            <el-option v-for="item in dataList.partySecondList" :key="item.PartySecondID" :value="item.PartySecondID" :label="item.Name"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="订单期望开始时间">
          <el-date-picker
            v-model="contractStart"
            @change="onDatePick($event, 0)"
            type="daterange"
            range-separator="至"
            style="width: 100%"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="订单期望结束时间">
          <el-date-picker
            v-model="contractEnd"
            @change="onDatePick($event, 1)"
            type="daterange"
            range-separator="至"
            style="width: 100%"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="系统归档时间">
          <el-date-picker
            v-model="signTime"
            @change="onDatePick($event, 2)"
            type="daterange"
            range-separator="至"
            style="width: 100%"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="下单时间">
          <el-date-picker
            v-model="applyTime"
            @change="onDatePick($event, 3)"
            type="daterange"
            range-separator="至"
            style="width: 100%"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="客户主责区域">
          <el-select v-model="searchSeniorData.signAreaId" style="width: 100%" clearable placeholder="请选择">
            <el-option v-for="item in dataList.signAreaList" :key="item.SignAreaID" :value="item.SignAreaID" :label="item.Name"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="运营区域">
          <el-select v-model="searchSeniorData.optAreaId" style="width: 100%" clearable placeholder="请选择">
            <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="下单人账号">
          <el-input v-model="searchSeniorData.applyName" style="width: 100%" placeholder="请输入下单人账号" clearable></el-input>
        </el-form-item>
        <el-form-item label="订单状态">
          <el-select v-model="searchSeniorData.isEnable" style="width: 100%" clearable placeholder="请选择">
            <el-option value="1" label="正常"></el-option>
            <el-option value="0" label="已作废"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div class="drawer-bottom">
        <div class="txt">当前{{ seniorNum }}个搜索条件<el-button type="text" round @click="seniorClear">清除</el-button></div>
        <el-form-item>
          <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
          <el-button size="small" round @click="drawer = false">取消</el-button>
        </el-form-item>
      </div>
    </el-drawer>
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getPagerList, getHistoryList, orderMainDisable } from '@/api/order/index'
import { onMounted, ref, reactive, watch, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'
const use_Router = useRouter()
const router = useRoute()
defineProps(['dataList'])
let drawer = ref(false)
let seniorNum = ref(0)
let contractStart = ref('')
let contractEnd = ref('')
let signTime = ref('')
let applyTime = ref('')
let dialogHistoryVisible = ref(false)

const searchData = reactive({
  orderNo: '',
  signType: '',
  orderApStatus: '',
  contractApStatus: '',
  putStatus: '',
  maintStatus: '',
  contractType: '',
  contractName: '',
  contractNo: '',
  mallId: '',
  groupId: '',
  projectId: '',
})

const searchSeniorData = reactive({
  partyFirstId: '',
  partySecondId: '',
  contractStart1: '',
  contractEnd1: '',
  signTime1: '',
  applyTime1: '',
  contractStart2: '',
  contractEnd2: '',
  signTime2: '',
  applyTime2: '',
  signAreaId: '',
  optAreaId: '',
  applyName: '',
  isEnable: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  extensions: {
    waitApCount: 0,
    contractWaitApCount: 0,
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
  drawer.value = false
  getList()
}

watch(searchSeniorData, (newValue) => {
  let num = 0
  for (var val in newValue) {
    if (newValue[val] !== '') {
      num++
    }
  }
  if (newValue.contractStart1) {
    num--
  }
  if (newValue.contractEnd1) {
    num--
  }
  if (newValue.signTime1) {
    num--
  }
  if (newValue.applyTime1) {
    num--
  }
  seniorNum.value = num
})

const seniorClear = () => {
  Object.assign(searchSeniorData, {
    partyFirstId: '',
    partySecondId: '',
    contractStart1: '',
    contractEnd1: '',
    signTime1: '',
    applyTime1: '',
    contractStart2: '',
    contractEnd2: '',
    signTime2: '',
    applyTime2: '',
    signAreaId: '',
    optAreaId: '',
    applyName: '',
    isEnable: '',
  })
  contractStart.value = ''
  contractEnd.value = ''
  signTime.value = ''
  applyTime.value = ''
}
const resetSearchData = () => {
  Object.assign(searchData, {
    orderNo: '',
    signType: '',
    orderApStatus: '',
    contractApStatus: '',
    putStatus: '',
    maintStatus: '',
    contractType: '',
    contractName: '',
    contractNo: '',
    mallId: '',
    groupId: '',
    projectId: '',
  })
  seniorClear()
  searchFuc()
}

//获取操作记录
const getHistoryListData = async (id: number) => {
  const res: any = await getHistoryList({
    refId: id,
    refType: 1,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 0:
      searchSeniorData.contractStart1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.contractStart2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 1:
      searchSeniorData.contractEnd1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.contractEnd2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchSeniorData.signTime1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.signTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchSeniorData.applyTime1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.applyTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...searchSeniorData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/order/export${obj2Param(req)}`
}

const waitApClick = () => {
  Object.assign(searchData, {
    orderNo: '',
    signType: '',
    orderApStatus: '1',
    contractApStatus: '',
    putStatus: '',
    maintStatus: '',
    contractType: '',
    contractName: '',
    contractNo: '',
    mallId: '',
    groupId: '',
    projectId: '',
  })
  seniorClear()
  searchFuc()
}

const waitContractApClick = () => {
  Object.assign(searchData, {
    orderNo: '',
    signType: '',
    orderApStatus: '2',
    contractApStatus: '1',
    putStatus: '',
    maintStatus: '',
    contractType: '',
    contractName: '',
    contractNo: '',
    mallId: '',
    groupId: '',
    projectId: '',
  })
  seniorClear()
  searchFuc()
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...searchSeniorData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 1 },
  }
  var res: any = await getPagerList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    table.pageData = initOperate(1, res.d.data.data)
    if (table.total != res.d.data.totalCount) {
      table.total = res.d.data.totalCount
    }
    table.extensions = res.d.data.extensions
  }
  table.emptyShow = !table.pageData.length
}

const apply = () => {
  use_Router.push({
    path: '/a/pms2/applys/add',
  })
}

const operate = (name: string, scope: { row: { id: number; orderNo: any; orderType: any; orderApStatus: number; contractApStatus: number } }) => {
  console.log(name)
  switch (name) {
    case '编辑':
      use_Router.push({
        path: '/a/pms2/applys/add',
        query: {
          id: scope.row.id,
        },
      })
      break
    case '补录合同':
      use_Router.push({
        path: '/a/pms2/applys/add',
        query: {
          id: scope.row.id,
          d: 'additional',
        },
      })
      break
    case '查看子订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/product/manage?orderNo=${scope.row.orderNo}&orderType=${scope.row.orderType}`)
      break
    case '查看关联项目合同订单':
      Object.assign(searchData, {
        orderNo: scope.row.orderNo,
        signType: '',
        orderApStatus: '',
        contractApStatus: '',
        maintStatus: '',
        contractType: '',
        contractName: '',
        contractNo: '',
        mallId: '',
        groupId: '',
        projectId: '',
      })
      seniorClear()
      searchFuc()
      break
    case '销管审批':
      let approveUrl = `${process.env.VUE_APP_LOCAL}a/pms2/applys/approve?id=${scope.row.id}&orderType=1`
      //orderApStatus：2 订单审批通过 contractApStatus：1合同审核状态销管审核
      approveUrl += scope.row.orderApStatus == 2 && scope.row.contractApStatus == 1 ? '&a=1' : '&a=0'
      window.open(approveUrl)
      break
    case '批量实施':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/applys/batchOpe?id=${scope.row.id}`)
      break
    case '批量维保确认':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/applys/affirm?id=${scope.row.id}`)
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '查看订单详情':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/applys/detail?id=${scope.row.id}`)
      break
    case '销管改单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/applys/approve?id=${scope.row.id}&f=1&orderType=1`)
      break
    case '订单作废':
      ElMessageBox.confirm('主订单作废后，若该主订单下存在已生效子订单将同步作废', '订单作废', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        center: true,
      })
        .then(() => {
          ordeDisable(scope.row.id)
        })
        .catch(() => {})
      break
  }
}

//订单作废
const ordeDisable = async (id: number) => {
  const res: any = await orderMainDisable({
    id,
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
  searchData.contractNo = router.query.contractNo && router.query.orderType === '1' ? router.query.contractNo : searchData.contractNo
  getList()
})
</script>
<style lang="scss" scoped>
.drawer-tit {
  font-size: 16px;
  color: #303133;
  font-weight: 400;
  padding: 4px 20px;
}
.drawer-form {
  margin-top: 20px;
}
.drawer-bottom {
  width: 100%;
  border-top: 1px solid #e9ecef;
  padding: 20px 50px 10px 0;
  position: absolute;
  bottom: 0;
  display: flex;
  justify-content: space-between;
  .txt {
    font-size: 14px;
    color: #909399;
    font-weight: 400;
  }
}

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
.box-number {
  color: #f56c6c;
  margin-left: 5px;
}
</style>

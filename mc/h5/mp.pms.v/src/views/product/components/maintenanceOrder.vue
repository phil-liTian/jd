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
              <el-form-item label="子订单编号">
                <el-input v-model="searchData.orderItemNo" style="width: 80%" placeholder="请输入子订单编号" clearable></el-input>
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
              <el-form-item label="维保节点">
                <el-select v-model="searchData.maintStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="11" label="待维保确认"></el-option>
                  <el-option value="12" label="完成维保确认"></el-option>
                  <el-option value="99" label="无需维保"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单开始时间" class="timepicker">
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
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="订单结束时间" class="timepicker">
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
            <el-col :span="8">
              <el-form-item label="实际签约时间" class="timepicker">
                <el-date-picker
                  v-model="signTime"
                  @change="onDatePick($event, 2)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="下单人账号">
                <el-input v-model="searchData.applyName" style="width: 80%" placeholder="请输入下单人账号" clearable></el-input>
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
              <el-form-item label="产品类型">
                <el-select v-model="searchData.prodLabel" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="项目层产品"></el-option>
                  <el-option :value="2" label="集团层产品"></el-option>
                  <el-option :value="3" label="BI项目组产品"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="集团">
                <el-select-v2 v-model="searchData.groupId" :options="dataList.groupList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="BI项目组">
                <el-select-v2 v-model="searchData.projectId" :options="dataList.projectList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单状态">
                <el-select v-model="searchData.isEnable" style="width: 80%" clearable placeholder="请选择">
                  <el-option value="1" label="正常"></el-option>
                  <el-option value="0" label="已作废"></el-option>
                </el-select>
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
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('ExportPmsOrder')" type="primary" @click="listExport">导出订单</el-button>
        <el-button plain size="small" v-if="table.extensions.waitMaintCount > 0" type="primary" @click="waitCountClick"
          >待维保确认订单数<span class="box-number">({{ table.extensions.waitMaintCount }})</span></el-button
        >
        <el-button plain size="small" v-if="checkPermission('CheckUpdateOrderTime')" type="primary" @click="batchAdjust">批量调整周期</el-button>
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" v-if="checkPermission('CheckUpdateOrderTime')"> </el-table-column>
          <el-table-column prop="parentOrderNo" width="200" label="主订单编号" />
          <el-table-column prop="contractNo" width="200" label="主订单关联合同编号" />
          <el-table-column prop="orderNo" width="200" label="子订单编号" />
          <el-table-column prop="prodId" width="100" label="产品ID" />
          <el-table-column prop="prodName" width="180" label="产品名称" />
          <el-table-column prop="startTime" width="160" label="订单开始时间" />
          <el-table-column prop="endTime" width="160" label="订单结束时间" />
          <el-table-column prop="nextMaintTime" width="160" label="续保最晚应签约时间" />
          <el-table-column width="100" label="签约方式">
            <template v-slot="scope">
              <span v-if="scope.row.signType == 1">双签</span>
              <span v-else-if="scope.row.signType == 2">无合同</span>
            </template>
          </el-table-column>
          <el-table-column width="100" label="合同类型">
            <template v-slot="scope">
              <span v-if="scope.row.contractType == 1">集团合同</span>
              <span v-else-if="scope.row.contractType == 2">项目合同</span>
            </template>
          </el-table-column>
          <el-table-column width="160" label="维保节点">
            <template v-slot="scope">
              <span v-if="scope.row.maintStatus == 0">未进入维保节点</span>
              <span v-else-if="scope.row.maintStatus == 11">待维保确认</span>
              <span v-else-if="scope.row.maintStatus == 12">完成维保确认</span>
              <span v-else-if="scope.row.maintStatus == 99">无需维保</span>
            </template>
          </el-table-column>
          <el-table-column prop="malls" width="160" label="项目ID" />
          <el-table-column width="160" label="项目使用环境">
            <template v-slot="scope">
              <span v-if="scope.row.mallEntType == 1">正式</span>
              <span v-else-if="scope.row.mallEntType == 2">测试</span>
            </template>
          </el-table-column>
          <el-table-column prop="groups" width="160" label="集团ID" />
          <el-table-column prop="projects" width="160" label="BI组项目组ID" />
          <el-table-column width="160" label="产品类型">
            <template v-slot="scope">
              <span v-if="scope.row.prodLable == 1">项目层产品</span>
              <span v-else-if="scope.row.prodLable == 2">集团层产品</span>
              <span v-else-if="scope.row.prodLable == 3">BI项目组产品</span>
            </template>
          </el-table-column>
          <el-table-column width="160" label="定价模式">
            <template v-slot="scope">
              <span v-if="scope.row.prodPricingModel == 1">时长定价</span>
              <span v-else-if="scope.row.prodPricingModel == 2">用量定价</span>
              <span v-else-if="scope.row.prodPricingModel == 3">人天定价</span>
              <span v-else-if="scope.row.prodPricingModel == 4">按单定价</span>
            </template>
          </el-table-column>
          <el-table-column prop="signTime" width="160" label="实际签约时间" />
          <el-table-column prop="orderLastSignTime" width="160" label="本单最晚应签约时间" />
          <el-table-column width="160" label="是否延期签约">
            <template v-slot="scope">
              <span v-if="scope.row.isDeferMaintenance == 0">否</span>
              <span v-else-if="scope.row.isDeferMaintenance == 1">是</span>
            </template>
          </el-table-column>
          <el-table-column prop="orderPrice" width="160" label="订单拆分金额（元）" />
          <el-table-column prop="signArea" width="160" label="客户主责区域" />
          <el-table-column prop="optArea" width="160" label="运营区域" />
          <el-table-column width="160" label="订单状态">
            <template v-slot="scope">
              <span v-if="scope.row.isEnable == 0">已作废</span>
              <span v-else-if="scope.row.isEnable == 1">正常</span>
            </template>
          </el-table-column>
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
        <el-form-item label="定价模式">
          <el-select v-model="searchSeniorData.prodPricingModel" style="width: 100%" clearable placeholder="请选择">
            <el-option :value="1" label="时长定价"></el-option>
            <el-option :value="2" label="用量定价"></el-option>
            <el-option :value="3" label="人天定价"></el-option>
            <el-option :value="4" label="按单定价"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="运营区域">
          <el-select v-model="searchSeniorData.optAreaId" style="width: 100%" clearable placeholder="请选择">
            <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
          </el-select>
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
        <el-form-item label="是否延期终验">
          <el-select v-model="searchSeniorData.isDelayFinal" style="width: 100%" clearable placeholder="请选择">
            <el-option :value="0" label="否"></el-option>
            <el-option :value="1" label="是"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="续保最晚应签约时间">
          <el-date-picker
            v-model="nextMaintTime"
            @change="onDatePick($event, 4)"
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
      </el-form>
      <div class="drawer-bottom">
        <div class="txt">当前{{ seniorNum }}个搜索条件<el-button type="text" round @click="seniorClear">清除</el-button></div>
        <el-form-item>
          <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
          <el-button size="small" round @click="drawer = false">取消</el-button>
        </el-form-item>
      </div>
    </el-drawer>
    <el-dialog title="订单周期调整提示" v-model="orderCycleModel" width="30%" @close="cancelOrderCycleModel">
      <el-form :model="orderCycleData" label-width="170px" hide-required-asterisk>
        <el-form-item label="更新订单周期" prop="orderCycleTime">
          <el-date-picker
            v-model="orderCycleData.orderCycleTime"
            @change="onDatePick($event, 5)"
            type="daterange"
            range-separator="至"
            style="width: 100%"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="更新续保最晚应签约时间" prop="orderCycleLastTime">
          <el-date-picker
            v-model="orderCycleData.orderCycleLastTime"
            style="width: 100%"
            type="datetime"
            placeholder="选择更新续保最晚应签约时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          ></el-date-picker>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelOrderCycleModel">取消</el-button>
          <el-button type="primary" @click="saveOrderCycleData">提交调整</el-button>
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
import { getItemPagerList, getHistoryList, getPagerListCount, ordeItemDisable, orderItemUpdateTime } from '@/api/order/index'
import { onMounted, ref, reactive, watch, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import checkPermission from '@/utils/permission'
import { initOperate, obj2Param } from './util/orderUtil'
const router = useRoute()
const use_Router = useRouter()
defineProps(['dataList'])

let drawer = ref(false)
let seniorNum = ref(0)
let startTime = ref('')
let endTime = ref('')
let signTime = ref('')
let applyTime = ref('')
let nextMaintTime = ref('')
let dialogHistoryVisible = ref(false)
let orderCycleModel = ref(false)

const searchData = reactive({
  orderNo: '',
  orderItemNo: '',
  signType: '',
  contractType: '',
  putStatus: '',
  maintStatus: '',
  startTime1: '',
  endTime1: '',
  signTime1: '',
  startTime2: '',
  endTime2: '',
  signTime2: '',
  prodId: '',
  prodLabel: '',
  mallId: '',
  groupId: '',
  projectId: '',
  applyName: '',
  isEnable: '',
})
const searchSeniorData = reactive({
  prodPricingModel: '',
  optAreaId: '',
  applyTime1: '',
  applyTime2: '',
  signAreaId: '',
  isDelayOnline: '',
  isDelayFinal: '',
  nextMaintTime1: '',
  nextMaintTime2: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  extensions: {
    waitMaintCount: 0,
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

let orderCycleData = reactive({
  orderItemIdList: [],
  orderCycleEnd: '',
  orderCycleStart: '',
  orderCycleTime: '',
  orderCycleLastTime: '',
})
let multipleSelection = ref([])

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
  if (newValue.nextMaintTime1) {
    num--
  }
  if (newValue.applyTime1) {
    num--
  }
  seniorNum.value = num
})

const seniorClear = () => {
  Object.assign(searchSeniorData, {
    prodPricingModel: '',
    optAreaId: '',
    applyTime1: '',
    applyTime2: '',
    signAreaId: '',
    isDelayOnline: '',
    isDelayFinal: '',
    nextMaintTime1: '',
    nextMaintTime2: '',
  })
  applyTime.value = ''
  nextMaintTime.value = ''
}
const resetSearchData = () => {
  Object.assign(searchData, {
    orderNo: '',
    orderItemNo: '',
    signType: '',
    contractType: '',
    putStatus: '',
    maintStatus: '',
    startTime1: '',
    endTime1: '',
    signTime1: '',
    startTime2: '',
    endTime2: '',
    signTime2: '',
    prodId: '',
    prodLabel: '',
    mallId: '',
    groupId: '',
    projectId: '',
    applyName: '',
    isEnable: '',
  })
  startTime.value = ''
  endTime.value = ''
  signTime.value = ''
  seniorClear()
  searchFuc()
}

const waitCountClick = () => {
  Object.assign(searchData, {
    orderNo: '',
    orderItemNo: '',
    signType: '',
    contractType: '',
    putStatus: '',
    maintStatus: '11',
    startTime1: '',
    endTime1: '',
    signTime1: '',
    startTime2: '',
    endTime2: '',
    signTime2: '',
    prodId: '',
    prodLabel: '',
    mallId: '',
    groupId: '',
    projectId: '',
    applyName: '',
    isEnable: '',
  })
  startTime.value = ''
  endTime.value = ''
  signTime.value = ''
  seniorClear()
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
      searchData.signTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.signTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchSeniorData.applyTime1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.applyTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 4:
      searchSeniorData.nextMaintTime1 = data ? data[0] + ' 00:00:00' : ''
      searchSeniorData.nextMaintTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 5:
      orderCycleData.orderCycleStart = data ? data[0] : ''
      orderCycleData.orderCycleEnd = data ? data[1] : ''
      break
  }
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...searchSeniorData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 2 },
  }
  var res: any = await getPagerListCount(req)
  if (res.d.bizCode === 1 && res.d.data > 0) {
    location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/order/item/getPagerListExport${obj2Param(req)}`
  }
  if (res.d.bizCode != 1) {
    ElMessage.error(res.d.msg)
  }
}
//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...searchSeniorData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 2 },
  }
  var res: any = await getItemPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(2, res.d.data.data)
    table.total = res.d.data.totalCount
    table.extensions = res.d.data.extensions
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: { id: number; pmsOrderId: number; parentOrderNo: string } }) => {
  switch (name) {
    case '查看主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?orderNo=${scope.row.parentOrderNo}&orderType=2`)
      break
    case '维保确认':
      use_Router.push({
        path: '/a/pms2/applys/affirm',
        query: {
          id: scope.row.pmsOrderId,
          itemId: scope.row.id,
          d: 'maintchild',
        },
      })
      break
    case '操作记录':
      getHistoryListData(scope.row.id)
      break
    case '订单作废':
      ElMessageBox.confirm('是否确定订单作废?', '订单作废', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          ordeDisable(scope.row.id)
        })
        .catch(() => {})
      break
    case '调整周期':
      orderCycleData.orderItemIdList.push(scope.row.id)
      orderCycleModel.value = true
      break
  }
}
const handleSelectionChange = (val: { id: number }[]) => {
  multipleSelection.value = val
}
const batchAdjust = () => {
  if (multipleSelection.value.length === 0) {
    ElMessage.error('请选择至少一个订单')
    return
  }
  multipleSelection.value.forEach((ele: { id: number }) => {
    orderCycleData.orderItemIdList.push(ele.id)
  })
  orderCycleModel.value = true
}
//订单作废
const ordeDisable = async (id: number) => {
  const res: any = await ordeItemDisable({
    id,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}
const cancelOrderCycleModel = () => {
  orderCycleData.orderItemIdList = []
  orderCycleData.orderCycleTime = ''
  orderCycleData.orderCycleLastTime = ''
  orderCycleData.orderCycleStart = ''
  orderCycleData.orderCycleEnd = ''
  orderCycleModel.value = false
}
let saveOrderCycleData = async () => {
  if (orderCycleData.orderCycleLastTime == '' && orderCycleData.orderCycleTime == '') {
    ElMessage.error('请选择一项填写')
    return
  }
  const res: any = await orderItemUpdateTime({
    idList: orderCycleData.orderItemIdList,
    startTime: orderCycleData.orderCycleStart,
    endTime: orderCycleData.orderCycleEnd,
    nextMaintTime: orderCycleData.orderCycleLastTime,
  })
  if (res.d.bizCode === 1) {
    ElMessage.success('提交成功')
    getList()
    cancelOrderCycleModel()
  } else {
    ElMessage.error(res.d.msg)
  }
}
//获取操作记录
const getHistoryListData = async (id: number) => {
  historyTable.pageData = []
  const res: any = await getHistoryList({
    refId: id,
    refType: 2,
  })
  if (res.d.bizCode === 1) {
    dialogHistoryVisible.value = true
    historyTable.pageData = res.d.data
  }
}
onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {
  // 初始进入后加载数据
  searchData.orderNo = router.query.orderNo && router.query.orderType === '2' ? router.query.orderNo : searchData.orderNo
  searchData.mallId = router.query.mallId && router.query.orderType === '2' ? router.query.mallId : searchData.mallId
  searchData.prodId = router.query.prodId && router.query.orderType === '2' ? router.query.prodId : searchData.prodId
  searchData.projectId = router.query.projectId && router.query.orderType === '2' ? router.query.projectId : searchData.projectId
  searchData.orderItemNo = router.query.orderItemNo && router.query.orderType === '2' ? router.query.orderItemNo : searchData.orderItemNo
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

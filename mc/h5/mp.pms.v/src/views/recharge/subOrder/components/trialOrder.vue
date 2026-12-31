<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="子订单编号">
                <el-input v-model="searchData.orderNo" style="width: 80%" placeholder="请输入子订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.pmsOrderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="子订单状态">
                <el-select v-model="searchData.effectStatus" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="0" label="待生效"></el-option>
                  <el-option :value="1" label="生效中"></el-option>
                  <el-option :value="2" label="已过期"></el-option>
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
              <el-form-item label="订单开始时间">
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
              <el-form-item label="订单结束时间">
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
              <el-form-item label="是否首次试用">
                <el-select v-model="searchData.isFirst" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="0" label="否"></el-option>
                  <el-option :value="1" label="是"></el-option>
                </el-select>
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
            <el-col :span="8">
              <el-form-item label="下单人">
                <el-select-v2 v-model="searchData.applyId" :options="dataList.cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客户运营经理">
                <el-select-v2
                  v-model="searchData.firstProjectManagerId"
                  :options="dataList.cmsUserList"
                  clearable
                  filterable
                  placeholder="请选择"
                  style="width: 80%"
                />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户主责区域" v-if="!mallid">
                <el-select v-model="searchData.signAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.signAreaList" :key="item.SignAreaID" :value="item.SignAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户运营区域" v-if="!mallid">
                <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-if="!mallid">
            <el-col :span="8">
              <el-form-item label="审批通过时间">
                <el-date-picker
                  v-model="approveTime"
                  @change="onDatePick($event, 3)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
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
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('CheckPmsChargeOrderItemExport')" type="primary" @click="listExport"
          >导出订单</el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="orderNo" width="200" label="子订单编号" />
          <el-table-column prop="pmsOrderNo" width="200" label="主订单编号" />
          <el-table-column prop="prodId" width="100" label="产品ID" />
          <el-table-column prop="prodName" width="180" label="产品名称" />
          <el-table-column prop="mallId" width="100" label="项目ID" v-if="!mallid" />
          <el-table-column prop="mallName" width="180" label="项目名称" v-if="!mallid" />
          <el-table-column width="160" label="项目使用环境" v-if="!mallid">
            <template v-slot="scope">
              <span v-if="scope.row.mallEntType == 1">正式</span>
              <span v-else-if="scope.row.mallEntType == 2">测试</span>
            </template>
          </el-table-column>
          <el-table-column width="120" label="子订单状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.effectStatus == 0">待生效</el-text>
              <el-text v-else-if="scope.row.effectStatus == 1">生效中</el-text>
              <el-text v-else-if="scope.row.effectStatus == 2">已过期</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="chargeCount" width="180" label="充值免费抵扣点数" />
          <el-table-column prop="useCount" width="180" label="当前已抵扣点数" />
          <el-table-column prop="residueCount" width="180" label="当前剩余抵扣点数" />
          <el-table-column prop="unitPrice" width="180" label="本单抵扣点数结算价单价(元)" />
          <el-table-column prop="startTime" width="180" label="子订单开始时间" />
          <el-table-column prop="endTime" width="180" label="子订单结束时间" />
          <el-table-column width="120" label="是否首次试用">
            <template v-slot="scope">
              <el-text v-if="scope.row.isFirst == 0">否</el-text>
              <el-text v-else-if="scope.row.isFirst == 1">是</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="chargeAmount" width="180" label="子订单免费充值金额(元)" />
          <el-table-column width="120" label="订单交易状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.payStatus == 1">待支付</el-text>
              <el-text v-else-if="scope.row.payStatus == 2">交易成功</el-text>
              <el-text v-else-if="scope.row.payStatus == 3">交易取消</el-text>
            </template>
          </el-table-column>
          <el-table-column width="120" label="合同审批状态" v-if="!mallid">
            <template v-slot="scope">
              <el-text v-if="scope.row.contractApStatus == 0">待录入</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 1">销管审批</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 2">审批通过</el-text>
              <el-text v-else-if="scope.row.contractApStatus == 3">审批驳回</el-text>
            </template>
          </el-table-column>
          <el-table-column width="160" label="客户主责区域" v-if="!mallid">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.signArea }}</template>
                <span class="table-colum-longtxt">{{ scope.row.signArea }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="客户运营区域" v-if="!mallid">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optArea }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optArea }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="custManager" width="160" label="客户运营经理" />
          <el-table-column prop="applyTime" width="160" label="下单时间" />
          <el-table-column prop="approveTime" width="160" label="审批通过时间" v-if="!mallid" />
          <el-table-column prop="applyName" width="160" label="下单人" />
          <el-table-column label="操作" width="150" fixed="right">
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getItemPagerList, getItemPagerListMall } from '@/api/charge'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'
const router = useRoute()
const mallid = router.query.mallID //项目层
defineProps(['dataList'])
const use_Router = useRouter()

const startTime = ref('')
const endTime = ref('')
const applyTime = ref('')
const approveTime = ref('')
const searchData = reactive({
  applyId: '',
  applyTime1: '',
  applyTime2: '',
  approveTime1: '',
  approveTime2: '',
  custManagerId: '',
  effectStatus: '',
  endTime1: '',
  endTime2: '',
  isFirst: '',
  mallId: '',
  optAreaId: '',
  orderNo: '',
  pmsOrderNo: '',
  prodId: '',
  signAreaId: '',
  startTime1: '',
  startTime2: '',
  mallEntType: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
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
    approveTime1: '',
    approveTime2: '',
    custManagerId: '',
    effectStatus: '',
    endTime1: '',
    endTime2: '',
    isFirst: '',
    mallId: '',
    optAreaId: '',
    orderNo: '',
    pmsOrderNo: '',
    prodId: '',
    signAreaId: '',
    startTime1: '',
    startTime2: '',
    mallEntType: '',
  })
  applyTime.value = ''
  startTime.value = ''
  endTime.value = ''
  approveTime.value = ''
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
    case 3:
      searchData.approveTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.approveTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

// 导出
const listExport = () => {
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 4 },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/chargeorder/item/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 4 },
  }
  var res: any = mallid ? await getItemPagerListMall(req) : await getItemPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(4, res.d.data.data, mallid)
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

const operate = (name: string, scope: { row: { pmsOrderNo: any; orderType: any } }) => {
  switch (name) {
    case '查看主订单':
      window.open(
        `${process.env.VUE_APP_LOCAL}a/pms2/recharge/order${mallid ? `/mall` : ``}/manage${mallid ? `?mallID=${mallid}&` : `?`}orderNo=${
          scope.row.pmsOrderNo
        }&orderType=${scope.row.orderType}`
      )
      break
  }
}

onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.pmsOrderNo = router.query.orderNo && router.query.orderType === '4' ? router.query.orderNo : searchData.pmsOrderNo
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

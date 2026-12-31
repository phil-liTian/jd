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
            <el-col :span="8" v-if="!customerid">
              <el-form-item label="下单人">
                <el-select-v2 v-model="searchData.applyId" :options="dataList.cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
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
            <el-col :span="8" v-if="!customerid">
              <el-form-item label="客户">
                <el-select-v2 v-model="searchData.customerId" :options="dataList.cmbList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="下单人所属区域" v-if="!customerid">
                <el-select v-model="searchData.optAreaId" style="width: 80%" clearable placeholder="请选择">
                  <el-option v-for="item in dataList.optAreaList" :key="item.OptAreaID" :value="item.OptAreaID" :label="item.Name"></el-option>
                </el-select>
              </el-form-item>
            </el-col> -->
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
              <span v-if="scope.row.deductionAttribute == 0">实时抵扣</span>
              <span v-else-if="scope.row.deductionAttribute == 3">记账抵扣</span>
            </template>
          </el-table-column>

          <el-table-column min-width="120" label="子订单状态">
            <template v-slot="scope">
              <el-text v-if="scope.row.effectStatus == 1">待生效</el-text>
              <el-text v-else-if="scope.row.effectStatus == 2">生效中</el-text>
              <el-text v-else-if="scope.row.effectStatus == 3">已过期</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="rechargeAmount" min-width="180" label="子订单免费充值抵扣量" />
          <el-table-column min-width="120" label="计量单位">
            <template v-slot="scope">
              <el-text v-if="scope.row.deductionUnit == 1">条</el-text>
              <el-text v-else-if="scope.row.deductionUnit == 2">点</el-text>
              <el-text v-else-if="scope.row.deductionUnit == 3">token</el-text>
              <el-text v-else-if="scope.row.deductionUnit == 4">单</el-text>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="endTime" width="160" label="服务有效期" /> -->
          <el-table-column min-width="360" label="服务有效期">
            <template v-slot="scope">
              <span>{{ scope.row.startTime }} ~ {{ scope.row.endTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="applyName" min-width="160" label="下单人" v-if="!customerid" />
          <el-table-column prop="applyTime" min-width="160" label="下单时间" v-if="!customerid" />
          <!-- <el-table-column width="160" label="下单人所属区域">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.optArea }}</template>
                <span class="table-colum-longtxt">{{ scope.row.optArea }}</span>
              </el-tooltip>
            </template>
          </el-table-column> -->
          <el-table-column prop="orderApTime" min-width="160" label="订单审批时间" />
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
import { GetProductOrderList } from '@/api/customer'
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
const searchData = reactive({
  applyId: '',
  applyTime1: '',
  applyTime2: '',
  customerId: '',
  effectStatus: '',
  endTime1: '',
  endTime2: '',
  optAreaId: '',
  orderItemNo: '',
  orderNo: '',
  prodId: '',
  startTime1: '',
  startTime2: '',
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
    customerId: '',
    effectStatus: '',
    endTime1: '',
    endTime2: '',
    optAreaId: '',
    orderItemNo: '',
    orderNo: '',
    prodId: '',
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
// 导出
const listExport = () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 2 },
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
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 2 },
  }
  var res: any = await GetProductOrderList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = initOperate(2, res.d.data.data, customerid)
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: any }) => {
  switch (name) {
    case '查看主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/customer/order/manage?orderNo=${scope.row.customerOrderNo}&orderType=2`)
      break
  }
}

onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.orderNo = router.query.orderNo && router.query.orderType === '2' ? router.query.orderNo : searchData.orderNo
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

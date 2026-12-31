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
              <el-form-item label="线上订单明细ID">
                <el-input v-model="searchData.detailId" style="width: 80%" placeholder="请输入线上订单明细ID" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="线上主订单ID">
                <el-input v-model="searchData.jdOrderId" style="width: 80%" placeholder="请输入线上主订单ID" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="商品ID">
                <el-input v-model="searchData.goodsId" style="width: 80%" placeholder="请输入商品ID" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="产品对外名称">
                <el-input v-model="searchData.goodsName" style="width: 80%" placeholder="请输入产品对外名称" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客商主体">
                <el-input v-model="searchData.customerName" style="width: 80%" placeholder="请输入客商主体名称" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="下单用户Pin">
                <el-input v-model="searchData.userPin" style="width: 80%" placeholder="请输入下单用户Pin" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="下单时间" class="timepicker">
                <el-date-picker
                  v-model="orderTime"
                  @change="(val) => onDatePick(val, 'order')"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="支付成功时间" class="timepicker">
                <el-date-picker
                  v-model="successTime"
                  @change="(val) => onDatePick(val, 'success')"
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
              <el-form-item label="订单开始时间" class="timepicker">
                <el-date-picker
                  v-model="effectiveTime"
                  @change="(val) => onDatePick(val, 'effective')"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="订单结束时间" class="timepicker">
                <el-date-picker
                  v-model="failureTime"
                  @change="(val) => onDatePick(val, 'failure')"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="关联产品">
                <el-select-v2 v-model="searchData.prodId" :options="dataList.productList" clearable filterable placeholder="请选择" style="width: 80%">
                </el-select-v2>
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
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="销售人员ERP">
                <el-input v-model="searchData.saleErp" style="width: 80%" placeholder="请输入销售人员ERP" clearable></el-input>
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
        <el-button plain size="small" v-if="table.pageData.length" type="primary" @click="listExport">导出订单</el-button>
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="orderNo" width="200" label="主订单编号" />
          <el-table-column prop="effectiveTime" width="160" label="订单开始时间" />
          <el-table-column prop="failureTime" width="160" label="订单结束时间" />
          <el-table-column prop="mallIds" width="160" label="关联项目ID"/>
          <el-table-column width="160" label="关联集团ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.groupIds }}</template>
                <span class="table-colum-longtxt">{{ scope.row.groupIds }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column width="160" label="关联BI组项目组ID">
            <template v-slot="scope">
              <el-tooltip placement="top">
                <template #content>{{ scope.row.projectIds }}</template>
                <span class="table-colum-longtxt">{{ scope.row.projectIds }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="jdOrderInfoId" width="150" label="线上订单明细ID" />
          <el-table-column prop="orderTime" width="160" label="下单时间" />
          <el-table-column prop="businessProductId" width="160" label="商品ID" />
          <el-table-column prop="productExternalName" width="160" label="产品对外名称" />
          <el-table-column prop="skuId" width="160" label="山海SKUID" />
          <el-table-column prop="totalAmount" width="160" label="商品应付金额" />
          <el-table-column prop="payAmount" width="160" label="商品实付金额" />
          <el-table-column prop="currency" width="160" label="币种" />
          <el-table-column prop="businessEntity" width="160" label="经营主体" />
          <el-table-column prop="collectionLogic" width="160" label="计收方式" />
          <el-table-column prop="userPin" width="160" label="下单用户Pin" />
          <el-table-column prop="customerName" width="160" label="客商主体" />
          <el-table-column prop="jdOrderId" width="160" label="线上主订单ID" />
          <el-table-column prop="totalPayAmount" width="160" label="线上主订单总金额" />
          <el-table-column prop="taxRate" width="160" label="税率" />
          <el-table-column prop="successTime" width="160" label="支付完成时间" />
          <el-table-column prop="saleErp" width="160" label="销售ERP" />
          <el-table-column label="操作" width="150" fixed="right">
            <template v-slot="scope">
              <template v-for="item in scope.row.operate" :key="item.type">
                <el-button type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
              </template>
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
import { orderOnlinegetPagerList,orderOnlinegetPagerListCount } from '@/api/order/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'

const use_Router = useRouter()
const router = useRoute()
defineProps(['dataList'])

let orderTime = ref('')
let successTime = ref('')
let effectiveTime = ref('')
let failureTime = ref('')

const searchData = reactive({
  orderNo: '',
  detailId:'',
  jdOrderId:'',
  goodsId:'',
  goodsName:'',
  customerName:'',
  userPin:'',
  orderStartTime:'',
  orderEndTime:'',
  successStartTime:'',
  successEndTime:'',
  failureStartTime:'',
  failureEndTime:'',
  effectiveStartTime:'',
  effectiveEndTime:'',
  failureTime:'',
  prodId:'',
  mallId:'',
  groupId:'',
  projectId:'',
  saleErp:'',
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
    orderNo: '',
    detailId:'',
    jdOrderId:'',
    goodsId:'',
    goodsName:'',
    customerName:'',
    userPin:'',
    orderStartTime:'',
    orderEndTime:'',
    successStartTime:'',
    successEndTime:'',
    failureStartTime:'',
    failureEndTime:'',
    effectiveStartTime:'',
    effectiveEndTime:'',
    prodId:'',
    mallId:'',
    groupId:'',
    projectId:'',
    saleErp:'',
  })
  orderTime.value = ''
  successTime.value = ''
  effectiveTime.value = ''
  failureTime.value = ''

  searchFuc()
}

const onDatePick = (data: string[], type: string) => {
  if (!data) {
    switch (type) {
      case 'order':
        searchData.orderStartTime = ''
        searchData.orderEndTime = ''
        break
      case 'success':
        searchData.successStartTime = ''
        searchData.successEndTime = ''
        break
      case 'failure':
        searchData.failureStartTime = ''
        searchData.failureEndTime = ''
        break
      case 'effective':
        searchData.effectiveStartTime = ''
        searchData.effectiveEndTime = ''
        break
      default:
        break
    }
    return
  }

  switch (type) {
    case 'order':
      searchData.orderStartTime = data[0] + ' 00:00:00'
      searchData.orderEndTime = data[1] + ' 23:59:59'
      break
    case 'success':
      searchData.successStartTime = data[0] + ' 00:00:00'
      searchData.successEndTime = data[1] + ' 23:59:59'
      break
    case 'failure':
      searchData.failureStartTime = data[0] + ' 00:00:00'
      searchData.failureEndTime = data[1] + ' 23:59:59'
      break
    case 'effective':
      searchData.effectiveStartTime = data[0] + ' 00:00:00'
      searchData.effectiveEndTime = data[1] + ' 23:59:59'
      break
    default:
      break
  }
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  
  const res = await orderOnlinegetPagerListCount(req)
  
  if (res.m == 1 && res.d.bizCode == 1) {
    location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/online/export${obj2Param(req)}`
  } else {
    ElMessage.warning('导出失败，请稍后重试')
  }
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await orderOnlinegetPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    const processedData = res.d.data.data.map(item => ({
      ...item,
      operate: [{
        type: 3,
        name: '查看子订单'
      }]
    }))
    table.pageData = processedData
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

const operate = (name: string, scope: { row: { id: number; orderNo: any; orderType: any } }) => {
  console.log('1111')
  switch (name) {
    case '查看子订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/product/manage?orderNo=${scope.row.orderNo}&orderType=6`)
      break
  }
}
onMounted(() => {
  
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.orderNo = router.query.orderNo && router.query.orderType === '6' ? router.query.orderNo : searchData.orderNo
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
.box-number {
  color: #f56c6c;
  margin-left: 5px;
}
</style>

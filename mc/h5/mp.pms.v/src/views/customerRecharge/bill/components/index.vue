<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账单日期">
                  <el-date-picker v-model="billTime" @change="onDatePick" type="daterange" range-separator="至" style="width: 80%"></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账单类型">
                  <el-select v-model="searchData.billType" style="width: 80%" placeholder="请选择">
                    <el-option :value="1" label="月度"></el-option>
                    <el-option :value="2" label="季度"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!customerid">
              <el-col :span="8">
                <el-form-item label="客户">
                  <el-select-v2 v-model="searchData.customerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select v-model="searchData.customerEntType" style="width: 80%" clearable placeholder="请选择">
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
          <el-button
            plain
            size="small"
            v-if="
              table.pageData.length &&
              ((!customerid && checkPermission('GetCustomerBillListExport')) || (customerid && checkPermission('GetCustomer_BillListExport')))
            "
            type="primary"
            @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="billName" width="280" label="账期" />
            <el-table-column width="130" label="账单类型">
              <template v-slot="scope">
                <span v-if="scope.row.billType == 1">月度账单</span>
                <span v-else-if="scope.row.billType == 2">季度账单</span>
              </template>
            </el-table-column>
            <el-table-column prop="customerId" width="100" label="客户ID" v-if="!customerid" />
            <el-table-column prop="customerName" width="180" label="客户名称" v-if="!customerid" />
            <el-table-column width="160" prop="customerEntType" label="使用环境" v-if="!customerid" />
            <el-table-column prop="prodId" min-width="100" label="产品ID" />
            <el-table-column prop="prodName" min-width="100" label="产品名称" />
            <el-table-column min-width="160" prop="deductionAttribute" label="产品抵扣模式" />
            <!-- <el-table-column width="120" prop="deductionUnit" label="单位" /> -->
            <el-table-column prop="payAmount" min-width="180" label="不含税消费金额（元）" />
            <el-table-column prop="taxRate" min-width="160" label="税率" />
            <el-table-column prop="taxRateAmount" min-width="160" label="含税消费金额（元）" />
            <el-table-column label="操作" width="120" fixed="right">
              <template v-slot="scope">
                <el-button type="text" size="small" v-if="checkPermission('GetChargeInvokeDetailList')" @click="gotoAscList(scope.row)">查看明细</el-button>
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
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { GetBillList, GetCustomerBirList } from '@/api/customer'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getProductBirList } from '@/api/order/product'
import { dateFormat } from '@/utils/common'
const router = useRoute()
const use_Router = useRouter()
const customerid = router.query.customerid //项目层
const getFirstDayOfYear = () => {
  const now = new Date()
  const firstDay = new Date(now.getFullYear(), 0, 1)
  return firstDay
}

const defaultStartTime = dateFormat(getFirstDayOfYear(), 'yyyy-MM-dd')
const defaultEndTime = dateFormat(new Date(), 'yyyy-MM-dd')
let billTime = ref<[Date, Date]>([new Date(defaultStartTime), new Date(defaultEndTime)])
const productBirList = reactive([])
const cmsUserList = reactive([])

const searchData = reactive({
  customerId: '',
  billType: 1,
  startTime: defaultStartTime,
  endTime: defaultEndTime,
  customerEntType: '',
  prodId: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 100,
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
const gotoAscList = (row: { prodId: any; customerId: any; billType: any; billName: any }) => {
  let startTime = ''
  let endTime = ''
  switch (row.billType) {
    case 1:
      startTime = row.billName + '-01'
      const specifiedDate = new Date(startTime)
      endTime = row.billName + '-' + new Date(specifiedDate.getFullYear(), specifiedDate.getMonth() + 1, 0).getDate()
      break
    case 2:
      let year = row.billName.substring(0, 4)
      const quarterMap = {
        Q1: ['-01-01', '-03-31'],
        Q2: ['-04-01', '-06-30'],
        Q3: ['-07-01', '-09-30'],
        Q4: ['-10-01', '-12-31'],
      }
      const quarter = Object.keys(quarterMap).find((q) => row.billName.includes(q))
      if (quarter) {
        startTime = year + quarterMap[quarter][0]
        endTime = year + quarterMap[quarter][1]
      }
      break
  }
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/customer/charging/details?prodId=${row.prodId}&cmid=${row.customerId}&start=${startTime}&end=${endTime}`)
}
const resetSearchData = () => {
  Object.assign(searchData, {
    customerId: '',
    billType: 1,
    startTime: defaultStartTime,
    endTime: defaultEndTime,
    customerEntType: '',
    prodId: '',
  })
  billTime.value[0] = new Date(defaultStartTime)
  billTime.value[1] = new Date(defaultEndTime)
  searchFuc()
}

// 获取客户下拉列表
const getCmsList = async () => {
  let postData = {}
  const res: any = await GetCustomerBirList(postData)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.id}]${item.customerName}`,
      })
    })
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    deductionAttribute: 3,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id + '',
        prodCode: item.prodCode,
        prodName: item.prodName,
      })
    })
  }
}

const onDatePick = (data: string[]) => {
  searchData.startTime = data ? dateFormat(new Date(data[0]), 'yyyy-MM-dd') : ''
  searchData.endTime = data ? dateFormat(new Date(data[1]), 'yyyy-MM-dd') : ''
}

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

// 导出
const listExport = () => {
  searchData.customerId = customerid ? customerid : searchData.customerId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customer/use/export${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.customerId = customerid ? customerid : searchData.customerId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await GetBillList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

onMounted(() => {
  // 初始进入后加载数据
  getCmsList()
  getProductBirData()
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.customerId = router.query.customerid ? router.query.customerid : searchData.customerId
  searchData.prodId = router.query.prodid ? router.query.prodid : searchData.prodId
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
.pm-con {
  padding: 0 20px;
}
.blue-text {
  color: #409eff;
}
</style>

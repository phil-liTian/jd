<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <el-radio-group v-model="searchData.deductionAttribute" size="large" @change="searchFuc()">
          <el-radio-button :label="1">资源包订单</el-radio-button>
          <el-radio-button :label="2">资金订单</el-radio-button>
        </el-radio-group>
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="180px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable @change="productChange" placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品子项">
                  <el-select v-model="searchData.prodItemId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirItemList" :key="item.id" :value="item.id" :label="item.prodItemName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="变更明细单号">
                  <el-input v-model="searchData.orderNo" style="width: 80%" placeholder="请输入变更明细单号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="流水单号">
                  <el-input v-model="searchData.listNo" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="流水变更时间">
                  <el-date-picker
                    v-model="deductTime"
                    @change="onDatePick($event)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="变更类型">
                  <el-select v-model="searchData.useType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="抵扣"></el-option>
                    <el-option :value="2" label="退还抵扣"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业务侧一级单号">
                  <el-input v-model="searchData.refId" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务侧二级单号">
                  <el-input v-model="searchData.oneBusRefId" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8" v-if="!mallid">
                <el-form-item label="项目">
                  <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!mallid">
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
          <el-button
            plain
            size="small"
            v-if="table.pageData.length && ((!mallid && checkPermission('CheckAscriptionExport')) || (mallid && checkPermission('CheckMallAscriptionExport')))"
            type="primary"
            @click="listExport"
            >导出流水单</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="ascriptionOrderNo" width="200" label="变更明细单号" />
            <el-table-column prop="deductTime" width="200" label="流水变更时间" />
            <el-table-column width="160" label="" prop="itemNo" v-if="searchData.deductionAttribute == 1">
              <template #header>
                <el-tooltip
                  class="box-item"
                  effect="dark"
                  content="注：当变更通道是信用额度时，该笔明细关联的订单号将取当前最新一笔被用尽的订单，同时计费标准跟随这笔订单单价"
                  placement="top-start"
                >
                  <el-text
                    >关联子订单号<el-icon class="el-icon--right"> <QuestionFilled /> </el-icon
                  ></el-text>
                </el-tooltip>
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
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="180" label="产品名称" />
            <el-table-column prop="prodItemId" width="100" label="子产品ID" />
            <el-table-column prop="prodItemName" width="130" label="子产品名称" />
            <el-table-column width="160" label="产品抵扣模式">
              <template v-slot="scope">
                <span v-if="scope.row.deductionAttribute == 1">资源包抵扣</span>
                <span v-else-if="scope.row.deductionAttribute == 2">资金抵扣</span>
              </template>
            </el-table-column>
            <el-table-column prop="changeTime" :width="180" label="变更时间" />
            <el-table-column width="160" label="变更类型">
              <template v-slot="scope">
                <span v-if="scope.row.useType == 1">抵扣</span>
                <span v-else-if="scope.row.useType == 2">退还抵扣</span>
              </template>
            </el-table-column>
            <el-table-column prop="deductAmount" width="160" label="本次变更数量" v-if="searchData.deductionAttribute == 1" />
            <el-table-column prop="deductAmount" width="200" label="本次变更金额（元）" v-if="searchData.deductionAttribute == 2" />
            <el-table-column width="120" label="单位" v-if="searchData.deductionAttribute == 1">
              <template v-slot="scope">
                <el-text v-if="scope.row.deductionUnit == 1">条</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 2">点</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 3">token</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 4">单</el-text>
              </template>
            </el-table-column>
            <el-table-column prop="unitPrice" width="200" label="关联订单单价（元）" v-if="searchData.deductionAttribute == 1" />
            <el-table-column prop="orderNo" width="200" label="关联主订单号" />
            <el-table-column width="160" label="关联订单类型">
              <template v-slot="scope">
                <span v-if="scope.row.itemOrderType == 1">付费</span>
                <span v-else-if="scope.row.itemOrderType == 2">补缴</span>
                <span v-else-if="scope.row.itemOrderType == 4">试用</span>
                <span v-else-if="scope.row.itemOrderType == 5">赠送</span>
              </template>
            </el-table-column>
            <el-table-column prop="refId" width="200" label="业务侧一级单号" />
            <el-table-column prop="oneBusRefNo" width="200" label="业务侧二级单号" />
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
import { invokeGetAscriptionList, invokeGetAscriptionListMall } from '@/api/charge'
import { getProductBirList } from '@/api/order/product'
import { getMallList } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
const router = useRoute()
const use_Router = useRouter()
const mallid = router.query.mallID //项目层

let invokeTime = ref('')
let deductTime = ref('')
const mallList = reactive([])
const productBirList = reactive([])
const productBirItemList = ref([])
const searchData = reactive({
  deductTime1: '',
  deductTime2: '',
  orderNo: '',
  listNo: '',
  mallEntType: '',
  mallId: '',
  prodId: '',
  prodItemId: '',
  useType: '',
  refId: '',
  oneBusRefId: '',
  deductionAttribute: 1,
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
    deductTime1: '',
    deductTime2: '',
    orderNo: '',
    listNo: '',
    mallEntType: '',
    mallId: '',
    prodId: '',
    prodItemId: '',
    useType: '',
    refId: '',
    oneBusRefId: '',
    deductionAttribute: 1,
  })
  invokeTime.value = ''
  deductTime.value = ''
  searchFuc()
}
const productChange = (id: any) => {
  let item = productBirList.find((f) => f.id == id)
  productBirItemList.value = item.itemList ? item.itemList : []
  searchData.prodItemId = ''
}
// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      mallList.push({
        value: item.id,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    isSearchItem: 1,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id,
        prodCode: item.prodCode,
        prodName: item.prodName,
        itemList: item.itemList,
      })
    })
  }
}

const onDatePick = (data: string[]) => {
  searchData.deductTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.deductTime2 = data ? data[1] + ' 23:59:59' : ''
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
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  searchData.mallId = mallid ? mallid : searchData.mallId
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/charge/invoke/${mallid ? 'mall/' : ''}exportAscriptionList${obj2Param(req)}`
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = mallid ? await invokeGetAscriptionListMall(req) : await invokeGetAscriptionList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

onMounted(() => {
  // 初始进入后加载数据
  getMallData()
  getProductBirData()
})
onActivated(() => {
  // 调用时机为首次挂载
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
.blue-text {
  color: #409eff;
}
.pm-con {
  padding: 0 20px;
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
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
              <el-form-item label="操作人">
                <el-input v-model="searchData.creater" style="width: 80%" placeholder="请输入下单人账号" clearable></el-input>
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="操作时间">
                <el-date-picker
                  v-model="createTime"
                  @change="onDatePick"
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
              <el-form-item label="操作类型">
                <el-select v-model="searchData.chargeType" style="width: 80%" clearable placeholder="请选择">
                  <el-option :value="1" label="充值"></el-option>
                  <el-option :value="2" label="还账"></el-option>
                  <el-option :value="3" label="拨出"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="子订单编号">
                <el-input v-model="searchData.itemOrderNo" style="width: 80%" placeholder="请输入子订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.pmsOrderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24" v-if="!mallid">
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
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
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('CheckPmsChargeFeeListExport')" type="primary" @click="listExport"
          >导出数据</el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="listNo" width="200" label="流水单号" />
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
          <el-table-column width="120" label="操作类型">
            <template v-slot="scope">
              <el-text v-if="scope.row.chargeType == 1">充值</el-text>
              <el-text v-else-if="scope.row.chargeType == 2">还账</el-text>
              <el-text v-else-if="scope.row.chargeType == 3">拨出</el-text>
            </template>
          </el-table-column>
          <el-table-column width="160" label="金额类型">
            <template v-slot="scope">
              <span v-if="scope.row.feeType == 1">付费</span>
              <span v-else-if="scope.row.feeType == 2">免费</span>
            </template>
          </el-table-column>
          <el-table-column prop="chargeAmount" width="180" label="金额（元）" />
          <el-table-column prop="itemOrderNo" width="180" label="变更关联子订单号" />
          <el-table-column prop="pmsOrderNo" width="180" label="变更关联主订单号" />
          <el-table-column prop="creater" width="160" label="下单人" />
          <el-table-column prop="createTime" width="160" label="操作时间" />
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
import { feeGetPagerList, feeGetPagerListMall } from '@/api/charge'
import { getMallList } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getProductBirList } from '@/api/order/product'
const router = useRoute()
const use_Router = useRouter()
const mallid = router.query.mallID //项目层

let createTime = ref('')
const productBirList = reactive([])
const mallList = reactive([])

const searchData = reactive({
  chargeType: '',
  createTime1: '',
  createTime2: '',
  creater: '',
  itemOrderNo: '',
  mallEntType: '',
  mallId: '',
  pmsOrderNo: '',
  prodId: '',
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
    chargeType: '',
    createTime1: '',
    createTime2: '',
    creater: '',
    itemOrderNo: '',
    mallEntType: '',
    mallId: '',
    pmsOrderNo: '',
    prodId: '',
  })
  createTime.value = ''
  searchFuc()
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
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id,
        prodCode: item.prodCode,
        prodName: item.prodName,
      })
    })
  }
}

const onDatePick = (data: string[]) => {
  searchData.createTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.createTime2 = data ? data[1] + ' 23:59:59' : ''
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
  searchData.mallId = mallid ? mallid : searchData.mallId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/charge/fee/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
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
  var res: any = mallid ? await feeGetPagerListMall(req) : await feeGetPagerList(req)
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
  // 以及每次从缓存中被重新插入时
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

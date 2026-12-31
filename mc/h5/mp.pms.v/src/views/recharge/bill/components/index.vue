<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <el-radio-group v-model="searchData.billingType" size="large" @change="searchFuc()">
          <el-radio-button :label="1">日度账单</el-radio-button>
          <el-radio-button :label="2">月度账单</el-radio-button>
        </el-radio-group>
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
                  <el-date-picker
                    v-model="billTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品抵扣模式">
                  <el-select v-model="searchData.deductionAttribute" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="资源包订单"></el-option>
                    <el-option :value="2" label="资金订单"></el-option>
                  </el-select>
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
          <el-button
            plain
            size="small"
            v-if="
              table.pageData.length &&
              ((!mallid && checkPermission('CheckProductBillingGetExport')) || (mallid && checkPermission('CheckMallProductBillingGetExport')))
            "
            type="primary"
            @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="accountPeriod" width="280" label="账期" />
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="180" label="产品名称" />
            <el-table-column width="130" label="产品类型">
              <template v-slot="scope">
                <span v-if="scope.row.prodLable == 1">项目层产品</span>
                <span v-else-if="scope.row.prodLable == 2">集团层产品</span>
                <span v-else-if="scope.row.prodLable == 3">BI项目组产品</span>
              </template>
            </el-table-column>
            <el-table-column width="160" label="产品抵扣模式">
              <template v-slot="scope">
                <span v-if="scope.row.deductionAttribute == 1">资源包抵扣</span>
                <span v-else-if="scope.row.deductionAttribute == 2">资金抵扣</span>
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
            <el-table-column width="120" label="单位">
              <template v-slot="scope">
                <el-text v-if="scope.row.deductionUnit == 1">条</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 2">点</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 3">token</el-text>
                <el-text v-else-if="scope.row.deductionUnit == 4">单</el-text>
              </template>
            </el-table-column>
            <el-table-column prop="" width="180" label="实际抵扣付费数量">
              <template v-slot="scope">
                <span class="blue-text" @click="check(scope, 1)">{{ scope.row.payDeductionAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" width="180" label="实际抵扣赠送数量">
              <template v-slot="scope">
                <span class="blue-text" @click="check(scope, 2)">{{ scope.row.giveDeductionAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" width="180" label="实际抵扣试用数量">
              <template v-slot="scope">
                <span class="blue-text" @click="check(scope, 3)">{{ scope.row.trialDeductionAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" width="160" label="实际抵扣信用数量">
              <template v-slot="scope">
                <span class="blue-text" @click="check(scope, 4)">{{ scope.row.creditDeductionAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" fixed="right">
              <template v-slot="scope">
                <el-button type="text" size="small" v-if="checkPermission('')" @click="gotoAscList(scope.row.id)">查看明细</el-button>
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
    <el-dialog title="抵扣明细" v-model="dialogDetailVisible" width="45%" @close="dialogDetailVisible = false">
      <el-form :model="deductDetail" class="order-form">
        <el-form-item :label="deductDetail.label1" prop="contractDecimal" label-width="220px">
          <el-text>{{ deductDetail.value1 }}</el-text>
        </el-form-item>
        <el-form-item :label="deductDetail.label2" label-width="220px">
          <el-text>{{ deductDetail.value2 }}</el-text>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogDetailVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogDetailVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getProductBilling, getProductBillingMall, getProductDetailList } from '@/api/charge'
import { getMallList } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getProductBirList } from '@/api/order/product'
const router = useRoute()
const use_Router = useRouter()
const mallid = router.query.mallID //项目层

let billTime = ref('')
const productBirList = reactive([])
const mallList = reactive([])
let dialogDetailVisible = ref(false)
const deductDetail = reactive({
  label1: '',
  label2: '',
  value1: '',
  value2: '',
})

const searchData = reactive({
  billingType: 1,
  operateTime1: '',
  operateTime2: '',
  mallEntType: '',
  mallId: '',
  prodId: '',
  deductionAttribute: '',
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
const gotoAscList = (id: any) => {}
const check = async (scope: { row: any }, type: number) => {
  const res: any = await getMallList({ id: scope.row.id })
  if (res.d.bizCode === 1) {
    switch (type) {
      case 1:
        deductDetail.label1 = '流水抵扣付费数量'
        deductDetail.label2 = '流水退还付费抵扣数量'
        deductDetail.value1 = res.d.data.payDeductionAmount
        deductDetail.value2 = res.d.data.refundPayDeductionAmount
        break
      case 2:
        deductDetail.label1 = '流水抵扣赠送数量'
        deductDetail.label2 = '流水退还赠送抵扣数量'
        deductDetail.value1 = res.d.data.giveDeductionAmount
        deductDetail.value2 = res.d.data.refundGiveDeductionAmount
        break
      case 3:
        deductDetail.label1 = '流水抵扣试用数量'
        deductDetail.label2 = '流水退还试用抵扣数量'
        deductDetail.value1 = res.d.data.trialDeductionAmount
        deductDetail.value2 = res.d.data.refundTrialDeductionAmount
        break
      case 4:
        deductDetail.label1 = '流水抵扣信用数量'
        deductDetail.label2 = '流水退还信用抵扣数量'
        deductDetail.value1 = res.d.data.creditDeductionAmount
        deductDetail.value2 = res.d.data.refundCreditDeductionAmount
        break
    }
    dialogDetailVisible.value = true
  }
}
const resetSearchData = () => {
  Object.assign(searchData, {
    billingType: 1,
    operateTime1: '',
    operateTime2: '',
    mallEntType: '',
    mallId: '',
    prodId: '',
    deductionAttribute: '',
  })
  billTime.value = ''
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
  searchData.operateTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.operateTime2 = data ? data[1] + ' 23:59:59' : ''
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
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/charge/invoke/${mallid ? 'mall/' : ''}exportProductBilling${obj2Param(req)}`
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
  var res: any = mallid ? await getProductBillingMall(req) : await getProductBilling(req)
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
.pm-con {
  padding: 0 20px;
}
.blue-text {
  color: #409eff;
}
</style>

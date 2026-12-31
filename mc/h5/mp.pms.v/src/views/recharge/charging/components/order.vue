<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="180px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="产品">
                <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                  <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="流水单号">
                <el-input v-model="searchData.listNo" style="width: 80%" placeholder="请输入流水单号" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="流水单生成时间">
                <el-date-picker
                  v-model="invokeTime"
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
              <el-form-item label="流水单抵扣生成时间">
                <el-date-picker
                  v-model="deductTime"
                  @change="onDatePick($event, 1)"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="产品子项">
                <el-input v-model="searchData.prodItem" style="width: 80%" placeholder="请输入产品子项名称" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8" v-if="!mallid">
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8" v-if="!mallid">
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
        <el-button plain size="small" v-if="table.pageData.length && checkPermission('CheckPmsChargeInvokeListExport')" type="primary" @click="listExport"
          >导出流水单</el-button
        >
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="listNo" width="200" label="流水单号" />
          <el-table-column prop="prodId" width="100" label="产品ID" />
          <el-table-column prop="prodName" width="180" label="产品名称" />
          <el-table-column prop="prodItemId" width="100" label="子项ID" />
          <el-table-column prop="prodItemName" width="130" label="子项名称" />
          <el-table-column prop="mallId" width="100" label="项目ID" v-if="!mallid" />
          <el-table-column prop="mallName" width="180" label="项目名称" v-if="!mallid" />
          <el-table-column width="160" label="项目使用环境" v-if="!mallid">
            <template v-slot="scope">
              <span v-if="scope.row.mallEntType == 1">正式</span>
              <span v-else-if="scope.row.mallEntType == 2">测试</span>
            </template>
          </el-table-column>
          <el-table-column prop="invokeTime" :width="!mallid ? 180 : 200" label="流水单生成时间" />
          <el-table-column prop="deductTime" :width="!mallid ? 180 : 200" label="流水单抵扣成功时间" />
          <el-table-column :width="!mallid ? 160 : 200" label="流水单状态">
            <template v-slot="scope">
              <span v-if="scope.row.deductStatus == 0">失败</span>
              <span v-else-if="scope.row.deductStatus == 1">成功</span>
            </template>
          </el-table-column>
          <el-table-column prop="deductTotalCount" width="160" label="本次抵扣点数" />
          <el-table-column width="160" label="本次抵扣明细">
            <template v-slot="scope">
              <span class="blue-text" @click="check(scope)">查看</span>
            </template>
          </el-table-column>
          <el-table-column prop="supplier" width="180" label="供应商" v-if="!mallid" />
          <el-table-column width="120" label="供应商当次调用付费模式" v-if="!mallid">
            <template v-slot="scope">
              <el-text v-if="scope.row.supplierFeeType == 1">按量资源包</el-text>
              <el-text v-else-if="scope.row.supplierFeeType == 2">预充值按次</el-text>
            </template>
          </el-table-column>
          <el-table-column prop="supplierUnitPrice" width="180" label="调用当次调用供应商结算价(元)" v-if="!mallid" />
          <el-table-column prop="refId" width="180" label="业务侧自定义信息" v-if="!mallid" />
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
    <el-dialog title="查看本次抵扣明细" v-model="dialogDetailVisible" width="45%" @close="dialogDetailVisible = false">
      <el-form :model="deductDetail" class="order-form">
        <el-form-item label="流水单号" prop="contractDecimal" label-width="220px">
          <el-text>{{ deductDetail.listNo }}</el-text>
        </el-form-item>
        <el-form-item label="扣除数量（点）" prop="contractDecimal" label-width="220px">
          <el-text>{{ deductDetail.deductTotalCount }}</el-text>
        </el-form-item>
      </el-form>
      <el-table :data="deductDetail.list">
        <el-table-column type="index" label="编号" width="100" />
        <el-table-column width="150" label="抵扣来源">
          <template v-slot="scope">
            <span v-if="scope.row.deductType == 1">订单</span>
            <span v-else-if="scope.row.deductType == 2">信用额度</span>
          </template>
        </el-table-column>
        <el-table-column prop="deductCount" label="抵扣数量（点）" width="150" />
        <el-table-column prop="itemOrderNo" label="充值子订单号" width="150" />
        <el-table-column width="150" label="子订单类型">
          <template v-slot="scope">
            <span v-if="scope.row.itemOrderType == 1">首签</span>
            <span v-else-if="scope.row.itemOrderType == 2">补缴</span>
            <span v-else-if="scope.row.itemOrderType == 4">试用</span>
            <span v-else-if="scope.row.itemOrderType == 5">赠送</span>
          </template>
        </el-table-column>
        <el-table-column prop="contractNo" label="主订单关联合同编号" width="150" />
      </el-table>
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
import { invokePagerList, invokeDetail, invokePagerListMall } from '@/api/charge'
import { getProductBirList } from '@/api/order/product'
import { getMallList } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
const router = useRoute()
const use_Router = useRouter()
const mallid = router.query.mallID //项目层

let invokeTime = ref('')
let deductTime = ref('')
const mallList = reactive([])
const productBirList = reactive([])
let dialogDetailVisible = ref(false)

const searchData = reactive({
  deductTime1: '',
  deductTime2: '',
  invokeTime1: '',
  invokeTime2: '',
  listNo: '',
  mallEntType: '',
  mallId: '',
  prodId: '',
  prodItem: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const deductDetail = reactive({
  id: 0,
  listNo: '',
  deductTotalCount: '',
  list: [],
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
    invokeTime1: '',
    invokeTime2: '',
    listNo: '',
    mallEntType: '',
    mallId: '',
    prodId: '',
    prodItem: '',
  })
  invokeTime.value = ''
  deductTime.value = ''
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

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 0:
      searchData.invokeTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.invokeTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 1:
      searchData.deductTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.deductTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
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
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/charge/invoke/${mallid ? 'mall/' : ''}export${obj2Param(req)}`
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
  var res: any = mallid ? await invokePagerListMall(req) : await invokePagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

const check = async (scope: { row: { id: number; listNo: any; deductTotalCount: any } }) => {
  deductDetail.id = scope.row.id
  deductDetail.listNo = scope.row.listNo
  deductDetail.deductTotalCount = scope.row.deductTotalCount
  var res: any = await invokeDetail({ id: deductDetail.id })
  if (res.m == 1 && res.d.bizCode == 1) {
    deductDetail.list = res.d.data
  }
  dialogDetailVisible.value = true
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
</style>

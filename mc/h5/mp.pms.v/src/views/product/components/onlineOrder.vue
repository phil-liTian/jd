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
              <el-form-item label="主订单编号">
                <el-input v-model="searchData.parentOrderNo" style="width: 80%" placeholder="请输入主订单编号" clearable></el-input>
              </el-form-item>
            </el-col>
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
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="订单开始时间" class="timepicker">
                <el-date-picker
                  v-model="startTime"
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
                  v-model="endTime"
                  @change="(val) => onDatePick(val, 'failure')"
                  type="daterange"
                  range-separator="至"
                  style="width: 80%"
                  value-format="YYYY-MM-DD"
                ></el-date-picker>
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
              <el-form-item label="项目">
                <el-select-v2 v-model="searchData.mallId" :options="dataList.mallList" clearable filterable placeholder="请选择" style="width: 80%" />
              </el-form-item>
            </el-col>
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
          <el-table-column prop="orderNo" width="200" label="子订单编号" />
          <el-table-column prop="parentOrderNo" width="200" label="主订单编号" />
          <el-table-column prop="prodLabel" width="200" label="产品类型">
            <template #default="scope">
              {{ getProductTypeText(scope.row.prodLabel) }}
            </template>
          </el-table-column>
          <el-table-column prop="prodId" width="200" label="产品ID" />
          <el-table-column prop="prodName" width="200" label="产品名称" />
          <el-table-column prop="startTime" width="160" label="订单开始时间" />
          <el-table-column prop="endTime" width="160" label="订单结束时间" />
          <el-table-column prop="malls" width="200" label="项目ID"/>
          <el-table-column prop="groups" width="200" label="集团ID" />
          <el-table-column prop="projects" width="200" label="BI项目组ID" />
          <el-table-column prop="jdOrderInfoId" width="200" label="线上订单明细ID" />
          <el-table-column prop="orderTime" width="200" label="下单时间" />
          <el-table-column prop="userPin" width="200" label="下单用户Pin" />
          <el-table-column prop="customerName" width="200" label="客商主体" />
          <el-table-column prop="jdOrderId" width="200" label="线上主订单ID" />
          <el-table-column prop="optArea" width="200" label="运营区域" />
          <el-table-column prop="saleErp" width="200" label="销售ERP" />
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
import { orderOnlineItemgetPagerList, orderOnlineItemgetPagerListCount } from '@/api/order/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ArrowDown } from '@element-plus/icons'
import { useRouter, useRoute } from 'vue-router'
import { initOperate, obj2Param } from './util/orderUtil'
import { ElMessageBox, ElMessage } from 'element-plus'

const use_Router = useRouter()
const router = useRoute()
defineProps(['dataList'])

let orderTime = ref('')
let successTime = ref('')
let startTime = ref('')
let endTime = ref('')

const searchData = reactive({
  orderNo: '',
  detailId:'',
  jdOrderId:'',
  jdOrderInfoId:'',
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
  parentOrderNo:'',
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
  extensions: {
    waitApCount: 0,
  },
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
  startTime.value = ''
  endTime.value = ''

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

// 产品类型映射函数
const getProductTypeText = (prodLabel: number | string): string => {
  const typeMap: { [key: string]: string } = {
    '1': '项目产品',
    '2': '集团产品',
    '3': '数据产品'
  }
  return typeMap[String(prodLabel)] || String(prodLabel)
}

// 导出
const listExport = async() => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }

  const res = await orderOnlineItemgetPagerListCount(req)
  
  if (res.m == 1 && res.d.bizCode == 1) {
    location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/online/item/export${obj2Param(req)}`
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
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, orderType: 5 },
  }
  var res: any = await orderOnlineItemgetPagerList(req)
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    const processedData = res.d.data.data.map(item => {
      // 格式化字段显示
      item.malls = item.mallId && item.mallName ? `[${item.mallId}]${item.mallName}` : ''
      item.groups = item.groupId && item.groupName ? `[${item.groupId}]${item.groupName}` : ''
      item.projects = item.projectId && item.projectName ? `[${item.projectId}]${item.projectName}` : ''
      
      // 保持原有的操作按钮
      return {
        ...item,
        operate: [{
          type: 3,
          name: '查看主订单'
        }]
      }
    })
    table.pageData = processedData
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

const operate = (name: string, scope: { row: { id: number; parentOrderNo: any; orderType: any } }) => {
  switch (name) {
    case '查看主订单':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/order/manage?orderNo=${scope.row.parentOrderNo}&orderType=6`)
      break
  }
}
onMounted(() => {
})
onActivated(() => {
  // 调用时机为首次挂载
  // 以及每次从缓存中被重新插入时
  searchData.parentOrderNo = router.query.orderNo && router.query.orderType === '6' ? router.query.orderNo : searchData.orderNo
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

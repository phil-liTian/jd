<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>专用金充值记录</h1>
        <span class="text-btn" @click="$router.go(-1)">
          <el-icon>
            <Back />
          </el-icon>
          <span>返回上一级</span>
        </span>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="150px" size="large">
          <p class="sub-title">专用金信息</p>
          <el-row :gutter="24">
            <el-col :span="7">
              <el-form-item label="专用金账号："> {{ detailInfo.accountNo }} </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="专用金模板名称："> {{ detailInfo.templateName }} </el-form-item>
            </el-col>
            <el-col :span="4">
              <el-form-item label="专用金余额（元）："> {{ detailInfo.overAmount }} </el-form-item>
            </el-col>
            <el-col :span="4">
              <el-form-item label="钱包余额（元）："> {{ detailInfo.walletTotalOverAmount }} </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <div class="mg-result-box">
        <el-table :data="listTable.data" class="dialogTable" style="width: 100%">
          <el-table-column prop="userId" label="用户ID" width="180"> </el-table-column>
          <el-table-column prop="mobile" label="用户手机号" width="180"> </el-table-column>
          <el-table-column prop="createTime" label="充值时间" width="180"> </el-table-column>
          <el-table-column prop="amount" label="充值金额（元）" width="180"> </el-table-column>
          <el-table-column prop="orderStatusDesc" label="订单状态" width="180"> </el-table-column>
          <el-table-column label="充值订单号" show-overflow-tooltip>
            <template v-slot="scope">
              <el-button type="primary" link @click="toOrderDet(scope.row)">{{ scope.row.orderNo }}</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="listTable.pageIndex" v-model:limit="listTable.pageSize" :total="listTable.totalCount"
          @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import type { FormInstance, Action } from 'element-plus'
const route = useRoute()
const use_Router = useRouter()
const mallId = ref(route.query.mallID || 0)
const searchFormRef = ref<FormInstance>()
const ruleFormRef = ref<FormInstance>()
const activeName = ref('shop')
const dialogObj = ref({
  show: false,
  type: 'add',
})
const visible = ref(false)
const visibletop = ref(false)

const dialogFormVisible = ref(false)
const fileList = ref([])
const putInForm = ref({ url: '', id: 0, mallId: 0 })
const isPuting = ref(false)
//列表
let listTable = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
//查询条件
let listHeaders = ref<any>({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  accountNo: '',
})

let detailInfo = ref<any>({
  accountNo: '',
  templateName: '',
  overAmount: 0,
  walletTotalOverAmount: 0,
  mallId: 0,
})

const id = ref(route.query.id)
onMounted(() => {
  getFundDetailData()
})

const getFundDetailData = async () => {
  const res: any = await getFundDetail({
    id: id.value, mallId: mallId.value,
  })
  if (res?.bizCode === 1) {
    detailInfo.value = res.data
    listHeaders.value.pageIndex = 1
    listHeaders.value.pageSize = 10
    listHeaders.value.accountNo = detailInfo.value.accountNo
    listHeaders.value.mallId = detailInfo.value.mallId
    mallId.value = detailInfo.value.mallId
    getOrderListData()
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}

async function getOrderListData() {
  const res: any = await getOrderList(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
  visible.value = true
}

async function toOrderDet(row: any) {
  use_Router.push({
    name: 'alipayfund-orderList',
    query: {
      mallID: mallId.value,
      orderNo: row.orderNo,
    },
  })
}

const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getOrderListData()
}
</script>
<style lang="scss" scoped></style>

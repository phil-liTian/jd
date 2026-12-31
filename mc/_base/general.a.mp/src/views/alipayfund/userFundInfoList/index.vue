<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-tabcon-box">
        <div class="mg-search-box">
          <el-form ref="searchFormRef" label-width="120px"  :model="listHeaders">
            <el-row :gutter="24">
              <el-col :span="6">
                <el-form-item label="用户ID" prop="userId">
                  <el-input class="wd-120" type="number" v-model="listHeaders.userId" placeholder="用户ID" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="手机号" prop="mobile">
                  <el-input class="wd-120" v-model="listHeaders.mobile" clearable placeholder="手机号" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金账号" prop="accountNo">
                  <el-input class="wd-120" v-model="listHeaders.accountNo" clearable placeholder="专用金账号" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="支付宝钱包ID" prop="walletTemplateId">
                  <el-input class="wd-120" v-model="listHeaders.walletTemplateId" clearable placeholder="支付宝钱包ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金名称" prop="templateName">
                  <el-input class="wd-120" v-model="listHeaders.templateName" clearable placeholder="专用金名称" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="订单编号" prop="orderNo">
                  <el-input class="wd-120" v-model="listHeaders.orderNo" clearable placeholder="订单编号" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态" prop="fundStatus">
                  <el-select v-model="listHeaders.fundStatus" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option v-for="item in fundStatusArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="专用金分类" prop="categoryId">
                  <el-select v-model="listHeaders.categoryId" class="wd-320" style="max-width: 100%" clearable placeholder="请选择专用金分类">
                    <el-option v-for="item in categoryList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="16">
                <el-form-item label="专用金余额" prop="minOverAmount">
                  <el-input style="width: 200px" v-model="listHeaders.minOverAmount" placeholder="额度" number clearable /> --
                  <el-input style="width: 200px" v-model="listHeaders.maxOverAmount" placeholder="额度" number clearable />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" type="primary" plain icon="Search" round @click="handleSearch">查询</el-button>
              <el-button size="default" type="primary" plain icon="RefreshLeft" round @click="handleReset(searchFormRef)">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button icon="Download"  style="margin-right: 15px"  type="primary" @click="exportExcel()">导出</el-button>
          <el-button icon="Refresh"  style="margin-right: 15px"  type="primary" @click="handleSearch">刷新</el-button>
        </div>
        <div class="mg-result-box">
          <el-table :data="listTable.data" ref="multipleTable" stripe highlight-current-row>
            <el-table-column label="专用金账号" width="250" prop="accountNo">
              <template v-slot="scope">
                <el-button type="primary" link @click="toOrderDetail(scope.row)">{{ scope.row.accountNo }}</el-button>
              </template>
            </el-table-column>
            <el-table-column label="专用金模板编号" width="180" prop="templateId"></el-table-column>
            <el-table-column label="支付宝钱包ID" width="250" prop="walletTemplateId" />
            <el-table-column label="专用金分类" width="180" prop="categoryId">
              <template v-slot="scope">
                <span>{{ categoryList.find((item: any) => item.id === scope.row.categoryId)?.name }}</span>
              </template>
            </el-table-column>
            <el-table-column label="专用金名称" width="180" prop="templateName"> </el-table-column>
            <el-table-column label="用户ID" width="80" prop="userId"> </el-table-column>
            <el-table-column label="手机号" width="120" prop="mobile"> </el-table-column>
            <el-table-column label="累计充值总额（元）" width="180" prop="sumAmount"> </el-table-column>
            <el-table-column label="专用金余额（元）" width="180" prop="overAmount"> </el-table-column>
            <el-table-column label="专用金开通时间" width="180" prop="openAnTime"> </el-table-column>
            <el-table-column label="专用金类型" width="180" prop="serviceType">
              <template v-slot="scope">
                <span>{{ scope.row.serviceType === 1 ? '用户直充' : '商户代充' }}</span>
              </template>
            </el-table-column>
            <el-table-column label="适用范围" width="180" prop="verifiType">
              <template v-slot="scope">
                <span>{{ verifyArr.find((item: any) => item.id === scope.row.verifiType)?.name }}</span>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="110" prop="fundStatus">
              <template v-slot="scope">
                <span>{{ fundStatusArr.find((item: any) => item.id === scope.row.fundStatus)?.name }}</span>
              </template>
            </el-table-column>
            <el-table-column fixed="right" min-width="180" label="操作">
              <template v-slot="scope">
                <el-button type="primary" link  @click="ConsumeClick(scope.row.id)">消费记录</el-button>
                <el-button type="primary" link  @click="TopUpClick(scope.row.id)">充值记录</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-model:page="listTable.pageIndex" v-model:limit="listTable.pageSize" :total="listTable.totalCount" @pagination="doPagination" />
        </div>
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
const visible = ref(false)
const visibletop = ref(false)
const verifyArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '全场通用（单项目）' },
  { id: 2, name: '按商户（单项目）' },
  { id: 3, name: '全场通用（集团）' },
  { id: 4, name: '按商户（集团）' },
])
const fundStatusArr = ref([
  { id: 0, name: '全部' },
  // { id: 1, name: '草稿' },
  { id: 2, name: '正常' },
  { id: 3, name: '已用完' },
  { id: 4, name: '已过期' },
])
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
  userId: '',
  mobile: '',
  cardNo: '',
  templateName: '',
  orderNo: '',
  fundStatus: '',
  categoryId: '',
  minOverAmount: '',
  maxOverAmount: '',
  accountNo: '',
  walletTemplateId: '',
})

let detailInfo = ref<any>({
  accountNo: '',
  templateName: '',
  overAmount: 0,
})
let consumeList: any = []
let topUpList: any = []

//分类列表
const categoryHeaders = ref<any>({
  bizStatus: 0,
  mallId: mallId.value,
  pageIndex: 1,
  pageSize: 1000,
})
onMounted(() => {
  listHeaders.value.accountNo = route.query.accountNo
  getList()
  getCategoryList()
})
//获取明细列表
async function getList() {
  const res: any = await getUserInfoListAPI(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}
//获取分类列表
const categoryList = ref<any>([])
async function getCategoryList() {
  const res: any = await getCategoryListAPI(categoryHeaders.value)
  if (res?.bizCode === 1) {
    categoryList.value = res.data.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}
function handleSearch() {
  listHeaders.value.pageIndex = 1
  listTable.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
async function handleReset(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
  handleSearch()
}

const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getList()
}
//消费记录跳转
async function ConsumeClick(id: number) {
  use_Router.push({
    name: 'alipayfund-userFundInfoConsumeList',
    query: {
      id: id,
      mallID: mallId.value,
    },
  })
}

//充值记录跳转
async function TopUpClick(id: number) {
  use_Router.push({
    name: 'alipayfund-userFundInfoOrderList',
    query: {
      id: id,
      mallID: mallId.value,
    },
  })
}

async function exportExcel() {
  let res: any = await downloadFundUserInfoListAPI(listHeaders.value)
  let tipsObj = { type: 'success', text: '' }
  if (res?.bizCode === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?'
  } else if (res?.bizCode === 2000) {
    tipsObj = { type: 'error', text: res?.msg || '任务生成成功, 是否前往下载中心?' }
  } else {
    ElMessage.error(res?.msg || '导出失败，请重试！')
    return
  }
  ElMessageBox({
    title: '提示',
    message: tipsObj.text,
    type: tipsObj.type === 'error' ? 'error' : 'success',
    showCancelButton: true,
    center: true,
  }).then(() => {
    // 跳转到下载中心
    var url = `${config.local}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`
    window.open(url)
    console.log('跳转到下载中心')
  })
}

async function toOrderDetail(row: any) {
  use_Router.push({
    name: 'alipayfund-orderList',
    query: {
      mallID: mallId.value,
      accountNo: row.accountNo,
    },
  })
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
</script>
<style lang="scss" scoped></style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="activeForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属商场" prop="mallId">
                <el-select filterable v-model="activeForm.mallId" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in mallIDList" :key="item.id" :value="item.id" :label="item.nameN"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="京东门店ID" prop="jdShopId">
                <el-input class="wd-320" v-model="activeForm.jdShopId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="京东订单ID" prop="jdOrderId">
                <el-input class="wd-320" v-model="activeForm.jdOrderId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="SKU ID" prop="jdSkuId">
                <el-input class="wd-320" v-model="activeForm.jdSkuId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商品ID" prop="jdWareId">
                <el-input class="wd-320" v-model="activeForm.jdWareId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="券码" prop="code">
                <el-input class="wd-320" v-model="activeForm.code" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户手机号" prop="mobile">
                <el-input class="wd-320" v-model="activeForm.mobile" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="UID" prop="userId">
                <el-input class="wd-320" v-model="activeForm.userId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="核销方" prop="verification">
                <el-select v-model="activeForm.verification" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in verifyType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态" prop="jdStatus">
                <el-select v-model="activeForm.useState" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in userStatus" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" round @click="submitForm" :icon="Search">查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission('jdshop_coupon_listexport')">
        <el-button plain type="primary" @click="handleExport">导出报表</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="max-width: 100%">
          <el-table-column label="所属商场" width="200" prop="mallName">
            <template v-slot="scope">{{ `[${scope.row.mallId}]${scope.row.mallName}` }}</template>
          </el-table-column>
          <el-table-column label="京东门店ID" width="180" prop="jdShopId"></el-table-column>
          <el-table-column label="京东订单ID" width="180" prop="jdOrderId"></el-table-column>
          <el-table-column label="SKUID" width="180" prop="jdSkuId"></el-table-column>
          <el-table-column label="SKU名称" width="180" prop="jdSkuName"></el-table-column>
          <el-table-column label="商品ID" width="180" prop="jdWareId"> </el-table-column>
          <el-table-column label="商品名称" width="300" prop="jdWareTitle"> </el-table-column>
          <el-table-column label="京东价格" width="180" prop="jdPrice"> </el-table-column>
          <el-table-column label="备注" width="180" prop="desc">
            <template v-slot="scope">
              <el-tooltip :content="scope.row.desc" placement="bottom" effect="light" :disabled="scope.row.desc.length < 10">
                <el-link type="primary" :underline="false">{{ scope.row.desc.length > 10 ? scope.row.desc.substring(0, 10) : scope.row.desc }}</el-link></el-tooltip
              >
            </template>
          </el-table-column>
          <el-table-column label="券码" width="180" prop="code"></el-table-column>
          <el-table-column label="券状态" width="180" prop="useState">
            <template v-slot="scope">{{ userStatus.find((item: any) => item.id === scope.row.useState)?.name }}</template>
          </el-table-column>
          <el-table-column label="用户手机号" width="180" prop="mobile"></el-table-column>
          <el-table-column label="UID" width="180">
            <template v-slot="scope">
              <el-link type="primary" :underline="false" :href="`${goUserURL}mallID=${scope.row.mallId}&userid=${scope.row.userId}`">{{ scope.row.userId }}</el-link></template
            >
          </el-table-column>
          <el-table-column label="用户实付金额" width="180" prop="userPaid"></el-table-column>
          <el-table-column label="佣金" width="180" prop="platCommission"></el-table-column>
          <el-table-column label="购买时间" width="180" prop="orderCreateDate"></el-table-column>
          <el-table-column label="可核销方" width="180" prop="verifiDesc"></el-table-column>
          <el-table-column label="结算价" width="180" prop="settlePrice"> </el-table-column>
          <el-table-column label="核销时间" width="300" prop="useTime"> </el-table-column>
          <el-table-column label="核销方" width="300" prop="useInfoDesc"> </el-table-column>
          <el-table-column label="买单金额" width="180" prop="jdOrderPrice"></el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
const goUserURL = ref(`https://user.${config.cookie}/Member/UserInfoDetail?`)
const activeStatus = ref([
  { name: '全部', id: 0 },
  { name: '下架', id: 2 },
  { name: '上架', id: 1 },
  { name: '删除', id: 4 },
])
const userStatus = ref([
  { name: '全部', id: 0 },
  { name: '正常', id: 1 },
  { name: '已使用', id: 2 },
  { name: '已退款', id: 3 },
])
const verifyType = ref([
  { name: '全部', id: 0 },
  { name: '商场', id: 2 },
  { name: '商家', id: 3 },
])

const activeForm = ref({
  code: '',
  jdOrderId: '',
  jdShopId: '',
  jdSkuId: '',
  jdWareId: '',
  mallId: '',
  mobile: '',
  orderId: '',
  useState: '',
  userId: '',
  verification: '',
  jdStatus: '',
})
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const submitForm = () => {
  getData()
}

const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
    }))
  }
}
async function getData() {
  const res: any = await getDetailsAPI({
    pageIndex: tableData.value.pageIndex,
    pageSize: tableData.value.pageSize,
    ...activeForm.value,
  })
  if (res.bizCode === 1) {
    let result = res.data.data
    result.forEach((item: any) => {})
    tableData.value.data = res.data?.data || []
    tableData.value.totalCount = res.data?.totalCount || 0
  }
}
//导出
async function handleExport() {
  const res: any = await exPortDetailsAPI({
    pageIndex: tableData.value.pageIndex,
    pageSize: tableData.value.pageSize,
    ...activeForm.value,
  })
  if (res?.bizCode == 1) {
    ElMessage({
      type: 'success',
      message: '导出成功',
    })
    window.open(`${config.local}/a/home/export/list`)
  } else {
    ElMessage({
      type: 'error',
      message: res?.msg || '导出失败',
    })
  }
}
//翻页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getData()
}
onMounted(() => {
  getData()
  getMallList()
})
</script>
<style lang="scss"></style>

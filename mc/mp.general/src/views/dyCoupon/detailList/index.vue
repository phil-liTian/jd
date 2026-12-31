<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="activeForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属项目" prop="mallId">
                <el-select filterable v-model="activeForm.mallId" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in mallIDList" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="SKU ID" prop="dySkuId">
                <el-input class="wd-320" v-model="activeForm.dySkuId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="商品ID" prop="productId">
                <el-input class="wd-320" v-model="activeForm.productId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音主订单ID" prop="dyOrderId">
                <el-input class="wd-320" v-model="activeForm.dyOrderId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音券订单ID" prop="dyCouponOrderId">
                <el-input class="wd-320" v-model="activeForm.dyCouponOrderId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音商家ID" prop="dyAccountId">
                <el-input class="wd-320" v-model="activeForm.dyAccountId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="抖音门店ID" prop="dyMdId">
                <el-input class="wd-320" v-model="activeForm.dyMdId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="券码" prop="dyCode">
                <el-input class="wd-320" v-model="activeForm.dyCode" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="券ID" prop="dyCertificateId">
                <el-input class="wd-320" v-model="activeForm.dyCertificateId" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态" prop="dyStatus">
                <el-select v-model="activeForm.dyStatus" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in userStatus" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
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
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" style="margin-right: 15px" :icon="Search" @click="submitForm">查询</el-button>
            <el-button size="default" style="margin-right: 15px" @click="resetForm(activeFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission('dyshop_code_list_export')">
        <el-button plain type="primary" @click="handleExport">导出报表</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="max-width: 100%">
          <el-table-column label="所属项目" width="180" prop="mallName"> </el-table-column>
          <el-table-column label="项目ID" width="100" prop="mallId"> </el-table-column>
          <el-table-column label="抖音商家ID" width="180" prop="dyAccountId"></el-table-column>
          <el-table-column label="抖音门店ID" width="180" prop="dyMdId"></el-table-column>
          <el-table-column label="抖音主订单ID" width="180" prop="dyOrderId"></el-table-column>
          <el-table-column label="抖音券订单ID" width="180" prop="dyCouponOrderId"></el-table-column>
          <el-table-column label="抖音SKUID" width="180" prop="dySkuId"></el-table-column>
          <el-table-column label="抖音SKU名称" width="180" prop="dySkuName"></el-table-column>
          <el-table-column label="商品ID" width="180" prop="productId"> </el-table-column>
          <el-table-column label="商品名称" width="180" prop="productName"> </el-table-column>
          <el-table-column label="抖音子单原价" width="180" prop="dyOriginalAmount"></el-table-column>
          <el-table-column label="备注" width="180" prop="desc">
            <template v-slot="scope">
              <el-tooltip :content="scope.row.desc" placement="bottom" effect="light" :disabled="scope.row.desc.length < 10">
                <el-link type="primary" :underline="false">{{ scope.row.desc.length > 10 ? scope.row.desc.substring(0, 10) : scope.row.desc }}</el-link></el-tooltip
              >
            </template>
          </el-table-column>
          <el-table-column label="券ID" width="180" prop="dyCertificateId"></el-table-column>
          <el-table-column label="券码" width="180" prop="dyCode"></el-table-column>
          <el-table-column label="券状态" width="180" prop="dyStatus">
            <template v-slot="scope">{{ userStatus.find((item: any) => item.id === scope.row.dyStatus)?.name }}</template>
          </el-table-column>
          <el-table-column label="用户手机号" width="180" prop="mobile"></el-table-column>
          <el-table-column label="UID" width="180">
            <template v-slot="scope">
              <el-link type="primary" :underline="false" :href="`${goUserURL}mallID=${scope.row.mallId}&userid=${scope.row.userId}`">{{ scope.row.userId }}</el-link></template
            >
          </el-table-column>
          <el-table-column label="用户实付金额" width="180" prop="dyPayAmount"></el-table-column>
          <el-table-column label="购买时间" width="180" prop="payTime"></el-table-column>
          <el-table-column label="可核销方" width="180" prop="canVerification"></el-table-column>
          <el-table-column label="结算价" width="180" prop="settlePrice"> </el-table-column>
          <el-table-column label="核销时间" width="300" prop="verifyTime"> </el-table-column>
          <el-table-column label="核销方" width="300" prop="verification"> </el-table-column>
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
const activeFormRef = ref<FormInstance>()

const userStatus = ref([
  { name: '全部', id: 0 },
  { name: '正常', id: 1 },
  { name: '已使用', id: 2 },
  { name: '退款申请中', id: 3 },
  { name: '退款成功', id: 4 },
  { name: '退款失败', id: 5 },
  { name: '退款中', id: 6 },
])
const verifyType = ref([
  { name: '全部', id: 0 },
  { name: '商场', id: 2 },
  { name: '商家', id: 3 },
])

const activeForm = ref({
  dyCode: '',
  dyMdId: '',
  dyOrderId: '',
  dyAccountId: '',
  dySkuId: '',
  productId: '',
  mallId: '',
  mobile: '',
  dyCouponOrderId: '',
  dyCertificateId: '',
  dyStatus: '',
  userId: '',
  verification: '',
})
const tableData = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
//重置
async function resetForm(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
}
const submitForm = (formEl: FormInstance | undefined) => {
  getData()
}

const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data
  }
}
async function getData() {
  const res: any = await getdyDetailsAPI({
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
  const res: any = await exPortdyDetailsAPI({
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

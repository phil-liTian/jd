<template>
  <el-card  >
    <h3>抖音券明细</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="订单号" prop="OrderNo">
            <el-input v-model="formData.OrderNo" placeholder="请输入订单号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="抖音码" prop="VCode">
            <el-input v-model="formData.VCode" placeholder="请输入抖音码" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="核销商户ID" prop="VerifyShopID">
            <el-input v-model="formData.VerifyShopID" placeholder="请输入核销商户" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="核销状态" prop="Status">
            <el-select v-model="formData.Status" placeholder="请选择核销状态" clearable style="width: 100%" filterable>
              <el-option label="全部" value="" />
              <el-option label="待核销" value="1" />
              <el-option label="已退款" value="3" />
              <el-option label="已冻结" value="4" />
              <el-option label="已核销" value="5" />
              <el-option label="已过期" value="6" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="发券时间" prop="IssueDateRange">
            <el-date-picker
              v-model="issueDateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="defaultTime"
              style="width: 100%"
              @change="handleIssueDateChange"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="核销时间" prop="VerifyDateRange">
            <el-date-picker
              v-model="verifyDateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="defaultTime"
              style="width: 100%"
              @change="handleVerifyDateChange"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" :icon="Download" @click="handleExport">导出Excel</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" border style="width: 100%" v-loading="tableData.listLoading">
          <el-table-column prop="OrderNo" label="订单编号" align="center" width="150" />
          <el-table-column prop="ProductName" label="商品名称" align="center" min-width="200" show-overflow-tooltip />
          <el-table-column prop="VCode" label="抖音码" align="center" width="120" />
          <el-table-column prop="VerifyStatus" label="核销状态" align="center" width="100" />
          <el-table-column label="核销商户" align="center" width="180">
            <template #default="{ row }">
              {{ row.VerifyShopName }}{{ row.VerifyShopID > 0 ? '(' + row.VerifyShopID + ')' : '' }}
            </template>
          </el-table-column>
          <el-table-column prop="VerifyTime" label="核销时间" align="center" width="180">
            <template #default="{ row }">
              {{ formatTime(row.VerifyTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="VerifyUser" label="核销人" align="center" width="120" />
          <el-table-column prop="CreateTime" label="发券时间" align="center" width="180">
            <template #default="{ row }">
              {{ formatTime(row.CreateTime) }}
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import store from '@/store'
import { ElMessage } from 'element-plus'
import { Search, Refresh, RefreshLeft, Download } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { OrderCouponQueryListAPI, OrderCouponExportAPI } from './api'
import type { SearchForm, CouponItem } from './etypes'

const formRef = ref()
const router = useRouter()
const issueDateRange = ref<[string, string] | []>([])
const verifyDateRange = ref<[string, string] | []>([])

const defaultTime = reactive([
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59)
])

const formData = ref<SearchForm>({
  mallId: store.getters.mallId,
  shopId: '',
  OrderNo: '',
  VCode: '',
  Status: '',
  StartTime: '',
  EndTime: '',
  VerifyShopID: '',
  VerifyStartTime: '',
  VerifyEndTime: '',
  pageIndex: 1,
  pageSize: 10
})

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: false
})

const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const handleIssueDateChange = (dates: [string, string] | null) => {
  if (dates && dates.length === 2) {
    formData.value.StartTime = dates[0]
    formData.value.EndTime = dates[1]
  } else {
    formData.value.StartTime = ''
    formData.value.EndTime = ''
  }
}

const handleVerifyDateChange = (dates: [string, string] | null) => {
  if (dates && dates.length === 2) {
    formData.value.VerifyStartTime = dates[0]
    formData.value.VerifyEndTime = dates[1]
  } else {
    formData.value.VerifyStartTime = ''
    formData.value.VerifyEndTime = ''
  }
}

const getList = async () => {
  tableData.value.listLoading = true
  console.log('请求参数 formData:', JSON.stringify(formData.value, null, 2))
  try {
    const res: any = await OrderCouponQueryListAPI(formData.value)
    if (res.Code === 1) {
      tableData.value.data = res.Data || []
      tableData.value.totalCount = res.Count || 0
    } else {
      ElMessage.error(res.Message || '获取数据失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取数据失败')
  } finally {
    tableData.value.listLoading = false
  }
}

const handleSearch = () => {
  formData.value.pageIndex = 1
  getList()
}

const handleReset = () => {
  formData.value.OrderNo = ''
  formData.value.VCode = ''
  formData.value.Status = ''
  formData.value.VerifyShopID = ''
  formData.value.StartTime = ''
  formData.value.EndTime = ''
  formData.value.VerifyStartTime = ''
  formData.value.VerifyEndTime = ''
  issueDateRange.value = []
  verifyDateRange.value = []
  formData.value.pageIndex = 1
  getList()
}

const handleRefresh = () => {
  getList()
}

const handleExport = async () => {
  const res: any = await OrderCouponExportAPI(formData.value)
  handlerExportCommon(res)

}

const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList()
}

onMounted(() => {
  // 设置发券时间默认值：开始时间为当前日期一个月前的00:00:00，结束时间为当前时间23:59:59
  const now = dayjs()
  const oneMonthAgo = now.subtract(1, 'month')
  issueDateRange.value = [
    oneMonthAgo.format('YYYY-MM-DD 00:00:00'),
    now.format('YYYY-MM-DD 23:59:59')
  ]
  formData.value.StartTime = issueDateRange.value[0]
  formData.value.EndTime = issueDateRange.value[1]
  
  getList()
})
</script>

<style scoped lang="scss"></style>
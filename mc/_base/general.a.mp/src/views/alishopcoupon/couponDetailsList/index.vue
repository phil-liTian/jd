<template>
  <el-card style="margin: 0 12px">
    <h3>券详情列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="支付宝UID：" prop="alipayUid">
            <el-input v-model="formData.alipayUid" placeholder="请输入支付宝UID" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="用户名：" prop="username">
            <el-input v-model="formData.username" placeholder="请输入用户名" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="券状态：" prop="couponStatus">
            <el-select v-model="formData.couponStatus" placeholder="请选择券状态" clearable>
              <el-option v-for="item in statusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="发券时间：" prop="sendTimeRange">
            <el-date-picker
              v-model="formData.sendTimeRange"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="核销时间：" prop="useTimeRange">
            <el-date-picker
              v-model="formData.useTimeRange"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
            />
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="活动名称：" prop="activityName">
            <el-input v-model="formData.activityName" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button plain type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
    </el-form>
    <el-table :data="tableData.data" stripe style="width: 100%">
      <el-table-column prop="thirdId" label="活动ID" width="260" />
      <el-table-column prop="activityName" label="活动名称" width="150" />

      <el-table-column prop="couponType" label="券类型" width="120">
        <template #default="{ row }">
          {{ getCouponTypeText(row.type) }}
        </template>
      </el-table-column>
      <el-table-column prop="thirdUId" label="支付宝UID" width="120" />
      <el-table-column prop="userName" label="用户名" width="120" />
      <el-table-column prop="mobile" label="手机号" width="120" />
      <el-table-column prop="receiveTime" label="发券时间" width="180" />
      <el-table-column prop="useTime" label="核销时间" width="180" />
      <el-table-column prop="couponCode" label="券码" width="180" />
      <el-table-column prop="count" label="数量" width="80" />
      <el-table-column prop="couponStatus" label="券状态" width="120">
        <template #default="{ row }">
          {{ getCouponStatusText(row.status) }}
        </template>
      </el-table-column>
      <el-table-column prop="verifyStatus" label="核销状态" width="120">
        <template #default="{ row }">
          {{ getVerifyStatusText(row.useState) }}
        </template>
      </el-table-column>
      <el-table-column prop="verifier" label="核销方" width="120" >
        <template #default="{row}">
          {{ row.verification == 1 ? '商户' : '项目' }}
        </template>
      </el-table-column>
      <el-table-column prop="useShopName" label="核销方名称" width="150" />
      <el-table-column prop="useThirdShopName" label="商圈物理门店名称" width="180" />
      <el-table-column prop="useName" label="核销人" width="120" />
      <el-table-column prop="desc" label="备注" width="200" />
    </el-table>
    <pagination 
      v-model:page="tableData.pageIndex" 
      v-model:limit="tableData.pageSize" 
      :total="tableData.totalCount" 
      @pagination="handlePagination" 
    />
  </el-card>
</template>

<script setup lang="ts">

type FormInstance = InstanceType<typeof ElForm>

interface TableRow {
  issuer: string
  issuerName: string
  couponType: number
  activityId: string
  activityName: string
  alipayUid: string
  username: string
  phone: string
  sendTime: string
  useTime: string
  couponCode: string
  quantity: number
  couponStatus: number
  verifyStatus: number
  verifier: string
  verifierName: string
  storeName: string
  verifyOperator: string
  remark: string
}

const route = useRoute()
const formRef = ref<FormInstance>()

const formData = ref({
  alipayUid: '',
  username: '',
  couponStatus: '',
  sendTimeRange: [] as string[],
  receiveStartTime:'',
  receiveEndTime:'',
  useTimeRange: [] as string[],
  useEndTime:'',
  useStartTime:'',
  activityName: '',
  ruleNo:route.query.ruleNo || '',
  pageIndex: 1,
  pageSize: 10,
  mallID:route.query.mallID
})

const statusOptions = ref([
  { value: 1, label: '正常' },
  { value: 2, label: '已过期' },
  { value: 3, label: '未生效' },
])

const couponTypeOptions = ref([
  { value: 1, label: '满减券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' }
])

const verifyStatusOptions = ref([
  { value: 1, label: '未核销' },
  { value: 2, label: '核销成功' },
  { value: 3, label: '撤回核销' }
])

const tableData = ref({
  data: [] as TableRow[],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  loading: false
})

const getCouponStatusText = (status: number) => {
  const item = statusOptions.value.find(item => item.value === status)
  return item ? item.label : '-'
}

const getCouponTypeText = (type: number) => {
  const item = couponTypeOptions.value.find(item => item.value === type)
  return item ? item.label : '-'
}

const getVerifyStatusText = (status: number) => {
  const item = verifyStatusOptions.value.find(item => item.value === status)
  return item ? item.label : '-'
}

const handleSearch = () => {
  tableData.value.pageIndex = 1
  getList()
}

const handleReset = () => {
  if (!formRef.value) return
  formRef.value.resetFields()
  handleSearch()
}




const handleRefresh = () => {
  getList()
}

const handlePagination = ({ page, limit }: { page: number; limit: number }) => {
  tableData.value.pageIndex = page
  tableData.value.pageSize = limit
  getList()
}

const getList = async() => {
  try {
    tableData.value.listLoading = true
    const params = { ...formData.value }
    if (params.useTimeRange[0]) {
      params.useStartTime = params.useTimeRange[0]
      params.useEndTime = params.useTimeRange[1]
    }
     if (params.sendTimeRange[0]) {
      params.receiveStartTime = params.useTimeRange[0]
      params.receiveEndTime = params.useTimeRange[1]
    }
    const res:any = await alishopCouponGetCouponInfoList(params) as ApiResponse<ActivityItem>
    if (res.bizCode === 1) {
      tableData.value.data = res.data.data || []
      tableData.value.totalCount = res.data.totalCount || 0
      tableData.value.totalPage = Math.ceil(tableData.value.totalCount / tableData.value.pageSize)
    } else {
      ElMessage.error(res.msg || '获取列表失败')
      tableData.value.data = []
      tableData.value.totalCount = 0
      tableData.value.totalPage = 0
    }
  } catch (error) {
    // ElMessage.error('获取列表失败')
    tableData.value.data = []
    tableData.value.totalCount = 0
    tableData.value.totalPage = 0
  } finally {
    tableData.value.listLoading = false
  }
}

onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss"></style>
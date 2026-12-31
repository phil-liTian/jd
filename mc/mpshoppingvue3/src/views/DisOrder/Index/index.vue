<template>
  <el-card  >
    <h3>分销订单明细</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="分销业务订单号" prop="DOrderNo">
            <el-input v-model="formData.DOrderNo" placeholder="请输入分销业务订单号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="分销付款单号" prop="TransferOrderId">
            <el-input v-model="formData.TransferOrderId" placeholder="请输入分销付款单号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户名称" prop="ShopID">
            <el-select v-model="formData.ShopID" placeholder="全部" filterable clearable>
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopList" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="分销员账号" prop="Distributor">
            <el-input v-model="formData.Distributor" placeholder="请输入分销员账号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="分销员手机号" prop="DistributerMobile">
            <el-input v-model="formData.DistributerMobile" placeholder="请输入分销员手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="佣金发放状态" prop="DTradeStatus">
            <el-select v-model="formData.DTradeStatus" placeholder="全部" clearable>
              <el-option label="全部" :value="0" />
              <el-option label="待发放" :value="1" />
              <el-option label="已发放" :value="3" />
              <el-option label="已提现" :value="6" />
              <el-option label="发放失败" :value="4" />
              <el-option label="已取消" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="分销员来源" prop="DistributerType">
            <el-select v-model="formData.DistributerType" placeholder="全部" clearable>
              <el-option label="全部" :value="0" />
              <el-option label="商场" :value="1" />
              <el-option label="商户" :value="2" />
              <el-option label="用户" :value="3" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="checkPermission('DistributionExport')" type="primary" icon="Download"
          @click="handleExport">导出Excel</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData" stripe border style="width: 100%">
          <el-table-column label="分销业务订单号" min-width="230" show-overflow-tooltip>
            <template #default="scope">
              <el-link type="primary" link @click="handleGotoPage('order',scope.row)">
                {{ scope.row.DOrderNo }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column label="分销付款单号" width="260" show-overflow-tooltip>
            <template #default="scope">
              <el-link 
                type="primary"
                :href="`${transferMp}/Order/TransferOrderList?mallId=${mallId}&group=3&TranferOrderId=${scope.row.TransferOrderId}`"
                target="_blank">
                {{ scope.row.TransferOrderId }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column label="分销业务类型" min-width="120">
            <template #default="scope">
              {{ getDBusinessTypeName(scope.row.DBusinessType) }}
            </template>
          </el-table-column>
          <el-table-column prop="Distributor" label="分销员账号" min-width="120" />
          <el-table-column prop="DistributerMobile" label="分销员手机号" min-width="120" />
          <el-table-column prop="DistributerType" label="分销员来源" min-width="100">
            <template #default="scope">
              {{ getDistributerTypeName(scope.row.DistributerType) }}
            </template>
          </el-table-column>
          <el-table-column prop="DistributerSourceName" label="来源名称" min-width="120" />
          <el-table-column prop="TotalDisAmount" label="佣金总计" min-width="100" />
          <el-table-column prop="SubDisAmount" label="实付佣金" min-width="100" />
          <el-table-column prop="ReleaseTime" label="佣金发放时间" min-width="150" />
          <el-table-column prop="WithdrawTime" label="佣金提现时间" min-width="150" />
          <el-table-column label="佣金发放状态" min-width="120">
            <template #default="scope">
              <span :style="{ color: getStatusColor(scope.row.DTradeStatus) }">
                {{ getStatusName(scope.row.DTradeStatus) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="操作" min-width="100" fixed="right">
            <template #default="scope">
              <!-- <el-space wrap style="margin:12px 0;"> -->
                <el-button icon="View" type="primary" plain size="small" @click="handleViewDetails(scope.row.ID)">
                  查看详情
                </el-button>
              <!-- </el-space> -->
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="formData.PageIndex" v-model:limit="formData.PageSize" :total="totalCount"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 详情弹窗 -->
  <DetailDialog ref="detailDialogRef" />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { getShopsAPI, getDisOrderListAPI, exportDisOrderAPI, releaseRetryAPI } from './api'
import type { SearchForm, ShopModel, DisOrderModel, DisTradeModel } from './etypes'
import DetailDialog from './components/DetailDialog.vue'
const router = useRouter()
const formRef = ref()
const detailDialogRef = ref()
const mallId = computed(() => store.getters.mallId)
const groupId = computed(() => store.getters.groupId)

// 从路由获取 DAID
const route = useRoute()
const dAID = computed(() => Number(route.query.id) || 0)

const formData = reactive<SearchForm>({
  DAID: dAID.value,
  MallID: mallId.value,
  DOrderNo: '',
  TransferOrderId: '',
  ShopID: 0,
  Distributor: '',
  DistributerMobile: '',
  DTradeStatus: 0,
  DistributerType: 0,
  PageIndex: 1,
  PageSize: 10,
})

const shopList = ref<ShopModel[]>([])
const tableData = ref<DisTradeModel[]>([])
const totalCount = ref(0)
const loading = ref(false)

// 佣金中心MP后台跳转URL
const transferMp = computed(() => {
  return config.transfer || ''
})

// 获取分销业务类型名称
const getDBusinessTypeName = (type: number) => {
  const typeMap: Record<number, string> = {
    0: '未选择',
    1: '到家电商',
  }
  return typeMap[type] || '到家电商'
}

// 获取分销员来源名称
const getDistributerTypeName = (type: number) => {
  const typeMap: Record<number, string> = {
    0: '全部',
    1: '商场',
    2: '商户',
    3: '用户',
  }
  return typeMap[type] || '--'
}

// 获取状态名称
const getStatusName = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '待发放',
    3: '已发放',
    4: '发放失败',
    5: '已取消',
    6: '已提现',
  }
  return statusMap[status] || '--'
}

// 获取状态颜色
const getStatusColor = (status: number) => {
  if (status === 4) return 'red'
  if (status === 6) return 'green'
  return 'black'
}

// 获取商户列表
const getShopList = async () => {
  try {
    const res: any = await getShopsAPI({
      MallID: mallId.value,
      excludeDel: true,
      includeGroup: false,
    })
    if (res?.Code === 1) {
      shopList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取商户列表失败:', error)
  }
}

// 获取分销订单列表
const getList = async () => {
  loading.value = true
  try {
    const res: any = await getDisOrderListAPI(formData)
    if (res?.Code === 1) {
      const orders = res.Data?.DisOrders || []
      totalCount.value = res.Data?.TotalCount || 0
      // 展开DisTrades，因为原始表格中每个DisOrder包含多个DisTrade
      const allTrades: DisTradeModel[] = []
      orders.forEach((order: DisOrderModel) => {
        order.DisTrades.forEach((trade) => {
          // 需要关联上DOrderNo和DBusinessType
          allTrades.push({
            ...trade,
            DOrderNo: order.DOrderNo,
            DBusinessType: order.DBusinessType,
            ID: order.ID, // 用于查看详情
          })
        })
      })
      tableData.value = allTrades
    }
  } catch (error) {
    console.error('获取分销订单列表失败:', error)
    ElMessage.error('获取分销订单列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  formData.PageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formRef.value.resetFields()
  formData.PageIndex = 1
  formData.PageSize = 10
  formData.DAID = dAID.value
  formData.MallID = mallId.value
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 分页
const doPagination = (e: any) => {
  formData.PageIndex = e.page
  formData.PageSize = e.limit
  getList()
}

// 导出
const handleExport = async () => {
  const res: any = await exportDisOrderAPI(formData)
  handlerExportCommon(res)

}

// 查看详情
const  handleViewDetails = (id: number) => {
  detailDialogRef.value?.open(id)
}

// 重试发放
const handleReleaseRetry = async (dTradeID: number) => {
  try {
    await ElMessageBox.confirm('佣金发放失败，确认重试？', '提示', {
      confirmButtonText: '确定重试',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const res: any = await releaseRetryAPI({
      dTradeID,
      mallId: mallId.value,
    })
    if (res?.Code === 1) {
      ElMessage.success('重试成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '重试失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      console.error('重试失败:', error)
      ElMessage.error('重试失败')
    }
  }
}
const handleGotoPage = (type: string, row: any) => {
  if (type === 'order') {
    router.push({
      name: 'MallOrder-List',
      query: {
        mallID: store.getters.mallId,
        disOrderNo: row.DOrderNo,
        shopID:store.getters.shopId
      },
    })
  } 
}
onMounted(() => {
  getShopList()
  getList()
})
</script>

<style scoped lang="scss"></style>
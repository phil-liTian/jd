

<template>
  <el-card  >
    <h3>拼单列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称" prop="ProductName">
            <el-input v-model="searchForm.ProductName" placeholder="请输入商品名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼团活动名称" prop="GroupActivityName">
            <el-input v-model="searchForm.GroupActivityName" placeholder="请输入拼团活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="isPCL">
          <el-form-item label="商场" prop="MallID">
            <el-select
              v-model="searchForm.MallID"
              placeholder="全部"
              clearable
              filterable
              @change="handleMallChange"
            >
              <el-option label="全部" :value="undefined" />
              <el-option
                v-for="shop in shopList"
                :key="shop.MallID"
                :label="`[${shop.MallID}]${shop.MallName}`"
                :value="shop.MallID"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="isPCL">
          <el-form-item label="商铺" prop="ShopID">
            <el-select
              v-model="searchForm.ShopID"
              placeholder="全部"
              clearable
              filterable
              :disabled="!searchForm.MallID"
            >
              <el-option label="全部" :value="undefined" />
              <el-option
                v-for="shop in shopList"
                :key="shop.ShopID"
                :label="shop.ShopName"
                :value="shop.ShopID"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="开团时间">
            <el-date-picker
              v-model="searchForm.CreateTimeRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              format="YYYY-MM-DD"
              value-format="YYYY-MM-DD"
              clearable
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="成团时间">
            <el-date-picker
              v-model="searchForm.CompleteTimeRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              format="YYYY-MM-DD"
              value-format="YYYY-MM-DD"
              clearable
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="团长用户名" prop="LeaderName">
            <el-input v-model="searchForm.LeaderName" placeholder="请输入团长用户名" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="团长手机号" prop="LeaderMobile">
            <el-input v-model="searchForm.LeaderMobile" placeholder="请输入团长手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="是否有团长价" prop="IsParentDiscount">
            <el-select v-model="searchForm.IsParentDiscount" placeholder="全部" clearable>
              <el-option
                v-for="item in isParentDiscountOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼单编号" prop="GroupOrderNo">
            <el-input v-model="searchForm.GroupOrderNo" placeholder="请输入拼单编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼团类型" prop="GAType">
            <el-select v-model="searchForm.GAType" placeholder="全部" clearable>
              <el-option
                v-for="item in gaTypeOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼单状态" prop="GroupOrderStatus">
            <el-select v-model="searchForm.GroupOrderStatus" placeholder="全部" clearable>
              <el-option
                v-for="item in groupOrderStatusOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="成团方式" prop="CompleteType">
            <el-select v-model="searchForm.CompleteType" placeholder="全部" clearable>
              <el-option
                v-for="item in completeTypeOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain :icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button v-if="canExport" type="primary" :icon="Download" @click="handleExport">导出</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table
          v-loading="loading"
          :data="tableData"
          border
          stripe
          style="width: 100%"
        >
        <el-table-column
          v-if="isPCL"
          prop="MallNameShow"
          label="商场名称"
          align="center"
          min-width="110"
        />
        <el-table-column
          v-if="isPCL"
          prop="ShopNameShow"
          label="商铺名称"
          align="center"
          min-width="110"
        />
        <el-table-column
          prop="GroupOrderNo"
          label="拼单编号"
          align="center"
          width="280"
        />
        <el-table-column
          prop="CreateTime"
          label="开团时间"
          align="center"
          min-width="180"
        >
          <template #default="{ row }">
            {{ formatTime(row.CreateTime) }}
          </template>
        </el-table-column>
        <el-table-column
          label="成团时间"
          align="center"
          min-width="180"
        >
          <template #default="{ row }">
            <span v-if="row.GroupOrderStatus === 3">{{ formatTime(row.UpdateTime) }}</span>
          </template>
        </el-table-column>
        <el-table-column
          prop="ProductName"
          label="商品名称"
          align="center"
          min-width="170"
        />
        <el-table-column
          prop="LeaderName"
          label="团长用户名"
          align="center"
          min-width="110"
        />
        <el-table-column
          prop="LeaderMobile"
          label="团长手机号"
          align="center"
          min-width="120"
        />
        <el-table-column
          prop="Size"
          label="成团所需人数"
          align="center"
          min-width="110"
        />
        <el-table-column
          label="已参团人数"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            {{ getJoinedCount(row) }}
          </template>
        </el-table-column>
        <el-table-column
          label="是否有团长价"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            {{ getIsParentDiscountText(row.IsParentDiscount) }}
          </template>
        </el-table-column>
        <el-table-column
          label="参与限制"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            {{ row.LimitType === 0 ? '' : (row.LimitType === 1 ? '每人限制' : '总限制') }}
          </template>
        </el-table-column>
        <el-table-column
          label="拼团类型"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            {{ getGATypeText(row.GAType) }}
          </template>
        </el-table-column>
        <el-table-column
          label="成团方式"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            <span v-if="row.GroupOrderStatus === 3">{{ getCompleteTypeText(row.CompleteType) }}</span>
          </template>
        </el-table-column>
        <el-table-column
          label="拼单状态"
          align="center"
          min-width="110"
        >
          <template #default="{ row }">
            {{ getGroupOrderStatusText(row.GroupOrderStatus) }}
          </template>
        </el-table-column>
        <el-table-column
          prop="GAName"
          label="拼团活动名称"
          align="center"
          min-width="170"
        />
        <el-table-column
          label="操作"
          align="center"
          width="100"
          fixed="right"
        >
          <template #default="{ row }">
            <el-space wrap style="padding:10px">
              <el-button
                plain
                type="primary"
                size="small"
                :icon="View"
                @click="handleViewOrder(row)"
              >
                查看订单
              </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </el-form-item>
    <el-form-item label-width="0">
      <pagination v-model:page="currentPage" v-model:limit="pageSize" :total="total"
        @pagination="getGroupOrderList" />
    </el-form-item>
  </el-form>
</el-card>
</template>
<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search, Refresh, RefreshLeft, Download, View } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { GroupOrderGroupOrdersAPI, GroupOrderExporAPI, GroupOrderPCLGOrderExportAPI,GroupOrderGetListForPCLAPI } from './api'
import { OrderGetShopsAPI } from '@/api/general'
import type { GroupOrderModel, Shop, SearchForm, PaginationParams } from './types'
import type { GroupOrderStatus, GAType, CompleteType } from './types'
import store from '@/store'
import checkPermission from '@/utils/permission'

defineOptions({
  name: 'GroupOrderIndex'
})

const router = useRouter()
const route = useRoute()

const formRef = ref()
const loading = ref(false)
const tableData = ref<GroupOrderModel[]>([])
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(20)

const shopList = ref<Shop[]>([])
const shopLoading = ref(false)

const searchForm = reactive<SearchForm>({
  ProductName: '',
  GroupActivityName: '',
  CreateTimeStart: '',
  CreateTimeEnd: '',
  CompleteTimeStart: '',
  CompleteTimeEnd: '',
  CreateTimeRange: [],
  CompleteTimeRange: [],
  LeaderName: '',
  LeaderMobile: '',
  IsParentDiscount: 0,
  GroupOrderNo: route.query.groupOrderno || '',
  GAType: 0,
  GroupOrderStatus: 0,
  CompleteType: 0,
  ShopID: store.getters.shopId,
  MallID: store.getters.mallId,
})

const mallId = computed(() => store.getters.mallId)
const isPCL = ref(route.query.ispcl === '1')

const groupOrderStatusOptions = [
  { label: '全部', value: 0 },
  { label: '未开团', value: 1 },
  { label: '拼团中', value: 2 },
  { label: '拼团成功', value: 3 },
  { label: '拼团失败', value: 4 },
  { label: '系统关闭', value: 5 }
]

const gaTypeOptions = [
  { label: '全部', value: 0 },
  { label: '普通拼团', value: 1 },
  { label: '阶梯拼团', value: 2 }
]

const completeTypeOptions = [
  { label: '全部', value: 0 },
  { label: '到期自动成团', value: 1 },
  { label: '满员自动成团', value: 2 },
  { label: '到期自动退款', value: 3 }
]

const isParentDiscountOptions = [
  { label: '全部', value: 0 },
  { label: '有', value: 1 },
  { label: '无', value: 2 }
]

const canExport = computed(() => {
  return isPCL.value
    ? checkPermission('PCL_OperateTool')
    : checkPermission('GOrderExport')
})

const getGroupOrderList = async () => {
  loading.value = true
  try {
    // 处理日期范围
    const createTimeStart = searchForm.CreateTimeRange?.[0] || ''
    const createTimeEnd = searchForm.CreateTimeRange?.[1] || ''
    const completeTimeStart = searchForm.CompleteTimeRange?.[0] || ''
    const completeTimeEnd = searchForm.CompleteTimeRange?.[1] || ''
    
    const params: PaginationParams & SearchForm = {
      PageIndex: currentPage.value,
      PageSize: pageSize.value,
      MallID: isPCL.value ? searchForm.MallID : mallId.value,
      ...searchForm,
      CreateTimeStart: createTimeStart,
      CreateTimeEnd: createTimeEnd,
      CompleteTimeStart: completeTimeStart,
      CompleteTimeEnd: completeTimeEnd
    }
    
    let res: any = null
    if(isPCL.value){
      res = await GroupOrderGetListForPCLAPI(params)
    }else{
      res =  await GroupOrderGroupOrdersAPI(params)
    }
    if (res.Code === 1) {
      res.Data.GroupOrders.forEach((item:any)=>{
        const shop = res.Data.Shops.find((shop:any)=>shop.ShopID === item.ShopID && item.MallID === shop.MallID)
        item.ShopNameShow = shop?.ShopName
        item.MallNameShow = shop?.MallName
      })
      tableData.value = res.Data.GroupOrders || []
      shopList.value = res.Data.Shops || []
      total.value = res.Data.OrderCount 
    } else {
      ElMessage.error(res.Message || '获取拼单列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取拼单列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  currentPage.value = 1
  getGroupOrderList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  handleSearch()
}

const handleRefresh = () => {
  getGroupOrderList()
}

const handleExport = async () => {
  const exportAPI = isPCL.value ? GroupOrderPCLGOrderExportAPI : GroupOrderExporAPI
  const createTimeStart = searchForm.CreateTimeRange?.[0] || ''
  const createTimeEnd = searchForm.CreateTimeRange?.[1] || ''
  const completeTimeStart = searchForm.CompleteTimeRange?.[0] || ''
  const completeTimeEnd = searchForm.CompleteTimeRange?.[1] || ''
  const params: PaginationParams & SearchForm = {
    PageIndex: 1,
    PageSize: pageSize.value,
    MallID: isPCL.value ? searchForm.MallID : mallId.value,
    ...searchForm,
    CreateTimeStart: createTimeStart,
    CreateTimeEnd: createTimeEnd,
    CompleteTimeStart: completeTimeStart,
    CompleteTimeEnd: completeTimeEnd
  }
  const res: any = await exportAPI(params)
  handlerExportCommon(res)

}

const handleViewOrder = (row: GroupOrderModel) => {
  const params = new URLSearchParams({ GroupOrderNo: row.GroupOrderNo })
  
  if (isPCL.value) {
    router.push({ name: 'Order-Index', query: { GroupOrderNo: row.GroupOrderNo,ispcl:isPCL.value?1:'',mallId:mallId.value,shopID: searchForm.ShopID } })
  } else if (searchForm.ShopID) {
    router.push({ name: 'Order-Index', query: { shopID: searchForm.ShopID, GroupOrderNo: row.GroupOrderNo,mallId:mallId.value } })
  } else {
    router.push({ name: 'MallOrder-List', query: { mallID: mallId.value, GroupOrderNo: row.GroupOrderNo,shopID: searchForm.ShopID } })
  }
 
}

const handleMallChange = async (mallId: number) => {
  searchForm.ShopID = undefined
  shopList.value = []
  
  if (mallId > 0) {
    shopLoading.value = true
    try {
      const res: any = await OrderGetShopsAPI({ MallId: mallId })
      if (res.Code === 1) {
        shopList.value = res.Data || []
      } else {
        ElMessage.error(res.Message || '获取商铺列表失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '获取商铺列表失败')
    } finally {
      shopLoading.value = false
    }
  }
}

const getGroupOrderStatusText = (status: number): string => {
  const option = groupOrderStatusOptions.find(opt => opt.value === status)
  return option?.label || ''
}

const getGATypeText = (type: number): string => {
  const option = gaTypeOptions.find(opt => opt.value === type)
  return option?.label || ''
}

const getCompleteTypeText = (type: number): string => {
  const option = completeTypeOptions.find(opt => opt.value === type)
  return option?.label || ''
}

const getIsParentDiscountText = (value: boolean): string => {
  return value ? '有' : '没有'
}

const formatTime = (time: string) => {
  return time ? dayjs(time).format('YYYY-MM-DD HH:mm:ss') : ''
}

const getJoinedCount = (row: GroupOrderModel): number => {
  return row.Size - row.RemainCount
}

onMounted(() => {
  getGroupOrderList()
})
</script>
<style scoped lang="scss">
</style>

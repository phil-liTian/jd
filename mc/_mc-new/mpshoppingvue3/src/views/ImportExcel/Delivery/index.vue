<template>
  <el-card  >
    <h3>批量发货导入</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="发货时间">
            <el-date-picker
              v-model="searchForm.DateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              format="YYYY-MM-DD"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单编号" prop="OrderNo">
            <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="批量发货状态" prop="DeliveryStatus">
            <el-select v-model="searchForm.DeliveryStatus" placeholder="全部" filterable clearable>
              <el-option label="全部" :value="0" />
              <el-option label="发货中" :value="1" />
              <el-option label="发货成功" :value="2" />
              <el-option label="发货失败" :value="3" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
            <a style="margin-right: 12px;" href="/a/shopping/template/导入excel模板.xlsx" download="导入excel模板.xlsx">
              <el-button type="primary" icon="Download"> 模板下载 </el-button>
            </a>
            <el-button type="primary" icon="Upload" @click="showImportDialog = true">
              导入Excel表格
            </el-button>
         
            <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
          
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData" v-loading="loading" stripe style="width: 100%">
          <el-table-column prop="OrderNo" label="订单编号" align="center" min-width="180" />
          <el-table-column prop="ExpressCompany" label="快递公司" align="center" min-width="150" />
          <el-table-column prop="ExpressNum" label="物流单号" align="center" min-width="180" />
          <el-table-column prop="CreateTime" label="操作时间" align="center" min-width="180" />
          <el-table-column prop="DeliveryStatus" label="发货状态" align="center" min-width="120">
            <template #default="{ row }">
              <span :style="{
                color: row.DeliveryStatus === 3 ? 'red' : '',
              }">
                {{ getDeliveryStatusText(row.DeliveryStatus) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="Message" label="备注" align="center" min-width="200">
            <template #default="{ row }">
              <el-tooltip v-if="row.Message && row.Message.length > 20" :content="row.Message" placement="top">
                <span>{{ row.Message.substring(0, 20) }}...</span>
              </el-tooltip>
              <span v-else>{{ row.Message }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="Creator" label="操作人" align="center" min-width="120" />
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tablePagination.pageIndex" v-model:limit="tablePagination.pageSize" :total="tablePagination.total"
          @tablePagination="doPagination" />
      </el-form-item>
    </el-form>

    <!-- 导入弹框组件 -->
    <ImportDialog v-model:show="showImportDialog" @success="handleImportSuccess" />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { getImportDeliveryRecords,getPCLImportDeliveryRecordsAPI } from './api'
import type { ImportDeliveryTask, DeliveryStatusEnum } from './etypes'
import ImportDialog from './components/ImportDialog.vue'
const route = useRoute()
const ispcl = ref(route.query.ispcl === '1')
const queryMallId = Number(route.query.mallID || route.query.mallId || route.query.mallid || 0)
const queryShopId = Number(route.query.shopID || route.query.shopId || route.query.shopid || 0)
const formRef = ref()

// 响应式数据
const loading = ref(false)
const tableData = ref<ImportDeliveryTask[]>([])
const showImportDialog = ref(false)

const searchForm = reactive({
  OrderNo: null,
  DateRange: [],
  DeliveryStatus: 0 as DeliveryStatusEnum | 0,
})

const tablePagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

// 获取数据列表
const getList = async () => {
  loading.value = true
  try {
    const params = {
      PageIndex: tablePagination.pageIndex,
      PageSize: tablePagination.pageSize,
      OrderNo: searchForm.OrderNo,
      StartTime: searchForm.DateRange?.[0] ? `${searchForm.DateRange[0]} 00:00:00` : '',
      EndTime: searchForm.DateRange?.[1] ? `${searchForm.DateRange[1]} 23:59:59` : '',
      DeliveryStatus: searchForm.DeliveryStatus,
      mallId: store.getters.mallId || queryMallId,
      shopId: ispcl.value ? 7777777 : (store.getters.shopId || queryShopId || 0),
      groupId: store.getters.groupId || 0,
    }
    let result:any = null
    if(ispcl.value){
      result = await getPCLImportDeliveryRecordsAPI(params)
    }else{
      result = await getImportDeliveryRecords(params)
    }
    if (result?.Code === 1) {
      tableData.value = result.Data?.Data || []
      tablePagination.total = result.Data?.Count || 0
    } else {
      ElMessage.error(result?.Message || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  tablePagination.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  formRef.value.resetFields()
  searchForm.OrderNo = ''
  searchForm.DateRange = []
  searchForm.DeliveryStatus = 0
  tablePagination.pageIndex = 1
  getList()
}

// 分页处理
const doPagination = (e: any) => {
  tablePagination.pageIndex = e.page
  tablePagination.pageSize = e.limit
  getList()
}

// 下载模板
const handleDownloadTemplate = () => {
  window.location.href = '/Template/导入excel模板.xlsx'
}

// 导入成功回调
const handleImportSuccess = () => {
  showImportDialog.value = false
  getList()
}

// 获取发货状态文本
const getDeliveryStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '全部',
    1: '发货中',
    2: '发货成功',
    3: '发货失败',
  }
  return statusMap[status] || ''
}

// 页面加载时获取数据
onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss"></style>
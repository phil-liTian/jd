<template>
  <el-card  >
    <h3>参与用户列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="用户ID" prop="UID">
            <el-input v-model="searchForm.UID" placeholder="请输入用户ID" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="手机号" prop="Mobile">
            <el-input v-model="searchForm.Mobile" placeholder="请输入分销员手机号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="成功交易时间" prop="PayTime">
            <el-date-picker v-model="timeRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" format="YYYY-MM-DD HH:mm" value-format="YYYY-MM-DD HH:mm:ss" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Download" @click="handleExport">
          导出Excel
        </el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">
          刷新
        </el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
          <el-table-column prop="UID" label="用户id" width="100" />
          <el-table-column prop="UserName" label="用户昵称" width="120" />
          <el-table-column prop="Mobile" label="手机号" width="120" />
          <el-table-column prop="DataSource" label="参与渠道" width="100">
            <template #default="{ row }">
              {{ getDataSourceText(row.DataSource) }}
            </template>
          </el-table-column>
          <el-table-column prop="BusinessType" label="业务类型" width="100">
            <template #default>到家电商</template>
          </el-table-column>
          <el-table-column prop="PayTime" label="成功交易时间" width="160" />
          <el-table-column prop="BindingStartTime" label="绑定开始时间" width="160" />
          <el-table-column prop="BindingEndTime" label="绑定结束时间" width="160">
            <template #default="{ row }">
              <span v-if="row.BindingStatus === DisBindingStatusEnum.Binding">
                -- --
              </span>
              <span v-else>{{ row.BindingEndTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="BindingStatus" label="绑定状态" width="100">
            <template #default="{ row }">
              {{ getBindingStatusText(row.BindingStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button icon="Close" v-if="row.BindingStatus === DisBindingStatusEnum.Binding" type="danger" plain
                  @click="handleUnbind(row.ID)">
                  解绑
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="paginationData.pageIndex" v-model:limit="paginationData.pageSize"
          :total="paginationData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import store from '@/store'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Download, Refresh } from '@element-plus/icons-vue'
import { getDisCustomerList, exportDisCustomerList, unbindCustomer } from './api'
import type { DistributionCustomer, SearchForm } from './etypes'
import {
  DisCustomerSourceEnum,
  DisBindingStatusEnum
} from './etypes'

const route = useRoute()
const router = useRouter()
const formRef = ref()

// 时间范围
const timeRange = ref<[string, string] | null>(null)

// 搜索表单
const searchForm = reactive<SearchForm>({
  DistributerNo: route.query.distributerNo as string,
  UID: undefined,
  Mobile: '',
  SPayTime: '',
  EPayTime: '',
  MallID: store.getters.mallId,
  PageIndex: 1,
  PageSize: 10
})

// 表格数据
const tableData = ref<DistributionCustomer[]>([])
const total = ref(0)
const loading = ref(false)

// 转换为分页组件需要的格式
const paginationData = ref({
  data: [] as any[],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: false
})

// 获取来源文本
const getDataSourceText = (source: number) => {
  switch (source) {
    case DisCustomerSourceEnum.Web:
      return '网站'
    case DisCustomerSourceEnum.MiniWeixin:
      return '微信小程序'
    default:
      return ''
  }
}

// 获取绑定状态文本
const getBindingStatusText = (status: number) => {
  switch (status) {
    case DisBindingStatusEnum.NotBinding:
      return '未绑定'
    case DisBindingStatusEnum.Binding:
      return '已绑定'
    case DisBindingStatusEnum.UnBinding:
      return '已解绑'
    default:
      return ''
  }
}

// 加载数据
const loadData = async () => {
  loading.value = true
  paginationData.value.listLoading = true
  try {
    // 更新时间范围
    if (timeRange.value && timeRange.value.length === 2) {
      searchForm.SPayTime = timeRange.value[0]
      searchForm.EPayTime = timeRange.value[1]
    } else {
      searchForm.SPayTime = ''
      searchForm.EPayTime = ''
    }

    const result = await getDisCustomerList(searchForm)
    if (result?.Code === 1) {
      tableData.value = result.Data?.DisCustomers || []
      total.value = result.Data?.TotalCount || 0

      // 更新分页数据
      paginationData.value.data = tableData.value
      paginationData.value.pageIndex = searchForm.PageIndex || 1
      paginationData.value.pageSize = searchForm.PageSize || 10
      paginationData.value.totalCount = total.value
      paginationData.value.totalPage = Math.ceil(total.value / paginationData.value.pageSize)
    } else {
      ElMessage.error(result?.Message || '查询失败')
    }
  } catch (error) {
    console.error('加载列表失败:', error)
    ElMessage.error('查询失败')
  } finally {
    loading.value = false
    paginationData.value.listLoading = false
  }
}

// 搜索
const handleSearch = () => {
  searchForm.PageIndex = 1
  loadData()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.UID = undefined
  searchForm.Mobile = ''
  timeRange.value = null
  searchForm.SPayTime = ''
  searchForm.EPayTime = ''
  searchForm.PageIndex = 1
  loadData()
}

// 刷新
const handleRefresh = () => {
  loadData()
}

// 导出
const handleExport = async () => {
  const exportData = {
    DistributerNo: searchForm.DistributerNo,
    UID: searchForm.UID,
    Mobile: searchForm.Mobile,
    SPayTime: searchForm.SPayTime,
    EPayTime: searchForm.EPayTime,
    MallID: searchForm.MallID
  }
  const result: any = await exportDisCustomerList(exportData)
  handlerExportCommon(result)
}

// 解绑
const handleUnbind = (id: number) => {
  ElMessageBox.confirm('是否确定解绑？', '提示', {
    confirmButtonText: '确定解绑',
    cancelButtonText: '取消',
    type: 'warning'
  })
    .then(() => {
      return unbindCustomer(id)
    })
    .then((result) => {
      if (result?.Code === 1) {
        ElMessage.success('解绑成功')
        loadData()
      } else {
        ElMessage.error(result?.Message || '解绑失败')
      }
    })
    .catch((error) => {
      if (error !== 'cancel') {
        console.error('解绑失败:', error)
        ElMessage.error('解绑失败')
      }
    })
}

// 分页改变
const doPagination = (e: any) => {
  searchForm.PageIndex = e.page
  searchForm.PageSize = e.limit
  loadData()
}

onMounted(() => {
  loadData()
})
</script>

<style scoped lang="scss"></style>
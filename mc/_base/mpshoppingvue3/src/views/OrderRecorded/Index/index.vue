<template>

  <el-card >
     <h3>订单记录列表</h3>
    <el-divider />
    <el-form :inline="true" :model="searchForm" class="search-form">
      <el-form-item label="订单编号">
        <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable />
      </el-form-item>
      <el-form-item label="创建时间">
        <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期"
          end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <el-card class="table-card">
    <el-table :data="recordedList" border v-loading="loading">
      <el-table-column prop="OrderNo" label="订单号" align="center" width="180" />
      <el-table-column label="请求" align="center" width="280">
        <template #default="{ row }">
          <el-input v-model="row.InterFaceJson" type="textarea" :rows="5" readonly resize="none" />
        </template>
      </el-table-column>
      <el-table-column label="返回" align="center" width="280">
        <template #default="{ row }">
          <el-input v-model="row.InterFaceMsg" type="textarea" :rows="5" readonly resize="none" />
        </template>
      </el-table-column>
      <el-table-column prop="CreateTime" label="创建时间" align="center" width="180" />
      <el-table-column prop="UpdateTime" label="更新时间" align="center" width="180" />
      <el-table-column label="状态" align="center" width="100">
        <template #default>推送失败</template>
      </el-table-column>
      <el-table-column label="操作" align="center" width="120" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button type="primary" plain size="small" @click="handleSendSingle(row.ID)">再次推送</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination v-model:current-page="searchForm.pageIndex" v-model:page-size="searchForm.pageSize" :total="total"
      :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper" @size-change="handleSizeChange"
      @current-change="handleCurrentChange" />
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import store from '@/store'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
import { OrderRecordedOrderRecordedListAPI, OrderRecordedSendSingleAPI } from './api'
import type { SearchForm, OrderRecordedItem } from './etypes'

const searchForm = reactive<SearchForm>({
  MallID: store.getters.mallId || 0,
  OrderNo: '',
  StartTime: '',
  EndTime: '',
  pageIndex: 1,
  pageSize: 10
})

const dateRange = ref<[string, string] | []>([])
const recordedList = ref<OrderRecordedItem[]>([])
const total = ref(0)
const loading = ref(false)

const handleSearch = async () => {
  if (dateRange.value && dateRange.value.length === 2) {
    searchForm.StartTime = dateRange.value[0]
    searchForm.EndTime = dateRange.value[1]
  } else {
    searchForm.StartTime = ''
    searchForm.EndTime = ''
  }
  searchForm.pageIndex = 1
  await fetchData()
}

const handleReset = () => {
  searchForm.OrderNo = ''
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  dateRange.value = []
  searchForm.pageIndex = 1
  fetchData()
}

const handleSizeChange = (size: number) => {
  searchForm.pageSize = size
  fetchData()
}

const handleCurrentChange = (page: number) => {
  searchForm.pageIndex = page
  fetchData()
}

const handleSendSingle = async (id: number) => {
  try {
    const res: any = await OrderRecordedSendSingleAPI(id)
    if (res.Code === 1) {
      ElMessage.success('推送成功')
      await fetchData()
    } else {
      ElMessage.error(res.Message || '推送失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '推送失败')
  }
}

const fetchData = async () => {
  try {
    loading.value = true
    searchForm.MallID = store.getters.mallId || 0
    const res: any = await OrderRecordedOrderRecordedListAPI(searchForm)
    if (res.Code === 1) {
      recordedList.value = res.Data?.OrderRecordedList || []
      total.value = res.Data?.TotalCount || 0
    } else {
      ElMessage.error(res.Message || '获取数据失败')
      recordedList.value = []
      total.value = 0
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取数据失败')
    recordedList.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchData()
})
</script>

<style scoped lang="scss">
.app-container {
  padding: 20px;
}

.search-card {
  margin-bottom: 20px;
}

.search-form {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.table-card {
  .el-pagination {
    margin-top: 20px;
    justify-content: flex-end;
  }
}
</style>

<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="商户名称：">
        <el-input v-model="searchForm.ShopName" placeholder="请输入商户名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="启用" :value="1" />
          <el-option label="禁用" :value="0" />
        </el-select>
      </el-form-item>

      <el-form-item label="用户消费积分：">
        <el-select v-model="searchForm.IsConsume" placeholder="请选择" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="是" :value="1" />
          <el-option label="否" :value="0" />
        </el-select>
      </el-form-item>

      <el-form-item label="商场审核退款：">
        <el-select v-model="searchForm.CanApproveReturn" placeholder="请选择" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="是" :value="1" />
          <el-option label="否" :value="0" />
        </el-select>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">商户入驻</el-button>
      <el-button :icon="Download" @click="handleExport">导出商户列表</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="shopListContent">
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column type="selection" width="55" align="center" />
          <el-table-column prop="ShopName" label="商户名称" min-width="150" align="center" />
          <el-table-column prop="ShopSLID" label="商户合同编号" width="150" align="center" />
          <el-table-column label="小程序跳转链接" min-width="200" align="center">
            <template #default="{ row }">
              <div v-if="row.WxMiniProgramURL">
                <a :href="row.WxMiniProgramURL" target="_blank">{{ row.WxMiniProgramURL }}</a>
              </div>
              <div v-else>-</div>
            </template>
          </el-table-column>
          <el-table-column prop="SortNum" label="排序" width="100" align="center" />
          <el-table-column prop="Status" label="状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="row.Status === 1 ? 'success' : 'info'">
                {{ row.Status === 1 ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="IsConsume" label="用户消费积分" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="row.IsConsume === 1 ? 'success' : 'info'">
                {{ row.IsConsume === 1 ? '是' : '否' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="CanApproveReturn" label="商场审核退款" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="row.CanApproveReturn === 1 ? 'success' : 'info'">
                {{ row.CanApproveReturn === 1 ? '是' : '否' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="300" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="View" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button type="primary" link icon="Setting" size="small" @click="handleConfig(row)">配置</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { getShopListAPI } from './api'
import type { ShopShowConfigSearch, ShopShowConfigDomain } from './etypes'

const formRef = ref()
const searchForm = reactive<ShopShowConfigSearch>({
  PageIndex: 1,
  PageSize: 10,
  ShopName: '',
  Status: '',
  IsConsume: null,
  CanApproveReturn: null,
  Floor: null,
})

const tableData = ref<any[]>([])
const loading = ref(false)
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.ShopName = ''
  searchForm.Status = ''
  searchForm.IsConsume = null
  searchForm.CanApproveReturn = null
  searchForm.Floor = null
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  ElMessage.info('商户入驻功能')
}

const handleEdit = (row: any) => {
  ElMessage.info(`编辑商户：${row.ShopName}`)
}

const handleConfig = (row: any) => {
  ElMessage.info(`配置商户：${row.ShopName}`)
}

const handleExport = () => {
  ElMessage.info('导出商户列表功能')
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getShopListAPI(searchForm)

    if (result.Code === 1) {
      tableData.value = result.Data?.ShoShowListModelList || []
      pagination.total = result.Data?.Count || 0
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
      pagination.total = 0
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
    pagination.total = 0
  } finally {
    loading.value = false
  }
}
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>

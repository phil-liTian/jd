<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="描述：">
        <el-input v-model="searchForm.Description" placeholder="请输入描述" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="正常" :value="1" />
          <el-option label="冻结" :value="0" />
          <el-option label="删除" :value="-1" />
        </el-select>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="divList">
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column prop="Name" label="名称" min-width="150" align="center" />
          <el-table-column prop="Description" label="描述" min-width="200" align="center" />
          <el-table-column prop="Status" label="状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag v-if="row.Status === 1" type="success">正常</el-tag>
              <el-tag v-else-if="row.Status === 0" type="warning">冻结</el-tag>
              <el-tag v-else-if="row.Status === -1" type="danger">删除</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="CreatedOn" label="创建时间" width="180" align="center" />
          <el-table-column label="操作" width="200" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button type="primary" link icon="Delete" size="small" @click="handleDelete(row)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </el-card>

  <!-- 新增对话框 -->
  <el-dialog v-model="addDialogVisible" title="新增商品分组" width="50%">
    <AddCategoryComponent @saved="loadTableData" @cancel="addDialogVisible = false" />
  </el-dialog>

  <!-- 编辑对话框 -->
  <el-dialog v-model="editDialogVisible" title="编辑商品分组" width="50%">
    <UpdateCategoryComponent :category-data="currentRow" @saved="loadTableData" @cancel="editDialogVisible = false" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getCustomerCategorySearchListAPI } from './api'
import type { CustomerCategorySearch, CustomerCategoryDomain } from './etypes'
import AddCategoryComponent from './Add.vue'
import UpdateCategoryComponent from './Update/index.vue'

const formRef = ref()
const searchForm = reactive<CustomerCategorySearch>({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  Description: '',
  Status: null,
})

const tableData = ref<any[]>([])
const loading = ref(false)

const handleSearch = () => {
  loadTableData()
}

const handleReset = () => {
  searchForm.Name = ''
  searchForm.Description = ''
  searchForm.Status = null
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const addDialogVisible = ref(false)
const editDialogVisible = ref(false)
const currentRow = ref<any>(null)

const handleAdd = () => {
  addDialogVisible.value = true
}

const handleEdit = (row: any) => {
  currentRow.value = row
  editDialogVisible.value = true
}

const handleDelete = (row: any) => {
  ElMessageBox.confirm('确定要删除此分组吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      ElMessage.success('删除成功')
      loadTableData()
    })
    .catch(() => { })
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getCustomerCategorySearchListAPI(searchForm)

    if (result.Code === 1) {
      tableData.value = result.Data?.CustomerCategorys || []
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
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

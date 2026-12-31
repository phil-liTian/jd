<template>
  <el-card  >
    <h3>应用模板列表</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="模板名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入模板名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择" clearable style="width: 400px">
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
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增模板</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px;"></div>
      <div v-else>
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column type="selection" width="55" align="center" />
          <el-table-column prop="Name" label="模板名称" min-width="150" align="center" />
          <el-table-column label="缩略图" width="120" align="center">
            <template #default="{ row }">
              <el-image v-if="row.PhotoURL" :src="row.PhotoURL"
                style="width: 100px; height: 100px; object-fit: contain; border: 1px solid #dcdfe6; border-radius: 4px;"
                :preview-src="row.PhotoURL" />
            </template>
          </el-table-column>
          <el-table-column prop="CategoryName" label="所属分类" min-width="120" align="center" />
          <el-table-column prop="Sort" label="排序" width="80" align="center" />
          <el-table-column prop="Status" label="状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag v-if="row.Status === 1" type="success">正常</el-tag>
              <el-tag v-else-if="row.Status === 0" type="info">冻结</el-tag>
              <el-tag v-else-if="row.Status === -1" type="danger">删除</el-tag>
              <el-tag v-else>未知</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button type="primary" link icon="View" size="small" @click="handleView(row)">查看</el-button>
                <el-button type="primary" link icon="Delete" size="small" @click="handleDelete(row)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
        @pagination="doPagination" />
    </div>

    <!-- 模板选择对话框 -->
    <el-dialog v-model="dialogVisible" title="选择分类" width="50%">
      <!-- <el-tree
        ref="treeRef"
        :data="categoryTree"
        :props="defaultProps"
        node-key="CategoryID"
        @node-click="handleNodeClick"
        highlight-current
        default-expand-all
      />
      <template #default="{ node, data }">
        <span class="custom-tree-node">
          <span v-if="data.isLeaf">📂</span>
          <span v-else>📁</span>
          <span style="margin-left: 5px;">{{ data.CategoryName }}</span>
        </span>
      </template> -->
    </el-dialog>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getStandardTemplateUseListAPI, getStandardTemplateUseAPI, addUpdateStandardTemplateUseAPI, deleteStandardTemplateUseAPI } from './api'
import type { StandardTemplateUseSearch, StandardTemplateUseModel, StandardTemplateUseResponse } from './etypes'
import ElTree from 'element-plus'
// import type Node, NodeDropType } from 'element-plus'

const formRef = ref()
const searchForm = reactive<StandardTemplateUseSearch>({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  Status: null
})

const tableData = ref<StandardTemplateUseModel[]>([])
const loading = ref(false)
const dialogVisible = ref(false)
const treeRef = ref < InstanceType<typeof ElTree>()

const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0
})

const categoryTree = ref([])
const defaultProps = {
  children: 'children',
  label: 'CategoryName'
}

const selectedIds = ref<number[]>([])

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.Name = ''
  searchForm.Status = null
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  ElMessage.info('新增模板功能（需进一步开发，需要图片上传和编辑器功能）')
}

const handleEdit = (row: StandardTemplateUseModel) => {
  ElMessage.info(`编辑模板：${row.Name}`)
}

const handleView = (row: StandardTemplateUseModel) => {
  if (row.Status !== -1) {
    // 展开分类选择对话框
    dialogVisible.value = true
  }
}

const handleDelete = (row: StandardTemplateUseModel) => {
  ElMessageBox.confirm('确定要删除此模板吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    if (!selectedIds.value.includes(row.ID)) {
      selectedIds.value = [row.ID]
      deleteSelectedTemplates()
    }
    handleDeleteOne(row)
  }).catch(() => { })
}

const handleDeleteOne = async (row: any) => {
  try {
    const result: any = await deleteStandardTemplateUseAPI(row.ID)

    if (result.Code === 1) {
      ElMessage.success('删除成功')
      loadTableData()
    } else {
      ElMessage.error(result.Message || '删除失败')
    }
  } catch (error: any) {
    console.error('删除异常:', error)
    ElMessage.error('删除异常')
  }
}

const deleteSelectedTemplates = async () => {
  if (selectedIds.value.length === 0) {
    ElMessage.warning('请选择要删除的模板')
    return
  }

  try {
    const result: any = await addUpdateStandardTemplateUseAPI({
      TemplateIDs: selectedIds.value,
      IsDeleted: true
    })

    if (result.Code === 1) {
      ElMessage.success(`成功删除 ${selectedIds.value.length} 个模板`)
      selectedIds.value = []
      loadTableData()
    } else {
      ElMessage.error(result.Message || '删除失败')
    }
  } catch (error: any) {
    console.error('批量删除异常:', error)
    ElMessage.error('批量删除异常')
  } finally {
    selectedIds.value = []
  }
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      PageIndex: pagination.page,
      PageSize: pagination.limit,
      Name: searchForm.Name,
      Status: searchForm.Status || undefined
    }

    const result: any = await getStandardTemplateUseListAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data?.Templates || []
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

const handleNodeClick = (data: any) => {
  if (data.isLeaf) {
    if (!selectedIds.value.includes(data.CategoryID)) {
      selectedIds.value = [data.CategoryID]
      deleteSelectedTemplates()
    }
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

.custom-tree-node {
  flex: 1;
  align-items: center;
  padding: 0 5px;
}

.custom-tree-node.is-leaf>.el-tree-node__content {
  flex: 1;
}

.custom-tree-node>.el-tree-node__expand-icon {
  flex: 1;
}

.custom-tree-node>.el-tree-node__content {
  width: 0;
}
</style>

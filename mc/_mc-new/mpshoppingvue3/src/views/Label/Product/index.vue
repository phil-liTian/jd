<template>
  <el-card >
    <template #header>
      <div class="card-header">
        <span>商品标签</span>
        <div class="button-group">
          <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
          <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
          <el-button type="primary" :icon="Picture" @click="handleSourceLibrary">图片素材库</el-button>
        </div>
      </div>
    </template>

    <el-table :data="list" v-loading="loading" border>
      <el-table-column prop="Name" label="标签名称" width="350" align="center" />
      <el-table-column prop="CreateTime" label="创建时间" width="370" align="center">
        <template #default="{ row }">
          {{ formatTime(row.CreateTime) }}
        </template>
      </el-table-column>
      <el-table-column label="状态" width="320" align="center">
        <template #default="{ row }">
          <el-dropdown @command="(cmd: number) => handleStatusCommand(cmd, row)">
            <el-button :type="row.Status === 1 ? 'success' : 'info'" size="small">
              {{ row.Status === 1 ? '启用' : '禁用' }}
              <el-icon class="el-icon--right"><arrow-down /></el-icon>
            </el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item :command="1">启用</el-dropdown-item>
                <el-dropdown-item :command="0">禁用</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="280" align="center">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button plain size="small" :icon="Delete" type="danger" @click="handleDelete(row)">
              删除
            </el-button>
            <el-button plain size="small" :icon="Edit" type="default" @click="handleEdit(row)">
              编辑
            </el-button>
            <el-button plain size="small" :icon="Edit" type="default" @click="handleRelation(row)">
              关联素材
            </el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>
  </el-card>

  <!-- 素材库对话框 -->
  <SourceLibraryDialog v-model:visible="sourceDialogVisible" :mall-id="mallId" @refresh="handleSourceRefresh" />

  <!-- 上传素材对话框 -->
  <UploadSourceDialog v-model:visible="uploadDialogVisible" :mall-id="mallId" @success="handleUploadSuccess" />

  <!-- 新增/编辑标签对话框 -->
  <AddEditDialog v-model:visible="labelDialogVisible" :edit-data="editData" :mall-id="mallId"
    @success="handleSaveSuccess" />
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, Picture, Delete, Edit, ArrowDown } from '@element-plus/icons-vue'
import { LabelGetLabelsAPI, LabelUpdateLabelStatusAPI } from './api'
import type { LabelItem } from './etypes'
import store from '@/store'
import dayjs from 'dayjs'
import SourceLibraryDialog from './components/SourceLibraryDialog.vue'
import UploadSourceDialog from './components/UploadSourceDialog.vue'
import AddEditDialog from './components/AddEditDialog.vue'

defineOptions({
  name: 'LabelProduct'
})

const loading = ref(false)
const list = ref<LabelItem[]>([])
const mallId = store.getters.mallId

const sourceDialogVisible = ref(false)
const uploadDialogVisible = ref(false)
const labelDialogVisible = ref(false)
const editData = ref<LabelItem | null>(null)

onMounted(() => {
  fetchList()
})

const formatTime = (time: string) => {
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const fetchList = async () => {
  try {
    loading.value = true
    const res = await LabelGetLabelsAPI({ mallId: mallId })
    if (res.Code === 1) {
      list.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

const handleRefresh = () => {
  fetchList()
}

const handleAdd = () => {
  editData.value = null
  labelDialogVisible.value = true
}

const handleEdit = (row: LabelItem) => {
  editData.value = row
  labelDialogVisible.value = true
}

const handleRelation = (row: LabelItem) => {
  editData.value = row
  labelDialogVisible.value = true
}

const handleDelete = (row: LabelItem) => {
  ElMessageBox.confirm('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res = await LabelUpdateLabelStatusAPI({ Id: row.ID, status: -1 })
      if (res.Code === 1) {
        ElMessage.success('操作成功')
        fetchList()
      } else {
        ElMessage.error(res.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
    }
  })
}

const handleStatusCommand = (status: number, row: LabelItem) => {
  if (status === -1 || status === 0) {
    ElMessageBox.confirm('是否确认操作？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }).then(async () => {
      try {
        const res = await LabelUpdateLabelStatusAPI({ Id: row.ID, status })
        if (res.Code === 1) {
          ElMessage.success('操作成功')
          fetchList()
        } else {
          ElMessage.error(res.Message || '操作失败')
        }
      } catch (error) {
        ElMessage.error('操作失败')
      }
    })
  } else {
    updateStatus(row.ID, status)
  }
}

const updateStatus = async (id: number, status: number) => {
  try {
    const res = await LabelUpdateLabelStatusAPI({ Id: id, status })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      fetchList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

const handleSourceLibrary = () => {
  sourceDialogVisible.value = true
}

const handleSourceRefresh = () => {
  ElMessage.success('保存成功')
}

const handleUploadSuccess = () => {
  ElMessage.success('添加素材成功')
}

const handleSaveSuccess = () => {
  ElMessage.success('操作成功')
  fetchList()
}
</script>

<style scoped>
.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.button-group {
  display: flex;
  gap: 8px;
}
</style>
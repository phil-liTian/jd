<template>

  <el-card class="box-card">
    <template #header>
      <div class="card-header">
        <span>商品标签</span>
        <div class="button-group">
          <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
          <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
          <el-button :icon="Picture" @click="handleSourceLibrary">图片素材库</el-button>
        </div>
      </div>
    </template>

    <el-table :data="list" v-loading="loading" border>
      <el-table-column prop="Name" label="标签名称" width="150" align="center" />
      <el-table-column prop="CreateTime" label="创建时间" width="170" align="center">
        <template #default="{ row }">
          {{ formatTime(row.CreateTime) }}
        </template>
      </el-table-column>
      <el-table-column label="状态" width="80" align="center">
        <template #default="{ row }">
          <el-dropdown @command="(cmd: number) => handleStatusCommand(cmd, row)">
            <el-button :type="row.Status === 1 ? 'success' : 'info'" size="small">
              {{ row.Status === 1 ? '启用' : '禁用' }}
              <el-icon class="el-icon--right"><arrow-down /></el-icon>
            </el-button>
            <template #dropdown>
              <el-dropdown-item :command="1">启用</el-dropdown-item>
              <el-dropdown-item :command="0">禁用</el-dropdown-item>
            </template>
          </el-dropdown>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="250" align="center">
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
  <el-dialog v-model="sourceDialogVisible" title="图片素材库" width="60%" :close-on-click-modal="false">
    <template #title>
      <span>图片素材库</span>
      <span style="font-size:12px;color:#999;margin-left:10px;">（{{ sources.length }}/200）</span>
    </template>
    <div class="source-container" v-loading="sourceLoading">
      <el-row :gutter="16">
        <el-col :span="8" v-for="item in sources" :key="item.ID">
          <div class="source-item">
            <el-image :src="item.Url" fit="contain" style="width:120px;height:120px;" />
            <div v-if="!item.IsDefault || item.RID !== 0" class="delete-btn" @click="handleDeleteSource(item.ID)">
              删除
            </div>
          </div>
        </el-col>
      </el-row>
    </div>
    <template #footer>
      <el-button type="primary" :icon="Upload" @click="handleUploadSource">上传新素材</el-button>
      <el-button :icon="Check" @click="handleSaveSources">保存</el-button>
    </template>
  </el-dialog>

  <!-- 上传素材对话框 -->
  <el-dialog v-model="uploadDialogVisible" title="素材上传" width="50%" :close-on-click-modal="false">
    <div style="text-align:center;padding:40px;">
      <mc-upload ref="uploadRef" v-model="uploadImageUrl" accept="image/*" :limit="1" list-type="picture"
        :setting="{ width: 120, height: 120 }" />
    </div>
    <template #footer>
      <el-button type="primary" @click="handleSaveUpload">保存</el-button>
      <el-button @click="uploadDialogVisible = false">取消</el-button>
    </template>
  </el-dialog>

  <!-- 新增/编辑标签对话框 -->
  <el-dialog v-model="labelDialogVisible" width="60%" :close-on-click-modal="false">
    <template #header>
      <div class="step-tabs">
        <div :class="['step-tab', { active: currentStep === 1 }]" @click="currentStep = 1">
          设置标签名称
        </div>
        <div :class="['step-tab', { active: currentStep === 2 }]" @click="currentStep = 2">
          关联标签素材
        </div>
      </div>
    </template>

    <el-form v-if="currentStep === 1" ref="formRef" :model="labelForm" :rules="labelRules" label-width="140px">
      <el-form-item label="标签名称" prop="Name">
        <el-input v-model="labelForm.Name" placeholder="请输入商品标签名称，限4个字以内" maxlength="4" show-word-limit />
      </el-form-item>
      <div style="margin-left:140px;color:#999;font-size:12px;">
        商品标签尽量言简意赅，如热卖、折扣等
      </div>
    </el-form>

    <div v-if="currentStep === 2" class="select-container" v-loading="selectLoading">
      <el-row :gutter="16">
        <el-col :span="8" v-for="item in selectSources" :key="item.ID">
          <div :class="['source-item', { 'img-active': selectedPhotos.includes(item.ID) }]"
            @click="toggleSelectPhoto(item.ID)">
            <el-image :src="item.Url" fit="contain" style="width:120px;height:120px;" />
          </div>
        </el-col>
      </el-row>
      <div style="margin-top:20px;color:#999;">
        已选择 {{ selectedPhotos.length }}/5 个素材
      </div>
    </div>

    <template #footer>
      <el-button v-if="currentStep === 1" type="primary" @click="handleNextStep">下一步</el-button>
      <el-button v-if="currentStep === 2" @click="currentStep = 1">上一步</el-button>
      <el-button v-if="currentStep === 2" type="primary" @click="handleSaveLabel">保存</el-button>
      <el-button @click="labelDialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, Picture, Delete, Edit, Check, Upload, ArrowDown } from '@element-plus/icons-vue'
import {
  LabelProductViewAPI,
  LabelGetSourcesAPI,
  LabelAddSourceAPI,
  LabelDelSourcesAPI,
  LabelUpdateLabelStatusAPI,
  LabelSaveLabelAPI
} from './api'
import type { LabelItem, SourceItem } from './etypes'
import store from '@/store'
import dayjs from 'dayjs'

defineOptions({
  name: 'LabelIndex'
})

const loading = ref(false)
const list = ref<LabelItem[]>([])

const sourceDialogVisible = ref(false)
const sourceLoading = ref(false)
const sources = ref<SourceItem[]>([])
const delSourceIds = ref<number[]>([])

const uploadDialogVisible = ref(false)
const uploadImageUrl = ref('')
const uploadRef = ref()

const labelDialogVisible = ref(false)
const currentStep = ref(1)
const selectLoading = ref(false)
const selectSources = ref<SourceItem[]>([])
const selectedPhotos = ref<number[]>([])

const formRef = ref()
const labelForm = reactive({
  Id: 0,
  Name: '',
  MallId: store.getters.mallId
})

const labelRules = {
  Name: [
    { required: true, message: '请输入标签名称', trigger: 'blur' },
    { max: 4, message: '标签名称不能超过4个字', trigger: 'blur' }
  ]
}

onMounted(() => {
  fetchList()
})

const formatTime = (time: string) => {
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const fetchList = async () => {
  try {
    loading.value = true
    const res: any = await LabelProductViewAPI({ mallID: labelForm.MallId })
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
  labelForm.Id = 0
  labelForm.Name = ''
  currentStep.value = 1
  selectedPhotos.value = []
  labelDialogVisible.value = true
}

const handleEdit = (row: LabelItem) => {
  labelForm.Id = row.ID
  labelForm.Name = row.Name
  currentStep.value = 1
  selectedPhotos.value = []
  labelDialogVisible.value = true
}

const handleRelation = (row: LabelItem) => {
  labelForm.Id = row.ID
  labelForm.Name = row.Name
  currentStep.value = 2
  fetchSelectSources()
  labelDialogVisible.value = true
}

const handleDelete = (row: LabelItem) => {
  ElMessageBox.confirm('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await LabelUpdateLabelStatusAPI({ Id: row.ID, status: -1 })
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
        const res: any = await LabelUpdateLabelStatusAPI({ Id: row.ID, status })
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
    const res: any = await LabelUpdateLabelStatusAPI({ Id: id, status })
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

const handleSourceLibrary = async () => {
  try {
    sourceLoading.value = true
    delSourceIds.value = []
    const res: any = await LabelGetSourcesAPI({ mallID: labelForm.MallId })
    if (res.Code === 1) {
      sources.value = res.Data || []
    }
    sourceDialogVisible.value = true
  } catch (error) {
    ElMessage.error('获取素材列表失败')
  } finally {
    sourceLoading.value = false
  }
}

const handleDeleteSource = (id: number) => {
  delSourceIds.value.push(id)
  const index = sources.value.findIndex(item => item.ID === id)
  if (index > -1) {
    sources.value.splice(index, 1)
  }
}

const handleSaveSources = async () => {
  if (delSourceIds.value.length === 0) {
    ElMessage.success('保存成功')
    sourceDialogVisible.value = false
    return
  }
  try {
    const res: any = await LabelDelSourcesAPI({ mallId: labelForm.MallId, PhotoIds: delSourceIds.value })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      sourceDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

const handleUploadSource = () => {
  uploadImageUrl.value = ''
  uploadDialogVisible.value = true
}

const handleSaveUpload = async () => {
  if (!uploadImageUrl.value) {
    ElMessage.warning('请先上传素材')
    return
  }
  try {
    const res: any = await LabelAddSourceAPI({ mallId: labelForm.MallId, imgUrl: uploadImageUrl.value })
    if (res.Code === 1) {
      ElMessage.success('添加素材成功')
      sources.value.push(res.Data)
      uploadDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '添加失败')
    }
  } catch (error) {
    ElMessage.error('添加失败')
  }
}

const handleNextStep = () => {
  if (!labelForm.Name) {
    ElMessage.warning('请输入标签名称')
    return
  }
  currentStep.value = 2
  fetchSelectSources()
}

const fetchSelectSources = async () => {
  try {
    selectLoading.value = true
    const res: any = await LabelGetSourcesAPI({ mallID: labelForm.MallId })
    if (res.Code === 1) {
      selectSources.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('获取素材列表失败')
  } finally {
    selectLoading.value = false
  }
}

const toggleSelectPhoto = (id: number) => {
  const index = selectedPhotos.value.indexOf(id)
  if (index > -1) {
    selectedPhotos.value.splice(index, 1)
  } else {
    if (selectedPhotos.value.length >= 5) {
      ElMessage.warning('最多选择5个素材')
      return
    }
    selectedPhotos.value.push(id)
  }
}

const handleSaveLabel = async () => {
  if (selectedPhotos.value.length === 0) {
    ElMessage.warning('请选择标签素材')
    return
  }
  try {
    loading.value = true
    const res: any = await LabelSaveLabelAPI({
      Id: labelForm.Id,
      Name: labelForm.Name,
      Photos: selectedPhotos.value,
      MallId: labelForm.MallId
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      fetchList()
      labelDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.button-group {
  display: flex;
  gap: 8px;
}

.source-container {
  max-height: 300px;
  overflow-y: auto;
}

.source-item {
  position: relative;
  border: 2px solid #e9e9e9;
  padding: 4px;
  margin-bottom: 10px;
  cursor: pointer;
}

.delete-btn {
  position: absolute;
  top: 4px;
  right: 4px;
  background-color: #999;
  color: white;
  padding: 2px 5px;
  font-size: 12px;
  cursor: pointer;
}

.delete-btn:hover {
  background-color: #666;
}

.select-container {
  max-height: 300px;
  overflow-y: auto;
}

.img-active {
  border: 2px solid #00adfe;
}

.step-tabs {
  display: flex;
  gap: 20px;
}

.step-tab {
  padding: 8px 16px;
  cursor: pointer;
  border-bottom: 2px solid transparent;
}

.step-tab.active {
  border-bottom-color: #00adfe;
  color: #00adfe;
  font-weight: bold;
}
</style>

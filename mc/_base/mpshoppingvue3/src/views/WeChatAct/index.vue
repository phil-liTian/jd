<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="关键词：">
        <el-input v-model="searchForm.Keyword" placeholder="请输入关键词" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="时间范围：">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD HH:mm:ss"
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Upload" @click="handleImportExcel">导入Excel</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px;"></div>
      <div v-else id="divList"></div>
    </div>

    <!-- 导入Excel对话框 -->
    <el-dialog v-model="importDialogVisible" title="导入Excel" width="50%">
      <el-form ref="importFormRef" :model="importForm" label-width="120px" enctype="multipart/form-data">
        <el-form-item label="选择文件：">
          <el-upload
            ref="uploadRef"
            :auto-upload="false"
            :show-file-list="false"
            :on-change="handleFileChange"
            :on-success="handleFileSuccess"
            :before-upload="beforeFileUpload"
            dragable
            style="width: 100%"
          >
            <el-button type="primary" :icon="Upload" @click="triggerUpload">选择文件</el-button>
            <el-progress v-if="uploadPercentage > 0" :percentage="uploadPercentage" :stroke-width="20" status="success" style="margin-top: 10px;"></el-progress>
          <div class="upload-tip">
            <el-text type="info">支持 .xlsx 和 .xls 文件，最大 5MB</el-text>
          </div>
          </el-upload>
        </el-form-item>

        <el-form-item label="文件名：">
          <el-input v-model="importForm.name" disabled style="width: 400px" />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleImport" :loading="submitting">开始导入</el-button>
          <el-button @click="importDialogVisible = false">取消</el-button>
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button type="primary" @click="importDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleConfirm" :loading="submitting">开始导入</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getWeChatActListAPI, importExcelAPI } from './api'
import type { WeChatActSearch, WeChatActDomain, ImportExcelRequest } from './etypes'

const formRef = ref()

const searchForm = reactive<WeChatActSearch>({
  MallID: undefined,
  ShopID: undefined,
  PageIndex: 1,
  PageSize: 10,
  Keyword: '',
  StartTime: '',
  EndTime: ''
})

const dateRange = ref<[string, string]>(['', ''])

const tableData = ref<any[]>([])
const loading = ref(false)
const importDialogVisible = ref(false)

const importForm = reactive({
  name: ''
})

const uploadRef = ref()
const uploadPercentage = ref(0)
const fileList = ref<any[]>([])
const submitting = ref(false)

const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0
})

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.MallID = undefined
  searchForm.ShopID = undefined
  searchForm.Keyword = ''
  dateRange.value = ['', '']
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      StartTime: dateRange.value[0] || undefined,
      EndTime: dateRange.value[1] || undefined
    }

    const result: any = await getWeChatActListAPI(params)
    
    if (result.Code === 1) {
      tableData.value = result.Data?.WeChatActs || []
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

const handleImportExcel = () => {
  importDialogVisible.value = true
}

const triggerUpload = () => {
  //todoxxx
  // const input = document.createElement('input')
  // input.type = 'file'
  // input.accept = '.xlsx,.xls'
  // input.style.display = 'none'
  // input.click()
  // document.body.appendChild(input)
}

const handleFileChange = (file: any) => {
  fileList.value = [file]
  const fileName = file.name
  const extension = fileName.split('.').pop()
  
  if (['xlsx', 'xls'].includes(extension)) {
    if (file.size > 5 * 1024 * 1024) {
      ElMessage.warning('文件大小不能超过 5MB')
      fileList.value = []
      importForm.name = ''
      return
    }
  
  importForm.name = fileName.replace(/\.[^/]+$/, '')
}
}

const beforeFileUpload = (file: any) => {
  if (file.type !== 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet')
    return false
}

const handleFileSuccess = (response: any, file: any) => {
  uploadPercentage.value = 100
  setTimeout(() => {
    uploadPercentage.value = 0
  }, 500)
}

const handleConfirm = async () => {
  if (!uploadRef.value?.files?.length) {
    ElMessage.warning('请先选择文件')
    return
  }

  if (submitting.value) return

  try {
    const formData = new FormData()
    fileList.value.forEach((file: any) => {
      formData.append('files', file.raw)
    })
    formData.append('mallID', searchForm.MallID || 0)
    formData.append('shopID', searchForm.ShopID || 0)

    const result: any = await importExcelAPI(formData)

    if (result.Code === 1) {
      ElMessage.success('导入成功')
      importDialogVisible.value = false
      loadTableData()
      resetImportForm()
    } else {
      ElMessage.error(result.Message || '导入失败')
    }
  } catch (error: any) {
    console.error('导入异常:', error)
    ElMessage.error('导入异常')
  } finally {
    submitting.value = false
  }
}

const handleCancel = () => {
  resetImportForm()
  importDialogVisible.value = false
}

const resetImportForm = () => {
  uploadRef.value = null
  fileList.value = []
  uploadPercentage.value = 0
  importForm.name = ''
}
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}

.upload-tip {
  margin-top: 10px;
  font-size: 12px;
}
</style>
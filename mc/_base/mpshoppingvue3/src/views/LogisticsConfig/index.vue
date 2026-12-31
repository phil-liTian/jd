<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" :inline="true">
      <el-form-item label="公司名称：">
        <el-input v-model="searchForm.searchWord" placeholder="请输入公司名称" clearable style="width: 400px" />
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
      <el-table v-else :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="CompanyCode" label="公司编码" width="180" align="center" />
        <el-table-column prop="CompanyName" label="公司名称" min-width="200" align="center" />
        <el-table-column prop="WxDeliveryID" label="微信物流ID" width="200" align="center" />
        <el-table-column prop="WxDeliveryName" label="微信物流名称" min-width="200" align="center" />
        <el-table-column label="操作" width="200" align="center">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link :icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>

  <!-- 编辑对话框 -->
  <el-dialog v-model="dialogVisible" :title="dialogTitle" width="50%">
    <el-form ref="configFormRef" :model="configForm" label-width="120px" :rules="rules">
      <el-form-item label="公司编码：" prop="companyCode">
        <el-input v-model="configForm.companyCode" placeholder="请输入公司编码" style="width: 400px"
          :disabled="!configForm.isAdd" />
      </el-form-item>

      <el-form-item label="公司名称：" prop="companyName">
        <el-input v-model="configForm.companyName" placeholder="请输入公司名称" style="width: 400px" />
      </el-form-item>

      <el-form-item label="微信物流ID：">
        <el-input v-model="configForm.wxDeliveryID" placeholder="请输入微信物流ID" style="width: 400px" />
      </el-form-item>

      <el-form-item label="微信物流名称：">
        <el-input v-model="configForm.wxDeliveryName" placeholder="请输入微信物流名称" style="width: 400px" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" @click="handleSave">保存</el-button>
        <el-button @click="dialogVisible = false">取消</el-button>
      </el-form-item>
    </el-form>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { getCompanyListAPI, saveCompanyAPI } from './api'
import type { ExpressCompany, SaveExpressCompanysRequest } from './etypes'

const formRef = ref()
const configFormRef = ref()
const searchForm = reactive({
  searchWord: '',
})

const tableData = ref<ExpressCompany[]>([])
const allDataList = ref<ExpressCompany[]>([])
const loading = ref(false)
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

const dialogVisible = ref(false)
const dialogTitle = ref('新增物流配置')
const configForm = reactive<SaveExpressCompanysRequest>({
  isAdd: true,
  companyName: '',
  companyCode: '',
  wxDeliveryID: '',
  wxDeliveryName: '',
  isDisabled: false,
})

const rules = {
  companyName: [{ required: true, message: '请输入公司名称', trigger: 'blur' }],
  companyCode: [{ required: true, message: '请输入公司编码', trigger: 'blur' }],
}

const handleSearch = () => {
  if (searchForm.searchWord) {
    const filteredList = allDataList.value.filter(
      (item) =>
        item.CompanyName.toLowerCase().includes(searchForm.searchWord.toLowerCase()) ||
        item.CompanyCode.toLowerCase().includes(searchForm.searchWord.toLowerCase())
    )
    tableData.value = filteredList.slice(0, pagination.value.limit)
    pagination.value.total = filteredList.length
  } else {
    tableData.value = allDataList.value.slice(0, pagination.value.limit)
    pagination.value.total = allDataList.value.length
  }
}

const handleReset = () => {
  searchForm.searchWord = ''
  pagination.value.page = 1
  handleSearch()
}

const handleRefresh = () => {
  loadTableData()
}

const doPagination = (e: any) => {
  pagination.value.page = e.page
  pagination.value.limit = e.limit
  handleSearch()
}

const handleAdd = () => {
  Object.assign(configForm, {
    isAdd: true,
    companyName: '',
    companyCode: '',
    wxDeliveryID: '',
    wxDeliveryName: '',
    isDisabled: false,
  })
  dialogTitle.value = '新增物流配置'
  dialogVisible.value = true
}

const handleEdit = (row: ExpressCompany) => {
  Object.assign(configForm, {
    id: String(row.ID),
    isAdd: false,
    companyName: row.CompanyName,
    companyCode: row.CompanyCode,
    wxDeliveryID: row.WxDeliveryID,
    wxDeliveryName: row.WxDeliveryName,
    isDisabled: true,
  })
  dialogTitle.value = '编辑物流配置'
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    const result: any = await saveCompanyAPI(configForm)

    if (result.Code === 1) {
      ElMessage.success('保存成功')
      dialogVisible.value = false
      loadTableData()
    } else {
      ElMessage.error(result.Message || '保存失败')
    }
  } catch (error: any) {
    console.error('保存异常:', error)
    ElMessage.error('保存异常')
  }
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getCompanyListAPI()

    if (result.Code === 1) {
      allDataList.value = result.Data || []
      handleSearch()
    } else {
      ElMessage.error(result.Message || '获取物流公司列表失败')
      allDataList.value = []
      tableData.value = []
      pagination.value.total = 0
    }
  } catch (error: any) {
    console.error('加载异常:', error)
    ElMessage.error('加载异常')
    allDataList.value = []
    tableData.value = []
    pagination.value.total = 0
  } finally {
    loading.value = false
  }
}

loadTableData()
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>

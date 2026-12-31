<template>
  <el-card >
    <el-header style="border-bottom:1px solid #ddd;margin-bottom:20px;">
      <strong style="font-size:20px;">物流配置</strong>
    </el-header>
    
    <!-- 查询表单 -->
    <el-form :model="searchForm" label-width="100px">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="模糊查询">
            <el-input v-model.trim="searchForm.searchWord" placeholder="请输入关键字" clearable @keyup.enter="handleSearch" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-row>
          <el-col>
            <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
            <el-button type="primary" :icon="Plus" @click="handleAdd">新增物流</el-button>
          </el-col>
        </el-row>
      </el-form-item>
    </el-form>

    <!-- 表格 -->
    <el-table 
      :data="tableData.data" 
      border 
      max-height="650" 
      v-loading="tableData.isLoad"
      :header-cell-style="{ 'background-color': '#f5f7fa' }"
      style="width: 100%"
    >
      <el-table-column prop="ID" label="ID" width="100">
        <template #default="{ row }">
          {{ row.ID }}
        </template>
      </el-table-column>
      <el-table-column prop="CompanyName" label="快递公司" width="" />
      <el-table-column prop="CompanyCode" label="快递公司编号" width="" show-overflow-tooltip />
      <el-table-column prop="WxDeliveryID" label="微信运力Id" width="" />
      <el-table-column prop="WxDeliveryName" label="微信运力名称" width="" show-overflow-tooltip />
      <el-table-column prop="CreateTime" label="创建时间" width="" show-overflow-tooltip>
        <template #default="{ row }">
          {{ formatTime(row.CreateTime) }}
        </template>
      </el-table-column>
      <el-table-column prop="operation" label="操作" width="" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
          <el-button icon="Edit" type="primary" size="small" plain @click="handleEdit(row)">编辑</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <el-row style="text-align:right;margin-top:20px;margin-bottom:50px;">
      <el-pagination
        background
        layout="total,prev, pager, next"
        :page-size="searchForm.pageSize"
        :current-page="searchForm.pageIndex"
        :total="tableData.total"
        @current-change="handlePageChange"
      />
    </el-row>

    <!-- 新增/编辑弹窗 -->
    <el-dialog v-model="dialogVisible" title="物流配置" width="800px">
      <el-form :model="configForm" label-width="100px">
        <el-form-item label="ID">
          <el-input 
            v-model="configForm.id" 
            placeholder="请输入当前最大的ID" 
            :disabled="configForm.isDisabled"
          />
        </el-form-item>
        <el-form-item label="物流名称">
          <el-input v-model="configForm.companyName" placeholder="快递100物流" />
        </el-form-item>
        <el-form-item label="物流编号">
          <el-input v-model="configForm.companyCode" placeholder="快递100物流编号" />
        </el-form-item>
        <el-form-item label="微信运力">
          <el-select 
            v-model="configForm.wxDeliveryID" 
            filterable 
            placeholder="请选择" 
            clearable
          >
            <el-option
              v-for="item in wxLogisticsList"
              :key="item.delivery_id"
              :label="item.delivery_name"
              :value="item.delivery_id"
            />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleSave">确 定</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, Plus } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { getCompany, saveCompany } from './api'
import type { ExpressCompany, SaveExpressCompanyRequest } from './etypes'
import wxCapacityData from './wxCapacityData.json'
// 权限
const permission = ['PCL_OperateTool']

// 搜索表单
const searchForm = reactive({
  searchWord: '',
  pageIndex: 1,
  pageSize: 10
})

// 表格数据
const tableData = reactive({
  total: 0,
  data: [] as ExpressCompany[],
  isLoad: false
})

// 弹窗
const dialogVisible = ref(false)
const configForm = reactive<SaveExpressCompanyRequest>({
  id: '',
  companyName: '',
  companyCode: '',
  wxDeliveryID: '',
  wxDeliveryName: '',
  isDisabled: false,
  isAdd: true
})

// 微信物流列表
const wxLogisticsList = ref(wxCapacityData.delivery_list || [])

// 所有数据列表
const allDataList = ref<ExpressCompany[]>([])

// 格式化时间
const formatTime = (time: string, format: string = 'YYYY-MM-DD HH:mm:ss') => {
  if (!time) return ''
  return dayjs(time).format(format)
}

// 获取所有物流公司
const getAllList = async () => {
  tableData.isLoad = true
  try {
    const res:any = await getCompany(searchForm)
    if (res.Code === 1 && res.Data) {
      allDataList.value = res.Data.sort((a, b) => b.ID - a.ID)
      tableData.total = res.Data.length
      getList(1)
    }
  } catch (error) {
    console.error('获取物流公司列表失败:', error)
    ElMessage.error('获取物流公司列表失败')
  } finally {
    tableData.isLoad = false
  }
}

// 获取当前页数据
const getList = (index: number) => {
  searchForm.pageIndex = index
  const startIndex = (index - 1) * searchForm.pageSize
  const endIndex = startIndex + searchForm.pageSize

  if (searchForm.searchWord) {
    const tempList = allDataList.value.filter(item => 
      String(item.CompanyName).toLowerCase().includes(searchForm.searchWord.toLowerCase()) ||
      String(item.CompanyCode).toLowerCase().includes(searchForm.searchWord.toLowerCase())
    )
    tableData.data = tempList.slice(startIndex, endIndex)
    tableData.total = tempList.length
    return
  }

  tableData.data = allDataList.value.slice(startIndex, endIndex)
  tableData.total = allDataList.value.length
}

// 查询
const handleSearch = () => {
  getList(1)
}

// 翻页
const handlePageChange = (index: number) => {
  getList(index)
}

// 新增
const handleAdd = () => {
  configForm.id = ''
  configForm.isAdd = true
  configForm.companyName = ''
  configForm.companyCode = ''
  configForm.wxDeliveryID = ''
  configForm.wxDeliveryName = ''
  configForm.isDisabled = false
  dialogVisible.value = true
}

// 编辑
const handleEdit = (row: ExpressCompany) => {
  configForm.id = String(row.ID)
  configForm.isAdd = false
  configForm.companyName = row.CompanyName
  configForm.companyCode = row.CompanyCode
  configForm.wxDeliveryID = row.WxDeliveryID || ''
  configForm.wxDeliveryName = row.WxDeliveryName || ''
  configForm.isDisabled = true
  dialogVisible.value = true
}

// 保存
const handleSave = async () => {
  if (configForm.wxDeliveryID) {
    const matchedItem = wxLogisticsList.value.find(item => item.delivery_id == configForm.wxDeliveryID)
    if (matchedItem) {
      configForm.wxDeliveryName = matchedItem.delivery_name
    }
  }

  try {
    const res = await saveCompany(configForm)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      dialogVisible.value = false
      if (configForm.isDisabled) {
        getAllList()
      } else {
        getAllList()
      }
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    console.error('保存失败:', error)
    ElMessage.error('保存失败')
  }
}

// 初始化
onMounted(() => {
  getAllList()
})
</script>

<style scoped lang="scss">
</style>
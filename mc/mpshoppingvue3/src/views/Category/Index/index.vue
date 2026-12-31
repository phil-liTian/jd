<template>
  <el-card  >
    <h3>分类管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="名称" prop="name">
            <el-input v-model="searchForm.name" placeholder="请输入名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="描述" prop="desc">
            <el-input v-model="searchForm.desc" placeholder="请输入描述" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="status">
            <el-select v-model="searchForm.status" placeholder="请选择状态" clearable>
              <el-option label="全部" value="" />
              <el-option label="启用" value="1" />
              <el-option label="禁用" value="0" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button plain round type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button plain round type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
          <el-table-column prop="Name" label="名称" align="center" />
          <el-table-column prop="Desc" label="描述" align="center" />
          <el-table-column prop="Sort" label="排序" align="center" width="100" />
          <el-table-column prop="Status" label="状态" align="center" width="100">
            <template #default="{ row }">
              <el-tag :type="row.Status === 1 ? 'success' : 'info'">
                {{ row.Status === 1 ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="最后操作时间" align="center" width="180">
            <template #default="{ row }">
              {{ formatTime(row.UpdateTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="Updator" label="最后操作人" align="center" width="160" />
          <el-table-column label="操作" align="center" width="200" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="padding: 10px">
                <el-button v-if="row.Status === 0" type="success" plain size="small" @click="handleOnline(row)"> 启用 </el-button>
                <el-button v-if="row.Status === 1" type="warning" plain size="small" @click="handleOffline(row)"> 禁用 </el-button>
                <el-button type="primary" plain size="small" :icon="Edit" @click="handleEdit(row)"> 编辑 </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="pagination.pageIndex" v-model:limit="pagination.pageSize" :total="pagination.total" @pagination="handlePagination" />
      </el-form-item>
    </el-form>

    <!-- 新增/编辑对话框 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="600px" @close="handleDialogClose">
      <el-form ref="formRef" :model="formData" :rules="formRules" label-width="120px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="formData.name" placeholder="请输入名称" clearable />
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="formData.sort" :min="0" :max="999" />
        </el-form-item>
        <el-form-item label="描述" prop="desc">
          <el-input v-model="formData.desc" type="textarea" :rows="3" placeholder="请输入描述" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="handleDialogClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus'
import { Search, Refresh, RefreshLeft, Edit, Plus } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import * as API from './api'
import type { CategoryQueryParams, CategoryItem, CategoryFormData } from './etypes'
const route = useRoute()
// 查询表单
const searchForm = reactive<CategoryQueryParams>({
  mallId: store.getters.mallId,
  shopId: store.getters.shopId,
  name: '',
  desc: '',
  status: '',
  pageIndex: 1,
  pageSize: 10,
})

// 列表数据
const loading = ref(false)
const tableData = ref<CategoryItem[]>([])
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

// 对话框
const dialogVisible = ref(false)
const dialogTitle = computed(() => (formData.id ? '编辑分类' : '新增分类'))
const formRef = ref<FormInstance>()

// 表单数据
const formData = reactive<CategoryFormData>({
  id: undefined,
  mallId: store.getters.mallId,
  shopId: store.getters.shopId,
  name: '',
  sort: 0,
  desc: '',
})

// 表单验证规则
const formRules: FormRules = {
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  sort: [{ required: true, message: '请输入排序', trigger: 'blur' }],
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      mallId: store.getters.mallId,
      shopId: store.getters.shopId,
      pageIndex: pagination.pageIndex,
      pageSize: pagination.pageSize,
    }
    const res: any = await API.GetListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data.Data || []
      pagination.total = res.Data.Count || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  pagination.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  searchForm.name = ''
  searchForm.desc = ''
  searchForm.status = ''
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 分页
const handlePagination = (e: any) => {
  pagination.pageIndex = e.page
  pagination.pageSize = e.limit
  getList()
}

// 新增
const handleAdd = () => {
  formData.id = undefined
  formData.name = ''
  formData.sort = 0
  formData.desc = ''
  dialogVisible.value = true
}

// 编辑
const handleEdit = (row: CategoryItem) => {
  formData.id = row.ID
  formData.name = row.Name
  formData.sort = row.Sort
  formData.desc = row.Desc
  dialogVisible.value = true
}

// 启用
const handleOnline = async (row: CategoryItem) => {
  try {
    await ElMessageBox.confirm('确定要启用该分类吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const params = {
      id: row.ID,
      mallId: store.getters.mallId,
      shopId: store.getters.shopId,
    }
    const res: any = await API.OnlineAPI(params)
    if (res.Code === 1) {
      ElMessage.success('启用成功')
      getList()
    } else {
      ElMessage.error(res.Message || '启用失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '启用失败')
    }
  }
}

// 禁用
const handleOffline = async (row: CategoryItem) => {
  try {
    await ElMessageBox.confirm('确定要禁用该分类吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const params = {
      id: row.ID,
      mallId: store.getters.mallId,
      shopId: store.getters.shopId,
    }
    const res: any = await API.OfflineAPI(params)
    if (res.Code === 1) {
      ElMessage.success('禁用成功')
      getList()
    } else {
      ElMessage.error(res.Message || '禁用失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '禁用失败')
    }
  }
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        const params = {
          ...formData,
          mallId: store.getters.mallId,
          shopId: store.getters.shopId,
        }
        const res: any = await API.SaveDataAPI(params)
        if (res.Code === 1) {
          ElMessage.success('保存成功')
          dialogVisible.value = false
          getList()
        } else {
          ElMessage.error(res.Message || '保存失败')
        }
      } catch (error: any) {
        ElMessage.error(error.message || '保存失败')
      }
    }
  })
}

// 关闭对话框
const handleDialogClose = () => {
  dialogVisible.value = false
  formRef.value?.resetFields()
}

// 初始化
onMounted(() => {
  getList()
})
</script>

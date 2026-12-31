<template>
  <el-card  >
    <h3>审核驳回理由管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.list" stripe >
          <el-table-column prop="DictTypeDesc" label="审核节点" width="250" />
          <el-table-column prop="Content" label="驳回理由" width="300" />
          <el-table-column prop="CreateTime" label="创建时间" width="280">
            <template #default="scope">
              {{ formatTime(scope.row.CreateTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="StatusDesc" label="状态" width="220">
            <template #default="scope">
              <el-dropdown>
                <el-button
                  :type="scope.row.Status === 1 ? 'success' : 'warning'"
                  size="small"
                >
                  {{ scope.row.StatusDesc }}
                  <el-icon class="el-icon--right">
                    <arrow-down />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item @click="updateStatus(scope.row.ID, 1)">启用</el-dropdown-item>
                    <el-dropdown-item @click="updateStatus(scope.row.ID, 0)">禁用</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="240">
            <template #default="scope">
              <el-space wrap style="padding: 10px">
                <el-button icon="Edit" plain type="primary" size="small" @click="handleEdit(scope.row)">
                  编辑
                </el-button>
                <el-button icon="Delete" plain type="danger" size="small" @click="handleDelete(scope.row.ID)">
                  删除
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination
          v-model:page="tableData.pageIndex"
          v-model:limit="tableData.pageSize"
          :total="tableData.total"
          @pagination="doPagination"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 新增/编辑弹框 -->
  <el-dialog
    v-model="dialogVisible"
    :title="dialogTitle"
    width="40%"
    @close="handleDialogClose"
  >
    <el-form ref="dialogFormRef" :model="saveForm" label-width="120px">
      <el-form-item label="选择审核节点" prop="dictType">
        <el-select v-model="saveForm.dictType" placeholder="请选择审核节点">
          <el-option label="商品审核驳回" :value="1" />
        </el-select>
      </el-form-item>
      <el-form-item label="驳回理由" prop="content">
        <el-input
          v-model="saveForm.content"
          type="textarea"
          :rows="4"
          maxlength="20"
          placeholder="请输入驳回理由"
          show-word-limit
        />
        <el-col>
          <el-text type="info">限制20个字</el-text>
        </el-col>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSave">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ArrowDown } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import { storeToRefs } from 'pinia'
import { useStore } from 'vuex'
import { getMallDataDictListAPI, saveMallDataDictAPI, updateMallDataDictAPI } from './api'
import type { MallDataDictItem, MallDataDictFormData, MallDataDictSaveForm, TableData } from './etypes'

const userStore = useStore()
const  mallId  = ref(userStore.getters.mallId)

const route = useRoute()
const formRef = ref()
const dialogFormRef = ref()

const formData = ref<MallDataDictFormData>({
  mallId: mallId.value,
  dictType: 1,
  pageIndex: 1,
  pageSize: 10,
})

const saveForm = ref<MallDataDictSaveForm>({
  id: 0,
  mallId: mallId.value,
  dictType: 1,
  content: '',
})

const dialogVisible = ref(false)
const dialogTitle = ref('新增')

let tableData = ref<TableData>({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  list: [],
})

const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const handleSearch = () => {
  tableData.value = {
    pageIndex: 1,
    pageSize: 10,
    total: 0,
    list: [],
  }
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  handleSearch()
}

const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}

const getList = async () => {
  try {
    const params = {
      mallId: mallId.value,
      dictType: formData.value.dictType,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    }
    const res: any = await getMallDataDictListAPI(params)
    if (res.Code === 1) {
      tableData.value.list = res.Data || []
      tableData.value.total = res.Count || 0
    } else {
      ElMessage.error('获取列表失败：' + res.Message)
    }
  } catch (error) {
    console.error('获取列表失败', error)
    ElMessage.error('获取列表失败')
  }
}

const handleAdd = () => {
  saveForm.value = {
    id: 0,
    mallId: mallId.value,
    dictType: 1,
    content: '',
  }
  dialogTitle.value = '新增'
  dialogVisible.value = true
}

const handleEdit = (row: MallDataDictItem) => {
  saveForm.value = {
    id: row.ID,
    mallId: mallId.value,
    dictType: row.DictType,
    content: row.Content,
  }
  dialogTitle.value = '编辑'
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    const res: any = await saveMallDataDictAPI(saveForm.value)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      dialogVisible.value = false
      getList()
    } else {
      ElMessage.error('保存失败：' + res.Message)
    }
  } catch (error) {
    console.error('保存失败', error)
    ElMessage.error('保存失败')
  }
}

const handleDialogClose = () => {
  dialogFormRef.value?.resetFields()
}

const updateStatus = async (id: number, status: number) => {
  try {
    const res: any = await updateMallDataDictAPI({
      mallId: mallId.value,
      id,
      status,
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error('操作失败：' + res.Message)
    }
  } catch (error) {
    console.error('操作失败', error)
    ElMessage.error('操作失败')
  }
}

const handleDelete = (id: number) => {
  ElMessageBox.confirm('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      updateStatus(id, -1)
    })
    .catch(() => {
      ElMessage.info('已取消删除')
    })
}

onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss"></style>
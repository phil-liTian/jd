<template>
  <el-card  >
    <div class="page-header">
      <h3>商品服务标签</h3>
      <el-divider />
    </div>
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <!-- 暂时没有搜索条件，保留结构 -->
      </el-row>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-table :data="tableData" stripe style="width: 100%">
          <el-table-column prop="Name" label="标签名称" width="120px" show-overflow-tooltip />
          <el-table-column prop="Desc" label="标签说明" show-overflow-tooltip />
          <el-table-column prop="LabelScopeDesc" label="适用范围" width="120px" />
          <el-table-column prop="Sort" label="排序" width="100" />
          <el-table-column prop="CreateTime" label="创建时间" width="180">
            <template #default="{ row }">
              {{ formatTime(row.CreateTime) }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="{ row }">
              <el-space wrap  style="padding:10px">
                <el-button icon="Edit" plain size="small" type="primary" @click="handleEdit(row)">编辑</el-button>
                <el-button icon="Delete" plain size="small" type="danger" @click="handleDelete(row)">删除</el-button>
                <el-button icon="Setting" plain size="small" type="primary" @click="handleLabelScope(row)">适用范围</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 新增/编辑弹窗 -->
  <EditDialog
    v-model:visible="editDialogVisible"
    :form-data="editFormData"
    @success="handleRefresh"
  />

  <!-- 适用范围弹窗 -->
  <LabelScopeDialog
    v-model:visible="labelScopeDialogVisible"
    :form-data="labelScopeFormData"
    @success="handleRefresh"
  />
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import type { LabelModel, LabelFormData, LabelScopeFormData } from './etypes'
import { getServiceLabelsAPI, updateLabelStatusAPI } from './api'
import EditDialog from './components/EditDialog.vue'
import LabelScopeDialog from './components/LabelScopeDialog.vue'

const store = useStore()

// 表格数据
const tableData = ref<LabelModel[]>([])

// 搜索表单
const searchForm = ref({})
const formRef = ref()

// 编辑弹窗
const editDialogVisible = ref(false)
const editFormData = ref<LabelFormData>({
  id: 0,
  mallId: 0,
  groupId: 0,
  name: '',
  desc: '',
  labelScope: 3,
  sort: ''
})

// 适用范围弹窗
const labelScopeDialogVisible = ref(false)
const labelScopeFormData = ref<LabelScopeFormData>({
  id: 0,
  mallId: 0,
  groupId: 0,
  labelScope: 0
})

// 格式化时间
const formatTime = (time: string) => {
  return time ? dayjs(time).format('YYYY-MM-DD HH:mm:ss') : ''
}

// 获取列表数据
const getList = async () => {
  try {
    const params = { mallId: store.getters.mallId }
    const result = await getServiceLabelsAPI(params) as any
    if (result?.Code === 1) {
      tableData.value = result.Data || []
    } else {
      ElMessage.error(result?.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
    console.error(error)
  }
}

// 新增
const handleAdd = () => {
  editFormData.value = {
    id: 0,
    mallId: store.getters.mallId,
    groupId: store.getters.groupId,
    name: '',
    desc: '',
    labelScope: 3,
    sort: ''
  }
  editDialogVisible.value = true
}

// 编辑
const handleEdit = (row: LabelModel) => {
  editFormData.value = {
    id: row.ID,
    mallId: store.getters.mallId,
    groupId: store.getters.groupId,
    name: row.Name,
    desc: row.Desc,
    labelScope: row.LabelScope,
    sort: row.Sort
  }
  editDialogVisible.value = true
}

// 删除
const handleDelete = (row: LabelModel) => {
  ElMessageBox.confirm('是否确认删除？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const result = await updateLabelStatusAPI({
        Id: row.ID,
        status: -1,
        MallID: store.getters.mallId
      }) as any
      if (result?.Code === 1) {
        ElMessage.success('操作成功')
        handleRefresh()
      } else {
        ElMessage.error(result?.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
      console.error(error)
    }
  }).catch(() => {})
}

// 适用范围
const handleLabelScope = (row: LabelModel) => {
  labelScopeFormData.value = {
    id: row.ID,
    mallId: row.MallID,
    groupId: store.getters.groupId,
    labelScope: row.LabelScope
  }
  labelScopeDialogVisible.value = true
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 初始化
onMounted(() => {
  getList()
})
</script>

<style scoped lang="scss">
.page-header {
  h3 {
    margin: 0;
  }
}
</style>
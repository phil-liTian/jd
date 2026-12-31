<route lang="json">
{
  "name": "loyaltyProgramList",
  "meta": {
    "auth": true,
    "title": "忠诚度计划"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>忠诚度计划</h2>
    </div>
    <!-- 搜索区域 -->
    <div class="search-section">
      <el-form :model="searchForm" label-width="auto">
        <el-row :gutter="15">
          <el-col :span="6">
            <el-form-item label="计划ID">
              <el-input class="wd-320" v-model="searchForm.progNo" placeholder="请输入计划ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="计划名称">
              <el-input class="wd-320" v-model="searchForm.progName" placeholder="请输入计划名称" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="草稿状态">
              <el-select class="wd-320" v-model="searchForm.versionStatus" placeholder="请选择方案状态" clearable>
                <el-option label="草稿" value="10" />
                <el-option label="创建中" value="11" />
                <el-option label="创建失败" value="12" />
                <el-option label="待审批" value="20" />
                <el-option label="审核中" value="21" />
                <el-option label="审核通过" value="22" />
                <el-option label="审批不通过" value="23" />
                <el-option label="发布中" value="40" />
                <el-option label="发布失败" value="41" />
                <el-option label="已发布" value="42" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="启用状态">
              <el-select class="wd-320" v-model="searchForm.bizStatus" placeholder="请选择启用状态" clearable>
                <el-option label="启用" value="1" />
                <el-option label="禁用" value="2" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label=" ">
          <el-button type="primary" @click="handleSearch" icon="Search">查询</el-button>
          <el-button @click="handleReset" icon="Refresh">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <!-- 操作区域 -->
    <div class="action-section" v-if="checkPermission('LoyaltyProgramCreate')">
      <el-button type="primary" @click="handleCreate" icon="Plus">新增</el-button>
    </div>

    <!-- 表格区域 -->
    <div class="table-section">
      <div class="table-container">
        <el-table :data="tableData.data" stripe border>
          <el-table-column prop="progNo" label="计划ID" min-width="200" />
          <el-table-column prop="progName" label="计划名称" min-width="150">
            <template v-slot="scope">
              <div>{{ scope.row.progName[getLocalesKey()] }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="refModel" label="计划主体" min-width="300">
            <template v-slot="scope">
              <div>{{ scope.row.subjectName }}({{ scope.row.subjectCode }})</div>
            </template>
          </el-table-column>
          <el-table-column prop="currentVersion" label="当前生效版本" width="120" />
          <el-table-column prop="versionType" label="草稿状态" width="100">
            <template #default="{ row }">
              <el-tag :type="getStatusType(row.versionStatus)" size="small">
                {{ getStatusText(row.versionStatus) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后修改" width="250">
            <template #default="{ row }"> {{ row.updator }}，{{ row.updateTime }} </template>
          </el-table-column>
          <el-table-column prop="bizStatus" label="启用状态" width="100">
            <template #default="{ row }">
              <el-tag :type="getBizStatusType(row.bizStatus)" size="small">
                {{ getBizStatusText(row.bizStatus) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="300" fixed="right">
            <template #default="{ row }">
              <el-button type="primary" link @click="handleView(row)" icon="View">查看</el-button>
              <el-button type="primary" link @click="handleEdit(row)" icon="Edit" v-if="canEdit(row.versionStatus) && checkPermission('LoyaltyProgramEdit')">编辑</el-button>
              <el-button type="success" link @click="handlePublish(row)" icon="Upload" v-if="row.versionStatus == 10 && row.bizStatus !== 2 && checkPermission('LoyaltyProgramPublish')">发布</el-button>
              <el-button type="warning" link @click="handleDisable(row)" icon="Lock" v-if="row.bizStatus === 1 && canEdit(row.versionStatus) && checkPermission('LoyaltyProgramStatus')">禁用</el-button>
              <el-button type="success" link @click="handleEnable(row)" icon="Unlock" v-if="row.bizStatus === 2 && canEdit(row.versionStatus) && checkPermission('LoyaltyProgramStatus')">启用</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 分页区域 -->
    <div class="pagination-section">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
  </div>

  <!-- 新增忠诚度计划弹窗 -->
  <AddCustomerTypeScheme v-model="dialogVisible" @success="getList"></AddCustomerTypeScheme>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import AddCustomerTypeScheme from './components/AddLoyalDialog.vue'
import { getLoyaltyProgramList, toggleStatusLoyaltyProgram, publishLoyaltyProgram } from '@/api/loyalty'
import checkPermission from '@/utils/permission'

const router = useRouter()
const route = useRoute()

// 响应式数据
const loading = ref(false)
const tableData = reactive<any>({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  data: []
})

const dialogVisible = ref(false)

// 搜索表单
const searchForm = reactive({
  id: '',
  progName: '',
  versionStatus: '',
  bizStatus: ''
})

// 获取状态类型
const getStatusInfo = (status: string | number) => {
  const statusMap: Record<string, { text: string; type: string }> = {
    '10': { text: '草稿', type: 'info' },
    '11': { text: '创建中', type: 'primary' },
    '12': { text: '创建失败', type: 'danger' },
    '13': { text: '创建成功', type: 'success' },
    '20': { text: '待审批', type: 'warning' },
    '21': { text: '审核中', type: 'primary' },
    '22': { text: '审核通过', type: 'success' },
    '23': { text: '审批不通过', type: 'danger' },
    '40': { text: '发布中', type: 'primary' },
    '41': { text: '发布失败', type: 'danger' },
    '42': { text: '已发布', type: 'success' }
  }
  
  return statusMap[status.toString()] || { text: '未知', type: 'info' }
}

const getBizStatusInfo = (status: string | number) => {
  const statusMap: Record<string, { text: string; type: string }> = {
    1: { text: '启用', type: 'success' },
    2: { text: '禁用', type: 'info' }
  }
  
  return statusMap[status.toString()] || { text: '未知', type: 'info' }
}

// 统一的获取type和text的方法
const getStatusType = (status: string | number) => {
  return getStatusInfo(status).type
}

const getStatusText = (status: string | number) => {
  return getStatusInfo(status).text
}

const getBizStatusType = (status: string | number) => {
  return getBizStatusInfo(status).type
}

const getBizStatusText = (status: string | number) => {
  return getBizStatusInfo(status).text
}

// 判断是否可以编辑 - 创建中(11)、审批中(21)、发布中(40)不可以编辑，其它都能编辑
const canEdit = computed(() => {
  return (status: string | number) => {
    const uneditableStatuses = ['11', '21', '40']  // 创建中、审批中、发布中不可编辑
    return !uneditableStatuses.includes(status.toString())
  }
})

// 获取列表数据
const getList = async () => {
  try {
    loading.value = true
    const params = {
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      langCode: getLocalesKey(),
      ...searchForm
    }
    const res = await getLoyaltyProgramList(params)
    if (res.bizCode === 1) {
      tableData.data = res.data.data || []
      tableData.totalCount = res.data.totalCount || 0
    }
  } catch (error) {
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  tableData.pageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  Object.keys(searchForm).forEach((key) => {
    searchForm[key as keyof typeof searchForm] = ''
  })
  handleSearch()
}

// 新建
const handleCreate = () => {
  dialogVisible.value = true
}

// 查看
const handleView = (row: any) => {
  router.push({
    path: '/plan/loyalty/edit',
    query: {
      progId: row.id,
      mode: 'view'
    }
  })
}

// 编辑
const handleEdit = (row: any) => {
  router.push({
    path: '/plan/loyalty/edit',
    query: {
      progId: row.id,
      mode: 'edit'
    }
  })
}

// 发布
const handlePublish = async (row: any) => {
  try {
    await ElMessageBox.confirm(`确定要发布方案吗？`, '发布确认', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res = await publishLoyaltyProgram({ id: row.id })
    if (res.bizCode === 1) {
      ElMessage.success('发布成功')
      getList()
    }
  } catch (error) {
    // 用户取消操作
  }
}

// 禁用
const handleDisable = async (row: any) => {
  try {
    await ElMessageBox.confirm(`确定要禁用方案吗？`, '禁用确认', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res = await toggleStatusLoyaltyProgram({ id: row.id, bizStatus: 2})
    if (res.bizCode === 1) {
      ElMessage.success('禁用成功')
      getList()
    }
  } catch (error) {
    // 用户取消操作
  }
}

// 启用
const handleEnable = async (row: any) => {
  try {
    await ElMessageBox.confirm(`确定要启用方案吗？`, '启用确认', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'info'
    })

    const res = await toggleStatusLoyaltyProgram({ id: row.id, bizStatus: 1})
    if (res.bizCode === 1) {
      ElMessage.success('启用成功')
      getList()
    }
  } catch (error) {
    // 用户取消操作
  }
}

// 分页大小变化
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

// 初始化
onMounted(() => {
  getList()
})
</script>

<style scoped>
.action-section {
  margin-bottom: 16px;
}

.table-section {
  background: #fff;
  border-radius: 4px;
  padding: 16px;
}

.table-container {
  overflow-x: auto;
  overflow-y: hidden;
  min-width: 100%;
}

.table-container .el-table {
  min-width: 1200px;
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>关键词回复</h1></div>
      <div class="mg-con-box">
        <el-form ref="form" label-width="auto" :inline="true" class="mg-search-box">
          <el-form-item label="状态">
            <el-select v-model="searchData.status" placeholder="请选择" @change="onSearch" clearable>
              <el-option v-for="item in statusList" clearable :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item label="关键字">
            <el-input v-model="searchData.keyword" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain :icon="Search" @click="onSearch" round> 查询 </el-button>
          </el-form-item>
        </el-form>

        <el-divider />
        <div class="tool">
          <el-button type="primary" plain :icon="Plus" @click="onNew">新增</el-button>
          <el-button type="primary" plain :icon="Refresh" @click="onSearch()">刷新</el-button>
        </div>
        <el-table :data="pager.data" stripe style="width: 100%">
          <el-table-column prop="id" label="编号" width="100" />
          <el-table-column prop="keywords" label="关键字" width="200" />
          <el-table-column prop="cmsType" label="类型" width="100" />
          <el-table-column prop="text" label="内容">
            <template #default="scope">
              {{ scope.row.cmsType == 'text' ? scope.row.text : '' }}
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后修改时间" width="180" />
          <el-table-column prop="status" label="状态" width="100">
            <template #default="scope">
              <el-tag :type="getStatusTextType(scope.row.status)" effect="light">{{ getStatusLabel(scope.row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" header-align="center" width="300">
            <template #default="scope">
              <el-button size="small" :icon="Edit" @click="onEdit(scope.$index, scope.row)">编辑</el-button>
              <el-button size="small" :icon="Edit" @click="onChangeStatus(scope.$index, scope.row, 0)" v-show="scope.row.status == 1">禁用</el-button>
              <el-button size="small" :icon="Edit" @click="onChangeStatus(scope.$index, scope.row, 1)" v-show="scope.row.status == 0">启用</el-button>
              <el-button size="small" :icon="Delete" type="danger" plain @click="onChangeStatus(scope.$index, scope.row, -1)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <div class="mg-pagination-box">
          <pagination
            v-show="pager.totalCount > 0"
            :total="pager.totalCount"
            :page.sync="pager.pageIndex"
            :limit.sync="pager.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { get, getList, save, changeStatus } from '@/api/weixin/keyword'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const searchData: any = ref({ mallId: mallId })
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const statusList = [
  { value: 1, label: '启用' },
  { value: 0, label: '禁用' },
]
const allStatusList = [{ value: -1, label: '删除' }, ...statusList]

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  let result: any = await getList(searchData.value)
  pager.value = result.data || []
  pager.value.listLoading = false
  loading.close()
}

const paginationFunc = (e: any) => {
  pager.value.pageIndex = e.page
  pager.value.pageSize = e.limit
  onSearch()
}

const getStatusLabel = (status: any) => {
  return statusList.find((t) => t.value == status)?.label
}

const getStatusTextType = (status: any) => {
  return status == 1 ? 'success' : status == 0 ? 'warning' : ''
}

const onNew = () => {
  router.push({
    name: 'keywordEdit',
    query: { mallID: mallId, id: 0 },
  })
}

const onEdit = (index: number, row: any) => {
  router.push({
    name: 'keywordEdit',
    query: { mallID: mallId, id: row.id },
  })
}

const onChangeStatus = async (index: number, row: any, toStatus: any) => {
  const action = allStatusList.find((t) => t.value == toStatus)?.label
  if (action == null) {
    return
  }

  ElMessageBox.confirm('确定' + action + '该记录吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  }).then(() => {
    changeStatus(mallId, row.id, toStatus)
      .then((res: any) => {
        if (res.bizCode == 1) {
          ElMessage.success(action + '成功')
        } else {
          ElMessage.error(action + '失败，详情：' + res.msg)
        }
      })
      .catch(() => {})
      .finally(() => {
        onSearch()
      })
  })
}

onSearch()
</script>

<style scoped>
.title {
  text-align: left;
  margin-bottom: 10px;
  font-size: larger;
  font-weight: bold;
}

.tool {
  text-align: left;
  margin-bottom: 10px;
}
</style>

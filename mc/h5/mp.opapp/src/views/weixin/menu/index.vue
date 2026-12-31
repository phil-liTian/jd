<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>微信3x5菜单</h1></div>
      <div class="mg-con-box">
        <el-form ref="form" label-width="auto" :inline="true" class="mg-search-box">
          <el-form-item label="发布时间">
            <el-date-picker
              v-model="pubTimeRange"
              type="daterange"
              value-format="YYYY-MM-DD"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
            />
          </el-form-item>
          <el-form-item label="状态">
            <el-select v-model="searchData.pubStatus" placeholder="请选择" clearable>
              <el-option v-for="item in pubStatusList" clearable :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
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
          <el-table-column prop="name" label="菜单名称" width="200" />
          <el-table-column prop="updateTime" label="最后修改">
            <template #default="scope">
              {{ scope.row.updateTime + ', ' + (scope.row.updator ? scope.row.updator : scope.row.creator || '') }}
            </template>
          </el-table-column>
          <el-table-column prop="pubTime" label="发布时间" width="300">
            <template #default="scope">
              {{ scope.row.pubTime ? scope.row.pubTime : '未发布' }}
            </template>
          </el-table-column>
          <el-table-column prop="pubStatus" label="状态" width="100">
            <template #default="scope">
              {{ getPubStatusLabel(scope.row.pubStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="操作" header-align="center" width="300">
            <template #default="scope">
              <el-button size="small" :icon="Edit" @click="onEdit(scope.$index, scope.row)" v-if="scope.row.pubStatus == 0">编辑</el-button>
              <el-button size="small" :icon="Edit" @click="onCopy(scope.$index, scope.row)" v-if="[1, 2].includes(scope.row.pubStatus)">复制</el-button>
              <el-button size="small" :icon="Delete" type="danger" plain @click="onDel(scope.$index, scope.row)" v-if="scope.row.pubStatus != 1"
                >删除</el-button
              >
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
import { getList, del } from '@/api/weixin/menu'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const searchData: any = ref({ mallId: mallId, pubStartTime: '', pubEndTime: '' })
const pubTimeRange = ref([])
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const pubStatusList = [
  { value: 0, label: '待发布' },
  { value: 1, label: '使用中' },
  { value: 2, label: '已过期' },
]

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  pubTimeRange.value = pubTimeRange.value || []
  searchData.value.pubStartTime = pubTimeRange.value[0] ? pubTimeRange.value[0] + ' 00:00:00' : ''
  searchData.value.pubEndTime = pubTimeRange.value[1] ? pubTimeRange.value[1] + ' 23:59:59' : ''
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

const getPubStatusLabel = (status: any) => {
  return pubStatusList.find((t) => t.value == status)?.label
}

const onNew = () => {
  router.push({
    name: 'menuEdit',
    query: { mallID: mallId },
  })
}

const onEdit = (index: number, row: any) => {
  router.push({
    name: 'menuEdit',
    query: { mallID: mallId, id: row.id },
  })
}

const onCopy = (index: number, row: any) => {
  router.push({
    name: 'menuEdit',
    query: { mallID: mallId, copyId: row.id },
  })
}

const onDel = async (index: number, row: any) => {
  ElMessageBox.confirm('确定删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  }).then(() => {
    del(mallId, row.id)
      .then((res: any) => {
        if (res.bizCode == 1) {
          ElMessage.success('删除成功')
        } else {
          ElMessage.error('删除失败，详情：' + res.msg)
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

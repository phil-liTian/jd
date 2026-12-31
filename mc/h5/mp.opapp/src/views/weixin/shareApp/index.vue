<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>商场共用微信公众号</h1></div>
      <div class="mg-con-box">
        <el-form ref="form" label-width="auto" :inline="true" class="mg-search-box">
          <el-form-item label="商场">
            <el-select v-model="searchData.mallId" placeholder="请选择" filterable clearable>
              <el-option v-for="mall in malls" clearable :key="mall.id" :label="mall.name" :value="mall.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="公众号所在商场">
            <el-select v-model="searchData.appMallId" placeholder="请选择" filterable clearable>
              <el-option v-for="mall in malls" clearable :key="mall.id" :label="mall.name" :value="mall.id" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain :icon="Search" @click="onSearch" round>查询</el-button>
          </el-form-item>
        </el-form>

        <el-divider />
        <div class="tool">
          <el-button type="primary" plain :icon="Plus" @click="onNew">新增</el-button>
          <el-button type="primary" plain :icon="Refresh" @click="onSearch()">刷新</el-button>
        </div>
        <el-table v-if="pager.data" :data="pager.data" stripe style="width: 100%" :loading="pager.listLoading">
          <el-table-column prop="id" label="编号" width="100" />
          <el-table-column prop="projectName" label="集团商场">
            <template #default="scope">
              {{ scope.row.projectName }}
            </template>
          </el-table-column>
          <el-table-column prop="mallId" label="商场">
            <template #default="scope">
              {{ scope.row.mallName }}
            </template>
          </el-table-column>
          <el-table-column prop="appMallId" label="公众号所在商场">
            <template #default="scope">
              {{ scope.row.appMallName }}
            </template>
          </el-table-column>
          <el-table-column prop="updateTimeDesc" label="修改时间">
            <template #default="scope">
              {{ `${scope.row.updateTime} ，${scope.row.updator || ''}` }}
            </template>
          </el-table-column>
          <el-table-column label="操作" header-align="center" width="300">
            <template #default="scope">
              <el-button size="small" :icon="Edit" @click="onEdit(scope.$index, scope.row)">编辑</el-button>
              <el-button size="small" type="danger" plain :icon="Delete" @click="onDel(scope.$index, scope.row)">删除</el-button>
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
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh, DocumentDelete } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { get, getList, save, del, getMalls, getProjectConfigs } from '@/api/weixin/shareApp'

const route = useRoute()
const router = useRouter()
const searchData: any = ref({ mallId: '', appMallId: '' })
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const projects: any = ref([])
const malls: any = ref([])
const mallsDict: any = ref({})

const init = async () => {
  pager.value.listLoading = true
  initProjects()
  await initMalls()
  onSearch()
}

const initProjects = async () => {
  const res: any = await getProjectConfigs()
  projects.value = res.data || []
}
const getProjectName = (mallId: any) => {
  return projects.value.find((t: any) => t.idlist?.includes(mallId))?.name
}

const initMalls = async () => {
  const res: any = await getMalls('')
  malls.value = res.data || []
  mallsDict.value = Object.assign({}, ...malls.value.map((t: any) => ({ [t.id]: t.name })))
}

const getMallName = (mallId: any) => {
  const name = mallsDict.value[mallId] || ''
  return `${name}[${mallId}]`
}

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  let result: any = await getList(searchData.value.mallId, searchData.value.appMallId, searchData.value.pageIndex, searchData.value.pageSize)
  let pagerData = result.data || []
  prepareNames(pagerData.data)
  pager.value = pagerData
  pager.value.listLoading = false
  loading.close()
}

const prepareNames = (listData: any) => {
  for (const i in listData) {
    listData[i].mallName = getMallName(listData[i].mallId)
    listData[i].appMallName = getMallName(listData[i].appMallId)
    listData[i].projectName = getProjectName(listData[i].appMallId)
  }
}

onMounted(() => {
  init()
})

const paginationFunc = (e: any) => {
  pager.value.pageIndex = e.page
  pager.value.pageSize = e.limit
  onSearch()
}

const onNew = () => {
  router.push({
    name: 'weixinShareAppEdit',
    query: { id: 0 },
  })
}

const onEdit = (index: number, row: any) => {
  router.push({
    name: 'weixinShareAppEdit',
    query: { id: row.id },
  })
}

const onDel = async (index: number, row: any) => {
  ElMessageBox.confirm(`确定删除该记录吗？`, '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(() => {
      doDel(row.id)
    })
    .catch(() => {})
}
const doDel = async (id: any) => {
  del(id)
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success('删除成功')
      } else {
        ElMessage.error('删除失败，详情：' + res.msg)
      }
    })
    .catch((err) => {
      ElMessage.error('删除失败，详情：' + err)
    })
    .finally(() => {
      onSearch()
    })
}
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

<template>
  <el-container>
    <el-main>
      <el-form :mode="searchForm" size="large" @submit.prevent>
        <el-form-item>
          <el-input
            v-model="searchForm.name"
            placeholder="关键字搜索"
            :prefix-icon="Search"
            style="width: 320px; margin-left: auto"
            clearable
            @input="filterData"
          ></el-input>
        </el-form-item>
      </el-form>
      <el-table :data="tableData.data" v-loading="tableData.loading" stripe border style="width: 100%">
        <el-table-column label="项目ID" prop="projectID" width="150" />
        <el-table-column label="项目名称" prop="name" min-width="180">
          <template v-slot="scope">
            <el-button type="primary" link @click="gotoPage(scope.row)">{{ scope.row.name }}</el-button>
          </template>
        </el-table-column>
        <el-table-column label="绑定项目ID" prop="mallID" min-width="180">
          <template v-slot="scope">
            {{ (scope.row.mallID || '').replace(/,/gi, '，') }}
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="300">
          <template #default="scope">
            <el-button type="primary" link @click="gotoPage(scope.row)">访问</el-button>
          </template>
        </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import pagination from '@/components/Pagination/index.vue'

const searchForm = reactive({
  name: '',
})

let stageData = []

let copyData = []

let router = useRouter()

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 20,
  totalCount: 0,
  loading: true,
})

const filterData = () => {
  copyData = stageData.filter(
    (item) =>
      item.name.match(new RegExp(searchForm.name, 'gim')) ||
      `${item.mallID}`.match(new RegExp(searchForm.name, 'gim')) ||
      `${item.projectID}`.match(new RegExp(searchForm.name, 'gim'))
  )
  tableData.pageIndex = 1
  getPaginationData()
}

const getList = async () => {
  tableData.loading = true
  const res: any = await getProjectList()
  if (res.bizCode === 1) {
    stageData = res.data || []
    copyData = res.data || []
    getPaginationData()
  }
  tableData.loading = false
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getPaginationData()
}

const getPaginationData = () => {
  const d = JSON.parse(JSON.stringify(copyData))
  tableData.totalCount = copyData.length
  const startIndex = tableData.pageSize * (tableData.pageIndex - 1)
  tableData.data = d.slice(startIndex, startIndex + tableData.pageSize)
}

const gotoPage = (row) => {
  const routeData = router.resolve({
    name: 'planList',
    query: {
      projectID: row.projectID,
    },
  })
  window.open(routeData.href, '_blank')
}

onMounted(() => {
  getList()
})
</script>

<style lang="scss" scoped></style>

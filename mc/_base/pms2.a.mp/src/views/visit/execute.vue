<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="title-line">查看执行情况</div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="area" width="150" label="执行区域" />
            <el-table-column width="210" label="应拜访客户数（人）">
              <template #default="scope">
                <el-text v-if="scope.row.visitType != 2">{{ scope.row.totalCount }}</el-text>
              </template>
            </el-table-column>
            <el-table-column width="210" label="未拜访客户数（人）">
              <template #default="scope">
                <el-link type="primary" @click="showUnVisit(scope)" v-if="scope.row.visitType != 2">{{ scope.row.unVisitCount }}</el-link>
              </template>
            </el-table-column>
            <el-table-column width="210" label="当前任务执行率">
              <template #default="scope">
                <el-text v-if="scope.row.visitType != 2">{{ scope.row.percent }}</el-text>
              </template>
            </el-table-column>
            <el-table-column width="210" label="已拜访客户数（人）">
              <template #default="scope">
                <el-link type="primary" @click="gotoVisit(scope)">{{ scope.row.visitCount }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="expiredVisitCount" width="210" label="已过期数量（个）" />
            <el-table-column prop="questionCount" width="210" label="挖掘问题数量（个）" />
            <el-table-column prop="questionToDemandCount" width="210" label="问题转需数量（个）" />
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
      </div>
    </div>
    <el-dialog title="未拜访客户信息" v-model="dialogNotVisitVisible" width="55%" @close="dialogNotVisitVisible = false">
      <el-table :data="notVisitTable.pageData">
        <el-table-column prop="area" label="执行区域" width="100" />
        <el-table-column prop="groupNameStr" label="拜访集团" width="200" />
        <el-table-column prop="mallNameStr" label="拜访项目" width="200" />
        <el-table-column prop="cmsUserName" label="拜访人" width="200" />
        <el-table-column prop="cmsUserMobile" label="联系电话" width="120" />
        <el-table-column prop="cmsUserEmail" label="邮箱" width="200" />
      </el-table>
      <EmptyArea v-if="notVisitTable.emptyShow" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogNotVisitVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogNotVisitVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import EmptyArea from '@/components/MP/empty.vue'
import { jobGetExecuteList, jobGetUnVisitList } from '@/api/visit'
import { onMounted, ref, reactive } from 'vue'
import { useRoute, useRouter } from 'vue-router'
const use_Router = useRouter()
const router = useRoute()
let dialogNotVisitVisible = ref(false)
let notVisitTable = reactive({
  total: 0,
  listLoading: false,
  emptyShow: false,
  pageData: [],
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const gotoVisit = (scope: { row: { areaId: number; jobId: number } }) => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/recordManage?areaId=${scope.row.areaId}&id=${scope.row.jobId}&status=2`)
}

const showUnVisit = async (scope: { row: { areaId: number; jobId: number } }) => {
  dialogNotVisitVisible.value = true
  notVisitTable.emptyShow = false
  notVisitTable.listLoading = true
  var res: any = await jobGetUnVisitList({ areaId: scope.row.areaId, jobId: scope.row.jobId })
  notVisitTable.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    var list = res.d.data
    list.forEach((ele) => {
      ele.groupNameStr = `[${ele.groupId}]${ele.groupName}`
      ele.mallNameStr = `[${ele.mallId}]${ele.mallName}`
    })
    notVisitTable.pageData = list
    notVisitTable.total = res.d.data.totalCount
  }
  notVisitTable.emptyShow = !notVisitTable.pageData.length
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var res: any = await jobGetExecuteList({ id: router.query.id })
  table.listLoading = false
  if (res.m == 1 && res.d.bizCode == 1) {
    var list = res.d.data
    list.forEach((ele) => {
      ele.percent = ((ele.visitCount / ele.totalCount) * 100).toFixed(2) + '%'
    })
    table.pageData = list
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
onMounted(() => {
  // 初始进入后加载数据
  getList()
})
</script>
<style lang="scss" scoped>
.title-line {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  border-bottom: 1px solid #e4e7ed;
  font-weight: 600;
  margin: 0 0 20px 10px;
}
.pm-con {
  padding: 0 20px;
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务">
                  <el-input v-model="searchData.jobName" style="width: 80%" placeholder="请输入任务ID或任务名称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="拜访类型">
                  <el-select v-model="searchData.visitType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="任务拜访"></el-option>
                    <el-option :value="2" label="自主拜访"></el-option>
                    <el-option :value="3" label="系统派发"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务状态">
                  <el-select v-model="searchData.jobStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="待下发"></el-option>
                    <el-option :value="2" label="已下发"></el-option>
                    <el-option :value="3" label="已结束"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务创建时间">
                  <el-date-picker
                    v-model="createTime"
                    @change="onDatePick($event, 1)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务开始时间">
                  <el-date-picker
                    v-model="startTime"
                    @change="onDatePick($event, 2)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务结束时间">
                  <el-date-picker
                    v-model="endTime"
                    @change="onDatePick($event, 3)"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                    :default-time="defaultTime"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="createTask()">新建拜访任务</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="任务ID" />
            <el-table-column prop="jobName" width="160" label="任务名称" />
            <el-table-column prop="createTime" width="160" label="任务创建时间" />
            <el-table-column prop="startTime" width="160" label="任务开始时间" />
            <el-table-column prop="endTime" width="160" label="任务结束时间" />
            <el-table-column width="110" label="拜访类型">
              <template v-slot="scope">
                <span v-if="scope.row.visitType == 1">任务拜访</span>
                <span v-else-if="scope.row.visitType == 2">自主拜访</span>
                <span v-else-if="scope.row.visitType == 3">系统派发</span>
              </template>
            </el-table-column>
            <el-table-column width="100" label="任务状态">
              <template v-slot="scope">
                <span v-if="scope.row.jobStatus == 1">待下发</span>
                <span v-else-if="scope.row.jobStatus == 2">已下发</span>
                <span v-else-if="scope.row.jobStatus == 3">已结束</span>
              </template>
            </el-table-column>
            <el-table-column prop="commitNoteCount" width="180" label="当前回收记录数量（条）" />
            <el-table-column prop="waitCommitNoteCount" width="200" label="剩余待处理问题数量（个）" />
            <el-table-column prop="totalQuestionCount" width="150" label="总问题数量（个）" />
            <el-table-column prop="doQuestionCount" width="170" label="已处理问题数量（个）" />
            <el-table-column prop="creater" width="160" label="任务创建人" />
            <el-table-column label="操作" width="250" fixed="right">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                </template>
                <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate" :key="item.type">
                      <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small"
                      >更多<el-icon class="el-icon--right"> <ArrowDown /> </el-icon
                    ></el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-if="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getJobPagerList, jobDistribute, jobDelete } from '@/api/visit'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import checkPermission from '@/utils/permission'
import { useRoute, useRouter } from 'vue-router'
const router = useRoute()
const use_Router = useRouter()
const defaultTime: [Date, Date] = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]
let createTime = ref('')
let startTime = ref('')
let endTime = ref('')

const searchData = reactive({
  createTime1: '',
  createTime2: '',
  endTime1: '',
  endTime2: '',
  jobName: '',
  jobStatus: '',
  startTime1: '',
  startTime2: '',
  visitType: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const onDatePick = (data: string[], type: number) => {
  switch (type) {
    case 1:
      searchData.createTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.createTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 2:
      searchData.startTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.startTime2 = data ? data[1] + ' 23:59:59' : ''
      break
    case 3:
      searchData.endTime1 = data ? data[0] + ' 00:00:00' : ''
      searchData.endTime2 = data ? data[1] + ' 23:59:59' : ''
      break
  }
}

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    createTime1: '',
    createTime2: '',
    endTime1: '',
    endTime2: '',
    jobName: '',
    jobStatus: '',
    startTime1: '',
    startTime2: '',
    visitType: '',
  })
  createTime.value = ''
  startTime.value = ''
  endTime.value = ''
  searchFuc()
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getJobPagerList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    orderList.forEach((ele) => {
      ele.operate = []
      if (ele.visitType !== 3) {
        // 任务拜访、自主拜访
        if (ele.jobStatus === 1) {
          //待下发
          ele.operate.push({
            type: 1,
            name: '编辑',
          })
          if (checkPermission('CheckVisitJobDelete')) {
            ele.operate.push({
              type: 2,
              name: '删除',
            })
          }
        }
      }
      if (ele.jobStatus === 1 && checkPermission('CheckVisitJobDistribute')) {
        //待下发
        ele.operate.push({
          type: 3,
          name: '下发',
        })
      }
      if (ele.jobStatus !== 1) {
        if (checkPermission('CheckVisitJobGet')) {
          ele.operate.push({
            type: 4,
            name: '查看任务详情',
          })
        }
        ele.operate.push({
          type: 5,
          name: '查看拜访记录',
        })
        if (checkPermission('CheckVisitJobExecuteList')) {
          ele.operate.push({
            type: 6,
            name: '查看执行情况',
          })
        }
        if (checkPermission('CheckVisitQuestionDo')) {
          ele.operate.push({
            type: 7,
            name: '处理挖掘问题',
          })
        }
      }
    })

    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const createTask = () => {
  use_Router.push({
    path: '/a/pms2/visit/taskCreate',
  })
}
const distribute = async (id: number) => {
  const res: any = await jobDistribute({
    id: id,
  })
  if (res.d.bizCode === 1) {
    ElMessage('下发成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}

const deleteJob = async (id: number) => {
  const res: any = await jobDelete({
    id: id,
  })
  if (res.d.bizCode === 1) {
    ElMessage('删除成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}

const operate = (name: string, scope: { row: { id: number } }) => {
  switch (name) {
    case '编辑':
      use_Router.push({
        path: '/a/pms2/visit/taskCreate',
        query: {
          id: scope.row.id,
        },
      })
      break
    case '删除':
      ElMessageBox.confirm('是否确定删除任务?', '任务删除', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          deleteJob(scope.row.id)
        })
        .catch(() => {})
      break
    case '下发':
      ElMessageBox.confirm('是否确定下发任务?', '任务删除', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'info',
      })
        .then(() => {
          distribute(scope.row.id)
        })
        .catch(() => {})
      break
    case '查看任务详情':
      use_Router.push({
        path: '/a/pms2/visit/taskCreate',
        query: {
          id: scope.row.id,
          isDisable: 'true',
        },
      })
      break
    case '查看拜访记录':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/recordManage?id=${scope.row.id}`)
      break
    case '查看执行情况':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/execute?id=${scope.row.id}`)
      break
    case '处理挖掘问题':
      window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/question?id=${scope.row.id}`)
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
})
onActivated(() => {
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
.pm-con {
  padding: 0 20px;
}
</style>

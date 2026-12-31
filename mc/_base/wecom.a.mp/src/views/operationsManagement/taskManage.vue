<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>

      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="searchData" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="任务名称" prop="jobName">
                <el-input class="wd-320" v-model="searchData.jobName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="任务类型" prop="jobType">
                <el-select v-model="searchData.jobType" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option :value="null" label="全部"></el-option>
                  <el-option :value="1" label="入群回访"></el-option>
                  <el-option :value="2" label="客户添加回访"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="任务状态" prop="jobStatus">
                <el-select v-model="searchData.jobStatus" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in activeStatus" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(activeFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission(qyPermisstion.JobEdit)">
        <el-button plain type="primary" @click="addActive">新增任务</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
          <el-table-column label="任务ID" width="180" prop="id"></el-table-column>
          <el-table-column label="任务名称" width="180" prop="jobName"></el-table-column>
          <el-table-column label="任务类型" width="180" prop="jobWayText"></el-table-column>
          <el-table-column label="任务有效期" width="180" prop="jobCycleText"></el-table-column>
          <el-table-column label="任务有效时间" width="350" prop="timeText"> </el-table-column>
          <el-table-column label="任务对象" width="180" prop="users"> </el-table-column>
          <el-table-column label="任务状态" width="180" prop="jobStatusText"> </el-table-column>
          <el-table-column label="任务创建时间" width="180" prop="createTime"> </el-table-column>
          <el-table-column label="任务创建人" width="180" prop="creator"> </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="250">
            <template v-slot="scope" v-if="checkPermission(qyPermisstion.JobEdit)">
              <el-button v-if="scope.row.jobStatus !== 2 && scope.row.jobStatus !== 4" link type="primary" size="small" @click="handleActive(scope.row.id)"
                >编辑</el-button
              >
              <el-button
                v-if="scope.row.jobStatus === 2 || scope.row.jobStatus === 4"
                link
                type="primary"
                size="small"
                @click="handleActive(scope.row.id, 'readonly')"
                >查看</el-button
              >
              <el-button link type="primary" size="small" @click="handleActive(scope.row.id, 'copy')">复制</el-button>
              <el-button
                v-if="scope.row.activityStatus == 1 || scope.row.jobStatus == 2"
                link
                type="primary"
                size="small"
                @click="handleActive(scope.row.id, 'stop')"
                >暂停任务</el-button
              >
              <el-button v-if="scope.row.jobStatus === 3" link type="primary" size="small" @click="handleActive(scope.row.id, 'reback')">恢复任务</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import { ElMessage, FormInstance } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { getTaskListApi, fixTaskStatusApi } from '@/api/wecom/operationsManagement'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const activeFormRef = ref<FormInstance>()
const activeStatus = ref<any>([
  { name: '全部', id: null },
  { name: '未开始', id: 1 },
  { name: '进行中', id: 2 },
  { name: '已停止', id: 3 },
  { name: '已结束', id: 4 },
])

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const searchData = reactive({
  mallId: mallID.value,
  jobName: '',
  jobStatus: '',
  jobType: '',
})

async function getData() {
  const res: any = await getTaskListApi({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchData,
  })
  if (res.bizCode === 1) {
    let result = res.data.data
    result.forEach((item: any) => {
      item.timeText = item.jobCycle == 1 ? '--' : `${item.jobStartTime}-${item.jobEndTime}`
      item.jobStatusText = activeStatus.value.find((items: any) => items.id === item.jobStatus)?.name || '--'
      item.jobWayText = item.jobWay == 1 ? '入群回访' : '客户添加回访'
      item.jobCycleText = item.jobCycle == 1 ? '永久有效' : '自定义时间有效'
    })
    tableData.data = res.data?.data || []
    tableData.totalCount = res.data?.totalCount || 0
  }
}

function submitForm() {
  tableData.pageIndex = 1
  getData()
}

//重置
async function resetForm(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

//新增任务
function addActive() {
  use_Router.push({
    path: '/a/wecom/operationsManagement/taskConfigBase',
    query: {
      mallID: mallID.value,
    },
  })
}

//暂停任务
async function stopActive(acid: String, ftype: String) {
  const res: any = await fixTaskStatusApi({
    id: acid,
    operate: ftype === 'stop' ? 2 : 1,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '修改成功',
      type: 'success',
    })
    submitForm()
  } else {
    ElMessage({
      message: '修改失败，请重试',
      type: 'error',
    })
  }
}

//处理操作按钮
function handleActive(id: string, fixtype?: String) {
  if (fixtype === 'stop' || fixtype === 'reback') {
    stopActive(id, fixtype)
  } else {
    let obj: any = {}
    if (fixtype) {
      obj.fixtype = fixtype
    }
    use_Router.push({
      path: '/a/wecom/operationsManagement/taskConfigBase',
      query: {
        mallID: mallID.value,
        id,
        ...obj,
      },
    })
  }
}

//翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

onMounted(() => {
  getData()
})
</script>
<style lang="scss"></style>

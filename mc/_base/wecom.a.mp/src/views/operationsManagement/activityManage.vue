<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <el-tabs v-model="type" @tab-click="handleClick">
        <el-tab-pane label="群活动" :name="2"> </el-tab-pane>
        <el-tab-pane label="客户活动" :name="1"> </el-tab-pane>
      </el-tabs>
      <div class="mg-search-box">
        <el-form ref="activeFormRef" :model="activeForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="活动名称" prop="activityName">
                <el-input class="wd-320" v-model="activeForm.activityName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="活动状态" prop="activityStatus">
                <el-select v-model="activeForm.activityStatus" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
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
      <div class="mg-operation-box" v-if="checkPermission(qyPermisstion.ActivityEdit)">
        <el-button plain type="primary" @click="addActive">新增活动</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
          <el-table-column label="活动ID" width="180" prop="id"></el-table-column>
          <el-table-column label="活动名称" width="180" prop="activityName"></el-table-column>
          <el-table-column label="活动创建时间" width="180" prop="createTime"></el-table-column>
          <el-table-column label="活动周期" width="180" prop="activityCycleText"> </el-table-column>
          <el-table-column label="活动时间" width="300" prop="activityTimesText"> </el-table-column>
          <el-table-column label="活动状态" width="180" prop="activityStatusText"> </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="250">
            <template v-slot="scope" v-if="checkPermission(qyPermisstion.ActivityEdit)">
              <el-button v-if="scope.row.activityStatus !== 4" link type="primary" size="small" @click="handleActive(scope.row.id, 'editor')">编辑</el-button>
              <el-button link type="primary" size="small" @click="handleActive(scope.row.id, 'copy')">复制</el-button>
              <el-button
                v-if="scope.row.activityStatus == 2 || scope.row.activityStatus == 1"
                link
                type="primary"
                size="small"
                @click="handleActive(scope.row.id, 'stop')"
                >暂停活动</el-button
              >
              <el-button v-if="scope.row.activityStatus === 3" link type="primary" size="small" @click="handleActive(scope.row.id, 'reback')"
                >恢复活动</el-button
              >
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
import { onMounted, reactive, ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import { TabsPaneContext, ElMessage, dayjs, FormInstance } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { getActiveListApi, fixActiveStatusApi } from '@/api/wecom/operationsManagement'
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const type = ref(Number(route.query.type) || 2) //2 群活动 1 客户活动
const activeFormRef = ref<FormInstance>()
const handleClick = (tab: TabsPaneContext, event: Event) => {
  type.value = tab.props.name as number
  getData()
}

const activeStatus = ref<any>([
  { name: '进行中', id: 2 },
  { name: '未开始', id: 1 },
  { name: '已结束', id: 4 },
  { name: '已停止', id: 3 },
  { name: '全部', id: null },
])
const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
function submitForm() {
  tableData.pageIndex = 1
  getData()
}
const activeForm = ref({
  activityName: '',
  activityStatus: '',
})
const weekDates = [
  { name: '星期一', id: 1, wname: '一' },
  { name: '星期二', id: 2, wname: '二' },
  { name: '星期三', id: 3, wname: '三' },
  { name: '星期四', id: 4, wname: '四' },
  { name: '星期五', id: 5, wname: '五' },
  { name: '星期六', id: 6, wname: '六' },
  { name: '星期日', id: 7, wname: '日' },
]
async function getData() {
  const res: any = await getActiveListApi({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...activeForm.value,
    activityType: type.value,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    let result = res.data.data
    result.forEach((item: any) => {
      let weekNames = ['']
      if (item?.weekList) {
        weekNames = weekDates.filter((item1) => item.weekList?.includes(item1.id)).map((item2) => item2.wname)
      }
      if (item?.dayOfMonth) {
        item.dayOfMonth.join(',')
      }
      const timsData: any = {
        0: `每日，${item.startTime}-${item.endTime}`, //日
        1: `每周${weekNames?.join(',')}，${item.startTime}-${item.endTime}`, //周
        2: `每月${item.dayOfMonth}号，${item.startTime}-${item.endTime}`, //月
      }

      let tims = ''
      if (item.activityCycle == 1) {
        item.activityCycleText = '单次活动'
        tims = `${dayjs(item.startDateTime).format('YYYY年MM月DD日 HH:mm:ss')}-${dayjs(item.endDateTime).format('YYYY年MM月DD日 HH:mm:ss')}`
      } else {
        item.activityCycleText = '循环活动'
        tims = timsData[item.activityFrequency]
      }
      item.activityStatusText = activeStatus.value.find((statusitem: any) => statusitem.id === item.activityStatus).name
      item.activityTimesText = tims
    })
    tableData.data = res.data?.data || []
    tableData.totalCount = res.data?.totalCount || 0
  }
}
//重置
const resetForm = async (formEl: FormInstance | undefined) => {
  formEl?.resetFields()
  submitForm()
}
//新增活动
function addActive() {
  use_Router.push({
    path: `activeConfigBase`,
    query: {
      mallID: mallID.value,
      type: type.value,
    },
  })
}
//暂停活动
async function stopActive(acid: String, ftype: String) {
  const res: any = await fixActiveStatusApi({
    id: acid,
    status: ftype === 'stop' ? 3 : 2,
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
function handleActive(id: string, fixtype: String) {
  if (fixtype === 'stop' || fixtype === 'reback') {
    stopActive(id, fixtype)
  } else {
    use_Router.push({
      path: `activeConfigBase`,
      query: {
        mallID: mallID.value,
        type: type.value,
        id: id,
        fixtype: fixtype,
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

<template>
  <el-container>
    <el-main>
      <el-form size="large">
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="操作时间">
              <div style="width: 270px">
                <el-date-picker
                  v-model="defaultTime"
                  type="daterange"
                  range-separator="~"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  unlink-panels
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                  :disabled-date="disabledDate"
                  :clearable="false"
                  :editable="false"
                />
              </div>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <el-table :data="tableData.data" v-loading="tableData.isLoading" stripe border style="width: 100%">
        <el-table-column prop="createUser" label="操作人" width="220" />
        <el-table-column prop="createTime" label="操作时间" width="320" />
        <el-table-column prop="checkPoint" label="操作内容">
          <template v-slot="scope"
            >{{ scope.row.OpInfo }}
            (
            <el-button v-if="!!scope.row.beforeData" type="primary" link @click="handleDetails(scope.row)"> 修改前，【详情】,</el-button>
            <el-button type="primary" link @click="handleDetails(scope.row)"> 修改后【详情】</el-button>
            )
          </template>
        </el-table-column>
      </el-table>
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
const route = useRoute()
const router = useRouter()
const searchForm = reactive<any>({
  projectId: route.query.projectID || 0,
  beginTime: dayjs().subtract(1, 'day').format('YYYY-MM-DD 00:00:00'),
  endTime: dayjs().format('YYYY-MM-DD 23:59:59'),
})
const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
  isLoading: false
})
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}
const defaultTime = computed({
  get() {
    if (searchForm.beginTime && searchForm.endTime) {
      return [dayjs(searchForm.beginTime).format('YYYY-MM-DD 00:00:00'), dayjs(searchForm.endTime).format('YYYY-MM-DD 23:59:59')]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      searchForm.beginTime = dayjs(value[0]).format('YYYY-MM-DD 00:00:00')
      searchForm.endTime = dayjs(value[1]).format('YYYY-MM-DD 23:59:59')
    } else {
      searchForm.beginTime = ''
      searchForm.endTime = ''
    }
    getList()
  },
})
onMounted(() => {
  getList()
})
const getList = async () => {
  if (tableData.isLoading) return
  tableData.isLoading = true
  try {
    const res: any = await globalLimitLogListSearch({
      ...searchForm,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
    })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  tableData.isLoading = false
}
const handleDetails = (item: any) => {
  const routeData = router.resolve({
    name: 'pushLimit',
    query: {
      projectID: item.projectID,
      logId: item.id,
    },
  })
  window.open(routeData.href, '_blank')
}
//设置只能搜索三个月内的数据
const disabledDate = (time: any) => {
  if (defaultTime.value && defaultTime.value[0]) {
    // 获取选择的开始日期
    const startDate = defaultTime.value[0].replace(/-/g, '/')
    // 允许的最大日期（开始日期后3个月）
    const maxDate = new Date(startDate)
    const nowDate = new Date()
    maxDate.setMonth(maxDate.getMonth() + 3)
    // 允许的最小日期（开始日期前3个月）
    const minDate = new Date(startDate)
    minDate.setMonth(minDate.getMonth() - 3)
    // 禁用超出开始日期一个月范围的日期
    return time.getTime() > nowDate.getTime() || time.getTime() > maxDate.getTime() || time.getTime() < minDate.getTime()
  }
  // 如果没有选择开始日期，则不禁用任何日期
  return false
}
</script>
<style lang="scss" scoped></style>

<template>
  <el-checkbox-group v-model="multipleSelection">
    <el-table :data="tableData.data" v-loading="isLoading" stripe border style="width: 100%">
      <el-table-column v-if="props.data.showMutiple" label="选择" width="55">
        <template #default="scope">
          <el-checkbox :label="' '" :value="scope.row.noticeID" />
        </template>
      </el-table-column>
      <el-table-column prop="noticeID" label="ID" width="110" />
      <el-table-column prop="name" label="计划名称" min-width="300"> </el-table-column>
      <el-table-column label="执行方式" width="140">
        <template #default="scope"> <Icon id="icon-dongzuo" size="14"></Icon> 事件触发 </template>
      </el-table-column>
      <el-table-column label="有效期" width="200">
        <template #default="scope">
          {{ getPlanTime(scope.row.eventNotice.startTime, scope.row.eventNotice.endTime) }}
        </template>
      </el-table-column>
      <el-table-column label="启用/禁用" width="100">
        <template #default="scope">
          <el-text v-if="scope.row.eventNotice?.status === 1" type="success">已启用</el-text>
          <el-text v-if="scope.row.eventNotice?.status === 2" type="danger">已禁用</el-text>
        </template>
      </el-table-column>
      <el-table-column label="" width="115">
        <template #header>
          <span>触发人次&nbsp;</span>
          <el-popover :width="300" content="运营计划中通过 “ 发资源 ” 节点的用户人次总和，包含发送成功、失败的用户。">
            <template #reference>
              <Icon id="icon-info" style="vertical-align: text-top"></Icon>
            </template>
          </el-popover>
        </template>
        <template #default="scope">
          {{ scope.row.sendCount }}
        </template>
      </el-table-column>
      <el-table-column prop="updator" label="更新人" width="180" />
      <el-table-column prop="updateTime" label="更新时间" width="180" />
      <el-table-column label="操作" fixed="right" width="280">
        <template #default="scope">
          <div class="column-table-btns">
            <template v-if="checkPermission(9)">
              <el-button type="primary" link @click="editPlan(scope.row)"> 编辑 </el-button>
            </template>
            <template v-if="checkPermission(12)">
              <el-button type="primary" link v-if="scope.row.eventNotice?.status === 1" @click="enablePlan(scope.row.noticeID, 2)">禁用</el-button>
              <el-button type="primary" link v-if="scope.row.eventNotice?.status === 2" @click="enablePlan(scope.row.noticeID, 1)">启用</el-button>
            </template>
            <template v-if="checkPermission(9)">
              <el-button type="primary" link v-if="!scope.row.isCanNotDel && !scope.row.sendCount" @click="delPlan(scope.row)">删除</el-button>
            </template>
            <el-dropdown
              trigger="click"
              :popper-options="{
                modifiers: [
                  {
                    name: 'computeStyles',
                    options: { gpuAcceleration: false, adaptive: false },
                  },
                ],
              }"
            >
              <span class="el-dropdown-link">
                <el-button type="primary" link> 更多 </el-button>
                <el-icon class="el-icon--right">
                  <i-ep-ArrowDown></i-ep-ArrowDown>
                </el-icon>
              </span>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item @click="handleOpenLogs(scope.row)">营销日志</el-dropdown-item>
                  <el-dropdown-item @click="handleOpenSummary(scope.row)">营销统计</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </template>
      </el-table-column>
    </el-table>
  </el-checkbox-group>
  <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />

  <!-- 选择分类 -->
  <select-category ref="selectCategoryRef"></select-category>
</template>

<script lang="ts" setup>
import { emitter } from '@/utils/eventBus'
import Pagination from '@/components/Pagination/index.vue'
import SelectCategory from '../SelectCategory/index.vue'

const emit = defineEmits<{
  (e: 'select', data: any): void
}>()

interface Props {
  data: any
}

const props = withDefaults(defineProps<Props>(), {
  data: {},
})

const multipleSelection = ref([])

const instance = getCurrentInstance()
const { $dayjs } = instance?.appContext.config.globalProperties

const route = useRoute()
const router = useRouter()

const selectCategoryRef = ref(null)
const atype = ref(route.query.atype)
const query_atype = atype.value ? { atype: atype.value } : {}
const isLoading = ref(false)

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
})

watch(
  () => multipleSelection.value,
  (value) => {
    emit('select', value)
  },
  {
    immediate: true,
    deep: true,
  }
)

// 编辑计划
const editPlan = (row: any) => {
  const routeData = router.resolve({
    name: 'noticeEdit',
    query: {
      projectID: row.projectID,
      planID: row.noticeID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      ...query_atype,
    },
  })
  window.open(routeData.href, '_blank')
}

// 启用|禁用计划
const enablePlan = (noticeID: number, status: number) => {
  const statusText = status === 1 ? '启用' : '禁用'
  ElMessageBox.confirm(`确认${statusText}当前运营计划？`, '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await enableNotice({
        noticeID,
        status,
      })
      if (res.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      }
    })
    .catch((res) => {})
}

// 删除营销计划
const delPlan = (row) => {
  ElMessageBox.confirm('确认删除当前运营计划？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await deleteNotice({
        noticeID: row.noticeID,
        projectID: row.projectID,
      })
      if (res.bizCode === 1) {
        ElMessage.success('删除成功')
        getList()
        emitter.emit('update-category')
      } else {
        ElMessage.error(res?.msg || '删除失败')
      }
    })
    .catch((res) => {})
}

// 获取营销计划分类列表
const getList = async () => {
  if (isLoading.value) return
  isLoading.value = true
  try {
    const res: any = await getNoticeList({
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      ...props.data.queryData,
    })
    if (res?.bizCode === 1) {
      tableData.data = res.data?.data || []
      tableData.totalCount = res.data?.totalCount || 0
    } else {
      tableData.data = []
      tableData.totalCount = 0
    }
  } catch (e) {}
  isLoading.value = false
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const getPlanTime = (startTime, endTime) => {
  if (startTime && endTime) {
    return $dayjs(startTime).format('YYYY-MM-DD') + ' 至 ' + $dayjs(endTime).format('YYYY-MM-DD')
  } else if (startTime) {
    return '从 ' + $dayjs(startTime).format('YYYY-MM-DD') + ' 开始'
  } else {
    return ''
  }
}

const handleOpenLogs = (row) => {
  const routeData = router.resolve({
    name: 'noticeLogs',
    query: {
      projectID: row.projectID,
      noticeID: row.noticeID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      type: row.type,
      ...query_atype,
    },
  })
  window.open(routeData.href, '_blank')
}

const handleOpenSummary = (row) => {
  const routeData = router.resolve({
    name: 'statisticsNotice',
    query: {
      projectID: row.projectID,
      noticeID: row.noticeID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      ...query_atype,
    },
  })
  window.open(routeData.href, '_blank')
}

const getData = () => {
  getList()
}

defineExpose({
  getData,
})
</script>

<style lang="scss" scoped></style>

<template>
  <el-checkbox-group v-model="multipleSelection">
    <el-table :data="tableData.data" v-loading="isLoading" stripe border style="width: 100%" :default-sort="{ prop: 'sendCount', order: null }">
      <el-table-column v-if="props.data.showMutiple" label="选择" width="55">
        <template #default="scope">
          <el-checkbox :label="' '" :value="scope.row.planID" />
        </template>
      </el-table-column>
      <template v-if="['5', '6'].includes(atype)">
        <el-table-column prop="businessType" label="业务类型" width="120">
          <template #default="scope">
            {{ getBusinessTypeName(scope.row.businessType) }}
          </template>
        </el-table-column>
        <el-table-column prop="businessActivityID" label="业务活动ID" width="120"></el-table-column>
      </template>
      <el-table-column prop="planID" label="ID" width="110" />
      <el-table-column prop="name" label="计划名称" min-width="300"> </el-table-column>
      <el-table-column label="执行方式" width="140">
        <template #default="scope">
          <div v-if="scope.row.type === 1">
            <Icon id="icon-single-loop" size="14"></Icon> 单次{{
              scope.row.oncePlan?.exeType === 1 ? '-立即' : scope.row.oncePlan?.exeType === 2 ? '-定时' : ''
            }}
          </div>
          <div v-if="scope.row.type === 2"><Icon id="icon-dongzuo" size="14"></Icon> 事件触发</div>
          <div v-if="scope.row.type === 3"><Icon id="icon-loop" size="14"></Icon> 周期执行</div>
        </template>
      </el-table-column>
      <el-table-column :label="timeLabel" width="200">
        <template #default="scope">
          <div v-if="scope.row.type === 1 && scope.row.oncePlan">
            {{ getPlanTime(scope.row.type, scope.row.oncePlan.executeTime) }}
          </div>
          <div v-if="scope.row.type === 2 && scope.row.eventPlan">
            {{ getPlanTime(scope.row.type, scope.row.eventPlan.startTime, scope.row.eventPlan.endTime) }}
          </div>
          <div v-if="scope.row.type === 3 && scope.row.cyclePlan">
            {{ getPlanTime(scope.row.type, scope.row.cyclePlan.startTime, scope.row.cyclePlan.endTime) }}
          </div>
        </template>
      </el-table-column>
      <el-table-column label="启用/禁用" width="100">
        <template #default="scope">
          <div v-if="scope.row.type === 2">
            <span class="status--success" v-if="scope.row.eventPlan?.status === 1">已启用</span>
            <span class="status--fail" v-if="scope.row.eventPlan?.status === 2">已禁用</span>
          </div>
          <div v-if="scope.row.type === 3">
            <span class="status--success" v-if="scope.row.cyclePlan?.status === 1">已启用</span>
            <span class="status--fail" v-if="scope.row.cyclePlan?.status === 2">已禁用</span>
          </div>
        </template>
      </el-table-column>
      <el-table-column label="发送状态" width="100" v-if="!['4', '5', '6'].includes(atype)">
        <template #default="scope">
          <div v-if="scope.row.type === 1">
            <span v-if="scope.row.oncePlan?.status === 1">未开始</span>
            <span class="status--success" v-if="scope.row.oncePlan?.status === 2">运行中</span>
            <span v-if="scope.row.oncePlan?.status === 3">已结束</span>
            <span class="status--fail" v-if="scope.row.oncePlan?.status === 5">发送失败</span>
          </div>
        </template>
      </el-table-column>
      <template v-if="!['4', '6'].includes(atype)">
        <el-table-column prop="benifits" label="权益发放" width="200" show-overflow-tooltip> </el-table-column>
        <el-table-column prop="messages" label="消息推送" width="200" show-overflow-tooltip> </el-table-column>
      </template>
      <el-table-column prop="sendCount" sortable label="" width="130" v-if="!['4', '6'].includes(atype)">
        <template #header>
          <span>触发人次&nbsp;</span>
          <el-popover :width="300" content="营销计划中通过 “ 发资源 ” 节点的用户人次总和，包含发送成功、失败的用户。">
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
              <el-button type="primary" link @click="editPlan(scope.row)">
                {{ scope.row.type === 1 && (scope.row.oncePlan?.status === 2 || scope.row.oncePlan?.status === 3) ? '查看' : '编辑' }}
              </el-button>
            </template>
            <template v-if="checkPermission(12)">
              <el-button
                type="primary"
                link
                v-if="scope.row.eventPlan?.status === 1 || scope.row.cyclePlan?.status === 1"
                @click="enablePlan(scope.row.planID, 2)"
                >禁用
              </el-button>
              <el-button
                type="primary"
                link
                v-if="scope.row.eventPlan?.status === 2 || scope.row.cyclePlan?.status === 2"
                @click="enablePlan(scope.row.planID, 1)"
                >启用
              </el-button>
            </template>
            <template v-if="checkPermission(9)">
              <el-button
                type="primary"
                link
                v-if="scope.row.type === 1 && [1, 5].includes(scope.row.oncePlan?.status) && scope.row.oncePlan?.exeType !== 2"
                @click="executePlan(scope.row)"
                >立即推送</el-button
              >
              <el-button type="primary" link v-if="scope.row.type === 1 && scope.row.oncePlan?.status === 2" @click="endPlan(scope.row)">立即结束</el-button>
              <el-button
                v-if="
                  (scope.row.type === 1 && [1, 5].includes(scope.row.oncePlan?.status)) ||
                  ([2, 3].includes(scope.row.type) && !scope.row.isCanNotDel && !scope.row.sendCount)
                "
                type="primary"
                link
                @click="delPlan(scope.row)"
                >删除</el-button
              >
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
                  <template v-if="checkPermission(9)">
                    <el-dropdown-item v-if="showCopylBtn" @click="copyPlan(scope.row)">创建副本</el-dropdown-item>
                  </template>
                  <el-dropdown-item @click="handleOpenLogs(scope.row, 1)">营销日志</el-dropdown-item>
                  <el-dropdown-item v-if="!['4', '6'].includes(atype)" @click="handleOpenSummary(scope.row)">营销统计</el-dropdown-item>
                  <el-dropdown-item @click="handleOpenLogs(scope.row, 2)">操作日志</el-dropdown-item>
                  <template v-if="checkPermission(11)">
                    <el-dropdown-item v-if="showSaveTplBtn" @click="savePlanModel(scope.row)" :disabled="scope.row.isTemplate">保存为模板</el-dropdown-item>
                  </template>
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
  <!-- 保存为模板 -->
  <save-plan-template ref="savePlanTemplateRef"></save-plan-template>
</template>

<script lang="ts" setup>
import { emitter } from '@/utils/eventBus'
import Pagination from '@/components/Pagination/index.vue'
import SelectCategory from '../SelectCategory/index.vue'
import SavePlanTemplate from '../SavePlanTemplate/index.vue'
import { ElMessage } from 'element-plus'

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
const savePlanTemplateRef = ref(null)
const atype = ref(route.query.atype)
const queryData = atype.value ? { atype: atype.value } : {}
const isLoading = ref(false)

const tableData = reactive({
  data: [],
  totalCount: 0,
  pageIndex: 1,
  pageSize: 10,
})

const businessList = reactive([
  {
    label: '会员权益',
    value: 'MP_MemberPrivilege',
  },
  {
    label: '付费会员',
    value: 'MP_VipPrivilege',
  },
  {
    label: '成长值',
    value: 'MP_MemberGrowthValue',
  },
  {
    label: '会员_会员卡_会员权益配置',
    value: 'MP_MemberPrivilege',
  },
])

// 是否显示保存为模板按钮
const showSaveTplBtn = computed(() => {
  if (['4', '5', '6'].includes(atype.value)) return false
  return true
})

// 是否显示保存为副本按钮
const showCopylBtn = computed(() => {
  if (['5', '6'].includes(atype.value)) return false
  return true
})

const timeLabel = computed(() => {
  if (['4', '5', '6'].includes(atype.value)) {
    return '有效期'
  } else {
    return '有效期/执行时间'
  }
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
  let otherQueryData = {}
  // 营销插件
  if (['5', '6'].includes(atype.value)) {
    otherQueryData = {
      businessType: row.businessType,
      businessActivityID: row.businessActivityID,
    }
  }
  const routeData = router.resolve({
    name: 'planEdit',
    query: {
      projectID: row.projectID,
      planID: row.planID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      ...queryData,
      ...otherQueryData,
    },
  })
  window.open(routeData.href, '_blank')
}

// 启用|禁用计划
const enablePlan = (planID: number, status: number) => {
  const statusText = status === 1 ? '启用' : '禁用'
  ElMessageBox.confirm(`确认${statusText}当前营销计划？`, '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await enableAutoPlan({
        planID,
        status,
      })
      if (res.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      }
    })
    .catch((res) => {})
}

// 创建副本
const copyPlan = (row) => {
  selectCategoryRef.value?.init({
    title: '创建副本',
    desc: '将当前营销计划创建副本到：',
    categoryID: row.categoryID,
    subCategoryID: row.subCategoryID,
    success: ({ result, done }) => {
      done()
      const routeData = router.resolve({
        name: 'planEdit',
        query: {
          projectID: row.projectID,
          copyPlanID: row.planID,
          categoryID: result.categoryID,
          subCategoryID: result.subCategoryID,
          ...queryData,
        },
      })
      window.open(routeData.href, '_blank')
    },
  })
}

// 保存为模板
const savePlanModel = (row) => {
  savePlanTemplateRef.value?.init({
    title: '保存为模板',
    data: {
      name: row.name,
      planID: row.planID,
      projectID: row.projectID,
      type: row.type,
    },
    success: async ({ result, done }) => {
      const { remark, ...params } = result
      const res: any = await savePlanTemplate({
        ...params,
      })
      if (res.bizCode === 1) {
        ElMessage.success('保存成功')
        getList()
        done()
      }
    },
  })
}

// 删除营销计划
const delPlan = (row) => {
  ElMessageBox.confirm('确认删除当前营销计划？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await deletePlan({
        planID: row.planID,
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

// 立即推送
const executePlan = (row) => {
  ElMessageBox.confirm('确认当前营销计划立即推送？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await executeMPlan({
        planID: row.planID,
        projectID: row.projectID,
      })
      if (res.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      }
    })
    .catch((res) => {})
}

// 立即结束
const endPlan = (row) => {
  ElMessageBox.confirm('确认当前营销计划立即结束？', '提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
  })
    .then(async () => {
      const res: any = await endMPlan({
        planID: row.planID,
        projectID: row.projectID,
        status: -1,
      })
      if (res.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      }
    })
    .catch((res) => {})
}

// 获取营销计划分类列表
const getList = async () => {
  if (isLoading.value) return
  isLoading.value = true
  try {
    const res: any = await getPlanGroupList({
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

const getPlanTime = (type, startTime, endTime) => {
  // 注意:事件触发和周期执行不显示时分秒
  if (type === 1) {
    if (startTime) {
      return $dayjs(startTime).format('YYYY-MM-DD HH:mm:ss')
    } else {
      return ''
    }
  } else if (type === 2) {
    if (startTime && endTime) {
      return $dayjs(startTime).format('YYYY-MM-DD') + ' 至 ' + $dayjs(endTime).format('YYYY-MM-DD')
    } else if (startTime) {
      return '从 ' + $dayjs(startTime).format('YYYY-MM-DD') + ' 开始'
    } else {
      return ''
    }
  } else if (type === 3) {
    if (startTime && endTime) {
      return $dayjs(startTime).format('YYYY-MM-DD') + ' 至 ' + $dayjs(endTime).format('YYYY-MM-DD')
    } else if (startTime) {
      return '从 ' + $dayjs(startTime).format('YYYY-MM-DD') + ' 开始'
    } else {
      return ''
    }
  }
}

const handleOpenLogs = (row, type) => {
  if (type === 1) {
    const routeData = router.resolve({
      name: 'planLogs',
      query: {
        projectID: row.projectID,
        planID: row.planID,
        categoryID: row.categoryID,
        subCategoryID: row.subCategoryID,
        type: row.type,
        ...queryData,
      },
    })
    window.open(routeData.href, '_blank')
  } else if (type === 2) {
    const routeData = router.resolve({
      name: 'operationLogsIndex',
      query: {
        projectID: row.projectID,
        planID: row.planID,
        categoryID: row.categoryID,
        subCategoryID: row.subCategoryID,
        ...queryData,
      },
    })
    window.open(routeData.href, '_blank')
  }
}

const handleOpenSummary = (row) => {
  const routeData = router.resolve({
    name: 'statistics',
    query: {
      projectID: row.projectID,
      planID: row.planID,
      categoryID: row.categoryID,
      subCategoryID: row.subCategoryID,
      ...queryData,
    },
  })
  window.open(routeData.href, '_blank')
}

const getData = () => {
  getList()
}

const getBusinessTypeName = (value) => {
  return businessList.find((item) => item.value === value)?.label || ''
}

defineExpose({
  getData,
})
</script>

<style lang="scss" scoped>
.status--success {
  color: #40c13f;
}
.status--fail {
  color: #ff6054;
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ isAssistantFrame ? '当前用户工单记录' : $route.meta.title }}</h1>
      </div>
      <div class="mg-container-box">
        <Search v-model="formData" @search="getList" />
        <div class="actions">
          <el-button type="primary" @click="orderPopVisible = true">创建工单</el-button>
          <el-button v-if="!isAssistantFrame" @click="exportFile">导出工单记录</el-button>
        </div>

        <el-table ref="tableRef" :data="tableData" stripe border style="width: 100%;" @sort-change="handleSortChange">
          <el-table-column v-for="item in tableHeader" :key="item.prop" :label="item.label" :prop="item.prop"
            :width="item.width" :min-width="item.minWidth" :formatter="item.formatter" :sortable="item.sortable">
            <template #default="scope">
              <el-tooltip
                v-if="item.showOverflowTooltip && scope.row[item.prop] && scope.row[item.prop].toString().length > 15"
                effect="dark" :content="item.formatter ? item.formatter(scope.row) : scope.row[item.prop]"
                placement="top-start">
                <template #content>
                  <div class="tooltip-content">{{ item.formatter ? item.formatter(scope.row) : scope.row[item.prop] }}</div>
                </template>
                <div class="cell-content">{{ item.formatter ? item.formatter(scope.row) : scope.row[item.prop] }}</div>
              </el-tooltip>
              <div v-else class="cell-content">{{ item.formatter ? item.formatter(scope.row) : scope.row[item.prop] }}</div>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="150" fixed="right">
            <template #default="scope">
              <el-dropdown>
                <el-button type="primary" size="small">
                  操作<el-icon class="el-icon--right"><arrow-down /></el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item
                      @click="handleWorkOrder(scope.row, 'handle')"
                      v-if="scope.row.canHandle">处理工单</el-dropdown-item>
                    <el-dropdown-item
                      @click="handleWorkOrder(scope.row, 'view')">查看工单详情</el-dropdown-item>
                    <el-dropdown-item
                      @click="handleWorkOrder(scope.row, 'record')">工单处理记录</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </template>
          </el-table-column>
        </el-table>
        <div class="page-box">
          <el-pagination v-model:current-page="tablePage.pageIndex" v-model:page-size="tablePage.pageSize"
            :page-sizes="[10, 20, 50, 100]" :total="tablePage.total" @size-change="handleSizeChange"
            @current-change="handleCurrentChange" layout="total, sizes, prev, pager, next, jumper" background />
        </div>
      </div>
    </div>
  </div>
  <OrderPop v-model="orderPopVisible" @refresh-list="getList" />
</template>

<script setup lang="ts">
import { urgencyLevelArray } from './data'
import { ElTable, ElMessage, ElMessageBox } from 'element-plus'
import config from '@/utils/config'
import { getPageListApi, workOrderClaimApi, workOrderExportApi } from '@/api/assist'

// 工具函数：检查值是否为空
const isNullOrEmpty = (value: any): boolean => {
  return value === null || value === undefined || value === ''
}

interface ApiResponse {
  data: any[];
  totalCount: number;
  [key: string]: any;
}

interface FormData {
  type: any[];
  time: string;
  userId: string;
  uuid: string;
  pageType: string;
  [key: string]: any;
}

const emit = defineEmits(['update:utype', 'update:uvalue', 'update:pageType'])
const Search = defineAsyncComponent(() => import('./searchForm.vue'))
const OrderPop = defineAsyncComponent(() => import('./orderPop.vue'))
interface Props {
  utype: string;
  uvalue: string;
  pageType: string;
}

const formProp = withDefaults(defineProps<Props>(), {
  utype: '',
  uvalue: '',
  pageType: ''
})
let formData = ref<FormData>({
  type: [],
  time: '',
  userId: '',
  uuid: '',
  pageType: '',//chat用于区分是客服工单
})
const utypeProxy = computed({
  get: () => formProp.utype,
  set: (val) => emit('update:utype', val)
})
const uvalueProxy = computed({
  get: () => formProp.uvalue,
  set: (val) => emit('update:uvalue', val)
})
const pageTypeProxy = computed({
  get: () => formProp.pageType,
  set: (val) => emit('update:pageType', val)
})

// import { loadEnv } from 'vite'
import { ref, computed, watch, defineAsyncComponent, defineEmits, defineProps, withDefaults, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'

const router = useRouter()
const route = useRoute()
const tableRef = ref<InstanceType<typeof ElTable> | null>(null)
const tableHeight = ref(400)
const isAssistantFrame = computed(() => window.isAssistantFrame)


let tableHeader = ref<{
  label: string;
  prop: string;
  width?: string;
  minWidth?: string;
  showOverflowTooltip?: boolean;
  formatter?: (row: any) => string;
  sortable?: boolean | string;
}[]>(isAssistantFrame.value ? [
    { label: '工单编号', prop: 'workOrderNo', width: '220' },
    { label: '创建时间', prop: 'createTime', width: '180' },
    {
      label: '状态', prop: 'workOrderStatus', width: '100', formatter: (row: any) => {
        const statusMap = {
          0: '待处理',
          1: '处理中',
          2: '处理完成',
        };
        return statusMap[row.workOrderStatus as keyof typeof statusMap] || row.workOrderStatus;
      }
    },
    { label: '用户称呼', prop: 'userTitle', width: '120' },
    { label: '问题类型', prop: 'complaintType', width: '120' },
    { 
      label: '紧急程度', 
      prop: 'urgencyLevel', 
      width: '100',
      formatter: (row: any) => {
        const urgencyLevel = urgencyLevelArray.find(item => item.value === row.urgencyLevel)
        return urgencyLevel ? urgencyLevel.label : row.urgencyLevel
      }
    },
    { label: '用户问题描述', prop: 'description', minWidth: '200', showOverflowTooltip: true },
    { label: '备注', prop: 'remark', minWidth: '180', showOverflowTooltip: true },
    { label: '实际反馈处理时间', prop: 'actualFeedBackTime', width: '180' },
    { label: '处理结果描述', prop: 'handleResult', minWidth: '200', showOverflowTooltip: true },
  ] : [
  { label: '工单编号', prop: 'workOrderNo', width: '220' },
  { label: '创建时间', prop: 'createTime', width: '180' },
  { label: '距离工单创建时长', prop: 'creationDuration', width: '200', sortable: 'custom' },
  { 
    label: '紧急程度', 
    prop: 'urgencyLevel', 
    width: '100',
    formatter: (row: any) => {
      const urgencyLevel = urgencyLevelArray.find(item => item.value === row.urgencyLevel)
      return urgencyLevel ? urgencyLevel.label : row.urgencyLevel
    }
  },
  { label: '问题类型', prop: 'complaintType', width: '120' },
  { label: '用户问题描述', prop: 'description', minWidth: '200', showOverflowTooltip: true },
  { label: '备注', prop: 'remark', minWidth: '180', showOverflowTooltip: true },
  { label: '创建人', prop: 'creator', width: '150' },
  {
    label: '来源业务', prop: 'sourceBusiness', width: '200', formatter: (row: any) => {
      const sourceMap = {
        1: 'AI消费助手',
        2: '客服台',
        3: '电话',
        4: `其他 ${row.otherSourceDesc}` || '其他'
      };
      return sourceMap[row.sourceBusiness as keyof typeof sourceMap] || row.sourceBusiness;
    }
  },
  {
    label: '状态', prop: 'workOrderStatus', width: '100', formatter: (row: any) => {
      const statusMap = {
        '-1': '创建中',
        0: '待处理',
        1: '处理中',
        2: '处理完成',
      };
      return statusMap[row.workOrderStatus as keyof typeof statusMap] || row.workOrderStatus;
    }
  },
  { label: '用户称呼', prop: 'userTitle', width: '120' },
  {
    label: '用户接受反馈方式', prop: 'supportFeedbackChannels', width: '150', formatter: (row: any) => {
      const channelsMap = {
        0: '无需反馈',
        1: '电话',
        2: '邮件',
        3: '短信',
        4: '微信小程序消息',
        5: '微信公众号消息'
      };
      return channelsMap[row.supportFeedbackChannels as keyof typeof channelsMap] || row.supportFeedbackChannels;
    }
  },
  { label: '用户联系电话', prop: 'contactMobile', width: '150' },
  { label: '用户联系邮箱', prop: 'contactEmail', width: '180', showOverflowTooltip: true },
  { label: '游客ID', prop: 'uuid', width: '120' },
  { label: '用户ID', prop: 'userId', width: '120' },
  { label: '用户昵称', prop: 'userNickName', width: '120' },
  { label: '手机号', prop: 'userPhone', width: '120' },
  { label: '会员等级', prop: 'membershipCardLevel', width: '100' },
  { label: '会员卡号', prop: 'membershipCardNo', width: '180' },
  { label: '当前处理人', prop: 'currentProcessorAccount', width: '120' },
  {
    label: '实际反馈方式', prop: 'actualFeedbackChannel', width: '150', formatter: (row: any) => {
      const channelsMap = {
        0: '无需反馈',
        1: '电话',
        2: '邮件',
        3: '短信',
        4: '微信小程序消息',
        5: '微信公众号消息'
      };
      return channelsMap[row.actualFeedbackChannel as keyof typeof channelsMap] || row.actualFeedbackChannel;
    }
  },
  { label: '实际反馈处理时间', prop: 'actualFeedBackTime', width: '180' },
  { label: '反馈最终处理人', prop: 'actualFeedBackAccount', width: '150' },
  { label: '处理结果描述', prop: 'handleResult', minWidth: '200', showOverflowTooltip: true },
])
watch(() => uvalueProxy.value, (newvalue) => {
  formData.value.userId = utypeProxy.value === '1' ? uvalueProxy.value : '',
    formData.value.uuid = utypeProxy.value === '0' ? uvalueProxy.value : ''
  formData.value.pageType = pageTypeProxy.value
  if (!isNullOrEmpty(uvalueProxy.value)) {
    getList()
  }
  if (pageTypeProxy.value === 'chat') {
    tableHeader.value = [
      { label: '工单编号', prop: 'workOrderNo', width: '220' },
      { label: '创建时间', prop: 'createTime', width: '180' },
      {
        label: '状态', prop: 'workOrderStatus', width: '100', formatter: (row: any) => {
          const statusMap = {
            '-1': '创建中',
            0: '待处理',
            1: '处理中',
            2: '处理完成',
          };
          return statusMap[row.workOrderStatus as keyof typeof statusMap] || row.workOrderStatus;
        }
      },
      { label: '用户称呼', prop: 'userTitle', width: '120' },
      { label: '问题类型', prop: 'complaintType', width: '120' },

      { 
        label: '紧急程度', 
        prop: 'urgencyLevel', 
        width: '100',
        formatter: (row: any) => {
          const urgencyLevel = urgencyLevelArray.find(item => item.value === row.urgencyLevel)
          return urgencyLevel ? urgencyLevel.label : row.urgencyLevel
        }
      },
      { label: '用户问题描述', prop: 'description', minWidth: '200', showOverflowTooltip: true },
      { label: '备注', prop: 'remark', minWidth: '180', showOverflowTooltip: true },
      { label: '当前处理人', prop: 'currentProcessorAccount', width: '120' },
      {
        label: '实际反馈方式', prop: 'actualFeedbackChannel', width: '150', formatter: (row: any) => {
          const channelsMap = {
            0: '无需反馈',
            1: '电话',
            2: '邮件',
            3: '短信',
            4: '微信小程序消息',
            5: '微信公众号消息'
          };
          return channelsMap[row.actualFeedbackChannel as keyof typeof channelsMap] || row.actualFeedbackChannel;
        }
      },
      { label: '实际反馈处理时间', prop: 'actualFeedBackTime', width: '180' },
      { label: '反馈最终处理人', prop: 'actualFeedBackAccount', width: '150' },
      { label: '处理结果描述', prop: 'handleResult', minWidth: '200', showOverflowTooltip: true },
    ]
  }
}, {
  immediate: true
})
let tableData = ref<any[]>([])
let tablePage = ref({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})
let handleSizeChange = (size: number) => {
  tablePage.value.pageSize = size
  getList()
}
let handleCurrentChange = (page: number) => {
  tablePage.value.pageIndex = page
  getList()
}
let sortParams = ref({
  prop: '',
  order: ''
})

const handleSortChange = (column: { prop: string, order: string }) => {
  sortParams.value.prop = column.prop
  sortParams.value.order = column.order === 'descending' ? 'desc' : 'asc'
  getList()
}

let getList = async () => {
  console.log(formData.value)
  let data: {
    [key: string]: any;
    pageIndex: number;
    pageSize: number;
    sortField?: string;
    sortDirection?: string;
  } = {
    ...formData.value,
    pageIndex: tablePage.value.pageIndex,
    pageSize: tablePage.value.pageSize,
    mallId: route.query.mallID,
  }
  if (sortParams.value.prop && sortParams.value.order) {
    data.sortField = sortParams.value.prop
    data.sortDirection = sortParams.value.order
  }
  try {
    const resData = await getPageListApi(data) as ApiResponse
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data?.data : {}
      tableData.value = result
      tablePage.value.total = resData.data?.totalCount
      console.log('API Response:', resData)
    }
  } catch (error) {
    console.error('API Error:', error)
    ElMessage.error('获取列表失败')
  }
}

// 处理工单按钮点击事件
const handleWorkOrder = (row: any, action: string) => {
  let query: { [key: string]: any } = {
    id: row.workOrderId, // 传递工单ID作为参数
  }
  query.status = row.workOrderStatus
  query.mallID = route.query.mallID
  
  switch (action) {
    case 'handle':
      query.view = false
      query.editable = true
      break
    case 'view':
      query.view = true
      query.editable = false
      break
    case 'record':
      query.view = true
      query.editable = false
      query.showRecord = true
      break
  }
  if (action === 'handle') {
    claimworker(row.workOrderId)
  }

  router.push({
    path: '/a/console/assistant/workdetail',
    query
  })
}

//认领工单
const claimworker = async (workOrderId: number) => {
  try {
    const resData = await workOrderClaimApi({ workOrderId })
  } catch (error) {
    console.error('API Error:', error)
  }
}

// 导出
const exportFile = async () => {
  const exportParams = {
    usePage: false,
    pageSize: 1,
    pageIndex: 1,
    projectType: 2,
    ...formData.value // 添加搜索对象 form 的值
  }
  try {
    await workOrderExportApi(exportParams)
    ElMessageBox.confirm('导出成功！点击【确定】去下载中心查看', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).then(() => {
      window.open(`${config.baseUrl}/Export/ExportExcelList?mallID=${route.query.mallID}&groupID=6`)
    })
  } catch (error) {
    console.error('Export Error:', error)
    ElMessage.error('导出失败，请稍后重试')
  }
}

window.addEventListener('message', (e) => {
  if (e.origin === 'https://f.mp-t.mallcoo.cn:8083') {
    const { type, userId } = e.data
    if ( type === 'changeUser' ) {
      formData.value.userId = userId
      getList()
    }
  }
})

onMounted(() => {
  getList()
})

let orderPopVisible = ref(false)

// 监听分页数据变化
watch(() => tablePage.value, (newVal) => {
}, { deep: true })

</script>
<style lang="scss" scoped>
.actions {
  margin-bottom: 20px;
}

.cell-content {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.tooltip-content {
  max-width: 300px;
  white-space: normal;
  word-break: break-word;
  line-height: 1.5;
  padding: 10px;
}

.page-box {
  margin-top: 20px;
}
.mg-container-box {
  margin: 20px 0 0 20px;
}
</style>

<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">兑换码列表</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="标题：" prop="Title">
                <el-input v-model="searchForm.Title" style="width: 240px" placeholder="标题" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="发放方：" prop="Provider">
                <el-input v-model="searchForm.Provider" style="width: 240px" placeholder="发放方" />
              </el-form-item>
            </el-col>
           <el-col :span="8">
                <el-form-item label="状态：" prop="ExportCodeStatus">
                  <el-select v-model="searchForm.ExportCodeStatus" placeholder="全部" size="large" style="width: 240px">
                    <el-option label="全部" value="" />
                    <el-option label="待导出" value="1" />
                    <el-option label="已导出" value="2" />
                  </el-select>
                </el-form-item>
              </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="updateData(undefined)"
          ><el-icon><Plus /></el-icon>&nbsp;&nbsp;新增</el-button
        >
        <el-button plain type="primary" @click="gotoConfig"
          ><el-icon><MagicStick /></el-icon>&nbsp;&nbsp;设置</el-button
        >
        <el-button plain type="primary" @click="refresh"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe @sort-change="handleSortChange" v-loading="tableData.loading">
          <el-table-column label="编号" width="180" prop="ID"></el-table-column>
          <el-table-column label="标题" width="220" prop="Title"></el-table-column>
          <el-table-column label="发放方名称"  prop="Provider"></el-table-column>
          <el-table-column label="兑换码数量" width="180" prop="Count"></el-table-column>
          <el-table-column label="兑换内容" width="270" prop="RedeemTypeName"></el-table-column>
          <el-table-column label="状态"  prop="ExportCodeStatusName"></el-table-column>
          <el-table-column label="最后修改" width="270" prop="UpdateTime"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="180">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="exportData(scope.row)" v-if="checkPermission('RedeemCodeExport')">
                <el-icon><Download /></el-icon>&nbsp;&nbsp;导出兑换码
              </el-button>
              <template v-if="scope.row.ExportCodeStatus==2">
              <el-button link type="primary" size="small" @click="viewData(scope.row.ID)" v-if="checkPermission('RedeemCodeView')">
                <el-icon><View /></el-icon>&nbsp;&nbsp;查看
              </el-button>
              <el-button link type="primary" size="small" @click="showRecord(scope.row)" v-if="checkPermission('RedeemRecordList')">
                <el-icon><View /></el-icon>&nbsp;&nbsp;兑换记录
              </el-button>
              </template>
              <template v-else>
                <el-button link type="primary" size="small" @click="updateData(scope.row.ID)" v-if="checkPermission('RedeemCodeEdit')">
                <el-icon> <Edit /></el-icon>&nbsp;&nbsp;编辑
              </el-button>
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--修改权重-->
      <el-dialog v-model="IsShowLog" title="日志详情" width="60%">
        <el-table :data="logData" stripe>
          <el-table-column prop="OperationDesc" label="说明" />
          <el-table-column prop="OperatorId" label="操作人ID" width="180" />
          <el-table-column prop="Operator" label="操作人姓名" width="180" />
          <el-table-column prop="CreateTime" label="时间" width="180" />
        </el-table>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowLog = !IsShowLog">取消</el-button>
          </span>
        </template>
      </el-dialog>
      <!--修改权重-->
      <el-dialog v-model="IsShowOrder" title="券信息" width="60%">
        <el-tabs v-model="orderItemActive" class="demo-tabs">
          <el-tab-pane :label="`订单项:${item.OrderItemNo || item.ID}`" :name="index" v-for="(item, index) in orderItemData" :key="item.ID" :value="item.ID">
            <el-table :data="item.CouponList" stripe>
              <el-table-column prop="TypeStr" label="券类型" />
              <el-table-column prop="Name" label="券名称" width="180" />
              <el-table-column prop="UseStateStr" label="操作人姓名" width="180" />
              <el-table-column label="发券状态" width="180">
                <template v-slot="scope"> 发券成功 </template>
              </el-table-column>
            </el-table>
          </el-tab-pane>
        </el-tabs>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowOrder = !IsShowOrder">取消</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useStore } from 'vuex'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getRedeemCodePageList} from '@/api/redeem'
import customDateTime from '@/components/customDateTime/index.vue'
import config from '@/utils/config'
interface Category {
  ID: string | number
  Name: string
}
const components = {
  customDateTime,
}
const use_Router = useRouter()
const store = useStore()
const route = useRoute()
const changeRankFormDataRef = ref<FormInstance>()
let mallId: any =  route.query.mallId
const optionsReception = ref([])
let categorys: any = ref<Category[]>([])
let IsShowLog = ref(false)
let IsShowOrder = ref(false)
let orderItemActive: any = ref<Number>(undefined)
const searchForm = reactive({
    Title: '', // 或者null
    Provider: '', // 或者null
    ExportCodeStatus: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})

let logData = ref([])

let orderItemData: any = reactive([])
//获取列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getRedeemCodePageList({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    Object.assign(tableData, {
      data: result,
      totalCount: res.c ? res.c : 0,
      loading: false,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
}

//点击查询
const submitForm = () => {
  getData()
}

//刷新
const refresh = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
  getData()
}
//排序
const handleSortChange = (data: any) => {
  var prop = data.prop
  var order = data.order
  if (order == 'descending') {
    order = 'desc'
  } else if (order == 'ascending') {
    order = 'asc'
  }
  tableData.pageIndex = 1
  tableData.pageSize = 10
  getData()
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}
//获取状态的样式
const getStatusExtCss = (statusExt: number) => {
  if (statusExt == 0) {
    return 'label-warning'
  } else if (statusExt > 0) {
    return 'label-success'
  } else {
    return 'label-danger'
  }
}

const showRecord = async (row: any) => {
  use_Router.push({
    path: '/a/console/gift/RedeemRecord/List',
    query: {
      mallId: mallId,
      id: row.ID,
    },
  })
}

const updateData= async (id: any) => {
    use_Router.push({
    path: '/a/console/gift/RedeemCode/Edit',
    query: {
      mallId: mallId,
      id: id,
    },
  })
}

const viewData= async (id: any) => {
    use_Router.push({
    path: '/a/console/gift/RedeemCode/View',
    query: {
      mallId: mallId,
      id: id,
    },
  })
}

const gotoConfig=()=>{
  use_Router.push({
    path: '/a/console/gift/RedeemCode/Config',
    query: {
      mallId: mallId
    },
  })
}

const showOrderItem = async (row: any) => {
  const res: any = await getOrderItem({
    MallID: mallId,
    RefundId: row.ID,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    orderItemData = result
    orderItemActive.value = 0
  } else {
    orderItemData = []
  }
  IsShowOrder.value = true
}

const isRowSelectable = (row: any, index: number) => {
  // 根据行数据的状态判断是否可被选中
  // 例如，如果某个字段为 'disabled'，则不可选
  return row.Status == 10
}

const doUpdateStatus = (row: any, status: number) => {
  var message = ''
  switch (status) {
    case -1:
      message = '确认要删除此礼品吗？'
      break
    case 0:
      message = '确认要冻结此礼品吗？'
      break
    case 1:
      message = '确认要启用该礼品吗？'
      break
    default:
      break
  }
  if (!message) {
    ElMessage.error('参数异常')
    return
  }
  ElMessageBox.confirm(message, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      let res: any = await updateStatus({ ...row, Status: status })
      if (res.m == 1) {
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    })
    .catch(() => {})
}
//导出
const exportData = (row:any) => {
  let  obj:any = {
    MallID: mallId,
    ID:row.ID
  }
  const searchParams = new URLSearchParams()
  for (const key in obj) {
    if (obj.hasOwnProperty(key)) {
      searchParams.append(key, obj[key])
    }
  }
  window.open(`${config.local}/api/gift/RedeemCode/ExportRedeemCode?${searchParams.toString()}`, '_blank')
}
onMounted(async () => {
  Object.assign(searchForm, {
    OrderNo: route.query.orderNo || '',
  })
  getData()
})
</script>
<style lang="scss" scoped>
.label-info {
  background-color: #5bc0de;
}
.label-warning {
  background-color: #f0ad4e;
}
.label-danger {
  background-color: #dfba49;
}
.label-success {
  background-color: #5cb85c;
}
</style>

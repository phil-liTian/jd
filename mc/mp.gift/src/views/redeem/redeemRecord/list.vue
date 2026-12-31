<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">兑换码列表</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="用户昵称：" prop="NickName">
                <el-input v-model="searchForm.NickName" style="width: 240px" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户手机号：" prop="Mobile">
                <el-input v-model="searchForm.Mobile" style="width: 240px" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="兑换时间：" prop="StartTime">
                <custom-date-time ref="exchangeTime" v-model="searchForm" beginKey="StartTime" endKey="EndTime" :useTime="false"></custom-date-time>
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
        <el-button plain type="primary" @click="refreshData"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
        <el-button plain type="primary" @click="exportData"
          ><el-icon><Download /></el-icon>&nbsp;&nbsp;导出</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe v-loading="tableData.loading">
          <el-table-column label="标题" width="180" prop="Title"></el-table-column>
          <el-table-column label="兑换内容" prop="VoucherName"></el-table-column>
          <el-table-column label="兑换码" width="220" prop="EncryptionCode"></el-table-column>
          <el-table-column label="兑换时间" width="180" prop="CreateTime"></el-table-column>
          <el-table-column label="用户昵称" width="270" prop="NickName">
            <template v-slot="scope">
              {{ scope.row.NickName ?? '--' }}
            </template>
          </el-table-column>
          <el-table-column label="用户手机号" prop="ExportCodeStatusName">
            <template v-slot="scope">
              {{ scope.row.Mobile ?? '--' }}
            </template>
          </el-table-column>
          <el-table-column label="会员卡号" width="270" prop="UpdateTime">
            <template v-slot="scope">
              {{ scope.row.CardNo ?? '--' }}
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
import config from '@/utils/config'
import store from '@/store'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getRedeemRecordPageList, redeemRecordExport } from '@/api/redeem'
import customDateTime from '@/components/customDateTime/index.vue'
interface Category {
  ID: string | number
  Name: string
}
const components = {
  customDateTime,
}
const use_Router = useRouter()
const route = useRoute()
const changeRankFormDataRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
const optionsReception = ref([])
let categorys: any = ref<Category[]>([])
let IsShowLog = ref(false)
let IsShowOrder = ref(false)
let orderItemActive: any = ref<Number>(undefined)
const searchForm = reactive({
  Mobile: '', // 或者null
  NickName: '', // 或者null
  StartTime: '',
  EndTime: '',
  ID: route.query.id,
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})

let logData = reactive([])

let orderItemData: any = reactive([])
//获取列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getRedeemRecordPageList({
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
const exportData = async () => {
  const res: any = await redeemRecordExport({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m) {
    goExportExcelList('已成功加入下载列表', '', 3000, () => {
      window.open(`${config.baseUrl}/Export/ExportExcelList?mallID=${mallId}&groupID=6`)
    })
  } else {
    ElMessage.error(res.e || '操作失败')
  }
}
// 显示 MessageBox 并设置自动关闭
const goExportExcelList = (message: any, title: any, duration: any, callback: Function) => {
  ElMessage({
    message: message,
    type: 'success',
  })

  // 设置定时器，在指定的 duration 时间后调用实例的 close 方法关闭对话框
  setTimeout(() => {
    callback()
  }, duration)
}
//点击查询
const submitForm = () => {
  getData()
}

//刷新
const refreshData = () => {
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
    path: '/a/gift/GiftCategory/Edit',
    query: {
      mallId: mallId,
      id: row.ID,
    },
  })
}
onMounted(async () => {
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

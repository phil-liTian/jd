<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客户联系人：" prop="followUserIds">
                <el-select
                  class="wd-320"
                  v-model="searchForm.followUserIds"
                  clearable
                  filterable
                  multiple
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户昵称：" prop="wxName">
                <el-input class="wd-320" v-model="searchForm.wxName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="流失类型：" prop="lossType">
                <el-select class="wd-320" v-model="searchForm.lossType" clearable placeholder="请选择客户流失类型">
                  <el-option v-for="(item, index) in optionsLossType" :value="item.id" :key="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <el-button style="margin-left: 10px" v-if="loading" type="primary" plain loading>导出中</el-button>
        <el-button style="margin-left: 10px" v-else type="primary" plain @click="handleExport">导出</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%">
          <el-table-column align="center" label="企微用户ID" width="300" prop="externalUserId"></el-table-column>
          <el-table-column align="center" label="用户昵称" width="180" prop="wxName"></el-table-column>
          <el-table-column align="center" label="客户联系人" width="180" prop="followUserName"></el-table-column>
          <el-table-column align="center" label="用户标签" width="180">
            <template v-slot="scope">
              <span v-if="scope.row.customerTagList">{{ userTagsData(scope.row.customerTagList) }}</span>
            </template>
          </el-table-column>
          <el-table-column align="center" label="添加来源" width="180" prop="addWayDesc"></el-table-column>
          <el-table-column align="center" label="添加时间" width="180" prop="joinTime"></el-table-column>
          <el-table-column align="center" label="删除时间" width="180">
            <template v-slot="scope">
              <span>{{ [scope.row.deleteFollowUserTime, scope.row.deleteCustomerTime].filter((item) => !!item).join('；') }}</span>
            </template>
          </el-table-column>
          <el-table-column align="center" label="流失类型" width="180" prop="lossType">
            <template v-slot="scope">
              <span>{{ optionsLossType.find((itemt: any) => itemt.id === scope.row.lossType).name }}</span>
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
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import { downLoadFile } from '@/utils'
import { getConcatDownListApi, getCustomerChurnListApi, getCustomerChurnListExportApi } from '@/api/wecom/community'

const route = useRoute()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const loading = ref(false)
let optionsUser: any = reactive([])
const optionsLossType: any = ref([
  {
    id: 0,
    name: '未流失',
  },
  {
    id: 1,
    name: '客户删联系人',
  },
  {
    id: 2,
    name: '联系人删客户',
  },
  {
    id: 3,
    name: '互删',
  },
])
let searchForm: any = reactive({
  wxName: '',
  followUserIds: [],
  lossType: '',
})
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const getData = async () => {
  const res: any = await getCustomerChurnListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    Object.assign(tableData, {
      data: res.data?.data || [],
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}
const userTagsData = (followUsers: any) => {
  return followUsers
    .map((item: any) => item.childTagList)
    .map((item: any) => item[0].name)
    .join('；')
}
const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

const handleExport = async () => {
  loading.value = true
  const res: any = await getCustomerChurnListExportApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })

  if (res) {
    downLoadFile({
      blobData: res,
      fileName: `${mallID.value}流失客户数据`,
    })
    loading.value = false
  } else {
    loading.value = false
  }
}

onMounted(() => {
  getData()
  getConcatDownListData()
})
</script>

<style lang="scss" scoped>
:deep(.el-table-column-custom) {
  background: #d7d7d7 !important;
}

:deep(.custom-el-date-picker) {
  &.el-date-editor .el-range__icon {
    display: none;
  }
}
</style>

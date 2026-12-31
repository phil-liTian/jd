<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="集团：" prop="groupId">
                <el-select v-model="searchForm.groupId" class="wd-320" style="max-width: 100%" clearable filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsGroup" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目：" prop="mallId">
                <el-select v-model="searchForm.mallId" class="wd-320" style="max-width: 100%" clearable filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="操作类型：" prop="operateType">
                <el-select v-model="searchForm.operateType" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in typeList" :key="item.ID" :value="item.ID" :label="item.Name"></el-option>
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
      <div class="mg-operation-box" v-if="checkPermission(qyPermisstion.AccountConfigOperateExport)">
        <el-button v-if="loading" type="primary" loading>导出中</el-button>
        <el-button v-else type="primary" @click="handleExport">导出</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe>
          <el-table-column label="ID" width="180" prop="id"></el-table-column>
          <el-table-column label="集团名称" min-width="180" prop="groupName"></el-table-column>
          <el-table-column label="项目名称" min-width="180" prop="mallName"></el-table-column>
          <el-table-column label="操作类型" width="180">
            <template v-slot="scope">
              <span v-if="scope.row.operateType == 1">充值</span>
              <span v-if="scope.row.operateType == 2">退回</span>
              <span v-if="scope.row.operateType == 3">激活扣减</span>
              <span v-if="scope.row.operateType == 4">过期</span>
            </template>
          </el-table-column>
          <el-table-column label="品牌编号" width="180" prop="brandID"></el-table-column>
          <el-table-column label="品牌名称" width="180" prop="brandName"></el-table-column>
          <el-table-column label="基础账号变动数" width="180" prop="baseAccountChange"></el-table-column>
          <el-table-column label="互通账号变动数" width="180" prop="externalAccountChange"></el-table-column>
          <el-table-column label="充值时间" min-width="180" prop="updateTime"></el-table-column>
          <el-table-column label="充值人员" width="180" prop="updator"></el-table-column>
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
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import { getConfigOperateList, downloadOperateListApi, getGroupBriListApi } from '@/api/wecom/account'
import { getMallListApi } from '@/api/wecom/base'
import { downLoadFile } from '@/utils'

const searchFormRef = ref<FormInstance>()

const optionsGroup: any = reactive([])
const optionsMall: any = reactive([])
const loading = ref(false)

const typeList = ref([
  {
    ID: 1,
    Name: '充值',
  },
  {
    ID: 2,
    Name: '退回',
  },
  {
    ID: 3,
    Name: '激活扣减',
  },
  {
    ID: 4,
    Name: '过期',
  },
])

let searchForm = reactive({
  groupId: '',
  mallId: '',
  operateType: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  // 请求
  const res: any = await getConfigOperateList({
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })

  if (res.bizCode === 1) {
    if (res.data) {
      Object.assign(tableData, {
        data: res.data.data || [],
        totalCount: res.data.totalCount,
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        title: `[${item.id}]${item.name}`,
      }
    })
    Object.assign(optionsMall, data)
  }
}

// 获取集团数据
const getGroupData = async () => {
  const res: any = await getGroupBriListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsGroup, data)
  }
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const handleExport = async () => {
  loading.value = true

  const param = new FormData()
  param.append('mallId', searchForm.mallId)
  param.append('operateType', searchForm.operateType)

  const res: any = await downloadOperateListApi(param)
  if (res) {
    let mallName = ''
    if (searchForm.mallId) {
      mallName = optionsMall.find((item: any) => item.id === searchForm.mallId).name
    }
    downLoadFile({
      blobData: res,
      fileName: `${mallName ? mallName + '-' : ''}充值记录`,
    })
    loading.value = false
  } else {
    loading.value = false
  }
}

onMounted(() => {
  getGroupData()
  getMallData()
  getData()
})
</script>

<style lang="scss" scoped></style>

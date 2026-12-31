<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="欢迎语标题：" prop="name">
              <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="欢迎语分类：" prop="welcomeClassifyId">
              <el-select v-model="searchForm.welcomeClassifyId" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                <el-option v-for="(item, index) in optionsWelcomeClassify" :key="item.id" :value="item.id" :label="item.name"></el-option>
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
      <el-button plain type="primary" @click="gotoEdit('')">新增欢迎语</el-button>
      <el-button plain type="primary" @click="gotoTypeList">欢迎语分类配置</el-button>
    </div>

    <div class="mg-result-box">
      <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1500px; max-width: 100%">
        <el-table-column label="编号" width="100" prop="id"></el-table-column>
        <el-table-column label="欢迎语名称" width="200">
          <template v-slot="scope">
            {{ sliceName(scope.row.name, 20) }}
          </template>
        </el-table-column>
        <el-table-column label="欢迎语内容" min-width="180" prop="text">
          <template v-slot="scope">
            {{ sliceName(scope.row.text, 20) }}
          </template>
        </el-table-column>
        <el-table-column label="欢迎语分类" width="180" prop="welcomeClassifyName"> </el-table-column>
        <el-table-column label="关联二维码" min-width="180">
          <template v-slot="scope">
            <template v-if="scope.row.contactQrCodes">
              <template v-for="(item, index) in scope.row.contactQrCodes">
                <el-link type="primary" @click="gotoCodeList(item.id)">{{ item.name }}</el-link>
                {{ index != scope.row.contactQrCodes?.length - 1 ? '；' : '' }}
              </template>
            </template>
          </template>
        </el-table-column>
        <el-table-column label="创建人" width="180" prop="creator"> </el-table-column>
        <el-table-column label="创建时间" width="180" prop="createTime"> </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="100">
          <template v-slot="scope">
            <el-button link type="primary" size="small" @click="gotoEdit(scope.row.id)">编辑</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import Pagination from '@/components/Pagination/index.vue'
import { getWelcomeConfigListApi, getDownLoadWelcomeClassifyListApi } from '@/api/wecom/welcome'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)

let searchForm: any = reactive({
  mallId: mallID.value,
  name: '',
  type: 1,
  welcomeClassifyId: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

let optionsWelcomeClassify: any = reactive([])

const searchFormRef = ref<FormInstance>()

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const gotoTypeList = () => {
  use_Router.push({
    path: '/a/wecom/community/welcome/customerContact/classify',
    query: cbId.value
      ? {
          cbId: mallID.value,
        }
      : {
          mallID: mallID.value,
        },
  })
}

const gotoEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/community/welcome/customerContact/detail',
    query: cbId.value
      ? {
          cbId: mallID.value,
          ...obj,
        }
      : {
          mallID: mallID.value,
          ...obj,
        },
  })
}

const gotoCodeList = (id: any) => {
  use_Router.push({
    path: '/a/wecom/community/code/list',
    query: cbId.value
      ? {
          cbId: mallID.value,
          type: 1,
          id,
        }
      : {
          mallID: mallID.value,
          type: 1,
          id,
        },
  })
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const sliceName = (name: string, length: number) => {
  if (name?.length > length) {
    return name.slice(0, length) + '...'
  } else {
    return name
  }
}

const getData = async () => {
  const res: any = await getWelcomeConfigListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    const result = res.data?.data || []
    Object.assign(tableData, {
      data: result,
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
}

const getWelcomeClassifyData = async () => {
  const res: any = await getDownLoadWelcomeClassifyListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsWelcomeClassify, data)
  }
}

onMounted(() => {
  getData()
  getWelcomeClassifyData()
})
</script>

<style lang="scss" scoped></style>

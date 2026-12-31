<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="任务名称：" prop="name">
                <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="任务状态：" prop="status">
                <el-select v-model="searchForm.status" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in statusOptions" :key="item.id" :value="item.id" :label="item.name"></el-option>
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
        <el-button plain type="primary" @click="addNewTest('')">新增任务</el-button>
        <async-button type="3"></async-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1300px; max-width: 100%">
          <el-table-column label="任务id" prop="id"></el-table-column>
          <el-table-column label="任务名称" prop="name"></el-table-column>
          <el-table-column label="任务状态">
            <template v-slot="scope">
              {{ getStatusName(scope.row.status) }}
            </template>
          </el-table-column>
          <el-table-column label="创建时间" prop="createTime"> </el-table-column>
          <el-table-column label="创建人" prop="creator"> </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="100">
            <template v-slot="scope">
              <el-button v-if="scope.row.status === 1" link type="primary" size="small" @click="closeTest(scope.row.id)">结束</el-button>
              <el-button link type="primary" size="small" @click="addNewTest(scope.row.id)">查看</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
    </div>

    <el-dialog title="结束任务提示" v-model="showModel" width="500px">
      <div>确认结束任务</div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showModel = false">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="confirmCloseTest">确 认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getMarkTagJobListApi, updateMarkTagJobStatusApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const showModel = ref(false)
const isSubmit = ref(false)
const testId = ref('')

const statusOptions: any = ref([
  {
    id: 1,
    name: '执行中',
  },
  {
    id: 2,
    name: '执行完成',
  },
  {
    id: 3,
    name: '执行失败',
  },
])

let searchForm = reactive({
  name: '',
  status: '',
  type: 2,
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: true,
})

const getData = async () => {
  tableData.listLoading = true
  const res: any = await getMarkTagJobListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      let list = res.data.data || []
      Object.assign(tableData, {
        data: list || [],
        totalCount: res.data.totalCount,
      })
    }
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
    })
  }
  tableData.listLoading = false
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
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

const addNewTest = (id?: any) => {
  let obj = {}
  if (id) {
    obj = { id }
  }
  use_Router.push({
    path: '/a/wecom/community/tag/autoTag/detail',
    query: {
      mallID: mallID.value,
      ...obj,
    },
  })
}

const getStatusName = (value: number) => {
  return statusOptions.value.find((item: any) => item.id === value)?.name
}

const closeTest = (id: any) => {
  showModel.value = true
  testId.value = id
}

const confirmCloseTest = async () => {
  const res: any = await updateMarkTagJobStatusApi({
    id: testId.value,
    status: 2, // 执行完成
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    showModel.value = false
    submitForm()
  }
}

onMounted(() => {
  getData()
})
</script>

<style></style>

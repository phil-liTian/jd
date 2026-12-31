<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="key">
                <el-input v-model="searchData.key" style="width: 80%" placeholder="请输入业务标识" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc(searchDataRef)">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-form-item>
            <el-button size="small" round @click="addClick" v-if="checkPermission('businessConfigEdit')">新增</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="id" label="ID" width="130" />
          <el-table-column prop="key" label="业务标识" width="260" />
          <el-table-column prop="valueview" label="配置值" width="180">
            <template v-slot="scope">
              <el-button type="text" class="status-blue" size="small" @click="toDetail(scope)">查看</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="desc" label="描述" width="310" />
          <el-table-column prop="updateId" label="更新时间/操作人" width="300">
            <template v-slot="scope"> {{ scope.row.updateTime }} / {{ scope.row.updator }} </template>
          </el-table-column>
          <el-table-column label="操作" width="150" fixed="right">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="editClick(scope.row)">编辑</el-button>
              <el-button type="text" v-show="!scope.row.publish" size="small" @click="publishClick(scope.row)">发布</el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-if="table.emptyShow" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>

    <!-- 查看明细 -->
    <el-dialog title="查看明细" v-model="dialogExamineVisible" width="900px" class="abow_dialog">
        <div>
          <json-viewer :value="examineForm.Request" :expand-depth="4" copyable></json-viewer>
        </div>
      <!-- <el-form :model="examineForm" label-width="100px" ref="examineForm" key="examineForm">
        <el-form-item label="配置值">
          <json-viewer :value="examineForm.Request" :expand-depth="4" copyable></json-viewer>
        </el-form-item>
      </el-form> -->
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getListPage, publish } from '@/api/intercept/index'
import { onMounted, ref, reactive } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import JsonViewer from 'vue-json-viewer'
import { pa } from 'element-plus/lib/locale'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const searchDataRef = ref<FormInstance>()

const router = useRoute()
const use_Router = useRouter()

const searchFuc = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      search()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const searchData = reactive({
  key: '',
})

let dialogExamineVisible = ref(false)
const examineForm = reactive({
  Request: null
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const resetSearchData = () => {
  Object.assign(searchData, {
    key: '',
  })
  // seniorClear()
  search()
}

const search = () => {
  table.pageIndex = 1
  table.listLoading = true
  getList()
}

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  table.listLoading = true
  getList()
}

//查询列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  var res: any = await getListPage(req)
  table.listLoading = false

  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

// 编辑
const editClick = (row) => {
  // 跳转到新页面
  const url = use_Router.resolve({
    path: '/a/pms2/intercept/businessConfigEdit',
    query: {
      id: row.id,
    },
  }).href
  window.open(url, '_blank')
}

//新增
const addClick = () => {
  // 跳转到新页面
  const url = use_Router.resolve({
    path: '/a/pms2/intercept/businessConfigEdit',
    query: {
      id: 0,
    },
  }).href
  window.open(url, '_blank')
}

// 发布
const publishClick = async (row) => {
  table.listLoading = true
  var req = {
    id: row.id,
  }

  var res: any = await publish(req)
  table.listLoading = false

  if (res.d.bizCode == 1) {
    ElMessage.success('发布成功')
    getList()
  } else {
    ElMessage.error(res.d.msg)
  }
}

//展示明细弹窗
const toDetail = (scope) => {
  // console.log("进入toDetail了，info.val的值是：");
  // console.log(info.val);
  // console.log("在赋值前，examineForm.Request的值是：");
  // console.log(examineForm.Request);
  // if(info.val){
  //   examineForm.Request = JSON.parse(JSON.stringify(info.val))
  // }
  // else{
  //   examineForm.Request = null;
  // }
  examineForm.Request = scope.row.val
  dialogExamineVisible.value = true
}

onMounted(() => {
  Object.assign(searchData, {
    key: router.query.key || '',
  })

  getList()
})
</script>

<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">礼品分类查询</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="分类名称，分类描述" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
            <!-- <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button> -->
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="updateData(undefined)" v-if="checkPermission('GiftCateogryEdit')"
          ><el-icon><Plus /></el-icon>&nbsp;&nbsp;新增</el-button
        >
        <el-button plain type="primary" @click="refresh"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe v-loading="tableData.loading">
          <el-table-column label="编号" prop="ID"></el-table-column>
          <el-table-column label="分类名称" prop="Name"></el-table-column>
          <el-table-column label="排序权重" prop="Sort">
            <template v-slot="scope">
              <el-link type="primary" @click="changeRank(scope.row)">
                <el-icon> <Edit /></el-icon>{{ scope.row.Sort }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column label="创建时间" prop="CreateTime"></el-table-column>
          <el-table-column label="状态" prop="StatusName" fixed="right">
            <template v-slot="scope">
              <el-tag :class="getStatusExtCss(scope.row.Status)" style="color: #fff; border-style: none">{{ scope.row.StatusName }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="180" v-if="checkPermission('GiftCateogryEdit')">
            <template v-slot="scope">
              <template v-if="scope.row.Status == 0">
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, 1)"
                  ><el-icon><Check /></el-icon>&nbsp;&nbsp;启动</el-button
                >
              </template>
              <template v-else>
                <el-button link type="primary" size="small" @click="updateData(scope.row.ID)"
                  ><el-icon><Edit /></el-icon>&nbsp;&nbsp;编辑</el-button
                >
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, 0)"
                  ><el-icon><Close /></el-icon>&nbsp;&nbsp;冻结</el-button
                >
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--修改权重-->
      <el-dialog v-model="IsShowChangeRank" title="修改权重（用于排序）" width="800px" @close="resetForm(changeRankFormDataRef)">
        <el-form ref="formDataRef" :model="changeRankFormData" label-width="100px">
          <el-form-item label="分类名称：" prop="Name">
            {{ changeRankFormData.Name }}
          </el-form-item>
          <el-form-item label="调整权重：" prop="Sort">
            <el-input-number v-model="changeRankFormData.Sort" :min="0" style="width: 300px" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowChangeRank = !IsShowChangeRank">取消</el-button>
            <el-button type="primary" @click="doChangeRank(changeRankFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getCategoryPageList, updateCategoryRank,updateCategoryStatus } from '@/api/category'
import customDateTime from '@/components/customDateTime/index.vue'
import store from '@/store'
const components = {
  customDateTime,
}
const use_Router = useRouter()
const changeRankFormDataRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
const optionsReception = ref([])
let IsShowChangeRank = ref(false)
const searchForm = reactive({
  StartTime: '', // 或者null
  EndTime: '', // 或者null
  SortBy: '',
  SortDirection: '',
  GiftType: '',
  PayType: '',
  Keyword: '',
  CateName: '',
  Status: '',
  IsMPGift: '',
})
let changeRankFormData = reactive({
  Name: '', // 或者null
  Sort: undefined,
})

const showModel = ref(false)
const rowId: any = ref('')

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})
//获取坐席列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getCategoryPageList({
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

//排序
const handleSortChange = (data: any) => {
  var prop = data.prop
  var order = data.order
  if (order == 'descending') {
    order = 'desc'
  } else if (order == 'ascending') {
    order = 'asc'
  }
  ;(searchForm.SortBy = prop), (searchForm.SortDirection = order), (tableData.pageIndex = 1)
  tableData.pageSize = 10
  getData()
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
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
//变更权重
const changeRank = (row: any) => {
  Object.assign(changeRankFormData, { ...row })
  IsShowChangeRank.value = true
}

const doChangeRank = async (row: any) => {
  //updateGiftRank, updateGiftStock, updateGiftBonus, updateGiftMoney
  let res: any = await updateCategoryRank({ ...changeRankFormData, Rank: changeRankFormData.Sort })
  if (res.m == 1) {
    getData()
    IsShowChangeRank.value = false
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

const doUpdateStatus = (row: any, status: number) => {
  var message = ''
  switch (status) {
    case -1:
      message = '确认要删除此分类吗？'
      break
    case 0:
      message = '确认要冻结此分类吗？'
      break
    case 1:
      message = '确认要启用该分类吗？'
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
      let res: any = await updateCategoryStatus({ ...row, Status: status })
      if (res.m == 1) {
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    })
    .catch(() => {})
}
//刷新
const refresh = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
}
const updateData = (id: any) => {
  use_Router.push({
    path: '/a/console/gift/GiftCategory/Edit',
    query: {
      mallId: mallId,
      categoryID: id,
    },
  })
}
onMounted(() => {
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

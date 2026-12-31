<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" style="border-bottom: 0">{{ $route.meta.title }}</div>
      <div class="mg-result-box">
        <el-button style="margin-bottom: 20px" plain type="primary" @click="addData">新增分类</el-button>
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
          <el-table-column label="编号" width="100" prop="id"></el-table-column>
          <el-table-column label="欢迎语分类" width="180" prop="name"></el-table-column>
          <el-table-column label="描述" min-width="250" prop="desc"></el-table-column>
          <el-table-column label="创建人" width="180" prop="creator"> </el-table-column>
          <el-table-column label="创建时间" width="180" prop="createTime"> </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="100">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="gotoEdit(scope.row)">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <el-dialog title="欢迎语分类配置" v-model="showModel" width="556px">
        <el-form ref="searchFormRef" :model="searchForm" :rules="searchFormRules" label-width="120px">
          <el-form-item label="欢迎语分类：" prop="name">
            <el-input type="name" v-model="searchForm.name" clearable placeholder="欢迎语分类，最多支持10个汉字录入" style="width: 100%" />
          </el-form-item>
          <el-form-item label="描述：" prop="desc">
            <el-input
              type="textarea"
              v-model="searchForm.desc"
              clearable
              placeholder="支持录入20个汉字欢迎语描述"
              maxlength="20"
              :rows="5"
              style="width: 100%"
            />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" @click="submitForm(searchFormRef)">确定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules, UploadProps, UploadUserFile } from 'element-plus'
import { ref, reactive, onMounted, getCurrentInstance } from 'vue'
import { getWelcomeClassifyListApi, saveWelcomeClassifyApi } from '@/api/wecom/welcome'

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showModel = ref(false)
let searchForm: any = reactive({
  id: 0,
  mallId: mallID.value,
  name: '',
  desc: '',
})

const searchFormRef = ref<FormInstance>()
const searchFormRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入欢迎语分类', trigger: 'blur' }],
  desc: [{ required: true, message: '请输入描述', trigger: 'blur' }],
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const addData = () => {
  Object.assign(searchForm, {
    id: 0,
    mallId: mallID.value,
    name: '',
    desc: '',
  })
  showModel.value = true
}

const getData = async () => {
  const res: any = await getWelcomeClassifyListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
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

const gotoEdit = (row: any) => {
  Object.assign(searchForm, {
    id: row.id,
    mallId: mallID.value,
    name: row.name,
    desc: row.desc,
  })
  showModel.value = true
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitFormData = async () => {
  const res: any = await saveWelcomeClassifyApi({ ...searchForm })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    showModel.value = false
    getData()
  }
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss" scoped></style>

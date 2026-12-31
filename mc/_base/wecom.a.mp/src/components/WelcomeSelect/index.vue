<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="欢迎语ID：" prop="id">
              <el-input class="wd-320" v-model="searchForm.id" clearable placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="欢迎语名称：" prop="name">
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

    <div class="mg-result-box">
      <el-radio-group v-model="welcomeId" style="width: 100%">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%" @row-click="rowClick">
          <el-table-column width="50">
            <template v-slot="scope">
              <el-radio :label="scope.row.id">{{ '' }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column label="欢迎语ID" width="100" prop="id"></el-table-column>
          <el-table-column label="欢迎语名称" min-width="180" prop="name"></el-table-column>
          <el-table-column label="附件类型" min-width="180" prop="msgTypeText"></el-table-column>
          <el-table-column label="欢迎语分类" width="180" prop="welcomeClassifyName"></el-table-column>
        </el-table>
      </el-radio-group>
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
import { getWelcomeConfigListApi, getDownLoadWelcomeClassifyListApi } from '@/api/wecom/welcome'

const route = useRoute()
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const welcomeId: any = ref('')

let searchForm: any = reactive({
  mallId: mallID.value,
  id: '',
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

let msgTypeList = [
  {
    id: 1,
    name: '图片',
  },
  {
    id: 2,
    name: '视频',
  },
  {
    id: 3,
    name: '文件',
  },
  {
    id: 4,
    name: '图文消息',
  },
  {
    id: 5,
    name: '小程序消息',
  },
]

let optionsWelcomeClassify: any = reactive([])

const searchFormRef = ref<FormInstance>()

const submitForm = () => {
  tableData.pageIndex = 1
  getList()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getList()
}

const getList = async () => {
  const res: any = await getWelcomeConfigListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.bizCode === 1) {
    const result = res.data?.data || []
    result.forEach((item: any) => {
      const msgTypeTextArr: any = []
      if (item.attachments) {
        let msgTypeGroup = item.attachments.map((item: any) => item.msgType)
        msgTypeGroup.forEach((item: any) => {
          let target = msgTypeList.find((item2: any) => item2.id === item)
          if (target) {
            msgTypeTextArr.push(target.name)
          }
        })
      }
      item.msgTypeText = msgTypeTextArr.join(';')
    })

    Object.assign(tableData, {
      data: result,
      totalCount: res.data?.totalCount || 0,
    })
  } else {
    Object.assign(tableData, {
      data: [],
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

const setData = (id: Number) => {
  if (id) {
    welcomeId.value = id
    searchForm.id = id
  } else {
    welcomeId.value = ''
    searchForm.id = ''
  }
  getList()
}

const getData = () => {
  return welcomeId.value
}

const rowClick = (row: any) => {
  welcomeId.value = row.id
}

onMounted(() => {
  getWelcomeClassifyData()
})

defineExpose({
  setData,
  getData,
})
</script>

<style lang="scss" scoped></style>

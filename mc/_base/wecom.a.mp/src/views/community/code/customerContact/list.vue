<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="二维码编号：" prop="id">
              <el-input class="wd-320" v-model="searchForm.id" clearable placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="二维码名称：" prop="name">
              <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="二维码类型：" prop="qrCodeType">
              <el-select v-model="searchForm.qrCodeType" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                <el-option v-for="(item, index) in optionsQrCodeType" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="客户联系人：" prop="corpUserName">
              <el-input class="wd-320" v-model="searchForm.corpUserName" clearable placeholder="请输入" />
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
      <el-button v-if="checkPermission(qyPermisstion.AddQrCodeConfig)" plain type="primary" @click="gotoRuleEdit('')">新增联系人二维码</el-button>
    </div>

    <div class="mg-result-box">
      <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
        <el-table-column label="客户联系人二维码编号" width="180" prop="id"></el-table-column>
        <el-table-column label="二维码名称" width="180" prop="name"></el-table-column>
        <el-table-column label="二维码类型" width="180">
          <template v-slot="scope">
            <span>{{ getQrCodeTypeName(scope.row.qrCodeType) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="联系人" width="180" prop="corpUserName"> </el-table-column>
        <el-table-column label="联系人标签" width="180" prop="contactTagName"> </el-table-column>
        <el-table-column label="添加客户标签" width="180" prop="customTagName"> </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="250">
          <template v-slot="scope">
            <template v-if="checkPermission(qyPermisstion.ContactQrCodeDownload) && !cbId">
              <el-button link type="primary" size="small" @click="download(scope.row)">二维码下载</el-button>
            </template>
            <template v-if="checkPermission(qyPermisstion.UpdateQrCodeConfig)">
              <el-button link type="primary" size="small" @click="gotoRuleEdit(scope.row.id)">编辑联系人二维码</el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <!-- 二维码下载 -->
    <ercode-template :codeData="codeData" ref="ercodeRef"></ercode-template>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import { getContactQrcodeListApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()

const searchFormRef = ref<FormInstance>()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)
const codeData: any = ref({})

const optionsQrCodeType = reactive([
  {
    id: 1,
    name: '普通二维码',
  },
  {
    id: 2,
    name: '企微活码',
  },
  {
    id: 3,
    name: '标签引流码',
  },
])

let searchForm = reactive({
  id: route.query.id || '',
  name: '',
  qrCodeType: '',
  corpUserName: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getContactQrcodeListApi({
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

const gotoRuleEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/community/code/customerContact/detail',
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

const download = (row: any) => {
  codeData.value = {
    type: 1,
    codeList: [
      {
        id: row.id,
        name: row.name,
        qrCodeType: row.qrCodeType,
      },
    ],
  }
  ercodeRef.value?.showData()
}

const getQrCodeTypeName = (type: number) => {
  return optionsQrCodeType.find((item: any) => item.id === type).name
}

onMounted(() => {
  getData()
})
</script>

<style></style>

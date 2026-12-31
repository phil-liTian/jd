<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large" @submit.stop.prevent>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="链接名称：" prop="linkName">
              <el-input class="wd-320" v-model="searchForm.linkName" clearable placeholder="请输入链接名称" />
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
      <qy-alert
        style="margin-bottom: 20px; width: auto; display: inline-flex"
        :title="'获客助手成功添加一名客户，消耗一个获客额度，剩余额度' + total + '个'"
        link-name="前往充值"
        link-url="https://work.weixin.qq.com/wework_admin/frame#/customer/customerAcquisition/index"
        show-icon
      ></qy-alert>
      <div>
        <el-button v-if="checkPermission(qyPermisstion.CustomerAcquisitionEdit)" plain type="primary" @click="gotoEdit('')">新增链接</el-button>
      </div>
    </div>

    <div class="mg-result-box">
      <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 800px; max-width: 100%">
        <el-table-column label="编号" width="180" prop="id"></el-table-column>
        <el-table-column label="链接名称" width="180" prop="linkName"></el-table-column>
        <el-table-column label="联系人" min-width="250">
          <template v-slot="scope">{{ scope.row.followUsers && scope.row.followUsers.join('；') }}</template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" width="150">
          <template v-slot="scope">
            <template v-if="checkPermission(qyPermisstion.CustomerAcquisitionEdit)">
              <el-button link type="primary" size="small" @click="gotoEdit(scope.row.id)">编辑</el-button>
              <el-button link type="primary" size="small" @click="handleCopy(scope.row.id)">复制链接</el-button>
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
import { ElMessage } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import qyAlert from '@/components/QYAlert/index.vue'
import useClipboard from 'vue-clipboard3'
import { getCustomerAcquisitionListApi, getCustomerAcquisitionCopyUrlApi, getCustomerAcquisitionOverCountApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()

const searchFormRef = ref<FormInstance>()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)
const codeData: any = ref({})
const total = ref(0)
const { toClipboard } = useClipboard()

const searchForm = reactive({
  mallId: mallID.value,
  linkName: '',
})

const tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getCustomerAcquisitionListApi({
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

const getOverCount = async () => {
  const res: any = await getCustomerAcquisitionOverCountApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    total.value = res.data || 0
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

const gotoEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/community/code/customerAssistant/detail',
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

const handleCopy = async (id: any) => {
  const res: any = await getCustomerAcquisitionCopyUrlApi({
    id,
  })
  if (res.bizCode === 1) {
    const linkUrl = res.data || ''
    if (linkUrl) {
      try {
        await toClipboard(linkUrl)
        ElMessage.success(`复制成功！`)
      } catch (e: any) {
        ElMessage.warning('您的浏览器不支持复制：', e)
      }
    } else {
      ElMessage.error('暂无链接')
    }
  }
}

onMounted(() => {
  getData()
  getOverCount()
})
</script>

<style></style>

<template>
  <div class="">
    <div class="mg-search-box">
      <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="二维码编号：" prop="name">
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
              <el-select class="wd-320" v-model="searchForm.qrCodeType" clearable placeholder="请选择">
                <el-option v-for="item in optionsQrCodeType" :key="item.id" :label="item.name" :value="item.id" />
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
      <el-button v-if="checkPermission(qyPermisstion.AddGroupQrCodeConfig)" plain type="primary" @click="gotoRuleEdit('')">新增群二维码</el-button>
    </div>

    <div class="mg-result-box">
      <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1300px; max-width: 100%">
        <el-table-column label="群二维码编号" width="180" prop="id"></el-table-column>
        <el-table-column label="二维码名称" width="180" prop="name"></el-table-column>
        <el-table-column label="二维码类型" width="180">
          <template v-slot="scope">
            <span>{{ getQrCodeTypeName(scope.row.qrCodeType) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="关联企微群" width="200" prop="corpGroupName"> </el-table-column>
        <el-table-column label="加群渠道" width="250">
          <template v-slot="scope">
            <div v-if="scope.row.joinGroupChannels" :title="getChannelName(scope.row.joinGroupChannels)">
              {{ getChannelName(scope.row.joinGroupChannels) }}
            </div>
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" min-width="200">
          <template v-slot="scope">
            <template v-if="checkPermission(qyPermisstion.CorpGroupQrCodeDownLoad) && !cbId">
              <el-button link type="primary" size="small" @click="download(scope.row)">群二维码下载</el-button>
            </template>
            <template v-if="checkPermission(qyPermisstion.UpdateGroupQrCodeConfig)">
              <el-button link type="primary" size="small" @click="gotoRuleEdit(scope.row.id)">编辑群二维码</el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <div class="mg-pagination-box">
      <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
    </div>

    <!-- 二维码下载 -->
    <ercode-template ref="ercodeRef" :codeData="codeData"></ercode-template>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { FormInstance } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import { getBasicDataApi } from '@/api/wecom/service'
import { getCorpGroupQrcodeListApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)
const optionsChannels: any = reactive([
  {
    id: 2,
    name: '活动',
  },
  {
    id: 3,
    name: '优惠',
  },
  {
    id: 4,
    name: '电商',
  },
  {
    id: 1,
    name: '线下物料',
  },
  {
    id: 5,
    name: '开放平台',
  },
])
let codeData = ref({})

const optionsQrCodeType: any = reactive([
  {
    id: 1,
    name: '普通群二维码',
  },
  {
    id: 2,
    name: '自动拉群码',
  },
  {
    id: 3,
    name: '群活码',
  },
  {
    id: 4,
    name: '标签引流码',
  },
])

let searchForm: any = reactive({
  id: route.query.id || '',
  name: '',
  qrCodeType: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getCorpGroupQrcodeListApi({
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

const download = (row: any) => {
  codeData.value = {
    type: 2,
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

const gotoRuleEdit = (id: any) => {
  let obj: any = {}
  if (id !== '') {
    obj.id = id
  }
  use_Router.push({
    path: '/a/wecom/community/code/customerBase/detail',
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

const getChannelName = (channel: any) => {
  if (channel) {
    return optionsChannels
      .filter((item: any) => channel.includes(item.id))
      .map((item: any) => item.name)
      .join(';')
  } else {
    return ''
  }
}

const getChannelsData = async (cb: any) => {
  try {
    const res: any = await getBasicDataApi({
      code: 33,
    })
    if (res.bizCode === 1 && res.data) {
      const result = res.data.map((item: any) => {
        return {
          id: +item.code,
          name: item.desc,
        }
      })
      Object.assign(optionsChannels, result)
    }
  } catch (e) {}
  cb && cb()
}

onMounted(() => {
  getChannelsData(() => {
    getData()
  })
})
</script>

<style></style>

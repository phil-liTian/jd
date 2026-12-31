<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客户联系人ID：" prop="qywxUserIds">
                <el-select
                  class="wd-320"
                  v-model="searchForm.qywxUserIds"
                  clearable
                  multiple
                  filterable
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="姓名：" prop="name">
                <el-input class="wd-320" v-model="searchForm.name" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="成员标签：" prop="contactTagId">
                <el-cascader
                  v-model="contactTagsValue"
                  class="wd-515"
                  :options="optionsContactTags"
                  :props="props"
                  filterable
                  clearable
                  :show-all-levels="false"
                  @change="handleTagChange"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box"></div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1400px; max-width: 100%">
          <el-table-column label="客户联系人ID" width="300" prop="qywxUserId"></el-table-column>
          <el-table-column label="姓名" width="130" prop="name"></el-table-column>
          <el-table-column label="性别" width="100">
            <template v-slot="scope">
              <span v-if="scope.row.gender === 1">男</span>
              <span v-if="scope.row.gender === 2">女</span>
            </template>
          </el-table-column>
          <el-table-column label="职务" width="150" prop="position"></el-table-column>
          <el-table-column label="负责客户数" width="150" prop="customerCount"> </el-table-column>
          <el-table-column label="在职状态" width="100">
            <template v-slot="scope">
              {{ getPositionStatusStr(scope.row.positionStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="成员标签" width="200" prop="contactTagName"> </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="300">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.ContactQrCodeDownload)">
                <el-button link type="primary" size="small" @click="download(0, scope.row)">二维码下载</el-button>
              </template>
              <template v-if="checkPermission(qyPermisstion.ContactCardDownload)">
                <el-button link type="primary" size="small" @click="download(1, scope.row)">名片下载</el-button>
              </template>
              <el-button link type="primary" size="small" @click="gotoCustomerList(scope.row.qywxUserId)">查看客户</el-button>
              <el-button v-if="scope.row.positionStatus === 1" link type="primary" size="small" @click="editPositionStatus(scope.row.qywxUserId, 1)"
                >在职继承</el-button
              >
              <el-button v-if="scope.row.positionStatus === 2" link type="primary" size="small" @click="editPositionStatus(scope.row.qywxUserId, 2)"
                >离职继承</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <!-- 二维码下载 -->
      <ercode-template ref="ercodeRef" :codeData="codeData"></ercode-template>

      <!-- 名片下载 -->
      <card-template ref="cardRef" :userData="userData"></card-template>

      <!-- 在离职转接 -->
      <transfer-modal ref="transferRef" @confirm="handleTransferSuccess"></transfer-modal>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import cardTemplate from '@/components/CardTemplate/index.vue'
import transferModal from './components/TransferModal/index.vue'

import { getConcatListApi, getRolesListApi, getConcatQrCodeListApi, getCorpTagListApi, getQrCodeBase64Api, getConcatDownListApi } from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const mallID = ref(route.query.mallID || 0)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)
const cardRef = ref<InstanceType<typeof cardTemplate> | null>(null)
const transferRef = ref<InstanceType<typeof transferModal> | null>(null)
const rolesData: any = ref([])

const props: any = {
  expandTrigger: 'hover',
  multiple: false,
}

let codeData = ref({})
let userData = ref({})

let optionsContactTags: any = reactive([])
let optionsUser: any = reactive([])
let contactTagsValue: any = ref([])

let searchForm = reactive({
  qywxUserIds: route.query.followUserId ? [route.query.followUserId] : [],
  name: '',
  contactTagId: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

const getData = async () => {
  const res: any = await getConcatListApi({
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

const getRolesData = async () => {
  const res: any = await getRolesListApi({})
  if (res.bizCode === 1) {
    rolesData.value = res.data || []
  }
}

const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1,2,3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    const result = tagList
      .filter((item: any) => item.tagList?.length)
      .map((item: any) => {
        return {
          value: item.id,
          label: item.name,
          children: item.tagList.map((item: any) => {
            return {
              value: item.id,
              label: item.name,
            }
          }),
        }
      })
    if (type === 2) {
      Object.assign(optionsContactTags, result)
    }
  }
}

const handleTagChange = (val: any) => {
  contactTagsValue.value = val
  searchForm.contactTagId = Array.isArray(val) ? val[1] : ''
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  contactTagsValue.value = []
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const gotoCustomerList = (id: number) => {
  use_Router.push({
    path: '/a/wecom/community/customer/list',
    query: {
      mallID: mallID.value,
      followUserId: id,
    },
  })
}

const download = async (type: number, row: any) => {
  if (type === 0) {
    const res: any = await getConcatQrCodeListApi({
      id: row.id,
    })
    if (res.bizCode === 1) {
      if (res.data?.length) {
        codeData.value = {
          type: 1,
          codeList: res.data.map((item: any) => {
            return {
              id: item.id,
              name: item.name,
              qrCodeType: item.qrCodeType,
            }
          }),
        }
        ercodeRef.value?.showData()
      } else {
        ElMessage({
          message: '暂无二维码数据',
          type: 'warning',
        })
      }
    }
  } else if (type === 1) {
    if (row.weiXinQrCode) {
      const res2: any = await getQrCodeBase64Api({ id: row.id })
      if (res2.bizCode === 1 && res2.data) {
        userData.value = {
          name: row.name,
          companyName: row.companyName,
          position: row.position,
          avatar: row.avatar,
          thumbAvatar: row.thumbAvatar,
          mobile: row.mobile,
          email: row.email,
          address: row.address,
          codeUrl: `data:image/jpg;base64,${res2.data}`,
        }
        cardRef.value?.showData()
      } else {
        ElMessage({
          message: '暂无名片数据',
          type: 'warning',
        })
      }
    } else {
      ElMessage({
        message: '暂无名片数据',
        type: 'warning',
      })
    }
  }
}

const getPositionStatusStr = (activeStatus: any) => {
  switch (activeStatus) {
    case 1:
      return '在职'
    case 2:
      return '离职'
    default:
      return ''
  }
}

const editPositionStatus = (id: number, value: number) => {
  transferRef.value?.showData(id, value)
}

const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

const handleTransferSuccess = () => {
  submitForm()
}

onMounted(() => {
  getData()
  getRolesData()
  getConcatDownListData()
  getCorpTagListData(2)
})
</script>

<style lang="scss" scoped></style>

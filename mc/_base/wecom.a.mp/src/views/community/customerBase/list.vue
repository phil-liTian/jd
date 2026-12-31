<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="130px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="企微群ID：" prop="chatId">
                <el-input class="wd-320" v-model="searchForm.chatId" clearable placeholder="请输入"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="企微群名称：" prop="name">
                <el-select class="wd-320" v-model="searchForm.name" clearable filterable default-first-option :reserve-keyword="false" placeholder="请选择">
                  <el-option v-for="item in optionsGroup" :key="item.name" :label="item.name" :value="item.name" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="群主名称：" prop="ownerName">
                <el-input class="wd-320" v-model="searchForm.ownerName" clearable placeholder="请输入" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="群状态：" prop="groupStatus">
                <el-select v-model="searchForm.groupStatus" class="wd-320" style="max-width: 100%" clearable placeholder="请选择">
                  <el-option v-for="(item, index) in groupStatusData" :key="item.id" :value="item.id" :label="item.name"></el-option>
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
        <async-button type="2"></async-button>
        <el-button style="margin-left: 10px" type="primary" plain @click="handleExport">导出企微群信息</el-button>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 100%">
          <el-table-column label="企微群ID" width="300" prop="chatId"></el-table-column>
          <el-table-column label="企微群名称" min-width="180" prop="name"></el-table-column>
          <el-table-column label="群主" width="180" prop="ownerName"></el-table-column>
          <el-table-column label="群人数" width="180">
            <template v-slot="scope">
              <span>{{ scope.row.currCustomerNum }}</span>
            </template>
          </el-table-column>
          <el-table-column label="客户备注" min-width="180" prop="remark"></el-table-column>
          <el-table-column label="群标签" min-width="180" prop="tagsName"></el-table-column>
          <el-table-column label="群状态" width="180">
            <template v-slot="scope">
              <span>{{ getStatusName(scope.row.groupStatus) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="创建时间" min-width="180" prop="createTime"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="300">
            <template v-slot="scope">
              <template v-if="checkPermission(qyPermisstion.CorpGroupQrCodeDownLoad)">
                <el-button link type="primary" size="small" @click="download(scope.row)">群二维码下载</el-button>
              </template>
              <template v-if="checkPermission(qyPermisstion.CorpGroupManage)">
                <el-button link type="primary" size="small" @click="editCorp(scope.row)">客户群配置</el-button>
              </template>
              <el-button link type="primary" size="small" @click="gotoCustomerList(scope.row.chatId)">查看客户列表</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>

      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>

      <el-dialog title="群标签配置" v-model="showModel" width="700px">
        <div style="min-height: 300px">
          <el-form ref="formDataRef" :model="formData">
            <el-form-item class="el-form-item--custom" label="群标签：" prop="contactTagIdList">
              <el-cascader
                v-model="tagsValue"
                class="wd-515"
                :options="optionsTags"
                :props="props"
                filterable
                clearable
                :show-all-levels="false"
                @change="handleTagChange"
              />
            </el-form-item>
          </el-form>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="showModel = false">取消</el-button>
            <el-button type="primary" :disabled="isSubmit" @click="submitTagsData">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <!-- 二维码下载 -->
      <ercode-template :codeData="codeData" ref="ercodeRef"></ercode-template>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import AsyncButton from '@/components/AsyncButton/index.vue'
import config from '@/utils/config'
import {
  getCorpGroupListApi,
  getRolesListApi,
  getCorpGroupQrCodeUrlApi,
  updateCorpGroupApi,
  getCorpTagListApi,
  getCorpGroupDownListApi,
  downloadGroupListApi,
} from '@/api/wecom/community'
import store from '@/store'

const route = useRoute()
const use_Router = useRouter()
const searchFormRef = ref<FormInstance>()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)
const showModel = ref(false)
const props: any = {
  expandTrigger: 'hover',
  multiple: true,
}
const rolesData: any = ref([])
const tagsValue: any = ref([])
const optionsTags: any = reactive([])
const isSubmit = ref(false)
const loading = ref(false)

const formData: any = reactive({
  id: 0,
  contactTagIdList: [],
})

const formDataRef = ref<FormInstance>()

const groupStatusData: any = ref([
  {
    id: 0,
    name: '跟进人正常',
  },
  {
    id: 1,
    name: '跟进人离职',
  },
  {
    id: 2,
    name: '离职继承中',
  },
  {
    id: 3,
    name: '离职继承完成',
  },
])

let codeData = ref({})

let searchForm = reactive({
  chatId: route.query.chatId ? route.query.chatId : '',
  chatIds: [],
  name: '',
  ownerName: '',
  groupStatus: '',
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})

// 客户群下拉列表
let optionsGroup: any = reactive([])

const getData = async () => {
  const { chatId, chatIds, ...params } = searchForm
  const res: any = await getCorpGroupListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    chatIds: chatId ? [chatId] : [],
    ...params,
  })
  if (res.bizCode === 1) {
    let result = res.data?.data || []
    result.forEach((item: any) => {
      if (item.tags) {
        item.tagsName = item.tags.map((item2: any) => item2.name).join('；')
      } else {
        item.tagsName = ''
      }
      if (!item.currCustomerNum) {
        item.currCustomerNum = 0
      }
    })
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

const getRolesData = async () => {
  const res: any = await getRolesListApi({})
  if (res.bizCode === 1) {
    rolesData.value = res.data || []
  }
}

const getStatusName = (id: any) => {
  return groupStatusData.value.find((item: any) => item.id === id).name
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

const download = async (row: any) => {
  const res: any = await getCorpGroupQrCodeUrlApi({
    corpGroupId: row.id,
  })
  if (res.bizCode === 1) {
    if (res.data?.length) {
      codeData.value = {
        type: 2,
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
}

const gotoCustomerList = (id: any) => {
  use_Router.push({
    path: '/a/wecom/community/customer/list',
    query: cbId.value
      ? {
          cbId: mallID.value,
          chatId: id,
        }
      : {
          mallID: mallID.value,
          chatId: id,
        },
  })
}

const getTagsData = async () => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type: 3,
    corpTagType: [1, 2, 3],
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
              weiXinId: item.weiXinId,
            }
          }),
        }
      })
    // 标记标签
    if (formData.contactTagIdList.length && result.length) {
      let val: any = []
      formData.contactTagIdList.forEach((item: any) => {
        result.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            val.push([item2.value, item])
          }
        })
      })
      tagsValue.value = val
    }
    Object.assign(optionsTags, result)
  }
}

const handleTagChange = (val: any) => {
  if (!val) return
  tagsValue.value = val
  formData.contactTagIdList = val.map((item: any) => item[1])
}

const submitTagsData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  const res: any = await updateCorpGroupApi({
    id: formData.id,
    contactTagIdList: formData.contactTagIdList,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })
    showModel.value = false
    submitForm()
  }

  isSubmit.value = false
}

const editCorp: any = async (row: any) => {
  const { id, tags } = row
  tagsValue.value = []
  let contactTagIdList = []
  if (tags) {
    contactTagIdList = tags.map((item: any) => item.id)
  }
  Object.assign(formData, {
    id,
    contactTagIdList,
  })
  getTagsData()
  showModel.value = true
}

// 获取客户群下拉列表
const getCorpGroupDownListData = async () => {
  const res: any = await getCorpGroupDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.chatId,
        name: item.name,
      }
    })
    Object.assign(optionsGroup, result)
  }
}

const handleExport = async () => {
  if (!tableData.data?.length) {
    ElMessage.error('暂无数据')
    return
  }
  if (loading.value) return
  loading.value = true
  const res: any = await downloadGroupListApi({
    mallId: mallID.value,
    pageIndex: tableData.pageIndex,
    pageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res?.bizCode === 1) {
    setTimeout(() => {
      if (cbId.value) {
        const groupIDList = store.getters.userInfo.GroupIDList
        window.open(`${config.mpBase}/a/home/export/list${groupIDList?.length ? '?mgroupID=' + groupIDList[0] : ''}`)
      } else if (mallID.value) {
        window.open(`${config.mpBase}/a/home/export/mlist?mallID=${mallID.value}&groupID=6`)
      }
      loading.value = false
    }, 2000)
  } else {
    loading.value = false
  }
}

onMounted(() => {
  getData()
  getRolesData()
  getCorpGroupDownListData()
})
</script>

<style></style>

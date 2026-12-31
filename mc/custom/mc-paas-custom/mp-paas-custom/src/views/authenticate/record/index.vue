<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row :gutter="24">
            <el-col :span="7">
              <el-form-item label="会员卡号：" prop="cardNo">
                <el-input v-model="searchForm.cardNo" clearable placeholder="请输入会员卡号" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="手机号：" prop="mobile">
                <el-input v-model="searchForm.mobile" clearable placeholder="请输入手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="创建时间：" prop="">
                <el-date-picker
                  v-model="createTime"
                  :value-format="'YYYY-MM-DD HH:mm:ss'"
                  type="datetimerange"
                  @change="onDatePick"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  :default-time="defaultTime"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="7">
              <el-form-item label="认证来源：" prop="verifySource">
                <el-select v-model="searchForm.verifySource" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="主动认证" value="1" />
                  <el-option label="邀请认证" value="2" />
                  <el-option label="扫码认证" value="3" />
                  <el-option label="批量认证" value="4" />
                  <el-option label="客服认证" value="5" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="自定义参数：" prop="customParam">
                <el-input v-model="searchForm.customParam" clearable placeholder="请输入自定义参数" />
              </el-form-item>
            </el-col>

            <el-col :span="7">
              <el-form-item label="操作类型：" prop="operatorType">
                <el-select v-model="searchForm.operatorType" placeholder="全部" clearable size="large">
                  <el-option label="全部" value="" />
                  <el-option label="认证" value="1" />
                  <el-option label="删除" value="2" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="dialogAuthVisible = true" v-if="checkPermission('verifyRecordAdd')">认证管理</el-button>
        <el-button plain type="primary" @click="dialogBatchAuthVisible = true" v-if="checkPermission('batchVerify')">批量认证</el-button>
        <el-button plain type="primary" @click="authExport" v-if="checkPermission('verifyRecordExport')">导出</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="recordDataList.data" ref="multipleTable" stripe>
          <el-table-column label="编号" prop="id" width="120"></el-table-column>
          <el-table-column label="UID" prop="userId" width="140"></el-table-column>
          <el-table-column label="会员卡号" prop="cardNo" min-width="160"></el-table-column>
          <el-table-column label="手机号" prop="mobile" min-width="120"></el-table-column>
          <el-table-column label="创建时间" prop="createTime" min-width="160"></el-table-column>
          <el-table-column label="认证来源" prop="verifySourceDesc" min-width="160"></el-table-column>
          <el-table-column label="自定义参数" prop="customParam" min-width="160"></el-table-column>
          <el-table-column label="操作类型" prop="operatorTypeDesc" min-width="160"></el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="recordDataList.totalCount > 0"
          :total="recordDataList.totalCount"
          :autoScroll="false"
          :page.sync="recordDataList.pageIndex"
          :limit.sync="recordDataList.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>

    <el-dialog v-model="dialogAuthVisible" title="认证管理" width="500">
      <el-form :model="authForm" label-width="130">
        <el-form-item label="会员卡号：" prop="cardNo">
          <el-input v-model="authForm.cardNo" clearable placeholder="请输入会员卡号" @input="authInput" />
        </el-form-item>
        <el-form-item label="手机号：" prop="mobile">
          <el-input v-model="authForm.mobile" clearable placeholder="请输入手机号" @input="authInput" />
        </el-form-item>
        <el-form-item :label="authForm.verifyStatus == 0 || authForm.verifyStatus == 1 ? '认证状态' : ''" v-if="authForm.verifyStatusDesc">
          <el-text class="mx-1" :type="authForm.verifyStatusColor">{{ authForm.verifyStatusDesc }}</el-text>
        </el-form-item>
        <el-form-item label="有效期：" v-if="authForm.verifyStatus == 1">{{ authForm.startTime }} 至 {{ authForm.endTime }}</el-form-item>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="doAuth" :disabled="(!authForm.cardNo && !authForm.mobile) || authForm.verifyStatus == 3">{{
            authForm.verifyBtDesc
          }}</el-button>
          <el-button @click="cancelAuthForm">关闭</el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog v-model="dialogBatchAuthVisible" title="新增批量认证" width="500">
      <el-form :model="batchAuthForm" label-width="130">
        <el-form-item label="手动上传：" prop="fileUrl">
          <div class="inner_content">
            <el-upload
              v-model:file-list="batchAuthForm.fileList"
              class="upload-demo"
              action="#"
              :before-upload="hanldeBeforeContractFiles"
              :http-request="($event) => handleSuccessFiles($event)"
              :show-file-list="true"
              :limit="1"
            >
              <el-button :icon="Upload" size="default" :disabled="batchAuthForm.fileList.length">上传文件</el-button>
              <template #tip>
                <div class="el-upload__tip">仅支持上传{{ uploadContractFileLimit.type }}文件</div>
              </template>
            </el-upload>
          </div>
        </el-form-item>
      </el-form>
      <div>注意：</div>
      <div>1.上传成功后，需点击“添加认证”后启动执行。</div>
      <div>2.需按照模板格式添加数据。<el-link type="primary" @click="download('批量认证模板.xlsx')">点击这里下载模板</el-link></div>
      <div>3.如添加数据中手机号对应用户会员不存在，不会主动新增会员并添加认证。</div>
      <div>4.添加认证数据中，如学生身份已认证，本次认证不做处理（不会更新认证时间）。</div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="doBatchAuth" :disabled="!batchAuthForm.fileList.length">添加认证</el-button>
          <el-button @click="cancelBatchAuthForm">关闭</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { Search } from '@element-plus/icons-vue'
import { verifyRecordList, verifyCheck, verify, deleteVerify, batchVerify, verifyExport } from '@/api/student'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/img'
import Pagination from '@/components/System/components/Pagination/index.vue'
import store from '@/stores'
import { onMounted } from 'vue'
import config from '@/utils/config'
const route = useRoute()
const router = useRouter()
let mallId: number = store.getters.mallId
const title = ref(route.meta.title) //edit add

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

const dialogAuthVisible = ref(false)
const dialogBatchAuthVisible = ref(false)

const uploadContractFileLimit = {
  type: 'excel',
  suffix: 'xlsx/xls',
}

const searchForm = ref({
  mobile: null,
  cardNo: null,
  status: null,
  customParam: null,
  createEndTime: null,
  createStartTime: null,
  operatorType: null,
  verifySource: null,
})
const createTime = ref([])
const authForm = ref({
  cardNo: null,
  mobile: null,
  verifyStatus: null,
  verifyStatusColor: null,
  verifyStatusDesc: null,
  startTime: null,
  endTime: null,
  verifyBtDesc: '认证',
})
const batchAuthForm = ref({
  fileList: [],
  fileUrl: '',
})

const recordDataList = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const download = (fileName: any) => {
  window.open(`/a/paas-custom/${fileName}`)
}
const onDatePick = (data: string[]) => {
  searchForm.value.createStartTime = data ? data[0] : ''
  searchForm.value.createEndTime = data ? data[1] : ''
}
const hanldeBeforeContractFiles = (uploadFile) => {
  const { name } = uploadFile
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadContractFileLimit.suffix.split('/').includes(type)) {
    ElMessage.error(`请上传${uploadContractFileLimit.type}格式!`)
    return false
  }
}
const handleSuccessFiles = async (options) => {
  const {
    file: { uid },
  } = options
  console.log(options)
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fileType, fullPath } = res
    batchAuthForm.value.fileUrl = fullPath
    console.log(batchAuthForm.value)
  }
}
const handleRemoveFiles = () => {
  batchAuthForm.value.fileList.splice(0, 1)
}
const paginationFuncOrder = (e: any) => {
  recordDataList.value.pageIndex = e.page
  recordDataList.value.pageSize = e.limit
  loadDataList()
}

let loadDataList = async () => {
  const res: any = await verifyRecordList({
    PageIndex: recordDataList.value.pageIndex,
    PageSize: recordDataList.value.pageSize,
    ...searchForm.value,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    recordDataList.value = Object.assign(recordDataList.value, {
      data: result.data,
      totalCount: result.totalCount ? result.totalCount : 0,
    })
  } else {
    recordDataList.value = Object.assign(recordDataList.value, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
  console.log(recordDataList.value)
}

let handleSearch = async () => {
  recordDataList.value.pageIndex = 1
  await loadDataList()
}

onMounted(async () => {
  await loadDataList()
})

const cancelAuthForm = () => {
  dialogAuthVisible.value = false
  authForm.value.cardNo = null
  authForm.value.mobile = null
  authForm.value.verifyStatus = null
  authForm.value.verifyStatusColor = null
  authForm.value.verifyStatusDesc = null
  authForm.value.startTime = null
  authForm.value.endTime = null
  authForm.value.verifyBtDesc = '认证'
}

const cancelBatchAuthForm = () => {
  dialogBatchAuthVisible.value = false
  batchAuthForm.value.fileList.splice(0, 1)
}

const authInput = () => {
  authForm.value.verifyBtDesc = '认证'
}

const check = async () => {
  let postData = {
    mobile: authForm.value.mobile,
    cardNo: authForm.value.cardNo,
  }
  let res: any = await verifyCheck(postData)
  if (res.m != 1 || res.d.bizCode != 1) {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
    return
  }
  authForm.value.verifyStatusColor = 'danger'
  switch (res.d.data.verifyStatus) {
    case 0:
      authForm.value.verifyBtDesc = '添加认证'
      break
    case 1:
      authForm.value.verifyStatusColor = 'success'
      authForm.value.startTime = res.d.data.startTime
      authForm.value.endTime = res.d.data.endTime
      authForm.value.verifyBtDesc = '删除认证'
      break
    case 2:
      authForm.value.verifyBtDesc = '新增会员并认证'
      break
    case 3:
      authForm.value.verifyBtDesc = '认证'
      break
  }
  authForm.value.verifyStatusDesc = res.d.data.verifyStatusDesc
  authForm.value.verifyStatus = res.d.data.verifyStatus
}

const doAuth = async () => {
  if (authForm.value.verifyBtDesc == '认证') {
    check()
    return
  }
  auth()
}

const auth = async () => {
  let postData = { mallId: mallId, cardNo: authForm.value.cardNo, mobile: authForm.value.mobile }
  let res: any = authForm.value.verifyStatus == 1 ? await deleteVerify(postData) : await verify(postData)
  if (res.m != 1 || res.d.bizCode != 1) {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
    return
  }
  ElMessage({
    type: 'success',
    message: '操作成功',
  })
  cancelAuthForm()
  recordDataList.value.pageIndex = 1
  await loadDataList()
}
const doBatchAuth = async () => {
  let postData = { fileUrl: batchAuthForm.value.fileUrl }
  let res: any = await batchVerify(postData)
  if (res.m != 1 || res.d.bizCode != 1) {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
    return
  }
  ElMessage({
    type: 'success',
    message: res.d.data.message,
  })
  cancelBatchAuthForm()
  recordDataList.value.pageIndex = 1
  await loadDataList()
}
const authExport = async () => {
  let res: any = await verifyExport({
    MallID: mallId,
    PageIndex: recordDataList.value.pageIndex,
    PageSize: recordDataList.value.pageSize,
    ...searchForm.value,
  })
  if (res.m != 1 || res.d.bizCode != 1) {
    ElMessage({
      type: 'error',
      message: res.e || res.d.msg,
    })
    return
  }
  window.open(`${config.local}/a/home/export/mlist?mallID=${mallId}`)
}
</script>
<style lang="scss">
.mt10 {
  margin-top: 16px;
}
</style>

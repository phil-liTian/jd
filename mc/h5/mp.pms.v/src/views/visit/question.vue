<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="title-noline">处理挖掘问题</div>
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="执行区域">
                  <el-select-v2 v-model="searchData.areaId" :options="optAreaList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="问题状态">
                  <el-select v-model="searchData.doStatus" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="待处理"></el-option>
                    <el-option :value="2" label="已处理"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="处理类型">
                  <el-select v-model="searchData.doType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="转需求"></el-option>
                    <el-option :value="2" label="重复"></el-option>
                    <el-option :value="3" label="无效"></el-option>
                    <el-option :value="4" label="已处理"></el-option>
                    <el-option :value="5" label="转bug"></el-option>
                    <el-option :value="99" label="其他"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="关联产品线">
                  <el-select-v2 v-model="searchData.prodId" :options="productBirList" clearable filterable placeholder="请选择关联产品线" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品类型">
                  <el-select v-model="searchData.prodLabel" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="商场产品"></el-option>
                    <el-option :value="2" label="集团产品"></el-option>
                    <el-option :value="3" label="数据产品"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" v-if="table.pageData.length && checkPermission('CheckVisitQuestionExport')" @click="listExport"
            >导出订单</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="id" width="100" label="编号" />
            <el-table-column prop="noteId" width="120" label="所属记录ID">
              <template v-slot="scope">
                <el-button type="text" size="small" @click="gotoRecord(scope.row.noteId)">{{ scope.row.noteId }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="area" width="150" label="执行区域" />
            <el-table-column prop="cmsUserName" width="220" label="拜访人" />
            <el-table-column prop="questionType" width="110" label="问题类型" />
            <el-table-column prop="prodName" width="120" label="关联产品线" />
            <el-table-column width="110" label="问题状态">
              <template v-slot="scope">
                <span v-if="scope.row.doStatus == 1">待处理</span>
                <span v-else-if="scope.row.doStatus == 2">已处理</span>
              </template>
            </el-table-column>
            <el-table-column width="250" label="问题描述">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.questionDesc }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.questionDesc }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column width="120" label="处理类型">
              <template v-slot="scope">
                <span v-if="scope.row.doType == 1">转需求</span>
                <span v-else-if="scope.row.doType == 2">重复</span>
                <span v-else-if="scope.row.doType == 3">无效</span>
                <span v-else-if="scope.row.doType == 4">已处理</span>
                <span v-else-if="scope.row.doType == 5">转bug</span>
                <span v-else-if="scope.row.doType == 99">其他</span>
              </template>
            </el-table-column>
            <el-table-column width="250" label="回复内容">
              <template v-slot="scope">
                <el-tooltip placement="top">
                  <template #content>{{ scope.row.reply }}</template>
                  <span class="table-colum-longtxt">{{ scope.row.reply }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column width="140" prop="operation" label="操作" fixed="right">
              <template v-slot="scope">
                <el-button type="text" size="small" v-if="checkPermission('CheckVisitQuestionDo') && scope.row.doStatus == 1" @click="handle(scope.row.id)"
                  >处理</el-button
                >
                <el-button type="text" size="small" @click="gotoRecord(scope.row.noteId)">查看拜访记录</el-button>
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
    </div>
    <el-dialog title="处理挖掘问题" v-model="handleModel" width="30%" @close="cancelHandleData">
      <el-form ref="handleDataRef" :model="handleData" :rules="handleDataRules" label-width="170px" hide-required-asterisk>
        <el-form-item label="处理类型">
          <el-select v-model="handleData.doType" style="width: 80%" clearable placeholder="请选择">
            <el-option :value="1" label="转需求"></el-option>
            <el-option :value="2" label="重复"></el-option>
            <el-option :value="3" label="无效"></el-option>
            <el-option :value="4" label="已处理"></el-option>
            <el-option :value="5" label="转bug"></el-option>
            <el-option :value="99" label="其他"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="回复" prop="replay">
          <el-input v-model="handleData.replay" :rows="3" type="textarea" maxlength="200" style="width: 80%" show-word-limit placeholder="请输入回复内容" />
        </el-form-item>
        <el-form-item label="行云单号" prop="xinghyunCode">
          <el-input v-model="handleData.xinghyunCode" style="width: 80%" maxlength="25" clearable placeholder="请输入行云单号" />
        </el-form-item>
        <el-form-item prop="fileList" label="上传附件">
          <el-upload
            ref="fileRef"
            class="upload-demo"
            action="#"
            multiple="false"
            :before-upload="hanldeBeforeFiles"
            :on-remove="onRemoveFiles"
            :http-request="handleSuccessFiles"
            :limit="1"
          >
            <el-button :icon="Upload" size="default">上传文件</el-button>
            <template #tip>
              <div class="uploadtips">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
            </template>
          </el-upload>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelHandleData">取消</el-button>
          <el-button type="primary" @click="saveHandelData(handleDataRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { questionList, questionDo } from '@/api/visit'
import { getBasicData } from '@/api/service/index'
import { getProductBirList } from '@/api/order/product'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/index'
import type { ElForm } from 'element-plus'
import checkPermission from '@/utils/permission'
const use_Router = useRouter()
const uploadContractFileLimit = {
  types: 'docx/pdf/jpg/png/bmp/jpeg/zip/rar',
  size: 100,
}
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const router = useRoute()
const fileRef = ref()
let handleModel = ref(false)
let handleData = reactive({
  doType: '',
  replay: '',
  isLoading: false,
  id: 0,
  xinghyunCode: '',
  fileList: [],
})
const handleDataRef = ref<FormInstance>()
const handleDataRules = reactive<FormRules>({
  doType: [{ required: true, message: '请选择处理类型', trigger: 'blur' }],
  replay: [{ required: true, message: '请输入回复内容', trigger: 'blur' }],
})
let optAreaList = reactive([])
let productBirList = reactive([])

const searchData = reactive({
  areaId: '',
  doStatus: '',
  doType: '',
  prodId: '',
  prodLabel: '',
})

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const cancelHandleData = () => {
  handleData.doType = ''
  handleData.replay = ''
  handleData.fileList = []
  handleData.xinghyunCode = ''
  handleData.isLoading = false
  handleModel.value = false
  fileRef.value.clearFiles()
}
const handle = (id: number) => {
  handleData.id = id
  handleModel.value = true
}
const onRemoveFiles = () => {
  handleData.fileList = []
}
const handleSuccessFiles = async (options: any) => {
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fullPath, fileType } = res
    handleData.fileList = [
      {
        name: `${fileName}.${fileType}`,
        url: fullPath,
      },
    ]
    return
  }
  fileRef.value.clearFiles()
  ElMessage.error('上传失败请重新上传')
}
const hanldeBeforeFiles = (file: { size: number; name: string }) => {
  const { size, name } = file
  if (size > uploadContractFileLimit.size * 1024 * 1024) {
    ElMessage.error(`上传文件的大小不能超过${uploadContractFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadContractFileLimit.types.split('/').includes(type)) {
    ElMessage.error(`请上传${uploadContractFileLimit.types}格式!`)
    return false
  }
}
let saveHandelData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid: boolean, fields: any) => {
    if (valid) {
      saveHandle()
    } else {
      console.log('error submit!', fields)
    }
  })
}
// 处理
const saveHandle = async () => {
  if (handleData.isLoading) {
    return
  }
  handleData.isLoading = true
  const res: any = await questionDo({
    doType: handleData.doType,
    replay: handleData.replay,
    id: handleData.id,
    xinghyunCode: handleData.xinghyunCode,
    fileList: handleData.fileList,
  })
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '处理成功',
      type: 'success',
    })
    getList()
    cancelHandleData()
  } else {
    ElMessage.error(res.d.msg)
  }
  handleModel.value = false
}
const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    areaId: '',
    doStatus: '',
    doType: '',
  })
  searchFuc()
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, jobId: router.query.id },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/visit/question/export${obj2Param(req)}`
}

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

//查询列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex, jobId: router.query.id },
  }
  var res: any = await questionList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {}
    orderList.forEach((ele) => {})

    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

// 获取区域数据
const getMultipleData = async () => {
  const res: any = await getBasicData({ code: '1' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      optAreaList.push({
        value: item.code,
        label: item.name,
      })
    })
  }
}

// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        value: item.id,
        label: `[${item.id}]${item.prodName}`,
      })
    })
  }
}

const gotoRecord = (id: number) => {
  window.open(`${process.env.VUE_APP_LOCAL}a/pms2/visit/recordInfo?id=${id}`)
}

onMounted(() => {
  // 初始进入后加载数据
  getMultipleData()
  getList()
  getProductBirData()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
.pm-con {
  padding: 0 20px;
}
.title-noline {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  font-weight: 600;
  margin: 0 0 20px 10px;
}
</style>

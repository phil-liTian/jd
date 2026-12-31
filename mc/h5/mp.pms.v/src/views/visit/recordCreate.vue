<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="title-record" v-if="noteData.visitType != 2">新建拜访记录</div>
        <el-form ref="searchDataRef" :model="noteData" label-width="130px" size="large" class="search-form" v-if="noteData.visitType != 2">
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="拜访类型" size="small">
                <el-text class="txt-note" v-if="noteData.data.visitType == 1">任务派发</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitType == 2">自主访问</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitType == 3">系统派发</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="拜访对象" size="small">
                <el-text class="txt-note" v-if="noteData.data.visitObj == 1">项目拜访</el-text>
                <el-text class="txt-note" v-else-if="noteData.data.visitObj == 2">集团拜访</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="项目名称" size="small" v-if="noteData.data.visitObj == 1">
                <el-text class="txt-note">[{{ noteData.data.mallId }}]{{ noteData.data.mallName }}</el-text>
              </el-form-item>
              <el-form-item label="集团名称" size="small" v-else-if="noteData.data.visitObj == 2">
                <el-text class="txt-note">[{{ noteData.data.groupId }}]{{ noteData.data.groupName }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="任务名称" size="small">
                <el-text class="txt-note">{{ noteData.data.jobName }}</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="任务执行周期" size="small">
                <el-text class="red-text">{{ noteData.data.startTime }} - {{ noteData.data.endTime }}</el-text>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="任务下发时间" size="small">
                <el-text class="txt-note">{{ noteData.data.ditTime }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="12">
            <el-col :span="6">
              <el-form-item label="任务下发人" size="small">
                <el-text class="txt-note">{{ noteData.data.ditUserName }}</el-text>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="拜访要求" size="small">
                <el-scrollbar class="job-con-bg" v-if="noteData.visitType == 1">
                  <el-text>{{ noteData.data.jobContent }}</el-text>
                </el-scrollbar>
                <el-carousel ref="carousel" indicator-position="outside" v-if="noteData.visitType == 3" :autoplay="false" style="width: 100%" height="200px">
                  <el-carousel-item v-for="item in noteData.data.visitNodeList" :key="item">
                    <el-scrollbar class="job-con-bg">
                      <div v-if="item.nodeName">派发节点：{{ item.nodeName }}</div>
                      <div v-if="item.prodNamesStr">关联产品：{{ item.prodNamesStr }}</div>
                      <div v-if="item.visitContent">回访内容：{{ item.visitContent }}</div>
                      <div v-if="item.visitType">回访形式：{{ item.visitType }}</div>
                      <div v-if="item.reBack">反馈内容：{{ item.reBack }}</div>
                    </el-scrollbar>
                  </el-carousel-item>
                </el-carousel>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <div class="title-record line" v-if="noteData.visitType == 2">新建拜访记录</div>
        <div class="title-record" v-if="noteData.visitType != 2">填写拜访记录</div>
        <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
          <el-form-item label="拜访类型" v-if="noteData.visitType == 2">
            <el-text class="mx-1">自主拜访</el-text>
          </el-form-item>
          <el-form-item label="关联自主拜访任务" prop="jobId" v-if="noteData.visitType == 2">
            <el-select v-model="formData.jobId" style="width: 60%" clearable placeholder="请选择关联自主拜访任务" @change="getOwnJob">
              <el-option v-for="item in ownJobList" :key="item.value" :value="item.value" :label="item.label"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="拜访要求" v-if="noteData.visitType == 2">
            <el-text class="mx-1" style="white-space: pre">{{ ownJobData.jobContent }}</el-text>
          </el-form-item>
          <el-form-item label="选择拜访对象" prop="visitObj" v-if="noteData.visitType == 2">
            <el-select v-model="formData.visitObj" placeholder="选择拜访对象" @change="visitObjChange" style="width: 60%">
              <el-option :value="1" label="项目拜访"></el-option>
              <el-option :value="2" label="集团拜访"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="" v-if="formData.visitObj == 1" prop="mallId">
            <el-text class="txt-required">*</el-text>
            <el-text class="mx-1 txt-obj">选择拜访项目</el-text>
            <el-select-v2
              v-model="mallData"
              :options="mallList"
              clearable
              filterable
              placeholder="项目ID/项目名称"
              @change="mallChange"
              style="width: 46%; margin-right: 20px"
            />
          </el-form-item>
          <el-form-item label="" v-if="formData.visitObj == 2" prop="groupId">
            <el-text class="txt-required">*</el-text>
            <el-text class="mx-1 txt-obj">选择拜访集团</el-text>
            <el-select-v2
              v-model="groupData"
              :options="groupList"
              clearable
              filterable
              placeholder="集团ID/集团名称"
              @change="groupChange"
              style="width: 46%; margin-right: 20px"
            />
          </el-form-item>
          <el-form-item label="拜访客户联系人" prop="customerList">
            <el-button type="primary" plain @click="addCustomerItem" v-if="formData.customerList.length <= 5">添加</el-button>
          </el-form-item>
          <el-form-item label="" prop="customerList" v-for="(item, index) in formData.customerList" :key="item.groupId">
            <div class="customer-lay">
              <div class="item-lay">
                <el-input v-model="item.customerName" show-word-limit maxlength="20" placeholder="请输入客户联系人姓名" />
                <el-text v-if="item.needName" class="mx-1 red-text s">请输入客户联系人姓名</el-text>
              </div>
              <div class="item-lay">
                <el-input v-model="item.customerPosition" show-word-limit maxlength="20" placeholder="请输入客户联系人职位" />
                <el-text v-if="item.needPosition" class="mx-1 red-text s">请输入客户联系人职位</el-text>
              </div>
              <el-button type="danger" text @click="deleteCustomerItem(index)">删除</el-button>
            </div>
          </el-form-item>
          <el-form-item label="实际拜访时间" prop="visitTime">
            <div class="time-lay">
              <el-date-picker
                v-model="formData.visitTime"
                type="datetime"
                placeholder="请选择时间拜访时间"
                style="width: 60%"
                value-format="YYYY-MM-DD HH:mm:ss"
              />
              <el-text class="mx-1 red-text s">注：实际拜访时间不得晚于任务结束时间</el-text>
            </div>
          </el-form-item>
          <el-form-item label="本次拜访议题" prop="visitTitle">
            <el-input v-model="formData.visitTitle" style="width: 60%" show-word-limit maxlength="20" placeholder="请输入拜访议题" />
          </el-form-item>
          <el-form-item label="填写洽谈事宜及结果" prop="visitContent">
            <el-input
              v-model="formData.visitContent"
              :rows="10"
              type="textarea"
              style="width: 60%"
              show-word-limit
              maxlength="2000"
              placeholder="请填写洽谈事宜及结果内容"
            />
          </el-form-item>
          <el-form-item prop="fileList" label="上传附件">
            <el-upload
              ref="fileListRef"
              class="upload-demo"
              action="#"
              multiple="false"
              :before-upload="hanldeBeforeFiles"
              :on-remove="onRemoveFiles"
              :http-request="handleSuccessFiles"
            >
              <el-button :icon="Upload" size="default">上传文件</el-button>
              <template #tip>
                <div class="uploadtips">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
              </template>
            </el-upload>
          </el-form-item>
          <el-form-item label="添加本次挖掘问题" prop="questionList">
            <el-button type="primary" plain @click="addQuestionItem" v-if="formData.questionList.length <= 20">添加</el-button>
          </el-form-item>
          <el-form-item label="" prop="questionList" v-for="(item, index) in formData.questionList" :key="item.groupId">
            <div class="qus-lay">
              <div class="item-lay">
                <el-select-v2
                  v-model="item.questionData"
                  :options="questionList"
                  clearable
                  filterable
                  placeholder="请选择问题内容"
                  @change="questionChange($event, index, 1)"
                />
                <el-text v-if="item.needData" class="mx-1 red-text s">请选择问题内容</el-text>
              </div>
              <div class="item-lay">
                <el-select-v2
                  v-model="item.productData"
                  :options="productBirList"
                  clearable
                  filterable
                  placeholder="请选择关联产品线"
                  @change="questionChange($event, index, 2)"
                />
              </div>
              <div class="item-lay des">
                <el-input v-model="item.questionDesc" :rows="3" type="textarea" show-word-limit maxlength="200" placeholder="填写问题描述" />
                <el-text v-if="item.needDesc" class="mx-1 red-text s">填写问题描述</el-text>
              </div>
              <el-button type="danger" text @click="deleteQuestionItem(index)">删除</el-button>
            </div>
          </el-form-item>
          <el-form-item label="">
            <el-button type="primary" @click="submitForm(ruleFormRef)" :loading="loadingSubmit">提交</el-button>
            <el-button @click="router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { noteSave, jobGetOwnJob, noteGet, jobGetOwnJobList, jobGet } from '@/api/visit'
import { getGroupList, getCmsUserList, getMallList, getBasicData } from '@/api/service/index'
import { getProductBirList } from '@/api/order/product'
import { onMounted, ref, reactive, onActivated } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/index'
import { getCurrentInstance } from '@vue/runtime-core'
const { proxy } = getCurrentInstance()
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const uploadContractFileLimit = {
  types: 'docx/pdf/jpg/png/bmp/jpeg/zip/rar',
  size: 100,
}
const ruleFormRef = ref<FormInstance>()
const router = useRouter()
const route = useRoute()
let ownJobData = reactive({ jobContent: '' })
let mallList = reactive([])
let mallData = ref('')
let groupList = reactive([])
let groupData = reactive([])
let cmsUserList = reactive([])
let questionList = reactive([])
let productBirList = reactive([])
let ownJobList = reactive([])
const fileListRef = ref()
let loadingSubmit = ref(false)
const rules = reactive({
  jobId: [{ required: true, trigger: 'blur', message: '请选择关联自主拜访任务' }],
  visitObj: [{ required: true, trigger: 'blur', message: '请选择拜访对象' }],
  mallId: [{ required: true, trigger: 'blur', message: '请选择拜访项目' }],
  groupId: [{ required: true, trigger: 'blur', message: '请选择拜访集团' }],
  customerList: [{ required: true, trigger: 'blur', message: '请添加客户联系人' }],
  visitTime: [{ required: true, trigger: 'blur', message: '请选择时间拜访时间' }],
  visitTitle: [{ required: true, trigger: 'blur', message: '请填写拜访议题' }],
  visitContent: [{ required: true, trigger: 'blur', message: '请填写洽谈事宜及结果内容' }],
})

const noteData = reactive({
  visitType: 2,
  data: {
    mallId: '',
    mallName: '',
    groupId: '',
    groupName: '',
    jobContent: '',
    visitObj: '',
    jobName: '',
    visitType: '',
    startTime: '',
    endTime: '',
    ditUserId: '',
    ditUserName: '',
    ditTime: '',
    visitNodeList: [],
  },
})

const formData: any = reactive({
  id: '',
  jobId: '',
  customerList: [],
  fileList: [],
  groupId: '',
  groupName: '',
  mallId: '',
  mallName: '',
  questionList: [],
  visitContent: '',
  visitObj: '',
  visitTime: '',
  visitTitle: '',
  visitType: 2,
})

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      mallList.push({
        value: `${item.id}|${item.name}`,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({})
  if (res.d.bizCode === 1) {
    const result = res.d?.data.filter((i) => i.shelfStatus === 1) || []
    result.forEach((item) => {
      productBirList.push({
        value: `${item.id}|${item.prodName}`,
        label: `[${item.id}]${item.prodName}`,
      })
    })
  }
}
// 查询自主拜访任务记录
const getOwnJobList = async () => {
  const res: any = await jobGetOwnJobList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      ownJobList.push({
        value: item.id,
        label: item.jobName,
      })
    })
  }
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

const handleSuccessFiles = async (options: any) => {
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fullPath, fileType } = res
    formData.fileList.push({
      name: `${fileName}.${fileType}`,
      url: fullPath,
      uid: options.file.uid,
    })
    return
  }
  ElMessage.error('上传失败请重新上传')
}

const onRemoveFiles = (file: any) => {
  console.log(file)
  const i = formData.fileList.findIndex((item) => item.uid === file.uid)
  if (i > -1) {
    formData.fileList.splice(i, 1)
  }
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id,
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}

const getOwnJob = async (value) => {
  const res: any = await jobGet({
    id: value,
  })
  if (res.d.bizCode === 1) {
    ownJobData.jobContent = res.d.data.jobContent
  } else {
    ElMessage.error(res.d.msg)
  }
}

const getNote = async () => {
  const res: any = await noteGet({ id: route.query.id })
  if (res.d.bizCode === 1) {
    noteData.data = res.d.data
    let visitNodeList = noteData.data.visitNodeList
    if (visitNodeList && visitNodeList.length > 0) {
      visitNodeList.forEach((ele) => {
        if (ele.prodNames && ele.prodNames.length > 0) {
          ele.prodNamesStr = ''
          ele.prodNames.forEach((v, index) => {
            ele.prodNamesStr += ele.prodNames.length === index + 1 ? v : v + ','
          })
        }
      })
    }
    proxy.$refs.carousel.setActiveItem(0)
  }
}

const getGroupData = async () => {
  const res: any = await getGroupList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      groupList.push({
        value: `${item.id}|${item.name}`,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}
// 获取问题数据
const getQuestionData = async () => {
  const res: any = await getBasicData({ code: '37' })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      questionList.push({
        value: `${item.code}|${item.name}`,
        label: item.name,
      })
    })
  }
}
const mallChange = (val) => {
  formData.mallId = val.split('|')[0]
  formData.mallName = val.split('|')[1]
}
const groupChange = (val) => {
  formData.groupId = val.split('|')[0]
  formData.groupName = val.split('|')[1]
}
const questionChange = (val, index, type) => {
  switch (type) {
    case 1:
      formData.questionList[index].questionTypeId = val.split('|')[0]
      formData.questionList[index].questionType = val.split('|')[1]
      break
    case 2:
      formData.questionList[index].prodId = val.split('|')[0]
      formData.questionList[index].prodName = val.split('|')[1]
      break
  }
}

const visitObjChange = (v) => {
  console.log(v)
}
const addCustomerItem = () => {
  formData.customerList.push({})
}
const deleteCustomerItem = (index) => {
  formData.customerList.splice(index, 1)
}
const addQuestionItem = () => {
  formData.questionList.push({})
}
const deleteQuestionItem = (index) => {
  formData.questionList.splice(index, 1)
}
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      submit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submit = async () => {
  let isCanSubmit = true
  formData.customerList.forEach((ele) => {
    ele.needName = !ele.customerName
    ele.needPosition = !ele.customerPosition
    if (ele.needName || ele.needPosition) {
      isCanSubmit = false
    }
  })
  if (formData.questionList.length > 0) {
    formData.questionList.forEach((ele) => {
      ele.needData = !ele.questionData
      ele.needDesc = !ele.questionDesc
      if (ele.needData || ele.needDesc) {
        isCanSubmit = false
      }
    })
  }
  if (!isCanSubmit) {
    return
  }
  loadingSubmit.value = true
  var req = formData
  if (req.questionList.length > 0) {
    req.questionList.forEach((ele) => {
      delete ele.questionData
      delete ele.productData
    })
  }
  const res: any = await noteSave(req)
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    router.go(-1)
  } else {
    ElMessage.error(res.d.msg)
  }
  loadingSubmit.value = false
}

onMounted(() => {
  // 初始进入后加载数据
  getGroupData()
  getCmsList()
  getMallData()
  getQuestionData()
  getProductBirData()
  if (route.query.id) {
    noteData.visitType = route.query.visitType
    formData.id = route.query.id
    getNote()
  }
  if (noteData.visitType == 2) {
    // getOwnJob()
    getOwnJobList()
  }
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.title-record {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  font-weight: 600;
  margin: 0 0 20px 10px;
  &.line {
    border-bottom: 1px solid #e4e7ed;
  }
}
.txt-obj {
  color: #606266;
  margin-right: 20px;
}
.txt-required {
  color: #f56c6c;
  margin-right: 5px;
}

.qus-lay {
  width: 100%;
  display: flex;
  align-items: start;
  .item-lay {
    display: flex;
    flex-direction: column;
    width: 25%;
    margin-right: 20px;
    &.des {
      width: 45%;
    }
  }
}
.txt-note {
  font-size: 12px;
  color: #606266;
}
.red-text {
  font-size: 12px;
  color: #f56c6c;
  &.s {
    font-size: 12px;
  }
}
.job-con-bg {
  background: #f4f4f4;
  border-radius: 4px;
  padding: 10px;
}
.time-lay {
  width: 100%;
  display: flex;
  flex-direction: column;
}

.customer-lay {
  width: 100%;
  display: flex;
  align-items: flex-start;
  .item-lay {
    display: flex;
    flex-direction: column;
    width: 25%;
    margin-right: 20px;
  }
}

.order-form {
  .el-form-item {
    width: 1000px;
    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }
  }
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}
</style>

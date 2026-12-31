<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <el-form-item class="el-form-item--custom" label="所属目录：" prop="contentDirectoryId">
            <el-select class="wd-515" v-model="formData.contentDirectoryId" filterable clearable placeholder="请选择目录">
              <el-option v-for="item in optionsDirectory" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="问题：" prop="question">
            <el-input class="wd-515" v-model.trim="formData.question" clearable maxlength="25" show-word-limit />
          </el-form-item>
          <el-form-item label="其他问法：" prop="otherQuestion">
            <div>
              <div style="margin-bottom: 10px" v-for="(item, index) in formData.otherQuestion" :key="index">
                <el-input class="wd-515" v-model.trim="formData.otherQuestion[index]" clearable maxlength="25" show-word-limit />&nbsp;
                <el-button @click="handleDeleteQuestion(index)" link type="danger">删除</el-button>
              </div>
              <el-button @click="handleAddQuestion" link type="primary" :icon="Plus">新增</el-button>
              <div class="el-form-item--help">注：多种问法用于机器学习，用于更精准问题匹配</div>
            </div>
          </el-form-item>
          <el-form-item label="回答内容：" prop="attachments">
            <el-button @click="addAttachments" type="primary" plain :icon="Plus" size="default">新增回答</el-button>
          </el-form-item>

          <div class="attachment-list">
            <div class="attachment-item" v-for="(item, index) in formData.attachments" :key="index">
              <el-form-item :label="'回答内容' + (index + 1) + '：'" prop="">
                <el-radio-group v-model="formData.attachments[index].msgType" @change="handleMsgTypeChange($event, index)">
                  <el-radio v-for="(item2, index2) in attachmentsTpl" :key="index2" :label="item2.msgType">{{ item2.name }}</el-radio>
                </el-radio-group>
                <el-link style="margin-left: 30px" size="default" type="primary" @click="deleteAttachments(index)">删除附件</el-link>
              </el-form-item>
              <template v-if="item.msgType === 6">
                <el-form-item
                  label=""
                  :prop="'attachments.' + index + '.text'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请输入内容',
                      trigger: 'change',
                    },
                  ]"
                >
                  <el-input
                    type="textarea"
                    class="wd-515"
                    :rows="10"
                    v-model.trim="formData.attachments[index].text"
                    maxlength="2000"
                    show-word-limit
                    clearable
                    placeholder="最多录入2000汉字"
                  />
                </el-form-item>
              </template>
              <template v-if="item.msgType === 1">
                <el-form-item
                  label="图片内容："
                  :prop="'attachments.' + index + '.fileUrl'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请上传图片',
                      trigger: 'change',
                    },
                  ]"
                >
                  <Upload
                    :setting="{
                      fileList: fileList[index],
                      size: 2,
                      accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
                      fileType: 1,
                      listType: 'picture',
                      tip: '仅支持PNG\\JPEG\\JPG\\GIF格式，图片大小不超过2mb',
                      autoUpload: true,
                      limit: 1,
                    }"
                    @change="handleUploadImg($event, index)"
                  ></Upload>
                </el-form-item>
              </template>
              <template v-if="item.msgType === 5">
                <el-form-item
                  label="小程序消息标题："
                  :prop="'attachments.' + index + '.miniprogramTitle'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请输入小程序消息标题',
                      trigger: 'blur',
                    },
                  ]"
                >
                  <el-input
                    class="wd-515"
                    v-model.trim="formData.attachments[index].miniprogramTitle"
                    maxlength="64"
                    show-word-limit
                    clearable
                    placeholder="请输入小程序消息标题，标题不超过64个汉字"
                  />
                </el-form-item>
                <el-form-item
                  label="小程序消息封面："
                  :prop="'attachments.' + index + '.fileUrl'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请上传小程序消息封面',
                      trigger: 'change',
                    },
                  ]"
                >
                  <Upload
                    :setting="{
                      fileList: fileList[index],
                      size: 2,
                      accept: '.jpg,.png,.jpeg,.JPG,.JPEG',
                      maxWidth: 800,
                      maxHeight: 800,
                      fileType: 1,
                      listType: 'picture',
                      tip: '上传宽、高不超过800PX，宽高比例5:4，大小在 2MB 以内的图片。建议尺寸520PX*416PX,仅支持png/jpg/jpeg格式',
                      autoUpload: true,
                      limit: 1,
                    }"
                    @change="handleUploadImg($event, index)"
                  ></Upload>
                </el-form-item>
                <el-form-item label="小程序消息链接：">
                  <el-select v-model="miniType" class="wd-300" style="max-width: 100%" clearable placeholder="请选择">
                    <el-option v-for="(item, index) in optionsMiniType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="选择微信小程序："
                  :prop="'attachments.' + index + '.miniprogramAppId'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请选择微信小程序',
                      trigger: 'change',
                    },
                  ]"
                >
                  <el-select v-model="formData.attachments[index].miniprogramAppId" class="wd-300" style="max-width: 100%" clearable placeholder="请选择">
                    <el-option
                      v-for="(item, index) in optionsMiniprogram"
                      :key="item.appId"
                      :value="item.appId"
                      :label="`${item.name} (${item.appId})`"
                    ></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item label="消息跳转地址：">
                  <System
                    ref="editSys"
                    :data-index="index"
                    :isPianYi="true"
                    :sysOption="sysOption"
                    :sysFuncId="formData.attachments[index].sysfunctionResId || ''"
                    :sysRes="formData.attachments[index].sysRes"
                    :mallID="mallID"
                    @typeHandle="typeHandle"
                    tip="请选择消息跳转地址"
                  ></System>
                </el-form-item>
                <el-form-item label="" style="">
                  <div class="el-form-item--help">注：小程序需关联企业微信，需在企微后台应用管理添加对应小程序应用，小程序需与企微主体一致才可以进行关联。</div>
                </el-form-item>
              </template>
            </div>
          </div>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">完成</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import Upload from '@/components/Upload/index.vue'
import System from '@/components/System/index.vue'
import { Plus } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'
import { getKnowledgeBaseDetailApi, saveKnowledgeBaseApi, getContentDirectoryListApi } from '@/api/wecom/content'
import { getSysfunctionResListApi, updateSysfunctionResApi, getMiniAppListApi } from '@/api/wecom/system'

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const isSubmit = ref(false)
const optionsDirectory = reactive([])
const id = ref(route.query.id || 0)

const formDataRef = ref<FormInstance>()
const formData = reactive({
  mallId: mallID.value,
  contentDirectoryId: '',
  question: '',
  otherQuestion: [],
  attachments: [],
})
const fileList: any = ref([])
const editSys: any = ref(null)
const loading = ref(false)
const sysOption = reactive([
  { value: 1, text: '系统功能页面选择', show: true },
  { value: 2, text: '自定义地址输入（小程序）', show: true },
])
const miniType: any = ref(1)
const optionsMiniType = reactive([
  {
    id: 1,
    name: '微信小程序小程序',
  },
])

const optionsMiniprogram: any = reactive([])

const formDataRules = reactive<FormRules>({
  contentDirectoryId: [{ required: true, message: '请选择所属目录', trigger: 'change' }],
  question: [{ required: true, message: '请输入问题', trigger: 'blur' }],
})

// 模板
const attachmentsTpl = reactive([
  {
    msgType: 6,
    name: '文本',
    data: {
      msgType: 6,
      text: '',
    },
  },
  {
    msgType: 1,
    name: '图片',
    data: {
      msgType: 1,
      fileUrl: '',
      uuid: '',
    },
  },
  {
    msgType: 5,
    name: '小程序',
    data: {
      msgType: 5,
      miniprogramTitle: '',
      fileUrl: '',
      miniprogramAppId: '',
      miniprogramPage: '',
      uuid: '',
      sysfunctionResId: 0,
      sysRes: {},
    },
  },
])

const validateFunc = (rule: any, value: any, callback: any) => {
  if (!value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const handleAddQuestion = () => {
  formData.otherQuestion.push('')
}

const goBack = () => {
  use_Router.go(-1)
}

const handleDeleteQuestion = (index: number) => {
  formData.otherQuestion.splice(index, 1)
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (isSubmit.value) return
    isSubmit.value = true

    if (editSys.value?.length) {
      let isValidate = editSys.value.every(async (item: any, index: number) => await editSysValidate(index))
      if (isValidate && valid) {
        loading.value = true
        let isAllSubmit = true
        for (let i = 0, length = editSys.value.length; i < length; i++) {
          const d: any = await editSysValidate(i)
          if (d) {
            try {
              const res: any = await updateSysfunctionResApi({
                updateList: [
                  {
                    MallID: mallID.value,
                    ...d,
                  },
                ],
              })
              if (res.m === 1 && res.d) {
                let [sysFuncId] = res.d || []
                let index = editSys.value[i].$attrs['data-index']
                formData.attachments[index].sysfunctionResId = sysFuncId
              } else {
                isAllSubmit = false
              }
            } catch (e) {
              isAllSubmit = false
            }
          }
        }
        if (isAllSubmit) {
          submitFormData()
        } else {
          ElMessage({
            message: '提交失败',
            type: 'error',
          })
          loading.value = false
          isSubmit.value = false
        }
      } else {
        console.log('error submit!', fields)
        isSubmit.value = false
      }
    } else {
      if (valid) {
        loading.value = true
        submitFormData()
      } else {
        console.log('error submit!', fields)
        isSubmit.value = false
      }
    }
  })
}

const editSysValidate = async (index: number) => {
  const formEL: any = editSys.value[index]
  return new Promise((resolve) => {
    formEL.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}

const typeHandle = (CmsType: any) => {
  // console.log('CmsType:', CmsType)
}

const submitFormData = async () => {
  const res: any = await saveKnowledgeBaseApi({
    ...formData,
  })
  if (res?.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })
    // 返回列表
    use_Router.go(-1)
  }
  loading.value = false
  isSubmit.value = false
}

const getData = async () => {
  const res: any = await getKnowledgeBaseDetailApi({
    id: id.value,
  })
  if (res.bizCode === 1) {
    let result = res.data
    let list: any = []
    if (result.attachments?.length) {
      for (let i = 0, length = result.attachments.length; i < length; i++) {
        if (result.attachments[i].fileUrl) {
          list[i] = [
            {
              name: '文件',
              url: result.attachments[i].fileUrl,
            },
          ]
        } else if (result.attachments[i].linkPicUrl) {
          list[i] = [
            {
              name: '文件',
              url: result.attachments[i].linkPicUrl,
            },
          ]
        } else {
          list[i] = []
        }
        fileList.value = list
        // 小程序消息
        if (result.attachments[i].msgType === 5) {
          if (result.attachments[i].sysfunctionResId) {
            let sysRes = {}
            try {
              const res1: any = await getSysfunctionResListApi({ resIDList: [result.attachments[i].sysfunctionResId] })
              if (res1.m === 1 && res1.d) {
                sysRes = res1.d[0] || {}
              }
            } catch (e) {}
            result.attachments[i].sysRes = sysRes
          }
        }
      }
    } else {
      fileList.value = []
    }

    Object.assign(formData, {
      id: result.id,
      mallId: result.mallId,
      contentDirectoryId: result.contentDirectoryId,
      question: result.question,
      otherQuestion: result.otherQuestion,
      attachments: result.attachments,
    })
  }
}

const getMiniAppList = async () => {
  const res: any = await getMiniAppListApi({
    mallId: mallID.value,
    publish: true,
  })
  if (res.m === 1) {
    Object.assign(optionsMiniprogram, res.d || [])
  }
}

const addAttachments = () => {
  if (formData.attachments.length === 5) return
  formData.attachments.push({
    msgType: 6,
    text: '',
  })
  fileList.value.push([])
}

const deleteAttachments = (index: number) => {
  fileList.value.splice(index, 1)
  formData.attachments.splice(index, 1)
}

const handleMsgTypeChange = (e: any, index: number) => {
  const findItem = attachmentsTpl.find((item2: any) => item2.msgType === formData.attachments[index].msgType)
  if (findItem) {
    formData.attachments[index] = JSON.parse(JSON.stringify(findItem.data))
  }
}

const handleUploadImg = (e: any, index: number) => {
  const item = formData.attachments[index]
  if (e.length) {
    if (item.hasOwnProperty('fileUrl')) {
      item.fileUrl = e[0].url
    } else if (item.hasOwnProperty('linkPicUrl')) {
      item.linkPicUrl = e[0].url
    }
    fileList.value[index] = [
      {
        name: '文件',
        url: e[0].url,
      },
    ]
  } else {
    fileList.value[index] = []
    if (item.hasOwnProperty('fileUrl')) {
      item.fileUrl = ''
    } else if (item.hasOwnProperty('linkPicUrl')) {
      item.linkPicUrl = ''
    }
  }
  item.uuid = ''
}

const getDirectory = async () => {
  const res: any = await getContentDirectoryListApi({
    type: 1,
    name: '',
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const d = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsDirectory, d)
  }
}

onMounted(() => {
  if (id.value) {
    getData()
  }
  getDirectory()
  getMiniAppList()
})
</script>

<style lang="scss" scoped></style>

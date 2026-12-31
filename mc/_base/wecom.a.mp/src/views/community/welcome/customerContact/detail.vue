<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <h4>基础配置：</h4>
          <el-form-item label="欢迎语名称：" prop="name">
            <el-input class="wd-515" v-model.trim="formData.name" maxlength="15" show-word-limit clearable placeholder="不对外展示，仅用于内部区分欢迎语记录" />
          </el-form-item>
          <el-form-item label="欢迎语分类：" prop="welcomeClassifyId">
            <el-select v-model="formData.welcomeClassifyId" class="wd-300" style="max-width: 100%" clearable placeholder="请选择">
              <el-option v-for="(item, index) in optionsWelcomeClassify" :key="item.id" :value="item.id" :label="item.name"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="文字内容：" prop="text">
            <el-input
              type="textarea"
              class="wd-515"
              :rows="10"
              v-model.trim="formData.text"
              maxlength="2000"
              show-word-limit
              clearable
              placeholder="最多录入2000汉字"
            />
          </el-form-item>
          <el-form-item>
            <el-button size="default" type="primary" @click="addAttachments">新增附件</el-button>
          </el-form-item>
          <div class="attachment-list">
            <div class="attachment-item" v-for="(item, index) in formData.attachments" :key="index">
              <el-form-item :label="'附件' + (index + 1) + '：'" prop="">
                <el-radio-group v-model="formData.attachments[index].msgType" @change="handleMsgTypeChange($event, index)">
                  <el-radio v-for="(item2, index2) in attachmentsTpl" :label="item2.msgType" :key="index2">{{ item2.name }}</el-radio>
                </el-radio-group>
                <el-link style="margin-left: 30px" size="default" type="primary" @click="deleteAttachments(index)">删除附件</el-link>
              </el-form-item>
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
              <template v-if="item.msgType === 2">
                <el-form-item
                  label="视频内容："
                  :prop="'attachments.' + index + '.fileUrl'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请上传视频',
                      trigger: 'change',
                    },
                  ]"
                >
                  <Upload
                    :setting="{
                      fileList: fileList[index],
                      size: 10,
                      accept: '.mp4,.MP4',
                      fileType: 2,
                      tip: '仅支持MP4格式，视频大小不超过10mb',
                      autoUpload: true,
                      limit: 1,
                    }"
                    @change="handleUploadImg($event, index)"
                  ></Upload>
                </el-form-item>
              </template>
              <template v-if="item.msgType === 3">
                <el-form-item
                  label="文件内容："
                  :prop="'attachments.' + index + '.fileUrl'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请上传文件',
                      trigger: 'change',
                    },
                  ]"
                >
                  <Upload
                    :setting="{
                      fileList: fileList[index],
                      size: 20,
                      accept: '.doc,.docx,.ppt,.xls,.xlsx,.zip,.rar,.7z',
                      fileType: 1,
                      tip: '可传入word、ppt、excel、压缩文件格式等，不超过20mb',
                      autoUpload: true,
                      limit: 1,
                    }"
                    @change="handleUploadImg($event, index)"
                  ></Upload>
                </el-form-item>
              </template>
              <template v-if="item.msgType === 4">
                <el-form-item
                  label="图文消息标题："
                  :prop="'attachments.' + index + '.linkTitle'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请输入图文消息标题',
                      trigger: 'blur',
                    },
                  ]"
                >
                  <el-input
                    class="wd-515"
                    v-model.trim="formData.attachments[index].linkTitle"
                    maxlength="64"
                    show-word-limit
                    clearable
                    placeholder="请输入小程序消息标题，标题不超过64个汉字"
                  />
                </el-form-item>
                <el-form-item
                  label="图文链接："
                  :prop="'attachments.' + index + '.linkUrl'"
                  :rules="[
                    {
                      required: true,
                      validator: validateFunc,
                      message: '请输入图文链接',
                      trigger: 'blur',
                    },
                  ]"
                >
                  <el-input class="wd-515" v-model.trim="formData.attachments[index].linkUrl" clearable placeholder="以http或https开头" />
                </el-form-item>
                <el-form-item label="图文描述：">
                  <el-input
                    type="textarea"
                    class="wd-515"
                    v-model.trim="formData.attachments[index].linkDesc"
                    maxlength="256"
                    show-word-limit
                    :rows="10"
                    clearable
                    placeholder="不多于256个汉字"
                  />
                </el-form-item>
                <el-form-item label="图片内容：">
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
                  <el-select v-model="formData.attachments[index].miniprogramLinkType" class="wd-300" style="max-width: 100%" clearable placeholder="请选择">
                    <el-option v-for="(item, index) in optionsMiniType" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>

                <template v-if="formData.attachments[index].miniprogramLinkType === 1">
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
                </template>

                <template v-if="formData.attachments[index].miniprogramLinkType === 2">
                  <el-form-item
                    label="小程序appId："
                    :prop="'attachments.' + index + '.miniprogramAppId'"
                    :rules="[
                      {
                        required: true,
                        validator: validateFunc,
                        message: '请输入小程序appId',
                        trigger: 'blur',
                      },
                    ]"
                  >
                    <el-input
                      v-model="formData.attachments[index].miniprogramAppId"
                      class="wd-300"
                      style="max-width: 100%"
                      clearable
                      placeholder="请输入"
                    ></el-input>
                  </el-form-item>
                  <el-form-item
                    label="小程序跳转地址："
                    :prop="'attachments.' + index + '.miniprogramPage'"
                    :rules="[
                      {
                        required: true,
                        validator: validateFunc,
                        message: '请输入小程序跳转地址',
                        trigger: 'blur',
                      },
                    ]"
                  >
                    <el-input
                      v-model="formData.attachments[index].miniprogramPage"
                      type="textarea"
                      max-height="auto"
                      :rows="4"
                      class="wd-300"
                      style="max-width: 100%"
                      clearable
                      placeholder="请输入"
                    ></el-input>
                  </el-form-item>
                </template>

                <el-form-item label="" style="">
                  <div class="el-form-item--help">注：小程序需关联企业微信，需在企微后台应用管理添加对应小程序应用，小程序需与企微主体一致才可以进行关联。</div>
                </el-form-item>
              </template>
            </div>
          </div>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">提交</el-button>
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
import type { FormInstance, FormRules } from 'element-plus'
import Upload from '@/components/Upload/index.vue'
import System from '@/components/System/index.vue'
import { getDownLoadWelcomeClassifyListApi, getWelcomeConfigApi, saveWelcomeConfigApi } from '@/api/wecom/welcome'
import { getSysfunctionResListApi, updateSysfunctionResApi, getMiniAppListApi } from '@/api/wecom/system'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const id = ref(route.query.id || 0)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
let fileList: any = ref([])

let editSys: any = ref(null)
let loading = ref(false)
const sysOption = reactive([
  { value: 1, text: '系统功能页面选择', show: true },
  { value: 2, text: '自定义地址输入（小程序）', show: true },
])

const optionsMiniType = reactive([
  {
    id: 1,
    name: '微信小程序小程序',
  },
  {
    id: 2,
    name: '自定义第三方小程序',
  },
])

const optionsMiniprogram: any = reactive([])
let optionsWelcomeClassify: any = reactive([])

let formData: any = reactive({
  id: 0,
  mallId: mallID.value,
  name: '',
  text: '',
  type: 1,
  welcomeClassifyId: '',
  attachments: [],
})

// 模板
let attachmentsTpl = reactive([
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
    msgType: 2,
    name: '视频',
    data: {
      msgType: 2,
      fileUrl: '',
      uuid: '',
    },
  },
  {
    msgType: 3,
    name: '文件',
    data: {
      msgType: 3,
      fileUrl: '',
      uuid: '',
    },
  },
  {
    msgType: 4,
    name: '图文消息',
    data: {
      msgType: 4,
      linkTitle: '',
      linkUrl: '',
      linkDesc: '',
      linkPicUrl: '',
      uuid: '',
    },
  },
  {
    msgType: 5,
    name: '小程序消息',
    data: {
      msgType: 5,
      miniprogramTitle: '',
      fileUrl: '',
      miniprogramAppId: '',
      miniprogramPage: '',
      uuid: '',
      sysfunctionResId: 0,
      miniprogramLinkType: 1,
      sysRes: {},
    },
  },
])

const validateFunc = (rule: any, value: any, callback: any) => {
  if (value === '' || value === null || value === undefined) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入欢迎语名称', trigger: 'blur' }],
  welcomeClassifyId: [{ required: true, message: '请选择欢迎语分类', trigger: 'change' }],
  text: [{ required: true, message: '请输入文字内容', trigger: 'blur' }],
})

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl || loading.value) return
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

const submitFormData = async () => {
  formData.attachments?.forEach((item) => {
    if (item.msgType === 5 && item.miniprogramLinkType === 2) {
      item.sysfunctionResId = 0
      item.sysRes = {}
    }
  })
  try {
    let res: any = await saveWelcomeConfigApi({
      ...formData,
    })
    if (res.bizCode === 1) {
      ElMessage({
        message: '提交成功',
        type: 'success',
      })

      // 返回列表
      use_Router.go(-1)
    }
  } catch (e) {}
  loading.value = false
  isSubmit.value = false
}

const goBack = () => {
  use_Router.go(-1)
}

const getData = async () => {
  const res: any = await getWelcomeConfigApi({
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
      name: result.name,
      text: result.text,
      type: 1,
      welcomeClassifyId: result.welcomeClassifyId,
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
  if (formData.attachments.length === 9) return
  formData.attachments.push({
    msgType: 1,
    fileUrl: '',
    uuid: '',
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

onMounted(() => {
  if (id.value) {
    getData()
  }
  getMiniAppList()
  getWelcomeClassifyData()
})
</script>

<style lang="scss" scoped>
.attachment-list {
  margin-top: 20px;
  .attachment-item {
    margin-bottom: 20px;
    border-bottom: 1px solid #e4e7ed;
  }
}
</style>

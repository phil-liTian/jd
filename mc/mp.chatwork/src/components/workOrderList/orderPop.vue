<template>
  <el-dialog title="新建工单" v-model="visible" width="900px">
    <div class="top">
      <el-tabs v-model="activeTab" @tab-click="handleTabClick">
        <el-tab-pane label="问题信息" name="question"></el-tab-pane>
        <el-tab-pane label="用户信息" name="userInfo"></el-tab-pane>
      </el-tabs>
    </div>
    <div class="ordercontent">
      <el-form ref="formRef" :model="formData" :rules="rules" label-width="170px">
        <div id="question">
          <div class="formtit">问题信息</div>
          <el-form-item label="查询系统内用户信息：">
            <el-select v-model="serachUserInfo.type" class="w-50" placeholder="请选择">
              <el-option label="手机号" :value="1"></el-option>
              <el-option label="会员卡号" :value="2"></el-option>
              <el-option label="用户ID" :value="3"></el-option>
            </el-select>
            <el-input v-model="serachUserInfo.key" class="wd-150" placeholder="请输入用户手机号/用户ID/会员卡号" clearable />
            <el-button style="margin-left: 10px" type="primary" :icon="Search" @click="serachUser" plain>查看</el-button>
          </el-form-item>
          <el-form-item label="" prop="userName">
            <div class="userInfo">
              <div v-if="serachUserInfoArray.length > 0">
                <div class="userInfo-title">查询系统内用户信息</div>
                <div class="userInfo-list" v-for="item in serachUserInfoArray" :key="item.name">
                  <div>{{ item.name }}</div>
                  <div class="right">{{ item.prop }}</div>
                </div>
              </div>
              <div v-else class="userInfo-title">未查询到系统内用户信息</div>
            </div>
          </el-form-item>
          <el-form-item label="问题类型：" prop="complaintTypeId">
            <el-select v-model="formData.complaintTypeId" placeholder="请选择" class="wd-400">
              <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId" :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
            </el-select>
          </el-form-item>
          <el-form-item label="问题描述：" prop="description" required>
            <el-input v-model="formData.description" class="wd-400" placeholder="请输入问题描述" :rows="3" type="textarea" maxlength="1000" show-word-limit />
          </el-form-item>
          <el-form-item label="会话ID：" prop="sessionId">
            <el-input v-model="formData.sessionId" class="wd-400" placeholder="请输入会话ID" clearable @blur="handleSessionIdBlur" />
          </el-form-item>
          <el-form-item label="紧急程度：" prop="urgencyLevel" required>
            <el-radio-group v-model="formData.urgencyLevel" class="wd-500">
              <el-radio v-for="item in urgencyLevelArray" :key="item.value" :label="item.label" :value="item.value"></el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="业务来源：" prop="sourceBusiness" required>
            <el-radio-group v-model="formData.sourceBusiness" class="wd-400">
              <el-radio v-for="item in sourceBusinessArray" :key="item.value" :value="Number(item.value)" :label="item.label"></el-radio>
            </el-radio-group>
            <el-input class="wd-100" v-if="showOtherSourceDesc" v-model="formData.otherSourceDesc" placeholder="输入内容" maxlength="10"></el-input>
          </el-form-item>
          <el-form-item label="附件：" prop="attachment">
            <div class="upload-container">
              <mcUploadFile v-model="uploadSetting.fileList" :setting="uploadSetting" @change="handleAttachmentChange" />
              <div class="limit-tip">
                <div>仅支持上传docx/pdf/jpg/png/bmp/jpeg/zip/rar文件且不可超过50MB</div>
              </div>
              <div class="file-list">
                <div v-for="(file, index) in formData.attachmentnew" :key="index" class="file-item">
                  <span class="file-icon">📄</span>
                  <span class="file-name">{{ file.name }} </span>
                  <el-button type="text" @click="removeFile(index)" class="delete-btn">删除</el-button>
                </div>
              </div>
            </div>
          </el-form-item>
          <el-form-item label="备注：" prop="remark">
            <el-input v-model="formData.remark" :rows="2" type="textarea" class="wd-400" placeholder="备注内容" />
          </el-form-item>
        </div>
        <div id="userInfo">
          <div class="formtit">用户信息</div>
          <el-form-item label="用户接受反馈方式：" prop="supportFeedbackChannels" required>
            <el-radio-group v-model="formData.supportFeedbackChannels" class="wd-400">
              <el-radio v-for="item in supportFeedbackChannels" :key="item.value" :value="item.value">{{ item.label }}</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="反馈方式联系信息：" prop="supportFeedbackContact" required>
            <el-input v-model="formData.supportFeedbackContact" class="wd-400" placeholder="请输入联系信息" clearable />
          </el-form-item>
          <el-form-item label="用户称呼：" prop="userTitle" required>
            <el-input v-model="formData.userTitle" class="wd-400" placeholder="请输入用户称呼" maxlength="25" show-word-limit clearable />
          </el-form-item>
          <el-form-item label="用户性别：" prop="userFillGender" required>
            <el-radio-group v-model="formData.userFillGender" class="wd-400">
              <el-radio v-for="item in sexArray" :key="item.value" :value="item.value" :label="item.label"></el-radio>
            </el-radio-group>
          </el-form-item>
        </div>
      </el-form>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="submitForm"> 提交 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { sourceBusinessArray, urgencyLevelArray, sexArray, supportFeedbackChannelsArray, serachUserInfoArray as serachUserInfoArrayConfig } from './data'
import { Search } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'
import { getMobileByConversationIdApi } from '@/api/chatwork'
import { ref, reactive, computed, watch, onMounted, nextTick, toRef } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'

// 定义 QuestionTypeItem 接口
interface QuestionTypeItem {
  customerComplainConfigId: number
  customerComplaintType: string
}

// 声明 uploadFile 函数
declare function uploadFile(formData: any): Promise<{ fileName: string; filePath: string }>

// 定义 ResData 接口
interface ResData {
  [key: string]: any
}

// 扩展 ResData 类型
interface ExtendedResData extends ResData {
  userNickName?: string
  userGender?: string
  [key: string]: any
}

// 定义 SettingType 接口
interface SettingType {
  fileList: any[]
  size: number
  accept: string
  autoUpload: boolean
  limit: number
  drag: boolean
  fileType: number
  listType: 'picture-card' | 'text' | 'picture'
  isSquare: boolean
  showMain: boolean
  tip: string
  width: number
  height: number
  maxWidth: number
  maxHeight: number
  minWidth: number
  minHeight: number
  showResetBtn: boolean
  folder: string | undefined
}

interface AttachmentItem {
  name: string
  url: string
}

interface FormData {
  supportFeedbackChannels: string
  expectedResponseTime: string
  workOrderConfigId: number
  complaintTypeId: string
  complaintType: string
  description: string
  urgencyLevel: string | number
  sourceBusiness: number
  otherSourceDesc: string
  supportFeedbackContact: string
  userTitle: string
  userGender: string | number
  userFillGender: string | number
  userPhone: string
  userEmail: string
  remark: string
  attachment: string[]
  sessionId: string
  attachmentnew: AttachmentItem[]
}

// 用户信息对象接口
interface UserInfoData {
  [key: string]: string | number | null
}

const defaultImage = ref('https://i1.mallcoo.cn/sp_mall/870ez7b7-1240-45ee-953a-a6c9dfc7ca57.png')
const uploadSetting = ref<SettingType>({
  fileList: [],
  size: 50,
  accept: '.docx,.pdf,.jpg,.png,.bmp,.jpeg,.zip,.rar',
  autoUpload: true,
  limit: 3,
  drag: true,
  fileType: 1,
  listType: 'picture-card',
  isSquare: false,
  showMain: false,
  tip: '上传附件',
  width: 0,
  height: 0,
  maxWidth: 0,
  maxHeight: 0,
  minWidth: 0,
  minHeight: 0,
  showResetBtn: false,
  folder: undefined,
})
const visible = defineModel<boolean>({ required: true })
const $route = useRoute()
const activeTab = ref('question')
const serachUserInfoArray = ref<Array<{ name: string; prop: string | number }>>([])
const supportFeedbackChannels = ref<Array<{ value: string; label: string }>>([])
const formRef = ref<FormInstance>()
// 用户信息对象，用于存储查询到的用户信息
const userInfoData = ref<UserInfoData>({})

const emit = defineEmits(['refresh-list'])
const formData = reactive<FormData>({
  supportFeedbackChannels: '',
  expectedResponseTime: '',
  workOrderConfigId: 0,
  complaintTypeId: '',
  complaintType: '',
  description: '',
  urgencyLevel: 1, // 默认设置为最紧急
  sourceBusiness: 2, // 2 对应客服台
  otherSourceDesc: '',
  supportFeedbackContact: '',
  userTitle: '',
  userGender: '',
  userFillGender: '', // 添加 userFillGender 字段
  userPhone: '',
  userEmail: '',
  remark: '',
  attachment: [],
  sessionId: '',
  attachmentnew: [],
})

// 获取工单配置
const getOrderConfigData = async () => {
  try {
    const resData = (await getOrderConfigApi({ mallId: $route.query.mallId })) as any
    if (resData) {
      formData.workOrderConfigId = parseWorkOrderConfigId(resData.workOrderConfigId)
      formData.expectedResponseTime = resData.expectedResponseTime || ''
      const filteredChannels = (resData.supportFeedbackChannels || []).filter((channel: string) => channel !== '4' && channel !== '5')
      supportFeedbackChannels.value = filteredChannels.map((channel: string) => {
        const matchedChannel = supportFeedbackChannelsArray.find((item: any) => item.value === channel)
        return {
          value: channel,
          label: matchedChannel ? matchedChannel.label : channel,
        }
      })
      if (supportFeedbackChannels.value.length > 0) {
        formData.supportFeedbackChannels = supportFeedbackChannels.value[0].value
      }
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取工单配置数据失败:', error)
    ElMessage.error('获取工单配置数据失败，请刷新页面重试')
  }
}

// 确保初始化时 sourceBusiness 为 2（客服台）
onMounted(() => {
  formData.sourceBusiness = 2
  getquestionTypeData()
  getOrderConfigData()
})

const rules: FormRules = {
  complaintTypeId: [{ required: true, message: '请选择问题类型', trigger: 'change' }],
  description: [{ required: true, message: '请输入问题描述', trigger: 'blur' }],
  urgencyLevel: [{ required: true, message: '请选择紧急程度', trigger: 'change' }],
  sourceBusiness: [{ required: true, message: '请选择业务来源', trigger: 'change' }],
  supportFeedbackChannels: [{ required: true, message: '请选择反馈方式', trigger: 'change' }],
  supportFeedbackContact: [{ required: true, message: '请输入联系信息', trigger: 'blur' }],
  userTitle: [{ required: true, message: '请输入用户称呼', trigger: 'blur' }],
  userFillGender: [{ required: true, message: '请选择用户性别', trigger: 'change' }],
  sessionId: [{ required: false, message: '请输入会话ID', trigger: 'blur' }],
}

const userInfo = ref('')
const serachUserInfo = ref({
  type: 1,
  key: '',
})

const isImageFile = (fileName: string) => {
  return /\.(jpg|jpeg|png|gif|bmp)$/i.test(fileName.toLowerCase())
}

const handleAttachmentChange = (fileList: any[]) => {
  formData.attachment = fileList.map((file) => file.url || (file.response && file.response.url) || '').filter((url) => url !== '') // 过滤掉空字符串
  console.log('Updated attachment list:', formData.attachment)

  formData.attachmentnew = fileList
    .map((file) => {
      const url = file.url || (file.response && file.response.url) || ''
      const name = file.name || ''
      const isImage = isImageFile(name)
      return { name, url, isImage }
    })
    .filter((item) => item.url !== '')
  console.log('Updated attachment list:', formData.attachment)
}

const removeFile = (index: number) => {
  formData.attachment.splice(index, 1)
  formData.attachmentnew.splice(index, 1)
  uploadSetting.value.fileList = uploadSetting.value.fileList.filter((_, i) => i !== index)
}

const handleTabClick = (tab: any) => {
  const element = document.getElementById(tab.props.name)
  if (element) {
    element.scrollIntoView({ behavior: 'smooth' })
  }
}

// 处理 sourceBusiness 的变化
watch(
  () => formData.sourceBusiness,
  (newValue) => {
    console.log('sourceBusiness changed:', newValue)
    formData.sourceBusiness = Number(newValue) || 2 // 确保始终为数字，默认为2（客服台）
  },
  { immediate: true }
)

// 添加一个计算属性来处理 workOrderConfigId 的类型
const workOrderConfigId = computed<number>({
  get: () => formData.workOrderConfigId,
  set: (value) => {
    formData.workOrderConfigId = Number(value)
  },
})

// 添加一个函数来安全地比较 workOrderConfigId
const isWorkOrderConfigIdEqual = (value: number) => {
  return Number(workOrderConfigId.value) === value
}

// 添加一个计算属性来处理 showOtherSourceDesc
const showOtherSourceDesc = computed(() => {
  return formData.sourceBusiness === 4
})

// 添加一个函数来处理 sourceBusiness 的类型转换
const parseSourceBusiness = (value: string | number): number => {
  if (typeof value === 'number') {
    return value
  }
  const parsed = Number(value)
  return isNaN(parsed) ? 2 : parsed // 默认值为2（客服台）
}

// 添加一个函数来处理 workOrderConfigId 的类型转换
const parseWorkOrderConfigId = (value: string | number): number => {
  const parsed = Number(value)
  return isNaN(parsed) ? 0 : parsed
}

const questionTypeList = ref<QuestionTypeItem[]>([])
const submit = async () => {
  const data = {
    ...formData,
    mallId: $route.query.mallID,
    ...userInfoData.value, // 添加用户信息对象
    originMallId: $route.query.mallID,
  }
  try {
    let res = await orderCreateApi(data)
    if (res.d.bizCode === 1) {
      ElMessage.success('提交成功')
      emit('refresh-list') // 发射事件，通知父组件刷新列表
    } else {
      ElMessage.success(res.d?.msg)
    }
    visible.value = false
  } catch (error) {
    ElMessage.error('提交失败')
  }
}

const submitForm = async () => {
  if (!formRef.value) return
  try {
    await formRef.value.validate()
    submit()
  } catch (error) {
    console.error('Form validation failed:', error)
  }
}

// 搜索用户
const serachUser = async () => {
  const searchdata = {
    mallId: $route.query.mallId,
    ...(serachUserInfo.value.type === 1 ? { userPhone: serachUserInfo.value.key } : serachUserInfo.value.type === 2 ? { cardNo: serachUserInfo.value.key } : { userId: serachUserInfo.value.key }),
  }

  try {
    const resData = (await userQueryApi(searchdata)) as ExtendedResData
    console.log('User query result:', resData)
    if (resData && typeof resData === 'object' && Object.keys(resData).length > 0) {
      userInfoData.value = {}

      serachUserInfoArray.value = serachUserInfoArrayConfig.map((item) => {
        const value = resData[item.prop]
        let displayValue = value

        if (item.prop === 'userGender') {
          displayValue = sexArray.find((sex) => sex.value === value)?.label || value
          userInfoData.value[item.prop] = value !== null && value !== undefined ? Number(value) : ''
        } else {
          userInfoData.value[item.prop] = displayValue !== null && displayValue !== undefined ? displayValue : ''
        }

        return {
          name: item.name,
          prop: displayValue !== null && displayValue !== undefined ? String(displayValue) : '',
        }
      })
      nextTick(() => {
        formData.userTitle = resData.userNickName || ''
        formData.userFillGender = Number(resData.userGender) || ''
      })
      updateSupportFeedbackContact(resData)
    } else {
      serachUserInfoArray.value = []
      userInfoData.value = {}
      resetUserInfoForm()
    }
  } catch (error) {
    console.error('查询用户失败:', error)
    ElMessage.error('查询用户失败')
    serachUserInfoArray.value = []
    userInfoData.value = {}
    resetUserInfoForm()
  }
}

const getquestionTypeData = async () => {
  if ($route.query.mallID != 13181) {
    console.log('只有13181才能拉取问题类型')
    return
  }
  try {
    const resData = await getCustomerComplaintApi({ mallId: $route.query.mallId })
    if (resData && Array.isArray(resData)) {
      questionTypeList.value = resData
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取问题类型数据失败:', error)
    ElMessage.error('获取问题类型数据失败，请刷新页面重试')
  }
}

const userTitleRef = toRef(formData, 'userTitle')
const userGenderRef = toRef(formData, 'userFillGender')

const resetUserInfoForm = () => {
  formData.userTitle = ''
  formData.userFillGender = ''
  formData.supportFeedbackContact = ''
  formData.supportFeedbackChannels = ''
}

// 添加一个函数来获取channelMap
const getChannelMap = () => {
  return {
    电话: '用户手机号',
    邮件: '系统内用户邮箱',
    短信: '用户手机号',
  } as const
}

// 修改updateSupportFeedbackContact函数
const updateSupportFeedbackContact = (userData: ExtendedResData) => {
  const channelMap = getChannelMap()

  let defaultChannel: string | null = null
  for (const [key, label] of Object.entries(channelMap)) {
    if (key in userData && userData[key] !== undefined && userData[key] !== null) {
      const channel = supportFeedbackChannels.value.find((c) => c.label === key)
      if (channel) {
        if (!defaultChannel) {
          defaultChannel = channel.value
          formData.supportFeedbackChannels = channel.value
          formData.supportFeedbackContact = String(userData[label])
        }
        console.log(`Found ${key}: ${userData[label]}`)
      }
    }
  }

  if (!defaultChannel) {
    resetUserInfoForm()
  }
}

// 会话ID失去焦点时查询手机号
const handleSessionIdBlur = async () => {
  const sessionId = formData.sessionId?.trim()
  if (!sessionId) return
  // 如果输入框已有值，不做回显
  if (serachUserInfo.value.key?.trim()) return

  try {
    const res: any = await getMobileByConversationIdApi({ conversationId: sessionId })
    const mobile = res?.d?.data
    if (mobile) {
      serachUserInfo.value = {
        type: 1, // 手机号
        key: mobile,
      }
    }
  } catch (error) {
    console.error('根据会话ID查询手机号失败:', error)
  }
}

// 监听complaintTypeId的变化，更新ComplaintType
watch(
  () => formData.complaintTypeId,
  (newValue) => {
    if (newValue) {
      const selectedType = questionTypeList.value.find((item) => item.customerComplainConfigId === Number(newValue))
      if (selectedType) {
        formData.complaintType = selectedType.customerComplaintType
      } else {
        formData.complaintType = ''
      }
    } else {
      formData.complaintType = ''
    }
  },
  { immediate: true }
)

watch(
  () => formData.supportFeedbackChannels,
  (newValue) => {
    if (newValue && serachUserInfoArray.value.length > 0) {
      const selectedChannel = supportFeedbackChannels.value.find((channel) => channel.value === newValue)
      if (selectedChannel && selectedChannel.label) {
        const channelMap = getChannelMap()
        const key = channelMap[selectedChannel.label as keyof ReturnType<typeof getChannelMap>]
        if (key) {
          const userInfo = serachUserInfoArray.value.find((info) => info.name.toLowerCase() === key.toLowerCase())
          console.log('userInfo:', userInfo)
          if (userInfo) {
            formData.supportFeedbackContact = userInfo.prop.toString()
            // 自动填充userPhone或userEmail
            const keyStr = key as string
            if (keyStr === '用户手机号' || keyStr === '短信') {
              formData.userPhone = userInfo.prop.toString()
            } else if (key === '系统内用户邮箱') {
              formData.userEmail = userInfo.prop.toString()
            } else {
              // 如果是其他类型（如微信），清空userPhone和userEmail
              formData.userPhone = ''
              formData.userEmail = ''
            }
          }
        } else {
          formData.supportFeedbackContact = ''
          formData.userPhone = ''
          formData.userEmail = ''
        }
      }
    } else {
      // 如果没有选择反馈方式或没有用户信息，清空所有相关字段
      formData.supportFeedbackContact = ''
      formData.userPhone = ''
      formData.userEmail = ''
    }
  },
  { immediate: true }
)

onMounted(() => {
  getquestionTypeData()
  getOrderConfigData()
})
</script>

<style scoped lang="scss">
.w-400 {
  width: 400px;
}
.ordercontent {
  max-height: 450px;
  overflow-y: auto;
}
.w-100 {
  width: 100px;
}
.w-150 {
  width: 250px;
}
.w-50 {
  width: 100px;
}
.userInfo {
  padding: 8px 14px;
  background: #f7f7f7;
  width: 350px;
  .userInfo-title {
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #303133;
    text-align: left;
    line-height: 22px;
    font-weight: 400;
  }
  .userInfo-list {
    display: flex;
    align-items: center;
    font-family: PingFangSC-Regular;
    font-size: 12px;
    color: #606266;
    text-align: left;
    line-height: 20px;
    font-weight: 400;
    margin-top: 2px;
    justify-content: space-between;
    .right {
      color: #303133;
    }
  }
}
.wd-500 {
  width: 500px;
}
.el-form-item--help {
  margin-top: 5px;
}
.delete-btn {
  margin-left: 10px;
}
.wd-400 {
  width: 400px;
}
.formtit {
  font-size: 14px;
  color: #303133;
  font-weight: 500;
  position: relative;
  padding: 0 18px;
  margin-bottom: 10px;
  &:after {
    content: '';
    background: #2090ff;
    border-radius: 2px;
    width: 3px;
    height: 9px;
    position: absolute;
    top: 6px;
    left: 0;
  }
}
</style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-container-box">
        <data class="left">
          <jt-page title="信息">
            <div class="content">
              <div class="title">工单信息</div>
              <div class="list">
                <div class="list-li" v-for="(item, index) in wOrderDetailArray" :key="index">
                  <div class="list-left">{{ item.name }}</div>
                  <div class="list-right">
                    <template v-if="item.name === '附件：'">
                      <div v-if="item.count>0">
                        <el-link type='primary' size='small' @click.prevent="downloadAttachment(item.value,1)">
                          <el-icon><Paperclip/></el-icon>下载 {{ item.count }}份 附件
                        </el-link>
                      </div>
                      <div v-else>
                        无附件下载
                      </div>
                    </template>
                    <template v-else>
                      <div>{{ item.value }}</div>
                    </template>
                  </div>
                </div>
              </div>
            </div>
            <div class="content" style="margin-top: 30px">
              <div class="title">系统内用户信息</div>
              <div class="list">
                <div class="list-li" v-for="(item, index) in wOrderUserInfoArray" :key="index">
                  <div class="list-left">{{ item.name }}</div>
                  <div class="list-right">{{ item.value }}</div>
                </div>
              </div>
            </div>
          </jt-page>
        </data>

        <data class="right">
          <jt-page title="处理工单">
            <el-alert
              type="warning"
              :title='"距离工单创建已："+processForm.creationDuration'
              show-icon
              closable>
            </el-alert>
            <el-tabs v-model="activeTabName">
              <el-tab-pane
                v-for="item of tabList"
                :key="item.value"
                :label="item.label"
                :name="item.value"
              >
                <!-- 处理工单表单 -->
                <div v-if="activeTabName === 'process'" class="process-form">
                  <el-form ref="formRef" :model="processForm" label-width="200px" label-position="left" :disabled="!isFormEditable">
                    <el-form-item label="工单处理方式：">
                      <el-radio-group v-model="processForm.handlingType">
                        <el-radio label="1">直接处理</el-radio>
                        <el-radio label="2">转交他人</el-radio>
                        <el-radio label="3">放弃处理释放工单</el-radio>
                      </el-radio-group>
                    </el-form-item>
                    <template v-if="processForm.handlingType === '1'"> 
                      <el-form-item 
                        label="处理结果描述：" 
                        :rules="[{ required: true, message: '请输入处理结果描述', trigger: 'blur' }]"
                        prop="handleResult"
                      >
                        <el-input
                          v-model="processForm.handleResult"
                          type="textarea"
                          :rows="4"
                          placeholder="请输入处理结果描述"
                        />
                      </el-form-item>
                      
                      <el-form-item label="用户所选反馈方式：">
                        <div class="flexcolumn">
                          <div><el-text>{{ processForm.supportFeedbackChannels }}</el-text></div>
                          <el-text type="info" v-if="processForm.supportFeedbackChannels=='电话'">请拨打用户电话告知反馈处理结果</el-text>
                          <el-text type="info" v-if="processForm.supportFeedbackChannels=='短信'">请确保消息中心业务已配置"客诉工单处理完成短信通知"通知模板，若完成配置，则系统将自动发送通知告知用户处理结果，若未配置请手动发送短信告知用户处理结果</el-text>
                          <el-text type="info" v-if="processForm.supportFeedbackChannels=='邮件'">请确保消息中心业务已配置"客诉工单处理完成邮件通知"通知模板，若完成配置，则系统将自动发送通知告知用户处理结果，若未配置请手动发送邮件告知用户处理结果</el-text>
                        </div>
                      </el-form-item>
                      
                      <el-form-item label="反馈方式联系信息：">
                        <el-text>{{ processForm.supportFeedbackContact }}</el-text>
                      </el-form-item>
                      
                      <el-form-item 
                        label="是否采用其他方式联系用户：" 
                        class="el-form-item--custom"
                      >
                        <div>
                          <el-radio-group v-model="processForm.isAlternativeContactUsed">
                            <el-radio :label="false">否</el-radio>
                            <el-radio :label="true">是</el-radio>
                            <div v-if="processForm.isAlternativeContactUsed" class="el-form-item--help">
                              <el-text type="info">若通过其他方式联系用户，请人工手动联系客户告知处理结果</el-text>
                            </div>
                          </el-radio-group> 
                        </div>
                      </el-form-item>
                      
                      <el-form-item 
                        label="请选择实际反馈方式：" 
                        v-if="processForm.isAlternativeContactUsed"
                        prop="selectedFeedbackChannels"
                        required
                      >
                        <div class="dis_flexcolumn">
                          <!-- 非编辑模式下显示文本 -->
                          <template v-if="!isFormEditable && processForm.actualFeedbackChannel">
                            <el-text>{{ mapActualFeedbackChannel(processForm.actualFeedbackChannel) }}</el-text>
                            <el-text v-if="processForm.actualFeedbackContact">{{ processForm.actualFeedbackContact}} </el-text>
                          </template>
                          <!-- 编辑模式下显示单选框 -->
                          <template v-else-if="isFormEditable">
                            <el-form-item
                              prop="selectedFeedbackChannels"
                              :rules="feedbackChannelRules"
                              required
                            >
                              <el-radio-group v-model="selectedFeedbackChannels">
                                <el-radio label="1" v-if="processForm.supportFeedbackChannels !== '电话'">电话</el-radio>
                                <el-radio label="2" v-if="processForm.supportFeedbackChannels !== '邮件'">邮件</el-radio>
                                <el-radio label="3" v-if="processForm.supportFeedbackChannels !== '短信'">短信</el-radio>
                              </el-radio-group>
                            </el-form-item>
                            <el-form-item 
                              v-if="selectedFeedbackChannels !== '1'"
                              prop="actualFeedbackContact"
                              :rules="actualFeedbackContactRules"
                            >
                              <el-input
                                v-model="processForm.actualFeedbackContact"
                                class="wd-320"
                                placeholder="请输入实际反馈方式联系信息"
                              />
                            </el-form-item>
                          </template>
                          <!-- 非编辑模式但没有选择反馈方式的情况 -->
                          <template v-else>
                            <el-text type="info">无需反馈</el-text>
                          </template>
                        </div>
                      </el-form-item>
                                        
                      <el-form-item label="向用户反馈附件：">
                        <div class="upload-container" :class="{ 'view-mode': !isFormEditable }">
                          <template v-if="isFormEditable">
                            <mcUploadFile 
                              v-model="processForm.feedBackAttachments" 
                              :setting="feedbackUploadSetting" 
                              @change="handleFeedbackAttachmentChange"
                            />
                            <div class="limit-tip">
                              <div>仅支持上传docx/pdf/jpg/png/bmp/jpeg/zip/rar文件且不可超过50MB</div>
                            </div>
                            <div class="file-list">
                              <div v-for="(file, index) in processForm.feedBackAttachmentsNew" :key="index" class="file-item">
                                <span class="file-icon">📄</span>
                                <span class="file-name">{{ file.name }} </span>
                                <el-button type="text" @click="removeFeedbackFile(index)" class="delete-btn">删除</el-button>
                              </div>
                            </div>
                          </template>
                          <template v-else>
                            <div v-if="processForm.feedBackAttachments && processForm.feedBackAttachments.length > 0">
                              <el-link type='primary' size='small' @click.prevent="downloadAttachment(processForm.feedBackAttachments,2)">
                                <el-icon><Paperclip/></el-icon>下载 {{ processForm.feedBackAttachments.length }}份 附件
                              </el-link>
                            </div>
                            <el-text type="info" v-else>无附件下载</el-text>
                          </template>
                        </div>
                      </el-form-item>

                      <el-form-item label="留档附件：">
                        <div class="upload-container" :class="{ 'view-mode': !isFormEditable }">
                          <template v-if="isFormEditable">
                            <mcUploadFile 
                              v-model="processForm.archiveAttachments" 
                              :setting="archiveUploadSetting" 
                              @change="handlearchiveAttachmentChange"
                            />
                            <div class="limit-tip">
                              <div>仅支持上传docx/pdf/jpg/png/bmp/jpeg/zip/rar文件且不可超过50MB</div>
                            </div>
                            <div class="file-list">
                              <div v-for="(file, index) in processForm.archiveAttachmentsNew" :key="index" class="file-item">
                                <span class="file-icon">📄</span>
                                <span class="file-name">{{ file.name }} </span>
                                <el-button type="text" @click="removeArchiveFile(index)" class="delete-btn">删除</el-button>
                              </div>
                            </div>
                          </template>
                          <template v-else>
                            <div v-if="processForm.archiveAttachments && processForm.archiveAttachments.length > 0">
                              <el-link type='primary' size='small' @click.prevent="downloadAttachment(processForm.archiveAttachments,2)">
                                <el-icon><Paperclip/></el-icon>下载 {{ processForm.archiveAttachments.length }}份 附件
                              </el-link>
                            </div>
                            <el-text type="info" v-else>无附件下载</el-text>
                          </template>
                        </div>
                      </el-form-item>
                    </template>
                    <template v-else-if="processForm.handlingType === '2'">
                      <el-form-item 
                        label="选择转交人账号：" 
                        :rules="[{ required: true, message: '请选择转交人账号', trigger: 'change' }]"
                        prop="forwarderAccount"
                      >
                        <el-select 
                          v-model="processForm.forwarderAccount" 
                          placeholder="请选择转交人账号" 
                          filterable 
                          clearable
                          @change="handleForwarderChange"
                          class="wd-320"
                        >
                          <el-option 
                            v-for="item in userListData" 
                            :key="item.id" 
                            :label="item.name" 
                            :value="item.id" 
                          />
                        </el-select>
                      </el-form-item>
                      <el-form-item 
                        label="是否调整问题类型：" 
                        prop="updateComplaintType"
                      >
                      <el-radio-group v-model="processForm.updateComplaintType">
                          <el-radio :label="false">否</el-radio>
                          <el-radio :label="true">是</el-radio>
                      </el-radio-group>
                      <div v-if="processForm.updateComplaintType" style="margin-left: 10px;">
                          <el-select v-model="processForm.complaintTypeId" placeholder="请选择" class="wd-400" @change="handleComplaintTypeChange">
                            <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId" :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
                          </el-select>
                      </div>
                      </el-form-item>
                      <el-form-item 
                        label="转交说明：" 
                        :rules="[{ required: true, message: '请填写转交说明', trigger: 'blur' }]"
                        prop="forwardingInstructions"
                      >
                        <el-input
                          v-model="processForm.forwardingInstructions"
                          type="textarea"
                          :rows="4"
                          placeholder="请填写转交说明"
                        />
                      </el-form-item>
                    </template>
                    <template v-else-if="processForm.handlingType === '3'">
                      <el-form-item 
                        label="是否调整问题类型：" 
                        prop="updateComplaintType"
                      >
                      <el-radio-group v-model="processForm.updateComplaintType">
                          <el-radio :label="false">否</el-radio>
                          <el-radio :label="true">是</el-radio>
                      </el-radio-group>
                      <div v-if="processForm.updateComplaintType" style="margin-left: 10px;">
                          <el-select v-model="processForm.complaintTypeId" placeholder="请选择" class="wd-400" @change="handleComplaintTypeChange">
                            <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId" :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
                          </el-select>
                      </div>
                      </el-form-item>
                      <el-form-item 
                        label="释放说明：" 
                        :rules="[{ required: true, message: '请填写释放说明', trigger: 'blur' }]"
                        prop="releaseInstructions"
                      >
                        <el-input
                          v-model="processForm.releaseInstructions"
                          type="textarea"
                          :rows="4"
                          placeholder="请填写工单释放说明"
                        />
                      </el-form-item>
                    </template>
                    <el-form-item>
                      <el-button type="primary" @click="submitProcessForm" v-if="isFormEditable">提交</el-button>
                    </el-form-item>
                  </el-form>
                </div>
                <div v-if="activeTabName === 'record'" class="record-form">
                  <el-form :model="processForm" label-width="200px" label-position="left">
                    <el-table :data="recorddata" stripe border style="width: 100%">
                      <el-table-column prop="createTime" label="操作时间" width="300" align="center"/>
                      <el-table-column prop="operationNode" label="操作节点" width="300" align="center">
                        <template #default="scope">
                          {{ scope.row.operationNode}}
                        </template>
                      </el-table-column>
                      <el-table-column prop="creator" label="操作人" width="300" align="center">
                        <template #default="scope">
                          {{ scope.row.creator}} {{scope.row.creatorName}}
                        </template>
                      </el-table-column>
                      <el-table-column prop="description" label="说明" width="410" align="center"/>
                    </el-table>
                  </el-form>
                </div>
                <!-- 用户信息查询 -->
                <div v-if="activeTabName === 'userInfo'" class="user-form">
                  <UserInfoQuery 
                    v-model:userInfoData="userInfoData" 
                    :activeTabName="activeTabName"
                  />
                </div>
              </el-tab-pane>
            </el-tabs>
          </jt-page>
        </data>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, computed, watch, defineExpose, nextTick, onBeforeMount } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { wOrderUserInfoArray as userInfoTemplate, wOrderDetailArray as detailTemplate } from './detaildata'
import { UploadFilled, Search,Plus } from '@element-plus/icons-vue'
import { ElMessage, ElLoading, ElForm } from 'element-plus'
import type { FormInstance, FormRules, FormItemRule } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import axios from 'axios'
import { downloadExcel } from '@/utils/common'
import { formatImgUrl } from '@/utils/index'
import UserInfoQuery from './components/UserInfoQuery.vue'

// 定义接口
interface UserDetail {
  ID: string;
  NickName?: string;
  Mobile?: string;
  DataSource?: string;
  MallID?: string;
  CreateTime?: string;
  Status?: number;
  Avatar?: string;
}

// 当前激活的 tab
const activeTabName = ref('process')

// 用户信息查询数据
const userInfoData = ref<UserDetail | null>(null)

// 监听 tab 切换
watch(activeTabName, (newVal) => {
  if (newVal === 'userInfo') {
    // 重置用户信息数据，但不立即显示
    nextTick(() => {
      userInfoData.value = null
    })
  }
})

// 修改 questionTypeList 的类型
const questionTypeList = ref<Array<{
  customerComplainConfigId: string;
  customerComplaintType: string;
}>>([])

// 修改 selectedFeedbackChannels 的类型
const selectedFeedbackChannels = ref<string>('')

// 添加计算属性来动态设置规则
const feedbackChannelRules = computed(() => {
  return [
    {
      required: true,
      validator: (rule, value, callback) => {
        if (!selectedFeedbackChannels.value) {
          callback(new Error('请选择实际反馈方式'))
        } else {
          callback()
        }
      },
      trigger: 'change'
    }
  ]
})

// 添加计算属性来动态设置实际反馈方式联系信息的规则
const actualFeedbackContactRules = computed(() => {
  return [
    {
      required: processForm.isAlternativeContactUsed && 
                selectedFeedbackChannels.value && 
                selectedFeedbackChannels.value !== '1',
      message: '请输入实际反馈方式联系信息',
      trigger: 'blur'
    }
  ]
})

// 监听 selectedFeedbackChannels 的变化
watch(selectedFeedbackChannels, (newValue) => {
  processForm.actualFeedbackChannel = newValue
})


const route = useRoute()
const router = useRouter()


const mallID = ref(route.query.mallID || 0)
const workerstatus = ref(route.query.status || 0)

// 留档附件
const handlearchiveAttachmentChange = (fileList: any[]) => {
  let arr = fileList.map(file => file.url)
  processForm.archiveAttachmentsNew = fileList.map(file => ({
    name: file.name,
    url: file.url
  }))
  processForm.archiveAttachments = arr
  archiveUploadSetting.fileList = fileList
}

// 删除反馈附件
const removeFeedbackFile = (index: number) => {
  processForm.feedBackAttachments.splice(index, 1)
  processForm.feedBackAttachmentsNew.splice(index, 1)
  feedbackUploadSetting.fileList.splice(index, 1)
}

// 删除留档附件
const removeArchiveFile = (index: number) => {
  processForm.archiveAttachments.splice(index, 1)
  processForm.archiveAttachmentsNew.splice(index, 1)
  archiveUploadSetting.fileList.splice(index, 1)
}

// 添加下载附件的函数
const downloadAttachment = async (data,num) => {
  let urlArray = null
  if(num==1){
    urlArray = detailData.value.attachment
  }else{
    urlArray = data
  }
  
  for (const url of urlArray) {
    const fileExtension = url.split('.').pop()?.toLowerCase()
    const specialExtensions = ['docx', 'pdf', 'zip', 'rar']
    
    // 从URL中提取文件名
    const urlParts = url.split('/')
    let fileName = urlParts[urlParts.length - 1]
    
    if (specialExtensions.includes(fileExtension)) {
      try {
        const res = await downLoadAttachmentApi({
          workOrderId: route.query.id,
          downloadUrl: url,
        })
        downloadExcel(res, fileName, fileExtension)
        ElMessage.success(`附件 ${fileName} 下载成功`)
      } catch (error) {
        console.error('下载附件失败:', error)
        ElMessage.error(`附件 ${fileName} 下载失败，请稍后重试`)
      }
    } else {
      try {
        const response = await axios({
          url,
          method: 'GET',
          responseType: 'blob',
        })

        const contentDisposition = response.headers['content-disposition']
        if (contentDisposition) {
          const fileNameMatch = contentDisposition.match(/filename="?(.+)"?/)
          if (fileNameMatch && fileNameMatch.length === 2)
            fileName = decodeURIComponent(fileNameMatch[1])
        }

        const blob = new Blob([response.data], { type: response.headers['content-type'] })
        const downloadUrl = window.URL.createObjectURL(blob)
        const link = document.createElement('a')
        link.href = downloadUrl
        link.download = fileName
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        window.URL.revokeObjectURL(downloadUrl)

        ElMessage.success(`附件 ${fileName} 下载成功`)
      } catch (error) {
        console.error('下载附件失败:', error)
        ElMessage.error(`附件 ${fileName} 下载失败，请稍后重试`)
      }
    }
  }
}

// 添加计算属性来确定页面状态
const isFormEditable = computed(() => route.query.editable === 'true')
const showRecord = computed(() => route.query.showRecord === 'true')
// 定义上传设置类型
interface UploadSetting {
  fileList: any[];
  size: number;
  accept: string;
  tip: string;
  fileType: number;
  listType: string;
  autoUpload: boolean;
  limit: number;
  isSquare: boolean;
  showMain: boolean;
  drag: boolean;
}

// 反馈附件
const feedbackUploadSetting = reactive<SettingType>({
  fileList: [],
  size: 50,
  accept: '.docx,.pdf,.jpg,.png,.bmp,.jpeg,.zip,.rar',
  tip: '上传附件',
  fileType: 1,
  listType: 'picture-card',
  autoUpload: true,
  limit: 5,
  isSquare: false,
  showMain: false,
  drag: true,
  width: 0,
  height: 0,
  maxWidth: 0,
  maxHeight: 0,
  minWidth: 0,
  minHeight: 0,
  showResetBtn: false,
  folder: undefined,
})

// 留档附件
const archiveUploadSetting = reactive<SettingType>({
  fileList: [],
  size: 50,
  accept: '.docx,.pdf,.jpg,.png,.bmp,.jpeg,.zip,.rar',
  tip: '上传附件',
  fileType: 1,
  listType: 'picture-card',
  autoUpload: true,
  limit: 5,
  isSquare: false,
  showMain: false,
  drag: true,
  width: 0,
  height: 0,
  maxWidth: 0,
  maxHeight: 0,
  minWidth: 0,
  minHeight: 0,
  showResetBtn: false,
  folder: undefined,
})

// 根据 showRecord 设置初始 tab
watch(showRecord, (value) => {
  if (value) {
    activeTabName.value = 'record'
  }
}, { immediate: true })

// 格式化日期时间
const formatDateTime = (dateTime: string | number | Date): string => {
  if (!dateTime) return '-'
  const date = new Date(dateTime)
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')} ${String(date.getHours()).padStart(2, '0')}:${String(date.getMinutes()).padStart(2, '0')}:${String(date.getSeconds()).padStart(2, '0')}`
}

// 用户接受反馈方式映射函数
const mapSupportFeedbackChannels = (value: number): string => {
  const map: { [key: number]: string } = {
    0: '无需反馈',
    1: '电话',
    2: '邮件',
    3: '短信',
    4: '微信小程序消息',
    5: '微信公众号消息'
  }
  return map[value]
}

// 业务来源映射函数
const mapsourceBusiness = (value: number): string => {
  const map: { [key: number]: string } = {
    1: 'AI消费助手',
    2: '客服台',
    3: '电话',
    4: '其他',
  }
  return map[value]
}

// 性别映射函数
const mapuserGender = (value: number): string => {
  const map: { [key: number]: string } = {
    1: '男',
    2: '女',
  }
  return map[value]
}

const mapActualFeedbackChannel = (value: string): string => {
  const map: { [key: string]: string } = {
    '1': '电话',
    '2': '邮件',
    '3': '短信',
    '4': '微信小程序消息',
    '5': '微信公众号消息'
  }
  
  // 处理多选情况，如果是逗号分隔的字符串，拆分并映射每个值
  if (value ) {
    if(value.length>1 && value.includes(',')){
      return value.split(',').map(v => map[v] || '未知').join('、')
    }else{
      return map[value]
    }
  }
  
  return map[value] || '未知'
}

// 映射操作节点
const mapOperationNode = (value: number): string => {
  const map: { [key: number]: string } = {
    0: '主动认领工单',
    1: '处理工单',
    2: '转出工单',
    3: '工单转入',
    4: '放弃处理工单'
  }
  return map[value] || '未知操作'
}

// 定义API返回的数据类型
interface ApiResponse<T = any> {
  code: number;
  data: T;
  message: string;
}

// 定义返回数据的接口
interface ResData {
  createTime: string;
  sourceBusiness: number;
  complaintType: string;
  urgencyLevel: string;
  handleResult: string;
  userTitle: string;
  userGender: number;
  supportFeedbackChannels: number;
  supportFeedbackContact: string;
  remark: string;
  attachment: string[];
  userNickname: string;
  userId: string;
  uuid: string;
  userPhone: string;
  userRegisterDate: string;
  userRegisterProject: string;
  userEmail: string;
  membershipCardNo: string;
  membershipCardLevel: string;
  description: string;
  userFillGender: number;
  creationDuration: string;
  isAlternativeContactUsed: boolean;
  actualFeedbackChannel: string;
  actualFeedbackContact: string;
  feedBackAttachments: string[];
  archiveAttachments: string[];
  workOrderHandleRecordList: any[];
  recordData?: any[];
}

interface UploadSetting {
  fileList: any[];
  size: number;
  accept: string;
  tip: string;
  fileType: number;
  listType: string;
  autoUpload: boolean;
  limit: number;
  isSquare: boolean;
  showMain: boolean;
  drag: boolean;
}

const formRef = ref<InstanceType<typeof ElForm>>()
const detailData = ref<Record<string, any>>({})
const wOrderDetailArray = ref<any[]>([])
const wOrderUserInfoArray = ref<any[]>([])

// Tab相关数据 - 改为计算属性
const tabList = computed(() => {
  if (showRecord.value) {
    // 当showRecord为true时，只有workerstatus为2才显示"处理工单"tab
    if (workerstatus.value == 2) {
      return [
        { label: '处理工单', value: 'process' },
        { label: '工单处理记录', value: 'record' },
        { label: '用户信息查询', value: 'userInfo' },
      ]
    } else {
      return [
        { label: '工单处理记录', value: 'record' },
        { label: '用户信息查询', value: 'userInfo' },
      ]
    }
  } else {
    // 当showRecord为false时，显示所有tab
    return [
      { label: '处理工单', value: 'process' },
      { label: '工单处理记录', value: 'record' },
      { label: '用户信息查询', value: 'userInfo' },
    ]
  }
})

// 根据 showRecord 和 workerstatus 设置初始 tab
watch([showRecord, workerstatus], ([showRecordValue, workerstatusValue]) => {
  if (showRecordValue) {
    if (workerstatusValue == 2) {
      // 如果是工单状态为2，可以显示处理工单tab，但默认显示记录tab
      activeTabName.value = 'record'
    } else {
      // 如果工单状态不为2，只能显示记录tab
      activeTabName.value = 'record'
    }
  }
}, { immediate: true })

interface ProcessForm {
  handlingType: string;
  handleResult: string;
  userSelectedPhone: string;
  contactInfo: string;
  isAlternativeContactUsed: boolean;
  actualFeedbackChannel: string;
  actualFeedbackContact: string; // 添加这个属性
  feedBackAttachments: any[];
  archiveAttachments: any[];
  feedBackAttachmentsNew: { name: string; url: string }[];
  archiveAttachmentsNew: { name: string; url: string }[];
  supportFeedbackChannels: string;
  supportFeedbackContact: string;
  forwarderId?: string;
  forwarderAccount?: string;
  forwarderName?: string;
  forwardingInstructions?: string;
  releaseInstructions?: string;
  creationDuration?: string;
  updateComplaintType: boolean;
  complaintTypeId?: string;
  complaintType?: string;
  userTitle: string;
  userFillGender: string | number;
}

const processForm = reactive<ProcessForm>({
  handlingType: '1',
  handleResult: '',
  userSelectedPhone: '',
  contactInfo: '',
  isAlternativeContactUsed: false,
  actualFeedbackChannel: '',
  actualFeedbackContact: '', // 添加这个属性
  feedBackAttachments: [],
  archiveAttachments: [],
  feedBackAttachmentsNew: [],
  archiveAttachmentsNew: [],
  supportFeedbackChannels: '',
  supportFeedbackContact: '',
  forwarderId: '',
  forwarderAccount: '',
  forwarderName: '',
  forwardingInstructions: '',
  releaseInstructions: '',
  updateComplaintType: false,
  complaintTypeId: '',
  complaintType: '',
  userTitle: '',
  userFillGender: '',
  creationDuration: ''
})

// 向用户反馈附件
const handleFeedbackAttachmentChange = (fileList: any[]) => {
  let arr = fileList.map(file => file.url);
  processForm.feedBackAttachmentsNew = fileList.map(file => ({
    name: file.name,
    url: file.url
  }));
  processForm.feedBackAttachments = arr;
  feedbackUploadSetting.fileList = fileList;
}
const recorddata = ref([])

// 初始化数据
onMounted(async () => {
  getDetailData()
  getUserListByMid()
  getquestionTypeData()
})

const getquestionTypeData = async () => {
  try {
    const resData = await getCustomerComplaintApi({ mallId: mallID.value })
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data : {}
      questionTypeList.value = result
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取问题类型数据失败:', error)
    ElMessage.error('获取问题类型数据失败，请刷新页面重试')
  }
}

// 处理问题类型选择变化
const handleComplaintTypeChange = (value: string) => {
  const selectedType = questionTypeList.value.find(item => item.customerComplainConfigId === value)
  if (selectedType) {
    processForm.complaintType = selectedType.customerComplaintType
  } else {
    processForm.complaintType = ''
  }
}

// 添加 ref 来控制反馈方式选项的显示
const showPhoneOption = ref(false)
const showEmailOption = ref(false)
const showSmsOption = ref(false)
// 获取详情数据
const getDetailData = async () => {
  try {
    const id = route.query.id
    const res = await getByIdApi({workOrderId:id}) as ResData
    if (res.bizCode === 1) {
      detailData.value = res?.data ? res.data : {}
      let resData = res?.data
      processForm.supportFeedbackChannels = resData?.supportFeedbackChannels? resData?.supportFeedbackChannels.toString():''
      processForm.supportFeedbackContact = resData.supportFeedbackContact || ''
      processForm.creationDuration = resData.creationDuration || ''
      processForm.handleResult = resData.handleResult || ''
      processForm.isAlternativeContactUsed = resData.isAlternativeContactUsed
      processForm.actualFeedbackChannel = resData.actualFeedbackChannel || ''
      processForm.actualFeedbackContact = resData.actualFeedbackContact || ''
      processForm.feedBackAttachments = resData.feedBackAttachments || []
      processForm.archiveAttachments = resData.archiveAttachments || []
      
      // 处理 feedBackAttachmentsNew
      processForm.feedBackAttachmentsNew = processForm.feedBackAttachments.map(url => {
        const name = url.split('/').pop().split('.')[0]
        return { url, name }
      })

      // 处理 archiveAttachmentsNew
      processForm.archiveAttachmentsNew = processForm.archiveAttachments.map(url => {
        const name = url.split('/').pop().split('.')[0]
        return { url, name }
      })
      
      // 如果有实际反馈方式，将其转换为多选数组
      if (resData.actualFeedbackChannel) {
        // 将逗号分隔的字符串转换为数组
        if(resData.actualFeedbackChannel.length>1){
          selectedFeedbackChannels.value = resData.actualFeedbackChannel.split(',')
        }else{
          selectedFeedbackChannels.value = resData.actualFeedbackChannel
        }
      } else {
        selectedFeedbackChannels.value = []
      }

      // 更新上传组件的文件列表
      feedbackUploadSetting.fileList = processForm.feedBackAttachmentsNew
      archiveUploadSetting.fileList = processForm.archiveAttachmentsNew
      if(resData?.workOrderHandleRecordList){
        const mappedData = resData.workOrderHandleRecordList.map((item) => ({
          ...item,
          operationNode: mapOperationNode(item.operationNode)
        }))
        recorddata.value = mappedData
      } else {
        recorddata.value = [] 
      }

      // 设置反馈方式选项
      const supportFeedbackChannels = resData?.supportFeedbackChannels?resData?.supportFeedbackChannels.toString():''
      if (resData.isAlternativeContactUsed) {
        // 如果使用了其他方式联系用户，在编辑模式下允许所有选项
        showPhoneOption.value = true
        showEmailOption.value = true
        showSmsOption.value = true
      } else {
        // 如果没有使用其他方式，根据 supportFeedbackChannels 设置选项
        showPhoneOption.value = supportFeedbackChannels === '1' || supportFeedbackChannels === '0'
        showEmailOption.value = supportFeedbackChannels === '2' || supportFeedbackChannels === '0'
        showSmsOption.value = supportFeedbackChannels === '3' || supportFeedbackChannels === '0'
      }
      processForm.supportFeedbackChannels = mapSupportFeedbackChannels(resData.supportFeedbackChannels)
      
      // 处理工单详情数据
      wOrderDetailArray.value = detailTemplate.map(item => {
        let value = '-'
        let count = 0
        switch (item.name) {
          case '工单创建时间：':
            value = formatDateTime(resData.createTime)
            break
          case '业务来源：':
            value = mapsourceBusiness(resData.sourceBusiness)
            break
          case '问题类型：':
            value = resData.complaintType || '-'
            break
          case '紧急程度：':
            value = resData.urgencyLevel || '-'
            break
          case '用户问题描述：':
            value = resData.description || '-'
            break
          case '用户称呼：':
            value = resData.userTitle || '-'
            break
          case '用户性别：':
            value = mapuserGender(resData.userFillGender)
            break
          case '用户接受反馈方式：':
            value = mapSupportFeedbackChannels(resData.supportFeedbackChannels)
            break
          case '反馈方式联系信息：':
            value = resData.supportFeedbackContact || '-'
            break
          case '备注：':
            value = resData.remark || '-'
            break
          case '附件：':
            count = resData.attachment ? resData.attachment.length : 0
            value = resData.attachment ? resData.attachment.join(', ') : '-'
            break
        }
        return { ...item, value, count }
      })

      // 处理用户信息数据
      wOrderUserInfoArray.value = userInfoTemplate.map(item => {
        let value = '-'
        switch (item.name) {
          case '用户昵称：':
            value = resData.userNickName || '-'
            break
          case '用户性别：':
            value = mapuserGender(resData.userGender)
            break
          case '用户ID：':
            value = resData.userId || '-'
            break
          case '游客ID：':
            value = resData.uuid || '-'
            break
          case '用户手机号：':
            value = resData.userPhone || '-'
            break
          case '用户注册日期：':
            value = formatDateTime(resData.userRegistrationTime)
            break
          case '用户注册项目：':
            value = resData.userRegistrationProject || '-'
            break
          case '系统内用户邮箱：':
            value = resData.userEmail || '-'
            break
          case '会员卡号：':
            value = resData.membershipCardNo || '-'
            break
          case '会员卡等级：':
            value = resData.membershipCardLevel || '-'
            break
        }
        return { ...item, value }
      })
    } else {
      throw new Error('API请求失败')
    }
  } catch (error) {
    console.error('获取详情数据失败:', error)
    ElMessage.error('加载数据失败，请刷新页面重试')
  }
}

const userListData = ref<any[]>([])
// 获取用户列表数据
const getUserListByMid = async () => {
  try {
    const resData = await getUserListByMidApi({
      mallId: mallID.value,
    })
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data : {}
      userListData.value = result
    } else {
      throw new Error('API请求失败')
    }
  } catch (error){
    console.error('获取用户列表数据失败:', error)
    ElMessage.error('加载用户列表失败，请刷新页面重试')
  }
}

// 处理转交人选择变化
const handleForwarderChange = (value: string) => {
  const selectedUser = userListData.value.find(user => user.id === value);
  if (selectedUser) {
    processForm.forwarderId = selectedUser.id;
    processForm.forwarderAccount = selectedUser.name;
    processForm.forwarderName = selectedUser.realName;
  } else {
    processForm.forwarderId = '';
    processForm.forwarderAccount = '';
    processForm.forwarderName = '';
  }
}

// 提交处理工单表单
const submitProcessForm = () => {
  if (!formRef.value) {
    ElMessage.error('表单引用不存在，请刷新页面重试')
    return
  }
  // 手动验证表单
  let isValid = true
  let errorMessage = ''
  // 根据处理方式验证不同的字段
  if (processForm.handlingType === '1') {
    if (!processForm.handleResult) {
      isValid = false
      errorMessage = '请输入处理结果描述'
    } else if (processForm.isAlternativeContactUsed) {
      // 当使用其他方式联系用户时
      if (processForm.actualFeedbackChannel.length==0){
        isValid = false
        errorMessage = '请选择实际反馈方式'
      }else{
        if (processForm.actualFeedbackChannel !== '1' && !processForm.actualFeedbackContact) {
          isValid = false
          errorMessage = '请输入实际反馈方式联系信息'
        }
      }
    }
  } else if (processForm.handlingType === '2') {
    if (!processForm.forwarderAccount) {
      isValid = false
      errorMessage = '请选择转交人账号'
    } else if (!processForm.forwardingInstructions) {
      isValid = false
      errorMessage = '请填写转交说明'
    }
  } else if (processForm.handlingType === '3') {
    if (!processForm.releaseInstructions) {
      isValid = false
      errorMessage = '请填写释放说明'
    }
  }

  if (!isValid) {
    ElMessage.error(errorMessage)
    return
  }
  
  // 创建提交数据的副本，避免直接修改原始表单数据
  let postdata = {
    ...processForm,
    workOrderId: route.query.id,
    archiveAttachments: processForm.archiveAttachments.map(item => item.url || item),
    feedBackAttachments: processForm.feedBackAttachments.map(item => item.url || item),
    actualFeedbackChannel: processForm.isAlternativeContactUsed ? selectedFeedbackChannels.value : '' // 将选中的反馈方式赋值给 actualFeedbackChannel
  }
  submitApi(postdata)
}

// 提交
const submitApi = async (data) => {
  try {
    const resData = await workOrderhandleApi(data)
    if (resData.bizCode==1) {
      ElMessage({
        message: '工单处理成功',
        type: 'success',
      })
      //回到客诉列表页
      router.push({
        path: '/a/console/assistant/worklist',
        query:{
          mallID:mallID.value
        }
      })
    } else {
      ElMessage.error(resData.msg)
    }
  } catch (error){
    console.error('获取用户列表数据失败:', error)
    ElMessage.error('加载用户列表失败，请刷新页面重试')
  }
}


// API响应类型
interface ApiResponse<T> {
  bizCode: number;
  data: T;
  msg: string;
}

interface ApiSearchResponse extends ApiResponse<UserInfo> {}

interface ApiTransactionResponse extends ApiResponse<{
  list: Transaction[];
}> {}

// ResData 类型
interface ResData extends ApiResponse<any> {}

// 监听路由变化
watch(() => route.query.id, (newId) => {
  if (newId) {
    getDetailData()
  }
})

// 监听处理方式变化，重置表单验证和清除其他处理方式的表单内容
watch(() => processForm.handlingType, (newValue, oldValue) => {
  // 清除其他处理方式的表单内容
  if (newValue !== '1') {
    processForm.handleResult = ''
    processForm.isAlternativeContactUsed = false
    processForm.actualFeedbackChannel = ''
    processForm.feedBackAttachments = []
    processForm.archiveAttachments = []
  }
  if (newValue !== '2') {
    processForm.forwarderId = ''
    processForm.forwarderAccount = ''
    processForm.forwarderName = ''
    processForm.forwardingInstructions = ''
  }
  if (newValue !== '3') {
    processForm.releaseInstructions = ''
  }
})

</script>

<style lang="scss" scoped>
.mg-container-box {
  display: flex;
  justify-content: space-between;
  margin: 20px 0 0 20px;
  .left {
    width: 292px;
  }
  .right {
    width:calc(100% - 350px);
    .jt-page{
      overflow-y:auto;
    }
  }
  .content {
    .title {
      font-family: PingFangSC-Medium;
      font-size: 14px;
      color: #303133;
      text-align: left;
      line-height: 22px;
      font-weight: 500;
    }
    .list {
      .list-li {
        display: flex;
        align-items: center;
        font-family: PingFangSC-Regular;
        font-size: 12px;
        color: #606266;
        text-align: left;
        line-height: 20px;
        font-weight: 400;
        margin-bottom: 4px;
        &:first-child {
          margin-top: 10px;
        }
      }
    }
  }

  .process-form {
    .el-form-item {
      margin-bottom: 20px;
    }

    .el-form-item--custom {
      .el-form-item--help {
        margin-top: 5px;
        color: #909399;
      }
    }
  }

  .record-form {
    .el-table {
      margin-bottom: 20px;
    }
  }
}

.upload-container {
  display: flex;
  flex-direction: column;
  
  .limit-tip {
    margin-top: 8px;
    font-size: 12px;
    color: #909399;
  }
  
  // 查看模式下的样式
  &.view-mode {
    :deep(.el-upload) {
      display: none !important;
    }
    
    :deep(.el-upload-list__item-actions) {
      .el-upload-list__item-delete {
        display: none !important;
      }
    }
  }
}
.flexcolumn{
  display:flex;
  flex-direction:column;
}
.list-li{align-items: flex-start!important;}
.list-left{
  flex-shrink: 0;
}
.delete-btn{
  margin-left:10px;
}
.dis_flexcolumn{
  display:flex;
  flex-direction:column;
}
.marl10{margin-left:10px;}
.w-320{width:320px;}
.w-150{width:150px;}
.search-content{
  display:flex;
  align-items:center;
  .clear-button{
    margin-left:20px;
  }
}
.userhd{
  margin-bottom:20px;
  font-size:20px;
}
.user-info{
  margin-top:20px;
}
.formtit{
  font-size:18px;
  margin-bottom:10px;
  margin-top:40px;
}
.formresult{
  display:flex;
  align-content:center;
  .formresult-item{
    flex:1;
    padding:0 20px;
    &:not(:last-child){
      border-right:1px solid #ebeef5;
    }
    .ftit{
      margin-bottom:10px;
    }
    .fbar{
      display:flex;
      align-items:center;
      justify-content:space-between;
      color:#666;
      font-size:14px;
      line-height:26px;
      .avatar{
        width:50px;
        height:50px;
        border-radius:100%;
      }
    }
  }
}
.operateresult{
  display:flex;
  align-items:center;
  justify-content:space-between;
  .oitem{
    padding:10px;
    border:1px solid #ebeef5;
    flex:1;
    .el-button{margin-bottom:10px;}
  }
}

.bcontent{
  display:flex;
  flex-wrap:wrap;
  justify-content: space-between;
  margin-bottom:20px;
  .bitem{
    width:50%;
    font-size:14px;
    color:#666;
    display:flex;
    white-space:nowrap;
    line-height:28px;
    .blabel{
      margin-right:40px;
    }
  }
}
.marb20{
  margin-bottom:20px;
}
</style>

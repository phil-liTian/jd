<template>
  <el-container v-if="pageStatus">
    <el-aside width="300px" style="background: #fff; padding: 12px 4px 12px 12px; margin: 12px 0 0 12px; display: flex; flex-direction: column; height: calc(100vh - 24px)">
      <el-row justify="start" align="middle">
        <el-col :span="12" style="white-space: nowrap; display: flex; align-items: center">
          <div :class="['dot', { red: statusObj.desc.value !== 1 }]" />
          <el-dropdown @command="handleCommand">
            <el-row justify="start">
              {{ statusObj.desc.label }}<el-icon class="el-icon--right"><arrow-down /></el-icon>
            </el-row>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item v-for="item in statusObj.options" :key="item.value" :command="item">
                  <template #default>
                    <el-row justify="start">
                      <div :class="['dot', { red: item.value !== 1 }]" style="margin-top: 8px" />
                      {{ item.label }}
                    </el-row>
                  </template>
                </el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </el-col>
        <el-col :span="12" style="display: flex; align-items: center">
          <el-text type="info">消息提醒：</el-text><el-switch v-model="tipsOpened" @change="tipsOpenedHandler">是否开启声音提示</el-switch>
        </el-col>
      </el-row>
      <el-row style="margin: 12px 0">
        <el-button link :type="currentStatus === 'online' ? 'primary' : 'default'" @click="handlerCurrentStatus('online')">当前接待</el-button>
        <el-button link :type="currentStatus === 'history' ? 'primary' : 'default'" @click="handlerCurrentStatus('history')">完成接待</el-button>
      </el-row>
      <div style="margin-top: 12px; overflow-y: auto; flex: 1">
        <template v-if="chats.length">
          <div v-for="(chat, index) in chats" :key="index" class="chat-item" :class="{ active: index === activeChatObj.index }" @click="selectChat(index, true)">
            <div class="chat-avatar">
              <div v-if="(chat.unreadCount || 0) > 0" class="unread-badge" />
              <!-- <el-badge :value="999" :max="99" :offset="[-20, 0]" :show-zero="false"> -->
              <el-avatar shape="square" :src="chat.avatar" :size="40" />
              <!-- <img :src="chat.avatar" style="width: 40px; height: 40px" alt="" /> -->
              <!-- </el-badge> -->
            </div>
            <div class="chat-info">
              <div class="chat-name">
                <div class="chat-name_l">
                  <span v-if="chat.isNew === 1" class="chat-status-tag">[新进]</span>
                  <div class="chat-name_n">{{ chat.name }}</div>
                  <el-text line-clamp="1" truncated class="chat-tag" size="small" :type="chat.tagType">@{{ chat.tag }}</el-text>
                </div>
                <div class="chat-time">{{ chat.time }}</div>
              </div>
              <div class="chat-message">
                <span v-if="chat.timeoutFlag === 1" class="chat-status-tag">[超时未回复]</span>
                {{ stripHtml(chat.lastMessage) }}
              </div>
            </div>
          </div>
        </template>
        <el-empty v-else image="https://i1.mallcoo.cn/sp_mall/8a51r7c1-60cd-44fc-bbf0-59684d737ecf.png" description="暂无会话中用户" />
      </div>
    </el-aside>
    <el-main v-if="messages.length" style="display: flex; flex-direction: column; height: calc(100vh); padding: 0; overflow: hidden">
      <el-container style="margin: 12px 0; background: #f4f4f4; flex: 1; height: 100%; overflow: hidden">
        <el-header style="flex: 0 0 70px">
          <template #default>
            <div class="header-box">
              <div class="name-box">
                <div class="name-box_name">{{ activeChatObj.data.name }}</div>
                <el-text line-clamp="1" truncated size="small" :type="activeChatObj.data.tagType">@{{ activeChatObj.data.tag }}</el-text>
              </div>
              <el-button v-if="activeChatObj.data.status" style="margin-left: auto" icon="RefreshRight" @click="transferHandler">转接</el-button>
              <el-button v-if="activeChatObj.data.status" style="margin-left: auto" icon="SwitchButton" @click="chatOverHandler">结束会话</el-button>
            </div>
            <el-divider />
          </template>
        </el-header>
        <el-main style="flex: 1; overflow: hidden; min-height: 0; padding: 0">
          <el-scrollbar ref="scrollbarRef" @scroll="scrollHandler" style="height: 100%">
            <div class="chat-content">
              <div class="chat-messages">
                <div v-for="(message, index) in messages" :key="index" :class="['message', message?.type]">
                  <span v-if="message?.type != 'jieru'" class="message-time">{{ message?.name }} {{ message?.time }}</span>
                  <div class="message-content" @click.prevent="handleClick">
                    <div v-if="message?.type != 'jieru'" v-html="message?.content1" />
                    <div class="tips-content" v-else v-html="message.content1"></div>
                  </div>
                </div>
              </div>
            </div>
          </el-scrollbar>
        </el-main>
        <el-footer style="flex: 0 0 120px; padding: 0">
          <el-row style="position: relative">
            <el-input :disabled="activeChatObj.data.status === 0" v-model="inputMessage" type="textarea" :rows="5" placeholder="请输入消息" class="textarea_font_color" @keyup.enter="sendMessage" />
            <div style="position: absolute; left: 12px; bottom: 12px; z-index: 100">
              <el-upload
                ref="uploadRef"
                :disabled="activeChatObj.data.status === 0 || uploadLoading"
                :show-file-list="false"
                :before-upload="beforeImageUpload"
                :http-request="handleImageUpload"
                accept="image/*"
                style="display: inline-block; margin-right: 8px"
              >
                <el-button :disabled="activeChatObj.data.status === 0 || uploadLoading" :loading="uploadLoading" type="text" style="padding: 4px">
                  <el-icon :size="20" v-if="!uploadLoading">
                    <PictureFilled />
                  </el-icon>
                </el-button>
              </el-upload>
            </div>
            <div style="position: absolute; left: 42px; bottom: 12px; z-index: 100">
              <el-upload
                ref="uploadRef"
                :disabled="activeChatObj.data.status === 0 || uploadLoading"
                :show-file-list="false"
                :before-upload="beforefileUpload"
                :http-request="handlefileUpload"
                accept="video/*"
                style="display: inline-block; margin-right: 8px"
              >
                <el-button :disabled="activeChatObj.data.status === 0 || uploadLoading" :loading="uploadLoading" type="text" style="padding: 4px">
                  <el-icon :size="20" v-if="!uploadLoading"><FolderOpened /></el-icon>
                </el-button>
              </el-upload>
            </div>
            <el-button :disabled="activeChatObj.data.status === 0" style="margin-left: auto; margin-top: -44px; margin-right: 12px; z-index: 100" type="primary" @click="sendMessage">发送</el-button>
          </el-row>
        </el-footer>
      </el-container>
    </el-main>
    <el-main v-else style="display: flex; flex-direction: column; height: calc(100vh - 24px); padding: 0">
      <el-empty image="https://i1.mallcoo.cn/sp_mall/8a51r7c1-60cd-44fc-bbf0-59684d737ecf.png" description="暂无咨询内容" />
    </el-main>
    <!-- </el-main> -->
    <el-aside width="500px" style="background: #fff; border-radius: 4px; margin: 12px 0">
      <div class="tool_list">
        <div :class="['tool_li', rightStatus == 0 ? 'active' : '']" @click="changeRightStatus(0)">用户信息</div>
        <div :class="['tool_li', rightStatus == 1 ? 'active' : '']" @click="changeRightStatus(1)">工单</div>
      </div>
      <userInfo v-if="rightStatus == 0" :mp-user-id="activeChatObj.data?.userId" />
      <div :style="[rightStatus != 1 ? 'display: none' : '']">
        <work-order-list v-model:utype="activeChatObj.data.userType" v-model:uvalue="activeChatObj.data.listId" v-model:pageType="pageType" />
      </div>
    </el-aside>
  </el-container>
  <el-image-viewer v-if="previewState.visible" :url-list="previewState.urlList" :initial-index="0" @close="previewState.visible = false" teleported />
  <transfer v-model:show="transferShow" :userId="userId" />
</template>

<script lang="ts" setup>
import store from '@/store'
import dayjs from 'dayjs'
import userInfo from './userInfo.vue'
import transfer from './transfer.vue'
import * as Showdown from 'showdown'
import { uploadSuccess, uploadFile } from '@/utils/img'
import { getFileTypeByUrl, isVideoFile } from '@/utils/common'

const converter = new Showdown.Converter()
const route = useRoute()
const timerGet = ref<any>(null)
const messageTimer = ref<any>(null)
const pageType = ref('chat')
const tipsOpened = ref(false)
let rightStatus = ref(0)
const previewState = ref<{ visible: Boolean; urlList: String[] }>({
  visible: false,
  urlList: [],
})
const statusObj = ref({
  status: 0,
  desc: {
    label: '停止接待',
    value: 0,
  },
  options: [
    {
      label: '在线',
      value: 1,
    },
    {
      label: '暂停接待',
      value: 2,
    },
    {
      label: '停止接待',
      value: 0,
    },
  ],
})
const isOver = ref(false) //c端结束会话后用户不在默认选择第一个
const currentStatus = ref('online') //'history'
const firstGet = ref(true)
const scrollbarRef = ref<any>()
// 监听窗口大小变化
const inputMessage = ref('')
const activeChatObj = ref({
  index: 0,
  activeId: '',
  data: {
    conversationId: '',
    userId: '',
    userType: '',
    uuid: '',
    sessionId: '',
    mallId: '',
    status: -1,
    name: '',
    tag: '',
    tagType: 'success',
  },
  lastId: '',
})
const loadingToBottom = ref(true) //上啦加载的时候不用滑动到底部
const chats = ref<any>([])
const messages = ref<any>([])
const audio = ref<any>(null)
const audioInitialized = ref<any>(false)
const uploadRef = ref<any>(null)
const uploadLoading = ref<boolean>(false)
const transferShow = ref(false)
const userId = ref<number | string>(0)
const changeRightStatus = (type: number) => {
  rightStatus.value = type
}
let handleClick = (event: MouseEvent) => {
  const target = event.target as HTMLElement
  if (target.tagName !== 'SUMMARY' && target.tagName != 'INPUT') {
    event.preventDefault()
  }
  console.log(target.tagName)
  if (target.tagName === 'A') {
    // 处理 a 标签的点击事件
    const anchor = target as HTMLAnchorElement
    console.log('A tag clicked:', anchor.href)
    // 在这里可以执行你想要的操作
    handleAnchorClick(anchor.href, anchor.innerText)
  } else if (target.tagName === 'IMG') {
    const img = target as HTMLImageElement
    console.log('A tag clicked:', img.src)
    // showImage(img.src, 0);
    previewState.value.visible = true
    previewState.value.urlList = [img.src]
  }
}
const transferHandler = () => {
  userId.value = activeChatObj.value.data.userId
  transferShow.value = true
}
// 判断URL是链接还是资源链接
const isResourceUrl = (url: string): boolean => {
  // 资源文件扩展名列表
  const resourceExtensions = [
    // 图片格式
    '.jpg',
    '.jpeg',
    '.png',
    '.gif',
    '.bmp',
    '.webp',
    '.svg',
    '.ico',
    '.tiff',
    // 视频格式
    '.mp4',
    '.avi',
    '.mov',
    '.wmv',
    '.flv',
    '.webm',
    '.mkv',
    '.m4v',
    '.3gp',
    // 音频格式
    '.mp3',
    '.wav',
    '.flac',
    '.aac',
    '.ogg',
    '.wma',
    '.m4a',
    // 文档格式
    '.pdf',
    '.doc',
    '.docx',
    '.xls',
    '.xlsx',
    '.ppt',
    '.pptx',
    '.txt',
    // 压缩包格式
    '.zip',
    '.rar',
    '.7z',
    '.tar',
    '.gz',
    // 其他资源
    '.css',
    '.js',
    '.json',
    '.xml',
    '.csv',
  ]

  try {
    const urlObj = new URL(url)
    const pathname = urlObj.pathname.toLowerCase()

    // 检查文件扩展名
    return resourceExtensions.some((ext) => pathname.endsWith(ext))
  } catch (error) {
    // 如果URL格式不正确，通过简单的字符串匹配来判断
    const lowerUrl = url.toLowerCase()
    return resourceExtensions.some((ext) => lowerUrl.includes(ext))
  }
}
const handleAnchorClick = async (text: string, innerText: string = '附件') => {
  const telRegex = /^tel:(\d+)$/
  const match = text.trim().match(telRegex)
  // @ts-ignore
  let wx = window.wx
  if (match) {
    const phoneNumber = match[1] // 提取电话号码部分
    // 使用H5的tel协议拨打电话
    try {
      window.location.href = `tel:${phoneNumber}`
      console.log(`正在拨打电话: ${phoneNumber}`)
    } catch (error) {
      console.error('拨打电话失败:', error)
    }
  } else if (isResourceUrl(text)) {
    let res: any = await commonDownLoadAttachmentApi({ downloadUrl: text })
    const fileExtension = text.split('.').pop()?.toLowerCase()
    downloadExcel(res, innerText, fileExtension)
    ElMessage.success(`附件下载成功`)
  }
}
/**
 * 上传图片前的验证
 */
const beforeImageUpload = (file: File) => {
  const isImage = file.type.startsWith('image/')
  const isLt10M = file.size / 1024 / 1024 < 10

  if (!isImage) {
    ElMessage.error('只能上传图片文件!')
    return false
  }
  if (!isLt10M) {
    ElMessage.error('请上传低于10MB的图片！')
    return false
  }
  return true
}

/**
 * 处理图片上传
 */
const handleImageUpload = async (options: any) => {
  const { file } = options
  console.log(file)

  uploadLoading.value = true
  try {
    let res = await uploadSuccess(options, {})
    sendUnifiedFileMessage(res.fullPath, file.name, 'image')
  } catch (error) {
    console.error('图片上传失败:', error)
    ElMessage.error('图片上传失败，请重试')
  } finally {
    uploadLoading.value = false
  }
}
/**
 * 上传文件前的验证
 */
const beforefileUpload = (file: File) => {
  const isLt10M = file.size / 1024 / 1024 < 10

  if (!isLt10M) {
    ElMessage.error('请上传低于10MB的文件！')
    return false
  }
  return true
}

/**
 * 处理文件上传
 */
const handlefileUpload = async (options: any) => {
  const { file } = options
  console.log(file)

  uploadLoading.value = true
  try {
    let res = await uploadFile(options)

    // 根据文件类型判断处理方式
    const fileType = getFileTypeByUrl(file.name)
    const isVideo = isVideoFile(file.name)

    console.log('文件类型:', fileType)
    console.log('是否为视频:', isVideo)

    // 根据文件类型发送不同类型的消息
    // 统一发送文件消息
    sendUnifiedFileMessage(res.fullPath, file.name, fileType)
  } catch (error) {
    console.error('文件上传失败:', error)
    ElMessage.error('文件上传失败，请重试')
  } finally {
    uploadLoading.value = false
  }
}

/**
 * 统一发送文件消息（支持图片、视频、音频、文档等）
 */
const sendUnifiedFileMessage = async (fileUrl: string, fileName: string, fileType: string) => {
  const { conversationId, userId, userType, uuid, sessionId, mallId } = activeChatObj.value.data as any

  // 根据文件类型构造不同的消息内容和类型
  let content = ''
  let contentMulti = fileUrl
  let contentType = 1300 // 默认文件类型
  let successMessage = '文件发送成功'

  switch (fileType) {
    case 'image':
      content = `<img src="${fileUrl}" alt="${fileName}"  />`
      contentType = 1300 // 图片类型
      successMessage = '图片发送成功'
      break
    case 'video':
      content = `<video src="${fileUrl}" controls style="max-width: 300px; max-height: 300px;" title="${fileName}">您的浏览器不支持视频播放</video>`
      contentType = 1302 // 视频类型
      successMessage = '视频发送成功'
      break
    case 'audio':
      content = `<audio src="${fileUrl}" controls title="${fileName}">您的浏览器不支持音频播放</audio>`
      contentType = 4 // 音频类型
      successMessage = '音频发送成功'
      break
    default:
      // 其他文件类型显示为下载链接
      content = `<a href="${fileUrl}" download="${fileName}" style="color: #409EFF;">📎 ${fileName}</a>`
      contentType = 1301 // 文件类型
      successMessage = '文件发送成功'
      break
  }

  try {
    const res: any = await chatworkWorkbenchsendMessageToUserAPI({
      content: content,
      contentMulti: contentMulti,
      conversationId: conversationId,
      contentType: contentType,
      mallId: mallId,
      userId: userId,
      userType: userType,
      uuid: uuid,
      sessionId,
      MallID: mallId,
    })

    if (res.d?.bizCode === 1) {
      ElMessage.success(successMessage)
      messages.value = messages.value.concat([
        {
          id: 0,
          messageId: null,
          sendTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
          messageType: null,
          contentType: contentType,
          content1: content,
          uuid,
          userId: userId,
          cardNo: '',
          nickName: store.getters.userInfo.nickName,
          userType: 1,
          conversationId: conversationId,
          query: null,
          createTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
          from: userId,
          fromType: '3',
          type: 'user',
          time: dayjs().format('YYYY-MM-DD HH:mm:ss'),
          name: store.getters.userInfo.nickName,
        },
      ])
      getCurrentMessage()
    } else {
      ElMessage.error(res.d?.msg || `${successMessage.replace('成功', '失败')}`)
    }
  } catch (error) {
    console.error(`发送${fileType === 'image' ? '图片' : fileType === 'video' ? '视频' : '文件'}消息失败:`, error)
    ElMessage.error(`${successMessage.replace('成功', '失败，请重试')}`)
  }
}

/**
 * 发送信息
 */
const formatContent = (content) => {
  try {
    // 先将内容进行HTML转义，防止XSS
    const escaped = content.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#039;')
    // 将换行符转换为 <br>
    return escaped.replace(/\n/g, '<br />')?.replace(/(<br\s*\/?>\s*)+$/i, '')
  } catch (error) {
    console.log(error)
    return content
  }
}
const sendMessage = async (event): Promise<void> => {
  if (event.key === 'Enter' && event.shiftKey) {
    return
  }
  if (inputMessage.value.trim() === '') {
    ElMessage.warning('请输入消息内容')
    return
  }
  const { conversationId, userId, userType, uuid, sessionId, mallId } = activeChatObj.value.data
  const res: any = await chatworkWorkbenchsendMessageToUserAPI({
    content: formatContent(inputMessage.value),
    conversationId: conversationId,
    contentType: 1,
    mallId: mallId,
    userId: userId,
    userType: userType,
    uuid: uuid,
    sessionId,
    MallID: mallId,
  })
  if (res.d?.bizCode === 1) {
    ElMessage.success('发送成功')
    let name = store.getters.userInfo.NickName ? `${store.getters.userInfo.Name}(${store.getters.userInfo.NickName})` : `${store.getters.userInfo.Name}`
    messages.value = messages.value.concat([
      {
        id: 0,
        messageId: null,
        sendTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
        messageType: null,
        contentType: 1,
        content1: formatContent(inputMessage.value),
        uuid,
        userId: userId,
        cardNo: '',
        nickName: name,
        userType: 1,
        conversationId: conversationId,
        query: null,
        createTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
        from: userId,
        fromType: '3',
        type: 'user',
        time: dayjs().format('YYYY-MM-DD HH:mm:ss'),
        name: name,
      },
    ])
    inputMessage.value = ''
    getCurrentMessage()
  } else {
    ElMessage.error(res.d?.msg || '发送失败')
  }
}
/**
 * 选中某个对话
 * @param index
 */
const selectChat = async (index: number, clear?: boolean): Promise<void> => {
  isOver.value = false
  activeChatObj.value.index = index
  activeChatObj.value.activeId = chats.value[index].sessionId
  activeChatObj.value.data = chats.value[index]
  if (currentStatus.value === 'history') {
    messages.value = []
    activeChatObj.value.lastId = ''
    getMoreMessage()
    return
  }
  closeGetTimer('message')
  if (clear) {
    messages.value = []
    activeChatObj.value.lastId = ''
  }
  firstGet.value = true
  if (firstGet.value) {
    getMoreMessage()
  } else {
    getCurrentMessage()
  }
}
const getCurrentMessage = async (firstData?: Array<any>): Promise<void> => {
  // let index = activeChatObj.value.index
  // activeChatObj.value.data = chats.value[index]
  // const chooseData = chats.value[index]
  const res: any = await chatWorkworkbenchGetUserMessagesCurrentAPI({
    mallId: activeChatObj.value.data.mallId,
    conversationId: activeChatObj.value.data.conversationId,
    userId: activeChatObj.value.data.userId,
    userType: activeChatObj.value.data.userType,
    uuid: activeChatObj.value.data.uuid,
    sessionId: activeChatObj.value.data.sessionId,
    lastId: '',
  })
  if (res?.d?.bizCode === 1 && res.d.data?.data?.length) {
    const result = res.d?.data

    let result1 = messageHandler(result.data)

    // result1 = result1.reverse()
    if (firstGet.value) {
      // 提取 messages 中所有 id的集合
      const idsInA = new Set(firstData.map((item) => item.id))
      // 过滤 result1，保留 id 不在 idsInA 中的对象
      const newB = result1.filter((item) => !idsInA.has(item.chatMessageId))
      messages.value = firstData.concat(newB)
    } else {
      messages.value = messages.value.concat(result1)
    }
  } else if (res?.d.bizCode === -2) {
    //人工客服主动结束后
    closeGetTimer('message')
    activeChatObj.value.data.status = 0
    activeChatObj.value.activeId = ''
    activeChatObj.value.index = -1
    isOver.value = true
    // activeChatObj.value.data = {}
    if (res.d.data?.data?.length) {
      let result = res.d?.data.data
      result = result.reverse()
      let result1 = messageHandler(result)
      messages.value = messages.value.concat(result1)
    }
  } else {
    if (firstGet.value) {
      messages.value = messages.value.concat(firstData)
    }
  }

  firstGet.value = false

  // 添加自动滚动逻辑
  // srollToCurrent()
  // if (firstGet.value) {

  // }
}
// 滑动获取更多信息
const getMoreMessage = async (): Promise<void> => {
  // let index = activeChatObj.value.index
  // activeChatObj.value.data = chats.value[index]
  // const chooseData = chats.value[index]
  const res: any = await chatWorkworkbenchGetUserMessagesAPI({
    mallId: activeChatObj.value.data.mallId,
    conversationId: activeChatObj.value.data.conversationId,
    userId: activeChatObj.value.data.userId,
    userType: activeChatObj.value.data.userType,
    uuid: activeChatObj.value.data.uuid,
    sessionId: activeChatObj.value.data.sessionId,
    lastId: activeChatObj.value.lastId,
  })
  if (res?.d?.bizCode === 1 && res.d.data?.data?.length) {
    const result = res.d?.data
    let result1 = messageHandler(result.data)
    result1 = result1.reverse()
    activeChatObj.value.lastId = result1[0]?.id
    if (firstGet.value) {
      getCurrentMessage(result1)
    } else {
      messages.value = result1.concat(messages.value)
      // scrollHandler()
    }
  }
}

const scrollHandler = ({ scrollTop }: { scrollTop: number }): void => {
  // 检查是否滚动到头部
  if (scrollTop === 0) {
    if (activeChatObj.value.lastId !== messages.value.id) {
      loadingToBottom.value = false
      getMoreMessage()
    }
  } else {
    loadingToBottom.value = true
  }
}
/**
 * 状态切换
 * @param command
 */
const handleCommand = async (command: { value: number; label: string }): Promise<void> => {
  // if (command.value === 0 && chats.value?.length > 0) {
  //   ElMessageBox({
  //     title: '提示',
  //     message: `当前有正在接待的用户，只有结束所有会话才能下线`,
  //     showCancelButton: false,
  //     confirmButtonText: '确定',
  //     type: 'warning',
  //   })
  //   return
  // }
  if (statusObj.value?.desc?.value === command.value) {
    return
  }
  ElMessageBox({
    title: '提示',
    message: `确定要切换状态为${command.label}吗？`,
    showCancelButton: true,
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then((Action: any) => {
    if (Action === 'confirm') {
      changeStatushandler(command)
    }
  })
}
// 状态切换调用接口
const changeStatushandler = async (command: { value: number; label: string; status?: number }): Promise<void> => {
  const res: any = await chatworkWorkbenchUpdateStatusAPI({
    mallId: route.query.mallID,
    status: command.value,
  })
  if (res?.d?.bizCode === 1) {
    if ([0, 2].includes(command.value)) {
      closeGetTimer('user')
    } else {
      openGetTimer('user')
    }
    ElMessage.success('状态切换成功')
    statusObj.value.desc = command
  } else {
    ElMessage.error('状态切换失败')
  }
}
// 状态切换
const handlerCurrentStatus = async (type: string) => {
  currentStatus.value = type
  chats.value = []
  activeChatObj.value.index = 0
  activeChatObj.value.data = {}
  activeChatObj.value.activeId = ''
  activeChatObj.value.lastId = ''
  messages.value = []
  if (type === 'online') {
    firstGet.value = true
    getUserList()
    openGetTimer()
  } else {
    closeGetTimer()
    const res: any = await chatWorkWorkbenchgetUserListAPI({
      mallId: route.query.mallID,
      status: type === 'online' ? 1 : 0,
    })
    if (res?.d?.bizCode === 1 && Array.isArray(res?.d?.data)) {
      const result = res.d.data
      chats.value = result.map((item: any) => {
        return {
          avatar: isNullOrEmpty(item.headImg) ? `${import.meta.env.VITE_pic}/sp_mall/8056rb2e-9985-4def-aad5-8fae53d18400.png` : formatImgUrl(item.headImg, 40, 40, 0, 100, 'png', 1),
          name: item.nickName,
          tag: item.userType == 0 ? '游客' : item.cardName,
          tagType: item.userType == 0 ? 'success' : 'warning',
          lastMessage: item.content,
          time: item.userSendTime || item.createTime,
          messages: [],
          listId: item.userType == 0 ? item.uuid : item.userId,
          ...item,
        }
      })
      let index = chats.value.findIndex((item: any) => item.sessionId === activeChatObj.value.activeId)
      index = index > -1 ? index : 0
      activeChatObj.value.index = index
      activeChatObj.value.data = chats.value[index]
      activeChatObj.value.activeId = chats.value[activeChatObj.value.index].sessionId
      getMoreMessage()
    }
  }
}
// 获取用户列表
const getUserList = async (): Promise<void> => {
  const res: any = await chatWorkWorkbenchgetUserListAPI({
    mallId: route.query.mallID,
    status: currentStatus.value === 'online' ? 1 : 0,
  })
  if (res?.d?.bizCode === 1 && res.d.data?.length) {
    const result = res.d.data
    if (result?.length > chats.value?.length) {
      //有新用户发来消息
      playNotification()
    } else {
      //查找新列表中的发送消息时间是否跟之前的一样如果不一样视为收到新消息
      let hasNewMessage = false
      result.forEach((item: any) => {
        chats.value.forEach((items: any) => {
          if (item.sessionId === items.sessionId && item.userSendTime !== items.userSendTime) {
            hasNewMessage = true
          }
        })
      })
      if (hasNewMessage) {
        playNotification()
      }
    }
    chats.value = result.map((item: any) => {
      return {
        avatar: isNullOrEmpty(item.headImg) ? `${import.meta.env.VITE_pic}/sp_mall/8056rb2e-9985-4def-aad5-8fae53d18400.png` : formatImgUrl(item.headImg, 40, 40, 0, 100, 'png', 1),
        name: item.nickName,
        tag: item.userType == 0 ? '游客' : item.cardName,
        tagType: item.userType == 0 ? 'success' : 'warning',
        lastMessage: item.content,
        time: timeHandler(item.userSendTime || item.createTime),
        messages: [],
        listId: item.userType == 0 ? item.uuid : item.userId,
        ...item,
      }
    })
    if (isOver.value) {
      return
    }
    let index = chats.value.findIndex((item: any) => item.sessionId === activeChatObj.value.activeId)
    if (index > -1) {
      activeChatObj.value.index = index
      activeChatObj.value.data = chats.value[index]
      activeChatObj.value.activeId = chats.value[activeChatObj.value.index].sessionId
      if (firstGet.value) {
        getMoreMessage()
      } else {
        getCurrentMessage()
      }
    } else {
      if (isNullOrEmpty(activeChatObj.value.activeId)) {
        let index = 0
        activeChatObj.value.index = index
        activeChatObj.value.data = chats.value[index]
        activeChatObj.value.activeId = chats.value[activeChatObj.value.index].sessionId
        if (firstGet.value) {
          getMoreMessage()
        } else {
          getCurrentMessage()
        }
      } else {
        //某个会话结束后调用获取消息
        openGetTimer('message')
      }
    }
  } else {
    if (!isNullOrEmpty(activeChatObj.value.activeId)) {
      openGetTimer('message')
      chats.value = []
    }
  }
}
const openGetTimer = (type = 'user'): void => {
  if (type === 'user') {
    chats.value = []
    if (timerGet.value != null) {
      return
    }
    timerGet.value = setInterval(() => {
      getUserList()
    }, 5000)
  } else {
    if (messageTimer.value != null) {
      return
    }
    messageTimer.value = setInterval(() => {
      getCurrentMessage()
    }, 5000)
  }
}

const closeGetTimer = (type = 'user'): void => {
  if (type === 'user') {
    if (timerGet.value !== null) {
      clearInterval(timerGet.value)
      timerGet.value = null
    }
  } else {
    if (messageTimer.value !== null) {
      clearInterval(messageTimer.value)
      messageTimer.value = null
    }
  }
}
onUnmounted(() => {
  closeGetTimer('user')
  closeGetTimer('message')
})

onMounted(() => {
  //获取用户状态
  getCurrentStatus()
  // const hasUserInteraction = localStorage.getItem(`audioInitialized${route.query.mallID}`);
  // if (hasUserInteraction ==='true') {
  //   tipsOpened.value = true
  //   initAudio()
  // }
  // openGetTimer('user')
  // changeStatushandler({ value: 1, label: '在线'},true)
})
const tipsOpenedHandler = (e: any) => {
  if (tipsOpened.value) {
    initAudio()
  } else {
    audio.value = null
    audioInitialized.value = false
    localStorage.setItem(`audioInitialized${route.query.mallID}`, 'false')
  }
}
const initAudio = () => {
  if (audioInitialized.value) return
  // const hasUserInteraction = localStorage.getItem(`audioInitialized${route.query.mallID}`);
  // if (hasUserInteraction === 'true') {
  //   audio.value = new Audio('/hbcia/hbci/warning/warning.mp3');
  //   audioInitialized.value = true;
  //   return;
  // }
  // 创建并初始化音频
  audio.value = new Audio('/a/chat/warning/warning.mp3')
  audio.value
    .play()
    .then(() => {
      audio.value.pause()
      audio.value.currentTime = 0
      audioInitialized.value = true
      localStorage.setItem(`audioInitialized${route.query.mallID}`, 'true')
    })
    .catch((e) => {
      console.error('初始化音频失败:', e)
    })
}
const playNotification = () => {
  if (!tipsOpened.value) {
    return
  }
  if (!audioInitialized.value) {
    console.warn('音频未初始化，请先与页面交互')
    return
  }

  // 创建新实例避免播放冲突
  const audioClone = audio.value.cloneNode()
  audioClone.play().catch((e) => {
    console.error('播放失败:', e)
  })
}
const pageStatus = ref(false)
//获取用户状态
const getCurrentStatus = async () => {
  const res: any = await chatworkWorkbenchGetStatusAPI({
    mallId: route.query.mallID,
  })
  if (res?.d?.bizCode === 1 && res?.d?.data) {
    const { status } = res.d.data
    statusObj.value.status = status
    statusObj.value.desc = statusObj.value.options.find((item: any) => item.value === status)
    if (status === 1) {
      openGetTimer('user')
    }
    pageStatus.value = true
  } else {
    ElMessage.error('无坐席权限，无法接待用户')
  }
}
//结束会话
const chatOverHandler = async () => {
  const { conversationId, sessionId, uuid, userType, userId } = activeChatObj.value.data
  const res: any = await chatworkWorkbenchStopManualAPI({
    mallId: route.query.mallID,
    conversationId,
    sessionId,
    userId,
    userType,
    uuid,
  })
  if (res?.d?.bizCode === 1) {
    ElMessage.success('结束会话成功')
    const result = res.d?.data
    activeChatObj.value.data.status = 0
    messages.value = messages.value.concat(messageHandler(result))
  }
}
const messageHandler = (data: any) => {
  const result = data?.map((item: any) => {
    console.log(item, 'item')
    return {
      content1: [4, 5, 6].includes(item.contentType) ? (item.contentCategory == 3 ? item.contentMulti : item.content) : converter.makeHtml(item.content),
      type: [4, 5, 6].includes(item.contentType) ? 'jieru' : item.fromType != '1' && item.fromType != 6 && item.fromType ? 'user' : 'system',
      time: item.sendTime || item.createTime,
      name: item.fromType == '2' || item.fromType == 5 ? 'AI助手' : item.nickName,
      ...item,
    }
  })
  return result
}
watch(
  () => messages.value,
  (newvalue, oldValue) => {
    setTimeout(() => {
      nextTick(() => {
        if (scrollbarRef.value && loadingToBottom.value) {
          const { scrollHeight, offsetHeight, scrollTop } = scrollbarRef.value.wrapRef
          console.log(scrollHeight, offsetHeight, scrollTop, 'scrikk')
          scrollbarRef.value.setScrollTop(scrollHeight + offsetHeight * 2)
        }
      })
    }, 300)
  },
  {
    immediate: true,
  }
)
/**
 * 去除 HTML 标签，提取纯文本；纯图片时返回 [图片]
 * @param html 包含 HTML 的字符串
 * @returns 纯文本或 [图片]
 */
const stripHtml = (html: string | null | undefined): string => {
  if (!html) return ''
  const tmp = document.createElement('div')
  tmp.innerHTML = html
  const text = tmp.textContent || tmp.innerText || ''
  if (text.trim()) return text
  // 无文本但有图片标签，视为纯图片
  return html.includes('<img') ? '[图片]' : ''
}

// 把chats数组中的time 字段 跟当前时间对比 1分钟内展示刚刚，超过分钟-1个小时展示分钟前，超过一个小时且在当天内展示展示time的时分，超过当天展示年月日时分
const timeHandler = (time: string) => {
  const now = dayjs()
  const time1 = dayjs(time)
  const diff = now.diff(time1, 'minute')
  if (diff < 1) {
    return '刚刚'
  } else if (diff < 60) {
    return diff + '分钟前'
  } else if (diff < 60 * 24 && time1.isSame(now, 'day')) {
    return time1.format('HH:mm')
  } else {
    return time1.format('YYYY-MM-DD HH:mm')
  }
}
</script>

<style scoped lang="scss">
.tips-content {
  white-space: pre-wrap;
  word-break: break-all;
}
.dot {
  background: #52c41a;
  width: 6px;
  height: 6px;
  border-radius: 3px;
  margin-right: 4px;

  &.red {
    background: #ff4d4f;
  }
}

.chat-item {
  display: flex;
  align-items: center;
  padding: 10px;
  cursor: pointer;

  .chat-avatar {
    flex-shrink: 0;
    position: relative;

    .unread-badge {
      position: absolute;
      top: -3px;
      right: -3px;
      width: 8px;
      height: 8px;
      background: #ff4d4f;
      border-radius: 50%;
      z-index: 1;
      border: 1.5px solid #fff;
    }
  }

  .chat-info {
    display: flex;
    flex-direction: column;
    width: calc(100% - 44px);
    margin-left: 10px;

    .chat-name {
      display: flex;
      justify-content: space-between;
      align-items: center;
      color: #909399;
      font-size: 12px;

      &_l {
        display: flex;
        flex-shrink: 1;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
        align-items: center;

        .chat-name_n {
          width: 80px;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }

        .chat-tag {
          width: 60px;
          flex-shrink: 0;
          margin: 0 8px;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }
      }

      .chat-time {
        font-size: 12px;
        color: #c0c4cc;
        width: fit-content;
        flex-shrink: 0;
      }
    }

    .chat-message {
      font-size: 14px;
      color: #303133;
      flex-shrink: 1;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }

    .chat-status-tag {
      color: #ff4d4f;
      font-size: 12px;
      margin-right: 4px;
    }
  }
}

.chat-item:hover,
.chat-item.active {
  background-color: #f0f2f5;
}

.chat-content {
  display: flex;
  flex-direction: column;

  .chat-messages {
    flex-grow: 1;
    overflow-y: auto;
    padding: 10px;

    .message {
      margin-bottom: 10px;

      .message-content {
        display: inline-block;
        padding: 8px 12px;
        border-radius: 4px;
        max-width: 60%;
        // overflow: auto;
        word-break: break-all;
      }

      .message-time {
        font-size: 12px;
        color: #999;
        display: block;
        margin-top: 4px;
      }
    }

    .system {
      text-align: left;

      .message-time {
        border-radius: 4px;
        text-align: left;
      }

      .message-content {
        background: #ffffff;
        border-radius: 4px;
      }
    }

    .user {
      text-align: right;

      .message-content {
        background: #dbebfb;
        border-radius: 4px;
        text-align: left;
      }
    }

    .jieru {
      text-align: center;

      .message-content {
        background: rgba(144, 147, 153, 0.1);
        border-radius: 4px;
        font-size: 12px;
        color: #909399;
      }
    }
  }
}

.header-box {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-top: 12px;

  .name-box {
    width: 80%;
    display: flex;

    &_name {
      max-width: 80%;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }
  }
}

:deep(.el-main) {
  padding: 0;
}

:deep(img) {
  max-width: 330px;
  max-height: 330px;
  object-fit: cover;
}
:deep(video) {
  max-width: 330px;
  max-height: 330px;
}
.tool_list {
  display: flex;
  align-items: center;
  // background-color: #f5f6f9;
  margin-left: 10px;
  border-radius: 4px;
  padding: 12px;
  font-size: 14px;
  padding-bottom: 0;
  .tool_li {
    cursor: pointer;
    margin-right: 12px;
  }
  .active {
    color: #409eff;
    font-weight: 500;
  }
}
:deep(.el-textarea__inner) {
  color: #000 !important;
}
</style>

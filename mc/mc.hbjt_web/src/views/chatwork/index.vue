<template>
  <el-container>
    <el-aside width="300px" style="background: #fff; padding: 12px 4px 12px 12px; margin: 12px 0 0 12px">
      <el-row justify="start" align="center">
        <el-col :span="12" style="white-space: nowrap; display: flex; align-items: center">
          <div :class="['dot', { red: statusObj.desc.value !== 1 }]"></div>
          <el-dropdown @command="handleCommand">
            <el-row justify="start">
              {{ statusObj.desc.label }}<el-icon class="el-icon--right"><arrow-down /></el-icon>
            </el-row>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item v-for="item in statusObj.options" :key="item.value" :command="item">
                  <template #default>
                    <el-row justify="start">
                      <div :class="['dot', { red: item.value !== 1 }]" style="margin-top: 8px"></div>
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
      <div style="margin-top: 12px; overflow-y: auto">
        <template v-if="chats.length">
          <div v-for="(chat, index) in chats" :key="index" class="chat-item" :class="{ active: index === activeChatObj.index }" @click="selectChat(index, true)">
            <div class="chat-avatar">
              <!-- <el-badge :value="999" :max="99" :offset="[-20, 0]" :show-zero="false"> -->
              <el-avatar shape="square" :src="chat.avatar" :size="40"></el-avatar>
              <!-- </el-badge> -->
            </div>
            <div class="chat-info">
              <div class="chat-name">
                <div class="chat-name_l">
                  <div class="chat-name_n">{{ chat.name }}</div>
                  <el-text line-clamp="1" truncated class="chat-tag" size="small" :type="chat.tagType">@{{ chat.tag }}</el-text>
                </div>
                <div class="chat-time">{{ chat.time }}</div>
              </div>
              <div class="chat-message">{{ chat.lastMessage }}</div>
            </div>
          </div>
        </template>
        <el-empty v-else image="https://uat-rewards-cdn-i.thepoint.com.hk/sp_mall/8c0ewd56-cac5-4412-b307-e85342d48a3b.png" description="暂无会话中用户" />
      </div>
    </el-aside>
    <el-main v-if="messages.length">
      <el-container :style="`margin: 12px 0;background: #f4f4f4;height:calc(100vh - 80px)`">
        <el-header style="flex: 0 0 70px">
          <template #default>
            <div class="header-box">
              <div class="name-box">
                <div class="name-box_name">{{ activeChatObj.data.name }}</div>
                <el-text line-clamp="1" truncated size="small" :type="activeChatObj.data.tagType">@{{ activeChatObj.data.tag }}</el-text>
              </div>
              <el-button v-if="activeChatObj.data.status" style="margin-left: auto" icon="SwitchButton" @click="chatOverHandler">结束会话</el-button>
            </div>
            <el-divider />
          </template>
        </el-header>
        <el-main style="flex: 1; overflow: auto">
          <el-scrollbar ref="scrollbarRef" @scroll="scrollHandler">
            <div class="chat-content">
              <div class="chat-messages">
                <div v-for="(message, index) in messages" :key="index" :class="['message', message?.type]">
                  <span v-if="message?.type != 'jieru'" class="message-time">{{ message?.name }} {{ message?.time }}</span>
                  <div class="message-content" @click.prevent>
                    <div v-if="message?.type != 'jieru'" v-html="message?.content1"></div>
                    <div v-else>{{ message.content1 }}</div>
                  </div>
                </div>
              </div>
            </div>
          </el-scrollbar>
        </el-main>
        <el-footer style="flex: 0 0 120px">
          <el-row>
            <el-input :disabled="activeChatObj.data.status === 0" v-model="inputMessage" type="textarea" :rows="5" placeholder="请输入消息" @keyup.enter="sendMessage"> </el-input>
            <el-button :disabled="activeChatObj.data.status === 0" style="margin-left: auto; margin-top: -44px; margin-right: 12px; z-index: 100" type="primary" @click="sendMessage">发送</el-button>
          </el-row>
        </el-footer>
      </el-container>
    </el-main>
    <el-main v-else :style="`margin-top: 80px;height:calc(100vh - 80px)`">
      <el-empty image="https://uat-rewards-cdn-i.thepoint.com.hk/sp_mall/8106wc1d-1ae5-4415-97d1-48f3b2d3ffc7.png" description="暂无咨询内容" />
    </el-main>
    <!-- </el-main> -->
    <el-aside width="500px" style="background: #fff; border-radius: 4px; margin: 12px 0">
      <work-order-list v-model:utype="activeChatObj.data.userType" v-model:uvalue="activeChatObj.data.listId" v-model:pageType="pageType"> </work-order-list>
    </el-aside>
  </el-container>
</template>

<script lang="ts" setup>
import store from '@/store'
import dayjs from 'dayjs'
import * as Showdown from 'showdown'
const converter = new Showdown.Converter()
const route = useRoute()
const timerGet = ref<any>(null)
const messageTimer = ref<any>(null)
const pageType = ref('chat')
const tipsOpened = ref(false)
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
  data: {},
  lastId: '',
})
const loadingToBottom = ref(true) //上啦加载的时候不用滑动到底部
const chats = ref<any>([])
const messages = ref<any>([])
const audio = ref<any>(null)
const audioInitialized = ref<any>(false)
/**
 * 发送信息
 */
const sendMessage = async (): Promise<void> => {
  if (inputMessage.value.trim() === '') {
    ElMessage.warning('请输入消息内容')
    return
  }
  const { conversationId, userId, userType, uuid, sessionId } = activeChatObj.value.data
  const res: any = await chatworkWorkbenchsendMessageToUserAPI({
    content: inputMessage.value,
    conversationId: conversationId,
    mallId: route.query.mallID,
    userId: userId,
    userType: userType,
    uuid: uuid,
    sessionId,
    MallID: route.query.mallID,
  })
  if (res.d?.bizCode === 1) {
    ElMessage.success('发送成功')
    messages.value = messages.value.concat([
      {
        id: 0,
        messageId: null,
        sendTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
        messageType: null,
        contentType: 1,
        content1: inputMessage.value,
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
    mallId: route.query.mallID,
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
    mallId: route.query.mallID,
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
  if (command.value === 0 && chats.value?.length > 0) {
    ElMessageBox({
      title: '提示',
      message: `当前有正在接待的用户，只有结束所有会话才能下线`,
      showCancelButton: false,
      confirmButtonText: '确定',
      type: 'warning',
    })
    return
  }
  if (statusObj.value.desc.value === command.value) {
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
  statusObj.value.desc = command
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
    openGetTimer()
  } else {
    closeGetTimer()
    const res: any = await chatWorkWorkbenchgetUserListAPI({
      mallId: route.query.mallID,
      status: currentStatus.value === 'online' ? 1 : 0,
    })
    if (res?.d?.bizCode === 1 && res.d.data?.length) {
      const result = res.d.data
      chats.value = result.map((item: any) => {
        return {
          avatar: isNullOrEmpty(item.headImg) ? 'https://uat-rewards-cdn-i.thepoint.com.hk/sp_mall/8c1a056c-1c9e-4f6d-957d-97f9a6855e79.png' : formatImgUrl(item.headImg, 40, 40, 0, 100, 'png', 1),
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
        avatar: isNullOrEmpty(item.headImg) ? 'https://uat-rewards-cdn-i.thepoint.com.hk/sp_mall/8c1a056c-1c9e-4f6d-957d-97f9a6855e79.png' : formatImgUrl(item.headImg, 40, 40, 0, 100, 'png', 1),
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
    }, 2000)
  } else {
    if (messageTimer.value != null) {
      return
    }
    messageTimer.value = setInterval(() => {
      getCurrentMessage()
    }, 2000)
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
  audio.value = new Audio('/a/hbci/warning/warning.mp3')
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
    return {
      content1: [4, 5].includes(item.contentCategory) ? item.content : converter.makeHtml(item.content),
      type: [4, 5].includes(item.contentCategory) ? 'jieru' : item.fromType === '2' ? 'user' : item.from === store.getters.userInfo.ID + '' ? 'user' : 'system',
      time: item.sendTime || item.createTime,
      name: item.fromType === '2' ? 'AI助手' : item.nickName,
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
        max-width: 70%;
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
</style>

<template>
  <div class="assistant_main" v-loading="allLoading" element-loading-text="连接中">
    <div class="assistant_tabs">
      <div :class="['assistant_tabs_li', currentType == 1 ? 'active' : '']" @click="changeType(1)">
        线上咨询
        <div class="line" v-if="currentType == 1"></div>
      </div>
      <div :class="['assistant_tabs_li', currentType == 2 ? 'active' : '']" @click="changeType(2)">
        客服助手
        <div class="line" v-if="currentType == 2"></div>
      </div>
    </div>
    <div class="work_benches_main">
      <div class="left" v-show="currentType == 1">
        <div class="work_center_main" style="position: relative;">
          <kf-pop :userInfo="userInfo" @changeKfStatus="changeKfStatus"></kf-pop>
          <div class="tabs">
            <div :class="['tabs_li', userListType == 1 ? 'active' : '']" @click="changeUserListType(1)">当前接待 {{ countObj.inReceptionNum }}</div>
            <div :class="['tabs_li', userListType == 2 ? 'active' : '']" @click="changeUserListType(2)">排队中 {{ countObj.queuingNum }}</div>
          </div>
        </div>
        <!-- 接待列表 -->
        <div class="chat_list">
          <chat-list :userChatList="userChatList" :targetId="conversation.target" @changeCurrentConversation="changeCurrentConversation" />
        </div>
      </div>
      <div class="right">
        <chat-main
          :conversation="conversation"
          @showMessageList="showMessageList"
          @sendMessageEvent="onSendMessageEvent"
          @showMoreList="loadOldMessages"
          :chatItems="uiMsgs"
          :userChatList="userChatList"
          :currentType="currentType"
          @endChat="closeChat"
          ref="chat"
          :aiLoading="aiLoading"
          :currentUserInfo="currentUserInfo"
          @changeChat="changeChat"
          :currentTargetId="currentTargetId"
        />
      </div>
      <div class="right_sider">
        <chat-right-sider ref="chatRightSiderRef" @send="handleSend" @update:aiContent="handleAiContent" />
      </div>
    </div>
  </div>
</template>
<script>
import chatList from "./chat-list"
import chatMain from "./chat-main"
import ChatRightSider from "./component/chatRightSider/index.vue"
import wfc from "../wfc/client/wfc"
import ConnectionStatus from "../wfc/client/connectionStatus"
import TextMessageContent from "../wfc/messages/textMessageContent"
import Conversation from "../wfc/model/conversation"
import ImageMessageContent from "../wfc/messages/imageMessageContent"
import mcImageMessageContent from "../wfc/messages/mcImageMessageContent"
import SoundMessageContent from "../wfc/messages/soundMessageContent"
import MessageStatus from "../wfc/messages/messageStatus"
import NotificationMessageContent from "../wfc/messages/notification/notificationMessageContent"
import CallStartMessageContent from "../wfc/av/messages/callStartMessageContent"
import ConferenceInviteMessageContent from "../wfc/av/messages/conferenceInviteMessageContent"
import mcMessageContent from "../wfc/messages/mcMessageContent"
import { numberValue, stringValue } from "../wfc/util/longUtil"
import { timeFormat } from "../wfc/util/time"
import { getChatList as getChatListApi, conversationRead, imLoginToGroup, getKfInfo, getCount, updateKfState } from "@/api/assistant"
import common_ad from "@/utils/common_ad"
import { endChat } from "@/api/assistant"
import { formatImgUrl } from "@/utils/img"
import kfPop from "./component/kf-pop.vue"
export default {
  data() {
    return {
      uiMsgs: [],
      userChatList: [],
      conversation: {},
      newMessageId: 0,
      currentTargetId: "",
      userInfo: {},
      countObj: {
        inReceptionNum: 0,
        queuingNum: 0,
      },
      currentUserInfo: {},
      currentType: 1, // 1 线上咨询 2 客服助理
      kfTargetId: "", // 客服助理的targetId
      userTargetId: "", // 客户的targetId
      allLoading: true, // 全局loading，等待im连接成功
      userListType: 1, // 1 当前接待 2 排队中
      aiLoading: false,
    }
  },
  provide() {
    return {
      getCurrentType: () => this.currentType,
    }
  },
  components: {
    chatList,
    chatMain,
    kfPop,
    ChatRightSider,
  },
  async created() {
    await this.getKfInfo()
    await this.getCount()
    wfc.eventEmitter.on("connectionStatusChanged", this.onConnectionStatusChange)
    // 获取聊天记录
    this.getChatList()
  },
  async mounted() {
    if (wfc.getConnectionStatus() != 1) {
      wfc.init()
      await this.imLoginToGroup()
    } else {
      await this.imLoginToGroup()
    }
    console.log(wfc.getConnectionStatus())
    this.showMessageList()
    wfc.eventEmitter.on("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.on("msgReceived", this.onReceiveMessage)
    this.chatElement = this.$refs["chat"]
  },
  destroyed() {
    wfc.eventEmitter.removeListener("connectionStatusChanged", this.onConnectionStatusChange)
    wfc.eventEmitter.removeListener("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.removeListener("msgReceived", this.onReceiveMessage)
  },
  methods: {
    async changeKfStatus(status) {
      let data = {
        mallId: this.$route.query.mallId,
        status,
        kfId: this.userInfo.id,
      }
      let d = await updateKfState(data)
      if (d && d.m == 1 && d.d.bizCode == 1) {
        this.getKfInfo()
        this.$message.success("设置成功")
      } else {
        this.$message.error(d.e)
      }
    },
    changeUserListType(type) {
      this.userListType = type
      this.getChatList()
    },
    changeType(type) {
      this.currentType = type
      if (type == 2) {
        this.changeCurrentConversation(this.kfTargetId)
      } else {
        this.changeCurrentConversation(this.userTargetId)
      }
    },
    async getCount() {
      let data = {
        kfId: this.userInfo.id,
      }
      let { d, e, m } = await getCount(data)
      if (d && m == 1) {
        this.countObj = d.data
      } else {
        common_ad.showToast({ title: e })
      }
    },
    async getKfInfo() {
      let data = {
        clientId: wfc.getClientId(),
        mallId: this.$route.query.mallId,
        platform: 5,
      }
      console.log(data, ">>>>>>>>>>>>>")
      let d = await getKfInfo(data)
      if (d && d.m == 1 && d.d.bizCode == 1) {
        this.userInfo = d.d.data
      } else {
        common_ad.showToast({
          title: d.d.msg,
        })
      }
    },
    async imLoginToGroup() {
      let data = {
        clientId: wfc.getClientId(),
        mallId: parseInt(this.$route.query.mallId),
        platform: 5,
        type: 1,
      }
      let { d, m } = await imLoginToGroup(data)
      return new Promise((resolve, reject) => {
        if (m == 1 && d.bizCode == 1) {
          sessionStorage.setItem("_token", d.data.token)
          sessionStorage.setItem("_userId", d.data.userId)
          sessionStorage.setItem("_targetId", d.data.targetId)
          this.kfTargetId = d.data.targetId
          let conversation = JSON.stringify({
            type: 1,
            line: parseInt(this.$route.query.mallId),
            conversationType: 1,
            target: this.currentType == 2 ? d.data.targetId : "",
          })
          if (wfc.getConnectionStatus() != 1) {
            wfc.connect(d.data.userId, d.data.token)
          }
          this.conversationJson = conversation
          let conversationJson = JSON.parse(this.conversationJson)
          this.conversation = Object.assign(new Conversation(), conversationJson)
          resolve()
        } else {
          reject()
        }
      })
    },
    async conversationRead() {
      let data = {
        kfId: this.userInfo.id,
        targetId: this.conversation.target || this.$route.query.id,
      }
      await conversationRead(data)
      this.getChatList()
    },
    formatImgUrl,
    async closeChat() {
      let data = {
        kfId: this.userInfo.id,
        targetId: this.conversation.target,
      }
      let { d, m } = await endChat(data)
      if (m == 1 && d.bizCode == 1) {
        this.$message.success("结束成功")
        this.currentTargetId = ""
      } else {
        this.$message.error("结束失败")
      }
    },
    changeCurrentConversation(targetId) {
      if (this.conversation.target != targetId) {
        this.conversation.target = targetId
        this.currentTargetId = targetId
        this.currentUserInfo = this.userChatList.find(item => item.targetId == targetId)
        this.conversationRead()
        this.showMessageList()
      }
    },
    onReceiveMessage() {
      this.showMessageList()
      this.getChatList()
      this.getCount()
    },
    async getChatList() {
      if (this.loading) return
      this.loading = true
      let data = {
        kfId: this.userInfo.id,
        pageIndex: 1,
        pageSize: 10,
        receptionStatus: this.userListType,
        serviceStatus: 1,
      }
      if (!data.kfId) {
        this.loading = false
        return
      }
      try {
        let d = await getChatListApi(data)
        this.loading = false
        if (d && d.m == 1 && d.d.bizCode == 1 && d.d.data && d.d.data.data) {
          this.userChatList = [...d.d.data.data]
          this.userChatList = this.userChatList.map(item => {
            item.time = this.compareTime(item.lastQuestionTime)
            return item
          })
        } else {
          common_ad.showToast({
            title: d.e,
          })
        }
      } catch (error) {
        console.log(error)
        this.loading = false
      }
    },
    compareTime(inputTime) {
      var inputDatetime = new Date(inputTime)
      var currentDatetime = new Date()
      var timeDifference = (currentDatetime - inputDatetime) / 1000 // 转换为秒

      if (timeDifference < 120) {
        return "刚刚" // 返回刚刚
      } else if (timeDifference < 3600) {
        return Math.floor(timeDifference / 60) + " 分钟前" // 返回相差的分钟数
      } else if (timeDifference < 86400) {
        var hours = inputDatetime
          .getHours()
          .toString()
          .padStart(2, "0")
        var minutes = inputDatetime
          .getMinutes()
          .toString()
          .padStart(2, "0")
        return hours + ":" + minutes
      } else {
        return Math.floor(timeDifference / 86400) + " 天前" // 返回相差的天数，取整
      }
    },
    onConnectionStatusChange(status) {
      if (
        status === ConnectionStatus.ConnectionStatusLogout ||
        status === ConnectionStatus.ConnectionStatusRejected ||
        status === ConnectionStatus.ConnectionStatusSecretKeyMismatch ||
        status === ConnectionStatus.ConnectionStatusKickedOff ||
        status === ConnectionStatus.ConnectionStatusNotLicensed ||
        status === ConnectionStatus.ConnectionStatusTimeInconsistent ||
        status === ConnectionStatus.ConnectionStatusServerDown ||
        status === ConnectionStatus.ConnectionStatusTokenIncorrect
      ) {
        console.error("连接失败", status, ConnectionStatus.desc(status))
        this.$router.go(-1)
      }
      if (status === ConnectionStatus.ConnectionStatusReceiveing) {
        console.log("数据同步中")
      }

      if (status === ConnectionStatus.ConnectionStatusConnected) {
        console.log("链接成功")
        this.allLoading = false
        let conversationJson = JSON.parse(this.conversationJson)
        this.conversation = Object.assign(new Conversation(), conversationJson)
        this.showMessageList()
      }
    },
    loadOldMessages(row) {
      let messages = this.uiMsgs
      let beforeUid = messages.length > 0 ? messages[0].messageUid : 0
      let beforeId = messages.length > 0 ? messages[0].messageId : 0
      wfc.getMessagesV2(
        this.conversation,
        beforeId,
        true,
        20,
        "",
        msgs => {
          if (msgs.length > 0) {
            let uiMsgs = this.messagesToUiMessages(msgs)
            this.handleHistoryData(uiMsgs)
            uiMsgs = uiMsgs.concat(messages)
            this.uiMsgs = uiMsgs
            this.setScrollTop(row)
          } else {
            wfc.loadRemoteConversationMessages(
              this.conversation,
              [],
              beforeUid,
              50,
              msgs => {
                if (msgs.length > 0) {
                  let uiMsgs = this.messagesToUiMessages(msgs)
                  this.handleHistoryData(uiMsgs)
                  uiMsgs = uiMsgs.concat(messages)
                  this.uiMsgs = uiMsgs
                  this.setScrollTop(row)
                }
              },
              errorCode => {
                console.log("load remote message error", errorCode)
              },
            )
          }
        },
        err => {
          console.log(err)
        },
      )
    },
    showMessageList() {
      if (!this.conversation.target) return
      if (this.currentType == 1) {
        this.conversationRead()
      }
      wfc.getMessagesV2(
        this.conversation,
        0,
        true,
        20,
        "",
        messages => {
          console.log(messages, "showMessageList返回数据")
          if (messages.length == 0) {
            this.loadOldMessages()
          }
          let uiMsgs = this.messagesToUiMessages(messages)
          this.handleHistoryData(uiMsgs)
          if (this.currentType == 2 && this.aiLoading) {
            uiMsgs = [...uiMsgs, { ...this.loadingObj }]
          }
          this.uiMsgs = [...uiMsgs]
          this.setScrollTop()
        },
        err => {
          console.error("getMessagesV2 error", this.conversation, err)
        },
      )
    },
    // 处理历史消息和判断当前处于什么状态
    handleHistoryData(arr) {
      let messageId = this.newMessageId
      arr.forEach(item => {
        console.log(item.messageContent.type)
        if (item.messageContent.type == 1204 && item.timeNum > messageId) {
          messageId = item.timeNum
        }
      })
      this.newMessageId = messageId
      // 处于客服助理状态，需要在ai回答过程中加loading
      if (this.currentType == 2) {
        // 判断最后一条消息是谁发的
        this.findChatStatus(arr)
      } else {
        this.aiLoading = false
      }
    },
    findChatStatus(uiMsgs) {
      let arr = [...uiMsgs].reverse()
      let index = arr.findIndex(item => {
        return !item.ui.isMy
      })

      // 判断是否在等待AI回复中
      // 判断最后一条消息是否是AI发送
      if (index != -1 && arr[index] && arr[index].content && arr[index].content.extra) {
        let lastExtraData = arr[index]
        let data = JSON.parse(lastExtraData.content.extra)
        let lastMessage = uiMsgs[uiMsgs.length - 1]
        if (
          data.fromType == 2 &&
          lastExtraData.ui &&
          lastExtraData.ui.mcObj &&
          lastExtraData.ui.mcObj.messageType == 1002 &&
          lastExtraData.ui.mcObj.status == 6
        ) {
          // 留言状态
          this.aiLoading = false
          console.log("定时器被清除, 留言状态")
        } else if (data.fromType == 2) {
          this.aiLoading = lastMessage.ui.isMy && lastMessage.ui.sendStatus == "success" && lastMessage.timeNum > lastMessage.timeNow
          this.loadingObj = {
            isLoading: true,
            messageContent: {},
            type: "loading",
            ui: {
              showTime: false,
              time: "",
              headUrl: arr[index].ui.headUrl,
              isMy: false,
              isPlaying: false,
              isLoading: true,
              sendStatus: "success",
              content: "",
              type: "loading",
            },
          }
        } else {
          this.aiLoading = false
          console.log("定时器被清除2")
        }
      } else {
        console.log("定时器被清除3")
        this.aiLoading = false
      }
      console.log(this.isLoading, ">>>>>>isLoading<<<<<<")
    },

    setScrollTop(row) {
      this.chatElement = this.chatElement || this.$refs["chat"]
      this.$nextTick(() => {
        if (this.chatElement) {
          this.chatElement.setScrollTop(row)
        }
      })
    },
    onSendMessageEvent(content) {
      if (!content || this.aiLoading) return
      let textMsgContent = new TextMessageContent(content)
      this.sendMessage(textMsgContent)
    },
    sendMessage(messageContent) {
      messageContent.extra = {
        fromType: 3,
      }
      wfc.sendConversationMessage(
        this.conversation,
        messageContent,
        null,
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        },
      )
    },
    // 过滤不需要的消息
    filterData(messages) {
      return messages.filter(item => {
        if (
          item.content.type == 104 ||
          item.content.type == 105 ||
          item.content.type == 106 ||
          item.content.type == 107 ||
          item.content.type == 108 ||
          item.content.type == 109
        ) {
          return false
        } else {
          return true
        }
      })
    },
    messagesToUiMessages(messages) {
      messages = this.filterData(messages)
      let lastTimestamp = 0
      let uiMsgs = messages.map(m => {
        let item = {
          showTime: numberValue(m.timestamp) - lastTimestamp > 2 * 60 * 1000,
          time: timeFormat(m.timestamp),
          headUrl: wfc.getUserInfo(m.from).portrait.includes("http") ? wfc.getUserInfo(m.from).portrait : this.formatImgUrl(wfc.getUserInfo(m.from).portrait),
          isMy: m.direction === 0,
          isPlaying: false,
        }
        lastTimestamp = numberValue(m.timestamp)

        switch (m.status) {
          case MessageStatus.Sending:
            item.sendStatus = "sending"
            break
          case MessageStatus.Sent:
            item.sendStatus = "success"
            break
          case MessageStatus.SendFailure:
            item.sendStatus = "failed"
            break
          default:
            break
        }
        if (m.messageContent instanceof TextMessageContent) {
          item.content = m.messageContent.content
          item.type = "text"
        } else if (m.messageContent instanceof ImageMessageContent) {
          item.content = m.messageContent.localPath || m.messageContent.remotePath
          item.type = "image"
        } else if (m.messageContent instanceof SoundMessageContent) {
          item.content = m.messageContent.localPath || m.messageContent.remotePath
          item.voiceDuration = m.messageContent.duration
          item.type = "voice"
        } else if (m.messageContent instanceof NotificationMessageContent) {
          item.type = "notification"
          item.notification = m.messageContent.formatNotification(m) ? m.messageContent.formatNotification(m) : m.content.searchableContent
        } else if (m.messageContent instanceof CallStartMessageContent) {
          item.type = "callStart"
          item.content = m.messageContent.digest()
        } else if (m.messageContent instanceof ConferenceInviteMessageContent) {
          item.type = "conferenceInvite"
          item.content = m.messageContent.digest()
        } else if (m.messageContent instanceof mcMessageContent || m.messageContent instanceof mcImageMessageContent) {
          item.content = m.messageContent.content.replace(/\\n/g, "\n")
          item.type = "mc"
          item.mcType = m.messageContent.type
          item.mcObj = m.messageContent.mcObj
          item.domain = this.domain || process.env.VUE_APP_WEIXIN_DOMAIN
          item.mallId = this.mallId || this.$route.query.mallId
          if (item.mcType == 1002 && (item.mcObj.status == 3 || item.mcObj.status == 2)) {
            item = this.splitMessage(item)
          }
          if (item.mcType == 1002 && item.mcObj.status == 4) {
            item.mcObj.kfHeadImg = item.mcObj.kfHeadImg.includes("http") ? item.mcObj.kfHeadImg : this.formatImgUrl(item.mcObj.kfHeadImg)
          }
        } else {
          // TODO 更多消息类型处理
          item.type = "text"
          item.content = "未知消息，请手机端查看"
        }
        // item.nickName = wfc.getUserInfo(item.from)
        m.ui = item
        m.timeNum = numberValue(m.timestamp)
        m.muid = stringValue(m.messageUid)
        m.timeNow = Date.now() - 300000
        return m
      })
      let concatArr = this.concatUiMsgs(uiMsgs)
      return concatArr
    },
    splitMessage(item) {
      const pattern = /\{\d+\}/g
      item.content = item.content.split(pattern)
      return item
    },
    // 合并ai的分段消息
    concatUiMsgs(uiMsgs) {
      const idMap = {}
      const result = []
      uiMsgs.forEach(obj => {
        if (obj.ui && obj.ui.mcObj && obj.ui.mcObj.messageGroupId) {
          const messageGroupId = obj.ui.mcObj.messageGroupId
          if (idMap[messageGroupId]) {
            idMap[messageGroupId].ui.content = (idMap[messageGroupId].ui.content || "") + (obj.ui.content || "")
          } else {
            idMap[messageGroupId] = obj
            result.push(obj)
          }
        } else {
          result.push(obj)
        }
      })
      return result
    },
    changeChat(item) {
      let conversation = JSON.stringify({
        type: 1,
        line: parseInt(this.$route.query.mallId),
        conversationType: 1,
        target: item.targetId,
      })
      this.currentTargetId = item.targetId
      this.conversationJson = conversation
      let conversationJson = JSON.parse(this.conversationJson)
      this.conversation = Object.assign(new Conversation(), conversationJson)
      this.conversationRead()
      this.showMessageList()
    },
    login() {
      return new Promise(resolve => {
        let conversation = JSON.stringify({
          type: 1,
          line: parseInt(this.$route.query.mallId),
          conversationType: 1,
          target: this.$route.query.id,
        })
        if (wfc.getConnectionStatus() != 1) {
          if (wfc.getConnectionStatus() != 1) {
            wfc.init()
            let userId = sessionStorage.getItem("_userId")
            let token = sessionStorage.getItem("_token")
            wfc.connect(userId, token)
          }
        }
        this.conversationJson = conversation
        let conversationJson = JSON.parse(this.conversationJson)
        this.conversation = Object.assign(new Conversation(), conversationJson)
        resolve(conversation)
      })
    },

    handleSend(item) {
      // TODO: 发送信息到ai， 富文本数据自行组装
      console.log("item", item)
    },

    handleAiContent() {
      this.$refs.chatRightSiderRef.change("aiChatContent", {
        content: ["asdas"],
        attachment: [],
      })
    },
  },
}
</script>
<style lang="scss">
body {
  width: 100%;
  --main-color: #f5a623;
  --main-color2: #ff722b;
  --text-color1: #462f13;
  --text-color2: #957043;
  --text-color3: #b5a38f;
  --text-underline-color: #c6baad;
  --btn-bg-color: #f9e4cc;
  --btn-border-color: #f1d5b2;
  --split-line-color: #ede1d4;
  --chat-block-bg1: #ffd2a2;
  --chat-block-bg2: #fff5ea;
  --bg-linear: linear-gradient(180deg, #ffcfa5 0%, #fee9b9 27%, #feefd7 79%, #faead6 100%, #faead6 100%);
  background: #feedce;
}
.hidden {
  visibility: hidden;
}
</style>
<style lang="scss" scoped>
.assistant_main {
  display: flex;
  flex-direction: column;
  height: 100vh;
}
.assistant_tabs {
  display: flex;
  background: #ebeef5;
  padding-bottom: 5px;
  flex: 0 0 auto;
  .assistant_tabs_li {
    font-family: PingFangSC-Regular;
    font-size: 16px;
    color: #444444;
    line-height: 14px;
    font-weight: 400;
    padding: 14px;
    position: relative;
    cursor: pointer;
    &.active {
      color: #409eff;
    }
    .line {
      background: #3aa0ff;
      border-radius: 2px;
      width: 40px;
      height: 4px;
      position: absolute;
      left: 50%;
      bottom: 0;
      transform: translateX(-50%);
    }
  }
}
.work_benches_main {
  display: flex;
  padding: 10px;
  background: #ebeef5;
  width: 100%;
  flex: 1;
  .left {
    background: #fff;
    flex: 0 0 auto;
    width: 262px;
    margin-right: 10px;
    border-radius: 4px;
    display: flex;
    flex-direction: column;
    .tabs {
      display: flex;
      align-items: center;
      margin-top: 8px;
      .tabs_li {
        font-family: PingFangSC-Regular;
        font-size: 14px;
        color: #909399;
        text-align: left;
        line-height: 22px;
        font-weight: 400;
        &:last-child {
          margin-left: 24px;
        }
        &.active {
          color: #409eff;
          font-weight: 500;
        }
      }
    }
    .left_top {
      display: flex;
      align-items: center;
      padding: 12px;
      border-bottom: 1px solid #ebeef5;
      .left_btn {
        font-family: PingFangSC-Medium;
        font-size: 16px;
        text-align: left;
        line-height: 24px;
        font-weight: 500;
        color: #606266;
        &:last-child {
          margin-left: 24px;
        }
        &.active {
          color: #409eff;
        }
      }
    }
    .work_center_main {
      padding: 16px 10px;
      flex: 0 0 auto;
    }
    .chat_list {
      padding: 2px;
      flex: 1;
      overflow: auto;
    }
  }
  .right {
    flex: 1;
    border-radius: 4px;
    background: #f5f6f9;
    height: calc(100vh - 67px);
  }
  .right_sider {
    height: 100%;
    flex: 0 0 400px;
  }
}
</style>

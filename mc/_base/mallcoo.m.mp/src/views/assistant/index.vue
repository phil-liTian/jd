<!--
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2022-04-24 15:29:18
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-04-02 16:09:15
-->
<template>
  <div>
    <div class="close_btn" @click="closeChat"><img src="https://i1.mallcoo.cn/sp_mall/7enfqfc8-4a96-492c-9ddb-bb0f64bf907c.png" alt="" />结束会话</div>
    <chat
      :conversation="conversation"
      @showMessageList="showMessageList"
      @sendMessageEvent="onSendMessageEvent"
      @showMoreList="loadOldMessages"
      :chatItems="uiMsgs"
      :userChatList="userChatList"
      ref="chat"
      @changeChat="changeChat"
      :currentTargetId="currentTargetId"
    />
  </div>
</template>

<script>
import wfc from "./wfc/client/wfc"
import ConnectionStatus from "./wfc/client/connectionStatus"
import TextMessageContent from "./wfc/messages/textMessageContent"
import Conversation from "./wfc/model/conversation"
import ImageMessageContent from "./wfc/messages/imageMessageContent"
import mcImageMessageContent from "./wfc/messages/mcImageMessageContent"
import SoundMessageContent from "./wfc/messages/soundMessageContent"
import MessageStatus from "./wfc/messages/messageStatus"
import NotificationMessageContent from "./wfc/messages/notification/notificationMessageContent"
import CallStartMessageContent from "./wfc/av/messages/callStartMessageContent"
import ConferenceInviteMessageContent from "./wfc/av/messages/conferenceInviteMessageContent"
import mcMessageContent from "./wfc/messages/mcMessageContent"
import { numberValue } from "./wfc/util/longUtil"
import chat from "./component/index"
import { timeFormat } from "./wfc/util/time"
import { getChatList, conversationRead, getPubMallId } from "@/api/assistant"
import common_ad from "@/utils/common_ad"
import { endChat } from "@/api/assistant"
import { formatImgUrl } from "@/utils/img"
export default {
  data() {
    return {
      uiMsgs: [],
      userChatList: [],
      conversation: {},
      newMessageId: 0,
      currentTargetId: "",
      mallId: 0,
    }
  },
  provide() {
    return {
      type: 2,
      newMessageId: () => {
        return this.newMessageId
      },
      isLoading: () => {
        return false
      },
      isAi: () => {
        return false
      },
    }
  },
  components: { chat },
  computed: {},
  created() {
    wfc.eventEmitter.on("connectionStatusChanged", this.onConnectionStatusChange)
    // 获取聊天记录
    this.currentTargetId = this.$route.query.id
    this.kfId = this.$route.query.kfId
    this.getChatList()
    this.conversationRead()
  },
  async mounted() {
    let { d } = await getPubMallId()
    this.mallId = d.MallIDList[0]
    await this.login()
    this.showMessageList()
    wfc.eventEmitter.on("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.on("msgReceived", this.onReceiveMessage)
    this.chatElement = this.$refs["chat"]
  },
  destroyed() {
    wfc.eventEmitter.removeListener("connectionStatusChanged", this.onConnectionStatusChange)
    wfc.eventEmitter.removeListener("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.removeListener("msgReceived", this.onReceiveMessage)
    this.conversationRead()
  },
  methods: {
    getPubMallId() {
      return new Promise((reslove, reject) => {
        getPubMallId().then(res => {
          reslove(res)
        })
      })
    },
    conversationRead() {
      let data = {
        kfId: this.kfId,
        targetId: this.currentTargetId || this.$route.query.id,
      }
      clearTimeout(this.readTimer)
      this.readTimer = setTimeout(() => {
        conversationRead(data).then(() => {
          this.getChatList()
        })
      }, 2000)
    },
    formatImgUrl,
    async closeChat() {
      let data = {
        kfId: this.$route.query.kfId,
        targetId: this.$route.query.id,
      }
      let { d, m } = await endChat(data)
      if (m == 1 && d.bizCode == 1) {
        this.$router.go(-1)
      } else {
        common_ad.showToast({
          title: d.msg || "结束失败",
        })
      }
    },
    onReceiveMessage() {
      this.showMessageList()
      this.getChatList()
      this.conversationRead()
    },
    async getChatList() {
      if (this.loading) return
      this.loading = true
      let data = {
        kfId: this.$route.query.kfId,
        pageIndex: 1,
        pageSize: 10,
        receptionStatus: 1,
        serviceStatus: 1,
      }
      if (!data.kfId) {
        this.loading = false
        return
      }
      try {
        let d = await getChatList(data)
        this.loading = false
        if (d && d.m == 1 && d.d.bizCode == 1 && d.d.data && d.d.data.data) {
          this.userChatList = [...d.d.data.data]
          this.userChatList = this.userChatList.map(item => {
            item.time = this.compareTime(item.lastQuestionTime)
            return item
          })
          if (!this.userChatList.some(item => this.currentTargetId == item.targetId)) {
            // 对话结束
            this.$router.go(-1)
          }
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
            this.$nextTick(() => {
              this.chatElement.setScrollTop(row)
            })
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
                  this.$nextTick(() => {
                    this.chatElement.setScrollTop(row)
                  })
                }
              },
              errorCode => {
                console.log("load remote message error", errorCode)
              },
            )
          }
        },
        () => {},
      )
    },
    showMessageList() {
      console.log(this.conversation)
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
          this.uiMsgs = uiMsgs
          this.setScrollTop()
        },
        err => {
          console.error("getMessagesV2 error", this.conversation, err)
        },
      )
    },
    handleHistoryData(arr) {
      let messageId = this.newMessageId
      arr.forEach(item => {
        console.log(item.messageContent.type)
        if (item.messageContent.type == 1204 && item.timeNum > messageId) {
          messageId = item.timeNum
        }
      })
      this.newMessageId = messageId
    },
    setScrollTop() {
      setTimeout(() => {
        if (this.chatElement) {
          this.chatElement.setScrollTop()
        }
      }, 0)
    },
    onSendMessageEvent(content) {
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
          item.mallId = this.mallId || 10008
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

        m.ui = item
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
        line: this.mallId,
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
      return new Promise((resolve, reject) => {
        let conversation = JSON.stringify({
          type: 1,
          line: this.mallId,
          conversationType: 1,
          target: this.$route.query.id,
        })
        this.currentTargetId = this.$route.query.id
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
  },
}
</script>

<style lang="scss" scoped>
body {
  background: #f3f4f4 !important;
}
input {
  border: none;
}
.close_btn {
  background: #ffffff;
  box-shadow: 0px 1px 16px 0px rgba(0, 0, 0, 0.08);
  border-radius: 6px;
  width: 92px;
  height: 38px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-family: PingFangSC-Medium;
  font-size: 14px;
  color: #38adff;
  text-align: center;
  font-weight: 500;
  img {
    width: 14px;
    height: 14px;
    margin-right: 4px;
  }
  position: fixed;
  right: 13px;
  top: 0;
  z-index: 80;
}
</style>

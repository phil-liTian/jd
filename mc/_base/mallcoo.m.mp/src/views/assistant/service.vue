<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2022-04-24 15:29:18
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-04-02 16:10:10
-->
<template>
  <div>
    <chat
      :conversation="conversation"
      @showMessageList="showMessageList"
      @sendMessageEvent="onSendMessageEvent"
      @showMoreList="loadOldMessages"
      @resendMsgEvent="resendMsgEvent"
      :chatItems="uiMsgs"
      :userChatList="userChatList"
      ref="chat"
    />
  </div>
</template>

<script>
import wfc from "./wfc/client/wfc"
import ConnectionStatus from "./wfc/client/connectionStatus"
import EventType from "./wfc/client/wfcEvent"
import TextMessageContent from "./wfc/messages/textMessageContent"
import mcImageMessageContent from "./wfc/messages/mcImageMessageContent"
import Conversation from "./wfc/model/conversation"
import ImageMessageContent from "./wfc/messages/imageMessageContent"
import SoundMessageContent from "./wfc/messages/soundMessageContent"
import MessageStatus from "./wfc/messages/messageStatus"
import NotificationMessageContent from "./wfc/messages/notification/notificationMessageContent"
import CallStartMessageContent from "./wfc/av/messages/callStartMessageContent"
import ConferenceInviteMessageContent from "./wfc/av/messages/conferenceInviteMessageContent"
import mcMessageContent from "./wfc/messages/mcMessageContent"
import { numberValue } from "./wfc/util/longUtil"
import chat from "./component/index"
import { timeFormat } from "./wfc/util/time"
import { imLoginToGroup, getPubMallId } from "@/api/assistant"
import common_ad from "@/utils/common_ad"
import { formatImgUrl } from "@/utils/img"
export default {
  data() {
    return {
      uiMsgs: [],
      userChatList: [],
      conversation: {},
      newMessageId: 0,
      isLoading: false,
      isAi: false,
      loadingObj: {
        messageContent: {},
        ui: {
          showTime: true,
          time: "19:10",
          headUrl: "https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_undefinedxundefined_0_0_80.jpg",
          isMy: false,
          isPlaying: false,
          isLoading: true,
          sendStatus: "success",
          content: "推荐几个活动",
          type: "text",
        },
      },
      firstLoad: true,
    }
  },
  provide() {
    return {
      type: 1,
      newMessageId: () => {
        return this.newMessageId
      },
      isLoading: () => {
        return this.isLoading
      },
      isAi: () => {
        return this.isAi
      },
    }
  },
  components: { chat },
  computed: {},
  async created() {
    let { d } = await getPubMallId()
    this.mallId = d.MallIDList[0]
    if (wfc.getConnectionStatus() != 1) {
      wfc.init()
      await this.imLoginToGroup()
    } else {
      await this.imLoginToGroup()
    }
    console.log(wfc.getConnectionStatus())

    wfc.eventEmitter.on("connectionStatusChanged", this.onConnectionStatusChange)
    wfc.eventEmitter.on("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.on("msgReceived", this.onReceiveMessage)
    this.chatElement = this.$refs["chat"]
  },
  async mounted() {},
  destroyed() {
    wfc.eventEmitter.removeListener(EventType.ConnectionStatusChanged, this.onConnnectionStatusChange)
    wfc.eventEmitter.removeListener("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.removeListener("msgReceived", this.onReceiveMessage)
    clearTimeout(this.aiTimeOutFn)
  },
  methods: {
    getPubMallId() {
      return new Promise((reslove, reject) => {
        getPubMallId().then(res => {
          reslove(res)
        })
      })
    },
    formatImgUrl,
    onReceiveMessage(res) {
      console.log("接收消息")
      this.showMessageList()
    },
    resendMsgEvent(index) {
      let failMessage = this.uiMsgs[index]
      let arr = [failMessage.messageId]
      let failMessageArray = this.failMessageArray
      this.failMessageArray = [...new Set([...arr, ...failMessageArray])]
      wfc.deleteMessage(failMessage.messageId)
      let textMsgContent = new TextMessageContent(failMessage.ui.content)
      console.log(textMsgContent, "重发消息")
      this.sendMessage(textMsgContent)
    },
    async getChatList() {},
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
        err => {},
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
          if (messages.length == 0) {
            this.loadOldMessages()
          }
          let uiMsgs = this.messagesToUiMessages(messages)
          this.handleHistoryData(uiMsgs)
          this.findChatStatus(uiMsgs)
          this.uiMsgs = this.isLoading ? [...uiMsgs, { ...this.loadingObj }] : [...uiMsgs]
          this.setScrollTop()
        },
        err => {
          console.error("getMessagesV2 error", this.conversation, err)
        },
      )
    },
    // 处理活动优惠商户数据
    handleActivityData(applicableMerchants) {
      let str = "···",
        len = 0
      let showArray = [
        ...applicableMerchants.filter(item => {
          if (len < 780) {
            len += item.merchantName.length * 20 + 30 + 8
            return true
          }
        }),
      ]
      if (len > 780) {
        showArray.push({ merchantName: str })
      }
      return showArray
    },
    findChatStatus(uiMsgs) {
      let arr = [...uiMsgs].reverse()
      let index = arr.findIndex(item => {
        return !item.ui.isMy
      })
      // 判断是否在等待AI回复中
      // 判断最后一条消息是否是AI发送
      if (index != -1 && arr[index] && arr[index].content.extra) {
        let data = JSON.parse(arr[index].content.extra)
        if (data.fromType == 2) {
          this.isLoading = uiMsgs[uiMsgs.length - 1].ui.isMy && uiMsgs[uiMsgs.length - 1].ui.sendStatus == "success" && !this.firstLoad
          this.isAi = true
          this.firstLoad = false
          this.loadingObj = {
            messageContent: {},
            ui: {
              showTime: false,
              time: "",
              headUrl: arr[index].ui.headUrl,
              isMy: false,
              isPlaying: false,
              isLoading: true,
              sendStatus: "success",
              content: "",
              type: "text",
            },
          }
          // Ai是否超时判断是否超时
          if (this.isLoading) {
            clearTimeout(this.aiTimeOutFn)
            this.aiTimeStatus = true
            this.timeOutFn()
          } else {
            this.aiTimeStatus = false
            clearTimeout(this.aiTimeOutFn)
          }
        } else {
          this.isLoading = false
          this.isAi = false
          this.firstLoad = false
          this.aiTimeStatus = false
          clearTimeout(this.aiTimeOutFn)
        }
      } else {
        this.firstLoad = false
        this.isLoading = false
        this.isAi = false
        this.aiTimeStatus = false
        clearTimeout(this.aiTimeOutFn)
      }
    },
    timeOutFn() {
      this.aiTimeOutFn = setTimeout(() => {
        if (!this.aiTimeStatus) return
        this.firstLoad = true
        common_ad.showToast({
          title: "回复超时",
        })
        this.showMessageList()
      }, 300000)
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
        this.chatElement.setScrollTop()
      }, 0)
    },
    onSendMessageEvent(content) {
      let textMsgContent = new TextMessageContent(content)
      this.sendMessage(textMsgContent)
    },
    sendMessage(messageContent) {
      messageContent.extra = {
        fromType: 1,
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
          item.content.type == 109 ||
          item.content.type == 1201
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
          headUrl: wfc.getUserInfo(m.from).portrait,
          isMy: m.direction === 0,
          isPlaying: false,
        }
        lastTimestamp = m.timeNum = numberValue(m.timestamp)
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
          item.content = m.messageContent.content.replace(/\\n/g, "\n")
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
          if (item.mcType == 1007) {
            console.log(item.mcObj)
            if (Array.isArray(item.mcObj.promotions)) {
              item.mcObj.promotions = item.mcObj.promotions.map(res => {
                res.showApplicableMerchants = this.handleActivityData(res.applicableMerchants)
                return res
              })
            }
          }
        } else {
          // TODO 更多消息类型处理
          item.type = "text"
          item.content = "未知消息，请手机端查看"
        }

        m.ui = item
        m.timeNum = numberValue(m.timestamp)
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
    async imLoginToGroup() {
      let data = {
        clientId: wfc.getClientId(),
        mallId: parseInt(this.$route.query.mallId),
        platform: 5,
        type: 2,
      }
      let { d, m } = await imLoginToGroup(data)
      return new Promise((resolve, reject) => {
        if (m == 1 && d.bizCode == 1) {
          sessionStorage.setItem("_token", d.data.token)
          sessionStorage.setItem("_userId", d.data.userId)
          sessionStorage.setItem("_targetId", d.data.targetId)
          let conversation = JSON.stringify({
            type: 1,
            line: this.mallId,
            conversationType: 1,
            target: d.data.targetId,
          })
          debugger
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
    login(token, userId, targetId) {
      return new Promise((resolve, reject) => {
        let conversation = JSON.stringify({
          type: 1,
          line: this.mallId,
          conversationType: 1,
          target: targetId,
        })
        this.conversationJson = conversation
        let conversationJson = JSON.parse(this.conversationJson)
        this.conversation = Object.assign(new Conversation(), conversationJson)
        resolve(conversation)
      })
    },
  },
}
</script>

<style lang="scss">
body {
  background: #f3f4f4 !important;
}
.unable {
  // opacity: 0.5;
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

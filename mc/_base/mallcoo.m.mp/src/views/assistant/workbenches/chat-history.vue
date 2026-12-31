<template>
  <div class="chat_main">
    <template>
      <div class="chat_main_top" v-if="currentUserInfo.displayName">
        <div class="chat_main_top_left">
          {{ currentUserInfo.displayName }}
          <span class="card_title card_title1" v-if="currentUserInfo.customerType == 1">@游客</span>
          <span class="card_title card_title2" v-if="currentUserInfo.customerType == 2">@普通会员</span>
          <span class="card_title card_title3" v-if="currentUserInfo.customerType == 3">@{{ currentUserInfo.mallCardName }}</span>
        </div>
      </div>
      <div class="chat_main_center" ref="main_view" @scroll="handleScroll" v-loading="loading">
        <div class="chat_main_center_list">
          <chat-item v-for="(item, index) in chatItems" :message="item" :ui="item.ui" :key="index"></chat-item>
        </div>
        <template v-if="!targetId || chatItems.length == 0">
          <el-empty :image-size="100" description="暂无数据"></el-empty>
        </template>
      </div>
    </template>
  </div>
</template>
<script>
import chatItem from "./chat-item"
import { formatImgUrl } from "@/utils/img"
import { getMessageHistoryApi } from "@/api/assistant"
import MessageConfig from "../wfc/client/messageConfig"
import TextMessageContent from "../wfc/messages/textMessageContent"
import ImageMessageContent from "../wfc/messages/imageMessageContent"
import mcImageMessageContent from "../wfc/messages/mcImageMessageContent"
import SoundMessageContent from "../wfc/messages/soundMessageContent"
import NotificationMessageContent from "../wfc/messages/notification/notificationMessageContent"
import CallStartMessageContent from "../wfc/av/messages/callStartMessageContent"
import ConferenceInviteMessageContent from "../wfc/av/messages/conferenceInviteMessageContent"
import mcMessageContent from "../wfc/messages/mcMessageContent"
import mixin from "./mixins"
export default {
  mixins: [mixin],
  props: {
    targetId: {
      type: String,
      default: "",
    },
    currentUserInfo: {
      type: Object,
      default() {
        return {}
      },
    },
  },
  watch: {
    targetId: {
      handler(newVal) {
        if (newVal) {
          this.cursor = null
          this.chatItems = []
          this.getMessageHistory()
        }
      },
      immediate: true,
    },
  },
  data() {
    return {
      pageHeight: 10,
      domain: process.env.VUE_APP_WEIXIN_DOMAIN,
      isRefreshing: false,
      refreshThreshold: 200,
      refreshY: 0,
      showHistory: false,
      iptHeight: 0,
      chatItems: [],
      cursor: null,
      loading: false,
    }
  },
  components: {
    chatItem,
  },
  created() {},
  mounted() {},
  methods: {
    async getMessageHistory(row = 0) {
      if (this.loading) return
      this.loading = true
      let data = {
        mallId: this.$route.query.mallId,
        // targetId: "8tgqmws2k",
        targetId: this.targetId,
        cursor: this.cursor,
        limit: 20,
      }
      let oldLen = this.chatItems.length
      try {
        let res = await getMessageHistoryApi(data)
        if (res.m == 1 && res?.d?.data?.data?.length > 0) {
          let chatList = this.hanldChatHistoryData(res.d.data.data.reverse())
          this.chatItems = [...chatList, ...this.chatItems]
          if (oldLen == 0) {
            this.setScrollTop()
          } else {
            this.setScrollTop(row)
          }
          this.cursor = res.d.data.nextCursor
        }
      } catch (error) {
        console.log(error)
      } finally {
        this.loading = false
      }
    },
    // 处理组装数据
    hanldChatHistoryData(chatArray) {
      return chatArray.map(item => {
        let contentClazz = MessageConfig.getMessageContentClazz(item.contentType)
        let content = new contentClazz()
        content.type = item.contentType
        content.content = item.messages[0]
        item.messageContent = content
        item = this.handleMessageItem(item)
        console.log(item)
        return item
      })
    },
    isValidJSON(str) {
      if (typeof str !== "string") {
        return false
      }

      try {
        JSON.parse(str)
        // 确保解析后的结果不是基本类型（可选，根据需求调整）
        // 如果希望必须是对象或数组，可以添加：&& typeof result === 'object' && result !== null
        return true
      } catch (e) {
        return false
      }
    },
    handleMessageItem(m) {
      let item = {
        isMy: m.fromType == 3,
        nickName: m.displayName,
        time: m.sendTime,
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
        item.notification = m.messageContent.content
      } else if (m.messageContent instanceof CallStartMessageContent) {
        item.type = "callStart"
        item.content = m.messageContent.digest()
      } else if (m.messageContent instanceof ConferenceInviteMessageContent) {
        item.type = "conferenceInvite"
        item.content = m.messageContent.digest()
      } else if (m.messageContent instanceof mcMessageContent || m.messageContent instanceof mcImageMessageContent) {
        console.log(m)
        // item.content = m.messageContent.content.replace(/\\n/g, "\n")
        item.type = "mc"
        item.mcType = m.messageContent.type
        item.mcObj = {}
        if (Array.isArray(m.messages)) {
          m.messages.forEach(aitem => {
            if (this.isValidJSON(aitem)) {
              item.mcObj = { ...item.mcObj, ...JSON.parse(aitem) }
            } else {
              item.mcObj.text = aitem
            }
          })
        }
        item.content = item.mcObj.text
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
      // if (m.content && m.content.extra) {
      //   try {
      //     let extra = JSON.parse(m.content.extra)
      //     if (extra.fromType == 2 || extra.fromType == 4) {
      //       item.nickName = "AI"
      //     } else if (extra.fromType == 3) {
      //       item.nickName = this.userInfo.name
      //     } else if (extra.fromType == 1) {
      //       item.nickName = this.currentUserInfo.displayName
      //     } else {
      //       item.nickName = "--"
      //     }
      //   } catch (error) {
      //     console.log("取昵称出错")
      //   }
      // }
      m.ui = item
      m.timeNum = m.timestamp
      m.muid = m.messageUid
      m.timeNow = Date.now() - 300000
      return m
    },
    splitMessage(item) {
      const pattern = /\{\d+\}/g
      item.content = item.content.split(pattern)
      return item
    },
    handleTouchStart(event) {
      this.initialTouchY = event.touches[0].clientY
    },
    handleTouchMove(event) {
      this.refMainView = this.refMainView || this.$refs["main_view"]
      if (this.showHistory || this.refMainView.scrollTop > 0) return
      if (!this.isRefreshing && this.initialTouchY > 0) {
        this.currentTouchY = event.touches[0].clientY
        const pullDistance = this.initialTouchY - this.currentTouchY
        this.refreshY =
          this.currentTouchY - this.initialTouchY > 0
            ? (this.currentTouchY - this.initialTouchY) * 0.25 > 50
              ? 50
              : (this.currentTouchY - this.initialTouchY) * 0.25
            : 0
        if (pullDistance > this.refreshThreshold) {
          console.log("阻止默认滚动行为")
          event.preventDefault() // 阻止默认滚动行为
        }
      }
    },
    refreshData() {
      this.isRefreshing = true
      setTimeout(() => {
        this.isRefreshing = false
        this.refreshY = 0
        this.showHistory = true
      }, 1000)
    },
    getMiniProgramQrCodeUrl() {},
    formatImgUrl(path, type = 0) {
      // type == 0 活动 1 商户 2 团购 3 优惠
      let noImage = [
        "sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png",
        "sp_mall/71/oa/33/7e-ad08-4fc7-8174-b8b70f34d9e8.png",
        "sp_mall/7f/o6/33/72-66c5-4b85-9626-4c6e47cacae3.png",
        "sp_mall/77/o5/3e/72-0785-4734-b55c-83b38a7acbb9.png",
      ]
      if (!path) {
        return formatImgUrl(noImage[type])
      } else {
        return path.includes("http") ? path : formatImgUrl(path)
      }
    },
    getChatList() {},
    imageClickEvent(e) {
      console.log(e)
    },
    handleScroll() {
      const container = this.$refs["main_view"]
      console.log(1)
      if (container.scrollTop === 0) {
        console.log(container.scrollHeight)
        // this.$emit("showMoreList", container.scrollHeight)
        this.getMessageHistory(container.scrollHeight)
      } else if (container.scrollTop === 0) {
        this.setScrollTop(container.scrollHeight)
      }
    },
    setScrollTop(row) {
      const container = this.$refs["main_view"]
      this.$nextTick(() => {
        if (row && container) {
          container.scrollTop = container.scrollHeight - row
        } else if (container) {
          container.scrollTop = this.chatItems.length * 10000000
        }
      })
    },
  },
}
</script>
<style lang="scss" scoped>
body {
  width: 100%;
}
.chat_main {
  display: flex;
  flex-direction: column;
  height: 100%;
  max-height: 100vh;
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
  .chat_main_top {
    min-width: 400px;
    height: 48px;
    flex: 0 0 48px;
    background: #f5f6f9;
    border-radius: 4px;
    display: flex;
    align-items: center;
    padding: 0 12px;
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    text-align: left;
    line-height: 24px;
    font-weight: 500;
    justify-content: space-between;
    &_left {
    }
    &_right {
    }
    .card_title {
      font-family: PingFangSC-Regular;
      font-size: 14px;
      text-align: left;
      line-height: 22px;
      font-weight: 400;
      margin-left: 4px;
    }
    .card_title2 {
      color: #1677ff;
    }
    .card_title1 {
      color: #52c41a;
    }
    .card_title3 {
      color: #faad14;
    }
  }
  .chat_main_center {
    flex: 1;
    overflow: auto;
    padding: 12px;
  }
  .chat_main_bottom {
    margin: 12px;
    flex: 0 0 100px;
    background: #fff;
    border: 1px solid #ebeef5;
    border-radius: 4px;
    position: relative;
    .ai_pop {
      width: 342px;
      height: 480px;
      position: absolute;
      z-index: 9;
      right: 0px;
      bottom: 50px;
      background-image: linear-gradient(141deg, #fff4f5 0%, #ffffff 100%);
      border: 2px solid #9f2881;
      box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
      border-radius: 6px;
      padding: 12px 10px;
      display: flex;
      flex-direction: column;

      .ai_pop_content {
        flex: 1;
        overflow: auto;
      }
      .ai_pop_confirm_btn {
        padding-top: 10px;
        flex: 0 0 auto;
        .el-button {
          width: 100%;
          font-weight: 500;
        }
      }
    }
    .ai_text {
      font-family: PingFangSC-Medium;
      font-size: 12px;
      color: #303133;
      text-align: left;
      line-height: 20px;
      text-shadow: 0 2px 4px rgba(0, 0, 0, 0.07);
      font-weight: 500;
      cursor: pointer;
      .aiReply_img {
        width: 90px;
        height: 24px;
      }
    }
    .button_list {
      position: absolute;
      bottom: 12px;
      left: 0;
      width: 100%;
      display: flex;
      justify-content: flex-end;
      align-items: center;
      padding: 0 12px;
      .file_btn {
        font-size: 18px;
        color: #909399;
        margin-left: 12px;
        margin-right: 12px;
        padding-right: 12px;
        position: relative;
        cursor: pointer;
        .file_img {
          width: 24px;
          height: 24px;
        }
        .line {
          width: 1px;
          height: 16px;
          background: #d8d8d8;
          position: absolute;
          right: 0;
          top: 50%;
          transform: translateY(-50%);
        }
      }
    }
  }
}
.el-textarea textarea {
  border: none !important;
}
</style>

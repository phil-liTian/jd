<template>
  <div class="chat_main">
    <template v-if="conversation.target">
      <div class="chat_main_top">
        <div class="chat_main_top_left" v-if="currentType == 1">
          {{ currentUserInfo.displayName }}
          <span class="card_title card_title1" v-if="currentUserInfo.customerType == 1">@游客</span>
          <span class="card_title card_title2" v-if="currentUserInfo.customerType == 2">@普通会员</span>
          <span class="card_title card_title3" v-if="currentUserInfo.customerType == 3">@{{ currentUserInfo.mallCardName }}</span>
        </div>
        <div class="chat_main_top_left" v-if="currentType == 2">客服助手</div>
        <div class="chat_main_top_right">
          <el-button v-if="currentType == 1 && currentTargetId == conversation.target" @click="endChat" size="mini" icon="el-icon-switch-button"
            >结束会话</el-button
          >
        </div>
      </div>
      <div class="chat_main_center" ref="main_view" @scroll="handleScroll">
        <div class="chat_main_center_list">
          <chat-item v-for="(item, index) in chatItems" :message="item" :ui="item.ui" :key="index"></chat-item>
        </div>
      </div>
      <div :class="['chat_main_bottom', currentTargetId != conversation.target ? 'hidden' : '']">
        <el-input
          type="textarea"
          @focus="textareaFocus"
          @keydown.native.enter.exact.prevent="sendMsg"
          :rows="5"
          placeholder="输入咨询内容"
          v-model="textarea"
          resize="none"
        ></el-input>
        <div class="button_list">
          <template v-if="currentType == 1">
            <div class="ai_text" @click="aiReply">
              <img class="aiReply_img" src="https://i1.mallcoo.cn/sp_mall/851fp7a9-4b21-45ed-bc76-ebcd114d8bf1.png" alt="" />
            </div>
            <div class="file_btn">
              <img class="file_img" src="https://i1.mallcoo.cn/sp_mall/831dp994-1695-409b-ad27-e3bbbe67850b.png" alt="" />
              <div class="line"></div>
            </div>
          </template>
          <div>
            <el-button type="primary" @click.enter="sendMsg" :disabled="textarea.length == 0 || aiLoading">发送</el-button>
          </div>
          <!-- ai建议回复弹窗 -->
          <div class="ai_pop" v-if="aiPopStatus" v-click-outside="() => (aiPopStatus = false)">
            <div class="ai_pop_content">
              <mc-message :message="replayMessageObj" v-if="replayMessageObj.ui.type && replayMessageObj.ui.type != 'text'"></mc-message>
              <div v-html="replayMessageObj.ui.content" v-if="replayMessageObj.ui.type == 'text'"></div>
            </div>
            <div class="ai_pop_confirm_btn"><el-button @click="acceptAiReply">采纳</el-button></div>
          </div>
        </div>
      </div>
    </template>
    <template v-if="!conversation.target">
      <el-empty :image-size="100" description="暂无会话"></el-empty>
    </template>
  </div>
</template>
<script>
import chatItem from "./chat-item"
import { formatImgUrl } from "@/utils/img"
import { getMiniProgramQrCodeUrl, aiReplyApi, acceptAiReplyApi } from "@/api/assistant"
import mcMessage from "./component/mc-message.vue"
import mixin from "./mixins"
export default {
  mixins: [mixin],
  props: {
    chatItems: Array,
    conversation: Object,
    userChatList: Array,
    currentTargetId: String,
    aiLoading: Boolean,
    currentUserInfo: {
      type: Object,
      default: () => {
        return {}
      },
    },
    currentType: {
      type: Number,
      default: 1,
    },
  },
  data() {
    return {
      textarea: "",
      pageHeight: 10,
      code_img: "",
      code_pop_status: false,
      domain: process.env.VUE_APP_WEIXIN_DOMAIN,
      isRefreshing: false,
      refreshThreshold: 200,
      refreshY: 0,
      showHistory: false,
      iptHeight: 0,
      aiPopStatus: false,
      refMainView: {},
      replayMessageId: "",
      replayMessageObj: {
        ui: {},
      },
    }
  },
  components: {
    chatItem,
    mcMessage,
  },
  created() {},
  mounted() {},
  methods: {
    async aiReply() {
      let data = {
        mallId: this.$route.query.mallId,
        targetId: this.currentTargetId,
      }
      try {
        let res = await aiReplyApi(data)
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.replayMessageObj = { ...this.handleReplyData(res.d.data) }
          this.aiPopStatus = true
        } else {
          this.$message.error(res.d.msg)
        }
      } catch (error) {
        this.$message.error("生成失败")
      }
    },
    async acceptAiReply() {
      let data = {
        kfId: this.$parent.userInfo.id,
        mallId: this.$route.query.mallId,
        messageId: this.replayMessageId,
        targetId: this.currentTargetId,
      }
      try {
        let res = await acceptAiReplyApi(data)
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$message.success("采纳成功")
          this.aiPopStatus = false
        }
      } catch (error) {
        this.$message.error("采纳失败")
      }
    },
    handleReplyData(data) {
      let messageObj = {
        content: "",
        ui: {
          domain: process.env.VUE_APP_WEIXIN_DOMAIN,
          mallId: this.$route.query.mallId,
        },
      }
      this.replayMessageId = data.messageId
      let replayMessagesArr = data.messages
      if (Array.isArray(replayMessagesArr) && replayMessagesArr.length > 1) {
        replayMessagesArr.forEach(item => {
          if (item.type == 1) {
            messageObj.ui.content = item.content
          } else if (item.type == 2) {
            messageObj.ui.mcObj = item.data
            messageObj.ui.mcType = item.data.messageType
            messageObj.ui.type = "mc"
          }
        })
      } else if (Array.isArray(replayMessagesArr) && replayMessagesArr.length == 1) {
        messageObj.ui = {
          ...messageObj.ui,
          content: replayMessagesArr[0].content,
          type: "text",
        }
      }
      return messageObj
    },
    textareaFocus() {
      this.setScrollTop()
    },
    sendMsg() {
      this.$emit("sendMessageEvent", this.textarea)
      this.textarea = ""
    },
    gotoFunction({ type, url }) {
      let currentUser = this.userChatList.find(item => {
        return item.targetId == this.currentTargetId
      })
      if (type == 1) {
        this.$router.push({
          path: "/m/assistant/userInfo",
          query: {
            uid: currentUser.uid,
          },
        })
      } else if (type == 2) {
        window.location.href = `/m/assistant/userInfo?uid=${currentUser.uid}`
      } else if (type == 3) {
        this.$router.push({
          path: "/m/assistant/chatlist",
          query: {
            uid: currentUser.uid,
            mallId: this.$route.query.mallId,
            kfId: this.$route.query.kfId,
          },
        })
      } else if (type == 4) {
        window.location.href = url
      }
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
    iptHeightChange(row) {
      this.iptHeight = row
      // this.$nextTick(() => {
      //   this.setScrollTop()
      // })
    },
    handleTouchEnd() {
      if (this.initialTouchY > 0 && this.currentTouchY - this.initialTouchY > this.refreshThreshold) {
        this.refreshData()
      } else {
        this.refreshY = 0
        this.isRefreshing = false
      }

      // 重置触摸坐标
      this.initialTouchY = 0
      this.currentTouchY = 0
    },
    refreshData() {
      this.isRefreshing = true
      setTimeout(() => {
        this.isRefreshing = false
        this.refreshY = 0
        this.showHistory = true
        // this.$nextTick(() => {
        //   this.setScrollTop()
        // })
      }, 1000)
    },
    async gotoPage(url) {
      let data = {
        mallId: this.$route.query.mallId,
        url: encodeURIComponent(url),
      }
      let { d, m } = await getMiniProgramQrCodeUrl(data)
      if (m == 1 && d.bizCode == 1) {
        this.code_pop_status = true
        this.code_img = `${this.domain}a/home/service/CreateQrCode?code=${encodeURIComponent(d.data.url)}&w=440&h=440`
      } else {
        this.$message.error(d.msg)
      }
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
      if (container.scrollTop === 0) {
        console.log(container.scrollHeight)
        this.$emit("showMoreList", container.scrollHeight)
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
    onSendMessageEvent(e) {
      let content = e.detail.value
      this.$emit("sendMessageEvent", content)
    },
    closeExtra() {
      this.$refs["chat-input"].closeExtra()
    },
    resendMsgEvent(e) {
      let content = e.detail.value
      this.$emit("resendMsgEvent", content)
    },
    showMessageList() {
      this.$emit("showMessageList")
    },
    changeChat(item) {
      this.$emit("changeChat", item)
    },
    endChat() {
      this.$confirm("确定结束会话吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.$emit("endChat")
        })
        .catch(() => {
          console.log("取消")
        })
    },
    chatspanItemClickEvent() {},
  },
}
</script>
<style lang="scss" scoped>
.chat_main {
  display: flex;
  flex-direction: column;
  height: 100%;
  .chat_main_top {
    min-width: 648px;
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

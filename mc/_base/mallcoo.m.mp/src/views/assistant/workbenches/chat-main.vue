<template>
  <div class="chat_main">
    <template v-if="conversation.target">
      <div class="chat_main_top">
        <div class="chat_main_top_left" v-if="currentType == 1 && chatItems && chatItems.length > 0">
          {{ currentUserInfo.displayName }}
          <span class="user-info" v-if="userNameGender" v-html="userNameGender"></span>
          <span class="card_title card_title1" v-if="currentUserInfo.customerType == 1">@游客</span>
          <span class="card_title card_title2" v-if="currentUserInfo.customerType == 2">@普通会员</span>
          <span class="card_title card_title3" v-if="currentUserInfo.customerType == 3">@{{ currentUserInfo.mallCardName }}</span>
        </div>
        <div class="chat_main_top_left" v-if="currentType == 2">客服助手</div>
        <div class="chat_main_top_right">
          <el-button v-if="currentType == 1 && currentTargetId == conversation.target" @click="transferShow = true" size="mini" icon="el-icon-refresh-left"
            >转接</el-button
          >
          <el-button v-if="currentType == 1 && currentTargetId == conversation.target" @click="endChat" size="mini" icon="el-icon-switch-button"
            >结束会话</el-button
          >
        </div>
      </div>
      <div class="chat_main_center" ref="main_view" @scroll="handleScroll">
        <div :class="['chat_main_center_list', currentTargetId != conversation.target && currentType == 1 ? 'hidden' : '']">
          <chat-item v-for="(item, index) in chatItems" @showHistory="showHistoryFn" :message="item" :ui="item.ui" :key="index"></chat-item>
        </div>
      </div>
      <div :class="['chat_main_bottom', currentTargetId != conversation.target && currentType == 1 ? 'hidden' : '']">
        <el-input
          ref="replyTextarea"
          type="textarea"
          @focus="textareaFocus"
          @keydown.native.enter.exact.prevent="sendMsg"
          @input="handleTextareaInput"
          @keyup.native="handleKeyup"
          :rows="5"
          placeholder="请输入咨询内容，“/”可唤出快捷短语"
          v-model="textarea"
          resize="none"
        ></el-input>
        <div class="button_list">
          <template v-if="currentType == 1">
            <div class="ai_text" @click="aiReply" v-loading="aiReplayLoading">
              <img class="aiReply_img" src="https://i1.mallcoo.cn/sp_mall/851fp7a9-4b21-45ed-bc76-ebcd114d8bf1.png" alt="" />
            </div>
            <div class="file_btn">
              <uploader v-model="uploadImgArrFileList" :after-read="handleFileChange" :preview-image="false" ResultType="file" accept="image/*, video/*">
                <img class="file_img" src="https://i1.mallcoo.cn/sp_mall/831dp994-1695-409b-ad27-e3bbbe67850b.png" alt="" />
              </uploader>
              <div class="line"></div>
            </div>
          </template>
          <div>
            <el-button type="primary" @click.enter="sendMsg" :disabled="textarea.length == 0 || aiLoading">发送</el-button>
          </div>
          <!-- ai建议回复弹窗 -->
          <div class="ai_pop" v-if="aiPopStatus" v-click-outside="closeAiPop">
            <div class="ai_pop_content">
              <mc-message :message="replayMessageObj" v-if="replayMessageObj.ui.type && replayMessageObj.ui.type != 'text'"></mc-message>
              <div v-html="replayMessageObj.ui.content" v-if="replayMessageObj.ui.type == 'text'"></div>
            </div>
            <div class="ai_pop_confirm_btn"><el-button @click="acceptAiReply">采纳</el-button></div>
          </div>
          <!-- 快捷用语弹窗 -->
          <div class="quick_reply_pop" v-show="quickReplyPopStatus" v-click-outside="closeQuickReplyPop">
            <reply-component :kf-id="kfId" :search-keyword="searchKeyword" @select-reply="handleSelectQuickReply" />
          </div>
        </div>
      </div>
    </template>
    <template v-if="!conversation.target || currentTargetId != conversation.target">
      <el-empty :image-size="100" description="暂无会话"></el-empty>
    </template>
    <template>
      <transfer :targetId="conversation.target" :kfId="kfId" :show.sync="transferShow" />
    </template>
  </div>
</template>
<script>
import chatItem from "./chat-item"
import { formatImgUrl } from "@/utils/img"
import { getMiniProgramQrCodeUrl, aiReplyApi, acceptAiReplyApi } from "@/api/assistant"
import mcMessage from "./component/mc-message.vue"
import mcImageMessageContent from "../wfc/messages/mcImageMessageContent"
import Message from "../wfc/messages/message"
import transfer from "./component/transfer.vue"
import replyComponent from "./component/reply.vue"
import { uploader } from "vant"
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
    kfId: {
      type: Number,
      default: 0,
    },
    currentType: {
      type: Number,
      default: 1,
    },
  },
  watch: {
    conversation: {
      handler() {
        this.textarea = ""
      },
    },
    currentUserInfo: {
      handler() {
        // 当 currentUserInfo 的任何属性发生变化时，计算属性 userNameGender 会自动重新计算
        // 这里使用深度监听，确保对象内部属性的变化也能被捕捉到
      },
      deep: true,
    },
  },
  data() {
    return {
      transferShow: false,
      uploadImgArrFileList: [],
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
      quickReplyPopStatus: false,
      lastSlashIndex: -1, // 记录最后一个 / 的位置
      searchKeyword: "", // 搜索关键词
      cursorPosition: 0, // 光标位置
      refMainView: {},
      replayMessageId: "",
      aiReplayLoading: false,
      replayMessageObj: {
        ui: {},
      },
    }
  },
  components: {
    chatItem,
    mcMessage,
    uploader,
    transfer,
    replyComponent,
  },
  computed: {
    userNameGender() {
      // 深度访问所有需要依赖的属性，确保 Vue 能追踪到变化
      const userName = this.currentUserInfo.userName
      const userGender = this.currentUserInfo.userGender

      // 根据性别代码获取对应的符号
      const genderSymbol = userGender == 1 ? "♂" : userGender == 2 ? "♀" : ""
      const genderColor = userGender == 1 ? "#409EFF" : userGender == 2 ? "#FF69B4" : ""
      console.log(userName, userGender, ">>>>>>>>>>>")
      // 根据规则构建显示文本
      if (userName && userGender) {
        // 有姓名有性别：姓名（男/女）
        return `(${userName}<span style="color: ${genderColor}">${genderSymbol}</span>)`
      } else if (userName && !userGender) {
        // 没姓名有性别：（男/女）
        return `(${userName})`
      } else if (!userName && userGender) {
        // 没姓名有性别：（男/女）
        return `(<span style="color: ${genderColor}">${genderSymbol}</span>)`
      } else {
        // 其他情况（有姓名没性别、都没有）：置空
        return ""
      }
    },
  },
  created() {},
  mounted() {},
  methods: {
    showHistoryFn(id) {
      this.$emit("showHistory", id)
    },
    closeAiPop() {
      this.aiPopStatus = false
      this.replayMessageId = ""
      this.replayMessageObj = {
        ui: {},
      }
    },
    closeQuickReplyPop() {
      this.quickReplyPopStatus = false
    },
    handleSelectQuickReply(content) {
      // 替换输入框中的 /到光标位置 为选中的完整短语
      const currentText = this.textarea
      let slashIndex = this.lastSlashIndex

      // 如果记录的 / 位置有效且该位置确实是 /
      if (slashIndex !== -1 && currentText[slashIndex] === "/") {
        // 只替换 / 到光标位置的内容为选中的完整短语
        const beforeSlash = currentText.substring(0, slashIndex)
        const afterCursor = currentText.substring(this.cursorPosition)
        this.textarea = beforeSlash + content + afterCursor
      } else {
        // 如果没有找到 /，直接添加到当前内容后面
        this.textarea = currentText + content
      }

      this.quickReplyPopStatus = false
      this.lastSlashIndex = -1
      this.searchKeyword = ""

      // 保持输入框焦点
      this.$nextTick(() => {
        this.$refs.replyTextarea.focus()
        // 将光标设置到替换内容之后
        const newCursorPos = slashIndex !== -1 ? slashIndex + content.length : currentText.length + content.length
        this.$refs.replyTextarea.$refs.textarea.setSelectionRange(newCursorPos, newCursorPos)
      })
    },
    async aiReply() {
      if (this.aiReplayLoading) return
      let data = {
        mallId: this.$route.query.mallId,
        targetId: this.currentTargetId,
      }
      this.aiReplayLoading = true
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
      } finally {
        this.aiReplayLoading = false
      }
    },
    async handleFileChange(file) {
      const formData = new FormData()
      formData.append("file", file.file)
      formData.append("folder", "sp_mall")
      formData.append("authType", "3")
      // 这里使用 fetch API 来上传文件
      fetch(`${process.env.VUE_APP_UPLOAD_API}`, {
        method: "POST",
        body: formData,
        headers: {
          accept: "*/*",
          SSOCookie: "ec051478-0f40-41fb-8377-6c013baba427",
        },
      })
        .then(response => response.json())
        .then(data => {
          console.log("文件上传成功：", data)
          let type = this.checkResourceType(data.fullPath)
          if (type == "image" || type == "video") {
            this.$emit("sendMedia", {
              type,
              content: data.fullPath,
            })
          } else {
            this.$message.error("不支持的文件类型")
          }
        })
        .catch(error => {
          this.$message.error("文件上传失败")
          console.error("文件上传失败：", error)
        })
    },
    checkResourceType(url) {
      if (!url) return "unknown"
      // 转换为小写以便比较
      const lowerUrl = url.toLowerCase()
      // 常见的图片扩展名
      const imageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg"]
      // 常见的视频扩展名
      const videoExtensions = [".mp4", ".webm", ".ogg", ".mov", ".avi", ".wmv", ".flv", ".mkv"]
      // 检查URL是否包含图片扩展名
      const isImage = imageExtensions.some(ext => lowerUrl.includes(ext))
      if (isImage) return "image"
      // 检查URL是否包含视频扩展名
      const isVideo = videoExtensions.some(ext => lowerUrl.includes(ext))
      if (isVideo) return "video"
      // 如果还是无法判断，返回unknown
      return "unknown"
    },
    async sendFile(conversation, file) {
      let base64Data = file
      let msg = new Message()
      msg.conversation = conversation
      const fileMcPath = await this.uploadMcImage(base64Data)
      console.log(fileMcPath)
      this.sendImageMessage(fileMcPath, conversation)
    },
    sendImageMessage(fileMcPath, conversation) {
      let msg = new Message()
      msg.conversation = conversation
      let messageContent = new mcImageMessageContent(fileMcPath)
      msg.messageContent = messageContent
      console.log(msg)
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
    handleTextareaInput() {
      // 监听输入框内容变化，当输入 / 时唤起快捷用语弹窗
      this.$nextTick(() => {
        this.updateKeywordFromCursor()
      })
    },
    handleKeyup() {
      // 监听键盘事件，更新光标位置
      this.$nextTick(() => {
        this.updateKeywordFromCursor()
      })
    },
    updateKeywordFromCursor() {
      // 根据当前光标位置更新关键词
      const textarea = this.$refs.replyTextarea.$refs.textarea
      if (!textarea) return

      const cursorPos = textarea.selectionStart
      this.cursorPosition = cursorPos
      const value = this.textarea

      // 从光标位置向前查找最后一个 /
      let slashIndex = -1
      for (let i = cursorPos - 1; i >= 0; i--) {
        if (value[i] === "/") {
          slashIndex = i
          break
        }
        // 如果遇到空格或换行，停止查找
        if (value[i] === " " || value[i] === "\n" || value[i] === "\r") {
          break
        }
      }

      if (slashIndex !== -1) {
        // 记录 / 的位置
        this.lastSlashIndex = slashIndex

        // 提取 / 到光标位置的内容作为搜索关键词
        const keyword = value.substring(slashIndex + 1, cursorPos)

        // 检查关键词是否包含特殊字符
        if (keyword && !/[!@#$%^&*(),.?":{}|<>]/.test(keyword)) {
          this.searchKeyword = keyword
          this.quickReplyPopStatus = true
        } else if (!keyword) {
          // 如果关键词为空，显示所有快捷用语
          this.searchKeyword = ""
          this.quickReplyPopStatus = true
        } else {
          // 如果包含特殊字符，关闭弹窗
          this.searchKeyword = ""
          this.quickReplyPopStatus = false
        }
      } else {
        // 如果没有找到 /，关闭弹窗
        this.lastSlashIndex = -1
        this.searchKeyword = ""
        this.quickReplyPopStatus = false
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.chat_main {
  display: flex;
  flex-direction: column;
  height: 100%;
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
    .user-info {
      // margin-left: 3px;
      font-size: 14px;
      font-weight: 400;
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
  .quick_reply_btn {
    font-family: PingFangSC-Medium;
    font-size: 12px;
    color: #303133;
    text-align: left;
    line-height: 20px;
    text-shadow: 0 2px 4px rgba(0, 0, 0, 0.07);
    font-weight: 500;
    cursor: pointer;
    margin-left: 12px;
    display: flex;
    align-items: center;
    gap: 4px;

    &:hover {
      color: #409eff;
    }
  }
}
.el-textarea textarea {
  border: none !important;
}
.quick_reply_pop {
  width: 375px;
  position: absolute;
  left: 0;
  top: -370px;
  border: 1px solid #409eff;
  border-radius: 4px;
  // border-bottom: none;
}
</style>

<template>
  <div class="assistant_main" v-loading="allLoading" element-loading-text="连接中">
    <!-- <div><el-button @click="getMessageHistory">获取聊天记录</el-button></div> -->
    <div class="assistant_tabs">
      <div v-if="userInfo.id" :class="['assistant_tabs_li', currentType == 1 ? 'active' : '']" @click="changeType(1)">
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
          <div class="transfer_main" v-if="userListType == 1">
            <el-tooltip class="item" effect="dark" content="批量转接" placement="bottom">
              <img class="transfer_main_img" src="https://i1.mallcoo.cn/sp_mall/8e67ya2e-7caf-4de1-bbcc-7d4c2d045f8f.png" @click="toggleBatchTransfer" alt="" />
            </el-tooltip>
          </div>
          <div class="tabs">
            <div :class="['tabs_li', userListType == 1 ? 'active' : '']" @click="changeUserListType(1)">
              当前接待 {{ countObj.inReceptionNum }}
              <div class="tab_li_tips">{{ countObj.queuingNum }}人排队</div>
            </div>
            <div :class="['tabs_li', userListType == 2 ? 'active' : '']" @click="changeUserListType(2)">完成接待</div>
          </div>
          <!-- 排序选项 -->
          <div class="sort_options">
            <div :class="['sort_tab', sortType == 1 ? 'active' : '']" @click="handleSortChange(1)">
              对话时间
              <span class="sort_actions">
                <i :class="['sort_icon', 'el-icon-caret-top', sortType == 1 && sortOrder == 1 ? 'active' : '']" @click.stop="changeSortOrder(1, 1)"></i>
                <i :class="['sort_icon', 'el-icon-caret-bottom', sortType == 1 && sortOrder == 2 ? 'active' : '']" @click.stop="changeSortOrder(1, 2)"></i>
              </span>
            </div>
            <div :class="['sort_tab', sortType == 2 ? 'active' : '']" @click="handleSortChange(2)">
              接入时间
              <span class="sort_actions">
                <i :class="['sort_icon', 'el-icon-caret-top', sortType == 2 && sortOrder == 1 ? 'active' : '']" @click.stop="changeSortOrder(2, 1)"></i>
                <i :class="['sort_icon', 'el-icon-caret-bottom', sortType == 2 && sortOrder == 2 ? 'active' : '']" @click.stop="changeSortOrder(2, 2)"></i>
              </span>
            </div>
          </div>
        </div>
        <!-- 接待列表 -->
        <div class="chat_list">
          <chat-list
            :userChatList="userChatList"
            :targetId="userListType == 1 ? conversation.target : historyTargetId"
            @changeCurrentConversation="changeCurrentConversation"
            :total="historyTotal"
            :chatListLoading="chatListLoading"
            :userListType="userListType"
            @scrollToBottom="chatListScrollToBottom"
            :isBatchTransferMode="isBatchTransferMode"
            :selectedSessions="selectedSessions"
            @updateSelectedSessions="updateSelectedSessions"
          />
          <div class="transfer_btn_main" v-show="isBatchTransferMode">
            <div class="transfer_btn_main_left">
              <el-checkbox v-model="allChecked" @change="handleSelectAll"></el-checkbox>
              <div class="transfer_btn_main_left_content">
                <div class="transfer_btn_main_left_content_font">全选</div>
                <div class="transfer_btn_main_left_content_font transfer_btn_main_left_content_f1">已选{{ selectedSessions.length }}人</div>
              </div>
            </div>
            <div class="transfer_btn_main_right">
              <el-button size="mini" @click="cancelBatchTransfer">取消</el-button>
              <el-button type="primary" size="mini" @click="handleBatchTransfer" :disabled="selectedSessions.length === 0">转接</el-button>
            </div>
          </div>
        </div>
      </div>
      <div class="right" v-show="userListType == 1 || currentType == 2">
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
          @sendMedia="sendMedia"
          :currentUserInfo="currentUserInfo"
          @changeChat="changeChat"
          @showHistory="showHistoryFn"
          :kfId="userInfo.id"
          :currentTargetId="currentTargetId"
        />
      </div>
      <div class="right" v-if="userListType == 2 && currentType == 1">
        <chat-history :currentUserInfo="currentHistoryUserInfo" :targetId="historyTargetId" />
      </div>
      <div class="right_sider">
        <!-- <el-button @click="drawer = true" type="primary" style="margin-left: 16px;">
          打开工具
        </el-button> -->
        <chat-right-sider ref="chatRightSiderRef" :kfId="userInfo.id" @send="handleSend" @update:aiContent="handleAiContent" />
      </div>
      <!-- <el-drawer title="工具弹窗" :visible.sync="drawer" size="65%"> </el-drawer> -->
    </div>
    <!-- 查看历史弹窗 -->
    <el-dialog title="查看历史" :visible.sync="showHistory" width="800px">
      <div style="height: 600px;overflow: auto;">
        <chat-history :targetId="showHistoryTargetId" />
      </div>
    </el-dialog>
    <!-- 批量转接弹窗 -->
    <transfer
      :show.sync="showBatchTransferDialog"
      :kfId="userInfo.id"
      :targetId="selectedSessions.join(',')"
      :isBatchTransfer="true"
      @clearSelection="cancelBatchTransfer"
    />
  </div>
</template>
<script>
import chatList from "./chat-list"
import chatMain from "./chat-main"
import chatHistory from "./chat-history.vue"
import ChatRightSider from "./component/chatRightSider/index.vue"
import transfer from "./component/transfer.vue"
import mwfc from "../wfc/client/wfc"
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
import { getChatKfListApi, conversationRead, imLoginToGroup, getKfInfo, getCount, updateKfState } from "@/api/assistant"
import { endChat } from "@/api/assistant"
import { formatImgUrl } from "@/utils/img"
import kfPop from "./component/kf-pop.vue"
let wfc = mwfc || window.__wfc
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
      currentHistoryUserInfo: {},
      currentType: 1, // 1 线上咨询 2 客服助理
      kfTargetId: "", // 客服助理的targetId
      userTargetId: "", // 客户的targetId
      allLoading: true, // 全局loading，等待im连接成功
      userListType: 1, // 1 当前接待 2 完成接待
      aiLoading: false,
      drawer: false,
      historyTargetId: "",
      chatListPageIndex: 1,
      historyTotal: 0,
      chatListLoading: false,
      showHistory: false,
      showHistoryTargetId: "",
      sortType: 1, // 1 对话时间 2 接入时间
      sortOrder: 1, // 1 升序（正序）2 降序（倒序），默认降序
      allChecked: false,
      isBatchTransferMode: false, // 批量转接模式
      selectedSessions: [], // 选中的会话ID数组
      showBatchTransferDialog: false, // 批量转接弹窗
      showLeaveConfirmDialog: false, // 离开确认弹窗
      leaveConfirmEvent: null, // 存储离开事件
    }
  },
  provide() {
    return {
      getCurrentType: () => this.currentType,
    }
  },
  computed: {
    // 计算属性：判断是否有正在进行的接待
    hasActiveReception() {
      return this.userListType === 1 && this.userChatList && this.userChatList.length > 0
    },
  },
  beforeDestroy() {
    // 组件销毁前清除定时器
    if (this.timer) {
      clearInterval(this.timer)
      this.timer = null
    }
    // 移除beforeunload事件监听
    window.removeEventListener("beforeunload", this.handleBeforeUnload)
  },
  components: {
    chatList,
    chatMain,
    kfPop,
    ChatRightSider,
    chatHistory,
    transfer,
  },
  async created() {
    this.init()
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

    // 添加beforeunload事件监听
    window.addEventListener("beforeunload", this.handleBeforeUnload)

    if (this.userInfo.id) {
      clearInterval(this.timer)
      this.timer = setInterval(() => {
        this.getCount()
        // if (this.userListType == 2) {
        //   this.getChatList()
        // }
      }, 3000)
    }
  },

  destroyed() {
    wfc.eventEmitter.removeListener("connectionStatusChanged", this.onConnectionStatusChange)
    wfc.eventEmitter.removeListener("receiveMsg", this.onReceiveMessage)
    wfc.eventEmitter.removeListener("msgReceived", this.onReceiveMessage)
    // 移除beforeunload事件监听
    window.removeEventListener("beforeunload", this.handleBeforeUnload)
  },
  methods: {
    // 处理页面关闭前的确认提示
    handleBeforeUnload(event) {
      if (this.hasActiveReception) {
        // 显示Element UI提示消息
        this.$message({
          message: "您当前还有正在进行的接待，请不要离开",
          type: "warning",
          duration: 5000,
          showClose: true,
        })

        // 仍然需要阻止默认行为来给用户提示
        event.preventDefault()
        event.returnValue = "您当前还有正在进行的接待，请不要离开"
        return "您当前还有正在进行的接待，请不要离开"
      }
    },
    handleSortChange(type) {
      if (this.sortType !== type) {
        this.sortType = type
        // 清空数据和重置页码
        this.chatListPageIndex = 1
        this.userChatList = []
        this.getChatList()
      }
    },
    changeSortOrder(type, order) {
      // type: 1 对话时间 2 接入时间; order: 1 升序（正序）2 降序（倒序）
      if (this.sortType !== type || this.sortOrder !== order) {
        this.sortType = type
        this.sortOrder = order
        // 清空数据和重置页码
        this.chatListPageIndex = 1
        this.userChatList = []
        this.getChatList()
      }
    },
    showHistoryFn(id) {
      this.showHistory = true
      this.showHistoryTargetId = id
    },
    init() {
      document.body.style.userSelect = "auto"
    },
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
      this.chatListPageIndex = 1
      this.userChatList = []
      // 切换到完成接待时，隐藏批量转接状态并重置选择
      if (type === 2) {
        this.isBatchTransferMode = false
        this.selectedSessions = []
        this.allChecked = false
        // 清空所有复选框状态
        this.userChatList.forEach(item => {
          if (item.checked) {
            item.checked = false
          }
        })
      }
      this.getChatList(type)
    },
    changeType(type) {
      this.currentType = type
      if (type == 2) {
        this.changeCurrentConversation(this.kfTargetId)
      } else if (type == 1 && this.userListType == 1) {
        this.changeCurrentConversation(this.userTargetId)
      }
      // this.$refs.chatRightSiderRef.change("changeTab", { tabType: type == 1 ? "online" : "selfService" })
    },
    async getCount() {
      if (this.getCountLoading) return
      this.getCountLoading = true
      let data = {
        kfId: this.userInfo.id,
      }
      try {
        let { d, e, m } = await getCount(data)
        if (d && m == 1) {
          this.countObj = d.data
        } else {
          this.$message.error(e || "获取失败")
        }
      } catch (error) {
        console.log(error)
      } finally {
        this.getCountLoading = false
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
        this.currentType = 2
        this.$message.error(d.d.msg)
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
          this.currentTargetId = conversationJson.target
          this.conversation = Object.assign(new Conversation(), conversationJson)
          resolve()
        } else {
          this.$message.error(d.msg)
          reject()
        }
      })
    },
    async conversationRead() {
      let data = {
        kfId: this.userInfo.id,
        targetId: this.conversation.target || this.$route.query.id,
      }
      try {
        let res = await conversationRead(data)
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          // 获取到用户信息，更新 currentUserInfo
          const { userName, userGender } = res.d.data
          if (this.currentUserInfo) {
            // 使用 $set 确保响应式更新
            this.$set(this.currentUserInfo, "userName", userName)
            this.$set(this.currentUserInfo, "userGender", userGender)
          }
        }
      } catch (error) {
        // 接口调用失败时，不影响后续流程
        console.error("获取用户信息失败:", error)
      }
      if (this.userListType == 1) {
        this.getChatList()
      }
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
    async changeCurrentConversation(targetId) {
      if (this.userListType == 2 && this.currentType == 1) {
        this.historyTargetId = targetId
        this.currentHistoryUserInfo = this.userChatList.find(item => item.targetId == targetId)
        if (this.currentHistoryUserInfo?.targetId && this.currentType == 1 && this.$refs.chatRightSiderRef) {
          this.$refs.chatRightSiderRef.change("changeUser", { userObj: this.currentHistoryUserInfo })
        }
        return
      }
      if (this.conversation.target != targetId) {
        let conversation = {
          type: 1,
          line: parseInt(this.$route.query.mallId),
          conversationType: 1,
          target: targetId,
        }
        this.conversation = Object.assign(new Conversation(), conversation)
        this.currentTargetId = targetId
        this.currentUserInfo = this.userChatList.find(item => item.targetId == targetId)
        if (this.currentUserInfo?.targetId && this.currentType == 1 && this.$refs.chatRightSiderRef) {
          this.$refs.chatRightSiderRef.change("changeUser", { userObj: this.currentUserInfo })
        }
        // 异步获取用户信息，但不影响后续流程
        this.conversationRead().catch(error => {
          console.error("获取用户信息失败:", error)
        })
        this.showMessageList()
      }
    },
    onReceiveMessage() {
      this.showMessageList()
      if (this.userListType == 1) {
        this.getChatList()
      }
      this.getCount()
    },
    chatListScrollToBottom() {
      this.chatListPageIndex++
      this.getChatList(2)
    },
    async getChatList(type) {
      if (this.chatListLoading) return
      if (type) {
        this.userListType = type
      }
      this.chatListLoading = true
      let data = {
        kfId: this.userInfo.id,
        pageIndex: this.userListType == 1 ? 1 : this.chatListPageIndex,
        pageSize: 10,
        receptionStatus: 1,
        serviceStatus: this.userListType,
        sortType: this.sortType, // 1 对话时间 2 接入时间
        sortWay: this.sortOrder, // 1 升序（正序）2 降序（倒序）
      }
      if (!data.kfId) {
        this.chatListLoading = false
        return
      }
      try {
        let d = await getChatKfListApi(data)
        this.chatListLoading = false
        if (d && d.m == 1 && d.d.bizCode == 1 && d.d.data && Array.isArray(d.d.data?.data)) {
          if (this.userListType == 2) {
            this.userChatList = [
              ...this.userChatList,
              ...d.d.data.data.map(item => {
                item.time = this.compareTime(item.lastTime)
                return item
              }),
            ]
          } else {
            this.userChatList = [...d.d.data.data]
            this.userChatList = [
              ...this.userChatList.map(item => {
                item.time = this.compareTime(item.lastTime)
                return item
              }),
            ]
          }
          // 检查下当前的currentTargetId是否在userChatList中
          if (this.currentTargetId && !this.userChatList.find(item => item.targetId == this.currentTargetId) && this.currentType == 1) {
            this.currentTargetId = ""
          } else if (!this.currentTargetId && this.userChatList.find(item => item.targetId == this.conversation.target) && this.currentType == 1) {
            this.currentTargetId = this.userChatList.find(item => item.targetId == this.conversation.target).targetId
          }
          if (this.userListType == 2) {
            this.historyTotal = d.d.data.totalCount
          }
          this.chatListPageIndex = d.d.data.pageIndex

          // 初始化复选框状态
          this.userChatList.forEach(item => {
            this.$set(item, "checked", this.selectedSessions.includes(item.targetId))
          })
        } else {
          console.log("获取数据错误")
          // this.$message.error(d.e)
        }
      } catch (error) {
        console.log(error)
        this.chatListLoading = false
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
        this.$message({
          type: "error",
          duration: 0,
          showClose: true,
          message: "工作台连接失败",
        })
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
        wfc.onForeground()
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
      console.log(this.conversation, "拉消息的《〈《〈《〈《〈《")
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
    },
    // 切换批量转接模式
    toggleBatchTransfer() {
      this.isBatchTransferMode = !this.isBatchTransferMode
      if (!this.isBatchTransferMode) {
        // 退出批量转接模式时清空选择
        this.selectedSessions = []
        this.allChecked = false
      }
    },
    // 取消批量转接
    cancelBatchTransfer() {
      this.isBatchTransferMode = false
      this.selectedSessions = []
      this.allChecked = false
      // 清空chat-list中的复选框状态
      this.userChatList.forEach(item => {
        if (item.checked) {
          item.checked = false
        }
      })
    },
    // 全选功能
    handleSelectAll(checked) {
      if (checked) {
        // 选择前10个会话
        this.selectedSessions = this.userChatList.slice(0, 10).map(item => item.targetId)
        // 同步更新chat-list中的复选框状态
        this.userChatList.forEach((item, index) => {
          if (index < 10) {
            this.$set(item, "checked", true)
          } else {
            this.$set(item, "checked", false)
          }
        })
      } else {
        this.selectedSessions = []
        // 清空所有复选框状态
        this.userChatList.forEach(item => {
          this.$set(item, "checked", false)
        })
      }
    },
    // 更新选中的会话
    updateSelectedSessions(sessions) {
      this.selectedSessions = sessions
      // 更新全选状态
      this.allChecked = this.selectedSessions.length > 0 && this.selectedSessions.length === Math.min(10, this.userChatList.length)
    },
    // 批量转接
    handleBatchTransfer() {
      // 检查是否有用户可转接
      if (this.userChatList.length === 0) {
        this.$message.warning("当前无用户可转接！")
        return
      }
      if (this.selectedSessions.length === 0) {
        this.$message.warning("请选择要转接的会话")
        return
      }
      // 打开批量转接弹窗
      this.showBatchTransferDialog = true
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
        } else if (data.fromType == 2 || data.fromType == 4) {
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
    onSendMessageEvent(content, contentCategory) {
      if (!content || this.aiLoading) return
      let textMsgContent = new TextMessageContent(content)
      this.sendMessage(textMsgContent, contentCategory)
    },
    sendMedia({ type, content, contentCategory }) {
      let imageMessageContent = new mcImageMessageContent(content, type == "video" ? 2 : 1)
      this.sendMessage(imageMessageContent, contentCategory)
    },
    sendMessage(messageContent, contentCategory) {
      messageContent.extra = contentCategory
        ? JSON.stringify({
            fromType: 3,
            contentCategory,
          })
        : JSON.stringify({
            fromType: 3,
          })
      debugger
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
          console.log(m)
        } else {
          // TODO 更多消息类型处理
          item.type = "text"
          item.content = "未知消息，请手机端查看"
        }
        if (m.content && m.content.extra) {
          try {
            let extra = JSON.parse(m.content.extra)
            if (extra.fromType == 2 || extra.fromType == 4) {
              item.nickName = "AI"
            } else if (extra.fromType == 3) {
              item.nickName = this.userInfo.name
            } else if (extra.fromType == 1) {
              item.nickName = this.currentUserInfo.displayName
            } else {
              item.nickName = "--"
            }
          } catch (error) {
            console.log("取昵称出错")
          }
        }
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
      if (this.currentType == 1) {
        this.$refs.chatRightSiderRef.change("changeUser", { userObj: { ...item } })
      }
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
      debugger
      if (this.currentTargetId && this.currentType == 1) {
        this.onSendMessageEvent(item.content, item.contentCategory)
        // 判断是否有附件
        if (item.attachments && Array.isArray(item.attachments) && item.attachments.length > 0) {
          item.attachments.forEach(aItem => {
            this.sendMedia({ type: aItem.type, content: aItem.fileUrl, contentCategory: item.contentCategory })
          })
        }
      }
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
.transfer_btn_main {
  display: flex;
  align-items: center;
  background: #f5f6f9;
  box-shadow: 0 -1px 0 0 #e4e7ed;
  border-radius: 0 0 4px 4px;
  flex: 0 0 64px;
  padding: 12px;
  justify-content: space-between;
  &_left {
    display: flex;
    align-items: center;
    &_content {
      margin-left: 8px;
      &_font {
        font-family: PingFangSC-Semibold;
        font-size: 12px;
        color: #303133;
        text-align: left;
        line-height: 12px;
        font-weight: 600;
      }
      &_f1 {
        margin-top: 4px;
        color: #909399;
      }
    }
  }
}
.transfer_main {
  position: absolute;
  right: 20px;
  top: 16px;
  .transfer_main_img {
    width: 24px;
    height: 24px;
    padding: 2px;
    border-radius: 4px;
    cursor: pointer;
    &:hover {
      background: #eee;
    }
  }
}
.assistant_main {
  display: flex;
  flex-direction: column;
  height: 100vh;
  overflow: hidden;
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
        position: relative;
        .tab_li_tips {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #909399;
          // text-align: center;
          line-height: 20px;
          font-weight: 400;
          position: absolute;
          left: 50%;
          transform: translateX(-50%);
          bottom: -18px;
          width: 100%;
        }
        &:last-child {
          margin-left: 24px;
        }
        &.active {
          color: #303133;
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
      padding: 16px 10px 5px;
      flex: 0 0 auto;
    }
    .chat_list {
      padding: 2px;
      flex: 1;
      overflow: auto;
      height: calc(100vh - 150px);
      display: flex;
      flex-direction: column;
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
    // flex: 0 0 700px;
    flex: 2;
  }
}
.sort_options {
  display: flex;
  margin-top: 28px;
  cursor: pointer;
  .sort_tab {
    display: flex;
    align-items: center;
    margin-right: 34px;
    position: relative;
    font-size: 12px;
    line-height: 20px;
    &.active {
      color: #303133;
      font-weight: 500;
    }
  }
  .sort_actions {
    display: flex;
    flex-direction: column;
    align-items: center;
    font-family: PingFangSC-Medium;
    font-size: 12px;
    color: #909399;
    text-align: left;
    line-height: 1;
    position: absolute;
    right: -12px;
    top: -1px;
  }
  .sort_icon {
    font-size: 10px;
    color: #909399;
    // margin-bottom: -6px;

    &:last-child {
      margin-top: -6px;
    }
    cursor: pointer;
    padding: 2px 0;
    padding-bottom: 0;
    transition: color 0.3s;
    &.active {
      color: #303133;
    }
    &:hover {
      color: #303133;
    }
  }
}
</style>

<template>
  <div class="assistant_main" v-loading="!isConnected" element-loading-text="连接中">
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
    <!-- <div><el-button @click="seeChannel">查看已经订阅的频道</el-button></div> -->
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
// import ConnectionStatus from "../wfc/client/connectionStatus"
import TextMessageContent from "../wfc/messages/textMessageContent"
import Conversation from "../wfc/model/conversation"
import ImageMessageContent from "../wfc/messages/imageMessageContent"
import mcImageMessageContent from "../wfc/messages/mcImageMessageContent"
import SoundMessageContent from "../wfc/messages/soundMessageContent"
import MessageStatus from "../wfc/messages/messageStatus"
import MessageConfig from "../wfc/client/messageConfig"

import NotificationMessageContent from "../wfc/messages/notification/notificationMessageContent"
import CallStartMessageContent from "../wfc/av/messages/callStartMessageContent"
import ConferenceInviteMessageContent from "../wfc/av/messages/conferenceInviteMessageContent"
import mcMessageContent from "../wfc/messages/mcMessageContent"
import { numberValue, stringValue } from "../wfc/util/longUtil"
import { timeFormat } from "../wfc/util/time"
import { getChatKfListApi, conversationRead, getKfInfo, getCount, updateKfState, getMessageHistoryApi } from "@/api/assistant"
import { imLoginV3, sendImMessage } from "@/api/assistantV3"
import { endChat } from "@/api/assistant"
import { formatImgUrl } from "@/utils/img"
import kfPop from "./component/kf-pop.vue"
let wfc = mwfc || window.__wfc
import imClient from "./utils/im-client.js"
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
      isConnected: false,
      // 用户IM信息
      imUserInfo: {},
      // 频道订阅状态管理 - 每个channel独立控制
      channelSubscriptions: {}, // { channelName: { isSubscribed: false, isSubscribing: false, lastError: null } }
      // 订阅的频道列表（仅用于显示）
      subscribedChannels: [],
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
    // 初始化防抖版 getChatList，用于消息触发场景，500ms 内多次调用只执行最后一次
    let timer = null
    this.debouncedGetChatList = type => {
      clearTimeout(timer)
      timer = setTimeout(() => {
        this.getChatList(type)
      }, 500)
    }
  },
  async mounted() {
    this.init()
    await this.getKfInfo()
    await this.getCount()
    await this.imLoginToGroup()
    this.initializeIMClientV3()
    await this.connectV3()
    // 获取聊天记录
    this.getChatList()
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
        mallId: parseInt(this.$route.query.mallId),
      }
      let { d, m } = await imLoginV3(data)
      return new Promise((resolve, reject) => {
        if (m == 1 && d.bizCode == 1) {
          sessionStorage.setItem("_tokenV3", d.data.token)
          sessionStorage.setItem("_userIdV3", d.data.userId)
          sessionStorage.setItem("_targetIdV3", d.data.targetId)
          this.kfTargetId = d.data.targetId
          let conversation = JSON.stringify({
            type: 1,
            line: parseInt(this.$route.query.mallId),
            conversationType: 1,
            target: this.currentType == 2 ? d.data.targetId : "",
          })

          // 处理频道信息 - 支持多个频道
          let channels = []
          if (d.data.channels && Array.isArray(d.data.channels)) {
            // 如果后端返回了频道数组
            channels = d.data.channels
          } else if (d.data.channel) {
            // 如果后端只返回了单个频道
            channels = [d.data.channel, this.userInfo.channel]
          }

          this.imUserInfo = {
            target: this.currentType == 2 ? d.data.targetId : "",
            channels: channels,
            // channel: this.userInfo.channel || d.data.channel, // 保持向后兼容
            channel: this.userInfo.channel,
            token: d.data.token,
            imLoginObject: d.data,
          }

          // 初始化每个频道的订阅状态
          channels.forEach(channel => {
            this.initChannelSubscription(channel)
          })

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

        // 结束成功后取消订阅相关channel
        await this.unsubscribeChannelByTargetId(this.conversation.target)
      } else {
        this.$message.error(d.msg || "结束失败")
      }
    },

    /**
     * 根据targetId取消订阅对应的channel
     * @param {string} targetId - 目标用户ID
     */
    async unsubscribeChannelByTargetId(targetId) {
      if (!targetId) {
        console.warn("targetId 为空，无法取消订阅")
        return
      }

      try {
        // 根据targetId从userChatList中找到对应的item，获取customerChannel
        const targetUser = this.userChatList.find(item => item.targetId === targetId)

        if (targetUser && targetUser.customerChannel) {
          await this.unsubscribeChannel(targetUser.customerChannel)
          console.log("成功取消订阅频道", {
            targetId: targetId,
            channel: targetUser.customerChannel,
          })
        } else {
          console.warn("未找到对应的用户或customerChannel", {
            targetId: targetId,
            availableUsers: this.userChatList.map(item => ({
              targetId: item.targetId,
              hasCustomerChannel: !!item.customerChannel,
            })),
          })
        }
      } catch (error) {
        console.error("取消订阅频道失败:", {
          targetId: targetId,
          error: error.message || error,
        })
        // 不中断主流程，只记录错误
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
      } else if (this.conversation.target == targetId) {
        console.log(">>>>>>>>没有获取数据")
      }
    },
    onReceiveMessage() {
      // this.showMessageList()
      if (this.userListType == 1) {
        this.debouncedGetChatList()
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
            this.currentUserInfo = {}
            this.uiMsgs = []
          } else if (!this.currentTargetId && this.userChatList.find(item => item.targetId == this.conversation.target) && this.currentType == 1) {
            this.currentTargetId = this.userChatList.find(item => item.targetId == this.conversation.target).targetId
            // 取当前会话数据
            this.conversationRead().catch(error => {
              console.error("获取用户信息失败:", error)
            })
            this.showMessageList()
          }
          if (this.userListType == 2) {
            this.historyTotal = d.d.data.totalCount
          }
          this.chatListPageIndex = d.d.data.pageIndex

          // 初始化复选框状态
          this.userChatList.forEach(item => {
            this.$set(item, "checked", this.selectedSessions.includes(item.targetId))
          })
          // 状态为当前接待的时候订阅所有的接待列表
          if (this.userListType == 1) {
            // 获取当前需要订阅的频道列表
            const requiredChannels = this.userChatList.map(item => item.customerChannel).filter(channel => channel)

            // 订阅新的频道
            requiredChannels.forEach(channel => {
              this.subscribeChannel(channel)
            })

            // 取消订阅不需要的频道
            const currentSubscribedChannels = Object.keys(this.channelSubscriptions).filter(channel => this.isChannelSubscribed(channel))

            currentSubscribedChannels.forEach(channel => {
              // 如果频道不在需要的列表中，且不是当前用户的IM频道，则取消订阅
              if (!requiredChannels.includes(channel) && channel !== this.imUserInfo.channel) {
                this.unsubscribeChannel(channel)
              }
            })
          }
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
    onConnectionStatusChange() {},
    loadOldMessages(row) {
      this.getMessageHistory(row)
    },
    showMessageList() {
      console.log(this.conversation, "拉消息的《〈《〈《〈《〈《")
      if (!this.conversation.target) return
      if (this.currentType == 1) {
        this.conversationRead()
      }
      this.cursor = null
      this.getMessageHistory()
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
      let currentChannelObj = this.userChatList.find(item => item.targetId == this.conversation.target)
      if (this.conversation.target == this.imUserInfo.imLoginObject.targetId) {
        // 发送给客服助理的消息
        this.sendMessageV3ToAI(messageContent)
      } else {
        this.sendMessageV3(messageContent, currentChannelObj.customerChannel)
      }
    },
    sendMessageV3ToAI(messageContent) {
      // 1. 先把用户发送的消息推到 UI (对应小程序 handleNewMessageToUI)
      const selfMsg = {
        from: sessionStorage.getItem("_userIdV3") || "",
        fromType: 3,
        direction: 0,
        contentType: messageContent.type || 0,
        messages: [messageContent.content || ""],
        messageContent,
        content: { ...messageContent },
        sendTime: timeFormat(Date.now()),
        timestamp: Date.now(),
        target: this.conversation.target,
        displayName: this.userInfo.name || "",
        status: MessageStatus.Sent,
      }
      this.uiMsgs = [...this.uiMsgs, ...this.hanldChatHistoryData([selfMsg])]
      // 插入一条 AI loading 占位
      const aiLoadingMsg = {
        ui: {
          showTime: false,
          time: "",
          isMy: false,
          isPlaying: false,
          isLoading: true,
          sendStatus: "success",
          content: "",
          type: "loading",
          nickName: "AI",
          mcType: 0,
          mcObj: {},
        },
        messageContent: { type: 0, mcObj: {} },
        content: { type: 0 },
        isLoading: true,
        sendStatus: "success",
        timeNum: Date.now(),
        timeNow: Date.now() - 300000,
        muid: `ai_loading_${Date.now()}`,
      }
      this.uiMsgs = [...this.uiMsgs, aiLoadingMsg]
      this.aiLoading = true
      this.setScrollTop()

      // 2. 发起流式请求 (Web 端用 fetch + ReadableStream 替代小程序的 onChunkReceived)
      let streamMsgData = null
      let responseDataContent = ""
      let responseDataMcObj = {}

      const onMessage = data => {
        console.log(data.bizCode, data.data, "返回的状态码》〉》")
        if (data.bizCode == 1) {
          streamMsgData = this.handleStramessageData(data.data)
          streamMsgData.sendStatus = "sending"
        } else {
          this.$message.error(data.msg)
        }
        // 过滤掉之前的 sending 与 loading 占位
        const keepMsgs = this.uiMsgs.filter(item => {
          const s = (item.ui && item.ui.sendStatus) || item.sendStatus
          const loading = (item.ui && item.ui.isLoading) || item.isLoading
          return s != "sending" && !loading
        })
        this.uiMsgs = streamMsgData ? [...keepMsgs, streamMsgData] : [...keepMsgs]
        this.$nextTick(() => this.setScrollTop())
      }

      const onError = error => {
        console.log("error=>>>>", error)
        // 失败以后重置数据：去掉 sending 和 loading
        const keepMsgs = this.uiMsgs.filter(item => {
          const s = (item.ui && item.ui.sendStatus) || item.sendStatus
          const loading = (item.ui && item.ui.isLoading) || item.isLoading
          return s != "sending" && !loading
        })
        this.uiMsgs = [...keepMsgs]
        this.aiLoading = false
        this.$nextTick(() => this.setScrollTop())
      }

      const onComplete = () => {
        console.log(this.uiMsgs, "接收完成=>>>>")
        const finalMsgs = this.uiMsgs.map(item => {
          const s = (item.ui && item.ui.sendStatus) || item.sendStatus
          if (s == "sending") {
            if (item.ui) item.ui.sendStatus = "success"
            item.sendStatus = "success"
          }
          return item
        })
        this.uiMsgs = [...finalMsgs]
        this.aiLoading = false
        if (streamMsgData && (streamMsgData.contentType == 1001 || streamMsgData.contentType == 1002)) {
          console.log(streamMsgData, "接收完成streamMsgData")
          // 连接 IM（若页面已有 transformIM 可替换为 this.transformIM()）
          if (typeof this.transformIM === "function") {
            this.transformIM()
          }
        }
        this.$nextTick(() => this.setScrollTop())
      }

      // 分块收到数据后的处理逻辑（对应小程序里 streamChatRequest 的 onChunkReceived）
      const handleChunk = text => {
        if (!text) return
        const lines = text.split("\n")
        lines.forEach(line => {
          const trimmedLine = line.trim()
          if (!trimmedLine) return
          try {
            const data = JSON.parse(trimmedLine)
            if (data.bizCode == 1 && data.data) {
              responseDataContent += data.data.content || ""
              if (data.data.type == 2) {
                responseDataMcObj = { shops: [], ...(data.data.data || {}) }
              }
              data.data = {
                ...data.data,
                messageContent: { mcObj: { shops: [], ...responseDataMcObj }, content: responseDataContent },
                content: { ...data.data, mcObj: { shops: [], ...responseDataMcObj } },
                contentType: data.data.messageType,
                timestamp: numberValue(new Date(data.data.sendTime).getTime()) || Date.now(),
              }
            }
            onMessage(data)
          } catch (parseError) {
            console.error("JSON解析失败:", trimmedLine, parseError)
            onError(parseError)
          }
        })
      }

      // 发起 fetch 流式请求
      const requestData = {
        channel: "",
        data: {
          content: messageContent.content || "",
          type: messageContent.type || 1,
        },
        fromType: 3,
        mallId: parseInt(this.$route.query.mallId) || 0,
        origin: 1,
        proxySend: false,
        sender: sessionStorage.getItem("_userIdV3") || this.conversation.userId || "",
      }
      const baseUrl = process.env.VUE_APP_BASE_API || ""
      const url = `${baseUrl}/assistant/chat/chat-messages`

      fetch(url, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: sessionStorage.getItem("_tokenV3") || "",
          Accept: "text/event-stream",
        },
        body: JSON.stringify(requestData),
      })
        .then(async response => {
          if (!response.ok) {
            throw new Error(`HTTP ${response.status}`)
          }
          if (!response.body || !response.body.getReader) {
            // 不支持流式，降级整段读取
            const txt = await response.text()
            handleChunk(txt)
            onComplete()
            return
          }
          const reader = response.body.getReader()
          const decoder = new TextDecoder("utf-8")
          let buffer = ""
          // 循环读取分块
          // eslint-disable-next-line no-constant-condition
          while (true) {
            const { value, done } = await reader.read()
            if (done) break
            const text = decoder.decode(value, { stream: true })
            buffer += text
            // 按行拆分，保留最后不完整的一行到下次
            const lastNewline = buffer.lastIndexOf("\n")
            if (lastNewline >= 0) {
              const ready = buffer.slice(0, lastNewline)
              buffer = buffer.slice(lastNewline + 1)
              handleChunk(ready)
            }
          }
          if (buffer) handleChunk(buffer)
          onComplete()
        })
        .catch(error => {
          console.error("请求失败:", error)
          onError(error)
        })
    },
    // 组装流式返回的消息数据为 uiMsgs 中的一条 (对应小程序 handleStramessageData)
    handleStramessageData(data) {
      const msg = {
        from: data.from || "",
        fromType: data.fromType || 2,
        direction: 1,
        contentType: data.contentType || data.messageType,
        messages: [data.messageContent ? data.messageContent.content : data.content || ""],
        content: data.content,
        sendTime: data.sendTime,
        timestamp: data.timestamp || Date.now(),
        messageUid: data.messageUid || `ai_${Date.now()}`,
        target: this.conversation.target,
        displayName: data.displayName || "AI",
        status: MessageStatus.Sent,
      }
      // 构造 messageContent 实例，复用 hanldChatHistoryData 的组装逻辑
      const contentClazz = MessageConfig.getMessageContentClazz(msg.contentType)
      const contentObj = new contentClazz()
      contentObj.type = msg.contentType
      contentObj.content = msg.messages[0] || ""
      if (data.messageContent && data.messageContent.mcObj) {
        contentObj.mcObj = { ...data.messageContent.mcObj }
      } else {
        contentObj.mcObj = {}
      }
      msg.messageContent = contentObj
      const [built] = this.hanldChatHistoryData([msg])
      return built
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
            let userId = sessionStorage.getItem("_userIdV3")
            let token = sessionStorage.getItem("_tokenV3")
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
    initializeIMClientV3() {
      // 监听状态变化
      imClient.onStatusChange((status, data) => {
        console.log("IM状态变化:", status, data)

        if (status === "connected") {
          this.isConnected = true
          this.addMessage("system", "连接成功")
          // 连接成功后，订阅所有初始频道
          if (this.imUserInfo.channels && this.imUserInfo.channels.length > 0) {
            this.subscribeMultipleChannels(this.imUserInfo.channels)
          } else if (this.imUserInfo.channel) {
            this.subscribeChannel(this.imUserInfo.channel)
          }
        } else if (status === "disconnected") {
          this.isConnected = false
          // this.isSubscribed = false
          this.addMessage("system", "连接已断开")
        } else if (status === "error") {
          this.addMessage("system", `连接错误: ${data.message || "未知错误"}`)
        }
      })

      // 监听消息 - 支持多频道
      // setupMessageListeners 将在频道订阅后调用
    },
    connectV3() {
      if (this.isConnected) return
      return new Promise((resolve, reject) => {
        // 初始化IM客户端配置
        imClient.init({
          endpoint: "wss://m-t.mallcoo.cn/api/imserver/connection/websocket",
          token: this.imUserInfo.token,
        })
        this.addMessage("system", "开始连接...")
        imClient
          .connect()
          .then(result => {
            console.log("连接成功:", result)
            // 订阅频道
            if (this.subscribedChannels.length > 0) {
              // 使用批量订阅方法
              this.subscribeMultipleChannelsV3(this.subscribedChannels)
            }
            resolve()
          })
          .catch(error => {
            console.error("连接失败:", error)
            this.addMessage("system", `连接失败: ${error.message}`)
            reject(error)
          })
      })
    },

    disconnectV3() {
      imClient.disconnect()
    },

    // 原有的subscribeChannelV3方法，改为调用新的精确控制方法
    subscribeChannelV3(channel) {
      this.subscribeChannel(channel)
    },

    // 原有的subscribeMultipleChannelsV3方法，改为调用新的精确控制方法
    subscribeMultipleChannelsV3(channels) {
      this.subscribeMultipleChannels(channels)
    },

    // 调用API发送消息
    async sendMessageToApi(channel, content) {
      try {
        // 构建API请求数据
        const apiData = {
          channel: channel,
          data: {
            content: content.content || "",
            type: content.type || 0,
          },
          fromType: 3, // 来自客服
          mallId: parseInt(this.$route.query.mallId) || 0,
          origin: 0,
          proxySend: false,
          sender: sessionStorage.getItem("_userIdV3") || "",
        }

        console.log("调用消息发送API:", apiData)

        // 调用发送接口
        const result = await sendImMessage(apiData)
        console.log("API发送成功:", result)
        return result
      } catch (error) {
        console.error("API发送失败:", error)
        throw error
      }
    },

    sendMessageV3(content, channel = null) {
      if (!content || !this.isConnected) return

      // 如果没有指定频道，使用第一个已订阅的频道
      const targetChannel = channel || (this.subscribedChannels.length > 0 ? this.subscribedChannels[0] : null)
      if (!targetChannel) {
        this.addMessage("system", "没有可用的频道")
        return
      }

      // 先调用发送接口
      this.sendMessageToApi(targetChannel, content)
        .then(() => {
          // API调用成功后再发送IM消息
          console.log("sent", content, targetChannel)
          imClient
            .sendMessage(targetChannel, {
              messageContent: content,
              timestamp: Date.now(),
              direction: 1,
              content: { ...content },
              contentType: content.type,
              messages: [content.content],
              from: sessionStorage.getItem("_userIdV3"),
              fromType: 3,
              sendTime: timeFormat(Date.now()),
              target: this.conversation.target,
              displayName: this.userInfo.name || `客服`,
            })
            .then(result => {
              console.log("消息发送成功:", result)
            })
            .catch(error => {
              console.error("消息发送失败:", error)
              this.addMessage("system", `发送失败: ${error.message}`)
            })
        })
        .catch(error => {
          console.error("API发送失败:", error)
          this.addMessage("system", `发送失败: ${error.message}`)
        })
    },

    setupMessageListeners() {
      // 清除现有的消息监听器
      this.subscribedChannels.forEach(channel => {
        imClient.offMessage(channel, this.handleMessage)
      })

      // 为所有频道设置消息监听器
      this.subscribedChannels.forEach(channel => {
        imClient.onMessage(channel, this.handleMessage)
      })
    },

    handleMessage(data, channel) {
      console.log("收到消息:", data, "来自频道:", channel)

      // 检查消息是否来自当前用户的IM频道
      if (channel === this.imUserInfo.channel) {
        // 来自imUserInfo.channel的消息需要另外处理
        console.log("收到来自用户IM频道的消息:", data)
        this.onReceiveMessage()
        // TODO: 处理来自imUserInfo.channel的消息逻辑
        // 这里可以添加特殊的处理逻辑，比如：
        // - 系统通知
        // - 广播消息
        // - 特殊类型消息的处理
        return // 先返回，避免执行下面的普通消息处理逻辑
      }

      if (data.target == this.conversation.target) {
        // 当前会话的消息
        let chatList = this.hanldChatHistoryData([data])
        this.uiMsgs = [...this.uiMsgs, ...chatList]
        this.onReceiveMessage()
        this.setScrollTop()
      } else {
        console.log("有新消息进来")
        this.onReceiveMessage()
      }
      console.log(this.chatList, this.conversation)
      // this.addMessage("received", String(data))
    },

    // 初始化频道订阅状态
    initChannelSubscription(channel) {
      if (!this.channelSubscriptions[channel]) {
        this.$set(this.channelSubscriptions, channel, {
          isSubscribed: false,
          isSubscribing: false,
          lastError: null,
          subscribeTime: null,
        })
      }
    },

    // 获取频道的订阅状态
    getChannelSubscriptionStatus(channel) {
      return (
        this.channelSubscriptions[channel] || {
          isSubscribed: false,
          isSubscribing: false,
          lastError: null,
          subscribeTime: null,
        }
      )
    },
    addMessage(content) {
      console.log(content)
    },

    // 检查频道是否已订阅
    isChannelSubscribed(channel) {
      const status = this.getChannelSubscriptionStatus(channel)
      return status.isSubscribed
    },

    // 检查频道是否正在订阅中
    isChannelSubscribing(channel) {
      const status = this.getChannelSubscriptionStatus(channel)
      return status.isSubscribing
    },

    // 订阅指定频道（精确控制）
    async subscribeChannel(channel) {
      if (!channel || !this.isConnected) return

      this.initChannelSubscription(channel)
      console.log(channel, this.getChannelSubscriptionStatus(channel))
      const status = this.getChannelSubscriptionStatus(channel)
      if (status.isSubscribed || status.isSubscribing) {
        console.log(`频道 ${channel} 已经订阅或正在订阅中`)
        return
      }

      // 更新状态为订阅中
      this.$set(this.channelSubscriptions[channel], "isSubscribing", true)
      this.$set(this.channelSubscriptions[channel], "lastError", null)

      try {
        const result = await imClient.subscribe(channel)
        this.$set(this.channelSubscriptions[channel], "isSubscribed", true)
        this.$set(this.channelSubscriptions[channel], "subscribeTime", new Date())

        // 添加消息监听器（先移除旧的，再注册新的，防止重复累积）
        imClient.offMessage(channel, this.handleMessage)
        imClient.onMessage(channel, this.handleMessage)

        // 更新订阅列表
        if (!this.subscribedChannels.includes(channel)) {
          this.subscribedChannels.push(channel)
        }

        console.log(`频道 ${channel} 订阅成功:`, result)
        // this.$message.success(`频道 ${channel} 订阅成功`)
      } catch (error) {
        console.error(`频道 ${channel} 订阅失败:`, error)
        this.$set(this.channelSubscriptions[channel], "lastError", error.message)
        // this.$message.error(`频道 ${channel} 订阅失败: ${error.message}`)
      } finally {
        this.$set(this.channelSubscriptions[channel], "isSubscribing", false)
      }
    },

    // 取消订阅指定频道
    async unsubscribeChannel(channel) {
      if (!channel) return

      const status = this.getChannelSubscriptionStatus(channel)
      if (!status.isSubscribed) {
        console.log(`频道 ${channel} 未订阅`)
        return
      }

      try {
        // 移除消息监听器
        imClient.offMessage(channel, this.handleMessage)

        // 取消订阅
        imClient.unsubscribe(channel)

        // 更新状态
        this.$set(this.channelSubscriptions[channel], "isSubscribed", false)
        this.$set(this.channelSubscriptions[channel], "subscribeTime", null)

        // 从订阅列表中移除
        const index = this.subscribedChannels.indexOf(channel)
        if (index > -1) {
          this.subscribedChannels.splice(index, 1)
        }

        console.log(`频道 ${channel} 取消订阅成功`)
        // this.$message.success(`频道 ${channel} 取消订阅成功`)
      } catch (error) {
        console.error(`频道 ${channel} 取消订阅失败:`, error)
        // this.$message.error(`频道 ${channel} 取消订阅失败: ${error.message}`)
      }
    },

    // 批量订阅频道
    async subscribeMultipleChannels(channels) {
      if (!Array.isArray(channels) || channels.length === 0) return

      const results = {
        success: [],
        failed: [],
      }

      for (const channel of channels) {
        try {
          await this.subscribeChannel(channel)
          results.success.push(channel)
        } catch (error) {
          results.failed.push({ channel, error: error.message })
        }
      }

      const summary = `成功订阅 ${results.success.length} 个频道，失败 ${results.failed.length} 个`
      console.log(summary, results)
      // this.$message.info(summary)

      return results
    },

    refreshMessageListeners() {
      Object.keys(this.channelSubscriptions).forEach(channel => {
        const isSubscribed = this.isChannelSubscribed(channel)
        if (isSubscribed) {
          // 先移除旧的，再注册新的，防止重复累积
          imClient.offMessage(channel, this.handleMessage)
          imClient.onMessage(channel, this.handleMessage)
        } else {
          imClient.offMessage(channel, this.handleMessage)
        }
      })
    },
    seeChannel() {
      console.log("=== 频道订阅状态详情 ===")

      // 显示每个频道的详细状态
      Object.keys(this.channelSubscriptions).forEach(channel => {
        const status = this.getChannelSubscriptionStatus(channel)
        console.log(`频道: ${channel}`, {
          已订阅: status.isSubscribed,
          订阅中: status.isSubscribing,
          订阅时间: status.subscribeTime,
          最后错误: status.lastError,
        })
      })

      console.log("IM客户端订阅详情:", imClient.getSubscriptionDetails())
      console.log("IM客户端已订阅频道:", imClient.getSubscribedChannels())
      console.log("本地订阅列表:", this.subscribedChannels)

      // 显示不一致的状态
      const imChannels = imClient.getSubscribedChannels()
      const localSubscribed = Object.keys(this.channelSubscriptions).filter(channel => this.isChannelSubscribed(channel))

      console.log("状态一致性检查:", {
        IM客户端频道: imChannels,
        本地已订阅频道: localSubscribed,
        状态一致: JSON.stringify(imChannels.sort()) === JSON.stringify(localSubscribed.sort()),
      })
    },

    // 移除测试频道
    removeTestChannel() {
      const testChannels = Object.keys(this.channelSubscriptions).filter(channel => channel.startsWith("test-channel-") && this.isChannelSubscribed(channel))

      if (testChannels.length === 0) {
        this.$message.warning("没有找到已订阅的测试频道")
        return
      }

      const channelToRemove = testChannels[testChannels.length - 1]
      this.unsubscribeChannel(channelToRemove)
    },
    // 处理数据
    async getMessageHistory(row = 0) {
      if (this.loading) return
      this.loading = true
      let data = {
        mallId: this.$route.query.mallId,
        targetId: this.conversation.target,
        cursor: this.cursor,
        limit: 20,
      }
      let oldLen = this.uiMsgs.length
      try {
        let res = await getMessageHistoryApi(data)
        if (res.m == 1 && res?.d?.data?.data?.length > 0) {
          let chatList = this.hanldChatHistoryData(res.d.data.data.reverse())
          if (this.cursor) {
            this.uiMsgs = [...chatList, ...this.uiMsgs]
          } else {
            this.uiMsgs = [...chatList]
          }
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
        isMy: m.fromType == 3 || m.from == sessionStorage.getItem("_userIdV3"),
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
              item.mcObj = { ...item.mcObj, ...m?.content?.mcObj }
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

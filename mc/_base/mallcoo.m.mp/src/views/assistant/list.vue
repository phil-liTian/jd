<template>
  <div class="chat_list_main">
    <div class="top">
      <div @click="changeStatus(1)" :class="['select_btn', status == 1 ? 'active' : '']">
        咨询中({{ countObj.inReceptionNum }})
        <div class="line" v-if="status == 1"></div>
      </div>
      <div @click="changeStatus(2)" :class="['select_btn', status == 2 ? 'active' : '']">
        排队中({{ countObj.queuingNum }})
        <div class="line" v-if="status == 2"></div>
      </div>
    </div>
    <div class="chat_list">
      <div class="chat_item" v-for="(item, index) in list" :key="index" @click="gotoChatItem(item.targetId)">
        <div class="chat_item_top">
          <div class="left">
            <div class="unread_num" v-if="item.unResponsiveCount != 0">{{ item.unResponsiveCount }}</div>
            <img :src="item.headImg ? formatImgUrl(item.headImg) : 'https://i1.mallcoo.cn/sp_mall/73naod4d-2715-4f0d-87e2-9c3818677968.png'" alt="" />
          </div>
          <div class="right">
            <div class="name">
              {{ item.displayName }}
              <span class="tips tips_type2" v-if="item.customerType == 1">@游客</span>
              <span class="tips tips_type1" v-if="item.customerType == 2">@普通会员</span>
              <span class="tips tips_type1" v-if="item.customerType == 3">@{{ item.mallCardName }}</span>
            </div>
            <div class="text">{{ item.lastMessage }}</div>
          </div>
        </div>
        <div class="chat_item_bottom" v-if="item.timeOutReminder">
          {{ item.timeOutReminder }}
        </div>
        <div class="chat_time">{{ item.time }}</div>
      </div>
    </div>
  </div>
</template>

<script>
import common_ad from "@/utils/common_ad"
import wfc from "./wfc/client/wfc"
import { formatImgUrl } from "@/utils/img"
import { getChatList, getCount } from "@/api/assistant"
import EventType from "./wfc/client/wfcEvent"
import ConnectionStatus from "./wfc/client/connectionStatus.js"
import { timeFormat } from "./wfc/util/time"
export default {
  data() {
    return {
      popStatus: false,
      status: 1,
      list: [],
      pageIndex: 1,
      countObj: {
        inReceptionNum: 0,
        queuingNum: 0,
      },
    }
  },
  created() {
    this.init()
  },
  mounted() {},
  beforeDestroy() {
    console.log("聊天列表页销毁")
    wfc.eventEmitter.removeListener(EventType.ConnectionStatusChanged, this.onListConnnectionStatusChange)
    wfc.eventEmitter.removeListener(EventType.ReceiveMessage, this.onListReceiveMessage)
  },
  methods: {
    async getCount() {
      let data = {
        kfId: this.$route.query.id,
      }
      let { d, e, m } = await getCount(data)
      if (d && m == 1) {
        this.countObj = d.data
      } else {
        common_ad.showToast({ title: e })
      }
    },
    async init() {
      if (wfc.getConnectionStatus() == 1) {
        console.log("已经在连接成功")
        this.getList()
      } else {
        wfc.init()
        await this.login()
      }
      wfc.eventEmitter.on(EventType.ConnectionStatusChanged, this.onListConnnectionStatusChange)
      wfc.eventEmitter.on(EventType.ReceiveMessage, this.onListReceiveMessage)
    },
    onListConnnectionStatusChange(status) {
      if (status === ConnectionStatus.ConnectionStatusConnected) {
        console.log("连接成功")
        this.getList()
      }
      if (
        status === ConnectionStatus.ConnectionStatusLogout ||
        status === ConnectionStatus.ConnectionStatusRejected ||
        status === ConnectionStatus.ConnectionStatusKickedOff ||
        status === ConnectionStatus.ConnectionStatusTokenIncorrect ||
        status === ConnectionStatus.ConnectionStatusSecretKeyMismatch ||
        status === ConnectionStatus.ConnectionStatusServerDown
      ) {
        console.log("reLaunch login page, connectionStatus", status)
        console.log("token 有问题 登出")
      }
    },
    onListReceiveMessage() {
      console.log("列表更新")
      // this.showConversationList()
      this.getList()
    },
    showConversationList() {
      let conversations = wfc.getConversationList([0, 1, 2], [0, 1])
      let clUi = conversations.map(item => {
        item.ui = {
          title: item.title(),
          portrait: item.portrait() ? item.portrait() : "",
          lastMsgContent: "",
          unread: item.unreadCount.unread,
          time: "",
        }
        if (item.lastMessage && item.lastMessage.messageContent) {
          let digest = item.lastMessage.messageContent.digest(item.lastMessage)
          digest = digest.replace(/\n/g, " ")
          item.ui.lastMsgContent = digest
          item.ui.time = timeFormat(item.lastMessage.timestamp)
        }
        return item
      })
    },
    login() {
      return new Promise((resolve, reject) => {
        let userId = sessionStorage.getItem("_userId")
        let token = sessionStorage.getItem("_token")
        wfc.connect(userId, token)
        resolve()
      })
    },
    formatImgUrl,
    gotoChatItem(targetId) {
      if (this.status == 2) return
      this.$router.push({
        path: "/m/assistant/index",
        query: {
          id: targetId,
          kfId: this.$route.query.id,
          mallId: this.$route.query.mallId,
        },
      })
    },
    async getList() {
      if (this.loading) return
      this.getCount()
      this.loading = true
      let data = {
        kfId: this.$route.query.id,
        pageIndex: this.pageIndex,
        pageSize: 10,
        receptionStatus: this.status,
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
          this.list = [...d.d.data.data]
          this.list = this.list.map(item => {
            item.time = item.lastQuestionTime ? this.compareTime(item.lastQuestionTime) : ""
            return item
          })
          if (d.d.data.data.length < 10) {
            this.isAll = true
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
    changeStatus(status) {
      this.status = status
      this.pageIndex = 1
      this.list = []
      this.getList()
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
        if (isNaN(Math.floor(timeDifference / 86400))) {
          return ""
        } else {
          return Math.floor(timeDifference / 86400) + " 天前" // 返回相差的天数，取整
        }
      }
    },
    isAtBottom() {
      // 获取文档的高度
      var documentHeight = document.documentElement.scrollHeight
      // 获取当前滚动位置
      var scrollPosition = window.scrollY
      // 获取窗口的高度
      var windowHeight = window.innerHeight
      // 判断是否触底
      return documentHeight - (scrollPosition + windowHeight) < 50 // 在离底部还剩下50px时触发
    },
  },
}
</script>

<style lang="scss">
.chat_list_main {
  .top {
    width: 100%;
    padding-top: 20px;
    background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    display: flex;
    align-items: center;
    justify-content: space-around;
    .select_btn {
      font-family: PingFangSC-Semibold;
      font-size: 16px;
      color: #ffffff;
      letter-spacing: 0;
      text-align: center;
      line-height: 16px;
      padding-bottom: 10px;
      position: relative;
      opacity: 0.8;
      &.active {
        font-weight: 600;
        opacity: 1;
      }
      .line {
        width: 23px;
        height: 4px;
        background: #ffffff;
        border-radius: 2px;
        position: absolute;
        left: 50%;
        bottom: 0;
        transform: translateX(-50%);
      }
    }
  }
  .chat_list {
    .chat_item {
      padding: 10px;
      margin: 10px;
      background: #ffffff;
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      position: relative;
      .chat_time {
        position: absolute;
        top: 10px;
        right: 10px;
        font-family: PingFangSC-Regular;
        font-size: 14px;
        color: #999999;
        letter-spacing: 0;
        text-align: right;
        font-weight: 400;
        line-height: 20px;
      }
      .chat_item_bottom {
        font-family: PingFangSC-Regular;
        font-size: 12px;
        color: #f56c6c;
        letter-spacing: 0;
        font-weight: 400;
        padding-top: 9px;
        border-top: 1px solid rgba(221, 221, 221, 0.4);
        line-height: 16px;
        margin-top: 9px;
      }
      .chat_item_top {
        display: flex;
        align-items: center;
        .left {
          width: 46px;
          height: 46px;
          margin-right: 8px;
          position: relative;
          img {
            width: 100%;
            height: 100%;
            border-radius: 5px;
          }
        }
        .right {
          .name {
            font-family: PingFangSC-Medium;
            font-size: 16px;
            color: #333333;
            letter-spacing: 0;
            font-weight: 500;
            line-height: 23px;
            .tips {
              font-family: PingFangSC-Medium;
              font-size: 12px;
              font-weight: 500;
              line-height: 16px;
              &.tips_type1 {
                color: #e6a23c;
              }
              &.tips_type2 {
                color: #67c23a;
              }
            }
          }
          .text {
            font-family: PingFangSC-Regular;
            font-size: 14px;
            color: #999999;
            letter-spacing: 0;
            font-weight: 400;
            line-height: 20px;
          }
        }
      }
    }
  }
}
.unread_num {
  position: absolute;
  right: -10px;
  top: -5px;
  width: 16px;
  height: 16px;
  background: red;
  color: #fff;
  font-size: 10px;
  display: flex;
  border-radius: 50%;
  align-items: center;
  justify-content: center;
}
</style>

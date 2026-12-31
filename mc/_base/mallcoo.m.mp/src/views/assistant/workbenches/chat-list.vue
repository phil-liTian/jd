<template>
  <div class="chat_list" @scroll="handleScroll" ref="chatListRef">
    <template v-if="userChatList.length > 0">
      <div
        @click="changeCurrent(item.targetId)"
        :class="['chat_list_item', targetId == item.targetId ? 'active' : '']"
        v-for="item in userChatList"
        :key="item.uid"
      >
        <div class="chat_list_item_checkbox" v-if="isBatchTransferMode">
          <el-checkbox v-model="item.checked" @change="handleItemCheck(item)" @click.stop></el-checkbox>
        </div>
        <div class="chat_list_item_left">
          <div class="unread" v-if="item.unResponsiveCount && userListType == 1">{{ item.unResponsiveCount }}</div>
          <img :src="item.headImg ? formatImgUrl(item.headImg) : 'https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png'" alt="" />
        </div>
        <div class="chat_list_item_right">
          <div class="chat_list_item_right_top">
            <div class="chat_list_item_label_1" v-if="item.label">[{{ item.label }}]</div>
            <div class="nickname">
              {{ item.displayName }}
              <span class="title title1" v-if="item.customerType == 1">@游客</span>
              <span class="title title2" v-if="item.customerType == 2">@普通会员</span>
              <span class="title title3" v-if="item.customerType == 3">@{{ item.mallCardName }}</span>
            </div>
            <div class="time">{{ item.time }}</div>
          </div>
          <div class="chat_list_item_right_bottom">
            <span class="chat_list_item_label_2" v-if="item.timeOutReminder">[超时未回复]</span>{{ item.lastMessage }}
          </div>
        </div>
      </div>
    </template>
    <template v-else>
      <el-empty :image-size="100" description="暂无数据"></el-empty>
    </template>
    <template v-if="userChatList.length < total && userListType == 2">
      <div class="loading_more">
        <el-button type="text" @click="onScrollToBottom">点击加载更多</el-button>
      </div>
    </template>
  </div>
</template>
<script>
import { formatImgUrl } from "@/utils/img"
export default {
  props: {
    userChatList: {
      type: Array,
      default: () => [],
    },
    targetId: {
      type: String,
      default: "",
    },
    total: {
      type: Number,
      default: 0,
    },
    chatListLoading: {
      type: Boolean,
      default: false,
    },
    userListType: {
      type: Number,
      default: 1,
    },
    isBatchTransferMode: {
      type: Boolean,
      default: false,
    },
    selectedSessions: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      scrollTimer: null,
    }
  },
  created() {},
  methods: {
    formatImgUrl(url) {
      return url.includes("http") ? url : formatImgUrl(url)
    },
    changeCurrent(targetId) {
      if (this.isBatchTransferMode) return
      this.$emit("changeCurrentConversation", targetId)
    },
    // 处理单个会话选择
    handleItemCheck(item) {
      let selectedSessions = [...this.selectedSessions]
      if (item.checked) {
        // 检查是否超过10个限制
        if (selectedSessions.length >= 10) {
          this.$message.warning("最多只能选择10个会话")
          item.checked = false
          return
        }
        selectedSessions.push(item.targetId)
      } else {
        selectedSessions = selectedSessions.filter(id => id !== item.targetId)
      }
      this.$emit("updateSelectedSessions", selectedSessions)
    },
    // 滚动事件处理（带节流优化）
    handleScroll(event) {
      if (this.scrollTimer) {
        clearTimeout(this.scrollTimer)
      }
      this.scrollTimer = setTimeout(() => {
        const { scrollTop, scrollHeight, clientHeight } = event.target
        // 判断是否滚动到底部（留5px容差）
        if (scrollTop + clientHeight >= scrollHeight - 5) {
          this.onScrollToBottom()
        }
      }, 100) // 100ms 节流
    },
    // 触底回调函数
    onScrollToBottom() {
      // 触发父组件事件，用于加载更多数据
      this.$emit("scrollToBottom")
      console.log("触底")
    },
  },
}
</script>
<style lang="scss" scoped>
.chat_list_item_checkbox {
  margin-right: 10px;
}
.chat_list_item_label_1 {
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: #ff4d4f;
  text-align: left;
  line-height: 20px;
  font-weight: 400;
}
.chat_list_item_label_2 {
  font-family: PingFangSC-Regular;
  font-size: 14px;
  color: #ff4d4f;
  text-align: left;
  line-height: 22px;
  font-weight: 400;
}
.chat_list {
  .loading_more {
    display: flex;
    justify-content: center;
  }
  &_item {
    display: flex;
    align-items: center;
    padding: 10px 8px;
    cursor: pointer;
    &.active {
      background: #f2f4f7;
      border-radius: 4px;
    }
    &_left {
      width: 35px;
      height: 35px;
      border-radius: 4px;
      margin-right: 8px;
      flex: 0 0 auto;
      position: relative;
      display: flex;
      align-items: center;
      .el-checkbox {
        margin-right: 8px;
      }
      .unread {
        position: absolute;
        top: -4px;
        right: -4px;
        background: #ff4d4f;
        border: 1px solid #ffffff;
        border-radius: 8px;
        width: 16px;
        height: 16px;
        font-size: 12px;
        color: #ffffff;
        text-align: center;
        display: flex;
        align-items: center;
        justify-content: center;
      }
      img {
        width: 100%;
        height: 100%;
      }
    }
    &_right {
      flex: 1;
      &_bottom {
        font-family: PingFangSC-Regular;
        font-size: 14px;
        color: #303133;
        text-align: left;
        line-height: 22px;
        font-weight: 400;
        text-overflow: ellipsis;
        white-space: nowrap;
        overflow: hidden;
        width: 195px;
      }
      &_top {
        display: flex;
        justify-content: space-between;
        align-items: center;
        min-width: 0;
        .time {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #c0c4cc;
          text-align: right;
          line-height: 20px;
          font-weight: 400;
          flex-shrink: 0;
          margin-left: 8px;
        }
        .nickname {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #909399;
          text-align: left;
          line-height: 20px;
          font-weight: 400;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          flex: 1;
          min-width: 0;
          max-width: 140px;
          .title {
            font-family: PingFangSC-Regular;
            font-size: 12px;
            text-align: left;
            line-height: 20px;
            font-weight: 400;
            margin-left: 4px;
          }
          .title1 {
            color: #52c41a;
          }
          .title2 {
            color: #1677ff;
          }
          .title3 {
            color: #faad14;
          }
        }
      }
    }
  }
}
</style>

<template>
  <div class="chat_list">
    <template v-if="userChatList.length > 0">
      <div
        @click="changeCurrent(item.targetId)"
        :class="['chat_list_item', targetId == item.targetId ? 'active' : '']"
        v-for="item in userChatList"
        :key="item.uid"
      >
        <div class="chat_list_item_left">
          <div class="unread" v-if="item.unResponsiveCount">{{ item.unResponsiveCount }}</div>
          <img src="https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png" alt="" />
        </div>
        <div class="chat_list_item_right">
          <div class="chat_list_item_right_top">
            <div class="nickname">
              {{ item.displayName }}
              <span class="title title1" v-if="item.customerType == 1">@游客</span>
              <span class="title title2" v-if="item.customerType == 2">@普通会员</span>
              <span class="title title3" v-if="item.customerType == 3">@{{ item.mallCardName }}</span>
            </div>
            <div class="time">{{ item.time }}</div>
          </div>
          <div class="chat_list_item_right_bottom">{{ item.lastMessage }}</div>
        </div>
      </div>
    </template>
    <template v-else>
      <el-empty :image-size="100" description="暂无数据"></el-empty>
    </template>
  </div>
</template>
<script>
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
  },
  data() {
    return {}
  },
  created() {},
  methods: {
    changeCurrent(targetId) {
      this.$emit("changeCurrentConversation", targetId)
    },
  },
}
</script>
<style lang="scss" scoped>
.chat_list {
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
        .time {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #c0c4cc;
          text-align: right;
          line-height: 20px;
          font-weight: 400;
        }
        .nickname {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #909399;
          text-align: left;
          line-height: 20px;
          font-weight: 400;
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

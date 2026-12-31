<!-- eslint-disable vue/no-use-v-if-with-v-for -->
<template>
  <div class="main">
    <div class="title">
      <div class="left_icon">?</div>
      <div class="text">常见问题</div>
    </div>
    <div class="problems_list">
      <div
        class="problems_li"
        v-for="(item, index) in chatList"
        :key="index"
        @click="sendMsg(item.question)"
        v-if="index >= currentIndex && index < currentIndex + 4"
      >
        <div class="icon">
          <img src="https://i1.mallcoo.cn/sp_mall/71v4nb57-0891-4b1f-8e56-9f367d3e671b.png" />
        </div>
        <div class="problem_text">{{ item.question }}</div>
      </div>
      <div class="problems_btn" v-if="chatList.length" @click="changeList">换一换</div>
    </div>
  </div>
</template>

<script>
export default {
  name: "CommonProblem",
  props: {
    message: {
      type: Object,
      default: () => ({}),
    },
    newMessageId: {
      type: [String, Number],
      default: 0,
    },
  },
  data() {
    return {
      messageObj: {},
      currentFloorId: "全部",
      currentIndex: 0,
      unread: false,
      scrollId: "",
      listHeight: 0,
      showArray: [],
      listArray: [],
      domain: "",
      mallId: "",
      floorListArray: [],
      convenienceId: "",
      chatList: [],
      timer: null,
    }
  },
  watch: {
    "message.ui.mcObj": {
      handler(newVal) {
        if (newVal) {
          this.handleMessageObj(newVal)
        }
      },
      deep: true,
    },
  },
  mounted() {
    // 获取全局数据，Vue中需要通过其他方式获取
    // 这里假设通过this.$root.$data或Vuex存储了全局数据
    this.handleMessageObj(this.message?.ui?.mcObj)
    if (this.$root.$data) {
      this.domain = this.$root.$data.domain || ""
      this.mallId = this.$root.$data.mallId || ""
    }
  },
  methods: {
    changeList() {
      if (this.chatList.length <= 4) {
        // Vue中需要使用其他方式显示提示，例如this.$toast
        this.$toast && this.$toast("暂无更多数据")
        return
      }
      this.currentIndex = this.currentIndex < this.chatList.length - 4 && this.chatList.length > 4 ? this.currentIndex + 4 : 0
    },
    handleMessageObj(row) {
      let chatList = row.faqList
      this.chatList = chatList
    },
    sendMsg(msg) {
      clearTimeout(this.timer)
      this.timer = setTimeout(() => {
        clearTimeout(this.timer)
        this.$emit("sendMessageEvent", { value: msg })
      }, 200)
    },
  },
  beforeDestroy() {
    // 清除定时器，避免内存泄漏
    if (this.timer) {
      clearTimeout(this.timer)
      this.timer = null
    }
  },
}
</script>

<style lang="scss" scoped>
.main {
  width: 275px;
  background: var(--chat-block-bg2);
  border-radius: 12px;
  overflow: hidden;
  padding: 12px;

  .title {
    font-family: PingFangSC-Medium;
    font-size: 15px;
    color: #191919;
    font-weight: 500;
    line-height: 21px;
    display: flex;
    align-items: center;

    .left_icon {
      width: 13px;
      height: 13px;
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 9px;
      color: #f5a623;
      border: 1px solid #f5a623;
      margin-right: 9px;
    }
  }

  .problems_list {
    .problems_li {
      border: 0.5px solid #d8d8d8;
      border-radius: 8px;
      padding: 9.5px 12px;
      margin-top: 8px;
      display: flex;
      align-items: flex-start;

      .icon {
        width: 15px;
        height: 15px;
        flex: 0 0 15px;
        margin-right: 9.5px;

        img {
          width: 100%;
          height: 100%;
        }
      }
    }

    .problems_btn {
      margin-top: 12px;
      height: 40px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-family: PingFangSC-Medium;
      font-size: 13px;
      color: #191919;
      letter-spacing: 0;
      text-align: center;
      font-weight: 500;
      background: #f2f2f2;
      border-radius: 20px;
    }
  }
}
</style>

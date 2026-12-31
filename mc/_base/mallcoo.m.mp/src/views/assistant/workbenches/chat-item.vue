<template>
  <div :class="['message_main', ui && ui.isMy ? 'my' : '']">
    <div
      class="title"
      v-if="
        ui &&
          ui.type != 'notification' &&
          !(message.ui.type === 'mc' && ((message.ui.mcType == 1002 && message.ui.mcObj.status == 4) || message.ui.mcType == 1013))
      "
    >
      {{ ui.nickName }}&nbsp;&nbsp;{{ ui.time }}
    </div>
    <div
      :class="['message_content', ui.type === 'text' || ui.type == 'loading' ? 'message_content_bg' : '']"
      v-if="
        ui &&
          ui.type != 'notification' &&
          !(message.ui.type === 'mc' && ((message.ui.mcType == 1002 && message.ui.mcObj.status == 4) || message.ui.mcType == 1013))
      "
    >
      <div v-if="ui.type == 'loading'" class="loading">
        <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" />
      </div>
      <chat-text v-if="ui.type === 'text' && ui.type != 'loading'" :text="ui.content" />
      <!-- 猫酷自定义消息处理 -->
      <mc-message :message="message"></mc-message>
      <!-- 消息状态 -->
      <template v-show="message && message.ui && message.ui.isMy">
        <send-status :status="ui.sendStatus" />
      </template>
    </div>
    <transfer-tips :message="message" v-if="message.messageContent.type == 1013" />
    <notification :message="message" v-if="ui.type == 'notification' && message.messageContent.type != 105"></notification>
    <chat-service-type4 :message="message" v-if="message.ui.type === 'mc' && message.ui.mcType == 1002 && message.ui.mcObj.status == 4"></chat-service-type4>
  </div>
</template>
<script>
import chatText from "./component/chat-text.vue"
import notification from "./component/notification.vue"
import chatServiceType4 from "./component/chatServiceType4.vue"
import mcMessage from "./component/mc-message.vue"
import transferTips from "./component/transferTips.vue"
import sendStatus from "./component/sendStatus.vue"
export default {
  name: "ChatItem",
  components: {
    chatText,
    notification,
    chatServiceType4,
    mcMessage,
    sendStatus,
    transferTips,
  },
  props: {
    isMy: {
      type: Boolean,
      default: false,
    },
    currentTargetId: String,
    index: Number,
    message: {
      type: Object,
      default() {
        return {}
      },
    },
    ui: {
      type: Object,
      default() {
        return {}
      },
    },
  },
  data() {
    return {}
  },
  created() {},
  methods: {},
}
</script>
<style lang="scss" scoped>
.message_main {
  width: 100%;
  margin-top: 20px;
  .message_content {
    display: inline-block;
    margin-top: 4px;
    position: relative;
  }
  .message_content_bg {
    background: #ffffff;
    border-radius: 4px;
    padding: 10px;
  }
  &.my {
    display: flex;
    flex-direction: column;
    align-items: flex-end;
    .message_content {
      border-radius: 4px;
      // text-align: right;
      &.message_content_bg {
        background: #dbebfb;
      }
    }
  }
  .title {
    font-family: PingFangSC-Regular;
    font-size: 12px;
    color: #909399;
    line-height: 20px;
    font-weight: 400;
  }
  .message_content {
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #303133;
    line-height: 22px;
    font-weight: 400;
    // max-width: 65%;
  }
}
.loading {
  width: 20px;
  img {
    width: 100%;
  }
}
</style>

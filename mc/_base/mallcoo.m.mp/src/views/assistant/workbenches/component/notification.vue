<template>
  <div style="width: 100%; display: flex; flex-direction: column; align-items: center">
    <template name="chat-notification">
      <span v-if="message.messageContent.type != 1204 && message.messageContent.type != 1013" :class="['chat-list-notification-style']">{{
        message.ui.notification
      }}</span>
      <span v-if="message.messageContent.type == 1204" :class="['chat-list-notification-style']"
        >以下为<span class="color_theme">新会话</span>，回答将不再参考历史对话内容</span
      >
    </template>
  </div>
</template>
<script>
export default {
  props: {
    message: {
      type: Object,
      default() {
        return {}
      },
    },
  },
  data() {
    return {}
  },
}
</script>
<style lang="scss">
.chat-list-notification-style {
  background: rgba(144, 147, 153, 0.1);
  border-radius: 4px;
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: #909399;
  letter-spacing: 0;
  line-height: 14px;
  font-weight: 400;
  padding: 8px 10px;
}
</style>

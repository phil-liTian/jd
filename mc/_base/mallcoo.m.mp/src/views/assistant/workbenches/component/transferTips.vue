<template>
  <div style="width: 100%; display: flex; flex-direction: column; align-items: center">
    <template name="chat-notification">
      <span class="chat-list-notification-style">坐席 {{ message.ui.mcObj.kfName }} 将用户 “{{ message.ui.mcObj.userName }}” 转接给您 </span>
      <div
        class="chat-list-notification-style mt10"
        style="white-space: pre-wrap;word-break: break-all;"
        v-if="message.ui.mcObj.memo"
        v-html="message.ui.mcObj.memo"
      ></div>
      <div><el-button type="text" @click="seeHistory">查看对话记录</el-button></div>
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
  components: {},
  data() {
    return {}
  },
  methods: {
    seeHistory() {
      this.$parent.$emit("showHistory", this.message.ui.mcObj.targetId)
    },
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
.mt10 {
  margin-top: 10px;
}
</style>

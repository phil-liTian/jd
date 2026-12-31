<template>
  <div class="li_type li_type6">
    <div class="transfer_bottom_img">
      <img src="https://i1.mallcoo.cn/sp_mall/7dm2lc3f-34f1-467a-b224-e951852c6b7c.png" />
    </div>
    <div class="li_text">
      <div v-if="(!ui.content && message.timeNum > message.timeNow && ui.mcObj.success) || ui.content">
        <!-- 使用导入的chat-text组件 -->
        <chat-text :ui="ui" :message="message"></chat-text>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "ChatTransfer",
  props: {
    ui: {
      type: Object,
      required: true,
    },
    message: {
      type: Object,
      required: true,
    },
  },
  components: {
    // 需要导入chat-text组件
    "chat-text": () => import("./chat-text.vue"),
  },
}
</script>

<style scoped>
.li_type {
  display: inline-block;
}

.li_type6 {
  background: var(--chat-block-bg2);
  padding: 16px;
  border-radius: 16px;
}

.transfer_bottom_img {
  width: 100%;
  margin-bottom: 2px;
}

.transfer_bottom_img img {
  width: 174.5px;
  height: 51.5px;
}

.li_text {
  font-family: PingFangSC-Regular;
  font-size: 16px;
  color: var(--text-color1);
  text-align: justify;
  font-weight: 400;
  margin-top: 10px;
  display: inline-block;
  word-break: break-all;
}

/* 其他可能需要的样式 */
.text_loading {
  width: 20px;
  height: 20px;
}

.text_loading img {
  width: 100%;
  height: 100%;
}

.btnactive {
  background: rgba(0, 0, 0, 0.1) !important;
}
</style>

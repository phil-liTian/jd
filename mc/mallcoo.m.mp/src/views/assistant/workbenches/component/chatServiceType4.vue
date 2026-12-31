<template>
  <div v-if="message.messageContent.type == 1002 && message.ui.mcObj.status == 4">
    <div :class="['service_main', message.timeNum > newMessageId ? '' : 'unable']">
      <div class="li_type10">
        <div class="head">
          <img :src="message.ui.mcObj.kfHeadImg" />
        </div>
        <div class="service_text">
          <div class="title">{{ message.ui.mcObj.kfName }}</div>
          <div>人工客服</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "ChatServiceType4",
  props: {
    message: {
      type: Object,
      required: true,
      default: () => ({
        messageContent: { type: null },
        ui: { mcObj: { status: null, kfHeadImg: "", kfName: "" } },
        timeNum: 0,
      }),
    },
    newMessageId: {
      type: Number,
      default: 0,
    },
  },
}
</script>

<style scoped>
.service_main {
  width: 100%;
  position: relative;
  height: 113px;
  margin-top: 10px;
}

.li_type10 {
  width: 40%;
  height: 88px;
  background: var(--chat-block-bg2);
  border-radius: 8px;
  position: absolute;
  transform: translateX(-50%);
  left: 50%;
  margin-top: 25px;
}

.li_type10 .head {
  position: absolute;
  left: 50%;
  top: -25px;
  transform: translateX(-50%);
  width: 50px;
  height: 50px;
  border-radius: 50%;
  overflow: hidden;
}

.li_type10 .head img {
  width: 100%;
  height: 100%;
}

.li_type10 .service_text {
  font-family: PingFangSC-Regular;
  font-size: 14px;
  color: var(--text-color2);
  letter-spacing: 0;
  text-align: center;
  font-weight: 400;
  margin-top: 30px;
  line-height: 20px;
}

.li_type10 .service_text .title {
  font-family: PingFangSC-Medium;
  font-size: 16px;
  color: var(--text-color1);
  letter-spacing: 0;
  text-align: center;
  line-height: 22.5px;
  font-weight: 500;
}

.unable {
  /* opacity: 0.5; */
}
</style>

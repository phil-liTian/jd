<template>
  <div v-if="ui.mcObj.status != 4">
    <div class="li_type li_type6">
      <div class="nav_bottom_img">
        <img
          v-if="ui.mcObj.status != 1 && ui.mcObj.status != 2"
          src="https://i1.mallcoo.cn/sp_mall/71k1ee03-e8b2-44cf-a60d-92ff8c596140.png"
          style="width: 100%;"
        />
        <img
          v-if="ui.mcObj.status == 1 || ui.mcObj.status == 2"
          src="https://i1.mallcoo.cn/sp_mall/7cw88111-ac7e-4e92-9563-6f32b59df920.png"
          style="width: 100%;"
        />
        <!-- <img class='img' src="https://i1.mallcoo.cn/sp_mall/79q6f7a7-34fb-4f44-878a-82ce08aac27d.png" style="width: 100%;" /> -->
      </div>
      <div class="li_text">
        <div>
          <div v-if="ui.mcObj.status != 3 && ui.mcObj.status != 2" v-html="ui.content"></div>
          <div class="text_loading" v-if="!ui.content && message.timeNum > message.timeNow && ui.mcObj.success">
            <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" style="width: 100%;" />
          </div>
          <div v-if="ui.mcObj.status == 3">
            <span v-html="ui.content[0]"></span>
            <span class="service_color" v-if="ui.content.length > 1">{{ ui.mcObj.waitingNum }}</span>
            <span v-html="ui.content[1]"></span>
            <span class="service_color">{{ ui.mcObj.waitingTime }}</span>
            <span v-html="ui.content[2]"></span>
            <div class="text_loading" v-if="!ui.content && message.timeNum > message.timeNow && ui.mcObj.success">
              <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" style="width: 100%;" />
            </div>
          </div>
          <div v-if="ui.mcObj.status == 2">
            <span v-html="ui.content[0]"></span>
            <span class="service_color" v-if="ui.content.length > 1">{{ ui.mcObj.serviceTimeDesc }}</span>
            <span v-html="ui.content[1]"></span>
            <div class="text_loading" v-if="!ui.content && message.timeNum > message.timeNow && ui.mcObj.success">
              <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" style="width: 100%;" />
            </div>
          </div>
        </div>
        <div
          class="cancel_btn"
          :class="{ btnactive: isButtonActive }"
          v-if="!message.hidden && ui.mcObj.status == 3"
          @mousedown="activateButton"
          @mouseup="deactivateButton"
          @mouseleave="deactivateButton"
          @click="dequeue(ui.mcObj.kfId, message.messageId)"
        >
          取消排队
        </div>
        <div
          class="cancel_btn"
          :class="{ btnactive: isButtonActive }"
          v-if="ui.mcType == 1000 && ui.mcObj.hasManualService"
          @mousedown="activateButton"
          @mouseup="deactivateButton"
          @mouseleave="deactivateButton"
          @click="transferService(ui.mcObj.kfId, message.messageId)"
        >
          转人工
        </div>
        <div class="cancel_btn dis" v-if="message.hidden && ui.mcObj.status == 3">取消排队</div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "ChatService",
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
  data() {
    return {
      isButtonActive: false,
    }
  },
  methods: {
    activateButton() {
      this.isButtonActive = true
    },
    deactivateButton() {
      this.isButtonActive = false
    },
    dequeue(kfId, messageId) {
      // 触发取消排队事件
      this.$emit("dequeue", { kfId, messageId })
    },
    transferService(kfId, messageId) {
      // 触发转人工事件
      this.$emit("transfer-service", { kfId, messageId })
    },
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

.nav_bottom_img {
  width: 100%;
  margin-bottom: 2px;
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

.text_loading {
  width: 20px;
  height: 20px;
}

.text_loading img {
  width: 100%;
  height: 100%;
}

.service_color {
  font-family: PingFangSC-Semibold;
  color: #f5a623;
  text-align: right;
  font-weight: 600;
}

.cancel_btn {
  height: 40px;
  display: flex;
  font-family: PingFangSC-Medium;
  font-size: 15px;
  color: var(--main-color);
  font-weight: 500;
  align-items: center;
  justify-content: center;
  background: #ffffff;
  box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
  border-radius: 20px;
  margin: 5px 0 0 auto;
  cursor: pointer;
}

.btnactive {
  background: rgba(0, 0, 0, 0.1) !important;
}

.dis {
  opacity: 0.5;
}
</style>

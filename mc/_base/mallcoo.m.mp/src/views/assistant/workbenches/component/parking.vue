<template>
  <div class="parking_main">
    <send-btn :url="`${message.ui.domain}a/parking/${message.ui.mallId}`" />
    <!-- 样式一 -->
    <div class="parking_type1" v-if="message.ui && message.ui.mcObj && message.ui.mcObj.parkingMinutes == 0">
      <div class="text">
        {{ message.ui.mcObj.parkingContent }}
      </div>
      <div class="btn" @click="showParkPop" :class="{ btnactive: isActive }" @touchstart="isActive = true" @touchend="handleTouchEnd">
        输入车牌号码
      </div>
      <div class="parking_rules">
        <chat-text :ui="message.ui" :message="message"></chat-text>
      </div>
    </div>
    <!-- 样式二 -->
    <div class="parking_type2" v-if="message.ui && message.ui.mcObj && message.ui.mcObj.parkingMinutes != 0">
      <div class="text">
        {{ message.ui.mcObj.parkingContent }}
      </div>
      <div class="parking_detail">
        <div class="title">{{ message.ui.mcObj.plateNo || "--" }}</div>
        <div class="detail">
          <div class="left">
            <div class="text1 detail_top">当前停车时长</div>
            <div class="time">{{ hours }}<span class="text1">小时</span> {{ minutes }}<span class="text1">分钟</span></div>
          </div>
          <div class="right">
            <div class="text3 detail_top">预估待支付</div>
            <div class="text4">{{ message.ui.mcObj.parkingFee }}<span class="text3">元</span></div>
          </div>
        </div>
        <div class="btn_list">
          <div class="btn" :class="{ btnactive: isActive1 }" @touchstart="isActive1 = true" @touchend="handleTouchEnd1">
            <i class="iconfont icona-07_tubiao_tingchejiaofei"></i>
            去缴费
          </div>
          <div
            class="btn"
            v-if="message.ui.mcObj.config && message.ui.mcObj.config.button == 1"
            @click="gotoPoint"
            :class="{ btnactive: isActive2 }"
            @touchstart="isActive2 = true"
            @touchend="handleTouchEnd2"
          >
            <i class="iconfont icona-02_tubiao_jifen"></i>
            去积分
          </div>
          <div
            class="btn"
            v-if="message.ui.mcObj.config && message.ui.mcObj.config.button == 2"
            @click="gotoQuan"
            :class="{ btnactive: isActive3 }"
            @touchstart="isActive3 = true"
            @touchend="handleTouchEnd3"
          >
            <i class="iconfont icona-02_tubiao_jifen"></i>
            去换券
          </div>
        </div>
        <div class="other" @click="showParkPop">其他车牌</div>
      </div>
      <div class="text6">
        <chat-text :ui="message.ui" :message="message"></chat-text>
      </div>
    </div>
  </div>
</template>

<script>
import common from "@/utils/common.js"
import sendBtn from "./send-btn.vue"
export default {
  name: "Parking",
  components: {
    "chat-text": () => import("./chat-text.vue"),
    sendBtn,
    // "plate-kb": () => import("../PlateKeyBoard/PlateKeyBoard.vue"),
  },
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
      defaultProvince: "",
      dfPlateNo: "",
      isIphoneX: false,
      parkkeyborder: "",
      hours: "--",
      minutes: "--",
      isActive: false,
      isActive1: false,
      isActive2: false,
      isActive3: false,
    }
  },
  watch: {
    "message.ui.mcObj": {
      handler(newVal) {
        if (newVal) {
          this.handleMessageObj(this.message)
        }
      },
      deep: true,
    },
  },
  mounted() {
    // 组件挂载后的逻辑
    if (this.message?.ui?.mcObj) {
      this.handleMessageObj(this.message)
    }
  },
  methods: {
    handleTouchEnd() {
      setTimeout(() => {
        this.isActive = false
      }, 150)
    },
    handleTouchEnd1() {
      setTimeout(() => {
        this.isActive1 = false
      }, 150)
    },
    handleTouchEnd2() {
      setTimeout(() => {
        this.isActive2 = false
      }, 150)
    },
    handleTouchEnd3() {
      setTimeout(() => {
        this.isActive3 = false
      }, 150)
    },
    handleMessageObj(message) {
      if (!message.ui || !message.ui.mcObj) return

      message.ui.mcObj.plateNo = decodeURIComponent(message.ui.mcObj.plateNo)
      const { hours, minutes } = this.convertMinutesToHoursAndMinutes(message.ui.mcObj.parkingMinutes)

      // Vue中不需要setData，直接赋值即可
      this.hours = hours
      this.minutes = minutes
    },
    convertMinutesToHoursAndMinutes(totalMinutes) {
      // 确保输入是一个正数
      totalMinutes = Math.abs(Math.round(totalMinutes))
      // 计算小时数
      const hours = Math.floor(totalMinutes / 60)
      // 计算剩余的分钟数
      const minutes = totalMinutes % 60
      return { hours, minutes }
    },
    gotoPoint() {
      // 触发自定义事件，相当于微信小程序的triggerEvent
      this.$emit("sendMsg", { value: "去积分", type: 2 })
    },
    gotoQuan() {
      let message = this.message
      if (message.ui.mcObj.config.type == 3) {
        // 在Vue中，无法直接调用微信小程序的API，这里需要根据实际情况处理
        // 可能需要使用第三方库或自定义方法来处理跳转到其他小程序的逻辑
        console.log("跳转到其他小程序", message.ui.mcObj.config.appId, message.ui.mcObj.config.url)
        // 这里可以替换为适合Vue环境的导航逻辑
        // 例如使用router或window.open等
      } else {
        common.goRoutePage(message.ui.mcObj.config.url)
      }
    },
    showParkPop() {
      // 触发自定义事件
      this.$emit("parkpopshow")
    },
  },
}
</script>

<style lang="scss" scoped>
/* 导入图标字体 */
// @import "@/static/iconfont.css";

.parking_main {
  background: var(--chat-block-bg2);
  padding: 16px;
  border-radius: 16px;
  position: relative;

  .parking_type1 {
    .text {
      font-family: PingFangSC-Regular;
      font-size: 16px;
      color: var(--text-color1);
      text-align: justify;
      line-height: 23px;
      font-weight: 400;
    }

    .btn {
      font-family: PingFangSC-Medium;
      font-size: 15px;
      color: var(--main-color);
      font-weight: 500;
      background: #ffffff;
      box-shadow: 0 1px 4px 0 rgba(181, 114, 4, 0.08);
      border-radius: 20px;
      display: flex;
      align-items: center;
      justify-content: center;
      height: 40px;
      margin-top: 12px;
      width: 100%;
    }
  }

  .parking_type2 {
    .text {
      font-family: PingFangSC-Regular;
      font-size: 16px;
      color: var(--text-color1);
      text-align: justify;
      line-height: 23px;
      font-weight: 400;
    }

    .parking_detail {
      padding-bottom: 12px;
      border-bottom: 0.5px solid var(--split-line-color);
      margin-top: 12px;
      padding-top: 12px;
      border-top: 0.5px solid var(--split-line-color);

      .other {
        width: 72px;
        height: 28px;
        display: flex;
        justify-content: center;
        align-items: center;
        border-radius: 16px;
        font-family: PingFangSC-Medium;
        font-size: 12px;
        color: var(--text-color1);
        text-align: center;
        line-height: 17px;
        font-weight: 500;
        margin: 12px auto 0 auto;
        position: relative;

        &::after {
          content: "";
          position: absolute;
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          border: 0.5px solid var(--btn-border-color);
          transform: scale(1);
          transform-origin: 0 0;
          box-sizing: border-box;
          border-radius: 16px;
        }
      }

      .title {
        font-family: PingFangSC-Medium;
        font-size: 20px;
        color: var(--text-color1);
        font-weight: 500;
        line-height: 28px;
      }
    }

    .text6 {
      font-family: PingFangSC-Regular;
      font-size: 16px;
      color: var(--text-color1);
      text-align: justify;
      line-height: 23px;
      font-weight: 400;
      margin-top: 8px;
    }

    .btn_list {
      margin-top: 10px;
      display: flex;
      align-items: center;
      justify-content: space-between;

      .btn {
        background: #ffffff;
        box-shadow: 0 1px 4px 0 rgba(181, 114, 4, 0.08);
        border-radius: 20px;
        width: 153.5px;
        height: 40px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-family: PingFangSC-Medium;
        font-size: 15px;
        color: var(--main-color);
        font-weight: 500;

        .iconfont {
          font-size: 20px;
          color: var(--main-color);
          font-weight: 500;
          margin-right: 4px;
        }
      }
    }

    .detail {
      display: flex;
      align-items: center;
      margin-top: 8px;

      .detail_top {
        margin-bottom: 7px;
      }

      .left {
        .text1 {
          font-family: PingFangSC-Regular;
          font-size: 14px;
          color: var(--text-color1);
          font-weight: 400;
          line-height: 20px;
        }

        .time {
          font-family: DINAlternate-Bold;
          font-size: 24px;
          color: var(--text-color1);
          letter-spacing: 0;
          font-weight: 700;
          line-height: 28px;
        }
      }

      .right {
        margin-left: 36.5px;

        .text3 {
          font-family: PingFangSC-Regular;
          font-size: 14px;
          color: #ff3b30;
          font-weight: 400;
          line-height: 20px;
        }

        .text4 {
          font-family: DINAlternate-Bold;
          font-size: 24px;
          color: #ff3b30;
          letter-spacing: 0;
          font-weight: 700;
          line-height: 28px;
        }
      }
    }
  }
}

.parking_rules {
  font-family: PingFangSC-Regular;
  font-size: 16px;
  color: var(--text-color1);
  font-weight: 400;
  text-align: justify;
  line-height: 23px;
  margin-top: 12px;
  padding-top: 8px;
  border-top: 0.5px solid var(--split-line-color);
}

.btnactive {
  background: rgba(0, 0, 0, 0.1) !important;
}
</style>

<template>
  <div class="welcome-container">
    <div class="card">
      <div class="card-top">
        <div class="rich-text">
          <chat-text :text="messageData.ui.text"></chat-text>
        </div>
        <div class="ad" v-if="messageData.ui.mcObj.ads">
          <div class="ad-ul">
            <div
              v-for="(item, index) in messageData.ui.mcObj.ads"
              :key="index"
              class="ad-li"
              :class="'ad-li' + index"
              @click="gotoAds(index)"
              hover-class="btnactive"
              hover-stay-time="150"
            >
              <img class="ad-icon" :src="item.logo" />
              <div class="ad-text">{{ item.name || "--" }}</div>
            </div>
          </div>
        </div>
        <div class="spilt-line" v-if="faqs && faqs.length > 0">大家都在问</div>
      </div>
      <div class="common-problem" v-if="faqs && faqs.length > 0">
        <div class="common-problem-scroll-container">
          <div class="common-problem-scroll-content">
            <div class="common-problem-ul">
              <div class="ul-main">
                <div
                  v-for="(item, index) in faqs"
                  :key="'first-' + index"
                  v-if="index <= faqs.length / 2 - 1"
                  class="common-problem-li"
                  hover-class="btnactive"
                  hover-stay-time="150"
                  @click="sendMessageEvent($event, item.question, '4')"
                >
                  <div class="common-problem-text">{{ item.question }}</div>
                </div>
                <div
                  v-for="(item, index) in faqs"
                  :key="'second-' + index"
                  v-if="index <= faqs.length / 2 - 1"
                  class="common-problem-li"
                  hover-class="btnactive"
                  hover-stay-time="150"
                  @click="sendMessageEvent($event, item.question, '4')"
                >
                  <div class="common-problem-text">{{ item.question }}</div>
                </div>
              </div>
            </div>
            <div class="common-problem-ul">
              <div class="ul-main">
                <div
                  v-for="(item, index) in faqs"
                  :key="'third-' + index"
                  v-if="index > faqs.length / 2 - 1"
                  class="common-problem-li"
                  hover-class="btnactive"
                  hover-stay-time="150"
                  @click="sendMessageEvent($event, item.question, '4')"
                >
                  <div class="common-problem-text">{{ item.question }}</div>
                </div>
                <div
                  v-for="(item, index) in faqs"
                  :key="'fourth-' + index"
                  v-if="index > faqs.length / 2 - 1"
                  class="common-problem-li"
                  hover-class="btnactive"
                  hover-stay-time="150"
                  @click="sendMessageEvent($event, item.question, '4')"
                >
                  <div class="common-problem-text">{{ item.question }}</div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div class="btn-main">
          <div class="common-problem-btn" @click="changeFaq" hover-class="btnactive" hover-stay-time="150">
            换一换
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import common from "@/utils/common.js"
import chatText from "./chat-text.vue"
export default {
  name: "WelcomeMessage",

  props: {
    message: {
      type: Object,
      default() {
        return {}
      },
    },
    newMessageId: {
      type: [String, Number],
      default: 0,
    },
  },
  components: { chatText },
  data() {
    return {
      messageData: {
        ui: {
          commonData: {
            displayName: "消费助手",
          },
        },
      },
      faqs: [],
      logo: "",
      welcomeText: "您好",
    }
  },

  watch: {
    message: {
      handler(newVal) {
        if (newVal.content) {
          this.handleUIObj(newVal)
        }
      },
      deep: true,
    },
  },

  mounted() {
    const welcomeText = this.getGreeting("Asia/Shanghai")
    this.welcomeText = welcomeText
  },

  methods: {
    getGreeting(timezone) {
      const now = new Date(new Date().toLocaleString("en-US", { timeZone: timezone }))
      const hour = now.getHours()

      if (hour >= 5 && hour < 12) {
        return "上午好"
      } else if (hour >= 12 && hour < 18) {
        return "下午好"
      } else if (hour >= 18 && hour < 22) {
        return "晚上好"
      } else {
        return "您好"
      }
    },

    changeFaq() {
      const data = {
        mallId: this.$root.$data.globalData.mallId,
      }

      common.invokeAPI(`${this.$root.$data.globalData.domain}api/assistantstd/common/getFaqConfigList`, data, {
        successCallback: res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            this.faqs = res.d.data
          } else {
            this.$toast({
              message: res.m === 1 ? res.d.msg : "获取失败",
              type: "error",
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },

    sendMessageEvent(e, text, type) {
      this.$emit("sendMessageEvent", { value: text, type: type })
    },

    gotoAds(index) {
      const obj = this.messageData.ui.mcObj.ads[index]
      common.goRoutePage(obj.url)
    },

    handleUIObj(data) {
      if (data.ui) {
        data.ui.content = data.ui.mcObj.desc
        let faqs = []

        if (data.ui.mcObj.ads && Array.isArray(data.ui.mcObj.ads)) {
          data.ui.mcObj.ads = data.ui.mcObj.ads.map(item => {
            item.logo = common.formatImgUrl(item.logo, null, null, null, null, 100, "_raw")
            return item
          })
        }

        if (data.ui.mcObj.faqs && Array.isArray(data.ui.mcObj.faqs)) {
          faqs = data.ui.mcObj.faqs
        }

        this.messageData = data
        this.logo = data?.ui?.commonData?.logo.includes("http")
          ? data?.ui?.commonData?.logo
          : common.formatImgUrl(data?.ui?.commonData?.logo, null, null, null, null, 100, "_raw")
        this.faqs = faqs
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.welcome-text {
  color: var(--color);
}

.welcome-container {
  color: var(--text-color1);
  width: 351px;

  .card {
    background: var(--chat-block-bg2);
    border-radius: 16px;
    padding-bottom: 12px;
    position: relative;
    z-index: 2;

    .card-top {
      padding: 16px;
      padding-bottom: 0;

      .spilt-line {
        display: flex;
        align-items: center;
        text-align: center;
        line-height: 19px;
        color: var(--text-color1);
        opacity: 0.4;
        font-family: PingFangSC-Regular;
        font-size: 13px;
        margin-top: 20px;
        margin-bottom: 4px;

        &::before,
        &::after {
          content: "";
          flex: 1;
          border-bottom: 1px solid var(--split-line-color);
        }

        &::before {
          margin-right: 10px;
        }

        &::after {
          margin-left: 10px;
        }
      }

      .rich-text {
        line-height: 23px;
        font-size: 16px;
      }
    }

    .ad {
      &-ul {
        display: flex;
        align-items: center;
        margin-top: 12px;

        .ad-li {
          &:first-child {
            margin-left: 0;
          }

          margin-left: 10.5px;
          width: 72px;
          height: 72px;
          border-radius: 12px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;

          .ad-icon {
            width: 25.5px;
            height: 25.5px;
          }

          .ad-text {
            font-family: PingFangSC-Medium;
            font-size: 12px;
            color: #ffffff;
            text-align: left;
            line-height: 16px;
            font-weight: 500;
            margin-top: 5px;
          }
        }

        .ad-li0 {
          background-image: linear-gradient(135deg, #ffb335 0%, #ff722b 100%);
        }

        .ad-li1 {
          background-image: linear-gradient(135deg, #ff4380 0%, #ff2c2c 100%);
        }

        .ad-li2 {
          background-image: linear-gradient(135deg, #e7d191 0%, #b4912b 100%);
        }

        .ad-li3 {
          background-image: linear-gradient(135deg, #ffcc8e 0%, #d59140 100%);
        }
      }
    }

    .common-problem {
      overflow: hidden;
      width: 100%;

      &-ul {
        display: flex;

        .ul-main {
          animation: moveRight 12s linear infinite;
          transform: translateX(0%);
          white-space: nowrap;
          will-change: transform;
        }
      }

      .btn-main {
        display: flex;
        justify-content: center;
        margin: 16px auto;
        margin-bottom: 12px;
      }

      &-btn {
        border-radius: 16px;
        color: var(--text-color1);
        display: flex;
        width: 72px;
        height: 28px;
        justify-content: center;
        align-items: center;
        border: 1px solid var(--btn-border-color);
      }

      &-li {
        font-size: 13px;
        color: var(--text-color1);
        padding: 8.5px 12px;
        border-radius: 12px;
        background: var(--btn-bg-color);
        display: inline-block;
        margin-left: 8px;
        margin-top: 8px;
      }
    }
  }
}

.btnactive {
  background: rgba($color: #000000, $alpha: 0.1) !important;
}

@keyframes moveRight {
  0% {
    transform: translateX(0%);
  }

  100% {
    transform: translateX(-50%);
  }
}

@keyframes revealCombined {
  from {
    clip-path: polygon(0 0, 0 0, 0 100%, 0 100%);
  }

  to {
    clip-path: polygon(0 0, 100% 0, 100% 100%, 0 100%);
  }
}
</style>

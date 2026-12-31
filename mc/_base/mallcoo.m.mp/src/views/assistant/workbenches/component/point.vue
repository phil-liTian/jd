<template>
  <div class="point_main">
    <!-- 未登录 -->
    <div class="point_top">
      <div class="top_type">
        <!-- <img :src="ui.mcObj && ui.mcObj.headUrl" class="head_img" /> -->
        <img src="https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png" class="head_img" alt="" />
        <div class="right" v-if="!ui.mcObj || !ui.mcObj.cardTitle">
          <div class="type1_text">{{ isLogin ? "未开卡" : "未登录" }}</div>
          <div class="type_text_dec" v-if="isLogin">点击下方 "去开卡" 完成开卡</div>
        </div>
        <!-- 已登录 -->
        <div class="right right_type2" v-if="ui.mcObj && ui.mcObj.cardTitle">
          <div class="type1_text">
            {{ ui.mcObj.nickName || "--" }}
            <div class="card_level">{{ ui.mcObj.cardTitle || "--" }}</div>
          </div>
          <div class="type_text_dec">
            当前积分
            <span class="point_num">{{ ui.mcObj.bonus }}</span>
          </div>
        </div>
      </div>
      <div
        class="card_btn"
        v-if="!ui.mcObj || (!ui.mcObj.cardTitle && isLogin)"
        @click="gotoPage($event, `${ui.domain}a/user/${ui.mallId}/obc`)"
        :class="{ red_btn: isHovered }"
        @mousedown="isHovered = true"
        @mouseup="isHovered = false"
        @mouseleave="isHovered = false"
      >
        去开卡
      </div>
    </div>
    <div class="point_bottom">
      <raiders
        v-if="
          ui.mcObj &&
            ui.mcObj.cardTitle &&
            ui.mcObj.ruleConfig &&
            ((ui.mcObj.ruleConfig.gradeMarginConditionCModel &&
              ui.mcObj.ruleConfig.gradeMarginConditionCModel.GradeConditionList &&
              ui.mcObj.ruleConfig.gradeMarginConditionCModel.GradeConditionList.length > 0) ||
              (ui.mcObj.ruleConfig.gradeMarginConditionCModel &&
                ui.mcObj.ruleConfig.gradeMarginConditionCModel.GradeConditionListAnd &&
                ui.mcObj.ruleConfig.gradeMarginConditionCModel.GradeConditionListAnd.length > 0))
        "
        :mallId="message.ui && message.ui.mallId"
        :message="message"
      />
      <template v-if="ui.mcObj && ui.mcObj.pointWay && ui.mcObj.pointWay.length < 2">
        <img
          v-if="ui.mcObj.pointWay[0] && ui.mcObj.pointWay[0].type == 1"
          @click.stop="openOcr"
          class="point_bottom_img"
          src="https://i1.mallcoo.cn/sp_mall/76v6ga8f-c6d3-4f7e-91b8-06ea97efe7d4.png"
        />
        <img
          v-if="ui.mcObj.pointWay[0] && ui.mcObj.pointWay[0].type == 2"
          @click.stop="gotoPage($event, `${ui.domain}a/home/${ui.mallId}/general/wxBusinessCircle`)"
          class="point_bottom_img"
          src="https://i1.mallcoo.cn/sp_mall/73mdt2da-fc2b-476d-9472-a4a780e456e1.png"
        />
      </template>
      <div class="point_list" v-if="ui.mcObj && ui.mcObj.pointWay && ui.mcObj.pointWay.length == 2">
        <div class="point_item" v-for="(item, index) in ui.mcObj.pointWay" :key="index">
          <img
            class="point_bottom_img"
            @click.stop="openOcr"
            v-if="item.type == 1"
            src="https://i1.mallcoo.cn/sp_mall/7cv4g22e-2e05-47ca-9677-2814d058ea88.png"
          />
          <img
            class="point_bottom_img"
            @click.stop="gotoPage($event, `${ui.domain}a/home/${ui.mallId}/general/wxBusinessCircle`)"
            v-if="item.type == 2"
            src="https://i1.mallcoo.cn/sp_mall/7fn5y70a-0473-47d5-a66e-d48109cd44d9.png"
          />
        </div>
      </div>
    </div>
    <div class="text">
      <chat-text :ui="message.ui" :message="message"></chat-text>
    </div>
  </div>
</template>

<script>
import ChatText from "./chat-text.vue"
import Raiders from "./raiders.vue"

export default {
  name: "Point",
  components: {
    ChatText,
    Raiders,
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
      mallId: "",
      ui: {},
      isLogin: false,
      isHovered: false,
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
      immediate: true,
    },
    "message.ui.mallId": {
      handler(newVal) {
        if (newVal) {
          this.mallId = newVal
        }
      },
      immediate: true,
    },
  },
  mounted() {
    // 假设common.isLogin()是一个工具函数，需要导入或重新实现
    this.isLogin = this.checkIsLogin()
  },
  methods: {
    checkIsLogin() {
      // 这里需要实现登录检查逻辑，替代原来的common.isLogin()
      // 可以通过Vuex状态或其他方式获取登录状态
      return localStorage.getItem("isLogin") === "true"
    },
    gotoPage(e, url) {
      // 这里需要实现页面跳转逻辑，替代原来的common.goRoutePage()
      // 可以使用Vue Router
      this.$router.push(url)
    },
    openOcr() {
      this.$emit("openOcr")
    },
    handleMessageObj(message) {
      console.log(message)
      this.ui = message.ui || {}
    },
  },
}
</script>

<style lang="scss" scoped>
.point_main {
  padding: 16px; // 32rpx => 16px
  background: var(--chat-block-bg2);
  border-radius: 16px; // 32rpx => 16px

  .point_bottom {
    .point_item {
      .point_bottom_img {
        width: 100%;
        margin-top: 8px; // 16rpx => 8px
      }
    }

    .point_bottom_img {
      width: 100%;
      margin-top: 12px; // 24rpx => 12px
    }
  }

  .point_top {
    padding-bottom: 12px; // 24rpx => 12px
    border-bottom: 0.5px solid var(--split-line-color); // 1rpx => 0.5px

    .card_btn {
      background-image: linear-gradient(98deg, var(--main-color) 0%, var(--main-color2) 100%);
      border-radius: 20px; // 40rpx => 20px
      font-family: PingFangSC-Medium;
      font-size: 15px; // 30rpx => 15px
      color: #ffffff;
      font-weight: 500;
      padding: 9.5px; // 19rpx => 9.5px
      display: flex;
      justify-content: center;
      margin-top: 11px; // 22rpx => 11px
    }

    .top_type {
      display: flex;
      align-items: center;

      .head_img {
        width: 40px; // 80rpx => 40px
        height: 40px; // 80rpx => 40px
        border-radius: 50%;
        margin-right: 8px; // 16rpx => 8px
      }

      .right {
        .type1_text {
          font-family: PingFangSC-Medium;
          font-size: 16px; // 32rpx => 16px
          color: var(--text-color1);
          text-align: left;
          line-height: 23px; // 46rpx => 23px
          font-weight: 500;
          display: flex;
          align-items: center;
        }

        .card_level {
          font-family: PingFangSC-Regular;
          font-size: 10px; // 20rpx => 10px
          color: var(--text-color3);
          font-weight: 400;
          line-height: 14px; // 28rpx => 14px
          padding: 1px 4px; // 2rpx 8rpx => 1px 4px
          background: var(--btn-bg-color);
          border: 0.5px solid var(--btn-border-color); // 1rpx => 0.5px
          border-radius: 4px; // 8rpx => 4px
          display: inline-block;
          margin-left: 6px; // 12rpx => 6px
        }

        .type_text_dec {
          font-family: PingFangSC-Regular;
          font-size: 12px; // 24rpx => 12px
          color: var(--text-color2);
          text-align: left;
          line-height: 17px; // 34rpx => 17px
          font-weight: 400;
          display: flex;
          align-items: center;

          .point_num {
            font-family: DINAlternate-Bold;
            font-size: 16px; // 32rpx => 16px
            color: var(--main-color);
            font-weight: 700;
            line-height: 18.5px; // 37rpx => 18.5px
            margin-left: 4px; // 8rpx => 4px
          }
        }
      }
    }
  }
}

.text {
  margin-top: 12px; // 24rpx => 12px
}

.red_btn {
  background: rgba(0, 0, 0, 0.1) !important;
}
</style>

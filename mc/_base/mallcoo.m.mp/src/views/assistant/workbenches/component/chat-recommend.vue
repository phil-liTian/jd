<template>
  <div class="chat-recommend">
    <div class="chat-recommend-title">
      为您推荐
    </div>
    <div class="chat-recommend-item-list">
      <div
        class="chat-recommend-item"
        @click="gotoPage(item.url)"
        :class="{ btnactive: activeItem === index }"
        @touchstart="handleTouchStart(index)"
        @touchend="handleTouchEnd()"
        v-for="(item, index) in messageData.ui.mcObj.promotions"
        :key="index"
      >
        <div class="left">
          <img class="chat-recommend-item-img" :src="item.banner" />
        </div>
        <div class="right">
          <div class="chat-recommend-item-title">{{ item.name }}</div>
          <div class="chat-recommend-item-bottom">
            <div class="chat-recommend-item-left">
              <div class="chat-recommend-item-price">
                <template v-if="item.purchaseType == 2">
                  <div class="chat-recommend-unit1">￥</div>
                  <div class="chat-recommend-item-price-num">{{ item.purchasePrice }}</div>
                </template>
                <template v-if="item.purchaseType == 3">
                  <div class="chat-recommend-unit1">￥</div>
                  <div class="chat-recommend-item-price-num">{{ item.purchasePrice }}</div>
                  <div class="chat-recommend-unit1">+</div>
                  <div class="chat-recommend-item-price-num">{{ item.purchaseBonus }}</div>
                  <div class="chat-recommend-unit2">积分</div>
                </template>
                <template v-if="item.purchaseType == 1">
                  <div class="chat-recommend-item-price-num">{{ item.purchaseBonus }}</div>
                  <div class="chat-recommend-unit2">积分</div>
                </template>
              </div>
              <div class="chat-recommend-item-origin-price" v-if="item.crossedPrice">
                <div class="chat-recommend-unit1">￥</div>
                <div class="chat-recommend-item-price-num">{{ item.crossedPrice }}</div>
              </div>
            </div>
            <div class="chat-recommend-item-btn">抢购</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
// 导入通用工具函数
import common from "@/utils/common.js"

export default {
  name: "ChatRecommend",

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
      messageData: {},
      activeItem: null,
    }
  },
  watch: {
    message: {
      handler(newVal) {
        if (newVal?.ui?.mcObj) {
          this.handleMessageObj(newVal)
        }
      },
      immediate: true,
      deep: true,
    },
  },
  mounted() {
    // 相当于微信小程序的ready生命周期
  },
  methods: {
    gotoPage(url) {
      // 使用Vue路由或其他导航方法替代微信小程序的导航
      common.goRoutePage(url)
    },
    handleMessageObj(message) {
      // 创建一个深拷贝以避免直接修改props
      const messageCopy = JSON.parse(JSON.stringify(message))

      messageCopy.ui.mcObj.promotions = messageCopy.ui.mcObj.promotions.map(item => {
        item.banner = common.formatImgUrl(item.banner)
        return item
      })

      this.messageData = messageCopy
    },
    // 模拟微信小程序的hover效果
    handleTouchStart(index) {
      this.activeItem = index
    },
    handleTouchEnd() {
      setTimeout(() => {
        this.activeItem = null
      }, 150) // 模拟hover-stay-time
    },
  },
}
</script>

<style lang="scss" scoped>
// @import "@/static/iconfont.css"; // 替换为CSS导入

.btnactive {
  background: rgba(0, 0, 0, 0.1) !important;
}

.chat-recommend {
  background: var(--chat-block-bg2);
  border-radius: 16px;
  padding: 16px 0 16px 16px;
  max-width: 600px;
  overflow: auto;

  .chat-recommend-title {
    font-family: PingFangSC-Medium;
    font-size: 12px;
    color: #ff4c30;
    text-align: left;
    line-height: 17px;
    font-weight: 500;
    width: 58px;
    height: 20px;
    background: #ffded9;
    border-radius: 3px;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .chat-recommend-item-list {
    margin-top: 8px;
    display: flex;
    overflow: auto;

    .chat-recommend-item {
      width: 272px;
      height: 72px;
      flex: 0 0 272px;
      background: #ffffff;
      box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
      border-radius: 12px;
      margin-right: 8px;
      padding: 8px;
      display: flex;
      align-items: center;

      .left {
        width: 56px;
        height: 56px;

        .chat-recommend-item-img {
          width: 100%;
          height: 100%;
          border-radius: 8px;
          object-fit: cover;
        }
      }

      .right {
        flex: 1;
        margin-left: 8px;

        .chat-recommend-item-title {
          font-family: PingFangSC-Regular;
          font-size: 13px;
          color: var(--text-color1);
          text-align: left;
          line-height: 19px;
          font-weight: 400;
          width: 184px;
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
        }

        .chat-recommend-item-bottom {
          display: flex;
          align-items: center;
          justify-content: space-between;

          .chat-recommend-item-left {
            display: flex;
            align-items: center;
            flex: 1;
          }

          .chat-recommend-item-origin-price {
            display: flex;
            align-items: center;
            text-decoration: line-through;
            margin-left: 4px;
          }

          .chat-recommend-item-price {
            display: flex;
            align-items: center;

            .chat-recommend-item-origin-price {
              font-family: DINAlternate-Bold;
              font-size: 12px;
              color: var(--split-line-color);
              text-align: left;
              font-weight: 700;
            }

            .chat-recommend-unit1 {
              color: var(--main-color);
              font-size: 12px;
              line-height: 12px;
            }

            .chat-recommend-item-price-num {
              color: var(--main-color);
              font-size: 16px;
              font-weight: 700;
              margin-left: 1px;
              margin-right: 1px;
            }

            .chat-recommend-unit2 {
              color: var(--main-color);
              font-size: 11px;
              font-weight: 500;
            }
          }

          .chat-recommend-item-btn {
            background-image: linear-gradient(117deg, #f5a623 0%, #ff722b 100%);
            border-radius: 12px;
            width: 38px;
            height: 20px;
            font-family: PingFangSC-Medium;
            font-size: 11px;
            color: #ffffff;
            font-weight: 500;
            display: flex;
            align-items: center;
            justify-content: center;
            flex: 0 0 38px;
          }
        }
      }
    }
  }
}
</style>

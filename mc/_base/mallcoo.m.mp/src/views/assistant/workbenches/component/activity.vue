<template>
  <div class="activity">
    <div class="top">
      <!-- 大图模式 -->
      <div class="ul" v-if="ui.mcObj.promotions">
        <div class="li">
          <send-btn :url="ui.mcObj.promotions[0].url" />
          <div class="banner">
            <img :src="formatImgUrl(ui.mcObj.promotions[0].banner)" class="banner_img" mode="widthFix" />
          </div>
          <div class="price_main">
            <div class="title">
              <div class="sign s1" v-if="ui.mcObj.promotions[0].promotionType === '团购'">
                {{ ui.mcObj.promotions[0].promotionType }}
              </div>
              <div class="sign s2" v-if="ui.mcObj.promotions[0].promotionType === '活动'">
                {{ ui.mcObj.promotions[0].promotionType }}
              </div>
              <div class="sign s2" v-if="ui.mcObj.promotions[0].promotionType === '优惠'">
                {{ ui.mcObj.promotions[0].promotionType }}
              </div>
              <div class="sign s1" v-if="ui.mcObj.promotions[0].promotionType === '秒杀'">
                {{ ui.mcObj.promotions[0].promotionType }}
              </div>
              <div class="sign s1" v-if="ui.mcObj.promotions[0].promotionType === '拼团'">
                {{ ui.mcObj.promotions[0].promotionType }}
              </div>
              <div class="title_text">{{ ui.mcObj.promotions[0].name }}</div>
            </div>
            <div class="price" v-if="ui.mcObj.promotions[0].purchasePrice !== '0'">
              <template v-if="ui.mcObj.promotions[0].promotionType === '活动' || ui.mcObj.promotions[0].promotionType === '优惠'">
                <div v-if="ui.mcObj.promotions[0].purchaseType === 2">
                  <div>￥</div>
                  <span class="price_text1">{{ ui.mcObj.promotions[0].purchasePrice }}</span>
                </div>
                <div v-if="ui.mcObj.promotions[0].purchaseType === 3">
                  <div>￥</div>
                  <span class="price_text1">{{ ui.mcObj.promotions[0].purchasePrice }}</span>
                  <div>元</div>
                  <div>+</div>
                  <div class="price_text1">{{ ui.mcObj.promotions[0].purchaseBonus }}</div>
                  <div>积分</div>
                </div>
                <div v-if="ui.mcObj.promotions[0].purchaseType === 1">
                  <div class="price_text1">{{ ui.mcObj.promotions[0].purchaseBonus }}</div>
                  <div>积分</div>
                </div>
                <div class="price_text2" v-if="ui.mcObj.promotions[0].crossedPrice">
                  <div>￥</div>
                  <div>{{ ui.mcObj.promotions[0].crossedPrice }}</div>
                </div>
              </template>
              <template v-if="ui.mcObj.promotions[0].promotionType !== '活动' && ui.mcObj.promotions[0].promotionType !== '优惠'">
                <div>
                  <div>￥</div>
                  <span class="price_text1">{{ ui.mcObj.promotions[0].purchasePrice }}</span>
                </div>
              </template>
            </div>
            <div class="activity_time" v-if="ui.mcObj.promotions[0].validity">
              <i class="iconfont icona-012_tubiao_shijian"></i>
              {{ ui.mcObj.promotions[0].validity }}
            </div>
            <div
              :class="[
                'activity_btn',
                {
                  btn1:
                    ui.mcObj.promotions[0].promotionType === '团购' ||
                    ui.mcObj.promotions[0].promotionType === '秒杀' ||
                    ui.mcObj.promotions[0].promotionType === '拼团',
                  btn2: ui.mcObj.promotions[0].promotionType === '活动' || ui.mcObj.promotions[0].promotionType === '优惠',
                },
              ]"
            >
              {{
                ui.mcObj.promotions[0].promotionType === "团购" ||
                ui.mcObj.promotions[0].promotionType === "秒杀" ||
                ui.mcObj.promotions[0].promotionType === "拼团"
                  ? "抢购"
                  : "参与"
              }}
            </div>
          </div>
          <div class="shop_list" v-if="ui.mcObj.promotions[0].showApplicableMerchants && ui.mcObj.promotions[0].showApplicableMerchants.length > 0">
            <div class="shop_label">适用商户</div>
            <div class="shop_li" v-for="(cItem, index) in ui.mcObj.promotions[0].showApplicableMerchants" :key="index">
              {{ cItem.merchantName }}
            </div>
          </div>
        </div>
      </div>
    </div>
    <!-- 小图模式 -->
    <div class="bottom" v-if="ui.mcObj.promotions && ui.mcObj.promotions.length > 1">
      <div class="ul_s">
        <div class="li_s" v-for="(item, index) in ui.mcObj.promotions.slice(1)" :key="index">
          <send-btn :url="item.url" />

          <div class="ul_s_top">
            <div class="ul_s_top_left">
              <img :src="formatImgUrl(item.thumbnail)" class="left_img" />
            </div>
            <div class="ul_s_top_price_main">
              <div class="title">
                <div class="sign s1" v-if="item.promotionType === '团购'">团购</div>
                <div class="sign s2" v-if="item.promotionType === '活动'">活动</div>
                <div class="sign s2" v-if="item.promotionType === '优惠'">优惠</div>
                <div class="sign s1" v-if="item.promotionType === '秒杀'">秒杀</div>
                <div class="sign s1" v-if="item.promotionType === '拼团'">拼团</div>
                <div class="title_text">{{ item.name }}</div>
              </div>
              <div class="price" v-if="item.purchaseType !== '0'">
                <template v-if="item.promotionType === '活动' || item.promotionType === '优惠'">
                  <div v-if="item.purchaseType === 2 && item.purchasePrice">
                    <div>￥</div>
                    <span class="price_text1">{{ item.purchasePrice }}</span>
                  </div>
                  <div v-if="item.purchaseType === 3">
                    <template v-if="item.purchasePrice">
                      <div>￥</div>
                      <span class="price_text1">{{ item.purchasePrice }}</span>
                      <div>元</div>
                      <div>+</div>
                    </template>
                    <div class="price_text1">{{ item.purchaseBonus }}</div>
                    <div>积分</div>
                  </div>
                  <div v-if="item.purchaseType === 1">
                    <div class="price_text1">{{ item.purchaseBonus }}</div>
                    <div>积分</div>
                  </div>
                  <div class="price_text2" v-if="item.crossedPrice">
                    <div>￥</div>
                    <div>{{ item.crossedPrice }}</div>
                  </div>
                </template>
                <template v-if="item.promotionType !== '活动' && item.promotionType !== '优惠'">
                  <div v-if="item.purchasePrice">
                    <div>￥</div>
                    <span class="price_text1">{{ item.purchasePrice }}</span>
                  </div>
                </template>
              </div>
              <div class="activity_time">
                <i class="iconfont icona-012_tubiao_shijian"></i>
                {{ item.validity }}
              </div>
              <div
                :class="[
                  'activity_btn',
                  {
                    btn1: item.promotionType === '团购' || item.promotionType === '秒杀' || item.promotionType === '拼团',
                    btn2: item.promotionType === '活动' || item.promotionType === '优惠',
                  },
                ]"
              >
                {{ item.promotionType === "团购" || item.promotionType === "秒杀" || item.promotionType === "拼团" ? "抢购" : "参与" }}
              </div>
            </div>
          </div>
          <div class="shop_list">
            <div class="shop_label">适用商户</div>
            <div class="shop_li" v-for="(cItem, cIndex) in item.showApplicableMerchants" :key="cIndex">
              {{ cItem.merchantName }}
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="activity_bottom">
      <chat-text :text="message.ui.content" :message="message" />
    </div>
  </div>
</template>
<script>
import chatText from "./chat-text.vue"
import sendBtn from "./send-btn.vue"
export default {
  name: "Activity",
  components: {
    chatText,
    sendBtn,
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
      ui: {},
    }
  },

  watch: {
    "message.ui.mcObj": {
      handler(newVal) {
        if (newVal) {
          this.handleMessageObj(this.message)
        }
      },
      immediate: true,
    },
  },

  methods: {
    handleMessageObj(message) {
      this.ui = message.ui
    },
  },
}
</script>

<style lang="scss" scoped>
// @import "@/static/iconfont.css";

.activity {
  background: var(--chat-block-bg2);
  border-radius: 16px;
  padding: 16px;
  max-width: 351px;
  .top {
    .ul {
      .li {
        border-bottom: 0.5px solid var(--split-line-color);
        padding-bottom: 12px;
        position: relative;

        .banner {
          .banner_img {
            width: 100%;
            border-radius: 12px;
            object-fit: fill;
          }
        }

        .price_main {
          position: relative;
          min-height: 50px;

          .title_text {
            width: 237px;
          }
        }

        .shop_list {
          display: flex;
          align-items: center;
          margin-top: 9.5px;
          flex-wrap: wrap;

          .shop_label {
            font-family: PingFangSC-Regular;
            font-size: 12px;
            color: var(--text-color3);
            text-align: left;
            line-height: 17px;
            font-weight: 400;
            flex: 0 0 auto;
          }

          .shop_li {
            font-family: PingFangSC-Regular;
            font-size: 10px;
            color: var(--text-color3);
            font-weight: 400;
            background: var(--btn-bg-color);
            padding: 1px 5px;
            border-radius: 8px;
            margin-left: 8px;
            flex: 0 0 auto;
          }
        }
      }
    }
  }
}

.bottom {
  .ul_s {
    .li_s {
      border-bottom: 0.5px solid var(--split-line-color);
      padding-bottom: 12px;
      padding-top: 12px;
      position: relative;
      .ul_s_top {
        display: flex;
        align-items: center;

        .ul_s_top_left {
          width: 60px;
          height: 60px;
          margin-right: 15px;

          .left_img {
            width: 100%;
            height: 100%;
            border-radius: 12px;
          }
        }

        .ul_s_top_price_main {
          position: relative;
          flex: 1;
        }
      }
    }
  }
}

.title {
  display: flex;
  align-items: center;
  margin-top: 8px;
  font-weight: 500;

  .sign {
    font-family: PingFangSC-Medium;
    font-size: 11px;
    font-weight: 500;
    line-height: 15px;
    padding: 0.5px 3px;
    border-radius: 3px;
    flex: 0 0 auto;
  }

  .s1 {
    background: #ffe6bd;
    color: #f5a623;
  }

  .s2 {
    color: #ff4c30;
    background: #ffded9;
  }

  .title_text {
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: var(--text-color1);
    font-weight: 500;
    margin-left: 4px;
    line-height: 20px;
    width: 215px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
}

.activity_btn {
  font-family: PingFangSC-Medium;
  font-size: 13px;
  color: #ffffff;
  text-align: left;
  line-height: 19px;
  font-weight: 500;
  padding: 4.5px 12px;
  background-image: linear-gradient(119deg, #f5a623 0%, #ff722b 100%);
  border-radius: 14px;
  position: absolute;
  right: 0;
  top: 29px;

  &.btn2 {
    background: #ff4c30;
  }

  &:active {
    background: rgba(0, 0, 0, 0.1);
  }
}

.price {
  display: flex;
  align-items: center;
  font-size: 12px;
  color: var(--main-color);
  text-align: center;
  line-height: 12px;
  font-weight: 700;
  margin-top: 2px;
  min-height: 23.5px;

  div {
    display: flex;
    align-items: center;
  }

  .price_text1 {
    font-family: DINAlternate-Bold;
    font-size: 20px;
    color: var(--main-color);
    font-weight: 700;
    line-height: 23.5px;
  }

  .price_text2 {
    font-family: DINAlternate-Bold;
    font-size: 14px;
    text-decoration: line-through;
    color: #c6baad;
    text-align: left;
    font-weight: 700;
    height: 23px;
    display: flex;
    align-items: center;
    margin-left: 4px;
  }
}

.ul_s_top_price_main .activity_time {
  font-family: PingFangSC-Regular;
  font-size: 10px;
  color: var(--text-color2);
  line-height: 17px;
  font-weight: 400;
  margin-top: 4px;
  display: flex;
  align-items: center;

  .iconfont {
    font-size: 12px;
    margin-right: 2px;
  }
}

.activity_time {
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: var(--text-color2);
  line-height: 17px;
  font-weight: 400;
  margin-top: 4px;
  display: flex;
  align-items: center;

  .iconfont {
    font-size: 16px;
    margin-right: 4px;
  }
}

.shop_list {
  display: flex;
  align-items: center;
  margin-top: 9.5px;
  flex-wrap: wrap;

  .shop_label {
    font-family: PingFangSC-Regular;
    font-size: 12px;
    color: var(--text-color3);
    text-align: left;
    line-height: 17px;
    font-weight: 400;
  }

  .shop_li {
    font-family: PingFangSC-Regular;
    font-size: 10px;
    color: var(--text-color3);
    font-weight: 400;
    background: var(--btn-bg-color);
    padding: 1px 5px;
    border-radius: 8px;
    margin-left: 8px;
    flex: 0 0 auto;
  }
}

.activity_bottom {
  padding-top: 12px;
}
</style>

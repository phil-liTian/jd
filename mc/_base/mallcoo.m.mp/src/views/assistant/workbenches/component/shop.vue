<!-- eslint-disable vue/no-use-v-if-with-v-for -->
<template>
  <div class="main">
    <!-- 单商户 -->
    <div class="single_shop" v-if="mcObj.shops.length === 1">
      <send-btn :url="message.ui.domain + 'a/home/' + message.ui.mallId + '/shop/detail?id=' + message.ui.mcObj.shops[0].merchantId"></send-btn>
      <div
        class="single_shop_top"
        @click="gotoPage(message.ui.domain + 'a/home/' + message.ui.mallId + '/shop/detail?id=' + message.ui.mcObj.shops[0].merchantId)"
      >
        <div class="shop_top">
          <div class="left">
            <img :src="formatImgUrl(mcObj.shops[0].logo)" class="left_img" />
            {{ mcObj.shops[0].merchantName }}
          </div>
          <div class="right" v-if="mcObj.shops[0].avgSpending">人均￥{{ mcObj.shops[0].avgSpending }}</div>
        </div>
        <div class="banner" v-if="mcObj.shops[0].banner">
          <img :src="formatImgUrl(mcObj.shops[0].banner)" mode="widthFix" class="banner_img" />
        </div>
        <div class="shop_detail">
          <div class="shop_detail_left">
            <div class="detail_text">{{ mcObj.shops[0].buildingNo }} {{ mcObj.shops[0].floor }}/{{ mcObj.shops[0].doorNo }}</div>
            <div class="detail_tips">{{ mcObj.shops[0].category }}/{{ mcObj.shops[0].secondCategory }}</div>
          </div>
          <div class="right_btn" :class="{ btnactive: isActive }" @mousedown="startHover" @mouseup="endHover" @mouseleave="endHover">
            <div class="iconfont iconarrow-right-copy el-icon-arrow-right"></div>
          </div>
        </div>
      </div>
      <template v-if="mcObj.shops[0].hasPromotion">
        <div class="single_activity_detail" v-if="mcObj.shops[0].arrayType1.length > 1">
          <div class="tips tips1">团购秒杀</div>
          <div class="shop_activity_ul">
            <div
              v-for="item in mcObj.shops[0].arrayType1"
              :key="item.id"
              class="shop_activity_li"
              :class="{ btnactive: item.isActive }"
              @click="gotoPage(item.url)"
              @mousedown="startItemHover(item)"
              @mouseup="endItemHover(item)"
              @mouseleave="endItemHover(item)"
            >
              <div class="left">
                <img :src="formatImgUrl(item.thumbnail)" class="left_img" />
              </div>
              <div class="right">
                <div class="title">{{ item.name }}</div>
                <div class="price">
                  <div class="price_main">
                    <template>
                      <div>￥</div>
                      <div class="price1">{{ item.purchasePrice }}</div>
                    </template>
                    <div class="price2" v-if="item.crossedPrice">￥{{ item.crossedPrice }}</div>
                  </div>
                  <div class="small_btn btn1">
                    抢购
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
        <div class="single_activity_detail" v-if="mcObj.shops[0].arrayType2 && mcObj.shops[0].arrayType2.length > 0">
          <div class="tips tips2">活动优惠</div>
          <div class="shop_activity_ul">
            <div
              v-for="item in mcObj.shops[0].arrayType2"
              :key="item.id"
              class="shop_activity_li"
              :class="{ btnactive: item.isActive }"
              @click="gotoPage(item.url)"
              @mousedown="startItemHover(item)"
              @mouseup="endItemHover(item)"
              @mouseleave="endItemHover(item)"
            >
              <div class="left">
                <img :src="formatImgUrl(item.thumbnail)" class="left_img" />
              </div>
              <div class="right">
                <div class="title">{{ item.name }}</div>
                <div class="price">
                  <div class="price_main">
                    <span class="price3">进行中</span>
                  </div>
                  <div class="small_btn2 small_btn">
                    参与
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </template>
    </div>
    <!-- 多商户 -->
    <div class="more_main" v-if="mcObj.shops.length > 1">
      <div
        class="see_more"
        v-if="!expand"
        :class="{ btnactive: isMoreActive }"
        @click="changeExpand"
        @mousedown="startMoreHover"
        @mouseup="endMoreHover"
        @mouseleave="endMoreHover"
      >
        查看全部
      </div>
      <div
        v-for="(pItem, index) in mcObj.shops"
        :key="index"
        class="more_shop"
        v-if="(!expand && index < 4) || expand"
        :style="!expand && index === 3 ? 'height: 42.5px' : ''"
      >
        <send-btn :url="message.ui.domain + 'a/home/' + message.ui.mallId + '/shop/detail?id=' + pItem.merchantId"></send-btn>
        <div class="more_shop_top" @click="gotoPage(message.ui.domain + 'a/home/' + message.ui.mallId + '/shop/detail?id=' + pItem.merchantId)">
          <div class="more_shop_top_main">
            <div class="left_logo">
              <img :src="formatImgUrl(pItem.logo)" class="shop_logo" />
            </div>
            <div class="main_info">
              <div class="info_title">{{ pItem.merchantName }}</div>
              <div class="address">
                {{ pItem.buildingNo }} {{ pItem.floor }}
                <span v-if="pItem.doorNo">/</span>
                {{ pItem.doorNo }}
                <span class="avgSpending" v-if="pItem.avgSpending"> 人均￥{{ pItem.avgSpending }} </span>
              </div>
              <div class="label">
                {{ pItem.category }}
                <span v-if="pItem.secondCategory">/</span>
                {{ pItem.secondCategory }}
              </div>
            </div>
          </div>
          <div class="btn">
            <div class="iconfont iconarrow-right-copy el-icon-arrow-right"></div>
          </div>
        </div>
        <template v-if="pItem.hasPromotion && !(!expand && index === 3)">
          <div class="single_activity_detail" v-if="pItem.arrayType1.length > 0">
            <div class="shop_activity_ul">
              <div
                v-for="cItem in pItem.arrayType1"
                :key="cItem.id"
                class="shop_activity_li"
                :class="{ btnactive: cItem.isActive }"
                @click="gotoPage(cItem.url)"
                @mousedown="startItemHover(cItem)"
                @mouseup="endItemHover(cItem)"
                @mouseleave="endItemHover(cItem)"
              >
                <div class="left">
                  <img :src="formatImgUrl(cItem.thumbnail)" class="left_img" />
                </div>
                <div class="right">
                  <div class="right_title">
                    <div class="small_btn btn1">{{ type[cItem.promotionType] }}</div>
                    <div class="title">{{ cItem.name }}</div>
                  </div>
                  <div class="price">
                    <div class="price_main">
                      <template>
                        <div>￥</div>
                        <div class="price1">{{ cItem.purchasePrice }}</div>
                      </template>
                      <div class="price2" v-if="cItem.crossedPrice">￥{{ cItem.crossedPrice }}</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="single_activity_detail" v-if="pItem.arrayType2.length > 0">
            <div class="shop_activity_ul">
              <div
                v-for="cItem in pItem.arrayType2"
                :key="cItem.id"
                class="shop_activity_li"
                :class="{ btnactive: cItem.isActive }"
                @click="gotoPage(cItem.url)"
                @mousedown="startItemHover(cItem)"
                @mouseup="endItemHover(cItem)"
                @mouseleave="endItemHover(cItem)"
              >
                <div class="left">
                  <img :src="formatImgUrl(cItem.thumbnail)" class="left_img" />
                </div>
                <div class="right">
                  <div class="right_title">
                    <div class="small_btn2 small_btn">{{ type[cItem.promotionType] }}</div>
                    <div class="title">{{ cItem.name }}</div>
                  </div>
                  <div class="price">
                    <div class="price_main">
                      <span class="price3">立即参与</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </template>
      </div>
    </div>
    <div class="text">
      <chat-text :text="message.ui.content" :message="message"></chat-text>
    </div>
    <div class="bottom_btn_list" v-if="mcObj.shops.length === 1 && false">
      <div
        class="bt_btn"
        v-if="mcObj.shops[0].hasMap"
        :class="{ btnactive: isNavActive }"
        @click="
          gotoPage(
            message.ui.domain +
              'a/map/' +
              message.ui.mallId +
              '/shop/p0#p=p1&mode=shop&fid=' +
              mcObj.shops[0].floorId +
              '&searchType=3&searchVal=' +
              mcObj.shops[0].merchantId,
          )
        "
        @mousedown="startNavHover"
        @mouseup="endNavHover"
        @mouseleave="endNavHover"
      >
        <div class="iconfont icona-023_tubiao_daohang"></div>
        去导航
      </div>
      <div
        class="bt_btn"
        :class="{ btnactive: isDetailActive }"
        @click="gotoPage(message.ui.domain + 'a/home/' + message.ui.mallId + '/shop/detail?id=' + message.ui.mcObj.shops[0].merchantId)"
        @mousedown="startDetailHover"
        @mouseup="endDetailHover"
        @mouseleave="endDetailHover"
      >
        商户详情
      </div>
    </div>
  </div>
</template>

<script>
import chatText from "./chat-text"
import sendBtn from "./send-btn.vue"
export default {
  name: "Shop",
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
      mcObj: {},
      expand: true,
      type: ["", "活动", "优惠", "团购", "拼团", "秒杀"],
      isActive: false,
      isMoreActive: false,
      isNavActive: false,
      isDetailActive: false,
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
    gotoPage(url) {
      console.log(url)
      return
    },

    handleMessageObj(message) {
      if (message.ui.mcObj.shops.length > 0) {
        message.ui.mcObj = this.handlePromotionsData(message.ui.mcObj)
      }
      this.mcObj = message.ui.mcObj
    },

    handlePromotionsData(mcObj) {
      mcObj.shops = mcObj.shops.map(pItem => {
        if (pItem.hasPromotion) {
          let arrayType1 = pItem.promotions?.filter(item => {
            item.thumbnail = item.thumbnail ? item.thumbnail : "sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png"
            return item.promotionType === 3 || item.promotionType === 4 || item.promotionType === 5
          })
          let arrayType2 = pItem.promotions?.filter(item => {
            item.thumbnail = item.thumbnail ? item.thumbnail : "sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png"
            return item.promotionType === 1 || item.promotionType === 2
          })
          pItem.arrayType1 = arrayType1 || []
          pItem.arrayType2 = arrayType2 || []
        }
        return pItem
      })
      if (mcObj?.shops?.length > 3) {
        this.expand = false
      }
      return mcObj
    },

    changeExpand() {
      this.expand = true
    },

    startHover() {
      this.isActive = true
    },
    endHover() {
      this.isActive = false
    },

    startItemHover(item) {
      this.$set(item, "isActive", true)
    },
    endItemHover(item) {
      this.$set(item, "isActive", false)
    },

    startMoreHover() {
      this.isMoreActive = true
    },
    endMoreHover() {
      this.isMoreActive = false
    },

    startNavHover() {
      this.isNavActive = true
    },
    endNavHover() {
      this.isNavActive = false
    },

    startDetailHover() {
      this.isDetailActive = true
    },
    endDetailHover() {
      this.isDetailActive = false
    },
  },
}
</script>

<style lang="scss" scoped>
.btnactive {
  background: rgba(0, 0, 0, 0.1) !important;
}

.main {
  width: 351px;
  background: var(--chat-block-bg2);
  border-radius: 16px;
  padding: 16px;
}
.single_shop_top {
  border-bottom: 1px solid var(--split-line-color);
  padding-bottom: 12px;
}
.single_shop {
  .banner {
    border-radius: 12px;
    margin-top: 14px;
    .banner_img {
      width: 100%;
      border-radius: 16px;
    }
  }
  .shop_detail {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 8px;
    .right_btn {
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 9px;
      background: var(--btn-bg-color);
      border-radius: 50%;
      width: 20px;
      height: 20px;
      .iconfont {
        font-size: 10px;
        color: var(--text-color1);
      }
    }
    .shop_detail_left {
      .detail_text {
        font-family: PingFangSC-Medium;
        font-size: 14px;
        color: var(--text-color1);
        font-weight: 500;
        line-height: 20px;
      }
      .detail_tips {
        font-family: PingFangSC-Regular;
        font-size: 10px;
        color: var(--text-color2);
        font-weight: 400;
        background: var(--btn-bg-color);
        padding: 1px 4px;
        line-height: 14px;
        margin-top: 5px;
        display: inline-block;
        border-radius: 4px;
        border: 1px solid var(--btn-border-color);
      }
    }
  }
  .shop_top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    .right {
      font-family: PingFangSC-Regular;
      font-size: 11px;
      color: var(--text-color2);
      text-align: right;
      font-weight: 400;
      line-height: 15px;
    }
    .left {
      font-family: PingFangSC-Medium;
      font-size: 14px;
      color: var(--text-color1);
      font-weight: 500;
      display: flex;
      align-items: center;
      line-height: 20px;
      .left_img {
        width: 24px;
        height: 24px;
        border-radius: 4px;
        margin-right: 8px;
      }
    }
  }
}
.single_activity_detail {
  margin-top: 12px;
  .tips {
    font-family: PingFangSC-Medium;
    font-size: 12px;
    color: var(--main-color);
    text-align: left;
    line-height: 17px;
    font-weight: 500;
    padding: 1.5px 5px;
    background: #ffe6bd;
    border-radius: 3px;
    display: inline-block;
  }
  .tips2 {
    color: #ff4c30;
    background: #ffded9;
  }
}
.shop_activity_ul {
  margin-top: 12px;
  display: flex;
  flex-wrap: nowrap;
  overflow: auto;
  .shop_activity_li {
    margin-right: 8px;
    background: #ffffff;
    box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
    border-radius: 12px;
    width: 272px;
    height: 72px;
    padding: 8px;
    display: flex;
    align-items: center;
    flex: 0 0 272px;
    .left {
      display: flex;
      align-items: center;
      width: 56px;
      height: 56px;
      margin-right: 8px;
      .left_img {
        width: 100%;
        height: 100%;
        border-radius: 6px;
      }
    }
    .right {
      .title {
        width: 185px;
        line-height: 19px;
        font-family: PingFangSC-Regular;
        font-size: 13px;
        color: var(--text-color1);
        font-weight: 400;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }
      .price {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-top: 4.5px;
        .price_main {
          font-family: DINAlternate-Bold;
          font-size: 12px;
          color: var(--main-color);
          text-align: center;
          line-height: 18.5px;
          font-weight: 700;
          max-width: 90px;
          flex-wrap: wrap;
          display: flex;
          align-items: center;
          .price1 {
            font-family: DINAlternate-Bold;
            font-size: 16px;
            color: var(--main-color);
            font-weight: 700;
            line-height: 18.5px;
          }
          .price2 {
            font-family: DINAlternate-Bold;
            font-size: 12px;
            margin-left: 1px;
            color: #c6baad;
            text-decoration: line-through;
            font-weight: 700;
          }
          .price3 {
            font-family: DINAlternate-Bold;
            font-size: 13px;
            color: var(--main-color);
            font-weight: 700;
            line-height: 18.5px;
          }
        }
      }
    }
  }
}
.small_btn {
  font-family: PingFangSC-Medium;
  font-size: 11px;
  color: #ffffff;
  font-weight: 500;
  background-image: linear-gradient(117deg, #f5a623 0%, #ff722b 100%);
  border-radius: 12px;
  padding: 2.5px 8px;
  line-height: 15px;
  flex: 0 0 auto;
  display: inline-block;
}
.small_btn2 {
  background-image: linear-gradient(117deg, #f55f23 0%, #ff2b2b 100%);
}
.text {
  padding-top: 12px;
  margin-bottom: 12px;
  position: relative;
  z-index: 9;
  background: var(--chat-block-bg2);
}
.bottom_btn_list {
  display: flex;
  align-items: center;
  justify-content: space-between;
  .bt_btn {
    background: #ffffff;
    box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
    border-radius: 20px;
    width: 153.5px;
    height: 40px;
    font-family: PingFangSC-Medium;
    font-size: 15px;
    color: var(--main-color);
    font-weight: 500;
    line-height: 21px;
    display: flex;
    align-items: center;
    justify-content: center;
    .iconfont {
      font-size: 15px;
      color: var(--main-color);
      margin-right: 5px;
    }
  }
}
.more_main {
  position: relative;
  .see_more {
    position: absolute;
    left: 50%;
    bottom: 8px;
    background: #ffffff;
    box-shadow: 0 2px 8px 0 rgba(70, 47, 19, 0.19);
    border-radius: 18px;
    width: 92px;
    height: 32px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-family: PingFangSC-Medium;
    font-size: 13px;
    color: var(--main-color);
    transform: translateX(-50%);
    text-align: left;
    line-height: 19px;
    font-weight: 500;
    z-index: 2;
  }
}
.more_shop {
  padding: 12px 0;
  border-bottom: 1px solid var(--split-line-color);
  position: relative;
  &:first-child {
    padding-top: 0;
  }
  .more_shop_top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    .btn {
      width: 20px;
      height: 20px;
      display: flex;
      align-items: center;
      justify-content: center;
      background: var(--btn-bg-color);
      border: 1px solid var(--btn-border-color);
      border-radius: 50%;
      .iconfont {
        font-size: 12px;
      }
    }
    .more_shop_top_main {
      display: flex;
      align-items: center;
      .left_logo {
        width: 60px;
        height: 60px;
        margin-right: 12px;
        .shop_logo {
          width: 60px;
          height: 60px;
          border-radius: 12px;
          border: 1px solid rgba(181, 163, 143, 0.16);
        }
      }
      .main_info {
        .info_title {
          font-family: PingFangSC-Medium;
          font-size: 14px;
          color: var(--text-color1);
          font-weight: 500;
          line-height: 20px;
          width: 175px;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }
        .address {
          font-family: PingFangSC-Regular;
          font-size: 11px;
          color: var(--text-color2);
          font-weight: 400;
          line-height: 15px;
        }
        .label {
          font-family: PingFangSC-Regular;
          font-size: 10px;
          color: var(--text-color2);
          font-weight: 400;
          line-height: 14px;
          padding: 1px 4px;
          background: var(--btn-bg-color);
          border: 1px solid var(--btn-border-color);
          border-radius: 4px;
          display: inline-block;
          margin-top: 8px;
        }
      }
    }
  }
}
.avgSpending {
  font-family: PingFangSC-Regular;
  font-size: 11px;
  color: var(--text-color3);
  font-weight: 400;
  margin-left: 5px;
}
</style>

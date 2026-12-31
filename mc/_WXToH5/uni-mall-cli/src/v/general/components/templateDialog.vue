<template>
  <view>
    <view class="mask dis_block" catchtouchmove="preventTouchMove" v-if="mc_isShow || showGift" @tap="HandleClose"></view>
    <view :class="'pop_panel ' + (mc_isShow ? 'movetop' : 'movedown')" v-if="mc_isShow">
      <!--标题-->
      <view class="tit font16"
        >{{ templateDetail.diatit }}
        <text class="closebtn" @tap="HandleClose"></text>
      </view>
      <view class="mid">
        <view class="mid_views" v-if="templateDetail.payBonus && templateDetail.count > 0">
          <view class="views_scroll">
            <view class="views_card" v-for="items in templateDetail.payLadder" :key="items.value">
              <view class="cards_tit">单比转入满{{ items.value }}元享</view>
              <view class="cards_reward">
                <image class="cards_reward_img" v-if="items.neeSendPoints" src="https://i1.mallcoo.cn/sp_mall/7cj8s3b7-5ee1-4a62-a40a-1c015e2f1ff6.png"></image>
                <view class="cards_reward_tit">200积分</view>
              </view>
              <view class="cards_reward" v-if="items.needSendCoupon">
                <image class="cards_reward_img" src="https://i1.mallcoo.cn/sp_mall/74j0sa1c-b35d-45b8-9b3d-6038ab09617b.png"></image>
                <view class="cards_reward_tit">优惠券{{ items.quancount }}张</view>
              </view>
              <view class="cards_reward" v-if="items.needSendLottery">
                <image class="cards_reward_img" src="https://i1.mallcoo.cn/sp_mall/77j2scc9-3e72-4480-ac4c-541afb90caf8.png"></image>
                <view class="cards_reward_tit">抽奖机会{{ items.gamecount }}次</view>
              </view>
              <view class="cards_btm">
                <view class="cards_detail" @click="handleGiftDiaStatus(true)">
                  <view>奖励详情</view>
                  <view class="uiconfont uicon-arrow-right-copy"></view>
                </view>
                <view class="cards_count">不限制</view>
              </view>
            </view>
            <view class="views_card" v-if="templateDetail.payLadder.length < 4">
              <view class="cards_reward">
                <image class="cards_reward_img" v-if="items.neeSendPoints" src="https://i1.mallcoo.cn/sp_mall/78m4c1f2-cabf-457e-9c11-16ac25282cec.png"></image>
              </view>
            </view>
          </view>
          <view class="views_card_info" v-if="templateDetail.onlyMaxBonus">友情提示：根据实际充值金额按最高奖励发放</view>
        </view>

        <!-- <view class="mid-line fitheight" v-if="templateDetail.payBonus && templateDetail.count > 0" @click="handleGiftDiaStatus(true)">
          <view class="lef">附赠权益</view>
          <view class="rig giftrig">
            <scroll-view scroll-x="true" class="gift_btns">
              <view v-if="templateDetail.neeSendPoints" class="btns_line"><image class="line_img"
                src="https://i1.mallcoo.cn/sp_mall/7cj8s3b7-5ee1-4a62-a40a-1c015e2f1ff6.png"></image>{{ templateDetail.sendPoints }}积分</view>
              <view v-if="templateDetail.needSendCoupon" class="btns_line"><image class="line_img" src="https://i1.mallcoo.cn/sp_mall/74j0sa1c-b35d-45b8-9b3d-6038ab09617b.png"></image>优惠券{{ templateDetail.quancount }}张</view>
              <view v-if="templateDetail.needSendLottery" class="btns_line"><image class="line_img" src="https://i1.mallcoo.cn/sp_mall/77j2scc9-3e72-4480-ac4c-541afb90caf8.png"></image>抽奖机会{{ templateDetail.gamecount }}次</view>
            </scroll-view>
            <view class="gift_detail">奖励详情<view class="uiconfont uicon-arrow-right-copy"></view></view>
            <view class="gift_info">单笔转入金额满{{ templateDetail.payBonusMinMoney }}元可享受以上奖励</view>
          </view>
        </view> -->
        <view :class="['mid-line', { midlinetips: isShowMore }]" :style="isShowMore ? '' : moreHeight">
          <view class="lef">适用门店</view>
          <view class="rig"
            ><view id="fitShops" :class="{ rigtips: isShowMore }">{{ templateDetail.fitshops }}</view>
            <view class="bill-pannel-unfoldbtn" v-if="isShowMore" @click="isShowMore = !isShowMore">
              <view class="unfold-text">更多</view>
              <view class="unfold-arrow"></view>
            </view>
          </view>
        </view>
        <view class="mid-line">
          <view class="lef">使用说明</view>
          <view class="rig"><mc-richtext :text="templateDetail.detailDesc"></mc-richtext> </view>
        </view>
      </view>
    </view>
    <view class="modal" v-if="showGift">
      <view class="inner">
        <view class="inner_tit">附赠权益</view>
        <view v-if="templateDetail.neeSendPoints" class="inner_sub">积分</view>
        <view class="inner_item" v-if="templateDetail.neeSendPoints">
          <image class="item_lf" src="https://i1.mallcoo.cn/sp_mall/72k1269c-2c41-4df1-933d-b99f51234011.png"></image>
          <view class="item_rig">
            <view class="item_rig_tit">送{{ templateDetail.sendPoints }}积分</view>
            <view class="item_rig_sub">领取后生效</view>
          </view>
        </view>
        <template v-if="templateDetail.needSendLottery">
          <view class="inner_sub" v-if="templateDetail.needSendLottery">抽奖机会</view>
          <view class="inner_item" v-for="item in templateDetail.sendLottery" :key="item.lotteryId">
            <image class="item_lf" src="https://i1.mallcoo.cn/sp_mall/75kc2796-cccd-4595-8912-525f5c3801d3.png"></image>
            <view class="item_rig">
              <view class="item_rig_tit"
                >{{ item.name }}<text class="rig_tit_count">x{{ item.sendCount }}</text></view
              >
              <view class="item_rig_sub">{{ item.eStartTime }} - {{ item.eEndTime }}</view>
            </view>
          </view>
        </template>
        <template v-if="templateDetail.needSendCoupon">
          <view class="inner_sub">券</view>
          <view class="inner_item">
            <mc-quan ref="mcquan" :customQuanData="{ quanList: items.quanLIst, maxDisplay: null }"></mc-quan>
          </view>
          <!-- <view class="inner_item" v-for="item in templateDetail.sendCoupons" :key="item.ruleId">
            <image class="item_lf" src="https://i1.mallcoo.cn/sp_mall/7ck42692-7ffe-4225-aeb1-ce452b844065.png"></image>
            <view class="item_rig">
              <view class="item_rig_tit"
                >{{ item.name }}<text class="rig_tit_count">x{{ item.sendCount }}</text></view
              >
              <view class="item_rig_sub">{{ item.yxq }} </view>
            </view>
          </view> -->
        </template>
      </view>
      <view class="uiconfont uicon-close" @click="handleGiftDiaStatus(false)"></view>
    </view>
  </view>
</template>

<script>
  import mcRichtext from '@/components/mc-richtext/mc-richtext'
  export default {
    components: { mcRichtext },

    data() {
      return {
        isShowMore: false,
        moreHeight: 'height:100rpx !important',
        showGift: false,
        templateDetail: {},
        mc_isShow: false,
      }
    },
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      content: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      isShow: {
        handler: function (newVal, oldVal) {
          this.mc_isShow = newVal
          this.$nextTick(async () => {
            const res = await this.$common.queryElementInfoSync(`#fitShops`, this)
            const screenrate = 150 / 78
            console.log(res)
            if (res?.height > 40) {
              this.isShowMore = true
              this.moreHeight = `height:${res.height * screenrate}rpx !important;`
            }
          })
        },
        immediate: true,
      },
      content: {
        handler: function (newVal, oldVal) {
          this.templateDetail = newVal
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      handleGiftDiaStatus(isShow) {
        this.showGift = isShow
        if (isShow) {
          this.HandleClose()
        }
      },
      HandleClose() {
        this.mc_isShow = false
        this.$emit('HandleCanle')
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mask {
    z-index: 2000;
  }
  .pop_panel {
    transition: bottom 0.5s ease;
    height: calc(1200rpx + var(--safe-bottom));
    overflow: scroll;
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 2000;
    padding-bottom: var(--safe-bottom);
    &.movetop {
      animation: movetop 0.5s forwards;
    }
    &.movedown {
      animation: movedown 0.5s forwards;
    }

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $gray-500;
      position: relative;
      padding: 30rpx 0;
      .closebtn {
        display: block;
        position: absolute;
        top: 16rpx;
        right: 28rpx;
        width: 50rpx;
        line-height: 50rpx;
        text-align: center;
        z-index: 101;
        transform: rotate(45deg);
        &:before {
          content: '';
          display: inline-block;
          width: 40rpx;
          height: 2rpx;
          background: #333;
          vertical-align: middle;
          margin-left: -4rpx;
        }
        &:after {
          content: '';
          display: inline-block;
          width: 2rpx;
          height: 40rpx;
          background: #333;
          margin-left: -21rpx;
          vertical-align: middle;
        }
      }
    }

    .mid {
      display: flex;
      flex-direction: column;
      padding: 32rpx 32rpx 0;

      .mid-line {
        display: flex;
        margin-bottom: 24rpx;

        .lef {
          font-size: 28rpx;
          color: #909399;
          letter-spacing: 1.24rpx;
          width: 180rpx;
          white-space: nowrap;
        }

        .rig {
          width: 85%;
          font-size: 26rpx;
          color: #333333;
          margin-left: 24rpx;
          word-break: break-all;
          margin-bottom: 24rpx;

          &.giftrig {
            width: 100%;
            overflow-x: hidden;
          }
          .gift_btns {
            display: flex;
            overflow-x: scroll;

            .btns_line {
              background-image: linear-gradient(90deg, #feeaf8 0%, #feeef2 51%, #fff2ee 100%);
              border-radius: 8rpx;
              display: flex;
              align-items: center;
              justify-content: center;
              padding: 12rpx 16rpx;
              font-size: 24rpx;
              color: #fa2c19;
              margin-right: 16rpx;
              margin-bottom: 16rpx;
              white-space: nowrap;
              .line_img {
                width: 28rpx;
                height: 28rpx;
                margin-right: 10rpx;
              }
            }
          }
          .gift_detail {
            font-size: 24rpx;
            color: #f5a623;
            margin-bottom: 24rpx;
            display: flex;
            .uiconfont {
              font-size: 24rpx;
              margin-left: 12rpx;
            }
          }
          .gift_info {
            font-size: 22rpx;
            color: #999;
          }
          .rigtips {
            height: 100rpx;
            overflow: hidden;
          }
        }
        .bill-pannel-unfoldbtn {
          display: flex;
          justify-content: center;
          position: relative;
          left: 0;
          bottom: 25px;
          width: 100%;
          padding: 10px 0;
          background: linear-gradient(to bottom, rgba(#fff, 0.6) 0%, rgba(#fff, 1) 26%);
          z-index: 2;
          .unfold-text {
            font-size: 14px;
            color: #999;
            text-align: center;
          }
          .unfold-arrow {
            position: relative;
            text-align: center;
            @include arrow('bottom', #dedede, 8px, 8px);
            margin-left: 4px;
            margin-top: 2px;
          }
        }
      }
      .midlinetips {
        height: 120rpx;
      }
      .mid_views {
        height: 436rpx;
        border: 12rpx;
        background-image: url('https://i1.mallcoo.cn/sp_mall/79m48c77-407a-4d93-b2b6-9d02ff801166.png');
        background-size: cover; /* 或者可以使用 contain 根据需求 */
        background-position: center;
        background-repeat: no-repeat;
        margin-bottom: 24rpx;
        padding: 32rpx 0 32rpx 32rpx;
        overflow-x: hidden;
        .views_scroll {
          width: 672rpx;
          display: -webkit-inline-box;
          overflow: scroll;
          position: relative;
          margin-top: 76rpx;
          padding-top: 8px;
          .views_card {
            background-image: linear-gradient(180deg, #ff4551 0%, #ff6f3f 100%);
            border-radius: 16rpx;
            width: 216rpx;
            height: 248rpx;
            border-radius: 16rpx;
            background-color: #fff;
            display: flex;
            flex-direction: column;
            align-items: center;
            padding: 24rpx;
            margin-right: 24rpx;
            position: relative;
            .cards_tit {
              background-image: linear-gradient(90deg, #e7fa8d 0%, #abf863 100%);
              border-radius: 17rpx;
              width: 186rpx;
              height: 34rpx;
              border-radius: 9rpx;
              text-align: center;
              line-height: 34rpx;
              font-size: 20rpx;
              color: #051401;
              font-weight: 600;
              position: absolute;
              top: -17rpx;
              left: 18rpx;
              white-space: nowrap;
            }
            .cards_reward_list {
              display: flex;
              flex-direction: column;
              align-items: flex-start;
            }
            .cards_reward {
              display: flex;
              align-items: center;
              margin-top: 12rpx;
              .cards_reward_img {
                width: 20rpx;
                height: 20rpx;
                border-radius: 10rpx;
                margin-right: 5rpx;
              }
              .cards_reward_tit {
                font-size: 22rpx;
                color: #ffffff;
                line-height: 22rpx;
                font-weight: 600;
              }
            }
            .cards_btm {
              position: absolute;
              left: 0;
              bottom: 24rpx;
              width: 100%;
              display: flex;
              flex-direction: column;
              align-items: center;
              justify-content: center;
              .cards_detail {
                display: flex;
                align-items: center;
                font-size: 20rpx;
                color: #fff;
                margin-bottom: 24rpx;
                .uiconfont {
                  font-size: 20rpx;
                  margin-left: 5rpx;
                }
              }
              .cards_count {
                width: fit-content;
                max-width: 100%;
                background: rgba(111, 11, 33, 0.29);
                border-radius: 16rpx;
                height: 32rpx;
                text-align: center;
                line-height: 32rpx;
                padding: 2rpx 10rpx;
                font-size: 20rpx;
                color: #fff;
              }
            }
          }
        }
        .views_card_info {
          font-size: 22rpx;
          color: #999999;
          margin-top: 24rpx;
          text-align: center;
        }
      }
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }

  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
  .modal {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    z-index: 9000;
    .inner {
      position: relative;
      background: #f4f4f4;
      border-radius: 16rpx;
      padding: 24rpx;
      width: calc(100% - 80rpx);
      height: 800rpx;
      overflow-y: scroll;
      .inner_tit {
        font-size: 32rpx;
        color: #444;
        font-weight: 600;
        text-align: center;
        margin-bottom: 24rpx;
      }
      .inner_sub {
        font-size: 24rpx;
        color: #999;
        margin-bottom: 12rpx;
      }
      .inner_item {
        background: #fff;
        border-radius: 16rpx;
        padding: 32rpx;
        margin-bottom: 24rpx;
        display: flex;
        align-content: center;
        .item_lf {
          width: 64rpx;
          height: 64rpx;
          border-radius: 32rpx;
          margin-right: 32rpx;
        }
        .item_rig {
          font-size: 32rpx;
          color: #444;
          display: flex;
          flex-direction: column;
          justify-content: center;
          .item_rig_tit {
            display: flex;
            align-items: center;
            .rig_tit_count {
              margin-left: 16rpx;
              font-size: 24rpx;
              color: #999;
            }
          }
          .item_rig_sub {
            font-size: 24rpx;
            color: #999;
          }
        }
      }
    }
    .uiconfont {
      font-size: 80rpx;
      color: #fff;
      margin: 60rpx auto 0 auto;
    }
  }
</style>

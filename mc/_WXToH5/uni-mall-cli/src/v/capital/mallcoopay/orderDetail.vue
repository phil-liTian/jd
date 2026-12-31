<template>
  <view>
    <mc-head backgroundValue="transparent" title="订单详情"></mc-head>
    <view v-if="orderInfo">
      <view class="bill-top-gradient"></view>
      <view class="wrap" :style="wrapStyle">
        <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" :down="downOption" @down="downCallback" :height="mescrollHeight">
          <view class="bill-top-tips">
            <view class="tips-inner">
              <template v-if="orderInfo.PaymentOrderStatus === 3">
                <view class="tips-inner-content">
                  <view class="title">
                    <text class="uiconfont uicon-suc"></text>
                    <text class="text">交易成功</text>
                  </view>
                </view>
                <image class="tips-inner-icon tips-inner-icon-suc" :src="sucPic" />
              </template>
              <template v-if="orderInfo.PaymentOrderStatus === 4">
                <view class="tips-inner-content">
                  <view class="title">
                    <text class="uiconfont uicon-fail"></text>
                    <text class="text">交易取消</text>
                  </view>
                  <view class="desc" v-if="orderInfo.RefundReason">{{ orderInfo.RefundReason }}</view>
                </view>
                <image class="tips-inner-icon tips-inner-icon-fail" :src="failPic" />
              </template>
            </view>
          </view>
          <view class="bill-wrap">
            <view class="bill-pannel">
              <view class="bill-title-link" :data-url="orderInfo.ShopUrl" @click="gotoPage">
                <image class="img" :src="orderInfo.ShopLogo" />
                <view class="info ellipsis">
                  <view class="title ellipsis">{{ orderInfo.ShopName }}</view>
                </view>
                <view class="arrow-r"></view>
              </view>

              <view class="bill-pannel-con">
                <view class="bill-pannel-item">
                  <view class="bill-item-p">
                    <view class="bill-item-p-inner">
                      <view>
                        <view class="name">应付金额</view>
                      </view>
                      <view class="content">￥{{ orderInfo.PaymentAmount }}</view>
                    </view>
                    <view class="bill-item-p-subs" v-if="orderInfo.NotPartInDiscountAmount > 0">
                      <view class="bill-item-p-sub">
                        <view class="bill-item-p-sub-inner">
                          <view>
                            <view class="name">不参与优惠金额</view>
                          </view>
                          <view class="content">￥{{ orderInfo.NotPartInDiscountAmount }}</view>
                        </view>
                      </view>
                    </view>
                  </view>
                  <template v-if="orderInfo.DeductionDetailsModel && orderInfo.DeductionDetailsModel.length">
                    <view class="bill-item-p">
                      <view class="bill-item-p-inner">
                        <view>
                          <view class="name">总优惠金额</view>
                        </view>
                        <view class="content">-￥{{ orderInfo.TotalFreeAmount }}</view>
                      </view>
                    </view>
                    <view class="bill-pannel-inside">
                      <view class="bill-sub-pannel-item">
                        <view class="bill-sub-pannel-title">商场优惠</view>
                        <view class="bill-inside-item-p" v-for="(item, index) in orderInfo.DeductionDetailsModel" :key="index">
                          <view class="bill-inside-item-p-inner">
                            <view>
                              <view class="name">{{ item.RightsName }}</view>
                            </view>
                            <view class="content">-￥{{ item.AmountOffset }}</view>
                          </view>
                        </view>
                      </view>
                    </view>
                  </template>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner bill-item-p-inner--flex-center">
                    <view>
                      <view class="name">实付款</view>
                    </view>
                    <view class="content bill-amount fc_default">
                      <mc-numdot :number="orderInfo.OrderPrice" numSize="24" dotSize="19"></mc-numdot>
                    </view>
                  </view>
                </view>
              </view>
            </view>

            <view
              class="bill-pannel bill-pannel--sm"
              :class="{
                'bill-pannel--refundclose': isCloseRefundInfo && orderInfo.RefundOrderModelList && orderInfo.RefundOrderModelList.length && orderInfo.RefundOrderModelList.length > 1,
              }"
              v-if="orderInfo.PaymentOrderStatus === 3 && orderInfo.RefundOrderModelList && orderInfo.RefundOrderModelList.length"
            >
              <view class="bill-pannel-title">
                <text class="name">订单退款信息</text>
              </view>
              <view class="bill-pannel-con">
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name">合计实退金额</view>
                    </view>
                    <view class="content">￥{{ orderInfo.RefundUserAmount }}</view>
                  </view>
                </view>
                <view class="bill-pannel-inside" v-for="(item, index) in orderInfo.RefundOrderModelList" :key="index">
                  <view>
                    <view class="bill-inside-item-p">
                      <view class="bill-inside-item-p-inner">
                        <view>
                          <view class="name">退款订单{{ orderInfo.RefundOrderModelList.length - index }}</view>
                        </view>
                        <view
                          class="content"
                          :class="{
                            fc_default: item.RefundStatus != 3 && item.RefundStatus != 4,
                          }"
                        >
                          {{ item.RefundStatus == 3 ? '退款失败' : item.RefundStatus == 4 ? '退款成功' : '退款中' }}
                        </view>
                      </view>
                    </view>
                    <view class="bill-inside-item-p">
                      <view class="bill-inside-item-p-inner">
                        <view>
                          <view class="name">商品原价</view>
                        </view>
                        <view class="content">￥{{ item.RefundPrice }}</view>
                      </view>
                    </view>
                    <view class="bill-inside-item-p">
                      <view class="bill-inside-item-p-inner">
                        <view>
                          <view class="name">实退金额（扣除优惠后）</view>
                        </view>
                        <view class="content">￥{{ item.RefundedUserAmount }}</view>
                      </view>
                    </view>
                    <view class="bill-inside-item-p">
                      <view class="bill-inside-item-p-inner">
                        <view>
                          <view class="name">退款时间</view>
                        </view>
                        <view class="content">
                          {{ item.UpdateTime }}
                        </view>
                      </view>
                    </view>
                  </view>
                </view>
                <view class="bill-pannel-tip">
                  <view class="uiconfont uicon-tips"></view>
                  <view class="bill-tip-ul">
                    <view class="bill-tip-li"> 订单所使用权益及优惠将在订单全额退款后退回 </view>
                    <view class="bill-tip-li"> 如买单时使用了优惠，将在退款金额(原价)基础上按比例减去使用的优惠得出实退金额 </view>
                  </view>
                </view>
              </view>
              <view class="bill-pannel-unfoldbtn" v-if="isCloseRefundInfo && orderInfo.RefundOrderModelList && orderInfo.RefundOrderModelList.length && orderInfo.RefundOrderModelList.length > 1" @click="showRefundInfo">
                <view class="unfold-text">查看更多详情</view>
                <view class="unfold-arrow"></view>
              </view>
            </view>

            <view class="bill-pannel bill-pannel--sm" :class="{ 'bill-pannel--orderclose': isCloseOrderInfo }">
              <view class="bill-pannel-title">
                <text class="name">订单信息</text>
              </view>
              <view class="bill-pannel-con">
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">订单号</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.OrderTradeNo }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">订单创建时间</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.CreateTime }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.PaymentPlatformTradeNo">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">支付机构支付单号</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.PaymentPlatformTradeNo }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.PayTime">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">支付时间</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.PayTime }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.PayChannel">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">支付机构</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.PayChannel }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">商场</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.MallName }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">商户</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.ShopName }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.Mobile">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">买单用户手机号</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.Mobile }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.MemberInfoModel && orderInfo.MemberInfoModel.CardNo">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">买单会员卡号</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.MemberInfoModel.CardNo }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.MemberInfoModel && orderInfo.MemberInfoModel.CardGrade">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">买单会员等级</view>
                    </view>
                    <view class="content">
                      {{ orderInfo.MemberInfoModel.CardGrade }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="orderInfo.Desc">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">商家说明</view>
                    </view>
                    <view class="content" style="white-space: pre-wrap">
                      {{ orderInfo.Desc }}
                    </view>
                  </view>
                </view>
              </view>
              <view class="bill-pannel-unfoldbtn" v-if="isCloseOrderInfo" @click="showOrderInfo">
                <view class="unfold-text">查看更多详情</view>
                <view class="unfold-arrow"></view>
              </view>
            </view>
          </view>
        </mescroll-uni>
      </view>
    </view>
  </view>
</template>

<script>
  import mcNumdot from './components/mc-numdot/mc-numdot'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import { mapGetters } from 'vuex'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        isSuccess: false,
        orderInfo: null,
        orderid: 0,
        shopId: 0,
        sucPic: 'https://i1.mallcoo.cn/sp_mall/6cleubcf-fd9a-4074-ba99-93bfbe4bd8ac.png',
        failPic: 'https://i1.mallcoo.cn/sp_mall/68l6uc91-8853-4501-947e-1c9a50fc1f25.png',
        isCloseOrderInfo: true,
        isCloseRefundInfo: true,
        topNum: 0,
        upOption: {
          use: false,
        },
        downOption: {
          auto: false,
        },
        mescrollHeight: 0,
      }
    },
    components: {
      mcNumdot,
      MescrollUni,
    },
    computed: {
      ...mapGetters(['lightUid']),
    },
    onLoad() {
      const { orderid, sid } = this.$Route.query
      this.orderid = orderid
      this.shopId = sid
      this.mescrollHeight = `${this.windowScrollHeight}px`
      this.getOrderInfo()
    },

    methods: {
      downCallback() {
        this.getOrderInfo(true)
      },
      showOrderInfo() {
        this.isCloseOrderInfo = false
      },

      showRefundInfo() {
        this.isCloseRefundInfo = false
      },

      async getOrderInfo(isDown = false) {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderInfo',
          data: {
            OrderID: this.orderid,
            UUID: this.lightUid,
            ShopID: this.shopId,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.PaymentAmount = this.$common.priceToYuan(result.PaymentAmount)
          result.NotPartInDiscountAmount = this.$common.priceToYuan(result.NotPartInDiscountAmount)
          result.TotalFreeAmount = this.$common.priceToYuan(result.TotalFreeAmount)
          result.OrderPrice = this.$common.priceToYuan(result.OrderPrice)
          result.RefundUserAmount = this.$common.priceToYuan(result.RefundUserAmount)
          result.RefundOrderModelList.forEach((item) => {
            item.RefundPrice = this.$common.priceToYuan(item.RefundPrice)
            item.RefundedReceiveOrderPrice = this.$common.priceToYuan(item.RefundedReceiveOrderPrice)
            item.RefundedAllowanceAmount = this.$common.priceToYuan(item.RefundedAllowanceAmount)
            item.RefundedUserAmount = this.$common.priceToYuan(item.RefundedUserAmount)
          })
          result.DeductionDetailsModel.forEach((item) => {
            item.AmountOffset = this.$common.priceToYuan(item.AmountOffset)
          })

          result.ShopUrl = '/v/shop/detail/detail?id=' + result.ShopID

          if (this.$common.isNullOrEmpty(result.ShopLogo)) {
            result.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
          } else {
            result.ShopLogo = this.$common.formatImgUrl(result.ShopLogo, 40, 40)
          }
          this.orderInfo = result
          if (isDown) {
            this.mescroll.endSuccess(0, false)
          }
        } else {
          if (isDown) {
            this.mescroll.endErr()
          }
        }
      },
    },
  }
</script>
<style>
  page {
    position: relative;
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common.scss';

  .bill-top-gradient {
    position: fixed;
    left: 0;
    top: 0;
    width: 100%;
    height: 50vh;
    background: $btn-bg;
    z-index: -1;
  }

  /deep/ .navbar {
    .mc-head-title {
      color: $white !important;
    }
  }

  .bill-wrap {
    position: relative;
    padding: 0 $padlr_normal 25px;
    margin-top: -54px;
    &::before {
      content: '';
      position: absolute;
      top: 54px;
      left: 0;
      width: 100%;
      min-height: 50vh;
      bottom: 0;
      background: $block-bg-white;
      border-radius: 0 !important;
    }
  }

  .bill-top-tips {
    min-height: 135px;
    background: $btn-bg;

    .tips-inner {
      display: flex;
      align-items: center;
      padding: 14px 50px 54px;
    }
    .tips-inner-content {
      width: 60%;
      .title {
        .uiconfont {
          font-size: 16px;
          color: $white;
          margin-right: 4px;
        }
        .text {
          font-size: 16px;
          color: $white;
          font-weight: bold;
        }
      }
      .desc {
        margin-top: 7.5px;
        font-size: $h5-font-size;
        color: $white;
        white-space: pre-wrap;
      }
    }
    .tips-inner-icon {
      margin-left: auto;
      &-suc {
        width: 59px;
        height: 43.5px;
      }
      &-fail {
        width: 56.5px;
        height: 44.5px;
      }
    }
  }

  .bill-pannel--refundclose {
    height: 260px;
    overflow: hidden;
  }

  .bill-pannel--orderclose {
    height: 124px;
    overflow: hidden;
  }

  .bill-pannel-unfoldbtn {
    display: flex;
    justify-content: center;
    position: absolute;
    left: 0;
    bottom: 0;
    width: 100%;
    padding: 23px 0 14px;
    background: linear-gradient(180deg, rgba(#fff, 0) 0%, rgba(#fff, 0.41) 24%, rgba(#fff, 0.85) 29%, #fff 50%);
    z-index: 2;
    .unfold-text {
      font-size: $h5-font-size;
      color: $gray-300;
      text-align: center;
    }
    .unfold-arrow {
      position: relative;
      text-align: center;
      margin-left: 4px;
      margin-top: 2px;
      width: 8px;
      height: 8px;
      border-width: 1px 1px 0 0;
      border-style: solid;
      border-color: #dedede;
      transform: rotate(135deg);
    }
  }
</style>

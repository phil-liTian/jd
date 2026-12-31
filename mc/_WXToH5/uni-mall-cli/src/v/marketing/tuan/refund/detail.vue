<template>
  <view>
    <mc-head title="申请退款"></mc-head>
    <view class="grp" :style="wrapStyle">
      <view class="grp-item">
        <view class="flm-inner dis_flex">
          <view class="pic">
            <image :src="orderData.imgSrc" mode="widthFix"></image>
          </view>
          <view class="flm-box box_flex">
            <view class="tit font16">{{ orderData.TuanName }}</view>
            <view class="spgrp-pirce">
              <text class="fc_default font18">￥{{ orderData.TuanPrice }}</text>
              <text class="type font14">×{{ orderData.OrderItemCount }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="flm-con">
        <view class="flm-detaillist font14">
          <view class="item f_color999">
            <text>小计</text>
            <text class="fr">￥{{ orderData.subtotal }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.TuanType == 2 && orderData.discount">
            <text>拼单优惠</text>
            <text class="fr">-￥{{ orderData.discount }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.disPrice > 0">
            <text>会员优惠{{ orderData.isVipCard ? '(付费会员)' : '' }}</text>
            <text class="fr">-￥{{ orderData.disPrice }}</text>
          </view>
          <view class="item f_color999" v-if="orderData.UsedScore > 0">
            <text>{{ jifen }}抵扣</text>
            <text class="fr">-￥{{ orderData.ScorePrice }}（{{ orderData.UsedScore }}{{ jifen }})</text>
          </view>
        </view>
      </view>
      <view class="grptotal">
        <view class="fr num"
          >实付：<text class="fc_default" style="font-size: 35rpx">{{ orderData.payment }}</text></view
        >
      </view>
      <view class="flm-con mart10">
        <view class="flm-list flm-pay-type">
          <view class="sitem"
            >退款数量<text class="fr">{{ orderData.RefundNum }}</text></view
          >
          <view class="sitem"
            >退款金额<view class="fr fc_default font18">{{ refundOrder.allPrice }}</view>
          </view>
        </view>
      </view>
      <view class="flm-con">
        <view class="tit">退款理由</view>
        <view class="grp-mardo">
          <text class="font16">{{ refundOrder.RefundReason }}</text>
          <!--未通过-->
          <image v-if="refundOrder.RefundStatus == 30" class="reviewicon" src="https://i1.mallcoo.cn/sp_mall/7du7re5e-0329-4c34-a0fc-b4403a487c96.png"></image>
          <!--已通过-->
          <image v-if="refundOrder.RefundStatus == 40" class="reviewicon" src="https://i1.mallcoo.cn/sp_mall/7cucr20d-8fea-4531-8f1b-3822e02f2fd3.png"></image>
        </view>
      </view>
      <view class="fixb_btn">
        <button v-if="refundOrder.button" @tap="reApply" :class="'btn2 ' + refundOrder.buttonClass">申请中,等待审核</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        oid: '',
        orderData: {
          imgSrc: '',
          TuanName: '',
          TuanPrice: '',
          OrderItemCount: '',
          subtotal: '',
          discount: '',
          TuanType: 0,
          UsedScore: '',
          ScorePrice: '',
          payment: '',
          RefundNum: '',
        },
        refundOrder: {
          allPrice: '',
          RefundReason: '',
          RefundStatus: 0,
          buttonClass: '',
          button: false,
        },
        jifen: '',
        refundOrderId: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.oid = this.options.oid || ''
      this.refundOrderId = this.options.refundOrderId || ''
      this.Sa = {
        ...this.Sa,
        id: this.refundOrderId,
      }
      this.jifen = this.$store.getters.ext.jifen
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      async getdata() {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          OrderId: self.oid,
          RefundOrderId: self.refundOrderId,
        }
        const res = await this.$axios({ url: `api/tuan/Refund/ApplyDetail`, data: postData })
        if (res.m === 1) {
          var redirect = false
          var redirectTo = ''

          if (this.$common.isNullOrEmpty(res.d) || res.d.RefundOrder == null) {
            redirect = true //未申请退款跳转申请页

            redirectTo = 'refund/apply?oid=' + self.oid
          } else {
            const refundOrder = res.d.RefundOrder
            redirect = refundOrder.RefundStatus != 10 && refundOrder.RefundStatus != 30 && refundOrder.RefundStatus != 40 && refundOrder.RefundStatus != 90
            if (redirect) {
              switch (refundOrder.RefundStatus) {
                case 0: //未申请
                case 20:
                  //取消退款
                  redirectTo = 'refund/apply?oid=' + self.oid
                  break
                default:
                  //其他状态跳转订单详情页
                  redirectTo = 'order/index?oid=' + self.oid
                  break
              }
            }
          }

          if (redirect) {
            const routeUrl = 'v/marketing/tuan/' + redirectTo
            self.$common.goRoutePage({ url: routeUrl })
            return
          }

          var data = res.d
          var imgSrc = '' //Logo

          if (!self.$common.isNullOrEmpty(data.TuanSmallImage)) {
            imgSrc = self.$common.formatImgUrl(data.TuanSmallImage, 80, 80)
          } else {
            imgSrc = self.$common.formatImgUrl(data.TuanBigImage, 80, 80, 1)
          }
          data.imgSrc = imgSrc
          data.TuanPrice = data.TuanPrice.toFixed(2)
          data.subtotal = (data.TuanPrice * data.OrderItemCount).toFixed(2)
          const refundOrder = res.d.RefundOrder
          refundOrder.Cash = refundOrder.Cash.toFixed(2)

          data.isVipCard = false
          if (data.PaidMemberDiscountPrice > 0) {
            data.isVipCard = true
            data.disPrice = (data.TuanPrice * data.OrderItemCount - data.PaidMemberDiscountPrice * data.OrderItemCount).toFixed(2)
          }
          if (!data.isVipCard && data.MemberDiscountPrice > 0) {
            data.disPrice = (data.TuanPrice * data.OrderItemCount - data.MemberDiscountPrice * data.OrderItemCount).toFixed(2)
          }

          data.payment = (data.TuanPrice * data.OrderItemCount - data.ScorePrice).toFixed(2)

          if (data.TuanType == 2 && data.GroupId > 0) {
            data.discount = (data.TuanPrice * data.OrderItemCount - data.OrderTotalPrice).toFixed(2)
            data.payment = (data.payment - data.discount).toFixed(2)
          }

          if (data.disPrice > 0) {
            data.payment = (data.payment - data.disPrice).toFixed(2)
          }

          if (data.payment > 0) {
            data.payment = '￥' + data.payment

            if (data.UsedScore > 0) {
              data.payment += ' +' + data.UsedScore + self.jifen
            }
          } else {
            if (data.UsedScore > 0) {
              data.payment = data.UsedScore + self.jifen
            }
          }

          if (refundOrder.RefundStatus == 10 || refundOrder.RefundStatus == 90) {
            refundOrder.buttonClass = 'disabled'
            refundOrder.button = true
          } else if (refundOrder.RefundStatus == 30) {
            refundOrder.buttonClass = ''
            refundOrder.button = true //退款审核失败提示
          } else {
            refundOrder.buttonClass = ''
            refundOrder.button = false
          }

          if (refundOrder.Cash > 0) {
            refundOrder.allPrice = '¥' + refundOrder.Cash

            if (refundOrder.Score > 0) {
              refundOrder.allPrice += '+' + refundOrder.Score + self.jifen
            }
          } else {
            refundOrder.allPrice = refundOrder.Score + self.jifen
          }
          self.orderData = data
          self.refundOrder = refundOrder
        }
      },
      async reApply() {
        const refundOrder = this.refundOrder

        if (refundOrder.RefundStatus != 30) {
          return
        }
        const self = this
        var postData = {
          MallId: self.$store.getters.mid,
          OrderId: this.oid,
          RefundOrderId: this.refundOrderId,
        }
        const res = await this.$axios({ url: `api/tuan/Refund/ResetApply`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const routeUrl = `v/marketing/tuan/refund/apply?oid=${self.oid}`
          self.$common.goRoutePage({ url: routeUrl })
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*退款详情*/
  .grp {
    padding-bottom: 140rpx;
  }
  .grp-item {
    background-color: $white;
    .flm-inner {
      padding: 20rpx $padlr_normal; //32rpx
    }
  }
  .grp {
    .s_btn_lg {
      border-radius: 0 !important;
    }
    .grp-mardo {
      padding: 30rpx $padlr_normal 40rpx; //32rpx
      background-color: $block-bg-white;
      width: 100%;
      border: none;
      word-break: break-all;
      color: $gray-500;
      font-size: $h3-font-size;
      height: 370rpx;
      position: relative;
      .reviewicon {
        width: 174rpx;
        height: 170rpx;
        position: absolute;
        bottom: 1;
        right: 0;
        z-index: 1;
      }
    }
  }
  .flm-inner {
    .pic {
      margin-right: 36rpx;
      image {
        width: 160rpx;
        height: 160rpx;
        border-radius: 10rpx;
      }
    }
    .flm-box {
      .tit {
        line-height: 44rpx;
        height: 88rpx;
        word-break: break-all;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-box-orient: vertical;
        -webkit-line-clamp: 2;
      }
      .price {
        margin-top: 30rpx;
      }
      .spgrp-pirce {
        display: flex;
        align-items: center;
        margin-top: 30rpx; //50rpx
      }
      .type {
        color: $gray-400;
        font-size: $h4-font-size;
        margin-left: auto;
      }
    }
  }
  .flm-con .tit {
    padding: 20rpx $padlr_normal; //32rpx
    font-size: $h4-font-size;
    color: $gray-400;
  }
  .flm-detaillist {
    padding: 10rpx 0;
    background-color: $block-bg-white;
    position: relative;
    &:before {
      content: '';
      position: absolute;
      top: 0;
      left: 32rpx;
      right: 32rpx;
      height: 1rpx;
      background: #f4f4f4;
    }
    &:after {
      content: '';
      position: absolute;
      bottom: 0;
      left: 32rpx;
      right: 32rpx;
      height: 2rpx;
      background: #f4f4f4;
    }
    .item {
      padding: 14rpx $padlr_normal; //32rpx
      line-height: 32rpx;
      display: flex;
      justify-content: space-between;
    }
  }
  .grptotal {
    overflow: hidden;
    background-color: $block-bg-white;
    color: $gray-300;
    border-top: 1rpx $border-gray-color solid;
    padding: 20rpx $padlr_normal; //32rpx
    .fstate {
      display: inline-block;
      margin-top: 10rpx;
      font-size: 28rpx;
    }
    .num text {
      font-weight: bold;
      font-size: 44rpx;
    }
    .lword {
      line-height: 48rpx;
      font-size: $h4-font-size;
    }
  }
  .flm-list {
    font-size: 32rpx;
    background-color: $white;
    .sitem {
      padding: 38rpx 24rpx;
      border-bottom: 1rpx $border-gray-color solid;
      overflow: hidden;
      &:after {
        content: '';
        display: block;
        clear: both;
        zoom: 1;
        overflow: hidden;
      }
      &:last-child {
        border: none;
      }
      text {
        color: $gray-400;
        em {
          padding-right: 10rpx;
        }
      }
    }
    [class^='ftype'] {
      margin: 0 20rpx;
      color: $white;
    }
    .posminus {
      padding: 32rpx;
      border-bottom: 1rpx #f4f4f4 solid;
      .ptit {
        color: $gray-500;
        font-size: 32rpx;
        margin-bottom: 10rpx;
      }
    }
  }
  .flm-pay-type {
    .sitem {
      height: 114rpx;
      line-height: 112rpx;
      padding: 0 $padlr_normal;
    }
    .sbar {
      line-height: normal;
      padding: 26rpx $padlr_normal; //32rpx
      height: inherit;
      border-bottom: 1rpx $border-gray-color solid;
      .mc_count {
        margin-top: 0;
        margin-right: 0;
        text {
          width: 50rpx;
          height: 50rpx;
          border-radius: 8rpx;
          background-color: #eee;
        }
        .num {
          width: 48rpx;
          height: 48rpx;
          background: transparent;
          color: $gray-400;
        }
        text:before,
        .plus:after {
          background-color: $gray-300;
        }
        .minus_disabled:before,
        .plus_disabled:before,
        .plus_disabled:after {
          background-color: $white !important;
        }
      }
      .numchose {
        margin-bottom: 14rpx;
        margin-top: 4rpx;
      }
      .sword {
        margin-top: 32rpx;
      }
    }
  }
  .hide {
    display: none !important;
  }
  .flm-detaillist:after {
    height: 0;
  }
</style>

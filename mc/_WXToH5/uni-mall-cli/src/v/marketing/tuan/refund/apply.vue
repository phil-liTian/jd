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
          <view class="sbar">
            <view class="numchose">
              退款数量
              <view class="fr">
                <mc-count v="0" :min="minLimit" :max="orderData.RefundOrderItemCount" @callback="callbackA"></mc-count>
              </view>
            </view>
            <view class="font12 f_color999 sword">已使用的团购单不可退款，当前可退数量：{{ canrefundCount }}</view>
          </view>
          <view class="sitem"
            >退款金额<view class="fr fc_default font18">{{ allPrice }}</view>
          </view>
        </view>
      </view>
      <view class="flm-con">
        <view class="tit">退款理由</view>
        <view class="grp-mardo">
          <textarea @input="textarea" placeholder-class="place-holder" class="txt font16" placeholder="请输入您的退款理由"></textarea>
        </view>
      </view>
      <view class="fixb_btn">
        <button v-if="orderData.RefundOrderItemCount - canrefundCount == 0" class="disabled" disabled="true">提交申请 </button>
        <button v-else class="btn2" @tap="poparch">提交申请</button>
      </view>
    </view>
  </view>
</template>

<script>
  // views/tuan/refund/index.js
  export default {
    data() {
      return {
        hiddenmodalput: true,
        //可以通过hidden是否掩藏弹出框的属性，来指定那个弹出框
        //_refundIndex :'/Refund/Detail',//退款详情页面
        tid: 0,
        //团购id
        maxLimit: 99,
        minLimit: 0,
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
          RefundOrderItemCount: 99,
        },
        //订单数据
        allPrice: '',
        //总价
        canrefundCount: '',
        //可退款数量
        buyerMsg: '',
        jifen: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.tid = this.options.oid || ''
      this.Sa = {
        ...this.Sa,
        id: this.tid,
      }
      this.jifen = this.$store.getters.ext.jifen
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      //this.getdata();
    },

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
      //获取数据
      async getdata() {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          OrderId: self.tid,
        }
        const res = await this.$axios({ url: `api/tuan/Refund/Detail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d.OrderItemDetail
          var imgSrc = '' //Logo

          if (!self.$common.isNullOrEmpty(data.TuanSmallImage)) {
            imgSrc = self.$common.formatImgUrl(data.TuanSmallImage, 80, 80)
          } else {
            imgSrc = self.$common.formatImgUrl(data.TuanBigImage, 80, 80, 1)
          }
          data.imgSrc = imgSrc
          const tuantype = data.TuanType == 1 ? '普通团购' : data.TuanType == 3 ? '秒杀' : '多人拼团'
          data.tuantype = tuantype
          data.datahref = `${self.$store.getters.domain}a/tuan/${self.$store.getters.mid}/Tuan/Snap?tid=${data.TuanId}&v=${data.TuanVersion}`
          data.TuanPrice = data.TuanPrice.toFixed(2)
          data.subtotal = (data.TuanPrice * data.OrderItemCount).toFixed(2)
          data.OrderTotalPrice = data.OrderTotalPrice.toFixed(2)
          self.canrefundCount = data.RefundOrderItemCount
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
          self.orderData = data
          self.canrefundCount = data.RefundOrderItemCount //_refundIndex: self.data._refundIndex,
          self.calculate(0)
        }
      },
      //加减控件
      callbackA: function (e) {
        this.calculate(e.detail.count)
      },
      calculate: function (count) {
        const self = this
        const orderData = this.orderData
        var price = Object.keys(orderData).length > 0 ? orderData.TuanPrice : ''
        var leftcount = orderData.RefundOrderItemCount - count

        if (orderData.TuanType == 2 && orderData.GroupId > 0) {
          price = orderData.GroupMasterPrice > 0 ? orderData.GroupMasterPrice : orderData.GroupPrice
        }

        var total = (count * price).toFixed(2)

        if (orderData.UsedScore > 0 && count > 0) {
          let score = 0
          price = 0
          const list = orderData.RefundOrderItemList

          for (var i in list) {
            if (i < count) {
              price += list[i].ItemCash
              score += list[i].ItemScore
            }
          }

          if (price > 0) {
            if (score > 0) {
              total = '¥' + price.toFixed(2) + '+' + score + self.jifen
            } else {
              total = '¥' + price.toFixed(2)
            }
          } else {
            if (score > 0) {
              total = score + self.jifen
            }
          }
        }
        self.allPrice = total
        self.canrefundCount = leftcount
      },
      //输入框内容获取
      textarea: function (e) {
        this.buyerMsg = e.detail.value
      },
      poparch: function (e) {
        const self = this
        if (!self._poparchThrottled) {
          self._poparchThrottled = self.$common.throttle(function () {
            self.hiddenmodalput = false
            const refundNum = self.orderData.RefundOrderItemCount - self.canrefundCount

            if (refundNum == 0) {
              self.$common.showToast('退款数量不能为0')
              return
            }

            if (self.$common.isNullOrEmpty(self.buyerMsg)) {
              self.$common.showToast('请先填写退款理由')
              return
            }
            self.poparchHandle(refundNum)
          })
        }
        self._poparchThrottled()
      },
      async poparchHandle(refundNum) {
        var postData = {
          MallID: this.$store.getters.mid,
          OrderId: this.tid,
          RefundNum: refundNum,
          RefundReason: this.buyerMsg,
        }
        const res = await this.$axios({ url: `api/tuan/Refund/Apply`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const routeUrl = `v/marketing/tuan/refund/detail?oid=${this.tid}&refundOrderId=${res.d}`
          this.$common.goRoutePage({ url: routeUrl }) ////跳转退款详情页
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
      /deep/.mc_count {
        margin-top: 0;
        margin-right: 0;
        text {
          width: 50rpx;
          height: 50rpx;
          border-radius: 8rpx;
          background-color: #eee;
        }
        .num {
          width: 55rpx;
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

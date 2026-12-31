<template>
  <view>
    <!--tab切换-->
    <mc-head title="团购单列表"></mc-head>
    <view class="prokind" :style="'top:' + navigationBarHeight + 'px'">
      <view class="inner">
        <view v-for="(item, index) in items" :key="index" :class="currentTab == index ? 'cur' : ''" @tap="selectedtab" :data-index="index">{{ item.name }}</view>
      </view>
    </view>
    <!--列表-->
    <view class="wrap" :style="wrapStyle">
      <view class="grp fixedpadt">
        <template v-for="(item, index) in listdata.Orders">
          <template v-if="!item.IsRefund">
            <view class="grp-item" :key="index">
              <view class="oitemtit">
                <text class="oitemstit">团购单</text>
                <text class="f_color999 font14">（{{ item.Id }}）</text>
              </view>
              <view v-for="(itemCoupons, index2) in item.Coupons" class="groupcodebox" :key="index2">
                <view class="gitem dis_flex">
                  <text class="font16 marr10">券码</text>
                  <view class="box_flex">
                    <text class="fc_default">{{ itemCoupons.CardVcode }}</text>
                  </view>
                  <!-- 未支付订单不显示查看券和退款 -->
                  <view v-if="!(item.OrderStatus == 0 || item.OrderStatus == 10 || item.OrderStatus == 30)" class="state" :data-imageurl="itemCoupons.ImgUrl" :data-name="itemCoupons.Name" :data-code="itemCoupons.CardVcode">
                    <text :class="itemCoupons.couponStatuesClass">{{ itemCoupons.CouponStatus }}</text>
                    <!-- <icon  class="uiconfont uicon-code"></icon> bindtap='codeBtnClicked' 暂时隐藏-->
                  </view>
                </view>
              </view>
            </view>
          </template>
          <template v-else>
            <view class="oitembar mart10 font14" :key="index">
              <text>
                <text class="oitemstit">团购单({{ item.SequenceCodeText }})</text>
              </text>
              <view :class="item.refundStatusClass + ' fr'" @tap="gotoDetail" :data-cash="item.SequenceRefundedCash" :data-url="item.refunddatahref"
                >{{ item.refundStatusText }}<view v-if="listdata.Order.PayCash > 0 && item.SequenceRefundedCash > 0" :class="'arrow-r ' + (item.arrowClass || '')"></view>
              </view>
            </view>
          </template>
        </template>
      </view>
    </view>
    <!--固底按钮-->
    <view v-if="listdata.Order.IsCanRefund" class="fixb_btn">
      <button @tap="gotoPage" :data-url="listdata.Order.bottonUrl" class="btn2">申请退款</button>
    </view>
    <view v-if="listdata.Order.IsAllRefunded" class="fixb_btn">
      <button disabled="true" class="disabled">已退款</button>
    </view>

    <!-- 券码弹窗 -->
    <mc-modal ref="codeModal">
      <view class="depop">
        <view class="taC font16 mart20">{{ toastCodeData.name }}</view>
        <image :src="toastCodeData.imageurl" mode="widthFix"></image>
        <view class="taC font14">{{ toastCodeData.code }}</view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        oid: '',
        //团购订单编号
        listdata: {
          Orders: [],
          Order: '',
        },
        //团购单列表数据
        couponfilterstatus: 0,
        //券码展示
        toastCodeData: {
          name: '',
          imageurl: '',
          code: '',
        },
        //券码展示内容
        bottomBtnStatus: '',
        //控制底部按钮能否点击
        currentTab: 0,
        items: [
          {
            id: 0,
            name: '全部',
            isSelected: true,
          },
          {
            id: 1,
            name: '未使用',
            isSelected: false,
          },
          {
            id: 2,
            name: '已使用',
            isSelected: false,
          },
          {
            id: 3,
            name: '退款',
            isSelected: false,
          },
        ],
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
      this.Sa = {
        ...this.Sa,
        id: this.oid,
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
    },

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
          OrderId: this.oid,
          CouponFilterStatus: self.couponfilterstatus,
        }
        const res = await this.$axios({ url: `api/tuan/Order/TuanDetail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.handel_item(res.d)
        }
      },
      handel_item: function (data) {
        const self = this
        var order = data.Order
        var orders = data.Orders

        for (var i in orders) {
          const data = orders[i]

          if (!data.IsRefund) {
            for (var j in data.Coupons) {
              var coupon = data.Coupons[j]
              var couponStatuesClass

              if (coupon.CouponStatus == '未使用') {
                couponStatuesClass = 'cor-blue '
              } else if (coupon.CouponStatus == '已使用') {
                couponStatuesClass = 'cor-green '
              } else if (coupon.CouponStatus == '已过期') {
                couponStatuesClass = 'f_color666 '
              } else {
                couponStatuesClass = 'f_color666 '
              }

              coupon.couponStatuesClass = couponStatuesClass
              coupon.ImgUrl = self.domain + 'a/home/' + coupon.ImgUrl
              data.Coupons[j] = coupon
              orders[i] = data
            }
          } else {
            var refundStatusText = ''
            var refundStatusClass = ''
            var refunddatahref = ''
            var refundUrl = '' //退款按钮跳转地址

            //var refundText = '' //退款按钮文案

            //var displayTicket = false //显示券按钮

            var applyUrl = `v/marketing/tuan/refund/apply?oid=${order.Id}&id=${data.Id}`
            var applyDetailUrl = `v/marketing/tuan/refund/detail?oid=${order.Id}&id=${data.Id}`
            var indexUrl = `${self.$store.getters.domain}a/tuan/${self.$store.getters.mid}/Refund/Index?oid=${order.Id}&id=${data.Id}`
            var payCenterRefundDetailUrl = `v/payment/refund?id=${data.RefundOrderId}`
            switch (data.RefundStatus) {
              case 0:
                //申请退款
                // refundText = '申请退款'
                refundStatusClass = 'cor-blue'
                refundStatusText = '退款中'
                refundUrl = applyUrl
                // displayTicket = true
                break

              case 10:
                //待审核
                //refundText = '待审核'
                refundStatusClass = 'cor-blue'
                refundStatusText = '退款中'
                if (order.PayOrderCreated) refundUrl = applyDetailUrl
                else refundUrl = indexUrl
                break

              case 20:
                //手动取消
                // refundText = '退款失败'
                refundUrl = indexUrl
                // displayTicket = true
                break

              case 30:
                //审核失败
                //refundText = '审核失败'
                if (order.PayOrderCreated) refundUrl = applyUrl
                else refundUrl = indexUrl
                // displayTicket = true
                break

              case 40: //审核成功
              case 50: //等待退款
              case 80:
                //手动退款
                refundStatusClass = 'cor-blue'
                refundStatusText = '退款中'

                if (order.ScoreReturnStatus > 0) {
                  if (order.ScoreReturnStatus == 110 && data.SequenceCodeScore > 0) {
                    refundStatusText += ' (已退' + self.$store.getters.ext.jifen + ':' + data.SequenceCodeScore + ')'
                  }

                  if (order.ScoreReturnStatus == 120) {
                    refundStatusText += ' (' + self.$store.getters.ext.jifen + '退还失败)'
                  }
                }
                //refundText = '退款中'
                if (order.PayOrderCreated) refundUrl = payCenterRefundDetailUrl
                else refundUrl = indexUrl
                break

              case 60:
                //退款成功
                refundStatusClass = 'cor-green'
                refundStatusText = '退款成功'

                if (data.SequenceCodeScore > 0) {
                  refundStatusText += ' (已退' + self.$store.getters.ext.jifen + ':' + data.SequenceCodeScore + ')'
                }

                //refundText = '退款成功'
                if (order.PayOrderCreated) refundUrl = payCenterRefundDetailUrl
                else refundUrl = indexUrl
                break

              case 70:
                //退款失败
                // displayTicket = true
                //refundText = '退款失败'
                if (order.PayOrderCreated) refundUrl = payCenterRefundDetailUrl
                else refundUrl = indexUrl
                break
            }

            refunddatahref = refundUrl
            refunddatahref = refunddatahref + '&refundOrderId=' + data.RefundOrderId
            data.refundStatusClass = refundStatusClass
            data.refundStatusText = refundStatusText
            data.arrowClass = refundStatusClass
            data.refunddatahref = refunddatahref
            orders[i] = data
          }
        }

        if (order.IsCanRefund) {
          order.bottonUrl = `v/marketing/tuan/refund/apply?oid=${order.Id}`
        }
        self.listdata.Order = order
        self.listdata.Orders = orders
      },
      //券码展示
      codeBtnClicked: function (e) {
        this.toastCodeData = e.currentTarget.dataset
        this.$showModal({
          name: 'codeModal',
          title: '',
          showCancel: false,
          confirmText: '关闭',
          success: (res) => {
            if (res.confirm) {
              this.toastCodeData = {
                name: '',
                imageurl: '',
                code: '',
              }
              this.getdata() //确定后刷新界面
            }
          },
        })
      },
      //tab切换
      selectedtab: function (e) {
        if (this.currentTab != e.currentTarget.dataset.index) {
          this.currentTab = e.currentTarget.dataset.index
          this.couponfilterstatus = this.items[e.currentTarget.dataset.index].id
          this.listdata.Orders = []
          this.listdata.Order = ''
          this.getdata()
        }
      },
      gotoDetail: function (e) {
        const cash = e.currentTarget.dataset.cash

        if (this.listdata.Order.PayCash > 0 && cash > 0) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .prokind {
    background-color: $block-bg-white;
    z-index: 11;
    position: fixed;
    left: 0;
    right: 0;
    border-bottom: 1rpx #eee solid;
    .swiper-box {
      height: 100rpx;
      white-space: nowrap;
      .sitem {
        font-size: $h4-font-size;
        line-height: 100rpx;
        text-align: center;
        position: relative;
        color: $gray-300;
        display: inline-block;
        padding: 0 40rpx;
        margin-right: 30rpx;
        white-space: nowrap;
        &:last-child {
          margin-right: 100rpx;
        }
        &.cur {
          color: $black;
        }
        &.cur::after {
          content: '';
          display: block;
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
          border-radius: 3px;
          width: 40rpx;
          height: 3px;
          background-color: $theme-color;
        }
      }
    }
    .switchbtn {
      position: absolute;
      right: 0;
      top: 0;
      width: 100rpx;
      height: 100rpx;
      padding: 0 20rpx;
      vertical-align: top;
      text-align: right;
      background: $white;
      z-index: 1;
      icon:before {
        font-size: 16rpx;
      }
    }
    .inner {
      padding: 0 $padlr_normal;
      width: 80%;
      white-space: nowrap;
      & > view {
        display: inline-block;
        line-height: 88rpx;
        font-size: $h4-font-size;
        text-align: center;
        color: $gray-300;
        margin-right: 100rpx;
      }
      & > view.cur {
        color: $black;
      }
      & > view.cur:after {
        content: '';
        display: block;
        margin: 0 auto;
        height: 6rpx;
        width: 40rpx;
        border-radius: 8rpx;
        background-color: $theme-color;
      }
    }
  }
  .prokind::-webkit-scrollbar {
    width: 10rpx;
    height: 4rpx;
  } /*滚动条样式*/
  .prokind::-webkit-scrollbar-thumb {
    background: rgba(221, 221, 221, 0.8);
  }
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
  /*团购订单详情列表*/
  .fixedpadt {
    padding-top: 96rpx;
  }
  .cor-green {
    color: $common-color !important;
  }
  .cor-blue {
    color: $bluetip-color;
  }
  .oitemtit {
    padding: 34rpx $padlr_normal 0; //32rpx
    color: $black;
  }
  .oitemstit {
    color: $black;
    font-size: $h3-font-size;
  }
  .groupcodebox {
    padding: 0 $padlr_normal;
    .gitem {
      font-size: $h4-font-size;
      padding: 36rpx 0;
      color: $gray-400;
      align-items: center;
      border-bottom: 1rpx $border-gray-color solid;
    }
    .state text {
      display: inline-block;
      margin-top: 10rpx;
    }
    .uicon-code {
      font-size: $h1-font-size;
      margin-left: 26rpx;
      :before {
        color: $gray-300;
      }
    }
  }
  .oitembar {
    padding: 38rpx $padlr_normal; //32rpx
    background-color: $block-bg-white;
    color: $gray-400;
    .arrow-r {
      display: inline-block;
      margin-left: 10rpx;
      border-color: $gray-400;
    }
  }
  .depop image {
    display: block;
    width: 320rpx;
    margin: 28rpx auto;
  }
</style>

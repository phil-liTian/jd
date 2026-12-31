<template>
  <view>
    <mc-head :class="showBg ? 'bill-headbg' : ''" backgroundValue="transparent" title="订单快照"></mc-head>
    <view v-if="orderInfo" :class="orderInfo.PaymentOrderStatus === 1 ? 'pagebottomS3' : ''">
      <view class="bill-top-tips" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content">
            <view class="title">
              <text class="text">等待支付</text>
            </view>
            <view class="desc">剩{{ countDownText ? countDownText : '' }}自动关闭</view>
          </view>
          <image class="tips-inner-icon tips-inner-icon-wait" :src="waitPic"></image>
        </view>
      </view>

      <view class="bill-wrap">
        <view class="bill-pannel">
          <view class="bill-title-link" :data-url="orderInfo.ShopUrl" @tap="gotoPage">
            <image class="img" :src="orderInfo.ShopLogo"></image>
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
                      <view class="content"> ￥{{ orderInfo.NotPartInDiscountAmount }} </view>
                    </view>
                  </view>
                </view>
              </view>
              <block v-if="orderInfo.DeductionDetailsModel && orderInfo.DeductionDetailsModel.length">
                <view class="bill-item-p" v-if="!orderInfo.IsAliSCF">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name">总优惠金额</view>
                    </view>
                    <view class="content"> -￥{{ orderInfo.TotalFreeAmount }} </view>
                  </view>
                </view>
                <view class="bill-pannel-inside">
                  <view class="bill-sub-pannel-item" v-if="orderInfo.DeductionDetailsModel && orderInfo.DeductionDetailsModel.length">
                    <view class="bill-sub-pannel-title">商场优惠</view>
                    <view v-for="(item, index) in orderInfo.DeductionDetailsModel" :key="index" class="bill-inside-item-p">
                      <view class="bill-inside-item-p-inner">
                        <view>
                          <view class="name">{{ item.RightsName }}</view>
                        </view>
                        <view class="content"> -￥{{ item.AmountOffset }} </view>
                      </view>
                    </view>
                  </view>
                </view>
              </block>
            </view>
            <view class="bill-item-p" v-if="orderInfo.IsAliSCF">
              <view class="bill-item-p-inner">
                <view>
                  <view class="name">总优惠金额</view>
                </view>
                <view class="content bill-amount fc_default"> -<mc-numdot :number="orderInfo.TotalFreeAmount" numSize="24" dotSize="19"></mc-numdot> </view>
              </view>
            </view>
            <view class="bill-item-p" v-else>
              <view class="bill-item-p-inner">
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

        <view class="bill-pannel bill-pannel--sm">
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
                  <view class="name f_color999" style="white-space: pre-wrap">商家说明</view>
                </view>
                <view class="content" style="white-space: pre-wrap">{{ orderInfo.Desc }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>

      <view class="fixed-bottom" v-if="orderInfo.PaymentOrderStatus === 1">
        <view class="bottom-tip" v-if="orderInfo.ShowDiscountTip">订单使用的权益与优惠将在订单取消后退回</view>
        <view class="bottom-btns">
          <button class="btn btn-default" :data-orderid="orderInfo.OrderID" hover-class="none" @tap="handleCancelOrder">取消订单</button>
          <button v-if="orderInfo.BtnCanPay" class="btn btn-primary" :data-item="orderInfo" hover-class="none" @tap="handlePay">立即付款</button>
          <button v-else class="btn btn-disabled" hover-class="none"> 不可支付 <view class="font10">取消或在下单小程序支付</view></button>
        </view>
      </view>
    </view>

    <mc-poppay ref="popPay"></mc-poppay>
    <mc-modal ref="mcModal"></mc-modal>
    <mc-modal ref="mcModal1"></mc-modal>
  </view>
</template>

<script>
  import mcNumdot from './components/mc-numdot/mc-numdot'
  import { mapGetters } from 'vuex'
  import myMixin from './utils/mixin'

  export default {
    mixins: [myMixin],
    data() {
      return {
        showBg: false,
        padBottom: '',
        countDownText: '',
        countTime: 0,
        interval: 1000,
        localStartTime: 0,
        count: 0,
        orderid: 0,
        shopId: 0,
        orderInfo: null,
        waitPic: 'https://i1.mallcoo.cn/sp_mall/65laue57-e998-407f-8e51-b6e12e8230ec.png',
        selectOrderID: '',
        payExtraData: {},
        timer: null,
      }
    },
    components: {
      mcNumdot,
    },
    computed: {
      ...mapGetters(['uid', 'lightUid', 'platform', 'miniOpenId', 'isInsideWechat']),
    },
    onLoad() {
      const { orderid, sid } = this.$Route.query
      this.orderid = orderid
      this.shopId = sid
    },
    onShow() {
      this.getOrderSnapShot()
    },
    onHide() {
      this.destoryCountDown()
    },
    onUnload() {
      this.destoryCountDown()
    },
    methods: {
      async cancelOrder() {
        uni.showLoading({
          mask: true,
          title: '正在取消订单...',
        })
        this.handleCancel(false, (m) => {
          uni.hideLoading()
          if (m === 1) {
            this.$showModal({
              name: 'mcModal1',
              title: '提示',
              content: '订单取消成功',
              showCancel: false,
              success: (res) => {
                if (res.confirm) {
                  this.gotoOrderDetailPage()
                }
              },
            })
          } else if (m === 1132) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              mask: true,
              title: '操作异常，该订单已取消，请勿重复操作！',
            })
            setTimeout(() => {
              this.gotoOrderDetailPage()
            }, 2000)
          } else if (m === 1135) {
            this.$showModal({
              name: 'mcModal1',
              title: '订单取消失败',
              content: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
              showCancel: false,
              success: (res) => {},
            })
          }
        })
      },

      onPageScroll(e) {
        if (e.scrollTop > this.statusBarHeight) {
          if (!this.showBg) {
            this.showBg = true
          }
        } else {
          if (this.showBg) {
            this.showBg = false
          }
        }
      },

      handlePay(e) {
        const { item } = e.currentTarget.dataset
        const { PayOrderID, SCFBizNo, OrderID, IsAliSCF, ShopID } = item
        this.payExtraData = {
          orderId: OrderID,
          shopId: ShopID,
        }
        this.openMallcooPay({
          id: IsAliSCF ? SCFBizNo : PayOrderID,
          extra: {
            channel: IsAliSCF ? 1 : 0,
            checkSCFUserAuth: true,
          },
          fail: (res) => {
            this.$common.showToast(res.errMsg)
          },
          success: (res) => {
            this.$common.goRoutePage({ url: `/v/capital/mallcoopay/paymentResult`, routeType: 'replaceAll', query: { orid: this.payExtraData.orderId, sid: this.payExtraData.shopId } })
          },
        })
      },

      async handleCancel(isAuto, cb) {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/CancelOrder',
          data: {
            isAuto,
            OrderID: this.orderid,
            ShopID: this.shopId,
            UUID: this.lightUid,
          },
        })

        if (typeof cb === 'function') {
          cb(res.m)
        }
      },

      handleCancelOrder(e) {
        const { orderid } = e.currentTarget.dataset
        this.selectOrderID = orderid
        this.$showModal({
          title: '提示',
          content: '是否确认取消订单？',
          success: (res) => {
            if (res.confirm) {
              this.cancelOrder()
            }
          },
        })
      },

      async getOrderSnapShot() {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderSnapShot',
          data: {
            OrderID: this.orderid,
            ShopID: this.shopId,
            UUID: this.lightUid,
          },
        })

        if (!this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.ShowDiscountTip = result.TotalFreeAmount > 0.01
          result.PaymentAmount = this.$common.priceToYuan(result.PaymentAmount)
          result.NotPartInDiscountAmount = this.$common.priceToYuan(result.NotPartInDiscountAmount)
          result.TotalFreeAmount = this.$common.priceToYuan(result.TotalFreeAmount)
          result.OrderPrice = this.$common.priceToYuan(result.OrderPrice)
          result.DeductionDetailsModel.forEach((item) => {
            item.AmountOffset = this.$common.priceToYuan(item.AmountOffset)
          })
          if (this.$common.isNullOrEmpty(result.ShopLogo)) {
            result.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
          } else {
            result.ShopLogo = this.$common.formatImgUrl(result.ShopLogo, 40, 40)
          }
          result.ShopUrl = '/v/shop/detail/detail?id=' + result.ShopID
          result.BtnCanPay = this.checkCanUsePay(result.IsAliSCF)
          this.orderInfo = result
          this.count = 0
          this.startCountDown(result.NowDate, result.ExpireDate)
        }

        if (res.m === 1124) {
          this.gotoOrderDetailPage()
        }
      },

      destoryCountDown() {
        if (this.timer) {
          clearInterval(this.timer)
          this.timer = null
          this.count = 0
          this.countDownText = '00秒'
        }
      },

      startCountDown(startDate, endDate) {
        const t0 = new Date().getTime()
        const t1 = new Date(startDate.replace(/\./g, '/')).getTime()
        const t2 = new Date(endDate.replace(/\./g, '/')).getTime()
        const t = t2 - t1

        if (t > 0) {
          this.count = 0
          this.countTime = t
          this.localStartTime = t0
          this.calcTime()
        } else {
          this.handleCancel(true, (m) => {
            if (m === 1 || m === 1132) {
              this.gotoOrderDetailPage()
            }
          })
        }
      },

      countDownEnd() {
        this.getOrderSnapShot()
      },

      calcTime() {
        const offset = new Date().getTime() - (this.localStartTime + this.count * this.interval)
        let nextTime = this.interval - offset
        if (nextTime < 0) {
          nextTime = 0
        }
        this.count++

        const t = this.countTime - this.interval
        if (t < 0) {
          this.destoryCountDown()
          this.countDownEnd()
        } else {
          this.countDownText = this.$common.formatDuring(t)
          this.countTime = t
          this.timer = setTimeout(() => {
            this.calcTime()
          }, nextTime)
        }
      },

      gotoOrderDetailPage() {
        this.$common.goRoutePage({
          url: `/v/capital/mallcoopay/orderDetail`,
          query: {
            sid: this.shopId,
            orderid: this.orderid,
          },
          routeType: 'replace',
        })
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common.scss';
  %box {
    border-radius: 16rpx;
    background: $block-bg-white;
    box-shadow: 0 0 20rpx 0 rgba(rgb(7, 2, 2), 0.1); // 0.3
  }

  /deep/ .navbar {
    .mc-head-title {
      color: $white !important;
    }
  }
  .bill-headbg {
    /deep/ .navbar {
      background: $btn-bg !important;
    }
  }

  .bill-top-tips {
    background: $btn-bg;
    .tips-inner {
      display: flex;
      align-items: center;
      padding: 28rpx 100rpx 145rpx;
    }
    .tips-inner-content {
      width: 62%;
      .title {
        .uiconfont {
          font-size: 32rpx;
          color: $white;
          margin-right: 8rpx;
        }
        .text {
          font-size: $h4-font-size;
          font-weight: bold;
          color: $white;
        }
      }
      .desc {
        margin-top: 4rpx;
        font-size: $h5-font-size;
        color: $white;
        white-space: pre-wrap;
      }
    }
    .tips-inner-icon {
      margin-left: auto;
      &-wait {
        width: 106rpx;
        height: 92rpx;
      }
    }
  }

  .bill-wrap {
    padding: 0 $padlr_normal 18rpx;
    margin-top: -108rpx;
  }
</style>

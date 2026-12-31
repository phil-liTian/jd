<template>
  <view>
    <mc-head title="买单记录"></mc-head>
    <view :style="wrapStyle">
      <view class="order-search-control" :style="searchStyle" id="searchInputID">
        <view :class="'search-inner ' + (searchVal !== '' ? '' : 'search-inner-disabled')">
          <view class="search-box">
            <input class="input" type="text" :value="searchVal" placeholder="输入商户搜索买单订单" placeholder-class="place-holder" @input="handleInput" @focus="handleFocus" @blur="handleBlur" />
            <view v-if="showClearBtn" class="search-clearbtn" @click="handleClearInput">
              <view class="uiconfont uicon-shanchu"></view>
            </view>
          </view>
          <button class="search-btn" @click="handleSearch">搜索</button>
        </view>
      </view>

      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" :down="downOption" @up="upCallback" @down="downCallback" :top="inputHeight" :height="mescrollHeight">
        <view class="order-list">
          <view v-for="(item, index) in list" :key="index" :class="'order-item ' + (!item.isShow ? 'order-item--hide' : '')" @click="gotoPage" :data-url="item.ItemUrl">
            <view class="order-title">
              <view class="order-create-time">{{ item.CreateTime }}</view>
              <view class="order-status order-status--wait" v-if="item.PaymentOrderStatus === 1">等待付款</view>
              <view class="order-status order-status--suc" v-if="item.PaymentOrderStatus === 3">交易成功</view>
              <view class="order-status order-status--fail" v-if="item.PaymentOrderStatus === 4">取消交易</view>
            </view>

            <view class="order-intro">
              <view class="order-intro-img">
                <image class="logo" :src="item.ShopLogo"></image>
              </view>
              <view class="order-intro-info">
                <view class="name ellipsis">{{ item.ShopName }}</view>
                <view class="desc ellipsis">{{ item.ShopAddress }}</view>
              </view>
              <view class="order-amount">￥{{ item.PaymentAmount }}</view>
            </view>

            <view class="order-payment">
              <template v-if="item.PaymentOrderStatus === 1">
                <view classs="fc_default" v-if="item.IsAliSCF">
                  <text>总优惠金额</text>
                  <view class="bill-amount fc_default"> -<mc-numdot :number="item.TotalFreeAmount" numSize="24" dotSize="19"></mc-numdot> </view>
                </view>
                <view class="bill-amount fc_default" v-else>
                  <text>待付金额</text>
                  <mc-numdot :number="item.OrderPrice" numSize="24" dotSize="19"></mc-numdot>
                </view>
              </template>
              <view v-else>
                <text class="refunded-amount fc_default" v-if="item.PaymentOrderStatus === 3 && item.RefundUserAmount > 0">已退款￥{{ item.RefundUserAmount }} </text>
                <view class="bill-amount">
                  <text>实付款</text>
                  <mc-numdot :number="item.OrderPrice" numSize="24" dotSize="19"></mc-numdot>
                </view>
              </view>
            </view>

            <view class="order-footer" v-if="item.PaymentOrderStatus === 1">
              <view class="payment-btns">
                <button class="payment-btn payment-btn-default" :data-orderid="item.OrderID" :data-index="index" @click.stop="handleCancelOrder" hover-class="true"> 取消订单 </button>
                <button v-if="item.BtnCanPay" class="payment-btn payment-btn-primary" :data-item="item" @click.stop="handlePay">去支付</button>
                <button v-else class="payment-btn payment-btn-disabled">
                  不可支付
                  <view class="font10">取消或在下单小程序支付</view>
                </button>
              </view>
            </view>
          </view>
        </view>
      </mescroll-uni>

      <view v-if="showLoginBtn" class="go-login-box">
        <button class="go-login-btn" @click="handleGoLogin">登录/注册</button>
      </view>
    </view>

    <mc-poppay ref="popPay"></mc-poppay>
    <mc-modal ref="mcModal"></mc-modal>
    <mc-modal ref="mcModal1"></mc-modal>
  </view>
</template>

<script>
  import mcNumdot from './components/mc-numdot/mc-numdot'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import { mapGetters } from 'vuex'
  import myMixin from './utils/mixin'

  export default {
    mixins: [MescrollMixin, myMixin],
    data() {
      return {
        searchStyle: '',
        searchData: '',
        searchVal: '',
        list: [],
        LastID: 0,
        showClearBtn: false,
        interval: 1000,
        localStartTime: 0,
        count: 0,
        showLoginBtn: false,
        upOption: {
          page: {
            size: 10,
          },
          onScroll: false,
          auto: false,
        },
        downOption: {
          auto: false,
        },
        inputHeight: 0,
        mescrollHeight: 0,
        payExtraData: {},
        timer: null,
      }
    },
    components: {
      mcNumdot,
      MescrollUni,
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'uid', 'lightUid', 'platform', 'miniOpenId', 'isInsideWechat']),
    },
    onLoad() {
      this.showLoginBtn = !this.$common.isLogin()
      this.searchStyle = `top:${this.navigationBarHeight}px`
      this.$nextTick(async () => {
        const res = await this.$common.queryElementInfoSync('#searchInputID')
        this.inputHeight = `${res.height}px`
        this.mescrollHeight = `${this.windowScrollHeight}px`
      })
    },

    onShow() {
      this.$store.dispatch('user/addUuidInfo', { busiType: 2 })
      this.$nextTick(() => {
        this.downCallback()
      })
    },

    onHide() {
      this.destoryCountDown()
    },

    onUnload() {
      this.destoryCountDown()
    },

    methods: {
      destoryCountDown() {
        if (this.timer) {
          clearTimeout(this.timer)
          this.timer = null
          this.count = 0
        }
      },

      downCallback() {
        this.LastID = 0
        this.mescroll.resetUpScroll()
      },

      upCallback(page) {
        this.getOrderList(page)
      },

      handleGoLogin() {
        this.$common.goAuthPage({ url: this.pageUrl })
      },

      async cancleOrder(orderId, cb) {
        uni.showLoading({
          mask: true,
          title: '正在取消订单...',
        })

        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/CancelOrder',
          data: {
            OrderID: orderId,
            UUID: this.lightUid,
          },
        })

        uni.hideLoading()

        if (res.m === 1) {
          cb()
          setTimeout(() => {
            this.downCallback()
          }, 300)
        } else if (res.m === 1132) {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            mask: true,
            title: '操作异常，该订单已取消，请勿重复操作！',
          })
          setTimeout(() => {
            this.downCallback()
          }, 1000)
        } else if (res.m === 1135) {
          this.$showModal({
            name: 'mcModal1',
            title: '订单取消失败',
            content: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
            showCancel: false,
            success: (res) => {},
          })
        }
      },

      handleCancelOrder(e) {
        const { orderid, index } = e.currentTarget.dataset
        this.$showModal({
          title: '提示',
          content: '是否确认取消订单？',
          success: (res) => {
            if (res.confirm) {
              this.cancleOrder(orderid, () => {
                this.list[index].isShow = false
              })
            }
          },
        })
      },

      async getOrderList(page) {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderList',
          data: {
            MallID: this.mid,
            LastID: this.LastID,
            Count: page.size,
            UUID: this.lightUid,
            ShopName: this.searchData,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d

            result.forEach((item) => {
              if (item.PaymentOrderStatus === 1) {
                item.ItemUrl = `/v/capital/mallcoopay/orderSnapshot?orderid=${item.OrderID}&sid=${item.ShopID}`
              } else {
                item.ItemUrl = `/v/capital/mallcoopay/orderDetail?orderid=${item.OrderID}&sid=${item.ShopID}`
              }

              item.isShow = true
              item.PaymentAmount = this.$common.priceToYuan(item.PaymentAmount)
              item.RefundUserAmount = this.$common.priceToYuan(item.RefundUserAmount)
              item.OrderPrice = this.$common.priceToYuan(item.OrderPrice)
              item.TotalFreeAmount = this.$common.priceToYuan(item.TotalFreeAmount)
              item.CountTime = new Date(item.ExpireDate.replace(/\./g, '/')).getTime() - new Date(item.NowDate.replace(/\./g, '/')).getTime()

              if (this.$common.isNullOrEmpty(item.ShopLogo)) {
                item.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
              } else {
                item.ShopLogo = this.$common.formatImgUrl(item.ShopLogo, 68, 68)
              }

              if (item.ShopName && item.ShopName.length > 12) {
                item.ShopName = item.ShopName.slice(0, 12) + '...'
              }

              item.BtnCanPay = this.checkCanUsePay(item.IsAliSCF)
            })

            this.list = this.LastID === 0 ? [...result] : [...this.list, ...result]
            this.LastID = result[result.length - 1].OrderID

            if (this.LastID === 0) {
              this.count = 0
              this.localStartTime = new Date().getTime()
              this.calcTime()
            }

            setTimeout(() => {
              this.mescroll.endSuccess(result?.length || 0, result?.length >= page.size)
            }, 300)
          } else {
            if (this.LastID === 0) {
              this.list = []
              this.mescroll.endSuccess(res.d?.length || 0, res.d?.length >= page.size)
            }
          }
        } else {
          this.mescroll.endErr()
        }
      },

      handleSearch() {
        if (this.searchVal !== '') {
          this.searchData = this.searchVal
          this.downCallback()
        }
      },

      handleInput(e) {
        this.searchVal = e.detail.value
        this.showClearBtn = this.searchVal !== ''
      },

      handleBlur() {
        setTimeout(() => {
          this.showClearBtn = false
        }, 100)
      },

      handleFocus() {
        this.showClearBtn = this.searchVal !== ''
      },

      handleClearInput() {
        const isReload = this.searchData === this.searchVal
        this.searchVal = ''
        this.searchData = ''
        if (isReload) {
          this.downCallback()
        }
        setTimeout(() => {
          this.showClearBtn = false
        }, 100)
        uni.hideKeyboard()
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

      startCountDown(i) {
        if (this.list[i].CountTime < 0) {
          this.list[i].CountDownText = ''
          this.list[i].PaymentOrderStatus = 4
          this.list[i].RefundUserAmount = this.list[i].OrderPrice
        } else {
          this.list[i].CountDownText = this.$common.formatDuring(this.list[i].CountTime)
          this.list[i].CountTime -= this.interval
        }
      },

      calcTime() {
        this.setCountTime()

        const offset = new Date().getTime() - (this.localStartTime + this.count * this.interval)
        let nextTime = this.interval - offset
        if (nextTime < 0) {
          nextTime = 0
        }
        this.count++

        if (!this.list.some((item) => item.PaymentOrderStatus === 1)) {
          this.destoryCountDown()
        } else {
          this.timer = setTimeout(() => {
            this.calcTime()
          }, nextTime)
        }
      },

      setCountTime() {
        this.list.forEach((item, index) => {
          if (item.PaymentOrderStatus === 1) {
            this.startCountDown(index)
          }
        })
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  %box {
    border-radius: 16rpx;
    background: $block-bg-white;
    box-shadow: 0 0 20rpx 0 rgba(#ccc, 0.3);
  }

  /deep/ .navbar {
    .title {
      color: $white;
    }
    background: $btn-bg;
  }

  .payment-btns {
    display: flex;
    .payment-btn {
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-direction: column;
      height: 80rpx;
      font-size: $h3-font-size;
      border-radius: 44rpx;
      &-default {
        color: $gray-300;
        border: 1px solid #eee;
      }
      &-primary {
        background: $btn-bg;
        font-weight: bold;
        color: $white;
      }
      &-disabled {
        background: #ddd;
        font-weight: bold;
        color: $white;
      }
      & + .payment-btn {
        margin-left: 36rpx;
      }
    }
  }

  .order-search-control {
    position: fixed;
    left: 0;
    right: 0;
    padding: 24rpx $padlr_normal;
    background: $block-bg-white;
    z-index: 99;
    .search-inner {
      display: flex;
      align-items: center;
      border-radius: 18px;
      padding: 4rpx;
      border: 1px solid $theme-color;
      .search-box {
        flex: 1;
        display: flex;
        align-items: center;
        .input {
          flex: 1;
          font-size: 26rpx;
          padding: 0 12rpx;
          background: transparent;
        }
        .search-clearbtn {
          padding: 4rpx 12rpx 4rpx 8rpx;
          .uiconfont {
            font-size: 36rpx;
            color: rgba(#000, 0.2);
          }
        }
      }
      .search-btn {
        border-radius: 18px;
        width: 110rpx;
        height: 54rpx;
        line-height: 54rpx;
        text-align: center;
        font-size: $h5-font-size;
        color: #fff;
        background: $btn-bg;
        padding: 0;
      }
      &-disabled {
        .search-btn {
          background: #d8d8d8;
        }
      }
    }
  }

  .order-list {
    padding: 10rpx $padlr_normal 0;
    .order-item {
      @extend %box;
      padding: 27rpx 27rpx 25rpx;
      max-height: 50vh;
      &--hide {
        max-height: 0;
        overflow: hidden;
        transition: all 0.3s;
        padding: 0;
      }
      & + .order-item {
        margin-top: 28rpx;
      }
      .order-title {
        display: flex;
      }
      .order-create-time {
        font-size: 26rpx;
        color: $gray-400;
      }
      .order-status {
        font-size: 26rpx;
        margin-left: auto;
        &--wait,
        &--suc {
          color: $theme-color;
        }
        &--fail {
          color: $gray-200;
        }
      }
      .order-intro {
        display: flex;
        align-items: center;
        margin-top: 42rpx;
      }
      .order-intro-img {
        width: 68rpx;
        height: 68rpx;
        margin-right: 19rpx;
        .logo {
          width: 100%;
          height: 100%;
          border-radius: 8rpx;
        }
      }
      .order-intro-info {
        flex: 1;
        min-width: 0;
        .name {
          font-size: $h3-font-size;
          font-weight: bold;
        }
        .desc {
          font-size: $h5-font-size;
          color: $gray-400;
          margin-top: 6rpx;
        }
      }
      .order-amount {
        font-size: 26rpx;
        color: $gray-300;
        text-align: right;
      }
      .refund-amount {
        font-size: 26rpx;
        text-align: right;
      }
      .order-payment {
        display: flex;
        justify-content: flex-end;
        margin-top: 30rpx;
      }
      .refunded-amount {
        margin-right: 5rpx;
      }

      .bill-amount {
        display: inline-block;
      }
      .order-footer {
        margin-top: 20rpx;
        margin-bottom: 7rpx;
      }
    }
  }

  .go-login-box {
    position: fixed;
    bottom: 32rpx;
    right: 30rpx;
    padding: 40rpx 0;
    z-index: 2;
  }

  .go-login-btn {
    display: flex;
    align-items: center;
    justify-content: center;
    min-width: 168rpx;
    height: 64rpx;
    border-radius: 32rpx;
    background: #ffffff;
    box-shadow: 0 0 12rpx 0 rgba(68, 76, 86, 0.12);
    border: 2rpx solid #ebeef5;
    background: $block-bg-white;
    font-size: 26rpx;
    color: #909399;
    z-index: 99;
  }
</style>

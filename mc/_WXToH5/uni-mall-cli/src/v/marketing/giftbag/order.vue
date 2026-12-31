<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="礼包订单" backgroundValue="rgba(255, 255, 255, 0)"></mc-head>
    <view class="order-content" :style="wrapStyle">
      <view class="order-list">
        <block v-for="(item, index) in orderList" :key="index">
          <view class="order-item">
            <view class="order-title">
              <view class="order-num">订单编号：{{ item.OrderNo }}</view>
              <view class="order-status">
                <text v-if="item.PayOrderStatus == 3 || item.PayOrderStatus == 4 || item.PayOrderStatus == -3" class="retype">({{ item.RefundType }})</text>
                <text :class="item.statusClass">{{ item.PayOrderStatusName }}</text>
              </view>
            </view>
            <view class="order-info">
              <view class="pic">
                <image :src="item.Photo"></image>
              </view>
              <view class="des">
                <view class="name">{{ item.RuleName }}</view>
                <view class="order-time">下单时间：{{ item.CreateTime }}</view>
              </view>
            </view>
            <view class="price" v-if="item.PayOrderStatus == 1 || item.PayOrderStatus == 2">
              <view class="price-text">实付金额：</view><view class="price-sign">¥</view><view class="price-num">{{ item.Amount }}</view>
            </view>
            <view class="item-button">
              <view class="lost-time" v-if="item.PayOrderStatus == 1"
                >支付剩余时间 <lottery-countdown :startDate="item.CurrentTime" :endDate="item.ExpiredTime" :data-index="index" @end="handleCountDownEnd" :data-id="item.OrderID"></lottery-countdown
              ></view>
              <view></view>
              <view class="buttons">
                <!-- 待支付 -->
                <block v-if="item.PayOrderStatus == 1">
                  <view class="primary-btn" @click="cancelOrderConfirm" :data-id="item.OrderID">取消订单</view>
                  <view class="confirm-btn ml16" @click="gotoPay" :data-id="item.PayOrderID">去支付</view>
                </block>
                <!-- 已支付 -->
                <block v-if="item.PayOrderStatus == 2">
                  <view class="primary-btn" @click="applyRefund" :data-id="item.OrderID" v-if="item.AnyTimeRefund">申请退款</view>
                  <view class="primary-btn ml16" @click="gotoOrderDetail" :data-id="item.OrderID">查看详情</view>
                </block>
                <!-- 已退款 -->
                <block v-if="item.PayOrderStatus == 4">
                  <view class="primary-btn" @click="gotoOrderDetail" :data-id="item.OrderID">查看详情</view>
                </block>
              </view>
            </view>
          </view>
        </block>
      </view>

      <!-- 加载中，加载完毕，暂无数据 -->
      <view class="nodatanew" v-if="loadText == '暂无数据'">
        <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="pic" mode="widthFix"></image>
        <view class="text">空空如也哦...</view>
      </view>
      <view v-else class="loadnew loadMargin" id="loadmsg">{{ loadText }}</view>
    </view>
    <view class="fixed-bottom">
      <view class="fixd-button" data-url="/v/coupon/mycoupon/index" @click="gotoPage">查看券包</view>
    </view>

    <!--支付弹框-->
    <mc-poppay :isShow="isPayShow" @closeCB="closepay" ref="popPay"></mc-poppay>

    <!--取消订单弹框-->
    <mc-modal ref="cancelpop"></mc-modal>

    <!--退款弹框-->
    <mc-modal ref="refundpop">
      <view class="refundbd">
        <view>确定退款么？</view>
        <view>退款后该礼包所有的券均作废</view>
      </view>
    </mc-modal>
  </view>
</template>
<script>
  import lotteryCountdown from './components/lottery-countdown'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageIndex: 1,
        PageSize: 6,
        loading: false,
        loadText: '',
        over: false,
        orderList: [],
        isShowCancleComfirm: false,
        checkedOrderId: '',
        refundOrderId: '',
        isPayShow: false,
      }
    },

    components: {
      lotteryCountdown,
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    onLoad() {
      this.getOrderList(true)
    },
    onShow() {
      this.pageIndex = 1
      this.PageSize = 6
      this.loading = false
      this.loadText = ''
      this.over = false
      this.orderList = []
      this.getOrderList(true)
    },
    methods: {
      async getOrderList(first) {
        //加载中 || 加载完成
        if (this.loading || this.over) {
          return
        }

        this.loading = true
        this.loadText = '正在加载中...'

        if (!first) {
          uni.showLoading({
            title: '加载中',
            mask: true,
          })
        }

        const pageIndex = this.pageIndex
        const PageSize = this.PageSize
        const postData = {
          PageIndex: pageIndex,
          PageSize: PageSize,
          MallID: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/GetOrderList`,
          data: postData,
        })
        if (res.d) {
          uni.hideLoading()
          const resData = res.d

          if (resData == null || resData.length == 0) {
            if (first) {
              this.loading = false
              this.loadText = '暂无数据'
            } else {
              this.loading = false
              this.loadText = '以上为全部'
            }

            this.over = true
          } else {
            for (var i in resData) {
              resData[i].Photo = this.$common.formatImgUrl(resData[i].Photo)
            }

            if (first) {
              if (res.c > this.pageSize) {
                this.orderList = resData
                this.loading = false
                this.loadText = '上拉加载'
              } else {
                this.orderList = resData
                this.loading = false
                this.loadText = '以上为全部'
              }
            } else {
              const orderList = this.orderList.concat(resData)

              this.orderList = orderList
              this.loading = false
              this.loadText = ''
            }
          }
        } else {
          uni.hideLoading()

          this.loading = false
          this.loadText = ''

          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      cancelOrderConfirm(e) {
        const checkedOrderId = e.currentTarget.dataset.id
        this.$showModal({
          name: 'cancelpop',
          confirmText: '确定',
          cancelText: '取消',
          content: '确定要取消订单吗',
          success: (res) => {
            if (res.confirm) {
              this.cancelOrder()
            }
          },
        })
        this.checkedOrderId = checkedOrderId
      },

      async cancelOrder(auto, id) {
        const postData = {
          ID: id || this.checkedOrderId,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/CancelOrder`,
          data: postData,
        })
        if (res.m) {
          if (!auto) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '取消成功',
            })
          }
          setTimeout(() => {
            this.pageIndex = 1
            this.PageSize = 6
            this.loading = false
            this.loadText = ''
            this.over = false
            this.orderList = []

            this.getOrderList(true)
          }, 500)
        } else {
          if (!auto) {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          } else {
            setTimeout(() => {
              this.pageIndex = 1
              this.PageSize = 6
              this.loading = false
              this.loadText = ''
              this.over = false
              this.orderList = []

              this.getOrderList(true)
            }, 500)
          }
        }
      },

      //查看订单详情
      gotoOrderDetail(e) {
        const id = e.currentTarget.dataset.id
        this.$common.goRoutePage({ url: `/v/marketing/giftbag/detail?id=${id}` })
      },

      //点击取消订单
      hideDiscountMcConModel() {
        this.cancelOrder()
      },

      //倒计时结束自动取消订单
      handleCountDownEnd(e) {
        const checkedOrderId = e.currentTarget.dataset.id
        this.cancelOrder(true, checkedOrderId)
      },

      //去支付
      gotoPay(e) {
        let PayOrderID = e.currentTarget.dataset.id
        this.$refs.popPay.accquireOrderInfo(PayOrderID)
      },
      //关闭支付弹框
      closepay() {
        this.isPayShow = false
      },
      //申请退款弹框
      applyRefund(e) {
        const refundOrderId = e.currentTarget.dataset.id
        this.refundOrderId = refundOrderId
        this.$showModal({
          name: 'refundpop',
          title: '提示',
          confirmText: '确定',
          cancelText: '再想想',
          success: (res) => {
            if (res.confirm) {
              this.refundConfirm()
            }
          },
        })
      },

      //确定退款
      async refundConfirm() {
        const postData = {
          ID: this.refundOrderId,
          Mallid: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/RefundOrder`,
          data: postData,
        })
        if (res.m) {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: '退款成功',
          })
          this.getOrderList(false)
        } else {
          this.$common.showToast(res.e)
        }
      },
    },
    onReachBottom() {
      this.pageIndex = this.pageIndex + 1
      this.getOrderList(false)
    },
  }
</script>
<style lang="scss" scoped>
  .hight-color {
    color: #ff3b30;
  }
  .order-content {
    padding-bottom: 180rpx;
  }
  .loadnew {
    line-height: normal;
  }
  .order-list {
    padding: 24rpx;
    .order-item {
      background: $white;
      border-radius: 16rpx;
      padding: 40rpx 24rpx;
      margin-bottom: 16rpx;
      .order-title {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 24rpx;
        .retype {
          margin-right: 8rpx;
        }
      }
      .order-info {
        display: flex;
        align-items: center;
        .pic {
          margin-right: 24rpx;
          image {
            width: 120rpx;
            height: 120rpx;
            border-radius: 10rpx;
          }
        }
        .des {
          .name {
            font-size: $h3-font-size;
            color: $level1-font-color;
          }
          .order-time {
            font-size: $h5-font-size;
            color: $level2-font-color;
            margin-top: 16rpx;
          }
        }
      }
      .price {
        padding: 19rpx 0 21rpx;
        text-align: right;
        font-size: $h5-font-size;
        color: $level1-font-color;
        line-height: 24rpx;
        display: flex;
        align-items: flex-end;
        justify-content: flex-end;
        .price-num {
          font-size: $h1-font-size;
          font-family: DINAlternate-Bold;
          line-height: 36rpx;
          margin-left: 4rpx;
        }
      }
      .item-button {
        display: flex;
        align-items: center;
        justify-content: space-between;
      }
      .lost-time {
        font-size: $h5-font-size;
        color: $level2-font-color;
        line-height: 24px;
      }
      .buttons {
        display: flex;
        align-items: center;
        .primary-btn {
          padding: 16rpx 32rpx;
          border: 1px solid $gray-100;
          border-radius: 200rpx;
        }
        .confirm-btn {
          padding: 16rpx 44rpx;
          background-image: $btn-bg;
          border-radius: 200rpx;
          color: $white;
        }
        .ml16 {
          margin-left: 16rpx;
        }
      }
    }
  }
  .fixed-bottom {
    width: 100%;
    padding: 24rpx 32rpx;
    padding-bottom: 26rpx;
    position: fixed;
    bottom: 0;
    z-index: 10;
    background: $white;
    box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 16rpx 16rpx 0 0;
    .fixd-button {
      width: 100%;
      height: 96rpx;
      line-height: 96rpx;
      text-align: center;
      background-image: $btn-bg;
      border-radius: 48rpx;
      color: $white;
      font-size: $h2-font-size;
    }
  }
  .nodatanew {
    .pic {
      display: block;
      width: 200rpx;
      height: 200rpx;
      margin: 370rpx auto 45rpx;
    }
    .text {
      color: $level2-font-color;
      font-size: $h4-font-size;
      text-align: center;
    }
  }
  .refundbd {
    color: #999;
    text-align: center;
    font-size: 32rpx;
    margin-bottom: 64rpx;
  }
</style>

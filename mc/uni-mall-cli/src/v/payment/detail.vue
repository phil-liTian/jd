<template>
  <view class="payment-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>

    <view class="payment-body">
      <view v-if="time.leftTime > 0 && isPaying" class="flm-prot font14">
        <text class="uiconfont uicon-wait"></text>
        温馨提示：请您在{{ time.minute }}分{{ time.second }}秒内去支付，逾时将取消订单
      </view>

      <view class="apay-tit taC">
        <view class="tit">{{ orderData.OrderType }}</view>
        <view class="count"
          ><text class="num">{{ orderData.Amount }}</text> 元</view
        >
        <view :class="orderData.State == 3 ? 'f-green' : 'f_tipcolor'">{{ orderData.StateString }}</view>
      </view>

      <view class="apay-detail">
        <!-- 支付单信息 -->
        <view class="list" v-for="(item, index) in paylist" :key="index">
          <view class="bar">
            <text class="name">{{ item.name }}</text>
            <view class="con fr">{{ item.con }}</view>
          </view>
        </view>

        <!--订单详情-->
        <view class="itemtog">
          <view :class="'tit' + (isShowOrderDetail ? ' ttogle' : '')" @click="handleToggle"
            >订单详情<text class="mallname">{{ orderData.OrderTitle }}</text></view
          >
          <template v-if="isShowOrderDetail">
            <view class="tlist" v-for="(item, index) in orderInfoList" :key="index">
              <view class="item">
                <text>{{ item.name }}</text>
                <text class="fr">{{ item.con }}</text>
              </view>
            </view>
          </template>
        </view>

        <!--退款记录-->
        <view v-if="refundList.length" class="itemrecord">
          <view class="tit">退款记录</view>
          <view class="refund-list">
            <view class="refund-item" v-for="(item, index) in refundList" :key="index" @click="gotoPage" :data-url="item.refundRedirect">
              <text class="box_flex">{{ item.time }}</text
              ><text class="count">{{ item.amount }}</text>
            </view>
          </view>
        </view>
      </view>
    </view>

    <view v-if="isPaying" class="fixb_btn">
      <button class="btn2" @click="handlePay">立即付款</button>
    </view>

    <!--支付组件-->
    <mc-poppay ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  // 支付状态
  const payState = {
    //待支付
    Watting: 1,
    //支付中
    Paying: 2,
    //支付成功
    Success: 3,
    //交易关闭
    Closed: 4,
  }

  export default {
    data() {
      return {
        headTitle: '支付明细',
        orderId: '', //订单编号
        paylist: [],
        orderInfoList: [],
        refundList: [],
        State: 0,
        orderData: {}, //订单信息
        isShowOrderDetail: false,
        isPaying: false,
        time: {
          leftTime: 0,
        },
      }
    },
    onLoad() {
      const { id } = this.$Route.query
      this.orderId = id
      this.getOrderDetail()
    },
    computed: {
      ...mapGetters(['mid', 'payDataSource']),
    },
    methods: {
      getPayStateStr(state) {
        switch (state) {
          case 1:
          case 2:
            return '待支付'
          case 3:
            return '支付完成'
          case 4:
            return '交易关闭'
          default:
            return ''
        }
      },
      processOrderNo(orderno) {
        if (orderno.length <= 28) return orderno
        orderno = orderno.substring(0, 12) + '....' + orderno.substring(orderno.length - 12, orderno.length)
        return orderno
      },

      //设置退款进度
      async renderRefund(refundList) {
        for (let i = 0; i < refundList.length; i++) {
          const orderNo = refundList[i]
          const res = await this.$axios({
            url: `api/pay/pay/GetOrderLog`,
            data: {
              OrderNo: orderNo,
              MallId: this.mid,
            },
          })

          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            if (res.d.Logs?.length) {
              const refundItem = {
                amount: '-' + res.d.Amount + '元',
                time: res.d.Logs[0].EventTime,
                refundRedirect: `/v/payment/refund?id=${orderNo}`,
              }
              this.refundList.push(refundItem)
            }
          }
        }
      },

      async getOrderDetail() {
        const url = this.$common.isLogin() ? 'pay/getorderinfo' : 'pay/GetOrderInfoWithOutLogin'
        const res = await this.$axios({
          url: `api/pay/${url}`,
          data: {
            OrderId: this.orderId,
            DataSource: this.payDataSource,
            MallId: this.mid,
            SupportAliOpenPay: false,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d

          //设置退款进度
          if (result.RefundList?.length) {
            this.renderRefund(result.RefundList)
          }

          // 设置付款倒计时
          if (result.State == payState.Paying || result.State == payState.Watting) {
            this.isPaying = true
            this.countDown(result.ExpireTime)
          }

          //设置订单主题信息
          this.orderData = {
            Amount: result.Amount.toFixed(2),
            StateString: this.getPayStateStr(result.State),
            State: result.State,
            OrderTitle: result.OrderTitle,
            OrderType: result.OrderType,
          }

          //设置支付信息
          let paylist = []
          if (result.State == payState.Success) {
            paylist = [
              {
                name: '支付方式',
                con: result.PayChannel,
              },
              {
                name: '支付时间',
                con: result.PaymentTime,
              },
            ]
          }
          paylist.push({
            name: '支付单号',
            con: this.processOrderNo(this.orderId),
          })
          if (result.State == payState.Success) {
            paylist.push({
              name: '支付方订单号',
              con: this.processOrderNo(result.TransactionId),
            })
          }
          this.paylist = paylist

          //设置订单信息
          const orderInfoList = []
          for (const key in result.OrderInfo) {
            orderInfoList.push({
              name: key,
              con: result.OrderInfo[key],
            })
          }
          this.orderInfoList = orderInfoList
        } else {
          this.isPaying = false
        }
      },
      handleToggle() {
        this.isShowOrderDetail = !this.isShowOrderDetail
      },
      countDown(end) {
        if (typeof end === String) {
          end = end.replace(/-/g, '/')
        } else {
          return
        }

        const endD = +new Date(end)
        const now = +new Date()
        let leftTime = parseInt((endD - now) / 1000)
        leftTime = leftTime <= 0 ? 0 : leftTime
        const time = {}
        if (leftTime <= 0) {
          time.minute = 0
          time.second = 0
          time.leftTime = 0
        } else {
          const s = leftTime % 60
          const m = parseInt((leftTime / 60) % 60)
          time.minute = m
          time.second = s
          time.leftTime = leftTime
        }

        this.time = time
        setTimeout(() => {
          this.countDown(end)
        }, 1000)
      },
      handlePay() {
        this.$refs.popPay.accquireOrderInfo(this.orderId)
      },
    },
  }
</script>

<style lang="scss">
  page {
    background-color: $block-bg-white;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  .payment-body {
    padding-bottom: 120rpx;
  }

  .flm-prot {
    padding: 0 $padlr_normal;
    background-color: $theme-color;
    vertical-align: middle;
    height: 80rpx;
    line-height: 80rpx;
    color: $white;
    .uicon-wait {
      font-size: $h3-font-size;
      margin-right: 16rpx;
      vertical-align: middle;
      &:before {
        color: $white;
      }
    }
  }

  .apay-tit {
    font-size: $h4-font-size;
    color: $gray-300;
    padding: 68rpx 0;
    .count {
      margin: 40rpx 0 20rpx;
      .num {
        font-size: 64rpx;
        color: $gray-500;
        font-weight: bold;
      }
    }
  }

  .apay-detail {
    .list {
      padding: 0 $padlr_normal;
      .bar {
        border-bottom: 1rpx $border-gray-color solid;
        padding: 32rpx 0;
        font-size: $h3-font-size;
        display: flex;
        justify-content: space-between;
        .name {
          color: $gray-300;
        }
        .con {
          color: $gray-500;
          width: 60%;
          word-break: break-all;
          text-align: right;
        }
      }
    }
  }

  .itemtog {
    .tit {
      padding: 32rpx 32rpx 20rpx;
      font-size: $h3-font-size;
      color: $gray-300;
      position: relative;
      &::after {
        content: '';
        position: absolute;
        right: 32rpx;
        bottom: 32rpx;
        @include kxtriangle(bottom, 16rpx, #999, 1rpx);
        transition: rotate 0.5s ease;
      }
      &.ttogle::after {
        bottom: 24rpx;
        transform: rotate(315deg);
      }
      .mallname {
        max-width: 300rpx;
        margin-right: 40rpx;
        color: $gray-500;
        float: right;
        font-size: $h4-font-size;
        text-overflow: ellipsis;
        overflow: hidden;
        white-space: nowrap;
      }
    }
    .tlist {
      padding: 20rpx 32rpx 20rpx 60rpx;
      color: $gray-500;
      font-size: $h4-font-size;
    }
  }

  .itemrecord {
    border-top: 1rpx $border-gray-color solid;
    margin: 0 32rpx;
    .tit {
      font-size: $h3-font-size;
      color: $gray-300;
      padding: 32rpx 0 16rpx;
    }
    .refund-list {
      padding-left: 28rpx;
      .refund-item {
        position: relative;
        display: flex;
        justify-content: space-between;
        padding: 24rpx 0;
        font-size: $h4-font-size;
        &:after {
          content: '';
          display: inline-block;
          position: absolue;
          right: 0;
          top: 50%;
          margin-top: 6rpx;
          @include kxtriangle(right, 16rpx, #999, 1rpx);
        }
        &:not(:last-child) {
          border-bottom: 1rpx $border-gray-color solid;
        }
        .count {
          padding-right: 10rpx;
        }
      }
    }
  }
</style>

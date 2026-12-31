<template>
  <view class="park-page" :class="{ 'park-page--nologin': !isLogin }" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="page-body">
      <template v-if="orderList.length">
        <view class="order_item" v-for="(item, index) in orderList" :key="index" @click="gotoPage" :data-url="item.dataHref">
          <view class="item_title">
            <template v-if="item.PlateNo != ''">
              <view class="plate" v-if="item.CarInputType !== 1">
                <text>{{ item.PlateNo | getPlateNoSplite(0) }}</text>
                <text class="plate-dot df-ic">·</text><text>{{ item.PlateNo | getPlateNoSplite(1) }}</text>
              </view>
              <view v-else>{{ item.PlateNo }}</view>
            </template>
            <template v-else>
              <view v-if="item.Barcode.length > 30" class="plate box_flex marr10">{{ item.Barcode }}</view>
              <view v-else class="plate">{{ item.Barcode }}</view>
            </template>
            <view class="state" v-if="item.ParkOrderStatus == 3">缴费成功</view>
            <view class="state" v-if="item.ParkOrderStatus == 4"
              >缴费失败
              <text v-if="item.ParkRefundStatus == 1 || item.ParkRefundStatus == 2 || item.ParkRefundStatus == 3 || item.ParkRefundStatus == 5" class="state-tag">{{ item.ParkRefundStatusText }}</text>
            </view>
          </view>
          <view class="item_content">
            <view class="item_content_l">
              <view class="content_l_block">
                <text class="tit">停车时长</text>
                <text class="con">{{ item.ParkingTimeToDay }}</text>
              </view>
              <view class="content_l_block">
                <text class="tit">支付时间</text>
                <text class="con">{{ item.PayTime || '--' }}</text>
              </view>
            </view>
            <view class="item_content_r">
              <view class="pri_info">
                <text class="pri">{{ item.NeedPayAmount }}</text>
                <text class="yu">元</text>
              </view>
              <view class="dedu" v-if="item.FreeAmount > 0">已优惠{{ item.FreeAmount }}元</view>
            </view>
          </view>
        </view>

        <view class="order_item-loadmore">{{ loadingText }}</view>
        <view class="login_group" v-if="!isLogin">
          <text class="label-text">登录即享优惠</text>
          <view class="loginBtn btnHigh f-bold-600 right_arrow df-ic" @click="gotoLogin">立即登录</view>
        </view>

        <view v-if="invoiceType != 0" class="order_invoicebar" :style="'bottom:' + bottom">
          <view class="record" :data-url="invoiceRecordUrl" @click="gotoPage">开票记录</view>
          <view class="record fc_default" :data-url="invoiceOpenUrl" @click="gotoPage">
            <text class="uiconfont uicon-fapiao"></text>
            开发票
          </view>
        </view>
      </template>

      <view v-else class="nodata">
        <image class="nodata-img" src="https://i1.mallcoo.cn/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
        <view class="nodata-text">暂无缴费记录</view>
      </view>
    </view>

    <mc-park-tab-bar :parkId="pid" highBtnId="57" @load="getTabBarDomInfo"></mc-park-tab-bar>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '缴费记录',
        pid: -1,
        pageIndex: 1,
        pageSize: 10,
        isOver: false,
        loading: false,
        loadingText: '加载中',
        orderList: [],
        invoiceType: 0,
        invoiceRecordUrl: '',
        invoiceOpenUrl: '',
        bottom: '49px',
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      const { pid } = this.$Route.query
      this.pid = pid || 0
      this.getInvocieSet()
      this.getList()
    },
    onReachBottom() {
      this.getList(false)
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '缴费记录',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    methods: {
      getRefundStatusText(status) {
        const group = [
          {
            status: 1,
            text: '(退款中)',
          },
          {
            status: 2,
            text: '(已退款)',
          },
          {
            status: 3,
            text: '(退款失败)',
          },
          {
            status: 5,
            text: '(已申请退款)',
          },
        ]
        const item = group.find((item) => item.status == status)
        return item ? item.text : ''
      },
      getTabBarDomInfo(e) {
        this.bottom = `${e.bottom ? e.bottom : 49}px`
      },
      async getList(first = true) {
        if (first) {
          this.loading = false
          this.isOver = false
          this.pageIndex = 1
          this.loadingText = '加载中'
          this.orderList = []
        }

        if (this.isOver || this.loading) return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/GetParkFeeOrderListNew',
          data: {
            MallID: this.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        if (res.m === 1) {
          const result = res.d
          if (result?.length) {
            result.forEach((item) => {
              item.FreeAmount = parseFloat(this.$common.priceToYuan(item.ParkingFee - item.NeedPayAmount))
              item.NeedPayAmount = this.$common.priceToYuan(item.NeedPayAmount)
              item.dataHref = `/v/park/order/details?orderid=${item.OrderID}&pid=${this.pid}`
              item.ParkRefundStatusText = this.getRefundStatusText(item.ParkRefundStatus)
              item.ParkingTimeToDay = item.ParkingSeconds ? this.$common.formatSecondsToDay(item.ParkingSeconds) : this.$common.formatMinutesToDay(item.ParkingMinutes)
            })
            this.orderList = this.pageIndex === 1 ? result : this.orderList.concat(result)
            if (result.length < this.pageSize) {
              this.isOver = true
              this.loadingText = '以上为全部'
            } else {
              this.isOver = false
              this.loadingText = '加载中'
              this.pageIndex++
            }
          } else {
            if (this.pageIndex === 1) {
              this.loadingText = ''
            } else {
              this.loadingText = '以上为全部'
            }
            this.isOver = true
          }
          this.loading = false
        } else {
          this.loading = false
          this.$common.showToast('加载失败')
        }
      },
      async getInvocieSet() {
        const res = await this.$axios({
          url: 'api/park/Invoice/InvoiceSet',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.InvoiceType) {
            this.invoiceType = res.d.InvoiceType
            if (this.invoiceType === 1) {
              // 跳转发票中心
              this.invoiceRecordUrl = '/v/invoicecenter/list'
              this.invoiceOpenUrl = `/v/park/invoice/applyInvoice?pid=${this.pid}`
            } else {
              // 跳转客服台开票
              this.invoiceRecordUrl = `/v/park/invoice/csdApply?type=2&pid=${this.pid}`
              this.invoiceOpenUrl = `/v/park/invoice/csdApply?type=1&pid=${this.pid}`
            }
          } else {
            this.invoiceType = 0
          }
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import '../assets/css/reset';

  .nodata {
    padding-top: 100rpx;
    .nodata-img {
      width: 192rpx;
      height: 192rpx;
    }
    .nodata-text {
      font-size: 28rpx;
      color: $level2-font-color;
      margin-top: 32rpx;
    }
  }

  .park-page {
    font-size: 14px;
    padding-bottom: calc(230rpx + var(--safe-bottom));
    &.park-page--nologin {
      padding-bottom: calc(340rpx + var(--safe-bottom));
    }
  }

  .order_item {
    position: relative;
    padding-left: 80rpx;
    margin-bottom: 16rpx;
    min-height: 242rpx;
    background: #fff;
    &::before {
      content: '';
      position: absolute;
      top: 40rpx;
      left: 40rpx;
      width: 16rpx;
      height: 16rpx;
      border: 2rpx solid $theme-color;
      border-radius: 50%;
    }
    .item_title {
      display: flex;
      align-items: center;
      justify-content: space-between;
      min-height: 96rpx;
      border-bottom: 2rpx solid #f1f1f1;
      .plate {
        display: flex;
        align-items: center;
        padding: 0 16rpx;
        min-height: 48rpx;
        min-width: 0;
        font-size: 28rpx;
        color: $level1-font-color;
        word-break: break-all;
        background-color: #f8f8f8;
        border-radius: 20rpx 0 20rpx 0;
      }
      .state {
        font-size: 28rpx;
        color: $level2-font-color;
        margin-right: 32rpx;
        min-height: 48rpx;
        line-height: 48rpx;
      }
      .state-tag {
        color: #f76a49;
      }
      .plate-dot {
        width: 14rpx;
        text-align: center;
        color: #000;
      }
    }
    .item_content {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 144rpx;
      padding-right: 32rpx;
      .item_content_l {
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        .content_l_block {
          .tit {
            margin-right: 16rpx;
            font-size: 28rpx;
            color: $level2-font-color;
          }
          .con {
            font-size: 28rpx;
            color: $level1-font-color;
          }
          & + .content_l_block {
            margin-top: 14rpx;
          }
        }
      }
      .item_content_r {
        .pri {
          font-size: 48rpx;
          color: #000;
          letter-spacing: 2rpx;
          line-height: 36rpx;
        }
        .yu {
          font-size: 24rpx;
          color: $level2-font-color;
          margin-left: 4rpx;
        }
        .dedu {
          font-size: 24rpx;
          color: $theme-color;
          margin-top: 14rpx;
        }
      }
    }
  }

  .order_item-loadmore {
    font-size: 12px;
    color: $level2-font-color;
    text-align: center;
    margin-top: 16rpx;
  }

  .order_invoicebar {
    position: fixed;
    left: 0;
    bottom: 49px;
    width: 100%;
    z-index: 2;
    display: flex;
    align-items: center;
    background: #fff;
    font-size: 14px;
    color: $level2-font-color;
    box-shadow: 0 -8rpx 8rpx -8rpx #e9e9e9;
  }
  .record {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    height: 80rpx;
    &:not(:last-child) {
      border-right: 1rpx solid #eee;
    }
    .uiconfont {
      font-size: 32rpx;
      color: $theme-color;
      margin-right: 20rpx;
    }
  }

  .login_group {
    position: fixed;
    left: 32rpx;
    right: 32rpx;
    bottom: 200rpx;
    height: 112rpx;
    padding: 0 32rpx;
    box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
    border-radius: 16rpx;
    background: #fff;
    display: flex;
    align-items: center;
    justify-content: space-between;
    z-index: 2;
    font-size: 28rpx;
    .label-text {
      color: $theme-color;
    }
    .loginBtn {
      width: 194rpx;
      height: 64rpx;
      border-radius: 32rpx;
      text-align: center;
      padding: 0 32rpx;
      &::after {
        border-top: solid 2rpx #fff;
        border-right: solid 2rpx #fff;
      }
    }
  }
</style>

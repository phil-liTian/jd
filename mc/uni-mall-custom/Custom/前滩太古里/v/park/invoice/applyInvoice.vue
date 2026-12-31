<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="park-body">
      <view v-for="(item, index) in orderList" :key="index" :class="'order_item ' + (item.isChecked ? 'active' : '')" @click="checkOne(item)" :data-id="item.orderID">
        <view class="checkbar bar"></view>
        <view class="item_title">
          <view class="plate" v-if="item.plateNo != ''"
            ><text>{{ item.plateNo | getPlateNoSplite(0) }}</text> <text class="black_point df-ic">·</text><text>{{ item.plateNo | getPlateNoSplite(1) }}</text></view
          >
          <view v-else class="plate">{{ item.barcode }}</view>
          <text class="state" v-if="item.ParkOrderStatus == 3"></text>
        </view>
        <view class="item_content">
          <view class="item_content_l">
            <view class="content_l_block">
              <text class="tit font12">停车时长</text>
              <text class="con font12">{{ item.parkHours }}</text>
            </view>
            <view class="content_l_block">
              <text class="tit font12">支付时间</text>
              <text class="con font12">{{ item.payTime }}</text>
            </view>
          </view>
          <view class="item_content_r">
            <view class="price_info">
              <text class="price">{{ item.needPayAmount }}</text>
              <text class="yuan font12">元</text>
            </view>
            <text class="dedu" v-if="item.FreeAmount * 1 > 0"></text>
          </view>
        </view>
      </view>

      <view v-if="loadingText" class="more">{{ loadingText }}</view>

      <view v-else class="nodata">
        <image class="nodata-img" src="https://i1.mallcoo.cn/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
        <view class="nodata-text">暂无记录</view>
      </view>

      <view class="sure_box">
        <view v-if="isParkInvoice" class="tip_txt font12 df-ic">不同停车场订单需分别开票</view>
        <view :class="'sure_box_c ' + (isParkInvoice ? 'fd-rr' : '')">
          <view v-if="!isParkInvoice" :class="'all_select_box ' + (isCheckAll ? 'active' : '')" @click="checkAll"><view class="checkbar"></view>全选</view>
          <view class="btn_group">
            <view class="total"
              >合计：<text class="price f-bold-600">{{ totalAmount }}</text
              >元</view
            >
            <view :class="'sure_btn font16 ' + (btnEnable ? 'btnHG' : '')" @click="confirmApply">确认开票</view>
          </view>
        </view>
      </view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '申请开票',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        orderList: [],
        pageIndex: 1,
        pageSize: 10,
        isOver: false,
        loading: false,
        loadingText: '加载中',
        btnEnable: false,
        btnClick: false,
        isCheckAll: false,
        totalAmount: 0,
        isParkInvoice: false, //是否分车场开票
        isPark: 0,
        pid: '',
        parkType: 0,
      }
    },
    onLoad() {
      const { pid, parkType } = this.$Route.query
      this.pid = pid || 0
      this.parkType = parkType || 0
    },
    onShow() {
      this.getInvocieSet()
    },
    onReachBottom() {
      this.getList(false)
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '申请开票',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'lightUid']),
    },
    methods: {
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
          url: 'api/taikooli/ParkOrder/ParkOrderList',
          data: {
            mallID: this.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            uuid: this.lightUid,
            parkType: this.parkType,
            invoiceStatus: 0,
          },
        })
        if (res.m === 1) {
          const result = res.d
          if (result?.length) {
            result.forEach((item) => {
              item.isChecked = false
              item.payTime = item.payTime ? this.$common.dateFormat(item.payTime, 'yyyy-MM-dd HH:mm') : ''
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
      checkOne(item) {
        item.isChecked = !item.isChecked

        if (item.isChecked) {
          this.totalAmount += item.needPayAmount - 0
        } else {
          this.totalAmount -= item.needPayAmount - 0
        }

        this.isCheckAll = this.orderList.length && this.orderList.every((item) => item.isChecked)
        this.btnEnable = this.totalAmount > 0
        this.totalAmount = this.$common.signFigures(this.totalAmount)
      },
      checkAll() {
        if (this.isParkInvoice) return

        this.isCheckAll = !this.isCheckAll

        let total = 0
        this.orderList.forEach((item) => {
          item.isChecked = this.isCheckAll
          if (item.isChecked) {
            total += item.needPayAmount - 0
          }
        })

        this.btnEnable = total > 0
        this.totalAmount = this.$common.signFigures(total)
      },
      //确认开票-电子发票
      async confirmApply() {
        const orderIds = this.orderList.filter((item) => item.isChecked).map((item) => item.orderID)
        if (!orderIds.length || this.btnClick || this.loading) return

        this.btnClick = true
        const res = await this.$axios({
          url: 'api/taikooli/Invoice/InvoiceApply',
          data: {
            mallID: this.mid,
            orderIDs: orderIds,
            returnUrl: util.createWholeUrl(`/Order/List?pid=${this.pid}&parkType=${this.parkType}`),
            uuid: this.lightUid,
            parkType: this.parkType,
          },
        })
        this.btnClick = false
        if (res.m) {
          if (res.m === 1) {
            if (res?.d?.returnUrl) {
              this.$common.goRoutePage({ url: res.d.returnUrl })
            } else if (res?.d?.invoiceOrderNo) {
              this.$common.goRoutePage({
                url: `/v/invoicecenter/apply?orderno=${res.d.invoiceOrderNo}&parkType=${this.parkType}`,
              })
            }
          } else {
            this.$showModal({
              title: '开票申请失败',
              content: res.e || '',
              showCancel: false,
            })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },

      async getInvocieSet() {
        const res = await this.$axios({
          url: 'api/park/Invoice/InvoiceSet',
          data: {
            MallID: this.mid,
            parkType: this.parkType,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.isPark = res.d.IsParkInvoice || 0
          this.isParkInvoice = this.isPark == 1
        }

        this.getList()
      },
    },
  }
</script>

<style>
  page {
    background: #f7f7f7;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-body {
    padding-bottom: calc(var(--safe-bottom) + 112rpx);
  }

  .order_item {
    position: relative;
    padding-left: 80rpx;
    border-bottom: 2rpx solid #f09223;
    background: #fff;
    .item_title {
      display: flex;
      justify-content: space-between;
      align-items: flex-end;
      height: 72rpx;
      .plate {
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 0 16rpx;
        height: 48rpx;
        background-color: #f8f8f8;
        border-radius: 20rpx 0 20rpx 0;
        font-size: 28rpx;
        color: #292825;
      }
      .black_point {
        width: 14rpx;
        text-align: center;
        color: #000;
      }
    }
    .item_content {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 108rpx;
      padding-right: 32rpx;
      .item_content_l {
        display: flex;
        flex-direction: column;
        // justify-content: space-between;
        .content_l_block {
          .tit {
            margin-right: 16rpx;
            color: $level2-font-color;
          }
          .con {
            color: $level1-font-color;
          }
          & + .content_l_block {
            margin-top: 6rpx;
          }
        }
      }
      .item_content_r {
        .price {
          font-size: 44rpx;
          color: $theme-color;
          letter-spacing: 2rpx;
          line-height: 44rpx;
        }
        .yuan {
          color: $level2-font-color;
          margin-left: 4rpx;
        }
      }
    }
  }

  .checkbar {
    width: 36rpx;
    height: 36rpx;
    border-radius: 50%;
    background-color: #fff;
  }

  .active .checkbar {
    background-size: 28rpx 28rpx;
  }

  .bar {
    position: absolute;
    top: 31rpx;
    left: 22rpx;
  }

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

  .disabled {
    opacity: 0.3 !important;
  }

  .more {
    font-size: 12px;
    color: $level2-font-color;
    text-align: center;
    margin-top: 32rpx;
  }

  .sure_box {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    padding-bottom: var(--safe-bottom);
    background-color: #fff;
    border-radius: 64rpx 64rpx 0 0;
    border: 1px solid rgba(45, 57, 69, 0.04);
    border-bottom: none;
    .tip_txt {
      height: 64rpx;
      background-color: #fff7d6;
      text-align: center;
      color: #c8924b;
    }
    .sure_box_c {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 128rpx;
      padding: 0 32rpx 0 22rpx;
      &.fd-rr {
        flex-direction: row-reverse;
      }
    }
    .all_select_box {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 110rpx;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 24rpx;
    }
    .btn_group {
      display: flex;
      align-items: center;
      justify-content: space-between;
      .total {
        font-size: 24rpx;
        color: $level2-font-color;
        text-align: right;
        line-height: 24rpx;
        margin-top: -12rpx;
      }
      .price {
        margin: 0 6rpx 0 0;
        font-size: 44rpx;
        color: $theme-color;
        text-align: right;
        line-height: 40rpx;
      }
      .sure_btn {
        display: flex;
        align-items: center;
        justify-content: center;
        margin-left: 16rpx;
        width: 224rpx;
        height: 80rpx;
        border-radius: 44rpx;
        background-color: #ddd;
        color: #fff;
      }
    }
  }
</style>

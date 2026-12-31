<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body">
      <view v-for="(item, index) in orderList" :key="index" :class="'order_item ' + (item.disabled ? 'disabled' : '') + ' ' + (item.isChecked ? 'active' : '')" @click="checkOne" :data-id="item.OrderID">
        <view class="checkbar bar"></view>
        <view class="item_title">
          <view class="plate" v-if="item.PlateNo != ''"
            ><text>{{ item.PlateNo | getPlateNoSplite(0) }}</text> <text class="black_point df-ic">·</text><text>{{ item.PlateNo | getPlateNoSplite(1) }}</text></view
          >
          <view v-else class="plate">{{ item.Barcode }}</view>
          <text class="state" v-if="item.ParkOrderStatus == 3"></text>
        </view>
        <view class="item_content">
          <view class="item_content_l">
            <view class="content_l_block">
              <text class="tit font12">停车时长</text>
              <text class="con font12">{{ item.ParkingMinutes }}分钟</text>
            </view>
            <view class="content_l_block">
              <text class="tit font12">支付时间</text>
              <text class="con font12">{{ item.PayTime }}</text>
            </view>
          </view>
          <view class="item_content_r">
            <view class="price_info">
              <text class="price">{{ item.NeedPayAmount }}</text>
              <text class="yuan font12">元</text>
            </view>
            <text class="dedu" v-if="item.FreeAmount > 0"></text>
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
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '申请开票',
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
        curParkID: 0,
        hasCheckedCount: 0,
        isPark: 0,
        pid: '',
      }
    },
    onLoad() {
      const { pid } = this.$Route.query
      this.pid = pid || 0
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
      ...mapGetters(['mid', 'uid', 'domain']),
    },
    methods: {
      // 校验是否能开票
      validateInvoice(item) {
        // 能开票的情况：支付渠道为线上和无感 且 支付金额大于0 且 订单状态为成功 且 未开过票
        return [0, 2].includes(item.PayChannel) && item.NeedPayAmount > 0 && item.OrderStatus && !item.InvoiceStatus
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
          url: 'api/park/ParkFee/GetListICenter',
          data: {
            MallID: this.mid,
            IsCheckInvoice: true,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1) {
          const result = res.d
          if (result?.length) {
            result.forEach((item) => {
              item.FreeAmount = this.$common.priceToYuan(item.ParkingFee - item.NeedPayAmount)
              item.NeedPayAmount = this.$common.priceToYuan(item.NeedPayAmount)
              item.PayTime = item.PayTime ? this.$common.dateFormat(item.PayTime, 'yyyy-MM-dd HH:mm') : ''
              item.isChecked = false
              if (this.isParkInvoice) {
                item.disabled = (this.curParkID !== 0 && item.ParkID !== this.curParkID) || !this.validateInvoice(item)
              } else {
                item.disabled = !this.validateInvoice(item)
              }
            })
            this.orderList = this.pageIndex === 1 ? result : this.orderList.concat(result)
            this.isCheckAll = this.orderList.every((item) => item.isChecked)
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
      checkOne(e) {
        const { id } = e.currentTarget.dataset
        const targetItem = this.orderList.find((item) => item.OrderID == id)
        let total = this.totalAmount

        // 如果不支持选中
        if (targetItem.disabled) return

        // 如果是分车场开票
        if (this.isParkInvoice) {
          if (this.curParkID === 0) {
            this.curParkID = targetItem.ParkID
            this.orderList.forEach((item) => {
              item.disabled = item.ParkID !== this.curParkID || !this.validateInvoice(item)
            })
          }
        }

        // 如果不支持选中
        if (!this.validateInvoice(targetItem)) return

        targetItem.isChecked = !targetItem.isChecked

        if (targetItem.isChecked) {
          total += targetItem.NeedPayAmount - 0
        } else {
          total -= targetItem.NeedPayAmount - 0
        }

        // 是否都没有选中
        const filterList = this.orderList.filter((item) => !item.disabled)
        const noChecked = filterList && filterList.every((item) => !item.isChecked)

        // 没有选中项，重置disabled项
        if (noChecked && this.isParkInvoice) {
          this.curParkID = 0
          this.orderList.forEach((item) => {
            item.disabled = !this.validateInvoice(item)
          })
        }

        // 是否都选中了
        const filterList2 = this.orderList.filter((item) => !item.disabled)
        const isCheckAll = filterList2 && filterList2.every((item) => item.isChecked)

        // 更新数据
        this.isCheckAll = isCheckAll
        this.btnEnable = total > 0
        this.totalAmount = this.$common.signFigures(total)
      },
      checkAll() {
        if (this.isParkInvoice) return
        let total = 0

        for (let i = 0; i < this.orderList.length; i++) {
          if (this.orderList[i].disabled) {
            continue
          }

          this.orderList[i].isChecked = !this.isCheckAll
          if (this.orderList[i].isChecked) total += this.orderList[i].NeedPayAmount - 0
        }

        this.isCheckAll = !this.isCheckAll
        this.btnEnable = total > 0
        this.totalAmount = this.$common.signFigures(total)
      },
      //确认开票-电子发票
      async confirmApply() {
        const orderIds = this.orderList.filter((item) => item.isChecked).map((item) => item.OrderID)
        if (!orderIds.length || this.btnClick || this.loading) return
        this.btnClick = true
        const res = await this.$axios({
          url: 'api/park/Invoice/ApplyIC',
          data: {
            UID: this.uid || 0,
            MallID: this.mid,
            OrderIDs: orderIds,
            ReturnUrl: `${this.domain}v/park/order/list?mid=${this.mid}&pid=${this.pid}`,
            IsPark: this.isPark,
            PkIds: [this.curParkID],
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        this.btnClick = false
        if (res.m) {
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              if (!this.$common.isNullOrEmpty(result.ReturnUrl)) {
                this.$common.goRoutePage({ url: result.ReturnUrl })
              } else if (!this.$common.isNullOrEmpty(result.InvoiceOrderNo)) {
                this.$common.goRoutePage({
                  url: `/v/invoicecenter/apply?orderno=${result.InvoiceOrderNo}`,
                })
              }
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
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.isPark = res.d.IsParkInvoice || 0
          this.isParkInvoice = this.isPark === 1
        }

        this.getList()
      },
    },
  }
</script>

<style>
  page {
    background: #f2f2f2;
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
    height: 180rpx;
    padding-left: 80rpx;
    border-bottom: 2rpx solid #f1f1f1;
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
        color: #000;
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
      height: 104rpx;
      padding-right: 32rpx;
      .item_content_l {
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        .content_l_block {
          .tit {
            margin-right: 16rpx;
            color: $level2-font-color;
          }
          .con {
            color: $level1-font-color;
          }
          & + .content_l_block {
            margin-top: 14rpx;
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
    margin-top: 16rpx;
  }

  .sure_box {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    padding-bottom: var(--safe-bottom);
    background-color: #fff;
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
      height: 112rpx;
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
      }
      .price {
        margin: 0 6rpx 0 6rpx;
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

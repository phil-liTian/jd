<template>
  <view class="csd-apply" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="csd-apply__body">
      <view class="csd-apply__tab-list">
        <view class="csd-apply__tab-item" :class="{ 'csd-apply__tab-item--active': activeName === index + 1 }" v-for="(item, index) in tabList" :key="index" @click="handleClickTab(index)">{{ item.label }}</view>
      </view>

      <scroll-view class="sd-scroll-view sd-scroll-view--1" ref="tabContent" v-show="activeName === 1" scroll-y="true" :style="'height:' + windowScrollHeight + 'px;'" @scrolltolower="loadMore">
        <view class="csd-apply__ticket-list">
          <view class="csd-apply__ticket-item" :class="{ 'csd-apply__ticket-item--selected cur': selectDataIDs.includes(item.OrderID) }" v-for="(item, index) in state1.list" :key="index">
            <view class="csd-apply__checkbar checkbar" @click="toggleCheckOne(item)"></view>
            <view class="csd-apply__ticket-content">
              <view class="csd-apply__ticket-header">
                <view class="csd-apply__ticket-name">{{ item.ParkName }}</view>
                <view class="csd-apply__ticket-status csd-apply__ticket-status--success">交易成功</view>
              </view>
              <view class="csd-apply__ticket-body">
                <view class="csd-apply__ticket-body-left">
                  <view class="csd-apply__ticket-body-cell"
                    ><text class="csd-apply__ticket-label">停车时长</text><text class="csd-apply__ticket-value">{{ convertMinutesToDHM(item.ParkingMinutes) }}</text></view
                  >
                  <view class="csd-apply__ticket-body-cell"
                    ><text class="csd-apply__ticket-label">支付时间</text><text class="csd-apply__ticket-value">{{ item.PayTime }}</text></view
                  >
                </view>
                <view class="csd-apply__ticket-body-right">
                  <view class="csd-apply__fee-amount">
                    <text class="csd-apply__fee-unit">¥</text>
                    <text class="csd-apply__fee-value">{{ convertPriceToYuan(item.NeedPayAmount) }}</text>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
        <view class="csd-apply__loading-end-line" v-if="state1.isOver">
          <view class="csd-apply__loading-end-line-inner"></view>
        </view>
        <view class="csd-apply__loading-load-text" v-else-if="state1.isLoading">加载中...</view>
      </scroll-view>

      <scroll-view class="sd-scroll-view" ref="tabContent" v-show="activeName === 2" scroll-y="true" :style="'height:' + windowScrollHeight + 'px;'" @scrolltolower="loadMore">
        <view class="csd-apply__ticket-list">
          <view class="csd-apply__ticket-item" v-for="(item, index) in state2.list" :key="index" @click="gotoPage" :data-url="'/v/park/invoice/csdDetails?orderNo=' + item.InvoiceOrderNo">
            <view class="csd-apply__ticket-content">
              <view class="csd-apply__ticket-header">
                <view class="csd-apply__ticket-name">{{ item.ParkName }}</view>
                <view class="csd-apply__ticket-status csd-apply__ticket-status--success">已开票</view>
              </view>
              <view class="csd-apply__ticket-body">
                <view class="csd-apply__ticket-body-left">
                  <view class="csd-apply__ticket-body-cell"
                    ><text class="csd-apply__ticket-label">停车时长</text><text class="csd-apply__ticket-value">{{ convertMinutesToDHM(item.ParkingMinutes) }}</text></view
                  >
                  <view class="csd-apply__ticket-body-cell"
                    ><text class="csd-apply__ticket-label">支付时间</text><text class="csd-apply__ticket-value">{{ item.PayTime }}</text></view
                  >
                </view>
                <view class="csd-apply__ticket-body-right">
                  <view class="csd-apply__fee-amount">
                    <text class="csd-apply__fee-unit">¥</text>
                    <text class="csd-apply__fee-value">{{ convertPriceToYuan(item.NeedPayAmount) }}</text>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
        <view class="csd-apply__loading-end-line" v-if="state2.isOver">
          <view class="csd-apply__loading-end-line-inner"></view>
        </view>
        <view class="csd-apply__loading-load-text" v-else-if="state2.isLoading">加载中...</view>
      </scroll-view>
    </view>

    <view class="csd-apply__footer" v-if="activeName === 1">
      <view :class="{ 'csd-apply__footer-checkbar--selected cur': selectAll }">
        <view class="csd-apply__footer-checkbar checkbar" @click="toggleCheckAll"></view>
      </view>
      <view class="csd-apply__footer-content">
        <view class="csd-apply__footer-select-all">全选</view>
        <view v-if="selectData.length" class="csd-apply__footer-desc"
          >已选择<text class="csd-apply__footer-count">{{ selectData.length }}张</text>发票 共<view class="csd-apply__footer-amount"
            ><text class="csd-apply__footer-unit">¥</text><text class="csd-apply__footer-value">{{ totalAmount }}</text></view
          ></view
        >
      </view>
      <view class="csd-apply__footer-button" :class="{ 'csd-apply__footer-button--disabled': !selectData.length }" @click="handleApplyInvoice">申请开票</view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        pid: 0,
        headTitle: '申请开票',
        activeName: 1,
        tabList: [{ label: '可开票' }, { label: '已开票' }],
        state1: {
          pageIndex: 1,
          pageSize: 10,
          isLoading: false,
          isOver: false,
          list: [],
          isCheckInvoice: false,
        },
        state2: {
          pageIndex: 1,
          pageSize: 10,
          isLoading: false,
          isOver: false,
          list: [],
          isCheckInvoice: true,
        },
        selectData: [],
      }
    },
    onLoad() {
      const { pid, type } = this.$Route.query
      this.pid = pid
      this.activeName = +type || 1
    },
    onShow() {
      this.selectData = []
      this.state1.list = []
      this.state2.list = []
      this.getList({ first: true, state: `state${this.activeName}` })
    },
    computed: {
      ...mapGetters(['mid', 'token']),
      selectDataIDs() {
        return this.selectData.map((item) => item.OrderID)
      },
      totalAmount() {
        if (!this.selectData.length) return 0
        const amount = this.selectData.reduce((total, cur) => {
          return total + cur.NeedPayAmount
        }, 0)
        return this.$common.priceToYuan(amount)
      },
      selectAll() {
        return this.state1.list.length === this.selectData.length && this.selectData.length > 0
      },
    },
    methods: {
      loadMore() {
        this.getList({ first: false, state: `state${this.activeName}` })
      },
      async handleApplyInvoice() {
        if (!this.selectDataIDs.length) return
        uni.showLoading({
          title: '申请中...',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/park/Invoice/Apply',
          data: {
            MallID: this.mid,
            OrderIDs: this.selectDataIDs,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res?.m === 1) {
          if (!res.d) return
          this.$common.goRoutePage({
            url: `/v/park/invoice/csdDetails?id=${res.d.ID}`,
          })
        } else {
          this.gotoParkErrorPage({
            pid: this.pid,
            msg: res?.e || '线上车场暂不支持申领发票，请联系线下客服台',
          })
        }
        uni.hideLoading()
      },
      async getList({ first, state }) {
        if (first) {
          this[state].isLoading = false
          this[state].isOver = false
          this[state].pageIndex = 1
          this[state].list = []
        }

        if (this[state].isLoading || this[state].isOver) return

        this[state].isLoading = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/InvoiceList',
          data: {
            MallID: this.mid,
            IsCheckInvoice: this[state].isCheckInvoice,
            pageIndex: this[state].pageIndex,
            pageSize: this[state].pageSize,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1) {
          const result = res.d || []
          if (result?.length) {
            this[state].list = this[state].pageIndex === 1 ? result : this[state].list.concat(result)
            if (result.length < this[state].pageSize) {
              this[state].isOver = true
            } else {
              this[state].isOver = false
              this[state].pageIndex++
            }
          } else {
            this[state].isOver = true
          }
          this[state].isLoading = false
        } else {
          this[state].isLoading = false
          this.$common.showToast('加载失败')
        }
      },
      convertMinutesToDHM(minutes) {
        const days = Math.floor(minutes / 1440)
        const hours = Math.floor((minutes % 1440) / 60)
        const remainingMinutes = minutes % 60

        let dhmString = ''
        if (days > 0) {
          dhmString += `${days}天`
        }
        if (hours > 0 || days > 0) {
          dhmString += `${hours}小时`
        }
        if (remainingMinutes > 0 || hours > 0 || days > 0) {
          dhmString += `${remainingMinutes}分钟`
        }

        return dhmString || '0分钟'
      },
      convertPriceToYuan(value) {
        if (value === undefined) return ''
        return this.$common.priceToYuan(value)
      },
      handleClickTab(index) {
        if (this.activeName === index + 1) return
        this.activeName = index + 1
        if (!this[`state${this.activeName}`].list.length) {
          this.getList({ first: true, state: `state${this.activeName}` })
        }
      },
      toggleCheckOne(curItem) {
        const index = this.selectData.findIndex((item) => item.OrderID === curItem.OrderID)
        if (index !== -1) {
          this.selectData.splice(index, 1)
        } else {
          this.selectData.push(curItem)
        }
      },
      toggleCheckAll() {
        if (this.selectAll) {
          this.selectData = []
        } else {
          this.selectData = JSON.parse(JSON.stringify(this.state1.list))
        }
      },
    },
  }
</script>

<style>
  page {
    background: #f4f4f4;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .csd-apply__body {
    .sd-scroll-view {
      padding-top: 84rpx;
      &.sd-scroll-view--1 {
        padding-bottom: calc(var(--safe-bottom) + 112rpx);
      }
    }
  }

  .csd-apply__tab-list {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    background: #f8f8f8;
    border-bottom: 1px solid #ececec;
    z-index: 2;
    .csd-apply__tab-item {
      position: relative;
      display: inline-block;
      font-size: 28rpx;
      color: #999;
      padding: 44rpx 4rpx 12rpx;
      margin: 0 20rpx;
      line-height: 1;
      &.csd-apply__tab-item--active {
        font-weight: 500;
        color: #444;
        &::after {
          content: '';
          position: absolute;
          left: 0;
          bottom: 0;
          width: 100%;
          height: 4rpx;
          background: #444;
        }
      }
    }
  }

  .csd-apply__body {
    .csd-apply__ticket-list {
      padding: 24rpx 24rpx 0;
    }
    .csd-apply__ticket-item {
      display: flex;
      align-items: center;
      margin-bottom: 32rpx;
    }
    .csd-apply__checkbar {
      width: 48rpx;
      height: 48rpx;
      line-height: 48rpx;
      margin-right: 26rpx;
      border-radius: 50%;
    }
    .csd-apply__ticket-content {
      flex: 1;
      min-width: 0;
      background-color: #fff;
      border-radius: 16rpx;
    }
    .csd-apply__ticket-header {
      display: flex;
      justify-content: space-between;
      padding: 24rpx 0;
      margin: 0 24rpx;
      border-bottom: 2rpx solid #ececec;
      .csd-apply__ticket-name {
        flex: 1;
        min-width: 0;
        font-size: 28rpx;
        color: #444;
        font-weight: 500;
        margin-right: 20rpx;
        text-overflow: ellipsis;
        overflow: hidden;
        white-space: nowrap;
      }
      .csd-apply__ticket-status {
        font-size: 22rpx;
        text-align: center;
        font-weight: 500;
        padding: 5rpx 10rpx;
        &.csd-apply__ticket-status--success {
          color: #999;
          background: #f8f8f8;
          border-radius: 8rpx;
        }
      }
    }
    .csd-apply__ticket-body {
      display: flex;
      justify-content: space-between;
      padding: 32rpx 24rpx;
      .csd-apply__ticket-body-left {
        .csd-apply__ticket-body-cell {
          display: flex;
          font-size: 26rpx;
          & + .csd-apply__ticket-body-cell {
            margin-top: 16rpx;
          }
          .csd-apply__ticket-label {
            color: #999;
            margin-right: 24rpx;
          }
          .csd-apply__ticket-value {
            flex: 1;
            min-width: 0;
            color: #444;
          }
        }
      }
      .csd-apply__ticket-body-right {
        .csd-apply__fee-amount {
          color: #444;
          .csd-apply__fee-unit {
            font-size: 26rpx;
            font-weight: 600;
          }
          .csd-apply__fee-value {
            font-size: 34rpx;
            font-weight: 700;
          }
        }
      }
    }
  }

  .csd-apply__footer {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    z-index: 2;
    display: flex;
    align-items: center;
    padding: 16rpx 24rpx calc(16rpx + var(--safe-bottom));
    background-color: #fff;
    .csd-apply__footer-checkbar {
      width: 48rpx;
      height: 48rpx;
      line-height: 48rpx;
      margin-right: 26rpx;
      border-radius: 50%;
    }
    .csd-apply__footer-content {
      flex: 1;
      min-width: 0;
      .csd-apply__footer-select-all {
        font-size: 26rpx;
        font-weight: 500;
        color: #444;
      }
      .csd-apply__footer-desc {
        font-size: 24rpx;
        color: #999;
      }
      .csd-apply__footer-count {
        margin-left: 8rpx;
        font-weight: 500;
        color: #444;
      }
      .csd-apply__footer-amount {
        display: inline-block;
        color: #444;
        .csd-apply__footer-unit {
          font-size: 26rpx;
          font-weight: 600;
        }
        .csd-apply__footer-value {
          font-size: 34rpx;
          font-weight: 700;
        }
      }
    }
    .csd-apply__footer-button {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 240rpx;
      height: 80rpx;
      font-size: 32rpx;
      color: #fff;
      background: $btn-bg;
      border-radius: 40rpx;
      &.csd-apply__footer-button--disabled {
        background: #ddd;
        color: #fff;
      }
    }
  }

  .csd-apply__loading-end-line {
    width: fit-content;
    margin: 0 auto;
    padding-top: 26rpx;
    padding-bottom: 46rpx;
    .csd-apply__loading-end-line-inner {
      position: relative;
      width: 8rpx;
      height: 8rpx;
      border-radius: 50%;
      background: #ececec;
      &::before,
      &::after {
        content: '';
        position: absolute;
        top: 50%;
        transform: translateY(-50%);
        width: 48rpx;
        height: 2rpx;
        background: #ececec;
      }
      &::before {
        left: calc(100% + 16rpx);
      }
      &::after {
        right: calc(100% + 16rpx);
      }
    }
  }

  .csd-apply__loading-load-text {
    padding-top: 26rpx;
    padding-bottom: 46rpx;
    text-align: center;
    font-size: 24rpx;
    color: #999;
  }
</style>

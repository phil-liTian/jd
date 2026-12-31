<template>
  <view class="ei-page-body" :style="wrapStyle">
    <mc-head title="电子发票记录"></mc-head>
    <view class="ei-record-container" v-if="list.length">
      <view class="ei-record-ul">
        <view v-for="(item, index) in list" :key="index" class="ei-record-li" :data-url="item.url" @tap="gotoPage">
          <view class="ei-record-title">
            <view class="ei-p">{{ item.BusinessType_S }}</view>
            <text :class="'status ' + item.filterClass">{{ item.filterStatusText }}</text>
          </view>
          <view class="ei-record-details">
            <view class="ei-record-infor">
              <view class="ei-record-item">
                <text class="ei-label">付款方</text>
                {{ item.BuyerTaxName ? item.BuyerTaxName : '' }}
              </view>
              <view class="ei-record-item">
                <text class="ei-label">申请日期</text>
                {{ item.CreateTime }}
              </view>
            </view>
            <view class="price">
              <text class="num">{{ item.InvoiceAmount_S }}</text>
              元
            </view>
          </view>
        </view>
      </view>
    </view>
    <view class="loadnew" v-if="loadingText">{{ loadingText }}</view>
    <view class="ei-datanone" v-if="showNoData">
      <view class="inner">
        <image class="datanone-img" src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
        <view class="state">没有电子发票记录哦...</view>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapGetters } from 'vuex'
  import tools from './assets/tools'

  export default {
    data() {
      return {
        pageIndex: 1,
        pageSize: 10,
        isOver: false, //加载结束
        loading: false, //加载状态
        loadingText: '',
        list: [],
        showNoData: false,
      }
    },
    onLoad() {},
    onShow() {
      this.getList()
    },
    onReachBottom() {
      this.getList(false)
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'lightUid']),
    },
    methods: {
      filterUrl(data) {
        let url = ''
        if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
          url = `/v/invoicecenter/detail?orderno=${data.InvoiceOrderNo}`
        } else if (data.InvoiceStatus == 1) {
          url = `/v/invoicecenter/apply?orderno=${data.InvoiceOrderNo}`
        } else {
          url = ''
        }
        return url
      },

      async getList(first = true) {
        if (first) {
          this.pageIndex = 1
          this.pageSize = 10
          this.isOver = false
          this.loading = false
          this.list = []
          this.loadingText = ''
          this.showNoData = false
        }
        if (this.loading || this.isOver) return
        this.loading = true
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/QueryInvoiceOrderList`,
          data: {
            MallID: this.mid,
            PageIndex: this.pageIndex,
            PageSize: this.pageSize,
            UID: this.uid || '',
            RefId: this.lightUid,
          },
        })
        if (res.m === 1) {
          if (res?.d?.length) {
            res.d.forEach((item) => {
              item.url = this.filterUrl(item)
              item.CreateTime = this.$common.dateFormat(item.CreateTime, 'yyyy-MM-dd HH:mm:ss')
              item.filterClass = tools.filterClass(item.InvoiceStatus)
              item.filterStatusText = tools.filterStatusText(item.InvoiceStatus, item.InvoiceStatus_S)
            })
            this.list = this.list.concat(res.d)
            if (res.d.length < this.pageSize) {
              this.isOver = true
              this.loadingText = '以上为全部'
            } else {
              this.isOver = false
              this.loadingText = '加载中'
              this.pageIndex++
            }
          } else {
            if (first) {
              this.showNoData = true
              this.loadingText = ''
            } else {
              this.showNoData = false
              this.loadingText = '以上为全部'
            }
            this.isOver = true
          }
          this.loading = false
        } else {
          this.loading = false
          this.showNoData = true
        }
      },
    },
  }
</script>
<style lang="scss">
  @import './assets/common';

  .ei-page-body {
    position: relative;
    min-height: 100vh;
  }

  .ei-record-container {
    .ei-record-ul {
      .ei-record-li {
        padding-left: 80rpx;
        &:not(:first-child) {
          margin-top: 16rpx;
        }
        background-color: $block-bg-white;
      }
    }

    .ei-record-title {
      position: relative;
      display: flex;
      align-items: center;
      padding: 38rpx 32rpx 38rpx 0;
      font-size: $h4-font-size;
      &::before {
        content: '';
        position: absolute;
        left: -48rpx;
        top: 50%;
        transform: translateY(-50%);
        width: 16rpx;
        height: 16rpx;
        border-radius: 50%;
        border: 1rpx solid $theme-color;
      }
      .ei-p {
        flex: 1;
        min-width: 0;
        margin-right: 20rpx;
        @extend %ellipsis;
      }
    }

    .ei-record-details {
      display: flex;
      align-items: center;
      border-top: 1px solid $border-gray-color;
      padding: 32rpx 32rpx 32rpx 0;
      .ei-record-infor {
        flex: 1;
        min-width: 0;
        font-size: $h4-font-size;
        margin-right: 70rpx;
      }
      .ei-record-item {
        @extend %ellipsis;
        &:not(:first-child) {
          margin-top: 24rpx;
        }
      }
      .ei-label {
        display: inline-block;
        width: 116rpx;
        margin-right: 16rpx;
        color: $gray-300;
      }
      .price {
        align-self: flex-start;
        font-size: $h4-font-size;
        color: $gray-300;
        .num {
          font-size: 48rpx;
          color: $gray-500;
        }
      }
    }
  }

  .ei-datanone {
    position: absolute;
    top: 30%;
    left: 50%;
    transform: translateX(-50%);
    .inner {
      text-align: center;
      .datanone-img {
        display: inline-block;
        width: 172rpx;
        height: 128rpx;
      }
      .state {
        font-size: 27rpx;
        color: $gray-300;
        margin-top: 45rpx;
      }
    }
  }
</style>

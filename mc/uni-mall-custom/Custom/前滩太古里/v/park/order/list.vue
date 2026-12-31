<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="page-body">
      <template v-if="loadingText">
        <view class="order_item" v-for="(item, index) in orderList" :key="index" @click="gotoPage" :data-url="item.dataHref">
          <view class="item_title">
            <view class="plate">
              <text>{{ item.plateNo | getPlateNoSplite(0) }}</text>
              <text class="plate-dot df-ic">·</text><text>{{ item.plateNo | getPlateNoSplite(1) }}</text>
            </view>
            <view class="state">
              {{ item.orderStatusStr }}
              <text v-if="item.orderStatus == -1" class="state-tag">({{ item.payOrderStatusStr }})</text>
            </view>
          </view>
          <view class="item_content">
            <view class="item_content_l">
              <view class="content_l_block">
                <text class="tit">停车时长</text>
                <text class="con">{{ item.parkHours }}</text>
              </view>
              <view class="content_l_block">
                <text class="tit">支付时间</text>
                <text class="con">{{ item.payTime == '' ? '--' : item.payTime }}</text>
              </view>
            </view>
            <view class="item_content_r">
              <view class="pri_info">
                <text class="pri">{{ item.needPayAmount }}</text>
                <text class="yu">元</text>
              </view>
              <view class="dedu" v-if="item.discountAmount > 0">已优惠{{ item.discountAmount }}元</view>
            </view>
          </view>
        </view>

        <view class="order_item-loadmore">{{ loadingText }}</view>
        <!-- :style="'bottom:' + bottom" -->
        <view v-if="invoiceType != 0" class="order_invoicebar">
          <view class="record" :data-url="invoiceRecordUrl" @click="gotoPage">开票记录</view>
          <view class="record fc_default" :data-url="invoiceOpenUrl" @click="gotoPage">
            <image src="https://i1.mallcoo.cn/sp_mall/66u6s0ce-d9bb-4667-9e2f-0c6329a738a2.png"></image>
            开发票
          </view>
        </view>
      </template>

      <view v-else class="nodata">
        <image class="nodata-img" src="https://i1.mallcoo.cn/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
        <view class="nodata-text">暂无缴费记录</view>
      </view>
    </view>

    <!-- 底部背景图片 -->
    <view class="park-bottom-bg"></view>

    <mc-park-tab-bar :parkId="pid" highBtnId="1" @load="getTabBarDomInfo"></mc-park-tab-bar>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '缴费记录',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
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
        parkType: 0,
      }
    },
    components: {
      mcParkTabBar,
    },
    onLoad() {
      const { pid, parkType } = this.$Route.query
      this.pid = pid || 0
      this.parkType = parkType || 0

      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }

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
      ...mapGetters(['mid', 'lightUid']),
    },
    methods: {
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
          url: 'api/taikooli/ParkOrder/ParkOrderList',
          data: {
            mallID: this.mid,
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            uuid: this.lightUid,
            parkType: this.parkType,
            invoiceStatus: 1,
          },
        })

        if (res.m === 1) {
          const result = res.d
          if (result?.length) {
            result.forEach((item) => {
              item.payTime = item.payTime ? this.$common.dateFormat(item.payTime, 'yyyy-MM-dd HH:mm') : ''
              item.dataHref = `/v/park/order/details?orderid=${item.orderID}&pid=${this.pid}&parkType=${this.parkType}`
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
          url: 'api/taikooli/Invoice/InvoiceSet',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkType: this.parkType,
          },
        })
        this.invoiceType = res.m
        if (this.invoiceType != 0) {
          if (this.invoiceType != 1) {
            // 跳转车场的老版本H5发票页
            this.invoiceRecordUrl = util.createWholeUrl(`/Invoice/List?_needlogin=1`)
            this.invoiceOpenUrl = util.createWholeUrl(`/Invoice/Apply?_needlogin=1`)
          } else {
            // 跳转发票中心
            this.invoiceRecordUrl = '/v/invoicecenter/list'
            this.invoiceOpenUrl = '/v/park/invoice/applyInvoice'
          }
        }
      },
    },
  }
</script>
<style>
  page {
    background-color: #f7f7f7;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/css/reset';

  .nodata {
    padding-top: 100rpx;
    background: none;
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
    padding-bottom: calc(80rpx + 150rpx + var(--safe-bottom));
  }

  .page-body {
    margin-top: 12rpx;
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
      border-bottom: 2rpx solid #fdc82f;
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
      // .state-tag {
      //   color: #f76a49;
      // }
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
          text-align: right;
          font-size: 24rpx;
          color: $theme-color;
          margin-top: 14rpx;
        }
      }
    }
  }

  .order_item-loadmore {
    font-size: 24rpx;
    color: $level2-font-color;
    text-align: center;
    padding-top: 16rpx;
  }

  .order_invoicebar {
    position: fixed;
    left: 0;
    bottom: 49px;
    width: 100%;
    z-index: 2;
    display: flex;
    // align-items: center;
    background: #ebeae9;
    font-size: 28rpx;
    color: $level2-font-color;
    height: 128rpx;
    color: #999;
    bottom: calc(80rpx + var(--safe-bottom));
    border-radius: 64rpx 64rpx 0 0;
  }
  .record {
    position: relative;
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    height: 80rpx;
    &:first-child:before {
      content: '';
      position: absolute;
      right: 0;
      top: 24rpx;
      width: 2rpx;
      height: 32rpx;
      background-color: #d6d5d5;
    }
    image {
      width: 32rpx;
      height: 32rpx;
      margin-right: 16rpx;
    }
  }
</style>

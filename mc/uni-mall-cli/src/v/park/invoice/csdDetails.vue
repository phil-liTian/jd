<template>
  <view class="csd-details" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="csd-details__body">
      <view class="csd-details__main">
        <view class="csd-details__header">
          <view class="csd-details__title">申领金额</view>
          <view class="csd-details__amount"
            ><text class="csd-details__amount-unit">¥</text><text class="csd-details__amount-value">{{ convertPriceToYuan(detailData.Price) }}</text></view
          >
        </view>
        <view class="csd-details__content">
          <view class="csd-details__qr-code">
            <image class="csd-details__qr-code-img" :show-menu-by-longpress="true" :src="getQrCodeUrl({ url: detailData.VCode, w: 320, h: 320 })" />
            <view class="csd-details__qr-code-remark">开票时展示</view>
          </view>
          <view class="csd-details__code"
            ><text class="csd-details__code-label">凭证码</text><text class="csd-details__code-value">{{ detailData.VCode }}</text></view
          >
        </view>
        <view class="csd-details__footer">
          <view class="csd-details__info-list">
            <view class="csd-details__info-item">
              <text class="csd-details__info-label">申领时间</text>
              <text class="csd-details__info-value">{{ detailData.CreateTime }}</text>
            </view>
            <view class="csd-details__info-item">
              <text class="csd-details__info-label">当前状态</text>
              <text v-if="detailData.IsGetInvoice !== undefined" class="csd-details__info-value" style="font-weight: 500; color: #007aff">{{ !detailData.IsGetInvoice ? '待领取' : '已领取' }}</text>
            </view>
          </view>
        </view>
        <view class="csd-details__dots">
          <view class="csd-details__dots-item" v-for="(item, index) in 16" :key="index"></view>
        </view>
      </view>
      <view class="csd-details__contact-button" @click="handleShowPhoneModal">
        <text class="uiconfont uicon-linetel2"></text>
        <text>联系客服</text>
      </view>
    </view>

    <mc-phonemodal :isShow.sync="isShowPhone" :phone="detailData.Tel"></mc-phonemodal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        id: 0,
        orderNo: 0,
        headTitle: '发票详情',
        detailData: {},
        isShowPhone: false,
      }
    },
    onLoad() {
      const { id, orderNo } = this.$Route.query
      this.id = id
      this.orderNo = orderNo
      this.getData()
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    methods: {
      async getData() {
        const queryObj = {}

        if (this.id) {
          queryObj.InvoiceID = this.id
        } else {
          queryObj.InvoiceOrderNo = this.orderNo
        }

        const res = await this.$axios({
          url: 'api/park/Invoice/Detail',
          data: {
            MallID: this.mid,
            ...queryObj,
          },
        })
        if (res.m === 1 && res.d) {
          this.detailData = res.d
        }
      },
      convertPriceToYuan(value) {
        if (value === undefined) return ''
        return this.$common.priceToYuan(value)
      },
      handleShowPhoneModal() {
        if (this.detailData.Tel) {
          this.isShowPhone = true
        }
      },
      getQrCodeUrl({ url, w = 400, h = 400 }) {
        if (!url) return ''
        const qrCodeWebSite = `${this.domain}a/home/${this.mid}/service/CreateQrCode`
        return `${qrCodeWebSite}?w=${w}&h=${h}&code=${url}`
      },
    },
  }
</script>

<style>
  page {
    background: #8f211a;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .csd-details__body {
    padding: 32rpx;
  }

  .csd-details__main {
    position: relative;
    padding: 96rpx 32rpx;
    background: #fff;
    border-radius: 16rpx 16rpx 0 0;
    .csd-details__header {
      .csd-details__title {
        font-size: 32rpx;
        color: #444;
        text-align: center;
      }
      .csd-details__amount {
        display: flex;
        justify-content: center;
        margin-top: 20rpx;
        color: #444;
        .csd-details__amount-unit {
          font-size: 48rpx;
          font-weight: 600;
          margin-right: 5rpx;
        }
        .csd-details__amount-value {
          font-size: 72rpx;
          font-weight: 700;
          line-height: 1;
        }
      }
    }
    .csd-details__content {
      padding: 64rpx 0;
      .csd-details__qr-code {
        .csd-details__qr-code-img {
          display: block;
          width: 320rpx;
          height: 320rpx;
          margin: 0 auto;
        }
        .csd-details__qr-code-remark {
          font-size: 28rpx;
          color: #999;
          width: fit-content;
          margin: 16rpx auto 0;
        }
      }
      .csd-details__code {
        display: flex;
        align-items: center;
        width: fit-content;
        margin: 40rpx auto 0;
        padding: 12rpx 32rpx;
        background: #f8f8f8;
        border-radius: 8rpx;
        color: #444;
        .csd-details__code-label {
          font-size: 28rpx;
          font-weight: 500;
          margin-right: 16rpx;
        }
        .csd-details__code-value {
          font-size: 36rpx;
          font-weight: 700;
        }
      }
    }
    .csd-details__footer {
      padding: 48rpx 0;
      border-top: 1px solid #ececec;
      .csd-details__info-list {
        .csd-details__info-item {
          font-size: 26rpx;
          & + .csd-details__info-item {
            margin-top: 16rpx;
          }
          .csd-details__info-label {
            color: #999;
            margin-right: 40rpx;
          }
          .csd-details__info-value {
            color: #444;
          }
        }
      }
    }
    .csd-details__dots {
      position: absolute;
      left: 10rpx;
      right: 10rpx;
      bottom: -10rpx;
      display: flex;
      justify-content: space-around;
      z-index: 2;
      .csd-details__dots-item {
        width: 20rpx;
        height: 20rpx;
        border-radius: 50%;
        background-color: #8f211a;
      }
    }
  }

  .csd-details__contact-button {
    position: fixed;
    left: 50%;
    bottom: calc(38rpx + var(--safe-bottom));
    transform: translateX(-50%);
    display: flex;
    align-items: center;
    justify-content: center;
    width: fit-content;
    min-width: 200rpx;
    height: 64rpx;
    font-size: 24rpx;
    font-weight: 500;
    color: #fff;
    background: rgba(24, 24, 24, 0.4);
    border-radius: 32rpx;
    cursor: pointer;
    z-index: 10;
    .uiconfont {
      font-size: 22rpx;
      margin-right: 8rpx;
    }
  }
</style>

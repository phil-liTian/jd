<template>
  <view class="receive-record" :data-url="href + receiveRecordInfo.ID" @tap="gotoPage">
    <view class="record-main">
      <view class="main-title">
        <view class="title-info">
          <view class="info-name">{{ receiveRecordInfo.IBRName }}</view>
          <view :class="['info-tag', receiveRecordInfo.OrderState === 1 ? 'success' : '', receiveRecordInfo.OrderState === 4 ? 'fail' : '', receiveRecordInfo.OrderState === 2 || receiveRecordInfo.OrderState === 3 ? 'ing' : '']">
            {{ receiveRecordInfo.OrderStateDesc }}
          </view>
        </view>
        <view class="title-icon uiconfont uicon-arrow-right-copy"></view>
      </view>
      <view class="main-body">
        <view class="body-item">
          <text class="item-label">参与规则</text>
          <text class="item-value">{{ receiveRecordInfo.IARName }}</text>
        </view>
        <view class="body-item">
          <text class="item-label">参与时间</text>
          <text class="item-value">{{ receiveRecordInfo.createTime }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    props: {
      // 领取记录信息
      receiveRecordInfo: {
        type: Object,
        required: true,
      },
    },
    data() {
      return {
        href: `${this.$store.getters.domain}a/incentive/${this.$store.getters.mid}/order/detail?id=`,
      }
    },
    methods: {
      gotoPage(e) {
        this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
      },
    },
  }
</script>

<style lang="scss">
  .receive-record {
    background: #fff;
    position: relative;
    .record-main {
      padding: 0 20rpx;
      .main-title {
        display: flex;
        padding: 30rpx 0;
        justify-content: space-between;
        align-items: center;
        border-bottom: 1px solid #f2f2f2;
        .title-info {
          display: flex;
          align-items: center;
          .info-name {
            max-width: 500rpx;
            font-size: 32rpx;
            color: #333;
            @extend %ellipsis;
          }
          .info-tag {
            padding: 6rpx;
            font-size: 20rpx;
            border-radius: 8rpx;
            margin-left: 10rpx;
            &.success {
              color: #7ab836;
              background-color: #e1e7da;
            }
            &.fail {
              color: #ff6054;
              background-color: #ffcfcc;
            }
            &.ing {
              color: #ff8500;
              background-color: #f1d9be;
            }
          }
        }
        .title-icon {
          color: #666;
          // transform: rotateZ(180deg);
        }
      }
      .main-body {
        padding: 30rpx 0;
        .body-item {
          font-size: 28rpx;
          margin-bottom: 24rpx;
          @extend %ellipsis;
          &:last-child {
            margin-bottom: 0;
          }
          .item-label {
            color: #666;
            margin-right: 20rpx;
          }
          .item-value {
            color: #333;
          }
        }
      }
    }
  }
</style>

<template>
  <view :class="'discount_item' + (item.IsHighLight ? ' discount_item--light' : '') + (item.Checked ? ' active' : '') + (borderZero ? ' discount_item_bt0' : '')" @click.stop="handleClickItem">
    <div class="discount_item_inner">
      <view class="discount_item_content">
        <view class="discount_item_tit">{{ item.RuleName }}</view>
        <view class="discount_item_desc">{{ item.RightsList[0].RightsName }}</view>
      </view>
      <view class="discount_item_amount">
        +<text class="font16">{{ item.RightsList[0].AmountDisplay }}元</text>
      </view>
      <view class="checkbar"></view>
    </div>
  </view>
</template>

<script>
  export default {
    props: {
      item: {
        type: Object,
        default: () => {},
      },
      borderZero: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {}
    },
    methods: {
      handleClickItem() {
        this.$emit('select')
      },
    },
  }
</script>

<style lang="scss" scoped>
  $bg-park-discount-jg: rgba-theme-color(0.08) !default;
  .discount_item {
    &:not(.discount_item_bt0) {
      border-top: 2rpx solid $border-gray-color;
    }
    &--light {
      background: $bg-park-discount-jg;
    }
    .discount_item_inner {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 32rpx 24rpx;
    }
    .discount_item_content {
      flex: 1;
      .discount_item_tit {
        font-size: 32rpx;
        color: #444;
        line-height: 32rpx;
      }
      .discount_item_desc {
        line-height: 32rpx;
        margin-top: 16rpx;
        font-size: 28rpx;
        color: #999;
      }
    }
    .discount_item_amount {
      margin: 0 10rpx;
      font-weight: 500;
      font-size: 32rpx;
      color: $theme-color;
    }
    .checkbar {
      border-radius: 50%;
      border: 2rpx solid #999;
    }
    &.active {
      .discount_item_desc {
        color: $theme-color;
      }
      .checkbar {
        border-color: $theme-color;
        background-color: $theme-color;
        transition: background-color 0.25s;
        text-align: center;
        overflow: hidden;
        &:before {
          content: '\e604';
          display: inline-block;
          vertical-align: top;
          font-family: 'uiconfont';
          font-size: 24rpx;
          color: #fff;
        }
      }
    }
    &.disabled {
      .discount_item_inner {
        opacity: 0.3;
      }
      .checkbar {
        display: none !important;
      }
    }
    .discount_item_tip {
      padding: 6rpx 12rpx;
      margin-right: 25rpx;
      font-size: 24rpx;
      color: #f76a49;
      border-radius: 16rpx 4rpx 16rpx 4rpx;
      background: rgba(#f76a49, 0.12);
    }
    .discount_item_rarrow {
      @include kxtriangle(right, 18rpx, #ddd);
    }
  }
</style>

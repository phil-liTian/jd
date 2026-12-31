<template>
  <view
    :class="'discount_item' + (!(canUse && item.Status) || item.zeroDis || item.disabled ? ' disabled' : '') + (canUse && item.Status && item.Checked ? ' active' : '') + (borderZero ? ' discount_item_bt0' : '')"
    @click.stop="handleClickItem"
  >
    <template v-if="item.ShowType == 0">
      <div class="discount_item_inner">
        <view class="discount_item_content">
          <view class="discount_item_tit">{{ item.RuleName }}</view>
          <view class="discount_item_desc">{{ item.Status ? item.RightsList[0].RightsName : item.ListTips == null ? '您已享受过优惠了' : item.ListTips }}</view>
        </view>
        <view class="checkbar"></view>
      </div>
    </template>
    <template v-else>
      <div class="discount_item_inner">
        <view class="discount_item_content">
          <view class="discount_item_tit">{{ item.RuleName }}</view>
          <template v-for="(item2, index2) in item.RightsList">
            <view v-if="item2.Checked" :key="index2" class="discount_item_desc">{{ item2.RightsName }}</view>
          </template>
        </view>
        <view v-if="item.ListTips != null && item.isNotU" class="discount_item_tip">{{ item.ListTips }}</view>
        <view class="discount_item_rarrow"></view>
      </div>
    </template>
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
      canUse: {
        type: Boolean,
        default: false,
      },
      disabled: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {}
    },
    methods: {
      handleClickItem() {
        if (this.disabled) return
        this.$emit('select')
      },
    },
  }
</script>

<style lang="scss" scoped>
  .discount_item {
    &:not(.discount_item_bt0) {
      border-top: 2rpx solid $border-gray-color;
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

<template>
  <view>
    <image class="wg-pic" src="https://i1.mallcoo.cn/sp_mall/63v6zb8e-b52d-491c-95c8-0a2ad80e2d15.png" mode="widthFix"></image>
    <view class="wg-list">
      <view class="wg-item">
        <text class="wg-tit">畅享优惠：</text>
        <text class="wg-val">优先使用商场停车优惠</text>
      </view>
      <view class="wg-item">
        <text class="wg-tit">极速离场：</text>
        <text class="wg-val">自动结算 出场无停留</text>
      </view>
      <view class="wg-item">
        <text class="wg-tit">安全支付：</text>
        <view class="wg-val dis_inline-block">
          <template v-for="(item, index) in authList">
            <view :key="index" class="paricon wxicon" v-if="item == 2"></view>
            <view :key="index" class="paricon wxicon" v-else-if="item == 7"></view>
            <view :key="index" class="paricon zfbicon" v-else-if="item == 1"></view>
            <view :key="index" class="paricon zsicon" v-else-if="item == 4"></view>
            <view :key="index" class="paricon yhkicon" v-else-if="item == 5"></view>
            <view :key="index" class="paricon jdicon" v-else-if="item == 6"></view>
          </template>
          <text>支付保障安全</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {}
    },
    props: {
      authList: {
        type: Array,
        default: () => [],
      },
    },
  }
</script>

<style lang="scss" scoped>
  .wg-pic {
    width: 100%;
    height: auto;
    border-radius: 16rpx 16rpx 0 0;
  }

  .wg-list {
    padding: 64rpx 58rpx;
    font-size: 28rpx;
    padding-left: 58rpx;
    .wg-item {
      display: flex;
      &:not(:first-child) {
        margin-top: 32rpx;
      }
      .wg-tit {
        color: #666;
      }
      .wg-val {
        flex: 1;
        min-width: 0;
        color: $level2-font-color;
        word-wrap: break-all;
      }
    }
  }

  .paricon {
    display: inline-block;
    background: url(https://i1.mallcoo.cn/sp_mall/7eudr41e-57af-45f3-a7b5-861caf19e989.png) no-repeat;
    background-size: 60px auto;
  }
  .wxicon,
  .zfbicon,
  .yhkicon,
  .jdicon,
  .zsicon {
    width: 17px;
    height: 16px;
    vertical-align: middle;
    margin-right: 8rpx;
  }
  .wxicon {
    background-position: 0 0;
  }
  .zfbicon {
    background-position: 0 -21px;
  }
  .yhkicon {
    width: 17px;
    height: 11px;
    background-position: 0 -42px;
  }
  .zsicon {
    background-position: -21px -46px;
  }
  .jdicon {
    display: inline-block;
    background: url(https://i1.mallcoo.cn/sp_mall/69m1b66d-707d-4d0a-94a1-9e7de414d342.png) no-repeat;
    background-size: auto 100%;
  }
</style>

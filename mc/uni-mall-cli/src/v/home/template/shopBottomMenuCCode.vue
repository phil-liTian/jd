<template name="shopBottomMenuCCode">
  <!--电商固底菜单-->
  <view class="mallTabBar" v-if="!showSearchPage">
    <view class="tabs">
      <block v-for="(item, idx) in tabbarList" :key="idx">
        <view :class="'tab-item ' + (idx == 1 ? 'active' : '')" :data-current="idx">
          <view @click="gotoPage" :data-url="idx == 1 ? '' : item.src">
            <view :class="'img ' + (idx == 1 ? item.icon_selected : item.icon)"></view>
            <text class="text">{{ item.name }}</text>
          </view>
        </view>
      </block>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
  }
</script>

<style lang="scss">
  .mallTabBar {
    position: fixed;
    bottom: 0;
    left: 0;
    z-index: 999;
    width: 100%;
    background: $block-bg-white;
    border-top: 1rpx solid $bg-gray-color;
    padding-bottom: var(--safe-bottom);

    .tabs {
      height: 112rpx;
      display: flex;
      align-items: center;

      .tab-item {
        float: left;
        color: #666666;
        width: 20%;
        text-align: center;

        .img {
          display: inline-block;
          width: 40rpx;
          height: 40rpx;
          font-size: 38rpx;
        }

        .text {
          display: block;
          font-size: 20rpx;
          margin-top: 10rpx;
        }

        &.active {
          color: $theme-color;
        }
      }
    }
  }
</style>

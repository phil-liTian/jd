<template name="menuCCode">
  <view class="nav-container" :style="{
    'background-image': datas.BgPhoto ? 'url(' + datas.BgPhoto + ')' : 'none',
    'background-color': datas.BgColor ? datas.BgColor : '#fff',
  }">
    <view class="nav-wrapper" v-if="datas.RevealEffect !== 2">
      <view :class="'nav-icon-group ' + datas.cssCol + ' clearfix'">
        <block v-for="(item, index) in datas.MenuItemList" :key="index">
          <view class="nav-icon" :data-url="item.Url" @click="gotoPage">
            <image :class="'nav-icon-pic ' + item.animtetype" :src="item.Photo"></image>
            <text class="nav-icon-text" :style="datas.FontColor ? 'color:' + datas.FontColor + '!important' : ''">{{ item.Name }}</text>
          </view>
        </block>
      </view>
    </view>
    <scroll-view :data-idx="idx" @scroll="barScroll" class="nav-scroll-wrap" scroll-x="true" v-else>
      <view class="nav-rows">
        <view v-for="(row, index) in datas.rows" :key="index" class="nav-row" :style="'width: ' + row.lastRowWidth">
          <block v-for="(item, _index) in datas.rows[index].MenuItemList" :key="_index">
            <view class="nav-icon" :data-url="item.Url" @click="gotoPage" :style="'width: ' + row.lastRowIconWidth">
              <image :class="'nav-icon-pic ' + item.animtetype" :src="item.Photo"></image>
              <text class="nav-icon-text" :style="datas.FontColor ? 'color:' + datas.FontColor + '!important' : ''">{{ item.Name }}</text>
            </view>
          </block>
        </view>
      </view>
    </scroll-view>
    <view class="nav-rows-bar" v-if="datas.RevealEffect === 2 && datas.scrollbarWidth">
      <view class="rows-b"><view class="rows-s" :style="'width: ' + datas.scrollbarWidth + 'px; left: ' + scrollbarLeft + 'px'"></view></view>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        scrollbarLeft: 0,
      }
    },
    methods: {
      barScroll(e) {
        this.scrollbarLeft = ((e.detail.scrollLeft * 32) / e.detail.scrollWidth).toFixed(2)
      },
    },
  }
</script>

<style lang="scss">
  @keyframes bounceIn {
    0%,
    20%,
    40%,
    60%,
    80%,
    to {
      animation-timing-function: cubic-bezier(0.215, 0.61, 0.355, 1);
    }

    0% {
      opacity: 0;
      transform: scale3d(0.3, 0.3, 0.3);
    }

    20% {
      transform: scale3d(1.1, 1.1, 1.1);
    }

    40% {
      transform: scale3d(0.9, 0.9, 0.9);
    }

    60% {
      opacity: 1;
      transform: scale3d(1.03, 1.03, 1.03);
    }

    80% {
      transform: scale3d(0.97, 0.97, 0.97);
    }

    to {
      opacity: 1;
      transform: scaleX(1);
    }
  }

  .atime1 {
    animation-duration: 1s;
  }

  .atime2 {
    animation-duration: 1.5s;
  }

  .atime3 {
    animation-duration: 2s;
  }

  .atime4 {
    animation-duration: 2.5s;
  }

  .atime5 {
    animation-duration: 3s;
  }

  .atime6 {
    animation-duration: 3.5s;
  }

  .atime7 {
    animation-duration: 4s;
  }

  .atime8 {
    animation-duration: 4.5s;
  }

  .atime9 {
    animation-duration: 5s;
  }

  .bor-rad + .nav-container .nav-icon-group:before {
    content: '';
    position: absolute;
    top: -80rpx;
    left: 0;
    width: 100%;
    height: 80rpx;
    background-color: $block-bg-white;
  }

  .nav-container {
    position: relative;
    background-repeat: no-repeat;
    background-size: 100% auto;
    background-position: left top;
    background-color: #fff;

    .nav-icon-group {
      position: relative;
      padding: 16rpx 0;
    }

    .nav-icon {
      float: left;
      text-align: center;
      display: block;
      padding: 16rpx 0;
    }

    .nav-icon-pic {
      display: inline-block;
      overflow: hidden;
      width: 90rpx;
      height: 90rpx;
      animation-name: bounceIn;
    }

    .nav-icon-text {
      display: block;
      margin: 14rpx auto 0;
      padding: 0 10rpx;
      @extend %ellipsis;
      font-size: $h5-font-size;
      color: $level1-font-color;
    }
  }

  .nav-wrapper {
    background-repeat: no-repeat !important;
    background-size: 100% 100% !important;
  }

  .col-2 .nav-icon {
    width: 50%;
  }

  .col-3 .nav-icon {
    width: 33.333%;
  }

  .col-4 .nav-icon {
    width: 25%;
  }

  .col-5 .nav-icon {
    width: 20%;
  }

  .nav-scroll-wrap {
    width: 100%;
    white-space: nowrap;
    position: relative;
  }

  .nav-scroll-wrap .nav-row {
    width: 100%;
    flex: none;
  }

  .nav-scroll-wrap .nav-rows {
    display: flex;
    flex-wrap: nowrap;
  }

  .nav-scroll-wrap .nav-row::before,
  .nav-scroll-wrap .nav-row::after {
    display: table;
    clear: both;
    content: '';
  }

  .nav-rows-bar {
    position: relative;
    padding: 4rpx;
  }

  .nav-rows-bar .rows-b {
    width: 32px;
    height: 2px;
    background: #eee;
    border-radius: 1px;
    margin: 0 auto;
    position: relative;
  }

  .nav-rows-bar .rows-s {
    width: 0px;
    height: 2px;
    background: #999999;
    border-radius: 1px;
    position: absolute;
    top: 0;
    left: 0;
  }
</style>

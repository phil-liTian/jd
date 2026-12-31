<template name="ucMenuCCode">
  <view>
    <block v-if="datas.IndexMenuStyle == 101">
      <!-- 会员列表-风格1 -->
      <view class="mine-kinds">
        <view :style="'margin-top:' + datas.MarginTop + 'px; ' + (datas.MarginTop == 0 ? 'border-bottom:0px' : '')">
          <view class="mine-kinds-tit cor-66" v-if="datas.Name" :style="'color:' + datas.FontColor">{{ datas.Name }}</view>
          <view class="mine-box mine-box-sec" :style="'background-color:' + datas.BgColor + ' !important; color:' + datas.FontColor + ';'">
            <view class="con">
              <view v-for="(item, idx) in datas.MenuItemList" :key="idx">
                <view class="count" :data-url="item.Url" @click="gotoPage">
                  <view class="count-inner">
                    <view class="pic">
                      <image class="img" :src="item.Photo"></image>
                    </view>
                    <text class="font16" :style="'color:' + datas.FontColor">{{ item.Name }}</text>
                    <text class="t2 font12" v-if="item.TarOption == 142 && quanNum > 0">{{ quanNum }}张券可用</text>
                    <view class="icon-arrow-r"></view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </block>
    <block v-else-if="datas.IndexMenuStyle == 102">
      <!-- 会员列表-风格2 -->
      <view class="mine-kinds">
        <view :class="'mine-box ' + (datas.MenuItemList.length == 1 ? 'padtb10' : '')" :style="'margin-top:' + datas.MarginTop + 'px;background-color:' + datas.BgColor + ' !important; color:' + datas.FontColor + ';'">
          <block v-if="datas.Name || datas.Photo">
            <view class="name">
              <view class="mbc-icon">
                <image class="_image" :src="datas._PhotoSrc"></image>
              </view>
              <text class="icon-title font14" :style="'color:' + datas.FontColor">{{ datas.Name }}</text>
            </view>
          </block>
          <view class="con">
            <view v-for="(item, idx) in datas.MenuItemList" :key="idx">
              <view class="count" :data-url="item.Url" @click="gotoPage">
                <view class="count-inner">
                  <text class="font16" :style="'color:' + datas.FontColor">{{ item.Name }}</text>
                  <text class="t2 font12" v-if="item.TarOption == 142 && quanNum > 0">{{ quanNum }}张券可用</text>
                  <view class="icon-arrow-r"></view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </block>
    <block v-else-if="datas.IndexMenuStyle == 103">
      <!-- 会员列表-风格3 -->
      <view class="mine-kinds">
        <view class="mine-box mine-box-thr" :style="'margin-top:' + datas.MarginTop + 'px;background-color:' + datas.BgColor + ' !important; color:' + datas.FontColor + ';'">
          <view class="con">
            <view v-if="datas.Name">
              <view class="count">
                <view class="count-inner">
                  <text class="font14 cor-66" :style="'color:' + datas.FontColor">{{ datas.Name }}</text>
                </view>
              </view>
            </view>
            <!-- 具体怎样显示可通过col-md-*配置 -->
            <view :class="'count-item-list cor-66 ' + (datas._ClassCol != null ? datas._ClassCol : 'col-md-5')">
              <view v-for="(item, idx) in datas.MenuItemList" :key="idx">
                <view class="count-item" :data-url="item.Url" @click="gotoPage">
                  <view class="count-item-pic" style>
                    <image class="img" :src="item.Photo"></image>
                  </view>
                  <view class="count-item-des ellipsis" :style="'color:' + datas.FontColor">
                    {{ item.Name }}
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </block>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  export default {
    mixins: [mixinTemplate],
    computed: {
      ...mapGetters(['quanNum']),
    },
  }
</script>

<style lang="scss" scoped>
  /* 服务列表 */
  .mine-kinds {
    .name {
      width: 28%;
      text-align: center;

      .icon-title {
        display: block;
        margin-top: 10rpx;
      }
    }

    .mbc-icon {
      display: inline-block;
      vertical-align: middle;
      width: 80rpx;
      height: 80rpx;
      line-height: 80rpx;
      margin: 0 auto;

      ._image {
        width: 100%;
        height: 100%;
      }
    }

    .count {
      position: relative;
      padding-right: 54rpx;

      .count-inner {
        height: 80rpx;
        line-height: 80rpx;
        color: $gray-500;
        padding-left: 20rpx;
        font-size: 0;

        .count-name {
          display: inline-block;
          vertical-align: middle;
        }
      }

      .icon-arrow-r {
        position: absolute;
        top: 0;
        right: 32rpx;
      }

      .t2 {
        float: right;
        color: $white;
        height: 40rpx;
        line-height: 40rpx;
        margin-top: 22rpx;
        padding: 0 16rpx;
        border-radius: 30rpx;
        background: $btn-bg;
      }
    }

    .mine-box-sec {
      .count {
        .t2 {
          margin-top: 32rpx;
        }
      }
    }
  }

  .mine-box {
    display: flex;
    align-items: center;
    background-color: $block-bg-white;

    .con {
      flex: 1;

      .count {
        &:last-child {
          border-bottom: 0;
        }
      }
    }
  }

  .mine-box-sec,
  .mine-box-thr {
    padding-left: 32rpx;
  }

  .mine-kinds-tit {
    padding: 20rpx $padlr_normal;
    font-size: $h4-font-size;
  }

  .mine-box-sec {
    .count {
      .count-inner {
        height: 100rpx;
        line-height: 100rpx;
        padding-left: 0;
      }

      .pic {
        display: inline-block;
        vertical-align: top;
        width: 50rpx;
        margin-right: 16rpx;

        .img {
          width: 50rpx;
          height: 50rpx;
          vertical-align: middle;
        }
      }
    }
  }

  .mine-box-thr {
    padding-bottom: 30rpx;

    .count {
      .count-inner {
        padding-left: 0;
      }
    }

    .count-item-list {
      padding-right: 32rpx;

      &:after {
        content: '';
        display: block;
        clear: both;
        zoom: 1;
        overflow: hidden;
      }

      .count-item {
        float: left;
        padding-top: 34rpx;
        text-align: center;
      }
    }

    .count-item {
      .count-item-pic {
        display: inline-block;
        width: 58rpx;
        height: 58rpx;

        .img {
          width: 100%;
          height: 100%;
        }
      }

      .count-item-des {
        padding: 20rpx 8rpx 0 8rpx;
      }
    }

    .col-md-1 {
      .count-item {
        width: 100%;
      }
    }

    .col-md-2 {
      .count-item {
        width: 50%;
      }
    }

    .col-md-3 {
      .count-item {
        width: 33.33%;
      }
    }

    .col-md-4 {
      .count-item {
        width: 25%;
      }
    }

    .col-md-5 {
      .count-item {
        width: 20%;
      }
    }
  }

  .icon-arrow-r {
    &:after {
      content: '';
      display: inline-block;
      vertical-align: middle;
      width: 16rpx;
      height: 16rpx;
      border: 2rpx solid $bg-gray-color;
      border-width: 2rpx 2rpx 0 0;
      transform: rotate(45deg);
    }
  }
</style>

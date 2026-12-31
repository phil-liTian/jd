<template>
  <view @touchmove.stop.prevent="preventTouchMove">
    <!-- mask -->
    <view :class="'discount-pop-mask animated ' + (item.isShowModal_M ? 'fadeIn' : 'fadeOut')" disable-scroll="true" @click.stop="handleClickMask"> </view>

    <!-- modal -->
    <view :class="'discount-pop animated ' + (item.isShowModal_M ? 'slideInUp' : 'slideOutDown')">
      <view class="discount-pop-header" :style="!!item.PanelTips ? 'padding:26rpx 0;' : ''" disable-scroll="true">
        <view class="discount-pop-title">{{ item.RuleName }}</view>
        <view class="discount-pop-desc" v-if="!!item.PanelTips">{{ item.PanelTips }}</view>
      </view>
      <view class="discount-pop-body">
        <scroll-view scroll-y class="scroll_view" :style="scrollStyle">
          <view class="scroll_view_inner">
            <view :class="'radio-bar ' + (item.isNotU ? 'active' : '')" @click.stop="handleClickItem" :data-index="-1">
              <text class="radio-bar-tit">不使用</text>
              <view class="checkbar"></view>
            </view>
            <template v-for="(item2, index2) in item.RightsList">
              <view :class="'radio-bar ' + (!item.isNotU && item2.Checked ? 'active' : '')" :key="index2" v-if="!item2.IsHideItem" @click.stop="handleClickItem" :data-index="index2">
                <text class="radio-bar-tit">{{ item2.RightsName }}</text>
                <text v-if="item2.Desc" class="radio-bar-remark">{{ item2.Desc }}</text>
                <view class="checkbar"></view>
              </view>
            </template>
          </view>
        </scroll-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    props: {
      item: {
        type: Object,
        default: () => {},
      },
      topHeight: {
        type: Number,
        default: 0,
      },
    },
    data() {
      return {
        scrollStyle: '',
      }
    },
    watch: {
      'item.isShowModal_M': {
        immediate: true,
        handler(newVal) {
          if (newVal) {
            if (this.topHeight > 0) {
              setTimeout(() => {
                this.getScrollHeight()
              }, 0)
            } else {
              this.scrollStyle = ''
            }
          }
        },
      },
    },
    methods: {
      async getScrollHeight() {
        try {
          const res = await this.$common.queryElementInfoSync('.discount-pop-header', this)
          const res1 = uni.getSystemInfoSync()
          if (res && res1) {
            const scrollStyle = `height:${res1.windowHeight - this.topHeight - res.height}px;`
            this.scrollStyle = scrollStyle
          } else {
            this.scrollStyle = ''
          }
        } catch (e) {
          console.error(e)
        }
      },
      handleClickItem(e) {
        const { index } = e.currentTarget.dataset
        this.$emit('change', { selectIndex: index })
      },
      handleClickMask() {
        this.$emit('close')
      },
    },
  }
</script>

<style lang="scss" scoped>
  .discount-pop-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 1000;
    background-color: rgba(0, 0, 0, 0.5);
    animation-duration: 0.3s;
  }

  .discount-pop {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    z-index: 1001;
    overflow: hidden;
    border-radius: 24rpx 24rpx 0 0;
    box-shadow: 0 2rpx 0 0 $border-gray-color;
    animation-duration: 0.3s;
    background: #f4f4f4;
  }

  .discount-pop-header {
    background: #fff;
    padding: 18rpx 0;
    border-bottom: 2rpx solid $border-gray-color;
    text-align: center;
    .discount-pop-title {
      line-height: 32rpx;
      font-size: 32rpx;
      color: #444;
    }
    .discount-pop-desc {
      margin-top: 8rpx;
      font-size: 24rpx;
      color: #999;
    }
  }

  .discount-pop-body {
    position: relative;
    .scroll_view_title {
      font-size: 28rpx;
      color: #999;
      padding: 20rpx 32rpx 0;
    }
    .scroll_view {
      height: 880rpx;
      min-height: 550rpx;
      background: #f4f4f4;
    }
    .scroll_view_inner {
      padding: 20rpx 32rpx 36rpx;
      .radio-bar {
        display: flex;
        align-items: center;
        position: relative;
        min-height: 120rpx;
        padding: 44rpx 25rpx;
        font-size: 32rpx;
        background: #fff;
        border-radius: 16rpx;
        & + .radio-bar {
          margin-top: 20rpx;
        }
        .radio-bar-tit {
          position: relative;
          font-size: 32rpx;
          word-break: break-all;
          line-height: 1.2;
          z-index: 1;
        }
        .radio-bar-remark {
          position: relative;
          font-size: 30rpx;
          color: #999;
          line-height: 1.2;
          margin-left: 20rpx;
          margin-right: 20rpx;
        }
        .checkbar {
          position: relative;
          border-radius: 50%;
          border: 2rpx solid #999;
          z-index: 1;
          margin-left: auto;
          min-width: 40rpx;
        }
        &.active {
          background: $btn-bg;
          &:before {
            content: '';
            position: absolute;
            top: 2px;
            left: 2px;
            bottom: 2px;
            right: 2px;
            background: #fff;
            border-radius: 12rpx;
          }
          .radio-bar-tit {
            font-weight: bold;
          }
          .radio-bar-remark {
            color: #f00;
          }
          .checkbar {
            border-color: $theme-color;
            background-color: $theme-color;
            transition: background-color 0.25s;
            text-align: center;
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
      }
    }
  }
</style>

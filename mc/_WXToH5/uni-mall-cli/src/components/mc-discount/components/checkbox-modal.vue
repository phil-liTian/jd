<template>
  <view @touchmove.stop.prevent="preventTouchMove">
    <!-- mask -->
    <view :class="'discount-pop-mask animated ' + (item.isShowModal_M ? 'fadeIn' : 'fadeOut')" disable-scroll="true" @click.stop="handleClickMask"></view>

    <!-- modal -->
    <view :class="'discount-pop animated ' + (item.isShowModal_M ? 'slideInUp' : 'slideOutDown')">
      <view class="discount-pop-header" :style="!!item.PanelTips ? 'padding:26rpx 0;' : ''" disable-scroll="true">
        <view class="discount-pop-title">{{ item.RuleName }}</view>
        <view class="discount-pop-desc" v-if="!!item.PanelTips">{{ item.PanelTips }}</view>
      </view>
      <view v-if="item.PanelTips" class="discount-pop-tip df-ic" disable-scroll="true">您还可以选择： {{ item.CanSelectedMaxCount }}项</view>
      <view class="discount-pop-body">
        <scroll-view scroll-y class="scroll_view" :style="scrollStyle">
          <view class="scroll_view_title" v-if="item.IntellegentRightTips">{{ item.IntellegentRightTips }}</view>
          <view class="scroll_view_inner">
            <template v-for="(item2, index2) in item.RightsList">
              <view v-if="!item2.IsHideItem" :key="index2" :class="'checkbox-bar ' + (item2.CheckedM ? 'active' : '') + ' ' + (item2.Disabled ? 'disabled' : '')" @click.stop="handleClickItem" :data-index="index2">
                <text class="checkbox-bar-tit">{{ item2.RightsName }}</text>
                <text v-if="item2.Desc" class="checkbox-bar-remark">{{ item2.Desc }}</text>
                <view class="checkbar"></view>
              </view>
            </template>
          </view>
        </scroll-view>
      </view>

      <view class="discount-pop-footer" disable-scroll="true">
        <view class="discount-cancel-btn df-ic" @click.stop="handleClickMask">取消</view>
        <view class="discount-confirm-btn df-ic" @click.stop="handleConfirm">确认使用</view>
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
      handleConfirm() {
        this.$emit('confirm')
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
    padding: 18rpx 0;
    border-bottom: 2rpx solid $border-gray-color;
    text-align: center;
    background: #fff;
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

  .discount-pop-tip {
    background-color: #fff7d6;
    font-size: 24rpx;
    color: #c8924b;
    padding: 20rpx 0;
    line-height: 24rpx;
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
      padding: 20rpx 32rpx 140rpx;
      .checkbox-bar {
        display: flex;
        align-items: center;
        position: relative;
        min-height: 120rpx;
        padding: 44rpx 25rpx;
        font-size: 32rpx;
        background: #fff;
        border-radius: 16rpx;
        & + .checkbox-bar {
          margin-top: 20rpx;
        }
        .checkbox-bar-tit {
          position: relative;
          font-size: 32rpx;
          word-break: break-all;
          line-height: 1.2;
          z-index: 1;
        }
        .checkbox-bar-remark {
          position: relative;
          font-size: 30rpx;
          color: #999;
          line-height: 1.2;
          margin-left: 20rpx;
          margin-right: 20rpx;
        }
        .checkbar {
          position: relative;
          border-radius: 10rpx;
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
          .checkbox-bar-tit {
            font-weight: bold;
          }
          .checkbox-bar-remark {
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
        &.disabled {
          opacity: 0.3;
          .checkbar {
            display: none !important;
          }
        }
      }
    }
  }

  .discount-pop-footer {
    display: flex;
    position: absolute;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 2;
    padding: 16rpx 32rpx 32rpx;
    .discount-cancel-btn,
    .discount-confirm-btn {
      border-radius: 44rpx;
      font-size: 32rpx;
      padding: 24rpx 0;
    }
    .discount-cancel-btn {
      width: 214rpx;
      margin-right: 32rpx;
      background: #fff;
      color: #444;
      box-shadow: 0px 2px 32px 0px rgba(68, 76, 86, 0.2);
    }
    .discount-confirm-btn {
      flex: 1;
      color: #fff;
      background: $btn-bg;
    }
  }
</style>

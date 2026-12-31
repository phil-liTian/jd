<template>
  <view>
    <!--components/mc-notice/mc-notice.wxml-->
    <view class="mc-marquee" v-if="marqueeType == 1">
      <view class="mc-marquee_inner mc-marquee_inner--default" :style="'font-size: ' + size + 'rpx;color: ' + color + ';background:' + backgroundColor">
        <view class="mc-marquee_con" :style="orientation + ':' + marqueeDistance + 'px;'">
          <view class="mc-marquee_text">
            <view v-if="!hideMessageIcon" class="uiconfont uicon-message"></view>
            <text>{{ notice }}</text>
          </view>
        </view>
      </view>
    </view>

    <view class="mc-marquee" v-else-if="marqueeType == 2">
      <view class="mc-marquee_inner" :style="'font-size: ' + size + 'rpx;color: ' + color + ';background:' + backgroundColor">
        <view class="mc-marquee_con" :style="orientation + ':' + marqueeDistance + 'px;'">
          <view class="mc-marquee_text">
            <view v-if="!hideMessageIcon" class="uiconfont uicon-message"></view>
            <text>{{ notice }}</text>
          </view>
          <view class="mc-marquee_text" :hidden="!isJoin" :style="'margin-left: ' + marqueeMargin + 'px'">
            <view v-if="!hideMessageIcon" class="uiconfont uicon-message"></view>
            <text>{{ notice }}</text>
          </view>
        </view>
      </view>
    </view>

    <view class="mc-marquee" v-else-if="marqueeType == 3">
      <view class="mc-marquee_inner" :style="'font-size: ' + size + 'rpx;color: ' + color + ';background:' + backgroundColor">
        <view class="mc-marquee_con" :style="orientation + ':' + marqueeDistance + 'px;'">
          <view class="mc-marquee_text">
            <view v-if="!hideMessageIcon" class="uiconfont uicon-message"></view>
            <text>{{ notice }}</text>
          </view>
        </view>
      </view>
    </view>
    <view class="mc-marquee" v-else-if="marqueeType == 4 || marqueeType == 5">
      <view class="uiconfont lefticon uicon-message" :style="'color:' + color + ';background:' + backgroundColor"></view>
      <view class="mc-marquee_inner" :style="'font-size: ' + size + 'rpx;color: ' + color + ';background:' + backgroundColor + ';width:100%;'">
        <view class="mc-marquee_con" :style="orientation + ':' + marqueeDistance + 'px;font-size: ' + size + 'rpx;'">
          <view class="mc-marquee_text">
            <text>{{ notice }}</text>
          </view>
        </view>
      </view>
      <view class="uiconfont rigicon uicon-close" :style="'color:' + color + ';background:' + backgroundColor" @click="closeMarqueen" v-if="showCloseIcon"></view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        marqueeDistance: 0,
        isJoin: false,
        textLength: 0,
        windowWidth: 0,
        marqueeMargin: 32, //启双文案循环时第二个文案的左边距
      }
    },

    components: {},
    props: {
      //滚动方向
      orientation: {
        type: String,
        default: 'left',
      },
      //滚动字体大小
      size: {
        type: String,
        default: '28',
      },
      //滚动字体颜色
      color: {
        type: String,
        default: '#F5A623',
      },
      //滚动背景
      backgroundColor: {
        type: String,
        default: 'rgba(245,166,35,0.1)',
      },
      //滚动文案
      notice: {
        type: String,
        default: '',
      },
      //滚动每步时间
      interval: {
        type: Number,
        default: 220,
      },
      //滚动每步频率
      marqueePace: {
        type: Number,
        default: 10,
      },
      hideMessageIcon: {
        type: [Boolean, String],
        default: false,
      },
      showCloseIcon: {
        type: Boolean,
        default: true,
      },
      //滚动类型，1 单文案循环，2 双文案循环
      marqueeType: {
        type: [String, Number],
        default: '1',
      },
      //开启双文案循环时第二个文案的左边距
      // marqueeMargin: {
      //   type: Number,
      //   default: 32,
      // },
    },
    mounted: function () {
      this.initMarquee(() => {
        if (this.marqueeType == 1 || this.marqueeType == 5) {
          //正常显示
        } else if (this.marqueeType == 2) {
          this.joinLoop()
        } else if (this.marqueeType == 3 || this.marqueeType == 4) {
          this.singleLoop()
        }
      })
    },
    methods: {
      closeMarqueen: function () {
        this.$emit('closeMarqueen')
      },
      initMarquee(callback) {
        uni
          .createSelectorQuery()
          .in(this)
          .select('.mc-marquee_text')
          .boundingClientRect((rect) => {
            this.textLength = rect.width
            callback()
          })
          .exec()
      },
      //单循环滚动
      singleLoop: function () {
        //定时器
        var interval = setInterval(() => {
          if (-this.marqueeDistance < this.textLength) {
            this.marqueeDistance = this.marqueeDistance - this.marqueePace
          } else {
            clearInterval(interval)
            this.marqueeDistance = this.windowWidth
            this.singleLoop()
          }
        }, this.interval)
      },
      //衔接循环滚动
      joinLoop: function () {
        if (this.textLength < this.windowWidth) {
          this.marqueeMargin = this.windowWidth - this.textLength
        } //定时器

        var interval = setInterval(() => {
          if (-this.marqueeDistance < this.textLength) {
            this.marqueeDistance = this.marqueeDistance - this.marqueePace
            this.isJoin = this.textLength + this.marqueeDistance <= this.windowWidth + this.marqueeMargin
          } else {
            if (-this.marqueeDistance - this.marqueeMargin >= 0) {
              // 当第二条文字滚动到最左边
              clearInterval(interval)
              const startDistance = this.marqueeMargin - (-this.marqueeDistance - this.textLength)
              this.marqueeDistance = startDistance // 直接重新滚动
              this.joinLoop()
            } else {
              clearInterval(interval)
              this.marqueeDistance = -this.windowWidth
              this.joinLoop()
            }
          }
        }, this.interval)
      },
    },
  }
</script>
<style>
  .mc-marquee {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .mc-marquee_inner {
    position: relative;
    height: 80rpx;
    padding: 0 16rpx;
    overflow: hidden;
  }
  .mc-marquee_inner .uicon-message {
    display: inline-block;
    margin-right: 16rpx;
  }
  .mc-marquee_inner .uicon-message::before {
    color: inherit;
    font-size: 28rpx;
  }
  .mc-marquee_inner .mc-marquee_con {
    white-space: nowrap;
    position: absolute;
    top: 0;
    font-size: 28rpx;
    line-height: 80rpx;
  }
  .mc-marquee_inner .mc-marquee_text {
    display: inline-block;
  }

  .mc-marquee_inner--default {
    padding: 26rpx 16rpx;
    word-break: break-all;
    height: auto;
  }
  .mc-marquee_inner--default .mc-marquee_con {
    white-space: normal;
    line-height: 1.4;
    position: initial;
    top: initial;
  }

  .lefticon {
    margin-right: 16rpx;
    font-size: 24rpx;
    background-image: linear-gradient(90deg, rgba(255, 255, 255, 0.1) 0%, rgba(255, 255, 255, 0.09) 100%);
    /* color: #f5a623; */
  }

  .rigicon {
    margin-left: 16rpx;
    font-size: 24rpx;
    /* color: 24rpx; */
    background-image: linear-gradient(270deg, rgba(255, 255, 255, 0.1) 0%, rgba(255, 255, 255, 0.09) 100%);
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwTFB3THI0JTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLG1DQUFtQztBQUNuQyx3Q0FBd0M7QUFDeEM7RUFDRSxhQUFhO0VBQ2IsbUJBQW1CO0VBQ25CLHVCQUF1QixFQUFFOztBQUUzQjtFQUNFLGtCQUFrQjtFQUNsQixhQUFhO0VBQ2IsZ0JBQWdCO0VBQ2hCLGdCQUFnQixFQUFFO0VBQ2xCO0lBQ0UscUJBQXFCO0lBQ3JCLG1CQUFtQixFQUFFO0lBQ3JCO01BQ0UsY0FBYztNQUNkLGdCQUFnQixFQUFFO0VBQ3RCO0lBQ0UsbUJBQW1CO0lBQ25CLGtCQUFrQjtJQUNsQixNQUFNO0lBQ04sZ0JBQWdCO0lBQ2hCLGtCQUFrQixFQUFFO0VBQ3RCO0lBQ0UscUJBQXFCLEVBQUU7O0FBRTNCO0VBQ0Usb0JBQW9CO0VBQ3BCLHFCQUFxQjtFQUNyQixZQUFZLEVBQUU7RUFDZDtJQUNFLG1CQUFtQjtJQUNuQixnQkFBZ0I7SUFDaEIsaUJBQWlCO0lBQ2pCLFlBQVksRUFBRTs7QUFFbEI7RUFDRSxtQkFBbUI7RUFDbkIsZ0JBQWdCO0VBQ2hCLHFHQUFxRztFQUNyRyxjQUFjLEVBQUU7O0FBRWxCO0VBQ0Usa0JBQWtCO0VBQ2xCLGdCQUFnQjtFQUNoQixZQUFZO0VBQ1osc0dBQXNHLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGltcG9ydCBcIi4uLy4uL3N0YXRpYy9pY29uZm9udC5jc3NcIjtcbi8qIGNvbXBvbmVudHMvbWMtbm90aWNlL21jLW5vdGljZS53eHNzICovXG4ubWMtbWFycXVlZSB7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gIGp1c3RpZnktY29udGVudDogY2VudGVyOyB9XG5cbi5tYy1tYXJxdWVlX2lubmVyIHtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBoZWlnaHQ6IDgwcnB4O1xuICBwYWRkaW5nOiAwIDE2cnB4O1xuICBvdmVyZmxvdzogaGlkZGVuOyB9XG4gIC5tYy1tYXJxdWVlX2lubmVyIC5pY29ubWVzc2FnZSB7XG4gICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgIG1hcmdpbi1yaWdodDogMTZycHg7IH1cbiAgICAubWMtbWFycXVlZV9pbm5lciAuaWNvbm1lc3NhZ2U6OmJlZm9yZSB7XG4gICAgICBjb2xvcjogaW5oZXJpdDtcbiAgICAgIGZvbnQtc2l6ZTogMjhycHg7IH1cbiAgLm1jLW1hcnF1ZWVfaW5uZXIgLm1jLW1hcnF1ZWVfY29uIHtcbiAgICB3aGl0ZS1zcGFjZTogbm93cmFwO1xuICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICB0b3A6IDA7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBsaW5lLWhlaWdodDogODBycHg7IH1cbiAgLm1jLW1hcnF1ZWVfaW5uZXIgLm1jLW1hcnF1ZWVfdGV4dCB7XG4gICAgZGlzcGxheTogaW5saW5lLWJsb2NrOyB9XG5cbi5tYy1tYXJxdWVlX2lubmVyLS1kZWZhdWx0IHtcbiAgcGFkZGluZzogMjZycHggMTZycHg7XG4gIHdvcmQtYnJlYWs6IGJyZWFrLWFsbDtcbiAgaGVpZ2h0OiBhdXRvOyB9XG4gIC5tYy1tYXJxdWVlX2lubmVyLS1kZWZhdWx0IC5tYy1tYXJxdWVlX2NvbiB7XG4gICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcbiAgICBsaW5lLWhlaWdodDogMS40O1xuICAgIHBvc2l0aW9uOiBpbml0aWFsO1xuICAgIHRvcDogaW5pdGlhbDsgfVxuXG4ubGVmdGljb24ge1xuICBtYXJnaW4tcmlnaHQ6IDE2cnB4O1xuICBmb250LXNpemU6IDI0cnB4O1xuICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsIHJnYmEoMjU1LCAyNTUsIDI1NSwgMC4xKSAwJSwgcmdiYSgyNTUsIDI1NSwgMjU1LCAwLjA5KSAxMDAlKTtcbiAgY29sb3I6ICNmNWE2MjM7IH1cblxuLnJpZ2ljb24ge1xuICBtYXJnaW4tbGVmdDogMTZycHg7XG4gIGZvbnQtc2l6ZTogMjRycHg7XG4gIGNvbG9yOiAyNHJweDtcbiAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDI3MGRlZywgcmdiYSgyNTUsIDI1NSwgMjU1LCAwLjEpIDAlLCByZ2JhKDI1NSwgMjU1LCAyNTUsIDAuMDkpIDEwMCUpOyB9XG4iXX0= */
</style>

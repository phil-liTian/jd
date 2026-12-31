<template>
  <scroll-view
    class="list-class"
    :scroll-y="true"
    :data-nowscrolltop="nowScrollTop"
    :lower-threshold="lowerThreshold"
    @touchstart="scroll.touchStart"
    @touchmove="scroll.touchMove"
    @touchend="scroll.touchEnd"
    @scrolltolower="loadmore"
    :style="pulldownStyle"
  >
    <view class="list-container" :change:prop="scroll.loadingTypeChange" :prop="showRefresh">
      <view class="refresh-container" :change:prop="scroll.triggerRefresh" :prop="forceRefresh">
        <view class="refresh-dot"></view>
        <view class="refresh-dot"></view>
        <view class="refresh-dot"></view>
      </view>
      <slot></slot>
      <!-- <view class="gap-text" wx:if="{{loading}}">
      <view class="word">加载中...</view>
    </view> -->
    </view>
  </scroll-view>
</template>

<script module="scroll" lang="wxs" src="./scroll.wxs"></script>

<script>
  export default {
    data() {
      return {
        //显示下拉刷新的标志位
        showRefresh: false,
        //用来做主动触发刷新的标志位
        forceRefresh: false,
        //当前滚动高度
        nowScrollTop: 0,
        scroll: {
          triggerRefresh: '',
          loadingTypeChange: '',
          touchEnd: '',
          touchMove: '',
          touchStart: '',
        },
      }
    },

    components: {},
    props: {
      //加载更多的阈值
      lowerThreshold: {
        type: Number,
        default: 100,
      },
      pulldownStyle: {
        type: String,
        default: '',
      },
      //加载更多是否加载中
      loading: {
        type: Boolean,
        default: false,
      },
      //下拉刷新是否加载中
      refreshLoading: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      refreshLoading: {
        handler: function (newVal) {
          this.showRefresh = newVal
        },
        immediate: true,
      },
    },
    methods: {
      /**
       * 开始刷新，如果wxs设定了刷新延迟，则延迟刷新，原因见wxs里面
       */
      refreshStart(options) {
        if (options.setTimeout) {
          setTimeout(() => {
            this.refresh()
          }, options.setTimeout)
        } else {
          this.refresh()
        }
      },

      /**
       * 下拉到最大距离时震动提示
       */
      refreshMaxDown() {
        uni.vibrateShort()
      },

      /**
       * 取消了刷新
       */
      refreshCancel() {
        this.showRefresh = false
      },

      /**
       * 对外暴露出了一个刷新事件
       */
      refresh() {
        // 刷新操作
        this.showRefresh = true
        this.$emit('refresh')
      },

      /**
       * 在父页面调用，通过wxs事件监听，主动触发刷新
       */
      // forceRefresh() {
      //   this.forceRefresh = true
      //   uni.nextTick(() => {
      //     this.forceRefresh = false
      //   })
      // },

      /**
       * 加载更多
       */
      loadmore() {
        this.$emit('loadmore')
      },
    },
  }
</script>
<style>
  .refresh-container {
    position: absolute;
    top: 0;
    display: flex;
    justify-content: center;
    align-items: center;
    width: 100%;
    height: 60px;
    transform-origin: top center;
    transform: translateY(100%) scale(0);
  }

  .refresh-container .refresh-dot {
    width: 12rpx;
    height: 12rpx;
    margin-right: 12rpx;
    background: #ccc;
    border-radius: 50%;
    animation: loading-2 0.6s infinite;
  }

  .refresh-container .refresh-dot:first-child {
    animation: loading-1 0.6s infinite;
  }

  .refresh-container .refresh-dot:last-child {
    animation: loading-3 0.6s infinite;
  }

  .list-container {
    /* height: 100vh; */
    width: 100%;
    transition-timing-function: ease;
  }
  .list-container .gap-text {
    font-size: 28rpx;
    color: #9b9b9b;
    letter-spacing: 1rpx;
    text-align: center;
    display: flex;
    align-items: center;
    justify-content: center;
    min-width: 440rpx;
    margin: 0 auto;
    height: 132rpx;
  }
  .list-container .gap-text .word {
    padding: 0 * 2rpx;
    position: relative;
    font-size: 24rpx;
  }

  @keyframes loading-1 {
    0% {
      background: #ccc;
    }

    100% {
      background: #999;
    }
  }

  @keyframes loading-2 {
    0% {
      background: #ccc;
    }

    30% {
      background: #ccc;
    }

    100% {
      background: #999;
    }
  }

  @keyframes loading-3 {
    0% {
      background: #ccc;
    }

    60% {
      background: #ccc;
    }

    100% {
      background: #999;
    }
  }
</style>

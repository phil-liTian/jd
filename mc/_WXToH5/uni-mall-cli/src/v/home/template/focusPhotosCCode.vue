<template name="focusPhotosCCode">
  <view :class="'mcwx-swiper-container ' + (datas.IsBow ? ' bor-rad' : '') + '' + (!datas.IsFull && !datas.IsBow ? ' mcwx-swiper-blank' : '')" :style="datas.PhotoInfoList.length > 1 ? 'padding-bottom:42rpx' : 'padding-bottom:0'">
    <!-- 禁止滑动遮罩 -->
    <view class="mcwx-swiper-shade" @click="gotoPage" :data-url="datas.PhotoInfoList[0].Url" v-if="datas.PhotoInfoList.length == 1"></view>
    <!-- swiper -->
    <swiper
      :style="'height: ' + datas.swiperHeight"
      @change="mcwxSwiperChage"
      :autoplay="datas.auto"
      :indicator-dots="datas.showDots"
      :indicator-color="datas.indicatorColor"
      :indicator-active-color="datas.indicatorActiveColor"
      :circular="datas.auto"
    >
      <template v-if="datas.PhotoInfoList && datas.PhotoInfoList.length > 0">
        <block v-for="(item, index) in datas.PhotoInfoList" :key="index">
          <swiper-item>
            <view
              v-if="!item.isVideo"
              :style="'margin:0 ' + datas.attr['padding-left'] + ';border: ' + datas.attr['sub-border'] + ';border-radius: ' + (datas.IsBow ? '0 0 100% 100%/20%!important' : datas.attr['sub-border-radius'])"
              class="video-content"
            >
              <image
                v-if="!item.isVideo"
                :src="item.Photo"
                @click="gotoPage"
                :data-url="item.Url"
                :style="'border-radius: ' + (datas.IsBow ? '0 0 100% 100%/20%!important' : datas.attr['sub-border-radius'])"
                class="mcwx-slide-image"
              ></image>
            </view>
            <!-- 首页有视频 开始 -->
            <view
              class="video-content"
              v-else
              :style="'margin:0 ' + datas.attr['padding-left'] + ';border: ' + datas.attr['sub-border'] + ';border-radius: ' + (play ? '0' : datas.IsBow ? '0 0 100% 100%/20%!important' : datas.attr['sub-border-radius'])"
            >
              <image v-if="!play" :src="item.Photo" :style="'border-radius: ' + (datas.IsBow ? '0 0 100% 100%/20%!important' : datas.attr['sub-border-radius'])" class="mcwx-slide-image"></image>

              <video
                style="width: 100%; height: 100%"
                :id="'myVideo_' + datas.ID"
                :class="play ? 'swiper-video' : 'vhide'"
                :data-id="datas.ID"
                :src="datas.FocusVideo"
                :enable-progress-gesture="false"
                @pause="hideVideo"
                @ended="endVideo"
              ></video>
              <!-- #ifndef MP-ALIPAY -->
              <image v-if="!play" src="https://i1.mallcoo.cn/sp_mall/7fuera60-8797-4711-a822-343097b3ef1f.png" :data-id="datas.ID" @click="showVideo" class="play"></image>
              <!-- #endif -->
            </view>
            <!-- 首页有视频 结束 -->
          </swiper-item>
        </block>
      </template>
    </swiper>
    <!-- 自定义导航 -->
    <view class="mcwx-swiper-pg" v-if="datas.PhotoInfoList && datas.PhotoInfoList.length > 1 && !datas.IsFull && !datas.IsBow">
      <view v-for="(item, index) in datas.PhotoInfoList" :key="index" :class="'mcwx-pg-item ' + (index == curMcwxSwiperIdx ? 'mcwx-pg-item--active' : '')"></view>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
    data() {
      return {
        curMcwxSwiperIdx: 0,
        myVideo: null,
        play: false,
      }
    },
    mounted() {
      this.$nextTick(() => {
        this.myVideo = uni.createVideoContext('myVideo_' + this.datas.ID, this)
        this.myVideo.stop()
      })
    },
    methods: {
      mcwxSwiperChage(e) {
        this.curMcwxSwiperIdx = e.detail.current
        if (this.myVideo) {
          this.play = false
          this.myVideo.pause()
        }
      },
      //播放视频
      showVideo(e) {
        this.play = true
        this.myVideo.play()
      },
      //隐藏停止视频播放
      hideVideo(e) {
        this.play = false
        this.myVideo.pause()
      },

      //播放结束
      endVideo() {
        this.play = false
        this.myVideo.stop()
      },
    },
  }
</script>

<style lang="scss">
  .mcwx-swiper-container {
    position: relative;
    overflow: hidden;
  }

  .mcwx-swiper-shade {
    position: absolute;
    top: 0;
    left: 0;
    bottom: 0;
    right: 0;
    z-index: 1;
  }

  .mcwx-swiper-disabled {
    pointer-events: none;
  }

  .mcwx-slide-image {
    height: 100%;
    width: 100%;
  }

  .bor-rad {
    border-radius: 0 0 100% 100%/20% !important;
  }

  .mcwx-swiper-blank {
    padding: 0rpx 0 42rpx;
  }

  .mcwx-swiper-pg {
    position: absolute;
    left: 0;
    width: 100%;
    bottom: 0;
    margin: 16rpx 0;
    text-align: center;
    height: 10rpx;

    .mcwx-pg-item {
      display: inline-block;
      vertical-align: top;
      height: 10rpx;
      width: 14rpx;
      background-color: #e5eaee;
      border-radius: 5rpx;
      margin: 0 5rpx;
    }

    .mcwx-pg-item--active {
      width: 24rpx;
      background-color: $theme-color;
    }
  }

  .video-content {
    height: 100%;
    position: relative;
    overflow: hidden;
  }
</style>

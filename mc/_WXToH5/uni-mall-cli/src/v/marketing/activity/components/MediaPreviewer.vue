<template>
  <view class="media-previewer" v-if="visible">

    <!-- 遮罩层 -->
    <view class="mask" @click="close"></view>
    
    <!-- 预览容器 -->
    <view class="preview-container" @click="close">
      
      <!-- 视频预览 -->
      <view class="video-preview" v-if="currentItem.type === 'video'">
        <video
          :src="currentItem.url"
          class="preview-video"
          controls
          autoplay
          @loadedmetadata="videoLoaded"
        ></video>
      </view>
      
      <!-- 指示器 -->
      <view class="indicator">
        <text>{{ currentIndex + 1 }} / {{ mediaList.length }}</text>
      </view>
      
      <!-- 关闭按钮 -->
      <view class="close-btn" @click="close">
        <i class="iconfont icon-close"></i>
      </view>
    </view>
    
  </view>
</template>

<script>
export default {
  props: {
    // 媒体列表 [{url: 'xxx', type: 'image/video'}, ...]
    mediaList: {
      type: Array,
      required: true,
      validator: (value) => {
        
        return value.every(item => 
          item.url && (item.type === 'image' || item.type === 'video')
        );
      }
    },
    // 初始显示的索引
    startIndex: {
      type: Number,
      default: 0
    },
    // 是否显示
    visible: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      currentIndex: 0,
      startX: 0,
      endX: 0,
      minSwipeDistance: 50 // 最小滑动距离
    };
  },
  computed: {
    currentItem() {
      return this.mediaList[this.currentIndex] || {};
    }
  },
  watch: {
    startIndex(newVal) {
      this.currentIndex = newVal;
    },
    visible(newVal) {
      // 显示时重置视频播放状态
      if (!newVal) {
        const videos = document.getElementsByTagName('video');
        for (let video of videos) {
          video.pause();
        }
      }
    }
  },
  methods: {
    // 处理触摸开始
    handleTouchStart(e) {
      this.startX = e.touches[0].clientX;
    },
    
    // 处理触摸结束
    handleTouchEnd(e) {
      this.endX = e.changedTouches[0].clientX;
      const distance = this.endX - this.startX;
      
      // 向右滑动，查看上一个
      if (distance > this.minSwipeDistance && this.currentIndex > 0) {
        this.currentIndex--;
        this.resetMedia();
      }
      
      // 向左滑动，查看下一个
      if (distance < -this.minSwipeDistance && this.currentIndex < this.mediaList.length - 1) {
        this.currentIndex++;
        this.resetMedia();
      }
    },
    
    // 重置媒体播放状态
    resetMedia() {
      // 暂停所有视频
      const videos = document.getElementsByTagName('video');
      for (let video of videos) {
        video.pause();
      }
    },
    
    // 图片加载完成
    imageLoaded() {
      console.log('图片加载完成');
    },
    
    // 视频加载完成
    videoLoaded(e) {
      console.log('视频加载完成，时长：', e.detail.duration);
    },
    
    // 关闭预览
    close() {
      this.$emit('update:visible', false);
      this.$emit('close');
    }
  }
};
</script>

<style lang="scss" scoped>
.media-previewer {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 9999999;
}

.mask {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  height: 100vh;
  background-color: #000;
  opacity: 0.9;
}

.preview-container {
  position: relative;
  width: 100%;
  height: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
  background-color: #000;
  opacity: 0.9;

  .video-preview {
    width: 100%;
  }
}

.preview-image {
  max-width: 100%;
  max-height: 80vh;
}

.preview-video {
  width: 100%;
  max-height: 80vh;
  background-color: #000;
}

.indicator {
  position: absolute;
  top: 20px;
  left: 50%;
  transform: translateX(-50%);
  color: #fff;
  background-color: rgba(0, 0, 0, 0.5);
  padding: 5px 10px;
  border-radius: 15px;
  font-size: 14px;
}

.close-btn {
  position: absolute;
  top: 20px;
  right: 20px;
  color: #fff;
  font-size: 24px;
}

.swipe-area {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 10;
}
</style>

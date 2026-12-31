<template>
  <view class="home-customer-container">
    <view @click="toCustomer" class="customer-service" :style="{ top: top + 'px', left: left + 'px' }" @cat="toCustomer"
          @touchstart="touchStart" @touchmove.stop.prevent="touchMove" @touchend="touchEnd">
      <image src="https://jtminio.chudaoyi.com/hbjt-prod/fhbcu339vq71gh6zx420.png"/>
    </view>
  </view>
</template>

<script>
export default {
  data() {
    return {
      tapLock: false, //单击锁，当此值为false时，单击不生效
      longTap: false,//是否触发了长按
      top: 0,
      left: 0,
      startX: 0,
      startY: 0,
      screenInfo: {
        width: 0,
        height: 0,
      },
      windowSize: {
        width: 50, // 悬浮窗宽度
        height: 50, // 悬浮窗高度
      },
    }
  },

  methods: {
    touchStart(event) {
      event.preventDefault();
      this.tapLock = true  //打开单击
      this.longTap = false //初始化长按事件触发状态
      this.startX = event.touches[0].clientX - this.left;
      this.startY = event.touches[0].clientY - this.top;
    },
    touchMove(event) {
      event.preventDefault();
      let left = event.touches[0].clientX - this.startX;
      let top = event.touches[0].clientY - this.startY;
      if (left < 0) {
        left = 0;
      } else if (left > this.screenInfo.width - this.windowSize.width) {
        left = this.screenInfo.width - this.windowSize.width;
      }

      if (top < 0) {
        top = 0;
      } else if (top >= this.screenInfo.height - this.windowSize.height) {
        top = this.screenInfo.height - this.windowSize.height;
      }
      this.left = left;
      this.top = top;
      this.tapLock = false //当长按事件触发后，锁定单击
      this.longTap = true
    },
    touchEnd(event) {
      event.preventDefault();
      if (this.longTap) {
        //如果长按触发了，那么正常结束就好了
        this.snapToEdge();
      } else {
        this.tapLock = true //如果长按没触发，说明是单击，打开单击锁
      }
    },
    snapToEdge() {
      const halfWidth = this.screenInfo.width / 2;
      if (this.left > halfWidth - this.windowSize.width / 2) {
        this.left = this.screenInfo.width - this.windowSize.width; // 贴到右边
      } else {
        this.left = 0; // 贴到左边
      }
    },
    getScreenInfo() {
      const systemInfo = uni.getSystemInfoSync();
      const {safeArea} = wx.getWindowInfo();
      const menuButtonInfo = wx.getMenuButtonBoundingClientRect();
      const statusBarHeight = wx.getWindowInfo().statusBarHeight;
      const safeAreaHeight = safeArea.height; // 安全区域高度
      const navBarHeight = menuButtonInfo.height + (menuButtonInfo.top - statusBarHeight) * 2
      this.screenInfo.width = systemInfo.windowWidth;
      this.screenInfo.height = systemInfo.windowHeight;
      this.left = this.screenInfo.width - this.windowSize.width;
      this.top = safeAreaHeight - navBarHeight - 25;
    },
    toCustomer() {
      if (this.tapLock) {
        uni.navigateTo({
          url: `/pages/myPage/webPage?url=${encodeURIComponent('https://chat-yanxi.jd.com/hindex.htm?entrance=20000&tenantId=100009')}`
        })
      }
    }
  }
}

</script>

<style lang="scss" scoped>
.home-customer-container {
  position: relative;

  .customer-service {
    width: 50px;
    height: 50px;
    text-align: center;
    //line-height: 100px;
    position: fixed;
    top: 0;
    left: 0;
    z-index: 9999;

    image {
      width: 100%;
      height: 100%;
    }
  }
}
</style>

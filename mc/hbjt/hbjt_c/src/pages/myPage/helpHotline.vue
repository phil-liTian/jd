<template>
  <view class="page-body" :style="{paddingTop:(statusBarHeight+viewHeight)+'px'}">
    <view class="title-view"
          :style="[{height:(statusBarHeight+viewHeight)+'px'},{paddingTop:statusBarHeight+'px'}]">
      <view class="title-back" @tap="toBack"></view>
      <view class="title-text"
            :style="[{height:viewHeight+'px'},{'line-height':viewHeight+'px'}]">求助电话
      </view>
    </view>
    <view class="bg-line">
      <view v-for="(item,index) in hotLineList" :key="index" class="hot-line-item" @tap="toCall(item.phoneNumber)">
      </view>
    </view>
  </view>
</template>

<script>
export default {
  data() {
    return {
      statusBarHeight: 0,
      viewHeight: 0,
      hotLineList: [
        {phoneNumber: '02782880038'},
        {phoneNumber: '12122'},
        {phoneNumber: '110'},
        {phoneNumber: '120'},
        {phoneNumber: '119'},
      ]
    };
  },

  onLoad() {
    this.statusBarHeight = uni.getSystemInfoSync().statusBarHeight;	// 状态栏高度
    let btnInfo = uni.getMenuButtonBoundingClientRect();	// 按钮信息
    this.viewHeight = btnInfo.height + (btnInfo.top - this.statusBarHeight) * 2
  },

  methods: {
    toCall(phoneNumber) {
      uni.makePhoneCall({
        phoneNumber: phoneNumber
      });
    },

    toBack() {
      uni.navigateBack()
    }
  }
}
</script>

<style lang="scss" scoped>
.page-body {
  overflow: hidden;
  height: 100vh;
  background: #0864e5;
  background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/8hxs6yfotsyupty5luu9.png");
  background-repeat: no-repeat;
  background-size: 100%;

  .bg-line {
    height: 1484rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/pe5vyebz68qmdpmtkp03.png");
    background-repeat: no-repeat;
    background-size: 100%;
    padding-top: 406rpx;

    .hot-line-item {
      width: 87rpx;
      height: 87rpx;
      margin-bottom: 58rpx;
      margin-left: 568rpx;
    }
  }

  .title-view {
    position: absolute;
    display: flex;
    top: 0;
    width: 100vw;
    z-index: 999;

    .title-text {
      position: absolute;
      width: 100vw;
      color: white;
      text-align: center;
      font-size: 30rpx;
    }

    .title-back {
      margin: auto 0;
      margin-left: 20rpx;
      z-index: 99;
      width: 50rpx;
      height: 50rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/h6tq7y7tmxtjf3qrhb5n.png");
      background-repeat: no-repeat;
      background-position: center;
      background-size: 70%;
    }

  }
}


</style>

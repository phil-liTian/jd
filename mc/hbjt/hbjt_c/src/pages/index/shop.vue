<template>
  <view class="shop-body">
    <my-tabbar currentIndex="1" :num="num"></my-tabbar>
  </view>
</template>

<script>

export default {
  data() {
    return {
      num: 0,
    };
  },

  onLoad() {
  },

}
</script>

<style lang="scss" scoped>
.shop-body {
  padding-top: 10rpx;
  margin-top: 20rpx;
  width: 750rpx;
  min-height: calc(100vh - 310rpx);
  background: #FFFFFF;
  padding-bottom: 100rpx;
  border-radius: 20rpx 20rpx 0 0;
}
</style>

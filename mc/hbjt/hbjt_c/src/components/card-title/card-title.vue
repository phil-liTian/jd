<template>
  <!-- 小标题 -->
     <view class="card-title">
      <view class="orange-box"/>
      <view class="text-box">
        <view class="title">{{ title }}</view>
        <view class="red-box"/>
      </view>
    </view>
</template>

<script>

export default {
  components: {},
  data() {
    return {
      categoryCurrent: 0 //分类轮播下标
    };
  },
  props: {
    title: '',
  },
};
</script>

<style lang="scss">
  .card-title {
    display:flex;
    height: 42rpx;
    .text-box {
      .title {
        margin-top: -8rpx;
        z-index: 1;
        color: rgb(16, 16, 16);
        font-size: 28rpx;
        font-weight: 600;
      }
      .red-box {
        margin-top: -14rpx;
        width: 268rpx;
        height: 18rpx;
        border-radius: 0rpx 0rpx 0rpx 10rpx;
        background: linear-gradient(89.85deg, rgb(0, 181, 214) 4.02%, rgba(255, 255, 255, 0) 116.13%);
      }
    }
    .orange-box {
      margin-right: 8rpx;
      width: 6rpx;
      height: 28rpx;
      border-radius: 4rpx;
      background-color: rgba(255,158,50,1);
    }
  }
</style>

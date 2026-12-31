<template>
  <view>
    <mc-head title="404" :showBack="false"></mc-head>
    <view :style="wrapStyle">
      <view class="errcontent c330" v-if="isType === 'c330'">
        <image src="https://i1.mallcoo.cn/sp_mall/6aybl71e-49d1-4207-8eea-0909dd8457f4.png" class="pic"></image>
        <view class="word">用户已冻结，请联系客服台</view>
        <view class="btn" @tap="link()">去首页</view>
      </view>
      <view class="errcontent" v-else>
        <image src="https://i1.mallcoo.cn/sp_mall/68y3iec5-16cd-4732-b26f-b720e4e29a16.png" class="pic"></image>
        <view class="btn" @tap="link()">去首页</view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        title: '404',
        isType: '',
      }
    },
    onLoad() {
      const opts = this.$Route.query
      if (opts.c === '330') {
        this.isType = 'c330'
      }
    },
    methods: {
      link() {
        this.$common.goHomePage()
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  .errcontent {
    text-align: center;
    padding: 250rpx 0;
    .pic {
      width: 236rpx;
      height: 188rpx;
    }
    .btn {
      background: #f9f9f9;
      color: #333;
      font-size: 32rpx;
      border: 2rpx solid #ccc;
      line-height: 80rpx;
      width: 230rpx;
      border-radius: 40rpx;
      margin: 100rpx auto 0;
    }
  }
  .c330 .word {
    margin: 60rpx 0;
    text-align: center;
    font-size: 36rpx;
  }
</style>

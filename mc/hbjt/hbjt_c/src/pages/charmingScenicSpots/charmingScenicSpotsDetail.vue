<template>
  <view class="information-detail-body">
    <view class="detail-title">{{ info.infoName }}</view>
    <view class="detail-info">
      <view class="detail-author">湖北交投</view>
      <view class="detail-date">{{ info.releaseTime }}</view>
    </view>
    <block v-if="info.infoContent">
      <uv-parse :content="info.infoContent"></uv-parse>
    </block>
  </view>
</template>

<script>

export default {
  data() {
    return {
      info: '',
    }
  },
  components: {},
  methods: {},
  onLoad(options) {
    this.info = JSON.parse(decodeURIComponent(options.info))
  },
}

</script>

<style lang="scss" scoped>
.information-detail-body {
  padding: 20rpx;
  overflow: scroll;
  padding-bottom: calc(constant(safe-area-inset-bottom) + 150rpx);
  padding-bottom: calc(env(safe-area-inset-bottom) + 150rpx);

  .detail-title {
    font-size: 43rpx;
    font-weight: 700;
    word-break: break-all;
  }

  .detail-info {
    display: flex;
    align-items: baseline;
    margin-top: 42rpx;

    .detail-author {
      font-size: 28rpx;
      color: #465369;
    }

    .detail-date {
      margin-left: 23rpx;
      font-size: 28rpx;
      color: #a8a8a7;
    }

    margin-bottom: 80rpx;
  }
}
</style>

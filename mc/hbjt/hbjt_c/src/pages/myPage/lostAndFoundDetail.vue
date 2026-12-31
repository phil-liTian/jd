<template>
  <view class="information-detail-body">
    <view class="detail-title">{{ info.tittle }}</view>
    <view class="detail-info">
      <view class="detail-author">湖北交投</view>
      <view class="detail-date">{{ info.createTime }}</view>
    </view>
    <block v-if="info.content">
      <uv-parse :content="info.content"/>
    </block>

    <view class="phone-body-bottom">
      <button class="cu-btn phone-btn" @tap="toCall">联系客服
      </button>
    </view>

  </view>
</template>

<script>
import {getOneInformation} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      info: '',
    }
  },
  components: {},
  methods: {
    toCall() {
      uni.makePhoneCall({
        phoneNumber: this.info.phone
      })
    }
  },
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

  .phone-body-bottom {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 750rpx;
    background: #FFFFFF;
    padding: 0 50rpx;

    .phone-btn {
      width: 500rpx;
      height: 70rpx;
      background: #3388ff;
      border-radius: 10rpx;
      margin: 20rpx calc(50% - 250rpx) calc(env(safe-area-inset-bottom) + 38rpx);
    }
  }
}
</style>

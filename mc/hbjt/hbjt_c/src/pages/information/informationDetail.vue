<template>
  <view class="information-detail-body">
    <block v-if="ifShow">
      <view class="detail-title">{{ info.infoName }}</view>
      <view class="detail-info">
        <view class="detail-author" v-if="info">湖北交投</view>
        <view class="detail-date">{{ info.releaseTime }}</view>
      </view>
      <block v-if="info.infoContent">
        <uv-parse :content="info.infoContent"/>
      </block>
    </block>
    <view v-if="!ifShow" class="tip-text">
      资讯已下架
    </view>
  </view>
</template>

<script>
import {getOneInformation} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      info: '',
      id: '',
      ifShow: true
    }
  },
  components: {},
  methods: {
    getDetail(id) {
      const _this = this;
      getOneInformation({
        id: id
      }).then((res) => {
        if (res.errno === 0) {
          _this.info = res.data;
          _this.ifShow = res.data.id ? true : false
          // _this.info.infoContent = _this.info.infoContent;
        }
      })
    },
  },
  onLoad(options) {
    if (options?.id !== '') {
      this.getDetail(options.id);
      this.id = options.id;
    }
  },
  onShareAppMessage() {
    return {
      title: this.info.infoName,
      path: `/pages/information/informationDetail?id=${this.id}`,
      imageUrl: this.info.infoCover,
    }
  }

}

</script>

<style lang="scss" scoped>
.information-detail-body {
  padding: 20rpx;
  overflow: scroll;
  padding-bottom: calc(constant(safe-area-inset-bottom) + 30rpx);
  padding-bottom: calc(env(safe-area-inset-bottom) + 30rpx);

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

.tip-text {
  font-size: 30rpx;
  color: #a8a8a7;
  height: 100vh;
  text-align: center;
  line-height: 100vh;
}
</style>

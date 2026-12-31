<template>
  <!-- 首页腰部轮播广告 -->
  <view class="banner-swiper-box" v-if="ifShow">
    <swiper class="banner-carousel" :circular="circular" :autoplay="autoplay"
            :interval="interval" :duration="duration" @change="onSwiper">
      <swiper-item v-for="(item, index) in listData" :key="index" class="carousel-item ">
        <image class="swiper-image" :src="item.advertisingImgUrl"
               mode="aspectFill" @tap="toDetail(item)"></image>
      </swiper-item>

    </swiper>

  </view>
</template>

<script>
import {
  adAddLog,
  getAdvertising,
} from '@/common/requestUtil/api.js';

export default {
  data() {
    return {
      ifShow: true,
      listData: [],
      circular: true,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      categoryCurrent: 0,
      tempList102: [
        // {
        //  advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/2eum9c2520n9yfylp9ym.png'
        // }
      ],
    };
  },
  props: {
    putType: '',//(1小程序首页 2小程序商城页 3服务区(v2去掉了) 4门店 5自定义页面 6资讯 102 首页腰部广告
    putTargetId: ''
  },
  methods: {
    getList() {
      let data = {
        putType: this.putType,
        putTargetId: this.putTargetId
      };
      getAdvertising(data).then(res => {
        this.listData = res.data;
        if (this.listData.length == 0) {
          if (this.putType == 102) {
            this.ifShow = false
          }
        }
      });
    },

    addLod(typeValue) {
      let data = {
        userId: wx.getStorageSync('userId'),
        type: 1,
        typeValue: typeValue,
      };
      adAddLog(data).then(res => {
      });
    },


    onSwiper(e) {
      this.categoryCurrent = e.detail.current;
    },
    toDetail(item) {
      let that = this
      if (item.advertisingSkipUrl && item.advertisingSkipUrl.substring(0, 1) === '/') {
        uni.navigateTo({
          url: item.advertisingSkipUrl,
          success() {
            that.addLod(item.advertisingId)
          }
        })
      } else if (item.advertisingSkipUrl && item.advertisingSkipUrl.substring(0, 8) === 'https://') {
        uni.navigateTo({
          url: '/pages/myPage/webPage?url=' + encodeURIComponent(item.advertisingSkipUrl),
          success() {
            that.addLod(item.advertisingId)
          }
        })
      }
    }
  }
};
</script>

<style lang="scss">
// 轮播
.banner-swiper-box {
  position: relative;
  margin: 24rpx 20rpx;

  .banner-carousel {
    width: 710rpx;
    height: 150rpx;

    .carousel-item {
      overflow: hidden;
      margin: auto;
      display: flex;
      border-radius: 20rpx;

      .swiper-image {
        width: 710rpx;
        height: 150rpx;
        margin: auto;
      }
    }
  }
}
</style>

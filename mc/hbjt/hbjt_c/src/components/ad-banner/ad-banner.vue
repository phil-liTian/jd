<template>
  <!-- 轮播 -->
  <view class="banner-swiper-box" :class="{'banner-swiper-box0':putType!=1}" v-if="ifShow">
    <swiper class="banner-carousel" :class="putType!=1?'banner-size':''" :circular="circular" :autoplay="autoplay"
            :interval="interval" :duration="duration" @change="onSwiper">
      <swiper-item v-for="(item, index) in listData" :key="index" class="carousel-item ">
        <image class="swiper-image" :class="putType!=1?'image-size':''" :src="item.advertisingImgUrl"
               mode="aspectFill" @tap="toDetail(item)"></image>
      </swiper-item>

    </swiper>
    <view class="menu-category-dots" v-if="listData.length > 1">
      <text :class="categoryCurrent === index ? 'category-dot-active' : 'category-dot'"
            v-for="(dot, index) in listData.length"
            :key="index"></text>
    </view>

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
      tempList1: [{
         // advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/8196duf885qs062hqvz1.png'
        // advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/h8v6w4jzm1jb8pk3ip27.png'
      }],
      tempList2: [{
        advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/mp7gh3thy61b402nvts0.png'
      }],
      tempList4: [{
        advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/oi9lturlm86acddfgknm.png'
      }],
      tempList6: [{
        advertisingImgUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/pncltyvvw2gswjt2owmv.png'
      }],
    };
  },
  props: {
    putType: '',//(1小程序首页 2小程序商城页 3服务区(v2去掉了) 4门店 5自定义页面 6资讯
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
          if (this.putType == 5) {
            this.ifShow = false
          } else if (this.putType == 1) {
            this.listData = this.tempList1
          } else if (this.putType == 2) {
            this.listData = this.tempList2
          } else if (this.putType == 4) {
            this.listData = this.tempList4
          } else if (this.putType == 6) {
            this.listData = this.tempList6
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

  &.banner-swiper-box0 {
    padding-top: 30rpx;
  }

  .menu-category-dots {
    display: flex;
    position: absolute;
    bottom: 10rpx;
    justify-content: center;
    width: 100%;

    .category-dot {
      width: 8rpx;
      height: 8rpx;
      background: #d9ddde;
      border-radius: 50%;
      margin-right: 8rpx;
    }

    .category-dot-active {
      width: 16rpx;
      height: 8rpx;
      background: white;
      border-radius: 4rpx;
      margin-right: 8rpx;
    }
  }

  .banner-carousel {
    width: 750rpx;
    height: 950rpx;

    .carousel-item {
      overflow: hidden;
      margin: auto;
      display: flex;

      .swiper-image {
        width: 750rpx;
        height: 950rpx;
        margin: auto;
      }

      .image-size {
        width: 710rpx;
        height: 260rpx;
        border-radius: 20rpx;
      }
    }
  }

  .banner-size {
    width: 750rpx;
    height: 260rpx;
  }
}
.banner-swiper-box::after {
  content: "";
  position: absolute;
  bottom: 0;
  left: 0;
  width: 100%;
  height: 5%;
  background: linear-gradient(to bottom, rgba(255, 255, 255, 0) 0%, rgba(255, 255, 255, 0.9) 100%);
  pointer-events: none;
}
</style>

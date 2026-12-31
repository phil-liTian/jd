<template>
  <!-- 轮播 -->
  <view class="swiper-box" @click="onDetail">
    <image class="swiper-image-bell"
           src="https://jtminio.chudaoyi.com/hbjt-prod/zw0dqycf4g0k08y99fpk.png"/>
    <image class="swiper-image-title"
           src="https://jtminio.chudaoyi.com/hbjt-prod/phchktks7ddq3laitokh.png"/>
    <view class="divider"/>
    <swiper
        autoplay="true"
        class="swiper"
        interval="2000"
        duration="true"
        vertical="true"
        circular="true"
        display-multiple-items="2"
    >
      <swiper-item v-for="(item) in swiperList" :key="item.id">
        <view class="swiper-item">
          【{{ item.infoName }}】{{ item.infoContent }}
        </view>
      </swiper-item>
    </swiper>
  </view>
</template>

<script>
import {getHighwayConditionsList} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      swiperList: [],
       timer: null
    };
  },
  methods: {
    getSwiperList() {
      const params = {
        channelCode: '4', // 3.活动专区，4.路况头条，5.文旅专区，6.地产专区，7.景区推荐，8.住宿推荐，9.餐饮推荐
        pageNum: 1,
        pageSize: 8,
      }
      getHighwayConditionsList(params).then(res => {
        this.swiperList = res?.data?.records ?? [];
      });
    },
    onDetail() {
      uni.navigateTo({
        url: '/pages/information/roadConditionDetails'
      });
    },
  },
  created() {
    // this.getSwiperList()
    // this.timer = setInterval(this.getSwiperList, 5000);
  },
};
</script>

<style lang="scss">
.swiper-box {
  margin: 20rpx;
  padding: 20rpx 44rpx 20rpx 20rpx;
  height: 106rpx;
  border-radius: 20rpx;
  background-color: rgba(255, 223, 201, 1);
  display: flex;
  align-items: center;
  gap: 18rpx;

  .swiper {
    width: 100%;
    height: 100%;
  }

  .swiper-image-bell {
    width: 40rpx;
    height: 40rpx;
  }

  .swiper-image-title {
    width: 70rpx;
    height: 70rpx;
  }

  .divider {
    height: 100%;
    width: 2rpx;
    background-color: #ff9e32;
  }

  .swiper-item {
    width: 100%;
    color: rgba(242, 116, 25, 1);
    font-size: 24rpx;
    white-space: nowrap; /* 防止文字换行 */
    overflow: hidden; /* 隐藏溢出部分 */
    text-overflow: ellipsis; /* 显示省略号 */
  }
}
</style>

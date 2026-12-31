<template>
  <view class="page-body" :style="{paddingTop:listData.length > 0 ? 0 :'35rpx'}">
    <!-- 轮播 -->
    <view class="banner-swiper-box" v-if="listData.length > 0">
      <swiper class="banner-carousel" :class="'banner-size'" :circular="true" :autoplay="true" :interval="5000" :duration="1000" @change="onSwiper">
        <swiper-item v-for="(item, index) in listData" :key="index" class="carousel-item ">
          <image class="swiper-image" :class="putType!=1?'image-size':''" :src="item.advertisingImgUrl" mode="scaleToFill" @tap="toDetail(item)"/>
        </swiper-item>
      </swiper>
      <view class="menu-category-dots" v-if="listData.length > 1">
        <text :class="categoryCurrent === index ? 'category-dot-active' : 'category-dot'" v-for="(dot, index) in listData.length" :key="index"/>
      </view>
    </view>
    <!-- 列表 -->
    <view  v-if="messageList.length > 0" class="message-list-box">
      <view  class="message-card" v-for="(item,index) in messageList" :key="index" @tap="toPage(item,item.infoLink)">
        <image class="item-img" :src="item.infoCover" mode="scaleToFill"></image>
        <view class="item-title-box">
          <view class="item-title">{{ item.infoName }}</view>
        </view>
      </view>
    </view>
    <no-more :total="total" :pageNum="pageParams.pageNum" :pageSize="pageParams.pageSize" />
  </view>
</template>
<script>
import {
  adAddLog,
  getTrafficInformationList,
  getAdvertising,
} from '@/common/requestUtil/api.js';

export default {
  name: "serviceAreaList",
  data() {
    return {
      statusBarHeight: 0,
      viewHeight: 0,
      categoryCurrent: 0,
      messageList:[],
      pageParams: {
        pageNum: 1,
        pageSize: 20
      },
      total: 0,
      listData: [],
      ifClean: false,//是否刷新列表
      tabBarUrlList:['/pages/index/index','/pages/index/shop','/pages/index/photoPoint','/pages/index/user'],
    }
  },
  methods: {
    onSwiper(e) {
      this.categoryCurrent = e.detail.current;
    },
    toPage (item,url) {
      if (item && item.infoType === 0) {
        uni.navigateTo({
          url: `/pages/trafficPut/trafficPutDetail?id=${item.id}`
        })
      } else {
        if(this.tabBarUrlList.includes(url)) {
          uni.switchTab({
            url: url
          });
        }else if(url && url.substring(0, 1) === '/') {
          uni.navigateTo({
            url: url,
          })
        }else if (url && url.substring(0, 8) === 'https://') {
          uni.navigateTo({
            url: '/pages/myPage/webPage?url=' + encodeURIComponent(url),
          })
        }
      }
    },


    toBack() {
      uni.navigateBack()
    },
    getAdvertisingList() {
      let data = {
        putType: '103',
        putTargetId: '103'
      };
      getAdvertising(data).then(res => {
        this.listData = res.data;
        uni.stopPullDownRefresh();
      });
    },
    getMessageList() {
      if (this.ifClean) {
        this.pageParams.pageNum = 1
      }
      let that = this
      let data = {
        channelCode: '5',
        pageNum: this.pageParams.pageNum,
        pageSize:this.pageParams.pageSize,
      };
      getTrafficInformationList(data).then(res => {
        that.total = res.data.total;
        if (that.ifClean ) {
          that.messageList = res.data.records
          uni.stopPullDownRefresh();
          this.ifClean=false
        } else {
          that.messageList = [...that.messageList, ...res.data.records]
          that.messageList = that.messageList.filter((item, index, self) => {
            return self.findIndex(t => t.id === item.id) === index
          })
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
    },
    onReachBottom() {
      if(this.pageParams.pageNum * this.pageParams.pageSize < this.total && this.total > 0) {
        this.pageParams.pageNum++;
        this.getMessageList();
      }
    },
    onPullDownRefresh() {
      this.ifClean=true
		  this.getMessageList();
      this.getAdvertisingList();
	  }
  },
  onLoad() {
    this.statusBarHeight = uni.getSystemInfoSync().statusBarHeight;	// 状态栏高度
    let btnInfo = uni.getMenuButtonBoundingClientRect();	// 按钮信息
    this.viewHeight = btnInfo.height + (btnInfo.top - this.statusBarHeight) * 2
  },
  onShow() {
    this.getAdvertisingList();
    this.getMessageList();
  },

}
</script>
<style lang="scss" scoped>
  .title-view {
    position: absolute;
    display: flex;
    top: 0;
    width: 100vw;
    z-index: 999;
    .title-box{
      display: flex;
      align-items: center;
      margin: 11rpx 0 8rpx 30rpx;
      padding: 10rpx 30rpx;
      width: 180rpx;
      border-radius: 50rpx;
      background-color: rgba(34,34,34,0.2);
      gap: 20rpx;
    }
    .title-text {
      position: absolute;
      width: 100vw;
      color: white;
      text-align: center;
      font-size: 30rpx;
    }

    .title-back,.title-home {
      z-index: 99;
      width: 40rpx;
      height: 40rpx;
      background-repeat: no-repeat;
      background-position: center;
      background-size: 100%;
    }
    .title-back {
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/7oz5porcbg3d9lf3xicw.png");
    }
    .title-home {
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/87zdbwm38w90512ov5iv.png");
    }
    .title-line {
      width: 2rpx;
      height: 40rpx;
      background-color: rgba(236,236,236,1);
    }

  }
  // 轮播
  .banner-swiper-box {
    position: relative;
    margin-bottom: 40rpx;
    .menu-category-dots {
      display: flex;
      position: absolute;
      bottom: -15rpx;
      justify-content: center;
      width: 750rpx;

      .category-dot {
        width: 8rpx;
        height: 8rpx;
        background: #d9ddde;
        margin-right: 8rpx;
      }

      .category-dot-active {
        width: 34rpx;
        height: 8rpx;
        background: white;
        border-radius: 4rpx;
        margin-right: 8rpx;
      }
    }

    .banner-carousel {
      width: 100%;
      height: 440rpx;

      .carousel-item {
        overflow: hidden;
        margin: auto;
        display: flex;

        .swiper-image {
          width: 100%;
          height: 440rpx;
          margin: auto;
        }

        .image-size {
          width: 100%;
          height: 440rpx;
        }
      }
    }

    .banner-size {
      width: 100%;
      height: 440rpx;
    }
  }
  // 列表
  .message-list-box {
    width: 750rpx;
    .message-card {
      margin: 0 0 35rpx 15rpx;
      width: 720rpx;
      height: 370rpx;
      border-radius: 30rpx;
      background-color: #fff;
      .item-img {
        width: 720rpx;
        height: 290rpx;
        border-radius: 30rpx 30rpx 0 0;
      }
      .item-title-box {
        padding: 0 30rpx 10rpx;
        height: 80rpx;
        display: flex;
        align-items: center;
      }
      .item-title {
        color: rgba(16,16,16,1);
        font-size: 24rpx;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-line-clamp: 2;
        -webkit-box-orient: vertical;
      }
    }
  }
</style>

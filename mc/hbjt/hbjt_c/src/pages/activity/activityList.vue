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
    <view class="title-box" v-if="messageList.length > 0">
      会员专享
    </view>
    <!-- 列表 -->
    <view  v-if="messageList.length > 0" class="message-list-box">
      <view  class="message-card" v-for="(item,index) in messageList" :key="index" @tap="item.activityStatus == 2 ? toPage(item,item.infoLink):showToast()">
        <image class="item-img" :src="item.infoCover" mode="scaleToFill"></image>
        <view :class="item.activityStatus == 2 ? 'in-progress-tips' : 'ended-tips'"> {{ item.activityStatus == 2 ? '进行中' : '已结束'}}</view>
        <view class="item-title-box">
          <view style="width: 70%">
            <view class="item-title">{{ item.infoName }}</view>
            <view class="item-time">{{ item.startTime ? formatTime(item.startTime):'' }}-{{ item.endTime ? formatTime(item.endTime) : '长期' }}</view>
            <!-- <view class="item-time">{{ item.startTime }}-{{ item.endTime ? item.endTime : '长期' }}</view> -->
          </view>
          <view :class="item.activityStatus == 2 ? 'item-btn' : 'item-btn-disabled'">
            查看详情
          </view>
        </view>
      </view>
    </view>
    <no-more :total="total" :pageNum="pageParams.pageNum" :pageSize="pageParams.pageSize" />
  </view>
</template>
<script>
import {
  adAddLog,
  getActivityList,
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
    showToast() {
      uni.showToast({
        title: '该活动已经结束了哦~',
        icon: 'none',
        duration:1500
      })
    },
    formatTime(v){
      return v.replaceAll('-','.').split(' ')[0]
    },
    toPage (item,url) {
      if (item && item.jumpType == '2') {
        uni.navigateToMiniProgram({
          appId: item.appId,
          path: item.appPath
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
        putType: '105',
        putTargetId: '105'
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
        channelCode: '3',
        pageNum: this.pageParams.pageNum,
        pageSize:this.pageParams.pageSize,
      };
      getActivityList(data).then(res => {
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
      margin: 11rpx 0 0 30rpx;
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
      height: 730rpx;

      .carousel-item {
        overflow: hidden;
        margin: auto;
        display: flex;

        .swiper-image {
          width: 100%;
          height: 730rpx;
          margin: auto;
        }

        .image-size {
          width: 100%;
          height: 730rpx;
        }
      }
    }

    .banner-size {
      width: 100%;
      height: 730rpx;
    }
  }
  .title-box {
    margin-left: 42rpx;
    font-size: 32rpx;
    height: 78rpx;
    line-height: 78rpx;
    font-weight: 600;
  }
  // 列表
  .message-list-box {
    width: 750rpx;
    .message-card {
      position: relative;
      margin-bottom: 35rpx;
      width: 750rpx;
      height: 480rpx;
      background-color: rgba(255,255,255,1);
      box-shadow: 0rpx 4rpx 12rpx 0rpx rgba(0,0,0,0.4);
      .item-img {
        width: 750rpx;
        height: 350rpx;
      }
      .item-title-box {
        padding: 28rpx 45rpx 10rpx;
        display: flex;
        align-items: center;
        justify-content: space-between;
      }
      .item-title {
        color: rgba(0,0,0,1);
        font-size: 28rpx;
        font-weight: 600;
        white-space: nowrap; /* 防止文字换行 */
        overflow: hidden; /* 隐藏溢出部分 */
        text-overflow: ellipsis; /* 显示省略号 */
      }
      .item-time {
        color: rgba(0,0,0,1);
        font-size: 28rpx;
        // font-size: 24rpx;
        white-space: nowrap;
      }
      .item-btn,.item-btn-disabled {
        width: 144rpx;
        height: 54rpx;
        line-height: 54rpx;
        border-radius: 8rpx;
        font-size: 24rpx;
        text-align: center;
      }
      .item-btn {
        background-color: rgba(255,206,0,1);
        color: rgba(255,255,255,1);
      }
      .item-btn-disabled,.ended-tips {
        background-color: rgba(167,167,167,1);
        color: rgba(255,255,255,1);
      }
    }
    .in-progress-tips,.ended-tips {
      position: absolute;
      top: 0;
      left: 0;
      width: 122rpx;
      height: 54rpx;
      line-height: 54rpx;
      border-radius: 8rpx;
      font-size: 24rpx;
      text-align: center;
    }
    .in-progress-tips {
      background-color: rgba(78,144,89,1);
      color: rgba(255,255,255,1);
    }
  }
</style>

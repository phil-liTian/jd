<template>
  <view class="information-body">


    <view class="information-body-scroll">


      <scroll-view class="information-list" :scroll-y="true" @scrolltolower="listScrollLower">
        <view class="view-top">
          <!-- <image class="btn-img" v-for="item in btnList" :key="item.url" :src="item.img" @tap="toPage(item)"/> -->
          <image class="btn-img" src="https://jtminio.chudaoyi.com/hbjt-prod/lm573q4m7jjdc6rv0yje.png" mode="widthFix"/>
        </view>
        <view class="view-title-box">
          <view class="view-title">
            <view class="view-container">
              <image class="icon-img" src="https://jtminio.chudaoyi.com/hbjt-prod/zqals30739horjh69qu1.png"/>
              <text class="text">失物认领</text>
            </view>
            <view class="view-container view-right" @tap="toFound">
              <image class="icon-img2 icon-right"
                     src="https://jtminio.chudaoyi.com/hbjt-prod/w8dd9m5r9wfpnxxypzgc.png"/>
              <text class="text">寻物发布</text>
            </view>
          </view>
        </view>

        <block v-if="informationList.length > 0">
          <view class="information-container">
            <view class="information-list-detail"
                  v-for="item in informationList" :key="item.id"
                  @tap="goDetailPage(item)">
              <view>
                <image class="list-detail-image" :src="item.img"></image>
              </view>
              <view class="list-detail-info">
                <view class="info-title">{{ item.tittle }}</view>
                <view class="info-date">
                  <text class="time">{{ item.createTime.substring(0, 10) }}</text>
                  <text class="claim-icon">认领</text>
                </view>
              </view>
            </view>
          </view>
        </block>
        <no-more :total="total" :pageNum="pageParams.pageNum" :pageSize="pageParams.pageSize"/>

      </scroll-view>

    </view>


  </view>

</template>

<script>
import {lostFoundSelect} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      pageParams: {
        status: '1',
        pageNum: 1,
        pageSize: 10
      },
      needRefresh: true,
      informationList: [],
      total: 0,

      // btnList: [
      //   {
      //     img: 'https://jtminio.chudaoyi.com/hbjt-prod/o2drsikzu5197qlmkahw.png',
      //     url: ""
      //   },
      //   {
      //     img: 'https://jtminio.chudaoyi.com/hbjt-prod/fzr0q2kzzktn9xbfhpxg.png',
      //     url: '/pages/myPage/helpHotline'
      //   },
      //   {
      //     img: 'https://jtminio.chudaoyi.com/hbjt-prod/j7yzxja6w27d4r115h2a.png',
      //     url: '/pages/myPage/claim'
      //   }
      // ]
    }
  },
  methods: {
    getList(type) {
      if (this.pageParams.pageNum === 1) {
        uni.showLoading();
      }
      const _this = this;
      let param = {
        ...this.pageParams,
      };

      lostFoundSelect(param).then((res) => {
        this.total = res.data.total;
        if (res.data.records.length > 0) {
          if (type === 1) {
            _this.informationList = [..._this.informationList, ...res.data.records];
          } else {
            _this.informationList = res.data.records;
          }
        } else {
          this.pageParams.pageNum--;
          if (type !== 1) {
            _this.informationList = [];
          }
        }
      }).finally(() => {
        uni.hideLoading();
      })
    },

    goDetailPage(item) {
      this.needRefresh = false;
      uni.navigateTo({
        url: `/pages/myPage/lostAndFoundDetail?info=${encodeURIComponent(JSON.stringify(item))}`
      })
    },

    toPage(item) {
      if (!item.url) return
      uni.navigateTo({
        url: item.url
      })
    },

    toFound() {
      uni.navigateTo({
        url: '/pages/myPage/lostAndFound'
      })
    },
    listScrollLower() {
      if (this.pageParams.pageNum * this.pageParams.pageSize < this.total) {
        this.pageParams.pageNum++;
        this.getList(1)
      }
    },
  },

  async onLoad() {
    this.pageParams.pageNum = 1;
    this.getList();
  },
  async onShow() {

  },


}
</script>

<style lang="scss" scoped>
.information-body {
  height: 100vh;
  overflow: hidden;

  //水平居中
  .center-horizontally {
    display: flex;
    align-items: center;
  }

  //垂直居中
  .centre-horizontal {
    display: flex;
    flex-direction: column;
    align-items: center;
  }

  //水平垂直居中
  .center-all {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  //底部对齐
  .bottom-align {
    display: flex;
    align-items: baseline;
  }

  .none-content {
    width: 100vw;
    height: 70vh;
  }

  .information-body-scroll {
    width: 100vw;
    //padding: 0 50rpx;
    .view-title-box {
      position: sticky;
      z-index: 999;
      top: 0;
      padding-left: 44rpx;
      padding-right: 44rpx;
    }

    .view-title {
      width: 100%;
      background-color: #FFFFFF;
      display: flex;
      justify-content: space-around;
      align-items: center;
      padding: 20rpx 44rpx;
      padding-right: 56rpx;
      box-shadow: 2rpx 5rpx 8rpx 5rpx rgba(0, 0, 0, 0.3);
      margin-bottom: 60rpx;

      .view-container {
        width: 50%;
        height: 80%;
        display: flex;
        align-items: center;
        justify-content: flex-start;

        .text {
          color: #415058;
          font-size: 32rpx;
        }

        &.view-right {
          justify-content: flex-end;

          .icon-right {
            width: 27rpx;
            height: 34rpx;
          }
        }

        .icon-img {
          width: 27rpx !important;
          height: 24rpx !important;
          margin-right: 20rpx;
        }

        .icon-img2 {
          width: 16rpx !important;
          height: 24rpx !important;
          margin-right: 20rpx;
        }
      }
    }

    .information-list {
      // height: calc(100vh - 324rpx);
      height: calc(100vh - 10rpx);
      // padding-bottom: constant(safe-area-inset-bottom);
      // padding-bottom: env(safe-area-inset-bottom);

      .information-container {
        padding: 0 50rpx;
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(300rpx, 1fr));
        gap: 30rpx 48rpx; /* 上下间隔为 30px，左右间隔为 10px */
      }

      .information-list-detail {
        // width: 690rpx;
        // height: 140rpx;
        // padding: 20rpx 20rpx 0;

        .list-detail-image {
          width: 290rpx;
          height: 290rpx;
          border-radius: 20rpx;
          background: #999999;
        }

        .list-detail-info {
          // height: 110rpx;
          margin: 21rpx;
          font-weight: bold;
          display: flex;
          flex-direction: column;
          justify-content: space-between;

          .info-title {
            //text-align: center;
            font-size: 26rpx;
            max-width: 430rpx;
            overflow: hidden;
            text-overflow: ellipsis;
            display: -webkit-box;
            word-break: break-all;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            //margin-bottom: 10rpx;
            min-height: 80rpx;
          }

          .info-date {
            //text-align: center;
            font-size: 26rpx;
            color: #999999;
            display: flex;
            align-items: center;
            gap: 20rpx;
          }

          .claim-icon {
            background-color: #f7bb00;
            color: #FFFFFF;
            padding: 6rpx 20rpx;
            border-radius: 10rpx;
            //margin-left: 10rpx;
          }

        }
      }
    }
  }

  .view-top {
    display: flex;
    justify-content: space-between;
    padding: 30rpx;

    .btn-img {
      width: 700rpx;
      // height: 180rpx;
    }
  }


}
</style>

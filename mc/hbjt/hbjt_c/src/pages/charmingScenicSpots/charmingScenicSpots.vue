<script>
import {getScenicSpotInformationList} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      loadMoreStatus: 'more',
      pageParams: {
        pageNum: 1,
        pageSize: 20
      },
      total: 0,
      list: []
    }
  },
  methods: {
    getData(isRefresh = false) {
      uni.showLoading();
      getScenicSpotInformationList({
        pageNum: this.pageParams.pageNum,
        pageSize: this.pageParams.pageSize,
        channelCode: '7'
      }).then(res => {
        this.total = res.data.total;
        if (isRefresh) {
          this.list = res?.data?.records ?? [];
        } else {
          this.list = [...this.list, ...(res?.data?.records ?? [])];
        }
        if (this.list.length === this.total) {
          this.loadMoreStatus = 'noMore'
        } else {
          this.loadMoreStatus = 'more'
        }
      }).finally(() => {
        uni.stopPullDownRefresh()
        uni.hideLoading();
      })
    },
    goDetailPage(item) {
      if (item.infoType === '0') {
        uni.navigateTo({
          url: `/pages/charmingScenicSpots/charmingScenicSpotsDetail?info=${encodeURIComponent(JSON.stringify(item))}`
        })
      }
      if (item.infoType === '1') {
        if (item.infoLink.substring(0, 5) === 'https') {
          uni.navigateTo({
            url: `/pages/myPage/webPage?url=${encodeURIComponent(item.infoLink)}&pageFrom=informationList&infoName=${encodeURIComponent(item.infoName)}&imageUrl=${encodeURIComponent(item.infoCover)}`
          })
        } else {
          uni.navigateTo({
            url: item.infoLink,
          })
        }
      }
    },
  },
  created() {
    this.getData()
  },
  // 上拉加载
  onReachBottom() {
    if (this.loadMoreStatus === 'noMore') {
      return;
    }
    this.pageParams.pageNum++;
    this.getData()
  },
  // 下拉刷新
  onPullDownRefresh() {
    this.pageParams.pageNum = 1;
    this.getData(true)
  },
}
</script>

<template>
  <view class="charming-scenic-spots">
    <view class="nav-box">
      <view class="nav-container">
        <view class="nav-item">
          <view>魅力景区</view>
        </view>
        <view class="line"/>
      </view>
    </view>
    <view class="container">
      <view @click="goDetailPage(item)" class="item" v-for="(item) in list" :key="item.id">
        <image class="item-image" :src="item.infoCover"/>
        <view class="content">
          <text class="hide hide-one title">
            {{ item.infoName }}
          </text>
          <text class="hide hide-two subheading">
            {{ item.infoOverview }}
          </text>
          <view class="position">
            <image class="position-image" src="https://jtminio.chudaoyi.com/hbjt-prod/852h51rx6cmaunhxfjlz.png"/>
            <text>{{ item.cityName }}</text>
          </view>
        </view>
      </view>
      <no-more
          :total="total"
          :pageNum="pageParams.pageNum"
          :pageSize="pageParams.pageSize"
      />
    </view>
  </view>
</template>

<style scoped lang="scss">
.charming-scenic-spots {
  background-color: #f2f2f2;
  height: 100%;

  .nav-box {
    background-color: #f2f2f2;
    position: fixed;
    z-index: 999;
    width: 100%;

    .nav-container {
      padding-left: 40rpx;
      padding-right: 40rpx;

      .line {
        width: 100%;
        margin-top: 12rpx;
        margin-bottom: 41rpx;
        background-color: #BBBBBB;
        height: 2rpx;
      }

      .nav-item {
        display: flex;
        align-items: center;
        justify-content: center;
        padding-left: 70rpx;
        padding-right: 70rpx;
        font-size: 28rpx;
        font-weight: bold;

        .noActive {
          color: rgba(153, 153, 153, 1);
        }
      }
    }
  }

  .container {
    padding: 93rpx 52rpx 52rpx;

    .item {
      width: 100%;
      height: fit-content;
      border-radius: 30rpx;
      background-color: rgba(255, 255, 255, 1);
      box-shadow: 0 4rpx 4rpx 0 rgba(163, 163, 163, 0.4);
      margin-bottom: 41rpx;

      .item-image {
        height: 220rpx;
        width: 100%;
        border-top-left-radius: 30rpx;
        border-top-right-radius: 30rpx;
      }

      .content {
        padding: 18rpx 35rpx 19rpx;

        .hide {
          overflow: hidden; /* 隐藏超出部分 */
          text-overflow: ellipsis; /* 显示省略号 */
          display: -webkit-box; /* 使用WebKit的box模型 */
          -webkit-box-orient: vertical; /* 设置box的方向为垂直 */
        }

        .hide-one {
          -webkit-line-clamp: 1; /* 设置最多显示1行 */
        }

        .hide-two {
          -webkit-line-clamp: 2; /* 设置最多显示2行 */
        }

        .title {
          color: rgba(0, 0, 0, 1);
          font-size: 32rpx;
          font-weight: bold;
        }

        .subheading {
          padding-top: 8rpx;
          color: rgba(117, 116, 116, 1);
          font-size: 24rpx;
        }

        .position {
          display: flex;
          align-items: center;
          padding-top: 26rpx;
          color: rgba(117, 116, 116, 1);
          font-size: 24rpx;

          .position-image {
            width: 28rpx;
            height: 26rpx;
          }
        }
      }
    }
  }
}
</style>

<template>
  <view class="page-point-list">
    <view class="header-container">
      <view class="title">总积分</view>
      <view class="point-info">
        <view class="point-num">
          <text class="num">{{ pointNum }}</text>
          <text>积分</text>
        </view>
        <view class="point-img">
          <image src="https://jtminio.chudaoyi.com/hbjt-prod/3pk53ah7vlnv0bljzz7u.png" mode="widthFix"></image>
        </view>
      </view>
    </view>

    <view class="content-title">
      积分信息
    </view>

    <view class="list-container">
      <view class="point-item" v-for="item in pointList" :key="item.scoreRecordID">
        <view class="point-item-left">
          <view class="desc">{{ item.desc }}</view>
          <view class="time">{{ formatTime(item.scoreTime) }}</view>
        </view>
        <view class="point-item-right">
          <view class="score" :class="{'green': item.score > 0, 'red': item.score < 0}">
            {{ item.score > 0 ? '+' + item.score : item.score }}
          </view>
          <view class="type">{{ item.scoreType }}</view>
        </view>
      </view>
    </view>
    <point-no-more :type="type"/>
  </view>
</template>
<script>
import {getMemberScoreDetail} from "@/common/requestUtil/api";
import PointNoMore from "@/pages/myPage/pointNoMore.vue";
import dayjs from "@/uni_modules/uv-ui-tools/libs/util/dayjs";

export default {
  components: {PointNoMore},
  data() {
    return {
      pageParams: {
        pageNum: 1,
        pageSize: 10
      },
      currentSize: 0,
      pointNum: 0,
      pointList: [],
      type: 'empty'
    }
  },
  methods: {
    getList(type) {
      if (this.pageParams.pageNum === 1) {
        uni.showLoading();
      }
      const _this = this;
      getMemberScoreDetail({
        mobile: uni.getStorageSync('userInfo')?.mobile,
        pageNum: this.pageParams.pageNum,
        pageSize: this.pageParams.pageSize,
      }).then((res) => {
        if (res.errno == 0) {
          _this.pointNum = res.data.curScore;
          if (res.data.scoreDetailModel.length > 0) {
            if (type === 1) {
              _this.pointList = [..._this.pointList, ...res.data.scoreDetailModel];
            } else {
              _this.pointList = res.data.scoreDetailModel;
            }
          } else {
            this.pageParams.pageNum--;
            if (type !== 1) {
              _this.pointList = [];
            }
          }
          _this.currentSize = res.data.scoreDetailModel.length;
          if (this.pointList.length === 0) {
            this.type = 'empty'
          } else {
            if (res?.data?.scoreDetailModel?.length === 0) {
              this.type = 'noMore'
            } else {
              this.type = 'more'
            }
          }
        }
      }).finally(() => {
        uni.hideLoading();
      })
    },
    formatTime(time) {
      return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
    }
  },

  async onLoad() {
    this.pageParams.pageNum = 1;
    this.getList();
  },
  async onShow() {

  },

  onReachBottom() {
    console.log(this.pageParams.pageSize, 'this.pageParams.pageSize')
    console.log(this.currentSize, 'this.currentSize')
    if (this.type === 'more') {
      this.pageParams.pageNum++;
      this.getList(1)
    }
  },

}
</script>

<style lang="scss" scoped>
.page-point-list {
  padding: 24rpx 50rpx 50rpx;

  .header-container {
    background-color: #FFFFFF;
    border-radius: 20rpx;
    //height: 330rpx;

    .title {
      font-size: 30rpx;
      color: #000000;
      padding: 54rpx 0 0 41rpx;
      font-weight: bold;
    }

    .point-info {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0 41rpx;

      .point-num {
        color: #ff9a01;

        .num {
          font-size: 56rpx;
          font-weight: 500;
          margin-right: 30rpx;
        }
      }

      .point-img {
        image {
          width: 218rpx;
        }
      }
    }
  }

  .content-title {
    margin: 12rpx 0 12rpx 22rpx;
    font-size: 28rpx;
    color: #000000;
  }

  .list-container {
    .point-item {
      background-color: #FFFFFF;
      border-radius: 10rpx;
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 30rpx;
      margin-bottom: 20rpx;

      .point-item-left {
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        align-items: flex-start;

        .desc {
          font-size: 24rpx;
          color: #000000;
          //font-weight: 500;
          margin-bottom: 10rpx;
        }

        .time {
          font-size: 24rpx;
          color: #b6b6b6;
        }
      }

      .point-item-right {
        // 文字右对齐
        text-align: right;

        .score {
          font-size: 28rpx;
          margin-bottom: 10rpx;

          &.green {
            color: #06b41a;
          }

          &.red {
            color: #ff5803;
          }
        }

        .type {
          font-size: 24rpx;
          color: #b6b6b6;
        }
      }
    }
  }

}
</style>

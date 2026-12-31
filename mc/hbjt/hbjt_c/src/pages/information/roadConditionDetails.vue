<script>
import {getHighwayConditionsList} from "@/common/requestUtil/api";
import InfoText from "@/pages/information/infoText.vue";

export default {
  components: {InfoText},
  data() {
    return {
      loadMoreStatus: 'more',
      pageParams: {
        pageNum: 1,
        pageSize: 20
      },
      total: 0,
      list: [],
      tabLists: [
        {
          tabName: "路况头条",
          channelCode: 1,
          tabIcon: 'https://jtminio.chudaoyi.com/hbjt-prod/yryyugcjru1jvx28br08.png'
        },
        {
          tabName: "重点关注",
          channelCode: 2,
          tabIcon: 'https://jtminio.chudaoyi.com/hbjt-prod/5iud31jqduf7xsyvngp4.png'
        },
      ]
    };
  },
  methods: {
    getData(isRefresh = false) {
      uni.showLoading();
      getHighwayConditionsList({
        pageNum: this.pageParams.pageNum,
        pageSize: this.pageParams.pageSize,
        channelCode: '4'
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
    formatTime(val) {
      if (!val) {
        return ''
      } else {
        const date = new Date(val);
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}年${month}月${day}日`;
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
  <view>
    <view class="header-box">
      <view class="header">
        <view class="tab-box">
          <view v-for="tab in tabLists" :key="tab.channelCode" class="tab-item">
            <image class="tab-icon" :src="tab.tabIcon"></image>
            <text class="tab-item-title">
              {{ tab.tabName }}
            </text>
          </view>
        </view>
      </view>
    </view>
    <view :style="{paddingTop: 114  + 'rpx',background: '#f2f2f2'}">
      <view class="container">
        <view class="container-item" v-for="(item) in list" :key="item.id">
          <view class="container-item-box">
            <view class="container-item-box-header">
              <view class="left">
                <image class="left-image" src="https://jtminio.chudaoyi.com/hbjt-prod/i84ilbcf1ddtc61mfrr4.png"/>
                <text class="left-text">
                  {{ item.infoName }}
                </text>
              </view>
              <view class="right">{{ item.releaseTime }}</view>
            </view>
            <info-text :text="item.infoContent"/>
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

.header-box {
  width: 100%;
  position: fixed;
  z-index: 999;

  .header {
    padding-left: 54rpx;
    padding-right: 58rpx;
    padding-bottom: 13rpx;
    background-color: rgba(255, 255, 255, 1);

    .tab-box {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding-left: 40rpx;
      padding-right: 40rpx;

      .tab-item {
        display: flex;
        align-items: center;
        gap: 20rpx;
        height: 74rpx;

        .tab-icon {
          width: 20rpx;
          height: 23rpx;
        }
      }
    }
  }
}

.container {
  margin-left: 45rpx;
  margin-right: 45rpx;

  .container-item {
    margin-bottom: 45rpx;
    border-radius: 32rpx;
    background-color: rgba(255, 255, 255, 1);

    .container-item-box {
      box-shadow: 0 2rpx 8rpx 0 rgba(0, 0, 0, 0.3);
      padding: 26rpx 46rpx 30rpx 34rpx;
      border-radius: 20rpx;

      .container-item-box-header {
        width: 100%;
        display: flex;
        align-items: center;
        justify-content: space-between;
        word-break: break-all;
        //gap: 20rpx;

        .left {
          display: flex;
          align-items: center;
          column-gap: 12rpx;
          //width: 50%;

          .left-image {
            width: 34rpx;
            height: 34rpx;
            flex-shrink: 0;
          }

          .left-text {
            color: rgba(0, 0, 0, 1);
            font-size: 32rpx;
            font-weight: bold;
            white-space: nowrap; /* 防止文字换行 */
            overflow: hidden; /* 隐藏溢出部分 */
            text-overflow: ellipsis; /* 显示省略号 */
          }
        }

        .right {
          width: 50%;
          color: rgba(0, 0, 0, 1);
          font-size: 20rpx;
          text-align: right;
        }
      }
    }
  }
}
</style>

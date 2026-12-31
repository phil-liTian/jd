<template>
  <view class="information-list centre-horizontal">
    <block v-if="informationList.length > 0">
      <view class="information-list-detail center-horizontally"
            v-for="item in informationList"
            @tap="goDetailPage(item)"
            :key="item.id">
        <image class="list-detail-image" :src="item.infoCover"></image>
        <view class="list-detail-info">
          <view class="info-title">{{ item.infoName }}</view>
          <view class="info-date">{{ item.releaseTime.substring(0, 10) }}</view>
        </view>
      </view>
    </block>
    <no-more :total="total" :pageNum="pageParams.pageNum" :pageSize="pageParams.pageSize" />

  </view>
</template>

<script>
import {getInformationList} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      informationList: [],
      ids: [],
      pageParams: {
        pageNum: 1,
        pageSize: 10
      },
      total: 0,

    }
  },

  methods: {
    getList(type) {
      const _this = this;
      let param = {
        channelCode: '',
        ids: this.ids,
        ...this.pageParams,
        currentCityCode: ''
      };

      getInformationList(param).then((res) => {
        _this.total = res.data.total;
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
      })
    },
    goDetailPage(item) {
      if (item.infoType === '0') {
        uni.navigateTo({
          url: `/pages/information/informationDetail?id=${item.id}`
        })
      } else {
        if (item.infoLink.substring(0, 5) === 'https') {
          uni.navigateTo({
            url: `/pages/myPage/webPage?url=${encodeURIComponent(item.infoLink)}&pageFrom=informationList&infoName=${encodeURIComponent(item.infoName)}`
          })
        } else {
          uni.navigateTo({
            url: item.infoLink,
          })
        }
      }

    },
  },

  onLoad(options) {
    console.log()
    this.ids = JSON.parse(options.ids)
    this.getList();
  },
  onReachBottom() {
    this.pageParams.pageNum++;
    this.getList(1);
  },
}
</script>

<style lang="scss" scoped>

.centre-horizontal {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.information-list {
  margin-top: 20rpx;

  .information-list-detail {
    width: 710rpx;
    height: 180rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    padding: 30rpx 46rpx 30rpx 30rpx;
    margin-bottom: 20rpx;
    display: flex;

    .list-detail-image {
      width: 200rpx;
      height: 120rpx;
      border-radius: 10rpx;
      background: #999999;
    }

    .list-detail-info {
      height: 120rpx;
      margin-left: 21rpx;
      display: flex;
      flex-direction: column;
      justify-content: space-between;

      .info-title {
        max-width: 413rpx;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        word-break: break-all;
        -webkit-line-clamp: 2;
        -webkit-box-orient: vertical;
      }

      .info-date {
        font-size: 22rpx;
        color: #666666;
      }

    }
  }
}

</style>

<template>
  <view class="search-detail-body">
    <view class="search-heard">
      <view class="heard-find-input">
        <view class="input-icon"></view>
        <input
            :maxlength="30"
            :confirm-type="'search'"
            type="text"
            @confirm="findService"
            @input="nicknameInput"
            v-model="serviceArea" placeholder="输入服务区名称/服务名称">
        <view @click="clearInput" v-if="serviceArea.length > 0" class="input-clear-body">
          <image src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/rzgi6fr35fpjhi83auz0.png"
                 class="input-clear"></image>
        </view>
      </view>
    </view>
    <scroll-view class="search-detail-scroll"
                 @scrolltolower="listScrollLower"
                 scroll-y="true">
      <view class="service-area-list">
        <view v-if="serviceListAll.length > 0" class="service-item" v-for="(item,index) in serviceListAll" :key="index"
              @tap="selectService({serviceTypeId:''},item)">

          <view class="item-top">
            <image class="service-img" :src="item.mainPic?item.mainPic:serviceAreaImg"></image>
            <view class="service-info">
              <view class="service-info-title">
                <view class="service-title">{{ item.serviceAreaName }}</view>
<!--                <view class="service-dir">（{{ item.serviceAreaWay }}）</view>-->
              </view>
              <view class="service-tag">
                <view class="tag-status"
                      :class="item.operatingStatus==0?'status-0':item.operatingStatus==1?'status-1':item.operatingStatus==2?'status-2':''"></view>
                <view :class="item.operatingStatus==1?'tag-open':'tag-close'">
                  {{ item.operatingStatus == 1 ? '开启' : '关闭' }}
                </view>
                <view class="tag-2 tag-wh" v-if="getTag(item.featureLabel,0)"></view>
                <view class="tag-3 tag-wh" v-if="getTag(item.featureLabel,1)"></view>
                <view class="tag-4 tag-wh" v-if="getTag(item.featureLabel,2)"></view>
              </view>
              <view class="service-g">{{ item.expresswayName }}
                <view class="service-distance">{{ (item.distance / 1000).toFixed(2) }} km</view>
              </view>
            </view>
            <view class="nav-icon" @tap.stop="openLoc(item)"></view>
          </view>
        </view>
        <no-more :total="total" :pageNum="typePageParams.pageNum" :pageSize="typePageParams.pageSize"/>

      </view>

    </scroll-view>
  </view>
</template>

<script>
import {serviceAreaList} from "@/common/requestUtil/api";

export default {
  name: "searchDetail",
  data() {
    return {
      locationLat: "", //当前定位纬度
      locationLng: "", //当前定位经度
      typeId: "", //服务分类id
      serviceArea: "", //服务区名称或服务名称
      cityCode: "", //城市编码
      typePageParams: {
        pageNum: 1,
        pageSize: 10,
      },//分类列表请求参数
      serviceListAll: [],
      total: 0,
      serviceAreaImg: this.$serviceAreaImg
    }
  },
  methods: {
    nicknameInput(event) {
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.serviceArea = value.replace(/\s+/g, '').replace(regStr, '');
          }
      )
    },
    //获取服务区列表
    async getServicePageList(type) {
      uni.showLoading();
      const _this = this;
      await serviceAreaList({
        locationLat: this.locationLat, //当前定位纬度
        locationLng: this.locationLng, //当前定位经度
        typeId: this.typeId, //服务分类id
        serviceArea: this.serviceArea, //服务区名称或服务名称
        cityCode: this.cityCode, //城市编码
        ...this.typePageParams
      }).then((res) => {
        if (res.errno === 0) {
          // _this.serviceIcons = res.data.serviceList;
          _this.total = res.data.total;
          if (res.data.records.length > 0) {
            _this.serviceListAll = res.data.records;
          } else {
            if (type === 1) {
              _this.serviceListAll = res.data.records;
            }
            _this.typePageParams.pageNum--;
          }

        }

      }).catch((res) => {

      }).finally(() => {
        uni.hideLoading();
      })
    },
    //触底加载
    listScrollLower() {
      this.typePageParams.pageNum++;
      this.getServicePageList();
    },
    selectService(item, serviceItem) {
      if (!this.$store.state.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
        return
      }
      uni.navigateTo({
        url: `/pages/serviceArea/serviceAreaDetail?serviceFlag=${item.serviceTypeId}&serviceAreaId=${serviceItem.id}`,
      })
    },
    //点击键盘完成按钮
    async findService() {
      this.typePageParams.pageNum = 1;
      await this.getServicePageList(1);
    },
    clearInput() {
      this.serviceArea = '';
      this.typePageParams.pageNum = 1;
      this.getServicePageList(1);
    },
    openLoc(item) {
      uni.openLocation({
        latitude: parseFloat(item.lat),
        longitude: parseFloat(item.lng),
        name: item.serviceAreaName,
        address: item.address,
        success: function () {
        }
      });
    },
    getTag(tag, type) {
      let flag = false
      if (tag && tag.indexOf('优惠') != -1 && type == 0) {
        flag = true
      }
      if (tag && tag.indexOf('娱乐') != -1 && type == 1) {
        flag = true
      }
      if (tag && tag.indexOf('休闲') != -1 && type == 2) {
        flag = true
      }
      return flag
    },
  },
  onLoad() {
    this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
    this.locationLng = uni.getStorageSync('longitude');
    this.getServicePageList();
  }
}
</script>

<style lang="scss" scoped>
.search-detail-body {

  .search-heard {
    width: 750rpx;
    height: 95rpx;
    padding: 20rpx 20rpx 15rpx;
    background: #FFFFFF;

    .heard-find-input {
      width: 710rpx;
      height: 60rpx;
      background: #F1F1F1;
      border-radius: 30rpx;
      padding: 17rpx 21rpx;
      display: flex;
      align-items: center;
      position: relative;

      .input-icon {
        position: relative;
        width: 26rpx;
        height: 26rpx;
        border: 3rpx solid #C5C5C5;
        border-radius: 50%;
      }

      .input-clear-body {
        z-index: 9999;
        position: absolute;
        width: 60rpx;
        height: 60rpx;
        display: flex;
        align-items: center;
        justify-content: flex-end;
        padding-right: 17rpx;
        top: 0;
        right: 0;

        .input-clear {
          width: 24rpx;
          height: 24rpx;
          background: #C5C5C5;
          border-radius: 50%;
        }
      }


      .input-icon:after {
        position: absolute;
        content: '';
        width: 7rpx;
        height: 7rpx;
        border: 2rpx solid #C5C5C5;
        border-radius: 2rpx;
        right: -7rpx;
        bottom: -7rpx;
        box-sizing: border-box;
      }

      input {
        margin-left: 20rpx;
        width: 615rpx;
      }
    }
  }

  .search-detail-scroll {
    width: 100vw;
    height: calc(100vh - 95rpx);

    .service-area-list {
      padding: 30rpx 20rpx;

      .service-item {
        background: #FFFFFF;
        border-radius: 20rpx;
        padding: 30rpx 30rpx 0;
        margin-bottom: 20rpx;

        .item-top {
          width: 100%;
          display: flex;
          position: relative;
          padding-bottom: 30rpx;

          .nav-icon {
            position: absolute;
            right: 0;
            top: 0;
            width: 60rpx;
            height: 60rpx;
            background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/d27nx5rajzsc1lfa1g0t.png");
            background-repeat: no-repeat;
            background-size: 100%;
          }

          .service-img {
            width: 140rpx;
            height: 140rpx;
            border-radius: 15rpx;
          }

          .service-info {
            margin-left: 24rpx;
            display: flex;
            flex-direction: column;
            justify-content: space-around;
            flex: 1;

            .service-info-title {
              display: flex;
              height: 32rpx;
              line-height: 32rpx;

              .service-title {
                font-size: 32rpx;
                font-weight: 700;
              }

              .service-dir {
                font-size: 26rpx;
                color: #666666;
              }
            }

            .service-tag {
              display: flex;
              align-items: center;

              .tag-2 {
                background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/h1s71q32nplztk7paw7x.png");
                background-repeat: no-repeat;
                background-size: 100%;
              }

              .tag-3 {
                background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/yd9uhgm6i7zmwkci2i7y.png");
                background-repeat: no-repeat;
                background-size: 100%;
              }

              .tag-4 {
                background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/m3xjqkn5f53jrrb8ndo8.png");
                background-repeat: no-repeat;
                background-size: 100%;
              }

              .tag-wh {
                width: 46rpx;
                height: 26rpx;
                margin-left: 10rpx;
              }
            }

            .service-g {
              color: #666666;
              font-size: 26rpx;
              display: flex;
              justify-content: space-between;
            }
          }
        }
      }

      .none-all-body {
        width: 100vw;
        height: 80vh;
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }

  }
}

</style>

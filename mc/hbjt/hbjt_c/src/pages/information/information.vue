<template>
  <view class="information-body">
    <view class="information-body-scroll"
          :scroll-top="scrollTop"
    >
      <ad-banner :putType="6" :putTargetId="6" ref="adBanner" id="banner"></ad-banner>
      <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
        <view v-for="(tab,index) in tabLists" :key="tab.channelCode" class="tab-item" :id="tab.channelCode"
              :data-current="index"
              @click="chooseTab(tab)">
          <text class="tab-item-title" :class="tabIndex === tab.channelCode ? 'tab-item-title-active' : ''">
            {{ tab.serviceName }}
          </text>
          <view :class="tabIndex === tab.channelCode ? 'line-view' : ''"></view>
        </view>
      </scroll-view>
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
        <no-more :total="total" :pageNum="pageParams.pageNum" :pageSize="pageParams.pageSize"/>

      </view>

    </view>
    <my-tabbar currentIndex="2" :num="num"></my-tabbar>

  </view>

</template>

<script>
import {allCityList, getInformationList, getCouponCount} from "@/common/requestUtil/api";
import QQMapWX from "@/common/utils/qqmap-wx-jssdk.min";

export default {
  data() {
    return {
      num: 0,
      qqmapsdk: null,
      key: getApp().globalData.KEY,
      sk: getApp().globalData.SK,
      tabLists: [
        {
          serviceName: '全部',
          channelCode: '',
        }, {
          serviceName: '出行常识',
          channelCode: '0',
        }, {
          serviceName: '本地资讯',
          channelCode: '1',
        }, {
          serviceName: '其他资讯',
          channelCode: '2'
        },
      ],
      tabIndex: '',
      pageParams: {
        pageNum: 1,
        pageSize: 10
      },
      needRefresh: true,
      informationList: [],
      city: [],
      currentCityCode: '',
      total: 0,
      scrollTop: 100,
      getAuthorityFlag: false
    }
  },
  methods: {

    chooseTab(item) {
      const _this = this;
      if (item.channelCode === '1') {
        this.getAuthority().then(res => {
          if (res) {
            _this.tabIndex = item.channelCode;
            _this.pageParams.pageNum = 1;
            _this.getList();
          }
        });
        return
      }
      this.tabIndex = item.channelCode;
      this.pageParams.pageNum = 1;
      this.getList();
    },
    getList(type) {
      if (this.pageParams.pageNum === 1) {
        uni.showLoading();
      }
      const _this = this;
      let param = {
        channelCode: this.tabIndex,
        ids: [],
        ...this.pageParams,
        currentCityCode: ''
      };
      if (_this.tabIndex === '1') {
        param.currentCityCode = _this.currentCityCode;
      }
      getInformationList(param).then((res) => {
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
    async getCityLsit() {
      const _this = this;
      await allCityList({}).then((res) => {
        if (res.errno === 0) {
          _this.city = res.data;
          let myCity = '';
          let cityName = uni.getStorageSync('localCity');
          if (cityName.lastIndexOf('市') === cityName.length - 1) {
            myCity = cityName.substring(0, cityName.lastIndexOf('市'))
          } else {
            myCity = cityName
          }
          let arr = _this.city.filter(item => {
            return item.cityName === myCity;
          })
          if (arr.length > 0) {
            _this.currentCityCode = arr[0].cityCode;
          } else {
            _this.currentCityCode = _this.city.filter(item => {
              return item.cityName === '武汉';
            })[0].cityCode;
          }
        }
      })
    },
    goDetailPage(item) {
      this.needRefresh = false;
      if (item.infoType === '0') {
        uni.navigateTo({
          url: `/pages/information/informationDetail?id=${item.id}`
        })
      } else {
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
    getAuthority() {
      const _this = this;
      return new Promise((resolve, reject) => {
        uni.getSetting({
          async success(res) {
            if (!res.authSetting['scope.userLocation']) {
              uni.showModal({
                title: '提示',
                content: '为了给您提供更好的服务，请在设置中授权位置信息',
                success: function (res) {
                  if (res.confirm) {
                    _this.getAuthorityFlag = true;
                    resolve(false);
                    uni.openSetting()
                  } else if (res.cancel) {
                    resolve(false);
                  }
                }
              });
            } else {
              resolve(true);
            }
          }
        })
      })
    },
    geocoder(latitude, longitude) {
      let that = this;
      that.qqmapsdk.reverseGeocoder({
        location: latitude + ',' + longitude || '',
        sig: that.sk,
        success: function (res) {
          if (res.result.ad_info.province == '湖北省') {
            that.cityName = res.result.ad_info.city
            that.longitude = longitude
            that.latitude = latitude
          } else {
            that.cityName = '武汉市'
          }
          uni.setStorageSync("localCity", that.cityName)
        },
        fail: function (error) {
        },
      })
    },
    checkcheck() {
      const _this = this;
      uni.getSetting({
        async success(res) {
          if (res.authSetting['scope.userLocation']) {
            uni.getLocation(
                {
                  type: 'gcj02',
                  success: res => {
                    uni.setStorageSync("longitude", res.longitude)
                    uni.setStorageSync("latitude", res.latitude)
                    _this.geocoder(res.latitude, res.longitude);
                  },
                  fail: res => {
                  }
                }
            )
          }
        }
      })
    },
    getCount() {
      getCouponCount().then(res => {
        this.num = res.data
      });
    },
  },

  async onLoad() {
    this.pageParams.pageNum = 1;
    await this.getCityLsit();
    this.getList();
  },
  async onShow() {
    this.$refs.adBanner.getList();
    if (this.$store.state.ifLogin) {
      this.getCount()
    }
    if (this.getAuthorityFlag) {
      this.qqmapsdk = new QQMapWX({
        key: this.key
      });
      this.checkcheck();
      this.getAuthorityFlag = false;
    }
  },
  onReachBottom() {
    if (this.pageParams.pageNum * this.pageParams.pageSize < this.total) {
      this.pageParams.pageNum++;
      // this.getServiceList(1);
      this.getList(1)
    }
  },
  watch: {
    couponNum(newVal, oldVal) {
      if (newVal) {
        this.getCount()
      }
    }
  },

  computed: {
    couponNum() {
      return this.$store.state.ifLogin
    }
  },

}
</script>

<style lang="scss" scoped>
.information-body {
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
    height: 100vh;

    .scroll-h {
      width: 710rpx;
      height: 60rpx;
      margin-top: 20rpx;
      flex-direction: row;
      white-space: nowrap;

      .tab-item {
        display: inline-block;
        flex-wrap: nowrap;
        width: 25%;
        text-align: center;
      }

      .tab-item-title {
        color: #666666;
        font-size: 26rpx;
        height: 56rpx;
        line-height: 56rpx;
        flex-wrap: nowrap;
        white-space: nowrap;
      }

      .tab-item-title-active {
        color: #131313;
        font-weight: 700;
        font-size: 30rpx;

      }

      .line-view {
        background: #3388ff;
        height: 4rpx;
        width: 28rpx;
        border-radius: 2rpx;
        margin: 0 auto;
      }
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
  }

}
</style>

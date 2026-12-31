<template>
  <view class="search-detail-body">

    <scroll-view class="search-detail-scroll"
                 @scrolltolower="listScrollLower"
                 scroll-y="true">
      <view class="service-area-list">
        <block v-if="serviceListAll.length > 0">
          <liu-swipe-action
              v-for="(item,index) in serviceListAll"
              :key="index"
              :ref="`swipeAction${index}`"
              :index="index"
              @clickItem="clickItem(item)"
              @changeBorder="changeFlagFun()"
          >
            <view class="service-item"
                  :class="index === nowIndex && changeFlag ?'service-item-change':''"
                  @tap="selectService({serviceTypeId:''},item)">
              <view class="item-top">
                <image class="service-img" :src="item.mainPic?item.mainPic:serviceAreaImg"></image>
                <view class="service-info">
                  <view class="service-info-title">
                    <view class="service-title">{{ item.serviceAreaName }}</view>
                    <!--                    <view class="service-dir">（{{ item.serviceAreaWay }}）</view>-->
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
          </liu-swipe-action>
        </block>
        <no-more :total="total" :pageNum="typePageParams.pageNum" :pageSize="typePageParams.pageSize"/>
        <view style="height: 10vh"></view>
      </view>


    </scroll-view>
  </view>
</template>

<script>
import {cancelCollect, listByType, serviceAreaList} from "@/common/requestUtil/api";
import liuSwipeAction from "@/components/liu-swipe-action/liu-swipe-action";

export default {
  name: "searchDetail",
  components: {
    liuSwipeAction
  },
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
      changeFlag: false,
      nowIndex: -1,
      total: 0,
      hasChange: false,
      serviceId: '',
      serviceAreaImg: this.$serviceAreaImg
    }
  },
  methods: {
    //获取服务区列表
    getServicePageList(type) {
      if (type === 1) {
        uni.showLoading();
      }
      this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
      this.locationLng = uni.getStorageSync('longitude');
      const _this = this;
      listByType({
        type: 0,
        locationLat: this.locationLat, //当前定位纬度
        locationLng: this.locationLng, //当前定位经度
        ...this.typePageParams
      }).then((res) => {
        if (res.errno === 0) {
          _this.total = res.data.total;
          // _this.serviceIcons = res.data.serviceList;
          if (res.data.records.length > 0) {
            if (type === 1) {
              _this.serviceListAll = res.data.records;
            } else {
              _this.serviceListAll = [..._this.serviceListAll, ...res.data.records];
            }
          } else {
            if (type === 1) {
              _this.serviceListAll = [];
            }
            _this.typePageParams.pageNum--;
          }
          this.serviceListAll.forEach((item, index) => {
            this.$refs['swipeAction' + index][0].reset()
          })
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
      this.serviceId = serviceItem.id;
      uni.navigateTo({
        url: `/pages/serviceArea/serviceAreaDetail?serviceFlag=${item.serviceTypeId}&serviceAreaId=${serviceItem.id}`,
      })
    },
    //点击键盘完成按钮
    async findService() {
      this.typePageParams.pageNum = 1;
      this.getServicePageList(1);
    },
    changeFlagFun(e) {
      this.changeFlag = e.flag;
      this.nowIndex = e.index;
      if (this.changeFlag) {
        this.serviceListAll.forEach((item, index) => {
          if (index !== e.index) {
            this.$refs['swipeAction' + index][0].reset()
          }
        })
      }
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
    clickItem(item) {
      console.log(item)
      const _this = this;
      uni.showModal({
        title: '提示',
        content: '是否取消收藏该服务区？',
        success: function (res) {
          if (res.confirm) {
            cancelCollect({collectionId: item.id}).then((res) => {
              if (res.errno === 0) {
                uni.showToast({
                  title: '已取消收藏',
                  duration: 2000,
                  icon: 'none'
                });
                _this.serviceListAll = _this.serviceListAll.filter((it, idx) => {
                  _this.$refs['swipeAction' + idx][0].reset()
                  return it.id !== item.id
                });
                _this.total = _this.serviceListAll.length;
                // _this.getServicePageList(1);
              }
            }).catch((res) => {
            })
          } else if (res.cancel) {
          }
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
    const _this = this;
    this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
    this.locationLng = uni.getStorageSync('longitude');
    this.getServicePageList(1);
    uni.$on('update', function (data) {
      _this.hasChange = data.value;
    })
  },
  onShow() {
    if (this.hasChange) {
      this.serviceListAll = this.serviceListAll.filter((it, idx) => {
        this.$refs['swipeAction' + idx][0].reset()
        return it.id != this.serviceId
      });
      this.total = this.serviceListAll.length;
    }

  }
}
</script>

<style lang="scss" scoped>
.search-detail-body {

  .search-detail-scroll {
    width: 100vw;
    height: 100vh;

    .service-area-list {
      padding-top: 20rpx;

      .search-detail-body-scroll {
        width: 710rpx;
        height: 200rpx;
        background: #FFFFFF;
        border-radius: 20rpx;
      }

      .service-item-change {
        border-radius: 20rpx 0 0 20rpx !important;
      }

      .service-item {
        background: #FFFFFF;
        border-radius: 20rpx;
        padding: 30rpx 30rpx 0;
        margin-bottom: 20rpx;
        width: 710rpx;
        height: 200rpx;

        .item-top {
          width: 100%;
          display: flex;
          position: relative;
          padding-bottom: 30rpx;

          .nav-icon {
            position: absolute;
            right: 0rpx;
            top: -10rpx;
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

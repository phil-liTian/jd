<template>
  <view class="diy-view">
    <ad-banner :putType="putType" :putTargetId="putTargetId" ref="adBanner"></ad-banner>

    <view class="title-view" v-if="informationList.length">
      <view class="title0">资讯</view>
      <view class="title1" @tap="checkAll">全部></view>
    </view>
    <view class="info-view">
      <view class="information-list-detail"
            v-for="item in informationList"
            @tap="goDetailPage(item)"
            :key="item.id">
        <image class="list-detail-image" :src="item.infoCover"></image>
        <view class="list-detail-info">
          <view class="info-title">{{ item.infoName }}</view>
          <view class="info-date">{{ item.releaseTime.substring(0, 10) }}</view>
        </view>
      </view>
    </view>

    <view class="service-area-view" v-if="passList.length">

      <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false" v-if="tabLists.length>0">
        <view v-for="(tab,index) in tabLists" :key="tab.sericveId" class="tab-item" :id="tab.sericveId"
              :data-current="index"
              @tap="chooseTab(index,tab.sericveId)">
          <text class="tab-item-title" :class="tabIndex===index ? 'tab-item-title-active' : ''">
            {{ tab.sericveName }}
          </text>
          <view :class="tabIndex===index ? 'line-view' : ''"></view>
        </view>
      </scroll-view>

      <view class="service-area-list">
        <view class="service-item" v-for="(item,index) in passList" :key="index"
              @tap="selectService(item)">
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

          <view class="item-bottom" v-if="item.serviceList&&item.serviceList.length>0">
            <view class="service-list-item" v-for="(item0,index0) in item.serviceList" :key="index0">
              <view class="img-view">
                <view class="tag-24h tag" v-if="item0.isAllDay==1"></view>
                <view class="tag-favour tag" v-if="item0.serviceTypeId==2&&item0.isPreferential==1"></view>
                <image class="service-img0" :src="serviceItemList[item0.serviceTypeId]"></image>
              </view>
              <view class="item0-title">
                <view>{{ item0.shopName }}</view>
                <view class="item0-title-desc">{{ item0.offerService }}</view>
              </view>
              <button class="buy-btn cu-btn" @tap.stop="toBuy(item0,item.serviceAreaWay)"
                      v-if="item0.isJump==1 &&(item0.serviceTypeId==2||item0.serviceTypeId==5)">
                去购买
              </button>
              <button class="buy-btn cu-btn" @tap.stop="toCharge()" v-if="item0.isJump==1 &&(item0.serviceTypeId==7)">
                去充电
              </button>
            </view>

          </view>

        </view>
      </view>


    </view>
    <no-more :total="total" :pageNum="pageNum" :pageSize="pageSize"/>


  </view>
</template>

<script>
import {
  getDiyPageInfo,
  getInformationList,
  getNearOrPassList,
  serviceArea_allServiceTypeList
} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      diyPageId: '',
      putType: '5',
      putTargetId: '',
      crowdList: [],
      informationList: [],

      currentCityCode: '',

      pageParams: {
        pageNum: 1,
        pageSize: 2
      },
      pageNum: 1,
      pageSize: 10,
      tabLists: [],
      allTab: [
        {
          sericveId: '',
          sericveName: "全部"
        }
      ],

      serviceItemList: {},
      tabIndex: 0,

      serviceAreaList: [],
      ids: [],
      typeId: '',
      passList: [],
      total: 0,
      serviceAreaImg: this.$serviceAreaImg
    }
  },


  onShow() {

  },

  async onLoad(options) {
    this.diyPageId = options.diyPageId
    this.putTargetId = options.diyPageId

    uni.setNavigationBarTitle({
      title: options.channelName
    });
    await this.getServiceIconList()
    await this.getDiyPageInfo()
    this.getInfoList()
    this.getPassList(true)
    this.$nextTick(function () {
          this.$refs.adBanner.getList()
        }
    )
  },

  methods: {
    async getDiyPageInfo(diyPageId) {
      uni.showLoading();

      const that = this;
      let param = {
        diyPageId: this.diyPageId,
      };
      await getDiyPageInfo(param).then((res) => {
        that.crowdList = res.data.crowdList
        that.tabLists = [...that.allTab, ...res.data.serviceList]
        uni.hideLoading();
      })
    },

    getInfoList(type) {
      if (!this.crowdList.length) return
      const that = this;
      let param = {
        channelCode: '',
        ids: that.crowdList,
        ...this.pageParams,
        currentCityCode: ''
      };

      getInformationList(param).then((res) => {
        that.informationList = res.data.records;
      })
    },

    getPassList(ifClean) {
      if (ifClean) {
        this.pageNum = 1
      }
      let that = this
      let data = {
        ids: this.ids,
        locationLat: wx.getStorageSync('latitude'),
        locationLng: wx.getStorageSync('longitude'),
        typeId: this.typeId,
        pageNum: this.pageNum,
        pageSize: this.pageSize
      };
      getNearOrPassList(data).then(res => {
        that.total = res.data.total;
        if (ifClean) {
          that.passList = res.data.records
        } else {
          that.passList = [...that.passList, ...res.data.records]
        }

      });
    },

    async getServiceIconList() {
      const _this = this;
      let tempList = []
      await serviceArea_allServiceTypeList({}).then(res => {
        if (res.errno === 0) {
          res.data.forEach(item => {
            tempList.push({
              id: item.id,
              iconUrl: item.iconUrl
            })
          })
          this.serviceItemList = this.arrTransferObj(tempList, 'id', 'iconUrl')
        }
      })
    },

    //数组转对象
    arrTransferObj(e, key, val) {
      return e.reduce((obj, item) => ((obj[item[key]] = item[val]), obj), {});
    },

    checkAll() {
      uni.navigateTo({
        url: `/pages/diyPage/diyInformationList?ids=${JSON.stringify(this.crowdList)}`,
      })
    },
    chooseTab(index, typeId) {
      this.tabIndex = index
      this.typeId = typeId
      this.getPassList(true)
    },
    selectService(serviceItem) {
      if (!this.$store.state.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
        return
      }
      uni.navigateTo({
        url: `/pages/serviceArea/serviceAreaDetail?serviceFlag=${this.typeId}&serviceAreaId=${serviceItem.id}`,
      })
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
    toBuy(item, serviceAreaWay) {
      if (!this.$store.state.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
      } else {
        uni.navigateTo({
          url: `/pages/shop/shopDetails?shopId=${item.id}&goodsType=${item.serviceTypeId}&shopName=${item.shopName}&serviceAreaName=${item.serviceAreaName}&serviceAreaWay=${serviceAreaWay}&tel=${item.phone}`
        })
      }
    },

    toCharge() {
      uni.navigateToMiniProgram({
        appId: 'wx215704b67d86b274',
        path: 'page_index/pages/station/detail?stationId=2'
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
            url: '/pages/myPage/webPage?url=' + encodeURIComponent(item.infoLink)
          })
        } else {
          uni.navigateTo({
            url: item.infoLink,
          })
        }
      }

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
  onReachBottom() {
    this.pageNum++;
    this.getPassList(false)
  },
}
</script>

<style lang="scss" scoped>

.title-view {
  width: 100%;
  display: flex;
  justify-content: space-between;
  padding: 0 20rpx;
  margin-top: 45rpx;
  align-items: center;

  .title0 {
    font-size: 36rpx;
    font-weight: bold;
  }

  .title1 {
    font-size: 24rpx;
    color: #3388ff;
  }
}

.info-view {
  margin: 30rpx 20rpx 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  background: #FFFFFF;
  border-radius: 20rpx;

  .information-list-detail {
    width: 650rpx;
    height: 180rpx;
    display: flex;
    align-items: center;
    border-bottom: #e9e9e9 solid 1rpx;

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

.service-area-view {
  padding: 0 20rpx 20rpx;

  .title {
    font-size: 36rpx;
    font-weight: 700;
  }

  .scroll-h {
    width: 710rpx;
    height: 60rpx;
    margin-top: 20rpx;
    flex-direction: row;
    white-space: nowrap;

    .tab-item {
      display: inline-block;
      flex-wrap: nowrap;
      min-width: 118rpx;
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

  .service-area-list {
    padding-top: 20rpx;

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

      .item-bottom {

        .service-list-item {
          height: 140rpx;
          border-top: 1rpx solid #e9e9e9;
          display: flex;
          align-items: center;
          position: relative;
          justify-content: space-between;

          .img-view {
            position: relative;

            .service-img0 {
              width: 80rpx;
              height: 80rpx;
            }

            .tag-24h {
              width: 36rpx;
              height: 22rpx;
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/bypv2v7g8nfgyagwec79.png");
            }

            .tag-favour {
              left: 57rpx;
              width: 30rpx;
              height: 30rpx;
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/pdf805zaho7zrha9bcui.png");
            }

            .tag {
              position: absolute;
              background-size: 100%;
              background-repeat: no-repeat;
              z-index: 100;
            }

          }


          .item0-title {
            margin-left: 20rpx;
            flex: 1;

            .item0-title-desc {
              padding-right: 5rpx;
              font-size: 22rpx;
              color: #666666;
            }
          }

          .buy-btn {
            width: 120rpx;
            height: 46rpx;
            padding: 0;
            font-size: 20rpx;
            background: #3388ff;
            color: white;
            border-radius: 10rpx;
          }
        }
      }

    }
  }

}


</style>

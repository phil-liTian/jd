<template>
  <view class="index-view" scroll="onPageScroll">
    <ad-banner :putType="putType" :putTargetId="putTargetId" ref="adBanner"></ad-banner>
    <view class="top-view" :style="{top:statusBarHeight+'px'}">
      <view class="city-view" :style="{height:viewHeight+'px'}">
        <image class="city-icon"
               src="https://jtminio.chudaoyi.com/hbjt-prod/34c2ht0uw5d46c1e24pc.png"></image>
        {{ cityName }}
      </view>
      <view class="search-view" @tap="goSelectPage">
        <view class="search-text">搜索服务区、收费站</view>

        <image class="search-icon" src="https://jtminio.chudaoyi.com/hbjt-prod/fn3fnd99tdbes2g9lx9z.png"></image>
      </view>
      <!--      <image v-if="ifVip" class="level-icon" src="https://jtminio.chudaoyi.com/hbjt-prod/79e56eh06rjriha8ih1i.png"></image>-->
    </view>

    <view class="title-view"
          :style="[{height:(statusBarHeight+viewHeight)+'px'},{paddingTop:statusBarHeight+'px'},{opacity:titleOpacity}]">
      <view class="title-text"
            :style="[{height:viewHeight+'px'},{'line-height':viewHeight+'px'}]">首页
      </view>
    </view>
    <view style="margin-top: -33rpx">
      <member-card ref="memberCard"/>
    </view>
    <view style="margin-top: 10rpx">
      <grid-swiper v-if="ifshow" type="0101" :list="list" @channelDetail="channelDetail"></grid-swiper>
    </view>
    <view style="margin-top: 30rpx;height:106rpx;">
      <headlines-swiper ref="headlinesSwiper"/>
    </view>
    <view>
      <waist-ad :putType="102" :putTargetId="102" ref="refWaistAd" />
    </view>
    <view style="margin: 35rpx 0 0 30rpx"><card-title title="交投专区" /></view>
    <view class="traffic-box">
      <view class="small-traffic-box" style="background-image: url('https://jtminio.chudaoyi.com/hbjt-prod/rs0jy76rn2nkxivdcqp7.png'); background-size: cover;" @tap="toPage('/pages/trafficPut/trafficPutCultureTourism')"><view class="text">交投文旅</view></view>
<!--      <view class="small-traffic-box" style="background-image: url('https://jtminio.chudaoyi.com/hbjt-prod/jkryj56xo5hufli8sw3f.png')" @tap="toPage('/pages/trafficPut/trafficPutRealEstateList')"><view class="text">产城开发</view></view>-->
    </view>


  <!--  <view class="route-view" v-if="ids.length==0">
      <view class="no-route" @tap="toRouteMap"></view>
    </view>

    <view class="map-search-view" v-else>
      <view class="point-view"/>
      <view class="input-view">
        <view class="from-view">
          <view class="from-view0">出发地</view>
          <view class="from-view1">{{ fromName }}</view>
        </view>
        <view class="from-view">
          <view class="from-view0">目的地</view>
          <view class="from-view1">{{ toName }}</view>
        </view>
      </view>
      <view class="edit-view" @tap="toRouteMap"/>
      <view class="del-route" @tap="delRoute"/>
    </view> -->
    <view style="margin: 35rpx 0 0 30rpx"><card-title :title="ids.length == 0 ? '附近服务区' : '途经服务区'"/></view>
    <view class="service-area-view">
      <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
        <view v-for="(tab,index) in tabLists" :key="tab.serviceName" class="tab-item" :id="tab.serviceName"
          :data-current="index"
          @tap="chooseTab(index,tab.typeId)"
        >
          <text class="tab-item-title" :class="tabIndex===index ? 'tab-item-title-active' : ''">
            {{ tab.serviceName }}{{ tab.listSize > 0 ? '(' + tab.listSize + ')' : '' }}
          </text>

         <view :class="tabIndex===index ? 'line-view' : ''"></view>
        </view>
      </scroll-view>

      <view class="service-area-list">
        <view class="service-item" v-for="(item,index) in passList" :key="index" @tap="selectService(item)">
          <view class="item-top">
            <image class="service-img" :src="item.mainPic?item.mainPic:serviceAreaImg"></image>
            <view class="service-info">
              <view class="service-info-title">
                <view class="service-title">{{ item.serviceAreaName }}</view>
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
      <view @tap="this.tipsText = '加载中...',loadMore()" v-if="pageNum * pageSize < total && total > 0">
        <view class="bottom-hint-no-more">
          <view class="hint-text">{{tipsText}}</view>
        </view>
      </view>
      <no-more :total="total" customClass="service-list-no-data" :pageNum="pageNum" :pageSize="pageSize"/>

    </view>

    <home-customer ref="homeCustomer" />

    <my-tabbar currentIndex="0" :num="num"></my-tabbar>

  </view>
</template>

<script>
import {getChannelList, getNearOrPassList, serviceTypeListSize, getCouponCount} from '@/common/requestUtil/api.js';
import QQMapWX from "@/common/utils/qqmap-wx-jssdk.min";
import EventManger from "@/common/utils/eventManager";
import MemberCard from '@/components/member-card/member-card.vue';
import CardTitle from '@/components/card-title/card-title.vue';
import WaistAd from '@/components/home-waist-ad-swiper/home-waist-ad-swiper.vue';
import headlinesSwiper from '@/components/headlines-swiper/headlines-swiper.vue'
import HomeCustomer from '@/components/home-customer/home-customer.vue'
import { debounce } from 'lodash';
export default {
  components: {MemberCard, CardTitle, WaistAd, headlinesSwiper, HomeCustomer},
  data() {
    return {
      timer: null,
      num: 0,
      key: getApp().globalData.KEY,
      sk: getApp().globalData.SK,
      qqmapsdk: null,
      cityName: '武汉市',
      longitude: '121.5255',
      latitude: '30.51673',

      isSelected: 0,
      goodsList: [],
      pageNum: 1,
      pageSize: 5,
      partType: '',
      flag: false,
      news0: [],
      newsmore: [],
      putType: '1',
      putTargetId: '1',
      ifshow: true,
      list: [],
      tipsText:'点击后查看更多服务区...',
      tabLists: [
        {serviceName: '全部', typeId: '', listSize: 0},
        {serviceName: '加油', typeId: '1', listSize: 0},
        {serviceName: '充电', typeId: '7', listSize: 0},
        {serviceName: '商超', typeId: '2', listSize: 0},
        {serviceName: '住宿', typeId: '6', listSize: 0},
        {serviceName: '餐饮', typeId: '5', listSize: 0},
      ],

      serviceItemList: {
        1: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/43dny3ebxd35rf26h2rx.png',
        7: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/qlr0jfr1tcw5r20axfu3.png',
        2: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/iwomhcvduov641s9w31f.png',
        6: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/tc8srba4r50fpogkyi99.png',
        5: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/etd5ieyl18bhf50fey0q.png',
      },
      tabIndex: 0,

      serviceAreaList: [],
      ids: [],
      typeId: '',
      passList: [],

      fromName: '',
      toName: '',
      total: 0,

      fromLatitude: 0,
      fromLongitude: 0,
      toLatitude: 0,
      toLongitude: 0,
      serviceAreaImg: this.$serviceAreaImg,
      ifLogin: false,
      ifVip: false,
      statusBarHeight: 0,
      viewHeight: 0,
      titleOpacity: 0,

      ifAuth: false,//是否授权
      ifClean: false,//是否刷新服务区
    };
  },

  onLoad() {
    this.statusBarHeight = uni.getSystemInfoSync().statusBarHeight;	// 状态栏高度
    let btnInfo = uni.getMenuButtonBoundingClientRect();	// 按钮信息
    this.viewHeight = btnInfo.height + (btnInfo.top - this.statusBarHeight) * 2
	EventManger.on("delRoute",this.forceDelRoute);
    this.getChannel()
  },
  onUnload(){
	  EventManger.off("delRoute",this.forceDelRoute);
    this.clearTimer();
  },
    // 下拉刷新
  onPullDownRefresh() {
    this.refresh()
  },
  onShow() {
    this.$refs.adBanner.getList();
    this.$refs.refWaistAd.getList();
    this.$refs.memberCard.getList();
    this.$refs.memberCard.getUserReadyForUseCount();
    this.$refs.homeCustomer.getScreenInfo();
    this.$refs.headlinesSwiper.getSwiperList();
    this.timer = setInterval(this.$refs.headlinesSwiper.getSwiperList, 1000*60*2);
    this.authSetting(0)


    if (this.ids.length != 0) {
      this.getNum()
    }

    if (this.$store.state.ifLogin) {
      this.getCount()
    }
  },

  watch: {
    couponNum(newVal, oldVal) {
      if (newVal) {
        this.getCount()
        this.ifLogin = this.$store.state.ifLogin
        this.ifVip = uni.getStorageSync('ifVip')
      }
    },

    ifAuth(){
      this.ifClean = true
    },

    ids(){
      this.ifClean = true
    }
  },

  computed: {
    couponNum() {
      return this.$store.state.ifLogin
    }
  },


  methods: {
    refresh() {
      const promises = [];

      promises.push(new Promise((resolve) => {
        this.$refs.adBanner.getList();
        resolve();
      }));

      promises.push(new Promise((resolve) => {
        this.$refs.refWaistAd.getList();
        resolve();
      }));

      promises.push(new Promise((resolve) => {
        this.$refs.headlinesSwiper.getSwiperList();
        resolve();
      }));
      Promise.all(promises)
          .then(() => {
            uni.stopPullDownRefresh();
          })
          .catch(() => {
            uni.stopPullDownRefresh();
          });
    },
    clearTimer() {
      if (this.timer) {
        clearInterval(this.timer);
        this.timer = null;
      }
    },
    onPageScroll(e) {
      this.titleOpacity = e.scrollTop / 300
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

    getCount() {
      getCouponCount().then(res => {
        this.num = res.data
      });
    },

    getChannel() {
      // let that = this
      // let data = {}
      // getChannelList(data).then(res => {
      //   that.list = res.data
      // });
      this.list = [
        {
          channelName: "路径规划",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/ft7j4a94t9s8azip6f3g.png",
        }, {
          channelName: "ETC服务",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/yhachtyzsdz5q0eotv2x.png",
        }, {
          channelName: "服务区",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/xc2s8t7e5ztr8db6bqfn.png",
        }, {
          channelName: "车辆加油",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/q4rz013fg4fel1ftgzt5.png",
        }, {
          channelName: "车辆充电",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/2i4z055470y90f4hmu5v.png",
        }, {
          channelName: "高速救援",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/pq7qb1i3i94fyjwu13x1.png",
        }, {
          channelName: "沿线景区",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/vh9rsptae2mnuhqcywz1.png",
        }, {
          channelName: "住宿餐饮",
          channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/2zj1arw28tqvq64jvlyf.png",
        }
        // {
        //   channelName: "商店餐饮",
        //   channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/d8bf43i4m92fokdot06i.png",
        // }, {
        //   channelName: "会员权益",
        //   channelImgUrl: "https://jtminio.chudaoyi.com/hbjt-prod/0o5t9lqkjt8d1dxb6pqn.png",
        // }

      ]
    },


    getPassList() {
      if (this.ifClean) {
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
        that.tipsText = '点击后查看更多服务区...'
        that.total = res.data.total;
        if (that.ifClean) {
          that.passList = res.data.records
        } else {
          that.passList = [...that.passList, ...res.data.records]
          that.passList = that.passList.filter((item, index, self) => {
            return self.findIndex(t => t.id === item.id) === index
          })
        }
      });
    },

    loadMore: debounce(function () {
      this.pageNum++;
      this.ifClean = false;
      this.getPassList();
    }, 500),

    getNum() {
      let that = this
      let data = {
        ids: this.ids.toString(),
      };
      serviceTypeListSize(data).then(res => {
        that.tabLists.forEach(item => {
          res.data.forEach(item0 => {
            if (item.typeId == item0.typeId) {
              item.listSize = item0.listSize < 99 ? item0.listSize : 99
            }
          })
        })

      });
    },

    authSetting(type) {
      console.log(type)
      let that = this
      this.qqmapsdk = new QQMapWX({
        key: this.key
      });
      uni.getSetting({
        success: res => {
          if (res.authSetting["scope.userLocation"]) {
            that.ifAuth = true
            if (type == 1) {
              let routUrl;
              if (this.ids.length == 0) {
                routUrl = `/pages/routeMap/routeMap?ifEdit=0`
              } else {
                routUrl = `/pages/routeMap/routeMap?ifEdit=1&fromName=${this.fromName}&toName=${this.toName}&fromLatitude=${this.fromLatitude}&fromLongitude=${this.fromLongitude}&toLatitude=${this.toLatitude}&toLongitude=${this.toLongitude}`
              }
              uni.navigateTo({
                url: routUrl
              })
            } else if (type == 2) {
              uni.navigateTo({
                url: '/pages/serviceArea/serviceAreaList'
              })
            } else {
              that.getLocInfo()
            }

          } else {
            uni.authorize({
              scope: 'scope.userLocation',
              success() {
                that.ifAuth = true
                if (type == 1) {
                  let routUrl;
                  if (this.ids.length == 0) {
                    routUrl = '/pages/routeMap/routeMap?ifEdit=0'
                  } else {
                    routUrl = `/pages/routeMap/routeMap?ifEdit=1&fromName=${this.fromName}&toName=${this.toName}&fromLatitude=${this.fromLatitude}&fromLongitude=${this.fromLongitude}&toLatitude=${this.toLatitude}&toLongitude=${this.toLongitude}`
                  }
                  uni.navigateTo({
                    url: routUrl
                  })


                } else if (type == 2) {
                  uni.navigateTo({
                    url: '/pages/serviceArea/serviceAreaList'
                  })
                } else {
                  that.getLocInfo()
                }
              },
              fail() {
                that.ifAuth = false
                uni.showModal({
                  title: '提示',
                  content: '为了给您提供更好的服务，请在设置中授权位置信息',
                  success: function (res) {
                    if (res.confirm) {
                      uni.openSetting()
                    } else if (res.cancel) {
                      console.log('取消');
                      if (type == 0) {
                        uni.setStorageSync("localCity", that.cityName)
                        uni.setStorageSync("longitude", that.longitude)
                        uni.setStorageSync("latitude", that.latitude)
                        that.getPassList()
                      }
                    }
                  }
                });

              }
            })
          }
        }
      })


    },

    getLocInfo() {
      let that = this;
      uni.getLocation(
          {
            type: 'gcj02',
            success: res => {
              uni.setStorageSync("longitude", res.longitude)
              uni.setStorageSync("latitude", res.latitude)
              this.geocoder(res.latitude, res.longitude);
            },
            fail: res => {
              console.log(res)
              uni.setStorageSync("localCity", that.cityName)
              uni.setStorageSync("longitude", that.longitude)
              uni.setStorageSync("latitude", that.latitude)
              this.geocoder(that.latitude, that.longitude);
            }
          }
      )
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

          that.getPassList()
        },
        fail: function (error) {
          that.getPassList()
        },
      })
    },


    //使用内置地图查看位置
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

    toRouteMap() {
      this.authSetting(1)
    },
    forceDelRoute() {
      this.ids = []
      this.typeId = ''
      this.tabIndex = 0
      this.tabLists.forEach(item => {
        item.listSize = 0
      })
      this.ifClean = true
      this.getPassList();
    },
    delRoute() {
      let that = this
      uni.showModal({
        title: '提示',
        content: '确认重置路线？',
        success: function (res) {
          if (res.confirm) {
            that.ids = []
            that.typeId = ''
            that.tabIndex = 0
            that.tabLists.forEach(item => {
              item.listSize = 0
            })
            that.ifClean = true
            that.getPassList()
          }
        }
      });
    },

    chooseTab(index, typeId) {
      this.tabIndex = index
      this.typeId = typeId
      this.ifClean = true
      this.getPassList()
    },
    channelDetail(item, index) {

      switch (index) {
        case 0:
          this.toRouteMap()
          break
        case 1:
          uni.navigateToMiniProgram({
            appId: 'wx1a337c9f84dea38b',
            path: 'pages/alipayHome/tabbar'
          })
          break
        case 2:
          this.authSetting(2)
          break
        case 3:
          uni.navigateTo({
            url: '/pages/energyQRCode/energyQRCode'
          })
          break
        case 4:
          uni.navigateToMiniProgram({
            appId: 'wx215704b67d86b274',
            path: 'pages/index/index'
          })
          break
        case 5:
          if (!this.$store.state.ifLogin) {
            uni.navigateTo({
              url: '/pages/loginPage/loginPage'
            })
            return
          }
          uni.navigateTo({
            url: '/pages/myPage/helpHotline'
          })
          break
        case 6:
          uni.navigateTo({
            url: '/pages/charmingScenicSpots/charmingScenicSpots'
          })
          break
        case 7:
          uni.navigateTo({
            url: '/pages/accommodationAndCatering/accommodationAndCatering'
          })
          break
        default:
          break
      }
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

    goSelectPage() {
      uni.navigateTo({
        url: '/pages/search/searchDetail',
      })
    },
    toPage(url) {
      uni.navigateTo({
        url: url
      })
    }
  },
  // onReachBottom() {
  //   this.pageNum++;
  //   this.ifClean = false
  //   this.getPassList()
  // },

  onShareAppMessage() {
    return {
      imageUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/i3lako8eq1acgbot5020.png',
    }
  },
  onHide() {
    this.clearTimer();
  },
  beforeDestroy() {
    this.clearTimer();
  }
};
</script>

<style lang="scss">

.index-view {
  .title-view {
    background: white;
    position: fixed;
    top: 0;
    width: 100vw;
    z-index: 999;

    .title-text {
      text-align: center;
      font-size: 30rpx;
    }
  }

  .traffic-box {
    display: flex;
    justify-content: space-between;
    margin: 24rpx 0 0 20rpx;
    padding: 28rpx 30rpx;
    width: 710rpx;
    height: 286rpx;
    border-radius: 20rpx;
    background-color: rgba(255, 255, 255, 1);
    box-shadow: 0rpx 4rpx 6rpx 0rpx rgba(163, 163, 163, 0.4);

    .small-traffic-box {
      width: 100%;
      height: 228rpx;
      border-radius: 20rpx;
      background-color: rgba(229, 229, 229, 1);
      box-shadow: 0rpx 4rpx 12rpx 0rpx rgba(0, 0, 0, 0.4);
      color: rgba(16, 16, 16, 1);
      font-size: 28rpx;
      font-weight: 600;
      background-size: 111%;
      background-repeat: no-repeat;
      background-position: center;

      .text {
        margin: 24rpx 0 0 30rpx;
      }
    }
  }

  .top-view {
    display: flex;
    flex-direction: column;
    //height: 95rpx;
    //align-items: center;
    padding: 0 20rpx;
    width: 100vw;
    position: absolute;
    top: var(--status-bar-height);

    .city-view {
      font-size: 30rpx;
      font-weight: 700;
      height: 40px;
      display: flex;
      align-items: center;
      color: white;

      .city-icon {
        width: 22rpx;
        height: 28rpx;
        margin-right: 10rpx;
      }
    }

    .search-view {
      display: flex;
      //flex: 1;
      height: 60rpx;
      border-radius: 30rpx;
      padding: 0 30rpx;
      align-items: center;
      //margin-left: 18rpx;
      background-color: rgba(255, 255, 255, 0.4);
      justify-content: space-between;

      .search-icon {
        width: 31rpx;
        height: 31rpx;
      }

      .search-text {
        font-size: 26rpx;
        color: white;
      }


    }

    .level-icon {
      width: 78rpx;
      height: 34rpx;
      margin-left: 10rpx;
    }

  }

  .route-view {
    height: 120rpx;
    width: 710rpx;
    margin: 20rpx auto 10rpx 20rpx;
    background: white;
    border-radius: 20rpx;
    text-align: center;
    align-items: center;
    display: flex;
    font-size: 24rpx;

    .no-route {
      width: 710rpx;
      height: 120rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/sez6q6ps3c6nm5pkst37.png");
      background-repeat: no-repeat;
      background-size: 100%;
    }
  }

  .map-search-view {
    background: #FFFFFF;
    border-radius: 20rpx;
    width: 710rpx;
    height: 166rpx;
    margin: 20rpx auto 45rpx;
    display: flex;
    align-items: center;
    padding: 0 40rpx;
    position: relative;

    .point-view {
      width: 18rpx;
      height: 88rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/gsy1gzukp8e6ntuw4wum.png");
      background-size: 100%;
      background-repeat: no-repeat;
      background-position: center;
    }

    .edit-view {
      width: 60rpx;
      height: 60rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/cptz6in5o2uw4vq04xy5.png");
      background-size: 100%;
      background-repeat: no-repeat;
      background-position: center;
      margin-left: 25rpx;
      margin-right: 30rpx;
    }

    .del-route {
      width: 47rpx;
      height: 47rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/5nwg4m4j6bt3xvbnbzwd.png");
      background-repeat: no-repeat;
      background-size: 27rpx 27rpx;
      background-position: center;
      position: absolute;
      right: 5rpx;
      top: 5rpx;
    }

    .input-view {
      margin-left: 19rpx;
      line-height: 83rpx;
      padding: 20rpx 0;
      width: 100%;
      font-size: 24rpx;

      .from-view {
        height: 63rpx;
        display: flex;
        align-items: center;

        .from-view0 {
          font-weight: 700;
          margin-right: 20rpx;
        }

        .from-view1 {
          flex: 1;
          display: -webkit-box;
          word-break: break-all;
          text-overflow: ellipsis;
          overflow: hidden;
          -webkit-box-orient: vertical;
          -webkit-line-clamp: 1;
        }
      }

      .to-view {
        height: 63rpx;
      }
    }
  }


  .service-area-view {
    margin: 0 20rpx 0;
    padding: 20rpx;
    border-radius: 20rpx;

    .title-bg {
      width: 727rpx;
      height: 142rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/j7wec52jthcsam1gsjwc.png");
      background-size: 713rpx 422rpx;
      background-repeat: no-repeat;

      font-size: 32rpx;
      font-weight: 700;
      position: relative;
      color: #2664c3;

      .title {
        position: absolute;
        top: 20rpx;
        left: 70rpx;
        width: 168rpx;
        text-align: center;
      }
    }

    .scroll-h {
      padding-top: 6rpx;
      width: 670rpx;
      height: 80rpx;
      flex-direction: row;
      white-space: nowrap;
      background-color: #fff;
      border-radius: 20rpx 20rpx 0 0;

      .tab-item {
        display: inline-block;
        flex-wrap: nowrap;
        min-width: 112rpx;
        text-align: center;
      }

      .tab-item-title {
        color: rgba(16, 16, 16, 1);
        font-size: 28rpx;
        height: 56rpx;
        line-height: 56rpx;
        flex-wrap: nowrap;
        white-space: nowrap;
      }

      .tab-item-title-active {
        color: rgba(16, 16, 16, 1);
        font-weight: 600;
        font-size: 28rpx;

      }

      .line-view {
        margin-top: -7rpx;
        height: 4rpx;
        width: 34rpx;
        border-radius: 2rpx;
        margin: 0 auto;
        background-color: rgba(29, 183, 16, 1);
      }
    }

    .bottom-hint-no-more {
      height: calc(10vh + 80rpx);
      padding-bottom: 10vh;
      display: flex;
      justify-content: center;
      align-items: center;

      .hint-text {
        margin: 20rpx 15rpx;
        font-size: 24rpx;
        color: #C7C7C7;
        line-height: 23rpx;
      }
    }

    .service-list-no-data {
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/nmek1qbkmihtxnlq3qy3.png");
      background-size: 713rpx 11rpx;
      background-repeat: repeat-y;
    }

    .service-area-list {
      margin: 0 20rpx;
      border-top: 2rpx solid rgba(187, 187, 187, 1);

      .service-item {
        margin: 0 -20rpx 20rpx;
        padding: 20rpx 20rpx 0;
        background: #FFFFFF;
        border-radius: 20rpx;

        .item-top {
          width: 100%;
          display: flex;
          position: relative;
          padding-bottom: 20rpx;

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

  .load-more-btn {
    margin-bottom: 280rpx;
  }
}


</style>

<template>
  <view class="service-area-list">
    <!--  头部搜索-->
    <view class="area-list-heard pos-rlt">
      <view class="view-top">
        <view class="heard-find-selects center-horizontally">
          <view @tap="bindPickerChange" class="select-city center-all">
            <view class="pos-rlt" :class="showSelect?'select-city-up':'select-city-down'">
              <view class="select-picker">
                <view class="show-word-text">{{ cityCode ? cityObj[cityCode] : '全部高速' }}</view>
              </view>
            </view>
          </view>
<!--          <view @tap="bindPickerChangeService"-->
<!--                :class="showSelectService ? 'select-service-type-down' : 'select-service-type-top'"-->
<!--                class="select-service-type pos-rlt center-horizontally ">-->
<!--            <view class="select-picker">-->
<!--              <view class="uni-input">{{ typeId === '' ? '全部服务' : iconNameObj[typeId] }}</view>-->
<!--            </view>-->
<!--          </view>-->
        </view>
        <view class="heard-find-input">
          <view class="input-icon" @tap="findService"></view>
          <input
              :maxlength="30"
              :confirm-type="'search'"
              type="text"
              @input="nicknameInput"
              @confirm="findService"
              v-model="serviceArea" placeholder="输入服务区名称/服务名称">
          <view @click="clearInput" v-if="serviceArea.length > 0" class="input-clear-body">
            <image src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/rzgi6fr35fpjhi83auz0.png"
                   class="input-clear"></image>
          </view>
        </view>
      </view>


      <!--      城市选择-->
      <view @tap="showSelect = false" class="select-city-or-service-list pos-abs" v-show="showSelect">
        <view class="select-city-or-service-body center-horizontally">
          <view
              @tap.stop="chagneCity({expresswayCode:''})"
              class="center-all city-item"
              :class="'' === cityCode ? 'select-item' : ''"
          >全部高速
          </view>
          <view
              @tap.stop="chagneCity(item)"
              class="center-all city-item"
              :key="index"
              :class="item.expresswayCode === cityCode ? 'select-item' : ''"
              v-for="(item,index) in city"> {{ item.expresswayName }}
          </view>
        </view>
      </view>
      <!--      服务选择-->
      <view @tap="showSelectService = false" class="select-city-or-service-list pos-abs" v-show="showSelectService">
        <view class="select-city-or-service-body center-horizontally">
          <view
              @tap.stop="chagneService({id:''})"
              class="center-all service-item"
              :class="'' === typeId ? 'select-item' : ''"
          >全部服务
          </view>
          <view
              @tap.stop="chagneService(item)"
              class="center-all service-item"
              :class="item.id === typeId ? 'select-item' : ''"
              :key="item.id"
              v-for="item in allServiceList">{{ item.name }}
          </view>
        </view>
      </view>
    </view>

    <!--  服务列表-->
    <view class="area-list-body">
      <scroll-view
          class="area-list-body-scroll"
          :scroll-y="true"
          @scrolltolower="listScrollLower"
      >
        <view class="centre-horizontal">
          <block v-if="serviceListAll.length > 0">
            <view class="service-item pos-rlt"
                  v-for="serviceItem in serviceListAll"
                  :key="serviceItem.id"
                  @tap="selectService({serviceTypeId:''},serviceItem)">
              <view class="service-item-top" :class="serviceItem.tempItemList?'':'no-service-item'">
                <image class="service-img" :src="serviceItem.mainPic?serviceItem.mainPic:serviceAreaImg"></image>
                <view class="service-info">
                  <view class="service-info-title">
                    <view class="service-title">{{ serviceItem.serviceAreaName }}</view>
                    <!--                    <view class="service-dir">（{{ serviceItem.serviceAreaWay }}）</view>-->
                  </view>
                  <view class="service-tag">
                    <view class="tag-status"
                          :class="serviceItem.operatingStatus==0?'status-0':serviceItem.operatingStatus==1?'status-1':serviceItem.operatingStatus==2?'status-2':''"></view>
                    <view :class="serviceItem.operatingStatus==1?'tag-open':'tag-close'">
                      {{ serviceItem.operatingStatus == 1 ? '开启' : '关闭' }}
                    </view>
                    <view class="tag-2 tag-wh" v-if="getTag(serviceItem.featureLabel,0)"></view>
                    <view class="tag-3 tag-wh" v-if="getTag(serviceItem.featureLabel,1)"></view>
                    <view class="tag-4 tag-wh" v-if="getTag(serviceItem.featureLabel,2)"></view>
                  </view>
                  <view class="service-g">{{ serviceItem.expresswayName }}
                    <view class="service-distance">{{ (parseFloat(serviceItem.distance) / 1000).toFixed(2) }}km</view>
                  </view>
                </view>
                <view class="nav-icon" @tap.stop="openLoc(serviceItem)"></view>
              </view>
              <view class="service-item-bottom" v-if="serviceItem.tempItemList">
                <swiper class="swiper" circular
                        :indicator-dots="false"
                        style="height: 180rpx"
                        :duration="500">
                  <swiper-item v-for="(it,idx) in serviceItem.tempItemList" :key="idx">
                    <view class="icon-list-body center-horizontally">
                      <block v-for="(item,index) in serviceItem.serviceList"
                             :key="index">
                        <view class="icon-detail pos-rlt centre-horizontal"
                              v-if="index > idx*6-1 && index < (idx + 1)*6"
                              @tap.stop="selectService(item,serviceItem)">
                          <image class="icons" :src="iconObj[item.serviceTypeId]"
                                 :class="item.notHave ? 'grey-out' : ''"></image>
                          <view>{{ item.serviceTypeName }}</view>
                          <image
                              v-if="item.isAllDay === '1'"
                              :class="item.notHave ? 'grey-out' : ''"
                              class="pos-abs all-day"
                              src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/24h.png"></image>
                          <image
                              v-if="item.isPreferential === 1"
                              :class="item.notHave ? 'grey-out' : ''"
                              class="pos-abs discounts"
                              src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/hui.png"></image>
                        </view>
                      </block>
                    </view>
                  </swiper-item>
                </swiper>
              </view>
            </view>
          </block>
          <no-more :total="total" :pageNum="typePageParams.pageNum" :pageSize="typePageParams.pageSize"/>
        </view>
      </scroll-view>
    </view>
  </view>
</template>

<script>
import {
  allCityList, allExpresswayList, getCouponCount,
  serviceArea_allServiceTypeList, serviceAreaList
} from "@/common/requestUtil/api";

export default {
  name: "serviceAreaList",
  data() {
    return {
      num: 0,
      visible: false,
      city: [],
      cityObj: {},
      tempItemList: [],
      baseInfo: {},//基本信息
      propShowFlag: false,//拨号弹窗展示
      iconObj: {},//以id为属性的服务分类图片对象
      iconNameObj: {},//以id为属性的服务分类名称对象
      serviceFlag: undefined,//选中的服务类型id
      serviceAreaId: '10002',//服务id
      allServiceList: [],//所有分类列表
      typeServiceList: [],//分类列表
      typePageParams: {
        pageNum: 1,
        pageSize: 10,
      },//分类列表请求参数
      showAllContent: true,//展示简介
      levelObj: {},//等级对象

      locationLat: "", //当前定位纬度
      locationLng: "", //当前定位经度
      typeId: "", //服务分类id
      serviceArea: "", //服务区名称或服务名称
      cityCode: "", //城市编码

      serviceListAll: [],
      showSelect: false,
      showSelectService: false,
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
    bindPickerChange() {
      this.showSelectService = false;
      this.showSelect = !this.showSelect;
    },
    bindPickerChangeService() {
      this.showSelect = false;
      this.showSelectService = !this.showSelectService;
    },
    //获取服务区列表
    async getServicePageList(type, flag = true) {
      if (this.typePageParams.pageNum === 1) {
        uni.showLoading();
      }
      const _this = this;
      await serviceAreaList({
        locationLat: this.locationLat, //当前定位纬度
        locationLng: this.locationLng, //当前定位经度
        typeId: this.typeId, //服务分类id
        serviceArea: this.serviceArea, //服务区名称或服务名称
        expresswayCode: this.cityCode, //高速编码
        ...this.typePageParams
      }).then((res) => {
        if (res.errno === 0) {
          _this.total = res.data.total;
          // _this.serviceIcons = res.data.serviceList;
          if (res.data.records.length > 0) {
            if (type === 1) {
              _this.serviceListAll = res.data.records;
            } else {
              _this.serviceListAll.push(...res.data.records)
            }
          } else {
            if (type === 1) {
              _this.serviceListAll = res.data.records;
            }
            _this.typePageParams.pageNum--;
          }
          if (flag) {
            this.setServiceList();
          }
        }

      }).catch((res) => {

      }).finally(() => {
        uni.hideLoading();
      })
    },
    //获取服务项分类
    async getServiceIconList() {
      const _this = this;
      await serviceArea_allServiceTypeList({}).then(res => {
        if (res.errno === 0) {
          res.data.forEach(item => {
            _this.iconObj[item.id] = item.iconUrl;
            _this.levelObj[item.id] = item.level;
            _this.iconNameObj[item.id] = item.name;
          })
          _this.allServiceList = res.data;
        }
      })
    },
    //处理服务列表
    setServiceList() {
      this.allServiceList.forEach(item => {
        //判断并取到该服务区没有的项，并添加到列表里，并且是‘A’的不打notHave标记，该标记控制置灰显示
        if (item.level !== 'C') {
          this.serviceListAll.forEach(serviceItem => {
            if (serviceItem.serviceList && (serviceItem.serviceList.every(it => it.serviceTypeId !== item.id))) {
              let temObj = {
                serviceAreaId: this.serviceAreaId,
                serviceTypeId: item.id,
                serviceTypeName: item.name,
                notHave: true,
                sort: item.sort,
              }
              if (item.level === 'A') {
                temObj.notHave = false;
              }
              serviceItem.serviceList.push(temObj);
            } else {
              serviceItem.serviceList?.forEach(it => {
                if (it.serviceTypeId === item.id) {
                  it.sort = item.sort;
                  return;
                }
              })
            }
            //没有服务的手动添加AB级服务项
            if (!serviceItem.serviceList) {
              let temObj = {
                serviceAreaId: this.serviceAreaId,
                serviceTypeId: item.id,
                serviceTypeName: item.name,
                notHave: true,
                sort: item.sort,
              }
              if (item.level === 'A') {
                temObj.notHave = false;
              }
              serviceItem.serviceList = []
              serviceItem.serviceList.push(temObj);
            }
          })
        } else {
          this.serviceListAll.forEach(serviceItem => {
            serviceItem.serviceList?.forEach(it => {
              if (it.serviceTypeId === item.id) {
                it.sort = item.sort;
                return;
              }
            })
          })
        }
      })
      this.serviceListAll.forEach(serviceItem => {
        if (serviceItem.serviceList) {
          serviceItem.serviceList.sort((a, b) => a.sort - b.sort)
          serviceItem.tempItemList = new Array(Math.ceil(serviceItem.serviceList.length / 6))
        }
      })
    },
    //底部栏
    clickTab(item) {
      switch (item.id) {
        case 0:
          this.propShowFlag = true;
          break;
        case 1:
          this.collect();
          break;
        case 2:
          break;
      }
    },
    //选择服务
    selectService(item, serviceItem) {
      console.log('serviceItem', serviceItem)
      // if (item.notHave) {
      //   uni.showToast({
      //     title: '该服务暂未开放',
      //     duration: 2000,
      //     icon: 'none'
      //   });
      //   return
      // }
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
    //触底加载
    listScrollLower() {
      this.typePageParams.pageNum++;
      this.getServicePageList();
    },
    //获取城市列表
    async getCityLsit() {
      const _this = this;
      // await allCityList({}).then((res) => {
      //   if (res.errno === 0) {
      //     _this.city = res.data;
      //     _this.city.forEach(item => {
      //       _this.cityObj[item.cityCode] = item.cityName;
      //     })
      //     console.log(_this.cityObj)
      //   }
      // })
      await allExpresswayList({}).then((res) => {
        if (res.errno === 0) {
          _this.city = res.data;
          _this.city.forEach(item => {
            _this.cityObj[item.expresswayCode] = item.expresswayName;
          })
          console.log(_this.cityObj)
        }
      })
    },
    //改变城市
    async chagneCity(item) {
      console.log(item)
      if (this.cityCode !== item.expresswayCode) {
        this.typePageParams.pageNum = 1;
        this.cityCode = item.expresswayCode;
        this.showSelect = false

        await this.getServicePageList(1);
        // this.setServiceList();
        this.showSelect = false
      }
    },
    //改变服务
    async chagneService(item) {
      if (this.typeId !== item.id) {
        this.typePageParams.pageNum = 1;
        this.typeId = item.id;
        await this.getServicePageList(1);
        // this.setServiceList();
        this.showSelectService = false
      }
    },
    //点击键盘完成按钮
    async findService() {
      this.typePageParams.pageNum = 1;
      await this.getServicePageList(1);
      // this.setServiceList();
    },
    clearInput() {
      this.serviceArea = '';
      this.typePageParams.pageNum = 1;
      this.getServicePageList(1);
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
  },
  async onLoad() {
    const _this = this;
    this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
    this.locationLng = uni.getStorageSync('longitude');
    await this.getCityLsit();
    uni.getSetting({
      async success(res) {
        //如果没有授权
        let myCity = '';
        let cityName = uni.getStorageSync('localCity');
        if (cityName.lastIndexOf('市') === cityName.length - 1) {
          myCity = cityName.substring(0, cityName.lastIndexOf('市'))
        } else {
          myCity = cityName
        }
        // if (!res.authSetting['scope.userLocation']) {
        //
        //   _this.cityCode = _this.city.filter(item => {
        //     return item.cityName === '武汉'
        //   })[0].cityCode;
        //
        // } else {
        //   let tempArr = _this.city.filter(item => {
        //     return item.cityName === myCity;
        //   });
        //   //如果是湖北城市里的
        //   if (tempArr.length > 0) {
        //     _this.cityCode = tempArr[0].cityCode;
        //   } else {
        //     _this.cityCode = 'noInhubei';
        //     _this.cityObj.noInhubei = myCity;
        //   }
        // }
        await _this.getServicePageList(0, false);
        await _this.getServiceIconList();
        _this.setServiceList();
      }
    })
  },

  onShow() {
    if (this.$store.state.ifLogin) {
      this.getCount()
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
.pos-abs {
  position: absolute;
}

.pos-rlt {
  position: relative;
}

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


.save-clause {
  width: 100vw;
  height: 70vh;
}

.service-area-list {
  height: 100vh;
  overflow: hidden;

  .area-list-heard {
    padding: 20rpx;
    width: 750rpx;
    background: #FFFFFF;

    .view-top{
      display: flex;
    }

    .heard-find-input {
      height: 60rpx;
      width: 100%;
      margin-left: 20rpx;
      background: #F1F1F1;
      border-radius: 30rpx;
      padding: 17rpx 21rpx;
      display: flex;
      align-items: center;

      .input-clear-body {
        z-index: 9999;
        //position: absolute;
        width: 60rpx;
        height: 60rpx;
        display: flex;
        align-items: center;
        justify-content: flex-end;
        //padding-right: 17rpx;
        top: 0;
        right: 0;

        .input-clear {
          width: 24rpx;
          height: 24rpx;
          background: #C5C5C5;
          border-radius: 50%;
        }
      }

      .input-icon {
        position: relative;
        width: 26rpx;
        height: 26rpx;
        border: 3rpx solid #C5C5C5;
        border-radius: 50%;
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
        width: 100%;
      }
    }

    .heard-find-selects {

      .select-picker {
        flex: 1;
      }

      .select-city {
        height: 60rpx;
        min-width: 160rpx;
        background: #3388FF;
        border-radius: 30rpx;
        font-size: 24rpx;
        color: #FFFFFF;
        padding: 0 30rpx;

        .select-city-up, .select-city-down {
          padding-right: 30rpx;

          .show-word-text {
            max-width: 430rpx;
            text-overflow: ellipsis;
            white-space: nowrap;
            overflow: hidden;
          }
        }

        //上箭头
        .select-city-up:after {
          content: '';
          position: absolute;
          right: 0rpx;
          top: calc(50% - 5rpx);
          width: 0;
          height: 0;
          border-left: 8rpx solid transparent;
          border-right: 8rpx solid transparent;
          border-bottom: 8rpx solid #FFFFFF;
        }

        //下箭头
        .select-city-down:before {
          content: '';
          position: absolute;
          right: 0rpx;
          top: calc(50% - 5rpx);
          width: 0;
          height: 0;
          border-left: 8rpx solid transparent;
          border-right: 8rpx solid transparent;
          border-top: 8rpx solid #FFFFFF;
        }
      }

      .select-service-type {
        margin-left: 15rpx;
        min-width: 160rpx;
        padding: 20rpx 22rpx;
        height: 60rpx;
        flex: 1;
        background: #F2F2F2;
        border-radius: 30rpx;
      }

      //下箭头
      .select-service-type-top:after {
        content: '';
        position: absolute;
        right: 22rpx;
        top: calc(50% - 5rpx);
        width: 0;
        height: 0;
        border-left: 8rpx solid transparent;
        border-right: 8rpx solid transparent;
        border-top: 8rpx solid #05133A;
      }

      .select-service-type-down:before {
        content: '';
        position: absolute;
        right: 22rpx;
        top: calc(50% - 5rpx);
        width: 0;
        height: 0;
        border-left: 8rpx solid transparent;
        border-right: 8rpx solid transparent;
        border-bottom: 8rpx solid #05133A;
      }

    }
  }

  .select-city-or-service-list {
    height: 100vh;
    width: 100vw;
    background: rgba(1, 1, 1, 0.5);
    z-index: 999;
    left: 0;
    top: 90rpx;

    .select-city-or-service-body {
      width: 100vw;
      background: white;
      border-radius: 0 0 10rpx 10rpx;
      padding: 10rpx 0 30rpx 20rpx;
      flex-wrap: wrap;

      view {
        min-width: 135rpx;
        margin-right: 10rpx;
        height: 60rpx;
        background: #F2F2F2;
        border-radius: 30rpx;
        margin-bottom: 20rpx;
        text-overflow: ellipsis;
        white-space: nowrap;
        overflow: hidden;
        color: #A7A7A7;
        padding: 0 10rpx;
      }

      .select-item {
        color: #3388FF;
        background: white;
        border: 2rpx solid #3388FF;
      }
    }
  }

  .area-list-body {
    .area-list-body-scroll {
      height: calc(100vh - 181rpx);

      .service-item {
        width: 710rpx;
        background: #FFFFFF;
        border-radius: 20rpx;
        margin-bottom: 20rpx;

        .service-item-top {
          width: 650rpx;
          margin: 30rpx 30rpx 0 30rpx;
          display: flex;
          border-bottom: 1px solid #E6E6E6;
          padding-bottom: 30rpx;

          .nav-icon {
            position: absolute;
            right: 30rpx;
            top: 20rpx;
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

        .no-service-item {
          border-bottom: none;
        }

        .service-item-bottom {
          .icon-list-body {
            flex-wrap: wrap;

            .icon-detail {
              margin-top: 30rpx;
              width: 16.6666%;
              height: 130rpx;

              .all-day {
                width: 36rpx;
                height: 22rpx;
                top: 0;
                left: 20rpx;
              }

              .discounts {
                width: 30rpx;
                height: 30rpx;
                top: 0;
                right: 5rpx;
              }

              .icons {
                width: 80rpx;
                height: 80rpx;
                border-radius: 50%;
                margin-bottom: 15rpx;
              }

              view {
                max-width: 100%;
                text-overflow: ellipsis;
                white-space: nowrap;
                overflow: hidden;
              }
            }

            .pitch-on {
              border: 2px solid #FF4D6F;
            }

            .grey-out {
              filter: grayscale(1) brightness(1.1) contrast(0.8);
            }

            .icon-detail:last-child {
              margin-right: 0 !important;
            }

            .icon-detail:nth-child(6) {
              margin-right: 0 !important;
            }
          }
        }


      }

      .service-item:first-child {
        margin-top: 20rpx;
      }

    }
  }
}

</style>

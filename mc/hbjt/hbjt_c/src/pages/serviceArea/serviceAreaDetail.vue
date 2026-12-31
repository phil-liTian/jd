<template>
  <view class="service-area-detail-body">
    <scroll-view
        class="area-body-scroll"
        :scroll-y="true">
      <!-- 轮播 -->
      <view class="banner-swiper-box" >
        <swiper class="banner-carousel"  :circular="circular" :autoplay="autoplay"
                :interval="interval" :duration="duration" @change="onSwiper">
          <swiper-item v-for="(item, index) in listData" :key="index" class="carousel-item ">
            <image class="swiper-image" :src="item"
                   mode="aspectFill"></image>
          </swiper-item>

        </swiper>
        <view class="menu-category-dots" v-if="listData.length > 1">
          <text :class="categoryCurrent === index ? 'category-dot-active' : 'category-dot'"
                v-for="(dot, index) in listData.length"
                :key="index"></text>
        </view>

      </view>
      <view style="height: 30rpx"></view>

      <!--      基本信息展示-->
      <view class="area-body-base-info mlr30">
        <!--        服务区方向-->
        <view class="base-info-direction bottom-align mlr30">
          <view class="info-direction-name" v-if="baseInfo.serviceAreaName">{{ baseInfo.serviceAreaName }}</view>
<!--          <view class="info-direction" v-if="baseInfo.serviceAreaWay">（{{ baseInfo.serviceAreaWay }}）</view>-->
        </view>
        <!--        标签列表-->
        <view class="base-info-label-list center-horizontally mlr30">
          <view class="tag-status"
                :class="baseInfo.operatingStatus==0?'status-0':baseInfo.operatingStatus==1?'status-1':baseInfo.operatingStatus==2?'status-2':''"></view>
          <view :class="baseInfo.operatingStatus==1?'tag-open':'tag-close'" v-if="baseInfo.operatingStatus!=null">
            {{ baseInfo.operatingStatus == 1 ? '开启' : '关闭' }}
          </view>
          <image class="image-flag" mode="heightFix" :src="item.url" v-for="(item,index0) in lableList2" :key="item.id"
                 v-if="getTag(baseInfo.featureLabel,index0)"></image>
        </view>
        <!--        高速及距离-->
        <view class="base-info-high-speed bottom-align mlr30">
          <view class="high-speed-name">{{ baseInfo.expresswayName }}</view>
          <view class="high-speed-distance" v-if="baseInfo.distance">
            {{ (parseFloat(baseInfo.distance) / 1000).toFixed(2) }}km
          </view>
        </view>
        <!--        简介-->
        <view class="base-info-introduction mlr30" :class="showAllContent ? 'show-all-content':''"
              @tap="showAllContent = !showAllContent">
          {{ baseInfo.introduction }}
        </view>
        <!-- 描述：优惠券轮播 -->
        <view class="coupon-carousel pos-rlt" v-if="couponList.length > 0">
          <swiper
              @change="currentChange"
              class="coupon-swiper"
              circular autoplay
              :interval="interval" :duration="duration">

            <swiper-item class="coupon-swiper-item" v-for="(item,index) in couponList" :key="index"
                         @click="goDetail(item)">
              <view class="item-body " :style="{fontSize: item.couponFontSize > 11 ? '18rpx' : '24rpx'}">
                <view
                    class="item-money pos-abs center-all"
                    :style="{fontSize: couponFontSize }"
                >
                  满{{ item.min }}元
                  <text class="ml10" v-if="item.couponType === 0">减{{ item.discount }}元</text>
                  <text class="ml10" v-if="item.couponType === 1">打{{ Number(item.onSale * 10).toFixed(1) }}折</text>

                </view>
                <view class="coupon-text pos-abs center-all">
                  {{ item.couponName }}
                </view>
                <button class="cu-btn get-coupon pos-abs center-all"></button>
              </view>
            </swiper-item>

          </swiper>
          <view class="item-currents pos-abs center-all">
            <view class="item-current" :class="nowCurrent === idx ? 'long-style':''"
                  v-for="(it,idx) in couponList" :key="idx"></view>
          </view>
        </view>
        <!--        服务icon列表-->
<!--        <view class="icon-list-body-two-row">-->
<!--          <swiper class="swiper" circular-->
<!--                  :indicator-dots="false"-->
<!--                  style="height: 340rpx"-->
<!--                  :duration="500">-->
<!--            <swiper-item v-for="(it,idx) in tempItemList" :key="idx" v-if="showIconList">-->
<!--              <view class="icon-list-body center-horizontally">-->
<!--                <block v-for="(item,index) in serviceIcons" :key="index">-->
<!--                  <view class="icon-detail pos-rlt centre-horizontal" v-if="index > idx*12-1 && index < (idx + 1)*12"-->
<!--                        @tap="selectService(item)">-->
<!--                    <image class="icons" :src="iconObj[item.serviceTypeId]"-->
<!--                           :class="serviceFlag == item.serviceTypeId ? (item.notHave ? 'pitch-on grey-out' : 'pitch-on'):(item.notHave ? 'grey-out' : '')"></image>-->
<!--                    <view>{{ item.serviceTypeName }}</view>-->
<!--                    <image-->
<!--                        v-if="item.isAllDay === '1'"-->
<!--                        :class="item.notHave ? 'grey-out' : ''"-->
<!--                        class="pos-abs all-day"-->
<!--                        src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/24h.png"></image>-->
<!--                    <image-->
<!--                        v-if="item.isPreferential === 1"-->
<!--                        :class="item.notHave ? 'grey-out' : ''"-->
<!--                        class="pos-abs discounts"-->
<!--                        src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/hui.png"></image>-->
<!--                  </view>-->
<!--                </block>-->
<!--              </view>-->
<!--            </swiper-item>-->
<!--          </swiper>-->
<!--        </view>-->
      </view>
      <!--      服务列表-->
      <view class="base-info-service-list centre-horizontal">

        <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
          <view v-for="(tab,index) in tabLists" :key="tab.mainId" class="tab-item" :id="tab.mainId"
                :data-current="index"
                @tap="chooseTab(index,tab.mainId)">
            <text class="tab-item-title" :class="tabIndex===index ? 'tab-item-title-active' : ''">
              {{ tab.typeName }}
            </text>
            <view :class="tabIndex===index ? 'line-view' : ''"></view>
          </view>
        </scroll-view>


        <view class="service-list-detail center-horizontally" v-for="(item,index) in typeServiceList" :key="index">
          <image :src="iconObj[item.serviceTypeId]"></image>
          <view class="service-list-detail-title">
            <view :style="{width:item.goShop ? '400rpx' : 'auto'}">{{ item.shopName }}</view>
            <view :style="{width:item.goShop ? '400rpx' : 'auto'}">{{ item.offerService }}</view>
          </view>
          <block v-if="item.goShop">
            <button class="cu-btn go-page-btn" @click="goBuy(item)" v-if="item.serviceTypeId==7">去充电</button>
            <button class="cu-btn go-page-btn" @click="goBuy(item)" v-else>去购买</button>
          </block>
          <!--          <block v-if="item.isPetrol">-->
          <!--            <button class="cu-btn go-page-btn" @click="goBuy">预约加油</button>-->
          <!--          </block>-->

        </view>
      </view>
    </scroll-view>

    <!--    底部栏-->
    <view class="base-info-tab-bar center-horizontally" style="justify-content: space-around">
      <view v-for="(item,index) in tabBarList" @tap="clickTab(item)" :key="index"
            class="tab-bar-detail">
        <view class="center-all center-all">
          <image v-if="!item.isCollect" mode="heightFix" :src="item.icon"></image>
          <image v-else :src="item.iconBlue" mode="heightFix"></image>
          <view :class="item.isCollect ? 'is-collect' : ''">{{ item.name }}</view>
        </view>

      </view>
    </view>
    <page-container
        :show="propShowFlag"
        position="bottom"
        :round="true"
        @beforeleave="propShowFlag = false"
    >
      <view class="making-a-call center-all">拨打电话</view>
      <view @tap="call()" class="making-a-call-show-number center-all">
        服务区
        <div class="call-number">{{ baseInfo.serviceAreaTel ? baseInfo.serviceAreaTel : '暂无电话' }}</div>
        <image mode="heightFix"
               src="https://jtminio.chudaoyi.com/hbjt-prod/wir78bbke57o6qinotlx.png"></image>
      </view>
      <view style="height: 10px;background: #F0F0F0;"></view>
      <view class="making-a-call-cancel center-all" @tap="propShowFlag = false">取消</view>
    </page-container>
  </view>
</template>

<script>
import {
  serviceArea_detail,
  serviceArea_serviceShopList,
  serviceArea_allServiceTypeList,
  addCollect, cancelCollect,
  getCouponByService
} from "@/common/requestUtil/api";

export default {
  name: "index",
  data() {
    return {
      circular: true,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      prevPage: null,
      tabBarList: [
        {
          id: 0,
          icon: 'https://jtminio.chudaoyi.com/hbjt-prod/wv1dq7ypt13gcwq0ttwq.png',
          name: '电话',
          isCollect: false,
        },
        //  {
        //   id: 1,
        //   icon: 'https://jtminio.chudaoyi.com/hbjt-prod/18avro2a3236by26jltc.png',
        //   iconBlue: 'https://jtminio.chudaoyi.com/hbjt-prod/zbdvxtzo8d39wzi35ttj.png',
        //   name: '收藏',
        //   isCollect: false,
        // },
         {
          id: 2,
          icon: 'https://jtminio.chudaoyi.com/hbjt-prod/aoajog4ill0u7x3kxcb8.png',
          name: '导航',
          isCollect: false
        }
      ],//tabbar列表
      serviceIcons: [],//服务icon分类列表
      tempItemList: [],
      baseInfo: {
        introduction: ''
      },//基本信息
      propShowFlag: false,//拨号弹窗展示
      iconObj: {},//以id为属性的服务分类对象
      serviceFlag: '',//选中的服务类型id
      serviceAreaId: '',//服务id
      allServiceList: [],//所有分类列表
      typeServiceList: [],//分类列表
      typePageParams: {
        pageNum: 1,
        pageSize: 30,
      },//分类列表请求参数
      showAllContent: true,//展示简介
      levelObj: {},//等级对象
      lableUrl: 'https://jtminio.chudaoyi.com/hbjt-prod/awrp3e3as3jcrgxy4soh.png',
      lableList2: [
        {
          url: 'https://jtminio.chudaoyi.com/hbjt-prod/h1s71q32nplztk7paw7x.png'
        }, {
          url: 'https://jtminio.chudaoyi.com/hbjt-prod/yd9uhgm6i7zmwkci2i7y.png'
        }, {
          url: 'https://jtminio.chudaoyi.com/hbjt-prod/m3xjqkn5f53jrrb8ndo8.png'
        },
      ],
      locationLat: "", //当前定位纬度
      locationLng: "", //当前定位经度
      showIconList: false,
      couponList: [],
      currentList: [],
      nowCurrent: 0,
      tabLists: [
        {typeName: '车主服务', mainId: '1'},
        {typeName: '购物餐饮', mainId: '2'},
        {typeName: '爱心服务', mainId: '3'},
      ],
      tabIndex: 0,
      mainId:'1',
      categoryCurrent: 0,
      listData:[]
    }
  },
  methods: {
    //获取服务详情
    getServiceDetail() {
      uni.showLoading();
      const _this = this;
      serviceArea_detail({
        id: this.serviceAreaId,
        locationLat: this.locationLat, //当前定位纬度
        locationLng: this.locationLng, //当前定位经度
      }).then(async (res) => {
        if (res.errno === 0) {
          _this.baseInfo = res.data;
          if (_this.baseInfo.isCollected === 1) {
            _this.tabBarList[1].isCollect = true;
          }
          _this.serviceIcons = res.data.serviceList ? res.data.serviceList : [];
          uni.setNavigationBarTitle({
            title: res.data.serviceAreaName,
          });

          let tempList = []

          if (_this.baseInfo.posterPic) {
            tempList.push(_this.baseInfo.posterPic)
          }
          if (_this.baseInfo.planPic) {
            tempList.push(_this.baseInfo.planPic)
          }
          if (tempList.length == 0) {
            tempList.push(_this.$serviceAreaBannerImg)
          }
          _this.listData = tempList

          await _this.getServiceIconList();
          _this.getServiceList();
        }
      }).catch((res) => {

      })
    },
    //获取服务项相关列表 type=1 触底刷新
    getServiceList(type) {
      const _this = this;
      serviceArea_serviceShopList({
        mainId: this.mainId,
        serviceAreaId: this.serviceAreaId,
        serviceTypeId: this.serviceFlag,
        ..._this.typePageParams,
      }).then((res) => {
        if (res.errno === 0) {
          if (res.data.records.length > 0) {
            if (type === 1) {
              _this.typeServiceList = [..._this.typeServiceList, ...res.data.records];
            } else {
              _this.typeServiceList = res.data.records;
            }
            console.log('_this.typeServiceList', _this.typeServiceList)
            _this.typeServiceList.forEach(item => {
              if (item.serviceTypeId === 1 && item.isJump === 1) {
                item.isPetrol = true;
              } else if ((item.serviceTypeId === 2 || item.serviceTypeId === 5 || item.serviceTypeId === 7) && item.isJump === 1) {
                item.goShop = true;
              }

              if (item.serviceTypeId == 1 && item.yztgyh) {
                item.offerService = '提供油品：' + ((item.yztgyh).replace(/"/g, '').replace(/\[/g, '').replace(/\]/g, '').replace(/,/g, '、'))
              }
              if (item.serviceTypeId == 4 && (item.largeCarNumber || item.smallCarNumber)) {
                item.offerService = (item.largeCarNumber ? '大车车位：' + item.largeCarNumber + '     ' : '') + '' + (item.smallCarNumber ? '小车车位：' + item.smallCarNumber : '')
              }
              if (item.serviceTypeId == 7 && (item.cdzkcsl || item.cdzmcsl)) {
                item.offerService = (item.cdzkcsl ? '快充数量：' + item.cdzkcsl + '     ' : '') + '' + (item.cdzmcsl ? '慢充数量：' + item.cdzmcsl : '')
              }

            })
          } else {
            if (type !== 1) {
              _this.typeServiceList = []
            }
            _this.typePageParams.pageNum--;
          }
        }

      }).catch((res) => {

      }).finally(() => {
        uni.hideLoading();
      })
    },

    chooseTab(index, mainId) {
      this.tabIndex = index
      this.mainId = mainId
      this.getServiceList();
    },

    //获取服务项分类
    async getServiceIconList() {
      const _this = this;
      await serviceArea_allServiceTypeList({}).then(res => {
        if (res.errno === 0) {
          res.data.forEach(item => {
            _this.iconObj[item.id] = item.iconUrl;
            _this.levelObj[item.id] = item.level;
            //判断并取到该服务区没有的项，并添加到列表里，并且是‘A’的不打notHave标记，该标记控制置灰显示
            // if (item.level !== 'C' && _this.serviceIcons.every(it => it.serviceTypeId !== item.id)) {
            //   let temObj = {
            //     serviceAreaId: _this.serviceAreaId,
            //     serviceTypeId: item.id,
            //     serviceTypeName: item.name,
            //     notHave: true,
            //     sort: item.sort,
            //   }
            //   if (item.level === 'A') {
            //     temObj.notHave = false;
            //   }
            //   _this.serviceIcons.push(temObj);
            // } else {
            //   _this.serviceIcons.forEach(it => {
            //     if (it.serviceTypeId === item.id) {
            //       it.sort = item.sort;
            //       return;
            //     }
            //   })
            // }
          })
          // _this.serviceIcons.sort((a, b) => a.sort - b.sort)
          // _this.allServiceList = res.data;
          // if (_this.serviceFlag === undefined || _this.serviceFlag === '') {
          //   _this.serviceFlag = _this.serviceIcons.filter(item => !item.notHave)[0].serviceTypeId;
          // }
          // _this.tempItemList = new Array(Math.ceil(_this.serviceIcons.length / 12))
          // _this.showIconList = true;
        }
      })
    },
    //拉起拨号
    call() {
      if (!this.baseInfo.serviceAreaTel) {
        uni.showToast({
          title: '该服务区暂无可用电话',
          duration: 2000,
          icon: 'none'
        });
        return
      }
      uni.makePhoneCall({
        phoneNumber: this.baseInfo.serviceAreaTel //仅为示例
      });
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
          this.openLoc();
          break;
      }
    },
    openLoc() {
      console.log(this.baseInfo);
      uni.openLocation({
        latitude: parseFloat(this.baseInfo.lat),
        longitude: parseFloat(this.baseInfo.lng),
        name: this.baseInfo.serviceAreaName,
        address: this.baseInfo.address,
        success: function () {
        }
      });
    },
    //选择服务
    selectService(item) {
      if (item.notHave) {
        uni.showToast({
          title: '该服务暂未开放',
          duration: 2000,
          icon: 'none'
        });
        return
      }
      this.serviceFlag = item.serviceTypeId;
      this.typePageParams.pageNum = 1;
      this.getServiceList();
    },
    //触底加载
    listScrollLower() {
      this.typePageParams.pageNum++;
      this.getServiceList(1);
    },
    //收藏
    collect() {
      const _this = this;
      if (this.$store.state.ifLogin) {
        if (_this.baseInfo.isCollected === 1) {
          cancelCollect({collectionId: this.serviceAreaId}).then((res) => {
            if (res.errno === 0) {
              uni.showToast({
                title: '已取消收藏',
                duration: 2000,
                icon: 'none'
              });
              _this.baseInfo.isCollected = 0;
              _this.tabBarList[1].isCollect = false;
              uni.$emit('update', {value: true})
            }
          }).catch((res) => {
          })
        } else {
          addCollect({type: 0, collectionId: this.serviceAreaId}).then((res) => {
            if (res.errno === 0) {
              uni.showToast({
                title: '收藏成功',
                duration: 2000,
                icon: 'none'
              });
              _this.baseInfo.isCollected = 1;
              _this.tabBarList[1].isCollect = true;
              uni.$emit('update', {value: false})
            }
          }).catch((res) => {
          })
        }
      } else {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
      }
    },
    goBuy(item) {
      if (item.serviceTypeId == 7) {
        uni.navigateToMiniProgram({
          appId: 'wx215704b67d86b274',
          path: 'page_index/pages/station/detail?stationId=2'
        })
      } else {
        if (!this.$store.state.ifLogin) {
          uni.navigateTo({
            url: '/pages/loginPage/loginPage'
          })
        } else {
          uni.navigateTo({
            url: `/pages/shop/shopDetails?shopId=${item.id}&goodsType=${item.serviceTypeId}&shopName=${item.shopName}&serviceAreaName=${item.serviceAreaName}&serviceAreaWay=${this.baseInfo.serviceAreaWay}&tel=${item.phone}`
          })
        }
      }

    },

    /**
     * 优惠券轮播改变
     * @param e
     */
    currentChange(e) {
      this.nowCurrent = e.detail.current;
    },
    /**
     * @description: 获取服务区优惠券列表
     * @date: 2023-08-15 20:55:17
     * @params:
     */
    getCouponList() {
      const _this = this;
      getCouponByService({
        serviceId: this.serviceAreaId,
      }).then(res => {
        _this.couponList = res.data;
        _this.couponList.forEach(item => {
          if (item.couponType === 0) {
            item.couponFontSize = `满${item.min}元 减${item.discount}元`.length;
          } else {
            item.couponFontSize = `满${item.min}元 打${Number(item.onSale * 10).toFixed(1)}折`.length;
          }
        })
        console.log(_this.couponList)
      })
    },
    /**
     * @description: 优惠券详情
     * @date: 2023-08-15 21:20:50
     * @params:
     */
    goDetail(item) {
      uni.navigateTo({
        url: `/pages/coupon/couponDetail?couponId=${item.id}&couponState=1`,
      })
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


    onSwiper(e) {
      this.categoryCurrent = e.detail.current;
    },
  },
  onLoad: function (option) {
    this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
    this.locationLng = uni.getStorageSync('longitude');
    this.serviceAreaId = option.serviceAreaId;
    this.getCouponList();
    this.serviceFlag = option.serviceFlag;
    this.getServiceDetail();
    this.currentList = new Array(this.couponList.length);
  },
  onShow() {
  }
}
</script>

<style lang="scss" scoped>
.service-area-detail-body {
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

  .mlr30 {
    margin-left: 30rpx;
    margin-right: 30rpx;
  }

  .ml10 {
    margin-left: 10rpx;
  }

  .area-body-scroll {
    width: 100vw;
    height: calc(100vh - constant(safe-area-inset-bottom) - 128rpx);
    height: calc(100vh - env(safe-area-inset-bottom) - 128rpx);

    .area-body-base-info {
      margin: 0 20rpx 0;
      padding: 38rpx 0;
      width: 710rpx;
      background: #FFFFFF;
      border-radius: 20rpx;

      .base-info-direction {
        .info-direction-name {
          font-size: 32rpx;
          font-weight: bold;
        }

        .info-direction {
          margin-left: 5rpx;
        }
      }

      .base-info-label-list {
        margin-top: 20rpx;

        image {
          width: auto;
          height: 28rpx;
          border-radius: 6rpx;
          margin-left: 10rpx;
        }

      }

      .base-info-high-speed {
        margin-top: 16rpx;
        justify-content: space-between;

        .high-speed-name {
          color: #666666;
        }

        .high-speed-distance {
          color: #666666;
          line-height: 32rpx;
        }
      }

      .base-info-introduction {
        margin-top: 30rpx;
        word-break: break-all;
      }

      .coupon-carousel {
        margin: 20rpx 0 0;
        height: 200rpx;

        .item-currents {
          bottom: 7rpx;
          left: 50%;
          transform: translateX(-50%);
          z-index: 99;

          .item-current {
            width: 8rpx;
            height: 8rpx;
            border-radius: 4rpx;
            background: #ffffff;
            margin: 0 4rpx;

            &.long-style {
              width: 16rpx !important;
            }
          }
        }

        .coupon-swiper {
          z-index: 10;
          width: 710rpx;
          height: 200rpx;

          .coupon-swiper-item {
            width: 710rpx;
            height: 100%;
            box-sizing: border-box;
            padding: 0 30rpx;

            .item-body {
              height: 100%;
              background: url('https://jtminio.chudaoyi.com/hbjt-prod/1p27ij8634dguuwzgla4.png') 0/100% 100% no-repeat;
              border-radius: 15rpx;
              width: 650rpx;
              box-sizing: border-box;

              .item-money {
                height: 40rpx;
                top: 0;
                left: 50%;
                transform: translateX(-50%);
                color: #f75f14;
              }

              .get-coupon {
                width: 204rpx;
                height: 48rpx;
                bottom: 32rpx;
                left: calc(50% - 102rpx);
                background: url(https://jtminio.chudaoyi.com/hbjt-prod/zpdr9uzwky7rt5ex26vl.png) 0/100% no-repeat;
              }

              .coupon-text {
                top: 68rpx;
                width: 650rpx;
                font-size: 28rpx;
                font-style: italic;
                text-align: center;
                color: #ffffff;
              }

            }
          }

        }
      }

      .show-all-content {
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-line-clamp: 2;
        -webkit-box-orient: vertical;
      }

      .icon-list-body-two-row {
        margin-top: 5rpx;

        .icon-list-body {
          flex-wrap: wrap;
          padding: 0 30rpx;

          .icon-detail {
            margin-top: 36rpx;
            width: 16.6666%;
            height: 130rpx;

            .all-day {
              width: 36rpx;
              height: 22rpx;
              top: 0;
              left: 0;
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
            border: 2rpx solid #FF4D6F;
          }

          .grey-out {
            filter: grayscale(1);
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

    .base-info-service-list {
      width: 100vw;
      margin-top: 30rpx;

      .scroll-h {
        width: 750rpx;
        height: 80rpx;
        background: white;
        flex-direction: row;
        white-space: nowrap;
        background: white;
        padding-top: 20rpx;

        .tab-item {
          display: inline-block;
          flex-wrap: nowrap;
          min-width: 33%;
          text-align: center;
        }

        .tab-item-title {
          color: #666666;
          font-size: 28rpx;
          height: 56rpx;
          line-height: 56rpx;
          flex-wrap: nowrap;
          white-space: nowrap;
        }

        .tab-item-title-active {
          color: #3388ff;
          font-weight: 700;
          font-size: 28rpx;

        }

        .line-view {
          background: #3388ff;
          height: 6rpx;
          width: 105rpx;
          border-radius: 2rpx;
          margin: 0 auto;
        }
      }


      .service-list-detail {
        width: 750rpx;
        min-height: 160rpx;
        background: #FFFFFF;
        border-top: 1rpx solid #dcdcdc;
        padding: 40rpx 30rpx;
        position: relative;

        image {
          width: 80rpx;
          height: 80rpx;
          border-radius: 50%;
        }

        .service-list-detail-title {
          margin-left: 19rpx;

          view:first-child {
          }

          view:last-child {
            font-size: 22rpx;
            width: 400rpx;
            color: #666666;
          }
        }

        .go-page-btn {
          min-width: 120rpx;
          height: 46rpx;
          background: #3388FF;
          border-radius: 10rpx;
          font-size: 20rpx;
          font-weight: bold;
          color: #FFFFFF;
          position: absolute;
          right: 30rpx;
          top: calc(50% - 23rpx);
        }
      }

      .service-list-detail:last-child {
        margin-bottom: 100rpx;
      }
    }

    .banner-swiper-box {
      position: relative;

      &.banner-swiper-box0 {
        padding-top: 30rpx;
      }

      .menu-category-dots {
        display: flex;
        position: absolute;
        bottom: 10rpx;
        justify-content: center;
        width: 100%;

        .category-dot {
          width: 8rpx;
          height: 8rpx;
          background: #d9ddde;
          border-radius: 50%;
          margin-right: 8rpx;
        }

        .category-dot-active {
          width: 16rpx;
          height: 8rpx;
          background: white;
          border-radius: 4rpx;
          margin-right: 8rpx;
        }
      }

      .banner-carousel {
        width: 750rpx;
        height: 400rpx;

        .carousel-item {
          overflow: hidden;
          margin: auto;
          display: flex;

          .swiper-image {
            width: 750rpx;
            height: 400rpx;
            margin: auto;
          }
        }
      }


    }


  }

  .base-info-tab-bar {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 750rpx;
    height: calc(constant(safe-area-inset-bottom) + 128rpx);
    height: calc(env(safe-area-inset-bottom) + 128rpx);
    background: #FFFFFF;
    padding: 19rpx 0;
    justify-content: space-between;

    .tab-bar-detail {
      width: 200rpx;
      display: flex;

      .center-all {
        flex-direction: column;

        view {
          font-size: 24rpx;
          color: #666666;
          margin-top: 10rpx;
        }
      }

      image {
        height: 34rpx;
        width: 35rpx;
      }


    }

    .tab-bar-detail:first-child {
      padding-left: 103rpx;
    }

    .tab-bar-detail:nth-child(2) {
      justify-content: center;

    }

    .tab-bar-detail:last-child {
      padding-right: 103rpx;
      justify-content: flex-end;
    }
  }

  .making-a-call {
    height: 94rpx;
    color: #666666;
    border-bottom: 1px solid #E6E6E6;
  }

  .making-a-call-show-number {
    height: 121rpx;
    font-size: 32rpx;

    .call-number {
      font-size: 36rpx;
      margin-left: 29rpx;
      font-weight: bold;
      color: #3388FF;
    }

    image {
      width: 28rpx;
      height: 28rpx;
      margin-left: 31rpx;
    }
  }

  .making-a-call-cancel {
    height: 94rpx;
    font-size: 28rpx;
    background: #FFFFFF;
    margin-bottom: constant(safe-area-inset-bottom);
    margin-bottom: env(safe-area-inset-bottom);
  }
}
</style>

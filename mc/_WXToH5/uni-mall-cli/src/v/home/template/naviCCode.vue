<template name="naviCCode">
  <view class="navi-calss" :style="'height: ' + navigationBarHeight + 'px'" v-if="isHome && !isHide">
    <block v-if="(datas && datas.HasSideBar && (datas.SideBar == 1 || (datas.SideBar == 2 && datas.IsVertical == false) || datas.SideBar == 3 || datas.SideBar == 4)) || datas.NaviLeftStyle != 0 || datas.NaviRightStyle != 0">
      <!-- 自定义头部 -->
      <mc-navbar :head-data="datas" :isNeedDisScroll="isNeedDisScroll" @setMaskState="setMaskState" :leftMenuState="leftMenuState" @setLeftMenuState="setLeftMenuState" @setSideBarOpen="setSideBarOpen"></mc-navbar>
    </block>

    <!-- 侧边栏-- 默认风格 -->
    <block v-if="datas && datas.HasSideBar && datas.SideBar == 1">
      <view :class="leftMenuState" :style="leftmenutop">
        <view class="nav-top">
          <!-- 商场 logo -->
          <view class="log_pic">
            <image class="image" :src="datas.SideBarTopPhoto"></image>
          </view>
        </view>

        <view class="nav_list" :style="navlisttop">
          <block v-for="(item, idx) in datas.SideBarButtonList" :key="idx">
            <block v-if="item.Url">
              <view class="menu dis_flex" @click="changeMall" :data-url="item.Url">
                <image :src="item.Photo" class="menu-pic flex-item"></image>
                <view class="menu-pic-txt box_flex">
                  <image class="_image" :src="item.PhotoForName" :class="!item.PhotoForNameStyle ? 'menu-defult-pic' : ''" v-if="datas.SideBarButtonStyle == 2" :style="item.PhotoForNameStyle"></image>
                  <text class="tit" v-else>{{ item.Name }}</text>
                </view>
              </view>
            </block>
            <block v-else>
              <view class="menu dis_flex">
                <image :src="item.Photo" class="menu-pic flex-item"></image>
                <view class="menu-pic-txt box_flex">
                  <image class="_image" :src="item.PhotoForName" :class="!item.PhotoForNameStyle ? 'menu-defult-pic' : ''" v-if="datas.SideBarButtonStyle == 2" :style="item.PhotoForNameStyle"></image>
                  <text class="tit" v-else>{{ item.Name }}</text>
                </view>
              </view>
            </block>
          </block>
        </view>
      </view>
    </block>

    <!-- 遮罩层 -->
    <block v-if="datas">
      <view :class="maskState" @click="closeMask" @touchstart.stop.prevent="closeMask"></view>
    </block>

    <!--侧边栏--样式2（悬浮式）-->
    <block v-if="datas && datas.HasSideBar && datas.SideBar == 2">
      <view :class="'nav transiton ' + (sideBarOpen ? '' : 'hider') + ' ' + (datas.IsVertical == false && !sideBarOpen ? 'lp0' : '')" :style="mTopStyle">
        <view class="unfold_box">
          <!--是否有竖导航-->
          <block v-if="datas.IsVertical">
            <view class="menu-icon leftMenu-pic1" @click="openSiderBar" :hidden="sideBarOpen">
              <image :src="datas.SideBarOpenIcon" class="pic"></image>
            </view>
          </block>
          <view class="menu-icon leftMenu-close" @click="closeSiderBar">
            <image :src="datas.SideBarCloseIcon" class="pic"></image>
          </view>
        </view>

        <scroll-view scroll-y="true" :catchtouchmove="true" class="nav_com" :style="navComStyle">
          <view v-for="(item, idx) in datas.SideBarButtonList" :key="idx" class="nav_com_item">
            <block v-if="item.Url">
              <view :data-url="item.Url" class="dis_flex nav_com_link" @click="changeMall">
                <view class="leftMenu-pic_con">
                  <image class="_image" :src="item.Photo" :style="'width:' + item.PhotoWidth + 'rpx;height:' + item.PhotoHeight + 'rpx'"></image>
                </view>
                <view class="box_flex">
                  <text class="tit" v-if="datas.SideBarButtonStyle == 1">{{ item.Name }}</text>
                  <view class="pic" v-else>
                    <image class="_image" :src="item.PhotoForName" :class="!item.PhotoForNameStyle ? 'menu-defult-pic' : ''" :style="item.PhotoForNameStyle"></image>
                  </view>
                </view>
              </view>
            </block>
            <block v-else>
              <view class="dis_flex nav_com_link">
                <view class="leftMenu-pic_con">
                  <image class="_image" :src="item.Photo" :style="'width:' + item.PhotoWidth + 'rpx;height:' + item.PhotoHeight + 'rpx'"></image>
                </view>
                <view class="box_flex">
                  <text class="tit" v-if="datas.SideBarButtonStyle == 1">{{ item.Name }}</text>
                  <view class="pic" v-else>
                    <image class="_image" :src="item.PhotoForName" :class="!item.PhotoForNameStyle ? 'menu-defult-pic' : ''" :style="item.PhotoForNameStyle"></image>
                  </view>
                </view>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
    </block>
    <!--侧边栏--样式3-->
    <block v-if="datas && datas.HasSideBar && datas.SideBar == 3">
      <view :class="leftMenuState" :style="navComStyle" @touchmove.stop.prevent>
        <scroll-view scroll-y class="entrance-sidebar" id="scroll_h" :style="{ height: scroll_H ? scroll_H + 'px' : '90%' }">
          <view id="scroll_in_h">
            <!-- #ifdef MP-ALIPAY -->
            <view class="entrance-h3">选择项目</view>
            <view class="entrance-location" v-if="!locationAuth" @click="locationAuthClick">
              <image src="https://i1.mallcoo.cn/sp_mall/77w6c251-e359-4f43-9689-caf751cc7316.png"></image>
              <text>授权定位，选择最近项目</text>
            </view>
            <!-- #endif -->
            <block v-for="(item, idx) in datas.SideBarContent" :key="idx">
              <view class="entrance-dl">
                <view class="entrance-dt">{{ item.City }}</view>
                <block v-for="(child, index) in item.Mall" :key="index">
                  <view class="entrance-dd" :data-id="child.MallId" :data-name="child.MallName" @click="changeMall">{{ child.MallName }}</view>
                </block>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
    </block>

    <!--侧边栏--样式4-->
    <block v-if="datas && datas.HasSideBar && datas.SideBar == 4">
      <view :class="leftMenuState" :style="navComStyle" @touchmove.stop.prevent>
        <scroll-view scroll-y class="entrance-sidebar" :style="{ height: scroll_H ? scroll_H + 'px' : '90%' }">
          <view id="scroll_in_h">
            <block v-for="(item, idx) in datas.SideBarStyle4Content" :key="idx">
              <view class="entrance-dl">
                <view class="entrance-dt">{{ item.City }}</view>
                <block v-for="(child, index) in item.Mall" :key="index">
                  <view class="entrance-dd" :data-id="child.MallId" :data-name="child.MallName" @click="changeMall">{{ child.MallName }}</view>
                </block>
              </view>
            </block>
          </view>
        </scroll-view>
      </view>
    </block>

    <mc-changeMall :isShowModal="isShowModal" :changeMallData="changeMallData" @AcceptLoacationCallBack="AcceptLoacationCallBack"></mc-changeMall>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcChangeMall from '@/components/mc-changeMall/mc-changeMall'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcChangeMall,
    },
    data() {
      return {
        leftmenutop: 'top: 0px',
        statusBarHeight: this.$store.getters.systemInfo.statusBarHeight,
        navigationBarHeight: this.$store.getters.systemInfo.statusBarHeight + 44,
        navlisttop: 'top: 170px',
        mTopStyle: '',
        navComStyle: '',
        maskState: 'mask',
        leftMenuState: 'left_menu',
        sideBarOpen: false,
        isHome: true,
        isUnionpay: this.$store.getters.isInsideWallet,
        isHide: this.$store.getters.isInsideWallet || this.$store.getters.isInsideMcApp,
        scroll_H: 0,
        isNeedDisScroll: true,
        isShowModal: false,
        changeMallData: {},
        locationAuth: false,
      }
    },
    created() {
      if (!this.datas.HasSideBar && this.datas.NaviLeftStyle === 0 && this.datas.NaviRightStyle === 0) {
        this.navigationBarHeight = 0
      }
      const route = getCurrentPages()
      const fullPath = route[route.length - 1].$page.fullPath
      if (!fullPath.includes('v/home/index/index')) {
        //#ifdef MP-ALIPAY
        this.statusBarHeight = this.$store.getters.systemInfo.statusBarHeight + 44
        this.navigationBarHeight = this.statusBarHeight + 44
        if (!this.datas.HasSideBar && this.datas.NaviLeftStyle === 0 && this.datas.NaviRightStyle === 0) {
          this.navigationBarHeight = this.statusBarHeight
        }
        //#endif
        this.isHome = false
      }
      if (this.datas.SideBar == 1) {
        this.leftmenutop = `top: 0px;padding-top: ${this.navigationBarHeight}px;`
        this.navlisttop = `top: ${170 + this.navigationBarHeight}px`
      } else if (this.datas.SideBar == 2) {
        this.mTopStyle = `padding-top:${this.statusBarHeight}px;top: 0px;`
        this.navComStyle = `top:${this.navigationBarHeight}px;padding-top: 26rpx;`
      } else {
        this.navComStyle = `top:${this.navigationBarHeight}px;padding-top: 26rpx;`
      }
      const systemInfo = this.$store.getters.systemInfo
      let safe_b = 20
      if (systemInfo.safeArea && systemInfo.safeArea.bottom) {
        safe_b = systemInfo.safeArea.bottom
      }
      if (systemInfo.screen && systemInfo.screen.height) {
        this.scroll_H = this.$store.getters.systemInfo.screen.height - this.navigationBarHeight - safe_b - 14
      }
      const _this = this
      this.$nextTick(() => {
        const query = uni.createSelectorQuery()
        query
          .select('#scroll_in_h')
          .boundingClientRect()
          .exec((res) => {
            if (res && res[0]) {
              const _h = Math.ceil(res[0].height)
              _this.isNeedDisScroll = _h <= _this.scroll_H
            }
          })
      })
      //#ifdef MP-ALIPAY
      uni.getSetting({
        success(res) {
          console.log(res.authSetting)
          const { location = false } = res.authSetting
          _this.locationAuth = location
          if (location) {
            _this.getLocation()
          }
        },
      })
      //#endif
      //#ifndef MP-ALIPAY
      this.getLocation()
      //#endif
    },
    watch: {
      'datas.SideBarOpen'(val) {
        this.sideBarOpen = val
      },
    },
    methods: {
      locationAuthClick() {
        this.getLocation()
        this.sideBarOpen = false
      },
      getLocation() {
        if (getApp().globalData.hasInitHomeLocation) return
        getApp().globalData.hasInitHomeLocation = true

        if (!this.datas.arr) return
        const arr = this.datas.arr
        const _this = this
        //获取当前位置
        this.$common.getLocation({
          succFunc: async function (res) {
            const { latitude, longitude } = res
            _this.locationAuth = true
            let minDistance = 0
            let nearBy = {}
            arr.map((item) => {
              if (!item.Location) return
              const distance = _this.$common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
              if (minDistance == 0 || minDistance - distance > 0) {
                minDistance = distance
                nearBy = item
              }
            })
            if (_this.$store.getters.mid != nearBy.MallId) {
              const selectMallId = _this.$common.getCookie('selectMallId')
              if (!selectMallId) {
                _this.AcceptLoacationCallBack(nearBy.MallId)
              } else {
                _this.isShowModal = true
                _this.changeMallData = {
                  nearBy,
                }
              }
            }
          },
          fail(err) {
            /* #ifdef MP-ALIPAY */
            _this.locationAuth = false
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: '定位授权失败，请手动开启定位',
            })
            /* #endif */
            console.log(err)
          },
        })
      },
      async AcceptLoacationCallBack(MallId) {
        const _this = this
        _this.$common.setCookie('selectMallId', MallId)
        _this.$store.commit('base/setMid', MallId)
        /* #ifdef MP-ALIPAY */
        await _this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
        /* #endif */
        _this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })
      },
      closeMask() {
        const route = getCurrentPages()
        const fullPath = route[route.length - 1].$page.fullPath
        let key = 'home'
        if (fullPath.search('user') !== -1) {
          key = 'userCenter'
        } else if (fullPath.search('custom') !== -1) {
          key = 'custom'
        } else if (fullPath.search('shopping') !== -1) {
          key = 'shopping'
        } else {
          key = 'home'
        }
        this.$store.dispatch('headSideBar/setMainClass', { mainClass: 'wrap wrap_v2', key: key })
        this.$store.dispatch('headSideBar/setDisScrollPage', false)
        this.maskState = 'mask'
        this.leftMenuState = 'left_menu'
      },
      openSiderBar() {
        this.$store.dispatch('headSideBar/setDisScrollPage', true)
        this.sideBarOpen = true
      },
      closeSiderBar() {
        this.$store.dispatch('headSideBar/setDisScrollPage', false)
        this.sideBarOpen = false
      },
      async changeMall(e) {
        const mallId = e.currentTarget.dataset.id
        const url = e.currentTarget.dataset.url
        if (url) {
          this.$common.goRoutePage({ url, routeType: 'replaceAll' })
        } else if (mallId) {
          this.$common.setCookie('selectMallId', mallId)
          this.$store.commit('base/setMid', mallId)
          /* #ifdef MP-WEIXIN */
          this.switchMall(mallId)
          /* #endif */
          /* #ifdef MP-ALIPAY */
          await this.$store.dispatch('user/aliCardLogin', { LoginType: 1 })
          /* #endif */
          /* #ifndef MP-WEIXIN */
          this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })
          /* #endif */
        } else {
          return
        }
      },
      async switchMall(mid) {
        const currentUrl = `${this.$store.getters.domain}a/home/${mid}`
        const callbackUrl = `v/index/identity?redirectUrl=${encodeURIComponent(currentUrl)}`
        let getOpenIDUrl = `${this.$store.getters.domain}a/user/${mid}/MP/AcceptWeiXinOpenID?`
        getOpenIDUrl += 'callbackUrl=' + encodeURIComponent(callbackUrl)
        getOpenIDUrl += '&mng_homeUrl=' + encodeURIComponent('v/index/identity')
        if (getApp().globalData.IsGroup && !this.$store.getters.wxOpenId && this.$common.isLogin()) {
          this.getGroupOpenId(getOpenIDUrl, mid)
        } else {
          this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replaceAll' })
        }
      },
      getGroupOpenId(getOpenIDUrl, mid) {
        this.$axios({
          url: `${process.env.VUE_APP_API_LITEAPP}/User/GroupOpenIdGet`,
          data: {
            MallID: mid,
          },
        })
          .then((res) => {
            if (res.m == 1 && res.d && res.d.Groups && res.d.Groups.length > 0) {
              let isHaveMall = false
              for (var i in res.d.Groups) {
                if (mid == res.d.Groups[i].MallId) {
                  isHaveMall = true
                }
                this.$common.setWxOpenId(res.d.Groups[i].OpenId, res.d.Groups[i].MallId)
              }
              if (!isHaveMall) {
                this.$common.goRoutePage({ url: getOpenIDUrl, routeType: 'replaceAll' })
              }
            } else {
              this.$common.goRoutePage({ url: getOpenIDUrl, routeType: 'replaceAll' })
            }
          })
          .catch((res) => {
            this.$common.goRoutePage({ url: getOpenIDUrl, routeType: 'replaceAll' })
          })
      },
      setMaskState(val) {
        this.maskState = val
      },
      setLeftMenuState(val) {
        this.leftMenuState = val
      },
      setSideBarOpen(val) {
        this.sideBarOpen = val
      },
      stopTouch() {
        return false
      },
    },
  }
</script>

<style lang="scss" scoped>
  .left_menu {
    transition: all 0.5s ease;
    position: fixed;
    top: 0;
    top: calc(88rpx + constant(safe-area-inset-top));
    top: calc(88rpx + env(safe-area-inset-top));
    left: 0;
    transform: translate(-500rpx, 0);
    z-index: 1000;
    width: 66.66%;
    height: 100%;
    background-color: $block-bg-white;

    &.on {
      transform: translate(0rpx, 0);
    }

    .log_pic {
      width: 280rpx;
      margin: 86rpx auto 0;
      height: 180rpx;
      text-align: center;
      overflow: hidden;

      .image {
        width: 280rpx;
        height: 100%;
      }
    }

    .nav-top {
      padding-bottom: 60rpx;
    }

    .user_pic {
      text-align: center;
      padding: 74rpx 0 0;

      .image {
        width: 140rpx;
        height: 140rpx;
        border: 8rpx solid #eeeeee;
        border-radius: 100%;
      }
    }
  }

  .nav_list {
    position: absolute;
    top: 340rpx;
    bottom: 0;
    left: 0;
    overflow-y: auto;
    width: 100%;

    .menu {
      height: 88rpx;
      padding: 0 0 0 44rpx;
      margin-bottom: 30rpx;

      &:after {
        content: '';
        display: inline-block;
        width: 0;
        height: 100%;
        vertical-align: middle;
      }

      &:last-child {
        margin-bottom: 20rpx;
      }
    }

    .tit {
      margin-left: 16rpx;
      font-size: 32rpx;
      display: inline-block;
      width: 300rpx;
      vertical-align: middle;
      line-height: 40rpx;
    }

    .menu-pic {
      width: 40rpx;
      height: 40rpx;
      vertical-align: middle;
      display: inline-block;
    }

    .menu-pic-txt {
      height: 40rpx;
      display: inline-block;
      vertical-align: middle;
      padding: 0 20rpx;
      min-width: 0;

      ._image {
        height: 100%;
        max-width: 100%;

        &.menu-defult-pic {
          width: 54rpx;
          height: 40rpx;
        }
      }
    }
  }

  .l_nav_icon {
    display: inline-block;
    width: 42rpx;
    height: 42rpx;
    background: no-repeat 0 0;
    background-size: 42rpx;
  }

  /* left-sidebar type2 */
  .wh100,
  .wh100 .indexinner,
  .wh100 .all-scroll,
  .wh100 .wrap,
  .wh100 .swiper {
    height: 100% !important;
    width: 100%;
  }

  /*wh100是首页全屏时控制页面的class*/
  .transiton {
    transition: all 0.5s;
  }

  .nav {
    position: fixed;
    bottom: 0;
    top: 0;
    top: calc(88rpx + constant(safe-area-inset-top));
    top: calc(88rpx + env(safe-area-inset-top));
    left: 0;
    width: 314rpx;
    background-color: rgba(255, 255, 255, 0.9);
    z-index: 100;
  }

  .hider {
    &.nav {
      width: 98rpx;
      overflow: hidden;
    }

    .leftMenu-close {
      display: none;
    }
  }

  .lp0 {
    left: -98rpx;
  }

  .logo {
    width: 70%;
    margin: 0 auto;
    margin-top: 30rpx;
  }

  .unfold_box {
    padding: 8px 0 9px;

    .menu-icon {
      width: 27px;
      height: 27px;
      margin-left: auto;
      margin-right: 22rpx;

      &:before {
        font-size: 46rpx;
        color: #000;
      }

      .pic {
        width: 100%;
        height: 100%;
      }
    }
  }

  .nav_com {
    position: absolute;
    bottom: 0;
    width: 100%;
    overflow-y: auto;
    overflow-x: hidden;

    .nav_com_item {
      .nav_com_link {
        color: $level1-font-color;
        padding: 26rpx 0;

        .leftMenu-pic_con {
          width: 98rpx;
          padding: 0 22rpx;
          text-align: center;

          ._image {
            max-width: 54rpx;
            max-height: 54rpx;
            overflow: hidden;
          }
        }

        .box_flex {
          max-width: 200rpx;
          min-width: 0;

          .tit {
            width: 190rpx;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            word-wrap: break-word;
            display: inline-block;
          }

          .pic {
            max-width: 190rpx;
            height: 54rpx;
            overflow: hidden;

            ._image {
              height: 100%;
              max-width: 100%;

              &.menu-defult-pic {
                width: 72rpx;
                height: 54rpx;
              }
            }
          }
        }
      }

      .tit {
        font-size: 32rpx;
      }
    }
  }

  .nav_com .nav_com_item .tit,
  .nav_com .nav_com_item .tit-en {
    white-space: nowrap;
  }
  @keyframes rollIn {
    0% {
      opacity: 0;
      transform: translate3d(-100%, 0, 0) rotate3d(0, 0, 1, -120deg);
    }

    100% {
      opacity: 1;
      transform: none;
    }
  }

  @keyframes rollOut {
    0% {
      opacity: 1;
    }

    100% {
      opacity: 0;
      transform: translate3d(100%, 0, 0) rotate3d(0, 0, 1, 120deg);
    }
  }

  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }

  .rollIn {
    animation-name: rollIn;
  }

  .mask.on {
    display: block;
    animation: bg_fls 0.5s ease;
    z-index: 99 !important;
  }
  @keyframes bg_fls {
    0% {
      opacity: 0;
    }

    100% {
      opacity: 1;
    }
  }

  .entrance-sidebar {
    padding: 0rpx 64rpx;
    width: 100%;
    height: 90%;
  }

  .entrance-sidebar::-webkit-scrollbar {
    width: 0;
  }

  .entrance-h3 {
    font-size: 34rpx;
    margin-bottom: 32rpx;
    font-weight: 500;
  }

  .entrance-location {
    background: #f2f2f2;
    border-radius: 50rpx;
    display: flex;
    padding: 15rpx 25rpx 15rpx 20rpx;
    width: fit-content;
    align-items: center;
    margin-bottom: 20rpx;

    image {
      width: 32rpx;
      height: 32rpx;
    }

    text {
      font-size: 24rpx;
      color: #191919;
      font-weight: 500;
      margin-left: 10rpx;
    }
  }

  .entrance-current {
    font-size: 22rpx;
    color: #ff9500;
    text-align: center;
    font-weight: 500;
    background: #fff9e6;
    border-radius: 8rpx;
    padding: 5rpx;
    margin-left: 10rpx;
  }

  .entrance-dl {
    padding-bottom: 70rpx;
    word-break: break-all;
  }

  .entrance-dl:first-child {
    padding-top: 24rpx;
  }

  .entrance-dt {
    font-size: 24rpx;
    color: $theme-color;
    line-height: 24rpx;
    padding: 10rpx 0;
  }

  .entrance-dd {
    font-size: 28rpx;
    margin-top: 30rpx;
    padding: 10rpx 0;
  }

  .entrance-dl .entrance-dd:nth-child(2) {
    margin-top: 4rpx;
  }

  .navi-calss {
    position: relative;
    z-index: 100 !important;
    background-color: #fff;
  }

  .quick_hide {
    transition: all 0s !important;
  }
</style>

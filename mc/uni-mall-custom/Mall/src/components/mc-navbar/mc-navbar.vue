<template>
  <view :class="'hd_nav hd_nav_v2 ' + headData.css_pos_sideBar + (headData.isNaviFloat ? ' hd-pFiexd' : '')" :style="'height: ' + navigationBarHeight + 'px'">
    <view :class="maskState + ' ' + '' + (headData.SideBar == 3 ? ' out' : '')">
      <view :style="'height: ' + statusBarHeight + 'px'"></view>
      <view class="header-top bg-white" v-if="isHome" :class="{ 'header-top-space': isH5, 'header-top-noleft': isH5 && !hasLeft && headData.NaviLeftAlign === 1 }">
        <view class="hd_menu_group" :style="flexbetween" :class="{ 'auto-back-icon': isAutoBackIcon }">
          <!--导航是否悬浮1-->
          <!--判断是否左边栏开启，并且是抽屉式 或者是悬浮式侧边栏且竖导航为false，展示侧边栏按钮-->
          <block v-if="hasLeft">
            <view :class="'hd_nav_menu ' + headData.cssSideBar" :headData-url="headData.tImgOpen" @click="menuTap">
              <view class="hd_nav_menu_img" :style="'background-image:url(' + headData.tImgOpen + ')'"></view>
            </view>
          </block>

          <!--右侧功能-->
          <block v-if="!isH5 && headData.NaviRightStyle != 0">
            <view class="hd-left-group" :style="headData.SideBar == 2 && headData.IsVertical == true ? 'padding-left: 98rpx' : ''">
              <block v-if="headData.NaviRightStyle == 1">
                <!-- 自定义功能 -->
                <view class="per_center">
                  <image class="img" :src="headData.NaviRightPhoto" :data-url="headData.Url || ''" @click="gotoPage"></image>
                </view>
              </block>
              <block v-else>
                <!-- 扫一扫 -->
                <block v-if="headData.NaviRightCustomerButton == 1">
                  <view class="icon-scan">
                    <view class="icon-scan_img" @click="scanQRCode"></view>
                  </view>
                </block>
                <!-- 个人中心 -->
                <block v-else>
                  <view class="per_center">
                    <view class="per_center_img" :data-url="headData._CenterUrl || ''" @click="gotoPage"></view>
                  </view>
                </block>
              </block>
            </view>
          </block>
        </view>
        <!-- H5右侧功能单独处理 -->
        <view class="hd_menu_group" v-if="isH5 && headData.NaviRightStyle != 0">
          <!--右侧功能-->
          <view class="hd-left-group" :style="headData.SideBar == 2 && headData.IsVertical == true ? 'padding-left: 98rpx' : ''">
            <block v-if="headData.NaviRightStyle == 1">
              <!-- 自定义功能 -->
              <view class="per_center">
                <image class="img" :src="headData.NaviRightPhoto" :data-url="headData.Url || ''" @click="gotoPage"></image>
              </view>
            </block>
            <block v-else>
              <!-- 扫一扫 -->
              <block v-if="headData.NaviRightCustomerButton == 1">
                <view class="icon-scan">
                  <view class="icon-scan_img" @click="scanQRCode"></view>
                </view>
              </block>
              <!-- 个人中心 -->
              <block v-else>
                <view class="per_center">
                  <view class="per_center_img" :data-url="headData._CenterUrl || ''" @click="gotoPage"></view>
                </view>
              </block>
            </block>
          </view>
        </view>

        <!--文案-->
        <view v-if="headData.NaviLeftStyle != 0" :class="'hd-h1 ' + headData.cssNavi" :style="headData.cssNaviStyle">
          <view class="hd-h1-inner">
            <image
              class="img"
              @load="naviLeftPhotoLoad"
              :style="'width: ' + naviLeftPhotoWidth + 'px;height: ' + naviLeftPhotoHeight + 'px;' + (headData.NaviLeftText ? 'margin-right: 10px;' : '')"
              v-if="headData.NaviLeftPhoto"
              :src="headData.NaviLeftPhoto"
            ></image>
            <text class="hd-span font18" v-if="headData.NaviLeftText">{{ headData.NaviLeftText }}</text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    name: 'McNavbar',
    data() {
      return {
        naviLeftPhotoWidth: 0,
        naviLeftPhotoHeight: 0,
        statusBarHeight: this.$store.getters.systemInfo.statusBarHeight,
        navigationBarHeight: this.$store.getters.systemInfo.statusBarHeight + 44,
        flexbetween: '',
        isHome: true,
        isH5: false,
        isAutoBackIcon: this.$store.getters.isAutoBackIcon,
      }
    },
    created() {
      const route = getCurrentPages()
      const fullPath = route[route.length - 1].$page.fullPath
      //#ifdef MP-ALIPAY
      if (fullPath.split('?')[0] !== '/v/home/index/index') {
        this.statusBarHeight = this.$store.getters.systemInfo.statusBarHeight + 44
        this.navigationBarHeight = this.statusBarHeight + 44
        this.isHome = false
      }
      //#endif
      //#ifndef MP-WEIXIN
      if (!fullPath.includes('v/home/index/index')) {
        this.flexbetween = `width: 100%;display: flex;justify-content: space-between;`
        this.isHome = false
      }
      //#endif
      //#ifdef H5
      this.isH5 = true
      if (this.$store.getters.isInsideWallet) {
        this.isH5 = false
      }
      //#endif
    },
    props: {
      headData: {
        type: Object,
        default: null,
      },
      leftMenuState: {
        default: 'left_menu',
      },
      maskState: {
        default: 'mask',
      },
      sideBarOpen: {
        default: false,
      },
      isNeedDisScroll: {
        default: true,
      },
    },
    computed: {
      hasLeft() {
        return (this.headData.HasSideBar && (this.headData.SideBar == 1 || (this.headData.SideBar == 2 && this.headData.IsVertical == false))) || this.headData.SideBar == 3 || this.headData.SideBar == 4
      },
    },
    methods: {
      menuTap() {
        if (this.leftMenuState === 'left_menu') {
          //模板4时跳转到商场选择页
          if (this.headData.SideBar == 4) {
            var mallListUrl = 'v/home/chooseMall/index'
            this.$common.goRoutePage({ url: mallListUrl })
          } else if (this.headData.SideBar === 2) {
            this.$store.dispatch('headSideBar/setMainClass', { mainClass: 'wrap wrap_v2 wrap_v2_left' })
            this.$emit('setMaskState', 'mask')
            this.$emit('setSideBarOpen', !this.sideBarOpen)
          } else if (this.headData.SideBar === 1) {
            this.$emit('setLeftMenuState', 'left_menu')

            this.$store.dispatch('headSideBar/setMainClass', { mainClass: 'wrap wrap_v2 on' })

            this.$store.dispatch('headSideBar/setDisScrollPage', true)
            this.$emit('setMaskState', 'mask on')
          } else {
            this.$emit('setLeftMenuState', 'left_menu on')

            if (this.headData.SideBar != 3) {
              this.$store.dispatch('headSideBar/setMainClass', { mainClass: 'wrap wrap_v2 on' })
            }

            if (this.isNeedDisScroll) {
              this.$store.dispatch('headSideBar/setDisScrollPage', true)
            }
            this.$emit('setMaskState', 'mask on')
          }
        } else {
          this.$store.dispatch('headSideBar/setMainClass', { mainClass: 'wrap wrap_v2' })
          this.$store.dispatch('headSideBar/setDisScrollPage', false)
          this.$emit('setMaskState', 'mask')
          this.$emit('setLeftMenuState', 'left_menu')
        }
      },

      naviLeftPhotoLoad(e) {
        var width = e.detail.width
        var height = e.detail.height
        this.naviLeftPhotoHeight = 30
        this.naviLeftPhotoWidth = (width * 30) / height
      },
      scanQRCode() {
        this.$common.scanCode({
          scanType: ['barCode', 'qrCode'],
          success: (result) => {
            this.$common.checkIntegral(result, this.$common)
          },
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-navbar.scss';
</style>

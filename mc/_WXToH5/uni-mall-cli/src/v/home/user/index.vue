<template>
  <view :disable-scroll="disabledScrollPage">
    <mc-head title="个人中心"></mc-head>
    <view :style="wrapStyle">
      <view class="bodyClass" :class="mainClass.userCenter" :style="menuBottom + ';' + (globalSetting.BgPhoto ? 'background-image:url(' + globalSetting.BgPhoto + ')' : 'background-color:' + globalSetting.BgColor) + ';' + bottomHeightStyle">
        <view :style="fAdBottom + '; overflow: hidden'">
          <!-- #ifdef MP-ALIPAY -->
          <block v-for="(item, index) in pageJson" :key="'_c' + index">
            <template v-if="item">
              <view :class="IsShowGrayTheme && item.template !== 'bottomMenuCCode' && item.template !== 'floatNaviCCode' && item.template !== 'naviCCode' ? 'greytheme' : ''">
                <mc-template :templateName="item.template" :datas="item" :idx="index" :IsShowGrayTheme="IsShowGrayTheme"></mc-template>
              </view>
            </template>
          </block>
          <!-- #endif -->
          <!-- #ifndef MP-ALIPAY -->
          <block v-for="(item, index) in pageJson" :key="index">
            <template v-if="item">
              <view :class="IsShowGrayTheme && item.template !== 'bottomMenuCCode' && item.template !== 'floatNaviCCode' && item.template !== 'naviCCode' ? 'greytheme' : ''">
                <mc-template :templateName="item.template" :datas="item" :idx="index" :IsShowGrayTheme="IsShowGrayTheme"></mc-template>
              </view>
            </template>
          </block>
          <!-- #endif -->
        </view>
      </view>
    </view>
    <mc-popad current-control="user" current-action="center"></mc-popad>
    <mc-floatad @floatadevent="addfAdBottom" current-control="User" current-action="Center" :bottom="bottomMenuHeight"></mc-floatad>
  </view>
</template>

<script>
  import initPageData from '../src/page/initPageData'
  import mcTemplate from '../components/mc-template/mc-template.vue'
  import { mapGetters } from 'vuex'
  export default {
    name: 'ShoppingHome',
    data() {
      return {
        pageJson: [],
        mainClass: 'wrap wrap_v2',
        mainStyle: '',
        menuBottom: '',
        fAdBottom: '',
        bottomMenuHeight: 0,
        isAddminiShow: false,
        loadPageData: {},
        globalSetting: {
          BgPhoto: null,
          BgColor: null,
        },
      }
    },
    mixins: [initPageData],
    components: {
      mcTemplate,
    },
    computed: {
      ...mapGetters(['disabledScrollPage', 'urlJson']),
      bottomHeightStyle: {
        get() {
          return `padding-bottom: ${this.$store.getters.bottomHeight.userCenter};`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    created() {
      //#ifdef MP-WEIXIN
      this.$store.dispatch('userCard/setCodeJson', {
        qrCodeStyle: `margin-top:${(this.$store.getters.systemInfo.statusBarHeight + 44) / 2}px`,
      })
      //#endif
      //#ifndef MP-WEIXIN
      this.$store.dispatch('userCard/setCodeJson', {
        qrCodeStyle: `margin-top:${this.$store.getters.systemInfo.statusBarHeight / 2}px`,
      })
      //#endif
    },
    onReachBottom() {
      this.$store.dispatch('headSideBar/setReachBottom', 'user')
    },
    onLoad: function () {
      this.initUrl()
      let loadPageData = {
        PageType: 2,
        Platform: 1,
      }
      //#ifdef MP-ALIPAY
      loadPageData = {
        PageType: 2,
        Platform: 12,
        AppId: this.$store.getters.ext.appId,
      }
      //#endif
      //#ifdef MP-WEIXIN
      loadPageData = {
        PageType: 2,
        Platform: 11,
        AppId: this.$store.getters.appId,
      }
      //#endif
      //#ifdef H5
      if (this.$store.getters.isInsideWallet) {
        loadPageData = {
          PageType: 2,
          Platform: 13,
        }
        this.$common.setNavigationBarTitle({
          title: '个人中心',
        })
      }
      if (this.$store.getters.isInsideMcApp) {
        this.$common.setNavigationBarTitle({
          title: '个人中心',
        })
      }
      //#endif

      this.loadPageData = loadPageData
      this.LoadPageData()
    },
    onShow() {
      this.$common.setNavigationBarTitle({
        title: '个人中心',
      })
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>

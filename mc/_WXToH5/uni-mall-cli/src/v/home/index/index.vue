<template>
  <view :disable-scroll="disabledScrollPage">
    <view class="element" style="background: #000"></view>
    <view :style="fAdBottom">
      <view :style="menuBottom">
        <view :class="mainClass.home" :style="mainStyle + bottomHeightStyle">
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
    <mc-addmini :show="isAddminiShow" @closecallback="closecallback"></mc-addmini>
    <mc-moveblock :has-show-gotop="true"></mc-moveblock>
    <mc-popad ref="mcPopAd" current-control="Home" current-action="Index"></mc-popad>
    <mc-floatad ref="mcFloatAd" @floatadevent="addfAdBottom" current-control="Home" current-action="Index" :bottom="bottomHeight"></mc-floatad>
    <mc-official-account></mc-official-account>
  </view>
</template>

<script>
  import initPageData from '../src/page/initPageData'
  import mcTemplate from '../components/mc-template/mc-template.vue'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageJson: [],
        mainStyle: '',
        menuBottom: '',
        fAdBottom: '',
        bottomMenuHeight: '',
        isAddminiShow: false,
        loadPageData: {},
      }
    },
    mixins: [initPageData],
    components: {
      mcTemplate,
    },
    computed: {
      ...mapGetters(['mainClass', 'bottomHeight', 'disabledScrollPage', 'isInsideWallet', 'urlJson']),
      bottomHeightStyle: {
        get() {
          return `padding-bottom: ${this.$store.getters.bottomHeight.home};`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    onReady: function () {
      //#ifdef MP-ALIPAY
      my.hideBackHome()
      //#endif
    },
    onLoad() {
      this.initUrl()

      let loadPageData = {
        PageType: 1,
        Platform: 1,
      }
      //#ifdef MP-ALIPAY
      loadPageData = {
        PageType: 1,
        Platform: 12,
        AppId: this.$store.getters.ext.appId,
      }
      //#endif
      //#ifdef MP-WEIXIN
      loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: this.$store.getters.ext.appId,
      }
      //#endif
      //#ifdef H5
      if (this.$store.getters.isInsideWallet) {
        loadPageData = {
          PageType: 1,
          Platform: 13,
        }
      }
      //#endif

      this.loadPageData = loadPageData
      this.LoadPageData()
    },
    onShow() {
      //#ifdef H5
      if (this.isInsideWallet) {
        // eslint-disable-next-line no-undef
        upsdk.pluginReady(() => {
          // eslint-disable-next-line no-undef
          upsdk.setTitleStyle({
            backBtnVisible: '0',
          })
        })
      }
      this.setPageTitle()
      //#endif
      //#ifdef MP-ALIPAY
      this.$store.dispatch('headSideBar/setAutoBackIcon', true)
      // 待填坑（支付宝首页导航返回icon无法去除）
      // const pages = getCurrentPages()
      // if (pages[pages.length - 1].$id !== 1) {
      //   this.$store.dispatch('headSideBar/setAutoBackIcon', true)
      // } else {
      //   this.$store.dispatch('headSideBar/setAutoBackIcon', false)
      // }
      //#endif
    },
    onShareAppMessage: function () {
      return this.shareData
    },
    onReachBottom() {
      this.$store.dispatch('headSideBar/setReachBottom', 'home')
    },
    onPullDownRefresh() {
      this.onPullDownRefresh(true)
    },
    methods: {
      async setPageTitle() {
        const res = await this.$axios({
          url: 'api/home/Mall/Get',
          data: {
            ID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.$common.setNavigationBarTitle({
            title: res.d.Name,
          })
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import '@/v/home/assets/css/home.scss';
  @import '@/v/home/assets/css/user.scss';

  .wrap {
    background-repeat: no-repeat;
    background-size: 100% auto;
  }

  .vhide {
    width: 0;
    height: 0;
    visibility: hidden;
  }

  .quick_hide {
    transition: all 0s !important;
  }
</style>

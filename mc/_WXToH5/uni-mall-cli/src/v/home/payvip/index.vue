<template>
  <view :disable-scroll="disabledScrollPage">
    <view class="element" style="background: #000"></view>
    <view :style="fAdBottom">
      <view :style="menuBottom">
        <view :class="mainClass.payvip" :style="mainStyle + bottomHeightStyle">
          <!-- #ifdef MP-ALIPAY -->
          <block v-for="(item, index) in pageJson" :key="'_c' + index">
            <template v-if="item">
              <view :class="IsShowGrayTheme && item.template !== 'bottomMenuCCode' && item.template !== 'payMemberBottomCCode' && item.template !== 'floatNaviCCode' && item.template !== 'naviCCode' ? 'greytheme' : ''">
                <mc-template :templateName="item.template" :datas="item" :idx="index"></mc-template>
              </view>
            </template>
          </block>
          <!-- #endif -->
          <!-- #ifndef MP-ALIPAY -->
          <block v-for="(item, index) in pageJson" :key="index">
            <template v-if="item">
              <view :class="IsShowGrayTheme && item.template !== 'bottomMenuCCode' && item.template !== 'payMemberBottomCCode' && item.template !== 'floatNaviCCode' && item.template !== 'naviCCode' ? 'greytheme' : ''">
                <mc-template :templateName="item.template" :datas="item" :idx="index"></mc-template>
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
        bottomMenuHeight: 0,
        isAddminiShow: false,
        loadPageData: {},
        pageTitle: '',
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
      ...mapGetters(['mainClass', 'bottomHeight', 'disabledScrollPage', 'payvipShareData', 'urlJson']),
      bottomHeightStyle: {
        get() {
          return `padding-bottom: ${this.$store.getters.bottomHeight.payvip};`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    onLoad: function () {
      this.initUrl()
      const loadPageData = {
        PageType: 6,
        Platform: 0,
      }
      this.loadPageData = loadPageData
      this.LoadPageData((res) => {
        if (res.pageTitle) {
          this.pageTitle = res.pageTitle
          this.$common.setNavigationBarTitle({
            title: res.pageTitle,
          })
        }
      })
    },
    onUnload() {
      this.$store.dispatch('headSideBar/setDefaultHead', 'custom')
    },
    onShareAppMessage: function () {
      return this.payvipShareData
    },
    onReachBottom() {
      this.$store.dispatch('headSideBar/setReachBottom', 'custom')
    },
    onPullDownRefresh() {
      this.onPullDownRefresh()
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>

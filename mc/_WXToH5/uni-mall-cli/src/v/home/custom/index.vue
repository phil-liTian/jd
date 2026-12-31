<template>
  <view :disable-scroll="disabledScrollPage">
    <mc-head :title="pageTitle"></mc-head>
    <view :style="wrapStyle">
      <view class="bodyClass" :class="mainClass.custom" :style="menuBottom + ';' + (globalSetting.BgPhoto ? 'background-image:url(' + globalSetting.BgPhoto + ')' : 'background-color:' + globalSetting.BgColor) + ';' + bottomHeightStyle">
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
    <mc-addmini :show="isAddminiShow" @closecallback="closecallback"></mc-addmini>
    <mc-moveblock :has-show-gotop="true"></mc-moveblock>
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
      ...mapGetters(['mainClass', 'bottomHeight', 'disabledScrollPage', 'urlJson']),
      bottomHeightStyle: {
        get() {
          return `padding-bottom: ${this.$store.getters.bottomHeight.custom};`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    onLoad: function (options) {
      let id = null
      if (options) {
        id = options.id
      }
      this.initUrl()
      const loadPageData = {
        PageID: id,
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
      return this.shareData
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

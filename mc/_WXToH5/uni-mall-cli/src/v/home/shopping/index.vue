<template>
  <view :disable-scroll="disabledScrollPage">
    <mc-head :backdelta="1" homeurl="123123" :title="pageTitle"></mc-head>
    <view :style="wrapStyle">
      <view class="bodyClass" :class="mainClass.shopping" :style="menuBottom + ';' + (globalSetting.BgPhoto ? 'background-image:url(' + globalSetting.BgPhoto + ')' : 'background-color:' + globalSetting.BgColor) + ';' + bottomHeightStyle">
        <view :style="fAdBottom + '; overflow: hidden'">
          <!-- 首页搜索 -->
          <view class="search" :class="isfixedsearch ? 'fixedsearch' : ''" :style="topheight" id="searchbox">
            <view class="search-inner" :style="isfixedsearch ? topheight : ''">
              <view class="serch-input" @click="bindlinkto">
                <text class="Sicon-glass iconimg"></text>
                <text class="tips f_color999">搜索好物、旺铺</text>
              </view>
            </view>
          </view>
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
    name: 'ShoppingHome',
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
        searchHeight: 0,
        isfixedsearch: false,
        topheight: '',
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
          return `padding-bottom: ${this.$store.getters.bottomHeight.shopping};`
        },
        set(val) {
          this.bottomMenuHeight = val
        },
      },
    },
    onLoad() {
      this.initUrl()
      const loadPageData = {
        PageType: 5,
        Platform: 0,
        IsReturnDefault: true,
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
      this.$store.dispatch('headSideBar/setDefaultHead', 'shopping')
    },
    onShareAppMessage() {
      return this.shareData
    },

    onReachBottom() {
      this.$store.dispatch('headSideBar/setReachBottom', 'shopping')
    },
    onPullDownRefresh() {
      this.onPullDownRefresh()
    },
    methods: {
      //搜索
      bindlinkto() {
        const url = 'v/shopping/search'
        this.$common.goRoutePage({ url })
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>

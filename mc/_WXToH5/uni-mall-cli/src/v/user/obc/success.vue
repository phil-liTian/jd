<template>
  <view>
    <mc-head title="开卡" :showBack="false"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <mc-resulttip statusText="提交成功" :describeText="tip" defaultBtnText="个人中心" :primaryBtnText="coutdown" @defaultevent="goBack" @primaryevent="goBack1"> </mc-resulttip>

      <mc-popgift :showPopGift="showPopGift" :isCustomCloseFun="isCustomCloseFun" :describeText="popGiftTitle" btnText="立即领取" @btnevent="getGift" @btnCustomClose="btnCustomClose"></mc-popgift>
    </view>
  </view>
</template>

<script>
  import store from '@/store/index'
  import appNative from '@/libs/utils/util/appNative'
  export default {
    data() {
      return {
        coutdown: '返回 (5)',
        showPopGift: false,
        isCustomCloseFun: true,
        popGiftTitle: '恭喜您获得一个新人大礼包！',
        backUrl: '',
        gotoUrl: '',
        giftUrl: '',
        n_SuccessPage: 5,
        tip: '',
        t_SuccessPage: '',
        t_UserGiftPackage: '',
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const opts = this.$Route.query
      this.getForOpenCard()
      this.backUrl = (opts.redirectUrl && decodeURIComponent(opts.redirectUrl)) || this.$store.getters.homePageUrl
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      if (this.n_SuccessPage > 0) {
        this.timedCount()
      }
      if (this.giftUrl == '') {
        this.t_UserGiftPackage = setInterval(() => {
          this.getUserGiftPackage()
        }, 2000)
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
      clearInterval(this.t_SuccessPage)
      clearInterval(this.t_UserGiftPackage)
    },
    onUnload() {
      clearInterval(this.t_SuccessPage)
      clearInterval(this.t_UserGiftPackage)
    },
    methods: {
      async getUserGiftPackage() {
        const res = await this.$axios({
          url: 'api/user/user/GetUserGiftPackage',
          data: {
            MallID: this.$store.getters.mid,
            GiftPackageType: 1,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.length > 0) {
          for (let i = 0; i < res.d.length; i++) {
            if (!res.d[i].IsGet) {
              clearInterval(this.t_SuccessPage) //页面5s倒计时
              clearInterval(this.t_UserGiftPackage) //新人礼包2s钟调用一次
              var url = `/v/marketing/promotion/detail?id=${res.d[i].GiftPackageRefID}&giftPackageID=${res.d[i].GiftPackageRefID}`
              this.showPopGift = true
              this.giftUrl = url
            }
          }
        } else {
          clearInterval(this.t_UserGiftPackage) //新人礼包2s钟调用一次
        }
      },
      //页面5s倒计时
      timedCount() {
        this.t_SuccessPage = setInterval(() => {
          let n_SuccessPage = this.n_SuccessPage

          if (n_SuccessPage === 0) {
            clearInterval(this.t_SuccessPage)
            if (store.getters.isInsideMcApp_Android) {
              appNative.goBackHome()
              return
            }
            this.$common.goRoutePage({ url: this.backUrl, routeType: 'replaceAll' })
            return false
          }

          this.coutdown = '返回 (' + n_SuccessPage-- + ')'
          this.n_SuccessPage = n_SuccessPage
        }, 1000)
      },
      getGift() {
        this.showPopGift = false
        this.$common.goRoutePage({ url: this.giftUrl, routeType: 'replaceAll' })
      },
      goBack() {
        this.$common.goRoutePage({ url: '/v/home/user/index', routeType: 'replaceAll' })
      },
      goBack1() {
        if (store.getters.isInsideMcApp_Android) {
          appNative.goBackHome()
          return
        }
        this.$common.goRoutePage({ url: this.backUrl, routeType: 'replaceAll' })
      },
      btnCustomClose() {
        this.showPopGift = false //页面5s倒计时
        this.t_SuccessPage = setInterval(() => {
          var n_SuccessPage = this.n_SuccessPage

          if (n_SuccessPage === 0) {
            if (store.getters.isInsideMcApp_Android) {
              appNative.goBackHome()
              return
            }
            this.$common.goRoutePage({ url: this.backUrl, routeType: 'replaceAll' })
            return false
          }

          this.coutdown = '返回 (' + n_SuccessPage-- + ')'
          this.n_SuccessPage = n_SuccessPage
        }, 1000)
      },
      async getForOpenCard() {
        const defaultTip = '会员卡预计15分钟内开通完成'
        const res = await this.$axios({
          url: `api/user/mallcardsetting/GetForOpenCard`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.IsRegisterOpenCard) {
            this.tip = res.d.OpenSuccsessTip || defaultTip
          } else {
            this.tip = res.d.RegisterSuccessTip || defaultTip
          }
        } else {
          this.tip = defaultTip
        }
      },
    },
  }
</script>

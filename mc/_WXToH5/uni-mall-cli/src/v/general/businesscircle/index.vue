<template>
  <view>
    <view class="wrap" v-if="!isMiniprogram">
      <view class="error-banner">
        <image class="img" src="https://i1.mallcoo.cn/sp_mall/67nei057-e732-467b-a0d8-3016cca9f9e7.png" />
      </view>
      <view class="error-tip">此功能仅支持小程序使用</view>
    </view>
    <view class="wrap" v-if="isYSF">
      <view class="error-banner">
        <image class="img" src="https://i1.mallcoo.cn/sp_mall/67nei057-e732-467b-a0d8-3016cca9f9e7.png" />
      </view>
      <view class="error-tip"><UPButton @click="openYunpayPoint" scope="scope.paybonus">开通支付即积分</UPButton></view>
    </view>
    <view class="grp pagebottom190" v-if="isWx">
      <view class="autointe">
        <image src="http://i1.mallcoo.cn/sp_mall//61g1zafe-adae-4339-8277-4c634fd0c21b.png" class="round animated infinite"></image>
        <image src="http://i1.mallcoo.cn/sp_mall//6ag2z2af-b181-4b43-9f29-cb092660830a.png" class="exchange"></image>
        <text class="word">正在为您准备开启微信支付自动{{ jifen }}</text>
      </view>
    </view>
  </view>
</template>

<script>
  //#ifdef H5
  import Vue from 'vue'
  import vueCupUi from '@/static/js/unionpay/vue-cup-ui.common.js'
  import '@/static/css/unionpay/vue-cup-ui.css'
  if (window.isInsideWallet) {
    Vue.use(vueCupUi)
  }
  //#endif
  import { wxbusinesscircle } from './wxbusinesscircle'
  export default {
    data() {
      return {
        IsAuthorized: false,
        stateTips: '自动积分',
        isFirstIn: true,
        isMiniprogram: true,
        isWx: false,
        isYSF: this.$store.getters.isInsideWallet,
        showYsfBtn: false,
      }
    },
    mixins: [wxbusinesscircle],
    methods: {
      async getIsAuthorized() {
        let _url = ''
        //#ifdef MP-ALIPAY
        _url = 'api/user/Alipay/AutoIntegralQuery'
        //#endif
        //#ifdef H5
        if (this.$store.getters.isInsideWallet) {
          _url = 'api/user/Yunshanfu/AutoIntegralQuery'
        }
        //#endif
        const res = await this.$axios({
          url: _url,
          data: {
            AppID: this.$store.getters.appId,
            MallID: this.$store.getters.mid,
            OpenID: this.$store.getters.miniOpenId,
            UID: this.$store.getters.uid,
            SignID: this.$store.getters.signId,
            Header: {
              Token: this.$store.getters.token,
            },
          },
        })
        if (res && res.m === 1) {
          this.IsAuthorized = res.d.IsAuthorized
          if (this.IsAuthorized) {
            this.stateTips = '用户已启用自动积分...'
            if (this.isYSF) {
              this.showYsfBtn = true
            } else {
              this.goDetail()
            }
          } else {
            this.stateTips = '开通自动积分...'
            if (this.isYSF) {
              this.showYsfBtn = true
            } else {
              this.openPayPoint()
            }
          }
        } else {
          this.IsAuthorized = false
        }
      },
      openPayPoint() {
        const _this = this
        my.getAuthCode({
          scopes: ['mall_vip_points'],
          success: async () => {
            const res = await _this.$axios({
              url: 'api/user/Alipay/AutoIntegralAuth',
              data: {
                AppID: _this.$store.getters.appId,
                MallID: _this.$store.getters.mid,
                OpenID: _this.$store.getters.miniOpenId,
                UID: _this.$store.getters.uid,
                SignID: _this.$store.getters.signId,
                Scope: 'mall_vip_points',
                Header: {
                  Token: _this.$store.getters.token,
                },
              },
            })
            if (res && res.m === 1) {
              this.IsAuthorized = true
              this.stateTips = '开通自动积分成功...'
              this.goDetail()
            }
          },
        })
      },
      openYunpayPoint(result) {
        const _this = this
        if (result.code) {
          this.$axios({
            url: 'api/user/Yunshanfu/AutoIntegralAuth',
            data: {
              AppID: this.$store.getters.appId,
              MallID: this.$store.getters.mid,
              OpenID: this.$store.getters.miniOpenId,
              UID: this.$store.getters.uid,
              SignID: this.$store.getters.signId,
              AuthCode: result.code,
              Header: {
                Token: this.$store.getters.token,
              },
            },
          }).then((res) => {
            if (res && res.m === 1) {
              this.IsAuthorized = true
              this.stateTips = '开通自动积分成功...'
              uni.showModal({
                content: '开通自动积分成功',
                success: function (res) {
                  _this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replace' })
                },
              })
            }
          })
        }
      },
      async getMallCard() {
        this.stateTips = '检查用户是否开卡...'
        const res = await this.$axios({
          url: 'api/user/user/GetMallCardInfo',
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.stateTips = '用户已开卡，检查是否启用自动积分...'
          this.getIsAuthorized()
        } else {
          if (res.m === 403) {
            this.gotoOBC()
          } else {
            const msg = this.$common.errMsg(res.e)
            this.$common.showToast(msg)
          }
        }
      },
      gotoOBC() {
        const localurl = 'v/general/businesscircle/index'
        const url = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(localurl)
        this.$common.goRoutePage({ url, routeType: 'replace' })
      },
      async goDetail() {
        this.isFirstIn = false
        const _this = this
        const res = await this.$axios({
          url: 'api/user/Alipay/GetAlipayMallID',
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          const AlipayMallId = res.d.AlipayMallID
          my.navigateToMiniProgram({
            appId: '2021002120625430',
            path: 'pages/index/index',
            extraData: {
              mallId: AlipayMallId,
            },
          })
        }
        setTimeout(() => {
          _this.$common.goRoutePage({ url: 'v/home/index/index', routeType: 'replace' })
        }, 300)
      },
      goPointDetail() {
        this.$common.goRoutePage({ url: 'v/user/point/list/index' })
      },
    },
    onShow() {
      // #ifdef MP-ALIPAY
      this.isMiniprogram = true
      if (!this.isFirstIn) return
      if (!this.$store.getters.token) {
        this.$common.goAuthPage()
        return
      }
      this.getMallCard()
      // #endif
      // #ifdef H5
      if (this.$store.getters.isInsideWallet) {
        this.isMiniprogram = true
        if (!this.isFirstIn) return
        if (!this.$store.getters.token) {
          this.$common.goAuthPage()
          return
        }
        this.getMallCard()
      } else {
        this.isMiniprogram = false
      }
      // #endif
      // #ifdef MP-WEIXIN
      this.isMiniprogram = true
      this.isWx = true
      if (!this.isFirstIn) return
      this.initwx()
      // #endif
    },
  }
</script>

<style lang="scss" scoped>
  .error-banner {
    padding: 59px 0 0;
    text-align: center;
  }

  .error-banner .img {
    width: 111px;
    height: 128px;
    margin: 0 auto;
    vertical-align: middle;
  }

  .error-tip {
    margin-top: 14px;
    font-size: 14px;
    font-weight: bold;
    color: #90939a;
    text-align: center;
  }

  .autointe {
    text-align: center;
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 100%;
    margin-top: -40rpx;
    .round {
      display: block;
      width: 213rpx;
      height: 163rpx;
      margin: 0 auto 100rpx;
      animation-name: round;
      transform-origin: center bottom;
    }
    .exchange {
      display: block;
      width: 214rpx;
      height: 56rpx;
      margin: 32rpx auto 56rpx;
    }
    .word {
      color: #999;
      font-size: 28rpx;
    }
  }
  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }
  .animated.infinite {
    animation-iteration-count: infinite;
  }
  @keyframes round {
    0% {
      transform: translate3d(0);
    }
    40% {
      transform: translate3d(0, 40px, 0);
    }
  }
  .grp {
    padding-bottom: 140rpx;
  }
  .pagebottom190 {
    padding-bottom: 120rpx !important;
  }
  @media only screen and (device-width: 375px) and (device-height: 812px) and (-webkit-device-pixel-ratio: 3) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }

  @media only screen and (device-width: 414px) and (device-height: 896px) and (-webkit-device-pixel-ratio: 2) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }

  @media only screen and (device-width: 414px) and (device-height: 896px) and (-webkit-device-pixel-ratio: 3) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }
</style>

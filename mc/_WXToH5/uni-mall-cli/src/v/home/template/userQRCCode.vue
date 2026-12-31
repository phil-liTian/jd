<template name="userQRCCode">
  <view>
    <!-- 遮罩层 -->
    <view :class="'mask ' + (hideCodeR ? 'dis_none' : 'dis_block')" @touchmove="true" @click="codeClose"></view>

    <!-- 扫码-弹窗 -->
    <view class="card-QRCode" :style="codeJson.qrCodeStyle" :hidden.sync="hideCodeR" @touchmove="true">
      <view class="card-QRCode-con font16">
        <view class="text">
          <text>No.{{ codeJson.cardNo }}</text>
          <text class="ckind" v-if="codeJson.cardTitle != ''">{{ codeJson.cardTitle }}</text>
        </view>
        <view :class="codeJson.codeDisable ? 'card-QRCode-dis' : ''">
          <view class="barbox">
            <image :src="codeJson.barCodeUrl" :class="'two-QRCode ' + (qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
            <view class="sk-circle sk-circleQr" v-if="qrCodeShowLoading">
              <view :class="'sk-circle' + i + ' sk-child'" v-for="i in 12" :key="i"></view>
            </view>
          </view>
          <view class="refreshbox" v-if="codeJson.RefreshTime > 0" @click="getMallCardNew" data-type="1">
            <image class="images" src="https://i1.mallcoo.cn/sp_mall/64nai3d8-0f5d-4fc3-b6bc-1c6a3e814217.png"></image>
            <text class="freshtext">每{{ codeJson.RefreshTime }}秒自动刷新</text>
          </view>
          <image :src="codeJson.qrCodeUrl" :class="'thr-QRCode ' + (qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
          <view class="sk-circle" v-if="qrCodeShowLoading">
            <view :class="'sk-circle' + i + ' sk-child'" v-for="i in 12" :key="i"></view>
          </view>
          <view class="la-ball-pulse la-2x">
            <view></view>
            <view></view>
            <view></view>
          </view>
        </view>
        <view class="card-QRCode-num" v-if="!!codeJson.VerificationCode"
          >验证码：<text :class="codeJson.codeDisable ? 'card-QRCode-num-disabled' : ''">{{ codeJson.VerificationCode }}</text></view
        >
        <view class="card-QRCode-tips font14 f_color999">使用时请将此页面出示给工作人员</view>
        <view class="disconinfo" v-if="codeJson.codeDisable">{{ codeJson.statusname }}</view>
      </view>
      <view class="Sicon-close-wrap" @click="codeClose">
        <view class="uiconfont uicon-close close-i"></view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    computed: {
      ...mapGetters(['codeJson']),
    },
    props: {
      hideCode: {
        default: true,
      },
    },
    data() {
      return {
        setListInterval: null,
        qrCodeShowLoading: false,
        hideCodeR: true,
      }
    },
    watch: {
      hideCode(val) {
        if (val instanceof Object) {
          this.hideCodeR = val.codeHide
        } else {
          if (!val) {
            this.getMallCard()
          }
          this.hideCodeR = val
        }
      },
    },
    methods: {
      codeClose() {
        this.$emit('closeCode')
        this.hideCodeR = true
        clearInterval(this.setListInterval)
      },
      async getMallCard() {
        var postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: 'api/user/MallCard/Get',
          data: postData,
        })
        if (res && res.m === 1 && res.d) {
          const data = res.d

          if (data != null) {
            const barCode = encodeURIComponent(data.BarCode)
            const qrCode = encodeURIComponent(data.QrCode)
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode

            if (!this.$common.isNullOrEmpty(barCode)) {
              barCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateBarCode?code=' + barCode + '&w=710&h=140'
            }

            if (!this.$common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = this.$store.getters.domain + 'a/home/' + this.$store.getters.mid + '/service/CreateQrCode?code=' + qrCode + '&w=440&h=440'
            }

            const codeJson = this.$store.getters.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.codeHide = false
            codeJson.RefreshTime = this.$common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            codeJson.VerificationCode = data.VerificationCode
            this.$store.dispatch('userCard/setCodeJson', codeJson)

            if (data.RefreshTime > 0) {
              clearInterval(this.setListInterval)
              this.setListInterval = setInterval(() => {
                this.getMallCardNew()
              }, data.RefreshTime * 1000)
            }
          } else {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          }
        }
      },
      getMallCardNew() {
        this.qrCodeShowLoading = true
        setTimeout(() => {
          this.qrCodeShowLoading = false
        }, 1000)
        this.getMallCard()
      },
    },
  }
</script>

<style lang="scss">
  /*使用会员卡*/
  .card-QRCode {
    position: fixed;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    -webkit-transform: translate(-50%, -50%);
    width: 654rpx;
    z-index: 10000;
  }
  .card-QRCode-dis {
    opacity: 0.4;
    position: relative;
  }

  .mask {
    z-index: 9999;
  }

  .card-QRCode-con {
    position: relative;
    background-color: $block-bg-white;
    border-radius: 32rpx;
    padding: 62rpx 64rpx 76rpx 66rpx;
    text-align: center;
    .text {
      color: $black;
    }
    .two-QRCode {
      width: 524rpx;
      height: 134rpx;
    }
    .refreshbox {
      width: 524rpx;
      height: 44rpx;
      margin: 0 auto;
      display: inline-block;
      .images {
        width: 21rpx;
        height: 21rpx;
        margin: 10rpx 10rpx 0 0;
      }
      .freshtext {
        font-size: 24rpx;
        color: #999;
      }
    }
    .thr-QRCode {
      display: block;
      width: 248rpx;
      height: 248rpx;
      margin: 0 auto 56rpx;
    }
    .qrcodeshow {
      opacity: 0.1;
    }
    .ckind {
      margin-left: 16rpx;
    }
    .barbox {
      padding: 38rpx 0 40rpx;
      background-color: $block-bg-white;
    }
    .card-QRCode-num {
      color: $black;
      font-size: 36rpx;
      word-break: break-word;
      font-weight: 600;
    }
    .card-QRCode-num-disabled {
      text-decoration: line-through;
    }
    .card-QRCode-tips {
      background-color: $block-bg-white;
      padding-top: 16rpx;
      line-height: 36rpx;
    }
    .disconinfo {
      background: rgba(0, 0, 0, 0.6);
      border-radius: 32px;
      width: 192rpx;
      padding: 24rpx 0;
      text-align: center;
      color: #fff;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
    }
  }

  .Sicon-close-wrap {
    padding-top: 126rpx;
    text-align: center;
    width: 654rpx;
    .uiconfont.close-i {
      font-size: 80rpx;
      color: #fff;
      width: 80rpx;
      display: inline-block;
    }
  }
  .sk-circle {
    width: 40rpx;
    height: 40px;
    position: absolute;
    margin: 100rpx auto;
    top: 43%;
    left: 47%;
    .sk-child {
      width: 100%;
      height: 100%;
      position: absolute;
      left: 0;
      top: 0;
    }
    .sk-child:before {
      content: '';
      display: block;
      margin: 0 auto;
      width: 15%;
      height: 15%;
      background-color: $theme-color;
      border-radius: 100%;
      -webkit-animation: sk-circleBounceDelay 1.2s infinite ease-in-out both;
      animation: sk-circleBounceDelay 1.2s infinite ease-in-out both;
    }
    .sk-circle2 {
      -webkit-transform: rotate(30deg);
      -ms-transform: rotate(30deg);
      transform: rotate(30deg);
    }
    .sk-circle3 {
      -webkit-transform: rotate(60deg);
      -ms-transform: rotate(60deg);
      transform: rotate(60deg);
    }
    .sk-circle4 {
      -webkit-transform: rotate(90deg);
      -ms-transform: rotate(90deg);
      transform: rotate(90deg);
    }
    .sk-circle5 {
      -webkit-transform: rotate(120deg);
      -ms-transform: rotate(120deg);
      transform: rotate(120deg);
    }
    .sk-circle6 {
      -webkit-transform: rotate(150deg);
      -ms-transform: rotate(150deg);
      transform: rotate(150deg);
    }
    .sk-circle7 {
      -webkit-transform: rotate(180deg);
      -ms-transform: rotate(180deg);
      transform: rotate(180deg);
    }
    .sk-circle8 {
      -webkit-transform: rotate(210deg);
      -ms-transform: rotate(210deg);
      transform: rotate(210deg);
    }
    .sk-circle9 {
      -webkit-transform: rotate(240deg);
      -ms-transform: rotate(240deg);
      transform: rotate(240deg);
    }
    .sk-circle10 {
      -webkit-transform: rotate(270deg);
      -ms-transform: rotate(270deg);
      transform: rotate(270deg);
    }
    .sk-circle11 {
      -webkit-transform: rotate(300deg);
      -ms-transform: rotate(300deg);
      transform: rotate(300deg);
    }
    .sk-circle12 {
      -webkit-transform: rotate(330deg);
      -ms-transform: rotate(330deg);
      transform: rotate(330deg);
    }
    .sk-circle2:before {
      -webkit-animation-delay: -1.1s;
      animation-delay: -1.1s;
    }
    .sk-circle3:before {
      -webkit-animation-delay: -1s;
      animation-delay: -1s;
    }
    .sk-circle4:before {
      -webkit-animation-delay: -0.9s;
      animation-delay: -0.9s;
    }
    .sk-circle5:before {
      -webkit-animation-delay: -0.8s;
      animation-delay: -0.8s;
    }
    .sk-circle6:before {
      -webkit-animation-delay: -0.7s;
      animation-delay: -0.7s;
    }
    .sk-circle7:before {
      -webkit-animation-delay: -0.6s;
      animation-delay: -0.6s;
    }
    .sk-circle8:before {
      -webkit-animation-delay: -0.5s;
      animation-delay: -0.5s;
    }
    .sk-circle9:before {
      -webkit-animation-delay: -0.4s;
      animation-delay: -0.4s;
    }
    .sk-circle10:before {
      -webkit-animation-delay: -0.3s;
      animation-delay: -0.3s;
    }
    .sk-circle11:before {
      -webkit-animation-delay: -0.2s;
      animation-delay: -0.2s;
    }
    .sk-circle12:before {
      -webkit-animation-delay: -0.1s;
      animation-delay: -0.1s;
    }
  }
  .sk-circleQr {
    width: 40rpx;
    height: 40rpx;
    position: absolute;
    margin: 100rpx auto;
    top: 9%;
    left: 47%;
  }

  @-webkit-keyframes sk-circleBounceDelay {
    0%,
    80%,
    100% {
      -webkit-transform: scale(0);
      transform: scale(0);
    }
    40% {
      -webkit-transform: scale(1);
      transform: scale(1);
    }
  }

  @keyframes sk-circleBounceDelay {
    0%,
    80%,
    100% {
      -webkit-transform: scale(0);
      transform: scale(0);
    }
    40% {
      -webkit-transform: scale(1);
      transform: scale(1);
    }
  }
  .card-QRCode .Sicon-close-wrap {
    padding-top: 126rpx;
    text-align: center;
    width: 654rpx;
  }
</style>

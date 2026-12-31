<template name="memberCenterCCode">
  <view>
    <view class="member-center-main" v-if="userInfo">
      <view class="member-center" @click="gotoPage" :data-url="datas.url">
        <view class="left"><image class="_image" :src="userInfo.Avatar" mode="aspectFill"></image></view>
        <view class="center" :style="userInfo.CardTitle ? 'width:430rpx' : ''">
          <view class="top">
            <view class="top-font1">{{ userInfo.NickName }}</view>
            <view class="top-font2" v-if="userInfo.CardTitle">{{ userInfo.CardTitle }}</view>
            <!-- #ifdef MP-ALIPAY -->
            <view class="uiconfont uicon-alipay top-font3" v-if="IsAuthorized"></view>
            <!-- #endif -->
            <!-- #ifdef MP-WEIXIN -->
            <view class="uiconfont uicon-wxpay top-font3" v-if="IsAuthorized"></view>
            <!-- #endif -->
          </view>
          <view class="bottom">
            <!-- #ifdef H5 -->
            <view @click.stop="pointList()"
              ><text class="bottom-font1">{{ datas.jifen }}</text
              ><text class="bottom-font2">{{ userInfo.Bonus ? userInfo.Bonus : 0 }}</text></view
            >
            <!-- #endif -->
            <!-- #ifndef H5 -->
            <view @click.stop="goPointList()"
              ><text class="bottom-font1">{{ datas.jifen }}</text
              ><text class="bottom-font2">{{ userInfo.Bonus ? userInfo.Bonus : 0 }}</text></view
            >
            <!-- #endif -->
            <view @click.stop="gotoPage" :data-url="datas.quanUrl" class="bottom-right"
              ><text class="bottom-font1">券包</text><text class="bottom-font2">{{ quanNum }}</text></view
            >
          </view>
        </view>
        <!-- 右边 -->
        <view class="right">
          <view :class="'img1 ' + (userInfo.CardTitle ? '' : 'text-font')" @click.stop="changeCodeStatus" data-type="0">
            <image class="_image" v-if="userInfo.CardTitle" src="https://i1.mallcoo.cn/sp_mall/64f81e3b-faa7-4da2-8ffa-9f5508141da4.png"></image>
            <view v-else>去开通</view>
            <view class="right-click" v-if="userInfo.CardTitle"></view>
            <view @click.stop="gotoPage" :data-url="datas.cardUrl" class="right-click" v-if="!userInfo.CardTitle"></view>
          </view>
          <view class="img2"><view class="arrow-r"></view></view>
        </view>
      </view>
      <!-- #ifdef MP-ALIPAY -->
      <view class="member-point-box" v-if="datas.IsOpenDefray && isOpenAlipayPoint">
        <view class="mp-content mp-color-alipay" v-if="!IsAuthorized" @click="openPayPoint()">
          <view class="uiconfont uicon-alipay mp-icon"></view>
          <view class="mp-t">开通支付即积分</view>
        </view>
        <view class="mp-content" v-else @click="goPointList()">
          <view class="mp-t">查看积分详情</view>
        </view>
      </view>
      <!-- #endif -->
      <!-- #ifdef H5 -->
      <view class="member-point-box" v-if="isInsideWallet && datas.IsOpenDefray && isOpenYunpayPoint">
        <view class="mp-content mp-color-alipay" v-if="!IsAuthorized">
          <view class="mp-t">
            <UPButton class="clean-btn" @click="openYunpayPoint" scope="scope.paybonus">开通支付即积分</UPButton>
          </view>
        </view>
        <view class="mp-content" v-else>
          <view class="mp-t"><UPButton class="clean-btn" @click="openYunpayPoint" scope="scope.paybonus">查看积分详情</UPButton></view>
        </view>
      </view>
      <!-- #endif -->
      <!-- #ifdef MP-WEIXIN -->
      <view class="member-point-box" v-if="datas.IsOpenDefray && isOpenWxPoint">
        <view class="mp-content mp-color-wx">
          <view class="uiconfont uicon-wxpay mp-icon"></view>
          <view class="mp-t">开通支付即积分</view>
        </view>
      </view>
      <!-- #endif -->
      <!-- 积分清零 -->
      <view class="clear-point-tips" v-if="isLogin">
        <clearPointBar @setExpiredBounsTips="setExpiredBounsTips"></clearPointBar>
      </view>
    </view>
    <!-- 未登录状态 -->
    <view class="member-center-main member-center" v-else @click="gotoLogin" :data-url="datas.loginUrl">
      <view class="left" style="background: #f2f2f2"><image class="_image" src="https://i1.mallcoo.cn/sp_mall/6bfc20fa-e4e1-466c-ab38-57fe438b3f88.png"></image></view>
      <view class="center unlogin" style="width: 430rpx"><text>注册/登录</text></view>
      <view class="right">
        <view class="img2 ml56"><view class="arrow-r"></view></view>
      </view>
    </view>
    <!-- 二维码展示 -->
    <view class="code" v-if="userInfo && userInfo.codeHide">
      <view class="code-bg" @click="getMallCard" data-type="0"></view>
      <view class="card-QRCode" @touchmove="true">
        <view class="card-QRCode-con font16">
          <view class="text">
            <text>No.{{ userInfo.CardNo }}</text>
            <text class="ckind">{{ userInfo.CardTitle }}</text>
          </view>
          <view class="barbox">
            <image :src="userInfo.barCodeUrl" :class="'two-QRCode ' + (qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
            <view class="sk-circleQr sk-circle" v-if="qrCodeShowLoading">
              <block v-for="i in 12" :key="i">
                <view :class="'sk-circle' + i + ' sk-child'"></view>
              </block>
            </view>
          </view>
          <view class="refreshbox" v-if="userInfo.RefreshTime > 0" @click="getMallCardNew" data-type="0">
            <image class="images" src="https://i1.mallcoo.cn/sp_mall/64nai3d8-0f5d-4fc3-b6bc-1c6a3e814217.png"></image>
            <text class="freshtext">每{{ userInfo.RefreshTime }}秒自动刷新</text>
          </view>
          <image :src="userInfo.qrCodeUrl" :class="'thr-QRCode ' + (qrCodeShowLoading ? 'qrcodeshow' : '')"></image>
          <view class="sk-circle" v-if="qrCodeShowLoading">
            <block v-for="i in 12" :key="i">
              <view :class="'sk-circle' + i + ' sk-child'"></view>
            </block>
          </view>
          <view class="la-ball-pulse la-2x">
            <view></view>
            <view></view>
            <view></view>
          </view>
          <view class="card-QRCode-num" v-if="!!userInfo.VerificationCode">验证码：{{ userInfo.VerificationCode }}</view>

          <view class="card-QRCode-tips font14 f_color999">使用时请将此页面出示给工作人员</view>
        </view>
        <view class="Sicon-close-wrap" @click="closeCode" data-type="0">
          <view class="uiconfont uicon-close close-i"></view>
        </view>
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
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  import clearPointBar from '@/components/c-mc-clearPointBar'

  export default {
    mixins: [mixinTemplate],
    components: {clearPointBar},
    computed: {
      ...mapGetters(['quanNum', 'userInfo', 'urlJson', 'codeJson', 'isInsideWallet']),
    },
    watch: {
      userInfo(val) {
        if (val && this.isFirst) {
          this.isFirst = false
          this.getIsAuthorized()
        }
        if (!val) {
          this.IsAuthorized = false
        }
      },
    },
    data() {
      return {
        isLogin: false,
        expiredBounsTips: '',
        IsAuthorized: false,
        isOpenAlipayPoint: false,
        isOpenWxPoint: false,
        isOpenYunpayPoint: false,
        interval: null,
        isFirst: true,
        qrCodeShowLoading: false,
      }
    },
    created() {
      this.isLogin = this.$common.isLogin()
      if (this.datas && this.datas.SupportApplyList && this.datas.SupportApplyList.length) {
        this.isOpenAlipayPoint = this.datas.SupportApplyList.findIndex((f) => f === 2) > -1
        this.isOpenWxPoint = this.datas.SupportApplyList.findIndex((f) => f === 1) > -1
        this.isOpenYunpayPoint = this.datas.SupportApplyList.findIndex((f) => f === 3) > -1
      }
    },
    methods: {
      setExpiredBounsTips(e) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
        this.expiredBounsTips = e
      },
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
            AppID: this.$store.getters.ext.appId,
            MallID: this.$store.getters.mid,
            OpenID: this.$store.getters.miniOpenId,
            UID: this.$store.getters.uid,
            SignID: this.$store.getters.signId,
            Header: {
              Token: this.$store.getters.token,
            },
          },
        })
        if (res && res.m === 1 && res.d) {
          this.IsAuthorized = res.d.IsAuthorized
        } else {
          this.IsAuthorized = false
        }
      },
      closeCode() {
        const _userinfo = { ...this.userInfo }
        clearInterval(this.interval)
        _userinfo.codeHide = false
        this.$store.dispatch('userCard/setUserInfo', _userinfo)
      },
      changeCodeStatus(e) {
        this.getMallCard(e)
      },
      async getMallCard(e) {
        const type = e.currentTarget.dataset.type //0: membercenter 1:usercard、userinfo

        const postData = {
          MallId: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: 'api/user/MallCard/Get',
          data: postData,
        })
        if (res && res.d) {
          const data = res.d

          if (data != null) {
            const userInfo = this.userInfo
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

            if (type == 0) {
              const RefreshTime = this.$common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
              const VerificationCode = data.VerificationCode
              userInfo.qrCodeUrl = qrCodeUrl
              userInfo.barCodeUrl = barCodeUrl
              userInfo.RefreshTime = RefreshTime
              userInfo.VerificationCode = VerificationCode
              userInfo.codeHide = true
              this.$store.dispatch('userCard/setUserInfo', userInfo)
            }

            if (data.RefreshTime > 0) {
              clearInterval(this.interval)
              this.interval = setInterval(() => {
                this.getMallCardNew(e)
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
      getMallCardNew(e) {
        this.qrCodeShowLoading = true
        setTimeout(() => {
          this.qrCodeShowLoading = false
        }, 1000)
        this.getMallCard(e)
      },
      openPayPoint() {
        const _this = this
        my.getAuthCode({
          scopes: ['mall_vip_points'],
          success: () => {
            _this
              .$axios({
                url: 'api/user/Alipay/AutoIntegralAuth',
                data: {
                  AppID: _this.$store.getters.ext.appId,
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
              .then((res) => {
                if (res && res.m === 1) {
                  this.IsAuthorized = true
                }
              })
          },
        })
      },
      openYunpayPoint(result) {
        if (result.code) {
          this.$axios({
            url: 'api/user/Yunshanfu/AutoIntegralAuth',
            data: {
              AppID: this.$store.getters.ext.appId,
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
              this.pointList()
            }
          })
        }
      },
      async goPointList() {
        if (!this.datas.IsOpenDefray || !this.isOpenAlipayPoint) {
          this.pointList()
          return
        }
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
      },
      pointList() {
        const _this = this
        const cardNo = _this.userInfo.CardNo

        if (cardNo) {
          this.$common.goRoutePage({ url: _this.urlJson.pointListUrl })
        } else {
          uni.showModal({
            content: '未开通会员卡，是否去开通？',
            success: function (res) {
              if (res.confirm) {
                _this.$common.goRoutePage({ url: _this.urlJson.obcUrl })
              }
            },
          })
        }
      },
    },
  }
</script>

<style lang="scss">
  .member-center-main {
    width: 686rpx;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
    border-radius: 16rpx;
    margin: 32rpx auto;
    margin-bottom: 0;
    box-sizing: border-box;
    overflow: hidden;
    background: $block-bg-white;

    .member-point-box {
      width: 686rpx;
      height: 89rpx;
      border-top: 2rpx solid $border-gray-color;
      line-height: 89rpx;
    }

    .mp-content {
      display: flex;
      align-items: center;
      font-size: 28rpx;
      justify-content: center;
      color: $level2-font-color;
    }

    .mp-icon {
      margin-right: 8rpx;
      font-size: 30rpx;
    }

    .mp-color-alipay {
      color: #02a9f1;
    }

    .mp-color-wx {
      color: #09bb07;
    }
  }

  .member-center {
    width: 686rpx;
    display: flex;
    height: 154rpx;
    padding: 32rpx;

    .left {
      width: 88rpx;
      overflow: hidden;
      border-radius: 50%;
      height: 88rpx;

      ._image {
        width: 100%;
        height: 100%;
      }
    }

    .unlogin {
      align-items: center;
      display: flex;
      font-size: 32rpx;
      color: $gray-500;
      line-height: 45rpx;
      letter-spacing: 1.42rpx;
    }

    .center {
      width: 390rpx;
      margin-left: 21rpx;
      align-items: center;

      .top {
        display: flex;
        align-items: center;

        .top-font1 {
          font-size: 32rpx;
          color: $level1-font-color;
          line-height: 45rpx;
          letter-spacing: 1.42rpx;
          overflow: hidden;
          /*超出部分隐藏*/
          text-overflow: ellipsis;
          /* 超出部分显示省略号 */
          white-space: nowrap;
          /*规定段落中的文本不进行换行 */
          max-width: 300rpx;
          // vertical-align: middle;
        }

        .top-font2 {
          font-size: 18rpx;
          color: $theme-color;
          letter-spacing: 1rpx;
          margin-left: 21rpx;
          min-width: 69rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          height: 28rpx;
          text-align: center;
          font-weight: bold;
          position: relative;
          padding: 0 10rpx;

          &:before {
            border: 1rpx solid $theme-color;
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 200%;
            height: 200%;
            transform: scale(0.5);
            transform-origin: 0 0;
            box-sizing: border-box;
            border-radius: 26rpx;
          }
        }

        .top-font3 {
          font-size: 26rpx;
          color: #02a9f1;
          margin-left: 8rpx;
        }

        .top-font4 {
          font-size: 26rpx;
          color: #09bb07;
          margin-left: 8rpx;
        }
      }
    }

    .bottom {
      margin-top: 10rpx;
      display: flex;

      .bottom-font1 {
        font-family: PingFangSC-Regular;
        font-size: 20rpx;
        color: $level2-font-color;
      }

      .bottom-font2 {
        font-family: 'DIN Alternate';
        font-size: 28rpx;
        color: $theme-color;
        letter-spacing: 1.24rpx;
        margin-left: 8rpx;
      }

      .bottom-right {
        margin-left: 24.5rpx;
      }
    }

    .right {
      display: flex;
      align-items: center;

      .img1 {
        width: 46rpx;
        height: 46rpx;
        position: relative;

        ._image {
          width: 100%;
          height: 100%;
        }

        .right-click {
          width: 100rpx;
          height: 150rpx;
          position: absolute;
          top: -50rpx;
          right: 0rpx;
        }
      }

      .img2 {
        margin-left: 10rpx;
        width: 30rpx;
        height: 30rpx;

        .arrow-r {
          margin-top: 6rpx;
        }
      }

      .text-font {
        width: 80rpx;
        font-family: PingFangSC-Medium;
        font-size: 24rpx;
        color: $theme-color;
        letter-spacing: 1.07rpx;
        line-height: 46rpx;
      }

      .ml56 {
        margin-left: 56rpx;
      }
    }
  }

  //会员中心组件
  .code {
    width: 100%;
    height: 100%;
    position: fixed;
    left: 0;
    top: 0;
    z-index: 999;

    .code-bg {
      width: 100%;
      height: 100%;
      background: rgba(0, 0, 0, 0.5);
    }

    .center {
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      animation: myfirst 0.3s;
    }
  }

  .card-QRCode {
    position: fixed;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    -webkit-transform: translate(-50%, -50%);
    width: 654rpx;
    z-index: 100;
  }

  .card-QRCode-con {
    position: relative;
    background-color: #fff;
    border-radius: 32rpx;
    padding: 62rpx 64rpx 76rpx 66rpx;
    text-align: center;
  }

  .card-QRCode-con .text {
    color: #000;
  }

  .card-QRCode-con .two-QRCode {
    width: 524rpx;
    height: 134rpx;
  }

  .card-QRCode-con .refreshbox {
    width: 524rpx;
    height: 44rpx;
    margin: 0 auto;
    display: inline-block;
  }
  .card-QRCode-con .refreshbox .images {
    width: 21rpx;
    height: 21rpx;
    margin: 10rpx 10rpx 0 0;
  }
  .card-QRCode-con .refreshbox .freshtext {
    font-size: 24rpx;
    color: #999;
  }

  .card-QRCode-con .thr-QRCode {
    display: block;
    width: 248rpx;
    height: 248rpx;
    margin: 0 auto 56rpx;
  }

  .card-QRCode-con .qrcodeshow {
    opacity: 0.1;
  }

  .card-QRCode-con .ckind {
    margin-left: 16rpx;
  }

  .card-QRCode-con .barbox {
    padding: 38rpx 0 40rpx;
    background-color: #fff;
  }

  .card-QRCode-con .card-QRCode-num {
    color: #000;
    font-size: 36rpx;
  }

  .card-QRCode-con .card-QRCode-tips {
    background-color: #fff;
    padding-top: 16rpx;
    line-height: 36rpx;
  }

  .uiconfont.close-i {
    font-size: 80rpx;
    color: #fff;
    width: 80rpx;
    display: inline-block;
  }
  .card-QRCode .Sicon-close-wrap {
    padding-top: 126rpx;
    text-align: center;
    width: 654rpx;
  }
  .clean-btn {
    font-size: 28rpx;
    color: #999;
    border: none;
    background: none;
  }

  .clear-point-tips{
    background: #D3714F;
    ::v-deep.moving-container{
      margin-top: 2rpx;
      .moving-bar{
        -webkit-animation: 10s rowupNew linear infinite normal!important;
        animation: 10s rowupNew linear infinite normal!important;
      }
    }
  }
  @keyframes rowupNew {
    0% {
      -webkit-transform: translate3d(718rpx, 0, 0);
      transform: translate3d(718rpx, 0, 0);
    }
    100% {
      -webkit-transform: translate3d(-100%, 0, 0);
      transform: translate3d(-100%, 0, 0);
    }
  }

</style>

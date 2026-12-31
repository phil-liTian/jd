<template>
  <view>
    <mc-head backdelta="1" homeurl="123123"></mc-head>
    <scroll-view class="layout" scroll-y style="height: 100%">
      <image class="bgimg" :src="config && config.Photo ? config.Photo : 'https://i1.mallcoo.cn/sp_mall/62r5lce2-1540-4957-931e-1a9309859369.png'"></image>
      <view class="content">
        <view class="exchange">
          <view class="tit">兑换有礼</view>
          <view class="input-lay">
            <input :class="'input ' + (isCanExchange ? 'entering' : '')" type="text" :value="txtInput" placeholder="请输入兑换码" :enableNative="false" placeholder-class="phcolor" @input="bindinput" maxlength="30" />
            <view class="clear" v-if="txtInput" @tap="clear">
              <text class="uiconfont uicon-shanchu"></text>
            </view>
          </view>
          <view class="button red" @tap="exchange">立即兑换</view>
          <view class="history" @tap="history">兑换记录</view>
        </view>
        <view class="det-tit" v-if="config.ExchangeNotes">详情说明</view>
        <view class="det-con">
          <mc-richtext class="xheditorReset" :text="config && config.ExchangeNotes ? config.ExchangeNotes : ''"></mc-richtext>
        </view>
      </view>
    </scroll-view>
    <!-- mc-confirm弹框组件 -->
    <!-- <mc-confirm modalType="customCon" @confirmCallBack="confirm" btnType="1" :isShow="isShowComfirm" title="恭喜您，兑换成功" content :confirmText="redeemRes.Type == 1 ? '查看券包' : '确定'">
      <view class="infoendMain">
        <view class="infoend-top">
          <text class="f_color999 font14">{{ redeemRes.Message }}</text>
          <view class="infoend-top-img"></view>
        </view>
        <view class="Sicon-close" @tap="closepop"></view>
      </view>
    </mc-confirm> -->
    <mc-modal ref="successModal">
      <view class="infoendMain">
        <view class="infoend-top">
          <text class="f_color999 font14">{{ redeemRes.Message }}</text>
          <view class="infoend-top-img"></view>
        </view>
        <view class="Sicon-close" @tap="closepop"></view>
      </view>
    </mc-modal>

    <mc-statistics title="兑换有礼" signid curentpage="wsk_gift/RedeemCode/index" class="mc-statistics"></mc-statistics>
  </view>
</template>

<script>
  import siteCommon from '@/libs/utils/config/site.js'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        txtInput: '',
        isShowComfirm: false,
        isCanExchange: false,
        isExchanging: false,
        redeemRes: {
          Message: '',
          Type: 0,
        },
        code: '',
        config: {
          Photo: '',
          ExchangeNotes: false,
        },
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'token']),
    },
    onReady: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    onShow: function () {
      if (this.isExchanging) {
        uni.hideLoading()
        this.isExchanging = false
      }
    },
    onHide: function () {},
    onLoad: function (options) {
      const { code } = this.$Route.query
      this.code = code

      if (!this.$common.isNullOrEmpty(this.code)) {
        this.txtInput = this.code
        this.isCanExchange = true
      }

      this.getConfig()
    },
    onShareAppMessage: function () {},
    methods: {
      async getConfig() {
        uni.showLoading({
          title: '',
        })
        const res = await this.$axios({
          url: 'api/gift/RedeemCode/GetRedeemCodeConfig',
          data: {
            mid: this.mid,
          },
        })
        uni.hideLoading()
        if (!res || res.m !== 1 || !res.d) {
          this.$common.showToast(res && res.e ? res.e : '网络异常,请重试')
          return
        }
        const data = res.d
        if (data.Photo) {
          data.Photo = this.$common.formatImgUrl(data.Photo, 750, 440, 1, 100, '_raw')
        }
        this.config = data
      },
      // 键盘输入触发
      bindinput: function (event) {
        const txtInput = event.detail.value
        const isCanExchange = txtInput.length > 0
        this.txtInput = txtInput
        this.isCanExchange = isCanExchange
      },
      clear: function () {
        this.txtInput = ''
        this.isCanExchange = false
      },
      closepop: function () {
        this.isShowComfirm = false
      },
      async exchange() {
        if (!this.isCanExchange) {
          return
        }
        uni.showLoading({
          title: '验证中，请稍后',
        })
        this.isExchanging = true
        const res = await this.$axios({
          url: 'api/gift/RedeemCode/DoRedeem',
          data: {
            mid: this.mid,
            c: this.txtInput,
            oid: this.$store.getters.miniOpenId ? this.$store.getters.miniOpenId : this.$store.getters.wxOpenId ? this.$store.getters.wxOpenId : '',
            _s: 9,
          },
        })
        uni.hideLoading()

        if (res.m == 1) {
          //this.isShowComfirm = true
          this.redeemRes = res.d
          this.txtInput = ''
          this.isCanExchange = false
          this.$showModal({
            name: 'successModal',
            title: '恭喜您，兑换成功',
            cancelText: '取消',
            confirmText: this.redeemRes.Type == 1 ? '查看券包' : '确定',
            success: (res) => {
              if (res.confirm) {
                this.confirm()
              }
            },
          })
        } else {
          uni.hideLoading()
          this.txtInput = ''
          this.isCanExchange = false
          this.$common.showToast(res.e)
        }
        // if (!this.token) {
        //   //doNoting
        //   uni.hideLoading()
        //   let url = this.pageUrl
        //   const reg = RegExp(/\?/)
        //   url += reg.test(url) == -1 ? '&code=' + this.txtInput : '?code=' + this.txtInput
        //   this.$common.goAuthPage({ url })
        // }
      },
      confirm: function () {
        if (this.redeemRes && this.redeemRes.PageUrl) {
          this.$common.goRoutePage({ url: this.redeemRes.PageUrl })
        }
      },
      history: function () {
        this.$common.goRoutePage({ url: `${this.domain}a/gift/${this.mid}/RedeemCode/list` })
      },
    },
  }
</script>
<style>
  page {
    background: #f4f4f4;
  }
</style>
<style lang="scss" scoped>
  .layout {
    width: 100%;
    position: absolute;
  }
  .bgimg {
    width: 100%;
  }
  .content {
    position: absolute;
    top: 20%;
    left: 0;
    z-index: 0;
    width: 100%;
    padding: 0 30rpx 30rpx;
    .exchange {
      background: #fff;
      box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
      border-radius: 16rpx;
      padding: 30rpx;
      align-items: center;
      .tit {
        font-size: 36rpx;
        color: #444;
        letter-spacing: 0;
        text-align: center;
        line-height: 36rpx;
        font-weight: 600;
      }
      .input-lay {
        position: relative;
      }
      .clear {
        position: absolute;
        top: 50%;
        transform: translateY(-50%);
        right: 25rpx;
        background: rgba(0, 0, 0, 0);
        width: 64rpx;
        height: 64rpx;
        /*  #ifdef  MP-ALIPAY  */
        margin-top: 20rpx;
        /*  #endif  */
        z-index: 2;
        text {
          display: inline-block;
          font-size: 55rpx;
          color: #cccccc;
          border-radius: 50%;
          text-align: center;
        }
      }
      .input {
        width: -webkit-fill-available;
        background: #fff;
        border: 2rpx solid #aaaaaa;
        border-radius: 44rpx;
        text-align: center;
        margin-top: 40rpx;
        font-size: 36rpx;
        height: 88rpx;
        padding: 2rpx 30rpx;
        &.entering {
          /*  #ifdef  MP-ALIPAY  */
          border: 2rpx solid #ff7d2c;
          /*  #endif  */
          /*  #ifndef  MP-ALIPAY  */
          border: none;
          background-image: linear-gradient(#fff, #fff), linear-gradient(to right, #f5a623, #ff722b);
          padding: 2rpx;
          background-clip: content-box, padding-box;
          /*  #endif  */
        }
        &.red {
          border: 2rpx solid red;
        }
      }
      .phcolor {
        color: #cccccc;
      }
      .button {
        background: #dddddd;
        border-radius: 44px;
        height: 88rpx;
        font-size: 36rpx;
        color: #ffffff;
        text-align: center;
        margin-top: 30rpx;
        padding: 25rpx;
        &.red {
          background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
        }
      }
      .history {
        font-size: 26rpx;
        color: #5970a0;
        text-align: center;
        margin-top: 60rpx;
      }
    }
    .det-tit {
      margin-top: 50rpx;
      font-size: 32rpx;
      color: #444444;
    }
    .det-con {
      margin-top: 10rpx;
      color: #999999;
    }
  }
  .infoendMain {
    padding: 25rpx 0;
    .infoend-top {
      text-align: center;
      .infoend-top-img {
        width: 128rpx;
        height: 128rpx;
        border-radius: 70rpx;
        background: url('https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png');
        background-size: 100% 100%;
        margin: 60rpx auto 0;
        font-size: 100rpx;
      }
      > text {
        display: block;
        text-align: center;
        width: 80%;
        margin: 0 auto;
      }
    }
    .Sicon-close {
      position: absolute;
      bottom: 20%;
      left: 50%;
      transform: translateX(-50%);
      &:before {
        font-size: 80rpx;
        color: #fff;
      }
    }
  }
</style>

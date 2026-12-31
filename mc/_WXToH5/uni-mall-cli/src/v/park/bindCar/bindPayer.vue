<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body pagebottom190">
      <template v-if="displayData.auth === 1">
        <template v-if="!displayData.isOpen">
          <view class="padb60">
            <view class="wcodebox taC">
              <view class="font16 marb10">请去支付宝开启无感停车</view>
              <image :src="qrCodeUrl" class="qrcode-img" mode="widthFix" />
              <view class="font14 taC mart10 f_color666"> 本商场支持<text class="fc_default">支付宝无感停车</text>，请<text class="fc_default">截图保存</text>上方二维码后，在<text class="fc_default">支付宝扫码</text>开启无感停车 </view>
            </view>
            <view class="stepinner padlr10">
              <view class="font16 taC marb10 f-bold">开启步骤</view>
              <view class="steptip">步骤一</view>
              <image src="https://i1.mallcoo.cn/sp_mall/76u1j06f-4f01-4e90-818a-5ed174bf0cd9.png" style="width: 100%" mode="widthFix" />
              <view class="steptip mart10">步骤二</view>
              <image src="https://i1.mallcoo.cn/sp_mall/73u8j4ae-edf7-4532-a2d8-43a95ee79502.png" style="width: 100%" mode="widthFix" />
            </view>
          </view>
          <view class="fixb_btn">
            <button class="btn2" @click="handleFinished">确认</button>
          </view>
        </template>
        <template v-else>
          <view class="nodatas">
            <text class="tipsuc"></text>
            <view class="font16 tip">成功开启</view>
            <view class="font14 taC mart10 f_color666">您的爱车无需手动缴费，出场车牌识别自动从支付宝扣费</view>
          </view>
          <view class="fixb_btn">
            <button class="btn2" @click="handleFinished">完成</button>
          </view>
        </template>
      </template>

      <template v-if="displayData.auth === 2">
        <template v-if="!displayData.isOpen">
          <view class="padb60">
            <view class="wcodebox taC">
              <view class="font16 marb10">请去微信开启无感停车</view>
              <image :src="qrCodeUrl" class="qrcode-img" mode="widthFix" />
              <view class="font14 taC mart10 f_color666"> 本商场支持<text class="fc_default">微信无感停车</text>，请<text class="fc_default">截图保存</text>上方二维码后，在<text class="fc_default">微信扫码</text>开启 </view>
            </view>
            <view class="stepinner padlr10">
              <view class="font16 taC marb10 f-bold">开启步骤</view>
              <view class="steptip">步骤一</view>
              <image src="https://i1.mallcoo.cn/sp_mall/75u1jc26-a2f7-49c3-9077-24cf4b83c747.png" style="width: 100%" mode="widthFix" />
              <view class="steptip mart10">步骤二</view>
              <image src="https://i1.mallcoo.cn/sp_mall/7fu0jeec-f1fa-4ba1-9e15-77ca2db21797.png" style="width: 100%" mode="widthFix" />
            </view>
          </view>
          <view class="fixb_btn">
            <button class="btn2" @click="handleFinished">确认</button>
          </view>
        </template>
      </template>

      <template v-if="displayData.auth === 7">
        <template v-if="!displayData.isOpen">
          <view class="padb60">
            <view class="wcodebox taC">
              <view class="font16 marb10">请去微信开启微信支付分停车</view>
              <image :src="qrCodeUrl" class="qrcode-img" mode="widthFix" />
              <view class="font14 taC mart10 f_color666">本商场支持<text class="fc_default">微信支付分停车</text>，请<text class="fc_default">截图保存</text>上方二维码后，在<text class="fc_default">微信扫码</text>开启</view>
            </view>
            <view class="stepinner padlr10">
              <view class="font16 taC marb10 f-bold">开启步骤</view>
              <view class="steptip">步骤一</view>
              <image src="https://i1.mallcoo.cn/sp_mall/75u1jc26-a2f7-49c3-9077-24cf4b83c747.png" style="width: 100%" mode="widthFix" />
              <view class="steptip mart10">步骤二</view>
              <image src="https://i1.mallcoo.cn/sp_mall/7fu0jeec-f1fa-4ba1-9e15-77ca2db21797.png" style="width: 100%" mode="widthFix" />
            </view>
          </view>
          <view class="fixb_btn">
            <button class="btn2" @click="handleFinished">确认</button>
          </view>
        </template>
      </template>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'
  export default {
    data() {
      return {
        headTitle: '免密支付',
        pid: '',
        plateno: '',
        authorDefault: '',
        agreementQuery: {
          agreementUrl: '',
          agreementStatus: false,
        },
        authChannels: [],
        displayData: {
          auth: 0,
          isOpen: false,
        },
        qrCodeUrl: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'domain', 'isInsideAlipay']),
    },
    onLoad() {
      const { authorDefault, pid, plateno } = this.$Route.query
      this.pid = pid
      this.plateno = decodeURIComponent(plateno)
      this.authorDefault = authorDefault !== undefined ? parseInt(authorDefault) : ''
      this.getParkConfig()
    },
    methods: {
      handleFinished() {
        const pages = getCurrentPages()
        if (pages.length > 1) {
          const beforePage = pages[pages.length - 2]
          if (beforePage && beforePage.$page.fullPath.includes('/v/park/bindCar/bindCarManage')) {
            this.$common.goBack()
            return
          }
        }
        this.$common.goRoutePage({
          url: '/v/park/bindCar/bindCarManage',
          routeType: 'replace',
        })
      },
      getParkConfig() {
        this.authChannels = [1, 2, 4, 6, 7]
        this.init()
      },
      async init() {
        if (this.authChannels.includes(1) && this.authorDefault === 1) {
          const res = await this.$axios({
            url: 'api/park/Alipay/GetAgreementQuery',
            data: {
              mallID: this.mid,
              car_number: this.plateno,
            },
          })
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              this.agreementQuery = {
                agreementStatus: res.d.AgreementStatus,
                agreementUrl: res.d.AgreementUrl,
              }
              // 开通支付宝
              if (this.agreementQuery.agreementStatus) {
                this.displayData = {
                  auth: 1,
                  isOpen: true,
                }
              } else {
                if (this.isInsideAlipay) {
                  this.$common.goRoutePage({
                    url: this.agreementQuery.agreementUrl,
                  })
                } else {
                  this.displayData = {
                    auth: 1,
                    isOpen: false,
                  }
                  const url = encodeURIComponent(this.agreementQuery.agreementUrl)
                  this.qrCodeUrl = this.getQrCodeUrl({ url })
                }
              }
            }
          }
        } else if (this.authChannels.includes(2) && this.authorDefault === 2) {
          // 开通微信
          this.displayData = {
            auth: 2,
            isOpen: false,
          }
          const url = encodeURIComponent(`${util.createWholeUrl('/BindCar/WeiXinNoSec')}?plateNoAndPid=${encodeURIComponent(this.plateno)}&fromurl=${encodeURIComponent(this.domain.slice(0, -1) + this.$Route.fullPath)}`)
          this.qrCodeUrl = this.getQrCodeUrl({ url })
        } else if (this.authChannels.includes(7) && this.authorDefault === 7) {
          // 开通微信支付分
          this.displayData = {
            auth: 7,
            isOpen: false,
          }
          const url = encodeURIComponent(`${util.createWholeUrl('/BindCar/WeiXinNoSec')}?plateNoAndPid=${encodeURIComponent(this.plateno)}&fromurl=${encodeURIComponent(this.domain.slice(0, -1) + this.$Route.fullPath)}`)
          this.qrCodeUrl = this.getQrCodeUrl({ url })
        } else if (this.authChannels.includes(4) && this.authorDefault === 4) {
          // 开通银联(招行)
          this.displayData = {
            auth: 4,
            isOpen: false,
          }
          this.redirectToCMB()
        } else if (this.authChannels.includes(6) && this.authorDefault === 6) {
          // 开通京东白条
          this.redirectToJD()
        }
      },
      getQrCodeUrl({ url, w = 400, h = 400 }) {
        const qrCodeWebSite = `${this.domain}a/home/${this.mid}/service/CreateQrCode`
        return `${qrCodeWebSite}?w=${w}&h=${h}&code=${url}`
      },
      async redirectToCMB() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetCMBNetPayment',
          data: {
            MallID: this.mid,
            UID: this.uid,
            ReturnUrl: util.createWholeUrl(`/BindCar/BindCarManageCMB`),
            NoticeUrl: util.createWholeUrl(`/bindcar/CMBCallBack`),
            NoticePara: `${this.mid}|${this.uid}|${this.plateno}`,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          // #ifdef H5
          const div = document.createElement('div')
          div.id = 'aliSignForm'
          div.innerHTML = `<form id='alisubmitForm' name='alisubmitForm' style='display:none'>
            <input id="jsonRequestDataInput" name="jsonRequestData" value="" />
            <input type="text" name="charset" value="UTF-8" />
          </form>`
          document.body.appendChild(div)
          document.getElementById('jsonRequestDataInput').value = res.d.jsondata
          document.forms['alisubmitForm'].method = 'post'
          document.forms['alisubmitForm'].action = res.d.url
          document.forms['alisubmitForm'].submit()
          const divs = document.getElementById('aliSignForm')
          document.body.removeChild(divs)
          // #endif
        }
      },
      async redirectToJD() {
        const res = await this.$axios({
          url: 'api/park/BindCar/GetJDNetPayment',
          data: {
            MallID: this.mid,
            UID: this.uid,
            ReturnUrl: util.createWholeUrl(`/BindCar/BindCarManageCMB`),
            NoticeUrl: this.domain + 'api/park/BindCar/JDNetPaymentCallBack',
            NoticePara: `${this.mid}|${this.uid}|${this.plateno}`,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.$common.goRoutePage({
            url: res.d.url,
            routeType: 'replace',
          })
        } else {
          this.$common.showToast(res.e)
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .tipsuc {
    display: block;
    width: 144px;
    min-height: 144px;
    margin: 0 auto;
    background-repeat: no-repeat;
  }
  .tipsuc {
    background-image: url(https://i1.mallcoo.cn/mc/6471r43b-96cd-494e-9f6e-7e64106b8f3f.png);
  }
  .padb80 {
    padding-bottom: 160px;
  }
  .wcodebox {
    padding: 60rpx 40rpx 40rpx;
  }
  .stepinner {
    border-top: 1px #eee solid;
    padding-top: 40rpx;
  }
  .stepinner .steptip {
    position: relative;
    width: 112rpx;
    margin: 0 auto -20rpx;
    border-radius: 40rpx;
    padding: 10rpx;
    background-color: $theme-color;
    color: #fff;
    text-align: center;
    z-index: 2;
  }
  .qrcode-img {
    width: 320rpx;
    height: 320rpx;
    object-fit: contain;
  }
  .nodatas {
    width: 450rpx;
    text-align: center;
    margin: 0 auto;
    .tip {
      padding-top: 20px;
      color: #45bb44;
    }
  }
</style>

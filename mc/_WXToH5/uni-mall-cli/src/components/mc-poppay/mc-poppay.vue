<template>
  <view v-if="isPopShow" @touchmove.stop.prevent="preventTouchMove">
    <view class="poppay_mask" disable-scroll="true"></view>
    <view :class="'poppay_panel ' + (isPopShowInner ? 'in' : '')">
      <view class="inner">
        <view class="tit font16" disable-scroll="true"
          >收银台
          <text class="closebtn" @click="closepal">×</text>
        </view>
        <template v-if="isLoading">
          <view disable-scroll="true">
            <view class="totalbox">
              <view class="numbox"><text class="num">--.--</text>元</view>
              <view class="countbox">支付有效时间 <text>--</text>:<text>--</text> </view>
            </view>
            <view class="loadingbox">
              <image class="loadingbox-img" src="https://i1.mallcoo.cn/sp_mall/71ucr34b-8619-438d-9dd5-94024c32d9ee.gif" mode="widthFix"></image>
              正在查询支付渠道...
            </view>
          </view>
        </template>

        <template v-else>
          <view class="totalbox" disable-scroll="true">
            <view class="numbox"
              ><text class="num-unit">¥</text><text class="num">{{ amount }}</text
              ><text class="num-dot" v-if="amount_dot">{{ amount_dot }}</text></view
            >
            <view v-if="time.leftTime > 0" class="countbox"
              >支付有效时间
              <template v-if="time.hour"
                ><text>{{ time.hour }}</text
                >:</template
              ><text>{{ time.minute }}</text
              >:<text>{{ time.second }}</text>
            </view>
            <view v-else class="countbox countbox--warn">订单超时关闭</view>
          </view>

          <scroll-view scroll-y :class="'paytypes ' + (time.leftTime <= 10 ? 'disabled' : '')">
            <view class="paytypes-inner" v-if="time.leftTime > 10">
              <view
                v-for="(item, index) in payTypeList"
                :key="index"
                :class="'item ' + (currentIndex == index ? 'cur' : '') + ' ' + (!item.IsSupport ? 'disabled' : '')"
                :data-index="index"
                :data-channel="item.Channel"
                @click="handleChannelClick"
              >
                <template v-if="item.Channel == 38">
                  <view class="item-inner">
                    <image class="item-icon" :src="item.IconUrl"></image>
                    <view class="item-con box_flex">
                      <view>{{ item.ChannelName }}</view>
                      <view class="firfree" v-if="item.ShowDescription">{{ item.Description }}</view>
                    </view>
                    <view v-if="!item.IsSupport" class="item-status fc_default"
                      ><text class="text" decode="true">{{ item.NotSupportReason }}</text></view
                    >
                    <view v-else-if="loading && currentIndex == index" class="item-status">
                      <text class="text">支付中</text>
                      <view class="loading-icons">
                        <view v-for="(item, index2) in loadingNum" :key="index2" class="loading-icon">
                          <view class="loading-icon-inner"></view>
                        </view>
                      </view>
                    </view>
                    <text v-else class="uiconfont uicon-duihao"></text>
                  </view>
                  <view class="item-detail" v-if="planList.length && item.IsSupport">
                    <view class="installment-list">
                      <view
                        v-for="(item2, index2) in planList"
                        :key="index2"
                        :class="'installment-item ' + (planSelect === item2.PlanNum ? 'installment-item--active' : '')"
                        @click="handleClickPlanItem"
                        :data-disabled="!item2.IsUseOrder"
                        :data-plannum="item2.PlanNum"
                      >
                        <view class="installment-title">{{ item2.Title }}</view>
                        <view class="installment-desc">{{ item2.Desc }}</view>
                        <view class="installment-tag" v-if="planSelect === item2.PlanNum && item2.PlanFee === 0">免息 </view>
                      </view>
                    </view>
                  </view>
                </template>
                <template v-else>
                  <view class="item-inner">
                    <image class="item-icon" :src="item.IconUrl"></image>
                    <view class="item-con box_flex">
                      <view>{{ item.ChannelName }}</view>
                      <view class="firfree" v-if="item.ShowDescription">{{ item.Description }}</view>
                    </view>
                    <text class="uiconfont uicon-duihao"></text>
                  </view>
                </template>
              </view>
            </view>
            <view class="paytypes-inner" v-else>
              <view v-for="(item, index) in payTypeList" :key="index" :class="'item ' + (currentIndex == index ? 'cur' : ' ')" :data-index="index" @click="handleChannelClick">
                <template v-if="item.Channel == 38">
                  <view class="item-inner">
                    <image class="item-icon" :src="item.IconUrl"></image>
                    <view class="item-con box_flex">
                      <view>{{ item.ChannelName }}</view>
                      <view class="firfree" v-if="item.ShowDescription">{{ item.Description }}</view>
                    </view>
                    <view v-if="!item.IsSupport" class="item-status fc_default"
                      ><text class="text" decode="true">{{ item.NotSupportReason }}</text></view
                    >
                  </view>
                  <view class="item-detail" v-if="planList.length">
                    <view class="installment-list">
                      <view v-for="(item2, index2) in planList" :key="index2" :class="'installment-item ' + (planSelect === item2.PlanNum ? 'installment-item--active' : '')">
                        <view class="installment-title">{{ item2.Title }}</view>
                        <view class="installment-desc">{{ item2.Desc }}</view>
                        <view class="installment-tag" v-if="planSelect === item2.PlanNum && item2.PlanFee === 0">免息 </view>
                      </view>
                    </view>
                  </view>
                </template>
                <template v-else>
                  <view class="item-inner">
                    <image class="item-icon" :src="item.IconUrl"></image>
                    <view class="item-con box_flex">
                      <view>{{ item.ChannelName }}</view>
                      <view v-if="item.ShowDescription" class="firfree">{{ item.Description }}</view>
                    </view>
                  </view>
                </template>
              </view>
            </view>
          </scroll-view>
        </template>

        <view class="poppay-submit-wrap" disable-scroll="true">
          <view v-if="time.leftTime > 10 && !isLoading" :class="'s_btn_lg ' + (payBtnDisabled ? 'disabled' : '')" @click="paymentOrder">
            <view v-if="loading" class="dis_inline-block">
              <view class="loadbtn">
                <view class="loader"></view>
              </view> </view
            >立即付款
          </view>
          <view v-else-if="time.leftTime > 0 && time.leftTime <= 10" class="s_btn_lg disabled">订单即将超时，请重新下单</view>
          <view v-else class="s_btn_lg disabled">订单已关闭</view>
        </view>
      </view>
    </view>
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import appNative from '@/libs/utils/util/appNative'

  // 站点配置
  const PAY_API = 'api/pay/'
  const PAY_DOMAIN = 'v/pay/' // 跳转/v页面

  // 支付状态
  const payState = {
    Watting: 1, //待支付
    Paying: 2, //支付中
    Success: 3, //支付成功
    Closed: 4, //交易关闭
    NoSecFail: 6, //免密支付失败
  }

  //支付渠道
  const payChannel = {
    WxMpPay: 8, //微信公众号
    WxOpenPay: 9, // 微信开放平台
    UnionPay: 13, //银联全渠道支付
    WftWx: 22, //威富通微信支付
    WxNosec: 23, //微信免密支付
    CmbNoSecPay: 29, //招行无感停车
    JdNoSecPay: 34, //白条无感支付

    WxMin: 25, //微信小程序
    WxPayNew: 33, //微信付费通小程序-
    UmsMinPay: 30, //银联商务微信小程序支付-
    CCBWxMinPay: 35, //建行微信小程序支付-
    QmfMinPay: 39, //全民付小程序支付-
    JdBtPay: 38, //京东白条分期支付-
    WxBusinessCirclePay: 47, // 微信商圈收付通
    AliMinPay: 50, //支付宝小程序支付-
    YunShanFuMinPay: 52, // 云闪付小程序支付-
    InJoyWxMinPay: 51, // 卓悦汇微信小程序支付

    AliWapPay: 89, // 支付宝收银台支付(新版H5)
    AliAppPay: 88, // 支付宝新版APP
    AliWapPayV1: 10, // 支付宝旧版H5
    AliAppPayV1: 2, // 支付宝旧版APP
    PaPay: 18, // 平安付
    UmsPay: 19, // 银联商务支付
    AliNoSec: 20, //支付宝免密支付
    AliJsPay: 21, // 支付宝当面付
    UmsAliPay: 24, // 银联商务支付宝
    CmbPay: 26, // 招行一网通
    JdPay: 32, // 京东白条
    AllInWxPay: 36, // 通联支付
    CmbQRPay: 31, // 招行一网通二维码支付
    JsbWxPay: 48, // 江苏银行微信支付(一码付)
    WxPointNoSec: 49, // 微信支付分免密支付
    QmfWxPay: 53, // 全民付微信公众号支付
    TLAliMinPay: 72, //通联支付宝小程序支付-
  }

  export default {
    props: {
      // 支付失败提示后是否跳转支付结果页
      errorJump: {
        type: Boolean,
        default: true,
      },
    },
    data() {
      return {
        isPopShow: false,
        isPopShowInner: false,
        currentIndex: 0,
        payTypeList: [],
        expireTime: '', //过期时间
        expireSeconds: '', //过期剩余秒数
        timeSpan: 0, //系统时间和本地时间的时间差额
        setTimeInterval: null, //定时器
        channel: 0,
        resultUrl: '',
        orderNo: '',
        isLoading: true, // 是否正在加载
        loading: false, // 发起支付中
        planList: [],
        planSelect: null,
        loadingNum: [0, 1, 2, 3, 4, 5, 6, 7],
        amount: '',
        amount_dot: '',
        time: {
          hour: '',
          minute: '',
          second: '',
          leftTime: 0,
        },
        useNewExecute: false, //是否使用新的拉起方式
        executeType: 0, //拉起方式类型
        sharingChannel: 0,
        payOptions: null, //外部传入的支付结果跳转配置 { callbackURL: '', routeType: '' }
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId', 'miniOpenId', 'payDataSource', 'isInsideWallet', 'isInsideMcApp']),
      currentPageUrl() {
        // #ifdef H5
        return window.location.href
        // #endif
        // #ifndef H5
        // eslint-disable-next-line no-unreachable
        const pages = getCurrentPages()
        const currentPage = pages[pages.length - 1]
        const url = this.domain + currentPage.route
        return url
        // #endif
      },
      payBtnDisabled() {
        return this.loading || (this.channel == 38 && this.planSelect === null) || !this.payTypeList.length
      },
    },
    methods: {
      paySuccessEvent() {
        try {
          this.$emit('paySuccessEvent')
        } catch (error) {
          console.error(error)
        }
      },
      payFailEvent(err) {
        try {
          this.$emit('payFailEvent', {
            detail: err,
          })
        } catch (error) {
          console.error(error)
        }
      },
      getTime(seconds) {
        const time = {}
        if (seconds <= 0) {
          this.clearTimeInterval()
          time.hour = ''
          time.minute = '00'
          time.second = '00'
          time.leftTime = 0
        } else {
          const s = parseInt(seconds % 60)
          const m = parseInt((seconds / 60) % 60)
          const h = parseInt((seconds / 3600) % 24)
          time.hour = h > 0 ? this.$common.formatNumber(h) : ''
          time.minute = this.$common.formatNumber(m)
          time.second = this.$common.formatNumber(s)
          time.leftTime = seconds
        }
        this.time = time
      },
      clearTimeInterval() {
        if (this.setTimeInterval) {
          clearInterval(this.setTimeInterval)
          this.setTimeInterval = null
        }
      },
      timeInterval() {
        this.getTime(this.expireSeconds)
        this.setTimeInterval = setInterval(() => {
          const currentSeconds = parseInt((+new Date(this.expireTime) - (+new Date() + this.timeSpan)) / 1000)
          this.getTime(currentSeconds)
        }, 1000)
      },
      closepal() {
        this.isPopShowInner = false
        setTimeout(() => {
          this.isPopShow = false
          // reset
          this.sharingChannel = 0
          this.payOptions = null
          this.isLoading = true
          this.planSelect = null
          this.payTypeList = []
          this.clearTimeInterval()
          this.$emit('closeCB')
        }, 300)
      },
      showpal() {
        this.isPopShow = true
        setTimeout(() => {
          this.isPopShowInner = true
        }, 300)
      },
      //切换支付方式
      handleChannelClick(e) {
        const { index, channel } = e.currentTarget.dataset
        const { IsSupport, ExcuteType, UseNewExecute, SharingChannel } = this.payTypeList[index]

        if (!IsSupport || this.loading) return

        if (channel != payChannel.JdBtPay) {
          this.planSelect = null
        }

        this.currentIndex = index
        this.channel = channel
        this.useNewExecute = UseNewExecute
        this.executeType = ExcuteType
        this.sharingChannel = SharingChannel
      },
      //获取订单信息
      async accquireOrderInfo(orderId, payOptions) {
        this.getOrderInfo(orderId, payOptions)
        this.showpal()
      },
      async getOrderInfo(orderId, payOptions) {
        this.isLoading = true

        const url = this.$common.isLogin() ? 'api/pay/Pay/GetOrderInfo' : 'api/pay/Pay/GetOrderInfoWithOutLogin'

        const res = await this.$axios({
          url,
          data: {
            MallId: this.mid,
            OrderId: orderId,
            DataSource: this.payDataSource,
            SupportAliOpenPay: false,
          },
          retry: 3,
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d

            //获取支付结果页
            let returnUrl = ''
            if (payOptions?.callbackURL) {
              payOptions.callbackURL = `${payOptions.callbackURL}${payOptions.callbackURL.indexOf('?') !== -1 ? '&' : '?'}orderNo=${result.OrderNo}`
              returnUrl = payOptions.callbackURL
            } else if (result.ReturnUrl != '') {
              returnUrl = `${this.domain}v/index/index?url=${encodeURIComponent(result.ReturnUrl)}&mid=${this.mid}`
            } else {
              returnUrl = `${this.domain}${PAY_DOMAIN}payresult/index?id=${orderId}&mid=${this.mid}`
            }

            this.orderNo = orderId
            this.resultUrl = returnUrl

            //外部传入的支付结果跳转配置
            if (payOptions) {
              this.payOptions = payOptions
            }

            //设置金额,返回结果地址
            this.splitNumber(result.Amount.toFixed(2))

            if (result.State == payState.Paying || result.State == payState.Watting || result.State == payState.NoSecFail) {
              this.timeSpan = new Date(result.ServiceTime.replace(/-/g, '/')).getTime() - new Date().getTime()
              this.expireTime = result.ExpireTime.replace(/-/g, '/')
              this.expireSeconds = result.ExpireSeconds

              if (result.SupportPayChannels?.length) {
                //查询白条支付渠道是否支持分期
                const btChannelItem = result.SupportPayChannels.find((item) => item.Channel === payChannel.JdBtPay)

                if (btChannelItem?.IsSupport) {
                  try {
                    const channels = await this.getPlanList(result.PayOrderId, payChannel.JdBtPay, result.SupportPayChannels)
                    this.renderChannel(channels || [])
                  } catch (e) {
                    console.error(e)
                  }
                } else {
                  this.planSelect = null
                  this.planList = []
                  this.renderChannel(result.SupportPayChannels || [])
                }
              } else {
                //没有支付渠道重置数据
                this.planSelect = null
                this.planList = []
                this.payTypeList = []
                this.channel = ''
              }

              //付款倒计时
              this.timeInterval()
            }

            this.isLoading = false
            this.$forceUpdate()
          }
        } else {
          this.$showModal({
            title: '获取支付渠道失败',
            content: res?.errMsg || res.e,
          })
        }
      },
      //设置支付渠道
      renderChannel(channels) {
        const listPayType = JSON.parse(JSON.stringify(channels))

        listPayType.forEach((item) => {
          if (item.Description) {
            if (item.Description.length > 15) {
              item.Description = item.Description.slice(0, 15)
            }
          } else {
            item.Description = ''
          }

          item.IconUrl = this.$common.formatImgUrl(item.IconUrl, 100, 100)
        })

        if (listPayType.length) {
          const { Channel, ExcuteType, UseNewExecute, SharingChannel } = listPayType[0]
          this.payTypeList = listPayType
          this.currentIndex = 0
          this.channel = Channel
          this.useNewExecute = UseNewExecute
          this.executeType = ExcuteType
          this.sharingChannel = SharingChannel
        }
      },
      //获取白条分期列表
      getPlanList(pid, channel, channels) {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: 'api/pay/WithHolding/PlanCalculate',
            data: {
              PayOrderId: pid,
              MallId: this.mid,
              PayChannel: channel,
            },
            retry: 3,
          })

          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              result.PlanBillInfo.forEach((item) => {
                item.Title = item.PlanNum == 0 ? '不分期' : `¥${item.PerPay}x${item.PlanNum}期`
                item.Desc = `含服务费 ¥${this.$common.priceToYuan(item.PlanFee * 100)}/期${item.PlanFee != 0 ? '起' : ''}`
              })

              //所有分期不能点击则白条功能不可用
              const disabled = result.PlanBillInfo.every((item) => !item.IsUseOrder)
              if (disabled) {
                this.planList = []

                //处理10元以下不能分期
                channels.forEach((item) => {
                  if (item.Channel === payChannel.JdBtPay) {
                    item.IsSupport = false
                    item.NotSupportReason = '10元以下不能分期'
                  }
                })
              } else {
                this.planList = result.PlanBillInfo
              }

              resolve(channels)
            } else {
              reject()
            }
          } else {
            channels.forEach((item) => {
              if (item.Channel === payChannel.JdBtPay) {
                item.IsSupport = false
                item.NotSupportReason = '当前渠道不可用'
              }
            })
            resolve(channels)
          }
        })
      },
      //选择白条分期
      handleClickPlanItem(e) {
        const { plannum, disabled } = e.currentTarget.dataset
        if (disabled || this.loading) return
        this.planSelect = +plannum
      },
      //拆分金额
      splitNumber(s) {
        if (s !== '' && s !== null) {
          const n = (s + '').split('.')
          this.amount = n[0]

          if (n.length === 2) {
            this.amount_dot = '.' + n[1]
          }
        }
      },
      paymentOrder() {
        if (this.loading) return
        // 是否使用新版的支付方式
        if (this.useNewExecute) {
          switch (this.executeType) {
            case 1:
              this.redirectPayType()
              break
            case 2:
              this.submitHtmlPayType()
              break
            case 3:
              this.wxJdkPayType()
              break
            case 4:
              this.aliminipay()
              break

            default:
              break
          }
          return
        }

        switch (this.channel) {
          case payChannel.AliWapPay:
          case payChannel.AliWapPayV1:
          case payChannel.UmsPay:
          case payChannel.UmsAliPay:
            this.alipaywap()
            break

          case payChannel.AliNoSec:
          case payChannel.WxNosec:
          case payChannel.CmbNoSecPay:
          case payChannel.JdNoSecPay:
          case payChannel.WxPointNoSec:
            this.nosecpay()
            break

          case payChannel.AliAppPay:
          case payChannel.AliAppPayV1:
            this.alipayapp()
            break

          case payChannel.WxMpPay:
          case payChannel.WftWx:
          case payChannel.AllInWxPay:
          case payChannel.QmfWxPay:
            this.mppay()
            break

          case payChannel.WxOpenPay:
            this.wxOpenPay()
            break

          case payChannel.UnionPay:
            this.unpay()
            break

          case payChannel.PaPay:
            this.papay()
            break

          case payChannel.AliJsPay:
            this.alijspay()
            break

          case payChannel.WxMin:
          case payChannel.UmsMinPay:
          case payChannel.CCBWxMinPay:
            this.minpay(false)
            break

          case payChannel.WxPayNew:
          case payChannel.QmfMinPay:
          case payChannel.InJoyWxMinPay:
          case payChannel.WxBusinessCirclePay:
            this.minpay(true)
            break

          case payChannel.CmbPay:
            this.cmbpay()
            break

          case payChannel.JdPay:
            this.jdpay()
            break

          case payChannel.CmbQRPay:
            this.cmbqrpay()
            break

          case payChannel.JsbWxPay:
            this.jsbwxpay()
            break

          case payChannel.JdBtPay:
            this.jdbtpay()
            break

          case payChannel.AliMinPay:
            this.aliminipay()
            break

          case payChannel.YunShanFuMinPay:
            this.yunshanfuminipay()
            break

          default:
        }
      },
      // redirect支付
      async redirectPayType() {
        this.loading = true

        const res = await this.$axios({
          url: 'api/pay/Pay/GetPaySign',
          data: {
            Id: this.orderNo,
            MallId: this.mid,
            Channel: this.channel,
            ResultUrl: this.resultUrl,
            SharingChannel: this.sharingChannel,
          },
        })

        this.loading = false

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            if (res.d.PayRedirectUrl) {
              this.gotoPayResult({ url: res.d.PayRedirectUrl })
            } else {
              this.gotoPayResult({ url: this.resultUrl, routeType: 'replaceAll' })
            }
            return
          }
        }

        this.handlePayResult({ result: 'fail', url: this.resultUrl, err: res?.errMsg || res?.e, code: -1 })
      },
      // 数据提交支付
      submitHtmlPayType() {
        const payUrl = `${this.domain}${PAY_DOMAIN}execute/submit?id=${this.orderNo}&returnUrl=${encodeURIComponent(this.resultUrl)}&channelId=${this.channel}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          isH5: true,
        })
      },
      // 微信支付（小程序）
      wxJdkPayType() {
        this.loading = true

        uni.login({
          provider: 'weixin',
          success: async (e) => {
            const res = await this.$axios({
              url: 'api/pay/Pay/GetPaySign',
              data: {
                Id: this.orderNo,
                MallId: this.mid,
                Channel: this.channel,
                ResultUrl: this.resultUrl,
                code: e.code,
                OpenId: this.miniOpenId,
                LiteAppId: this.appId,
                SharingChannel: this.sharingChannel,
              },
            })

            this.loading = false

            if (res.m === 1) {
              if (!this.$common.isNullOrEmpty(res.d)) {
                this.handleMPWxPay(res.d)
                return
              }
            }

            this.handlePayResult({ result: 'fail', url: this.resultUrl, err: res?.errMsg || res?.e, code: -1 })
          },
          fail: (err) => {
            this.loading = false
            this.$common.showToast(err.errMsg)
          },
        })
      },
      // 支付宝app支付（app内部支付）
      alipayapp() {
        const payUrl = encodeURIComponent(`${this.domain}${PAY_API}Pay/GetPaySign?MallId=${this.mid}&Id=${this.orderNo}&Channel=${this.channel}&ResultUrl=${encodeURIComponent(this.resultUrl)}&SharingChannel=${this.sharingChannel}`)
        appNative.onAliPay(payUrl, encodeURIComponent(this.resultUrl))
      },
      // 微信开放平台支付（app内部支付）
      wxOpenPay() {
        const payUrl = encodeURIComponent(`${this.domain}${PAY_API}Pay/GetPaySign?MallId=${this.mid}&Id=${this.orderNo}&Channel=${this.channel}&ResultUrl=${encodeURIComponent(this.resultUrl)}&SharingChannel=${this.sharingChannel}`)
        appNative.onWeixinPay(payUrl, encodeURIComponent(this.resultUrl))
      },
      //微信公众号支付
      mppay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}mppay?mid=${this.mid}&id=${this.orderNo}&resultUrl=${encodeURIComponent(this.resultUrl)}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&channel=${this.channel}`
        this.$common.goRoutePage({
          url: payUrl,
          isH5: true,
        })
      },
      // 银联支付
      unpay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}unionpay?mid=${this.mid}&id=${this.orderNo}&returnUrl=${encodeURIComponent(this.resultUrl)}`
        this.$common.goRoutePage({
          url: payUrl,
          isH5: true,
        })
      },
      // 平安付
      papay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}papay?id=${this.orderNo}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          isH5: true,
        })
      },
      // 江苏银行微信支付
      jsbwxpay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}jsbpay?id=${this.orderNo}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          routeType: 'replace',
          isH5: true,
        })
      },
      // 京东支付
      jdpay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}jdpay?id=${this.orderNo}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          routeType: 'replace',
          isH5: true,
        })
      },
      // 招行一网通支付
      cmbpay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}cmbpay?id=${this.orderNo}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          routeType: 'replace',
          isH5: true,
        })
      },
      // 招行一网通二维码支付
      cmbqrpay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}cmbpay?id=${this.orderNo}&Channel=${this.channel}&returnUrl=${encodeURIComponent(this.currentPageUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          routeType: 'replace',
          isH5: true,
        })
      },
      // 支付宝当面付js
      alijspay() {
        const payUrl = `${this.domain}${PAY_DOMAIN}pay/alijspay?id=${this.orderNo}&orderurl=${encodeURIComponent(this.resultUrl)}&mid=${this.mid}`
        this.$common.goRoutePage({
          url: payUrl,
          isH5: true,
        })
      },
      // 支付宝wap支付
      alipaywap() {
        // #ifdef H5
        this.requestPayment()
        // #endif
      },
      // 免密支付
      nosecpay() {
        this.requestPayment()
      },
      // 微信小程序支付
      minpay(needOpenId) {
        // #ifdef MP-WEIXIN
        uni.login({
          provider: 'weixin',
          success: (res) => {
            let obj = {
              code: res.code,
              LiteAppId: this.appId,
            }

            if (needOpenId) {
              obj = { OpenId: this.miniOpenId, ...obj }
            }

            this.requestPayment(obj)
          },
          fail: (err) => {
            console.error(err)
          },
        })
        // #endif
      },
      // 京东白条分期支付
      jdbtpay() {
        if (this.planSelect === null) return
        this.requestPayment({
          PlanSelect: this.planSelect,
        })
      },
      // 支付宝小程序支付
      aliminipay() {
        // #ifdef MP-ALIPAY
        this.requestPayment({
          OpenId: this.miniOpenId,
          LiteAppId: this.appId,
        })
        // #endif
      },
      // 云闪付小程序支付
      yunshanfuminipay() {
        // #ifdef H5
        if (this.isInsideWallet) {
          this.requestPayment({
            OpenId: this.miniOpenId,
          })
        }
        // #endif
      },
      async requestPayment(extraData = {}) {
        this.loading = true

        const res = await this.$axios({
          url: 'api/pay/Pay/GetPaySign',
          data: {
            Id: this.orderNo,
            MallId: this.mid,
            Channel: this.channel,
            ResultUrl: this.resultUrl,
            SharingChannel: this.sharingChannel,
            ...extraData,
          },
        })

        this.loading = false

        if (res.m != null) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            if (res.m === 1) {
              const { OrderResultUrl, JdaPayUrl } = res.d
              if (
                this.channel == payChannel.WxMin ||
                this.channel == payChannel.UmsMinPay ||
                this.channel == payChannel.CCBWxMinPay ||
                this.channel == payChannel.WxPayNew ||
                this.channel == payChannel.QmfMinPay ||
                this.channel == payChannel.InJoyWxMinPay ||
                this.channel == payChannel.WxBusinessCirclePay
              ) {
                this.handleMPWxPay(res.d)
              } else if (this.channel == payChannel.AliMinPay || this.channel == payChannel.TLAliMinPay) {
                this.handleMPAliPay(res.d)
              } else if (this.channel == payChannel.YunShanFuMinPay) {
                this.handleUnionPay(res.d)
              } else if (this.channel == payChannel.AliWapPay || this.channel == payChannel.AliWapPayV1 || this.channel == payChannel.UmsPay || this.channel == payChannel.UmsAliPay) {
                const { sn } = res.d
                this.$common.goRoutePage({ url: sn, isH5: true })
              } else if (this.channel === payChannel.AliNoSec || this.channel == payChannel.WxNosec || this.channel == payChannel.CmbNoSecPay || this.channel == payChannel.JdNoSecPay || this.channel == payChannel.WxPointNoSec) {
                this.gotoPayResult({ url: this.resultUrl || OrderResultUrl, routeType: 'replaceAll' })
              } else if (this.channel == payChannel.JdBtPay) {
                if (JdaPayUrl) {
                  this.closepal()
                  this.gotoPayResult({ url: JdaPayUrl, isH5: true })
                } else {
                  this.gotoPayResult({ url: this.resultUrl, routeType: 'replaceAll' })
                }
              }
            } else {
              this.handlePayResult({ result: 'fail', url: this.resultUrl, err: res.e, code: -1 })
            }
          } else {
            this.handlePayResult({ result: 'fail', url: this.resultUrl, err: res.e, code: -1 })
          }
        } else {
          let errMsg = res?.errMsg || res?.e
          errMsg = errMsg === 'request:fail timeout' ? '请求超时,请重试' : errMsg + ',请联系商场服务人员'
          this.handlePayResult({ result: 'fail', url: this.resultUrl, err: errMsg, code: -1 })
        }
      },
      handleUnionPay(result) {
        const { OrderResultUrl, sn } = result
        upsdk.pay({
          tn: sn,
          success: () => {
            this.handlePayResult({ result: 'success', url: OrderResultUrl })
          },
          fail: (res) => {
            if (res?.msg === '支付取消' || res?.msg === '用户取消了支付') return
            this.handlePayResult({ result: 'fail', url: OrderResultUrl })
          },
        })
      },
      handleMPAliPay(result) {
        const { OrderResultUrl, sn, PayOrderFlowId } = result
        uni.requestPayment({
          provider: 'alipay',
          orderInfo: sn,
          success: (res) => {
            // 上报成功信息
            this.onUploadPayParamsResult({
              errorMsg: JSON.stringify(res),
              payStatus: res.resultCode == 6001 ? 2 : 1,
              payOrderFlowId: PayOrderFlowId,
            })
            if (res.resultCode == 6001) return // 用户取消支付
            this.handlePayResult({ result: 'success', url: OrderResultUrl })
          },
          fail: (res) => {
            // 上报失败信息
            this.onUploadPayParamsResult({
              errorMsg: JSON.stringify(res),
              payStatus: 2,
              payOrderFlowId: PayOrderFlowId,
            })
            this.handlePayResult({ result: 'fail', url: OrderResultUrl })
          },
        })
      },
      handleMPWxPay(result) {
        const { timeStamp, nonceStr, packageValue, signType, sign, OrderResultUrl, PayOrderFlowId } = result
        uni.requestPayment({
          provider: 'wxpay',
          timeStamp: timeStamp,
          nonceStr: nonceStr,
          package: packageValue,
          signType: signType,
          paySign: sign,
          success: (res) => {
            // 上报成功信息
            this.onUploadPayParamsResult({
              errorMsg: JSON.stringify(res),
              payStatus: 1,
              payOrderFlowId: PayOrderFlowId,
            })
            this.handlePayResult({ result: 'success', url: OrderResultUrl })
          },
          fail: (res) => {
            // 上报失败信息
            this.onUploadPayParamsResult({
              errorMsg: JSON.stringify(res),
              payStatus: 2,
              payOrderFlowId: PayOrderFlowId,
            })
            if (res?.errMsg === 'requestPayment:fail cancel') return
            this.handlePayResult({ result: 'fail', url: OrderResultUrl })
          },
        })
      },
      handlePayResult({ result = '', url = '', res, err = '', code = 1 }) {
        if (result === 'success') {
          setTimeout(() => {
            this.paySuccessEvent()
            this.gotoPayResult({ url, routeType: 'replaceAll' })
          }, 200)
        } else if (result === 'fail') {
          if (code === 1) {
            setTimeout(() => {
              this.gotoPayResult({ url, routeType: 'replaceAll' })
            }, 200)
          } else if (code === -1) {
            this.$showModal({
              title: '支付失败',
              content: err,
              success: (res) => {
                if (res.confirm && this.errorJump) {
                  this.gotoPayResult({ url })
                }
              },
            })
          }
        }
      },
      // 跳转支付结果页(优先使用外部传入的 payOptions)
      gotoPayResult(options = {}) {
        let { url = '', routeType = '' } = options

        if (this.payOptions?.callbackURL) {
          url = this.payOptions.callbackURL
          routeType = this.payOptions.routeType || ''
        }

        if (routeType) {
          this.$common.goRoutePage({ ...options, url, routeType })
        } else {
          this.$common.goRoutePage({ ...options, url })
        }
      },
      // 上报支付结果信息（成功1、失败2）
      async onUploadPayParamsResult(options) {
        const { errorMsg, payStatus, payOrderFlowId } = options
        await this.$axios({
          url: 'api/pay/Pay/UploadPayParamsResult',
          data: {
            MallId: this.mid,
            DataSource: this.payDataSource,
            PayOrderFlowId: payOrderFlowId,
            ComponentErrorMsg: errorMsg,
            ComponentPayStatus: payStatus,
          },
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-poppay.scss';
</style>

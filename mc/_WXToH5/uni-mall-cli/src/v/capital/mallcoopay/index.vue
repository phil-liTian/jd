<template>
  <view>
    <mc-head :class="showBg ? 'bill-headbg' : ''" backgroundValue="transparent" title="优惠买单"></mc-head>
    <view class="wrap">
      <view @tap="handleCloseKeyBoard">
        <view class="bill-top-gradient" :style="wrapStyle"></view>
        <view class="bill-home-wrapper" :class="paymentPrice > 0 && isClose ? 'pagebottomS3' : ''" :style="keyboardStyle">
          <view class="bill-scroll-body">
            <view class="bill-wrap" :style="wrapStyle">
              <view class="bill-wrap-inner">
                <view :class="isClose ? 'block-close' : ''">
                  <!-- 有待买单记录列表 -->
                  <view class="g-bill-box-list" v-if="waitPayOrderList.length">
                    <view v-for="(item, index) in waitPayOrderList" :key="index" :class="'g-bill-box' + (!item.isShow ? ' g-bill-box--hide' : '')">
                      <view @tap="gotoPage" :data-url="isDisabled ? '' : item.ItemUrl">
                        <view class="bill-box-header">
                          <view class="title">您有一笔待支付订单</view>
                          <image class="logo" :src="item.ShopLogo"></image>
                        </view>
                        <view class="bill-box-ps">
                          <view class="bill-box-p">
                            <view class="bill-box-label" v-if="item.IsAliSCF">消费金额</view>
                            <view class="bill-box-label" v-else>买单金额</view>
                            <view class="bill-box-con">
                              <mc-numdot class="amount" :number="item.PaymentAmount" unitSize="12" numSize="16" dotSize="16"></mc-numdot>
                            </view>
                          </view>

                          <template v-if="item.IsAliSCF">
                            <view class="bill-box-p">
                              <view class="bill-box-label bill-sz15 fc_default f-bold">优惠金额</view>
                              <view class="bill-box-con fc_default"> -<mc-numdot class="amount" :number="item.TotalFreeAmount" numSize="24" dotSize="19"></mc-numdot> </view>
                            </view>
                          </template>

                          <template v-else>
                            <view class="bill-box-p" v-if="item.TotalFreeAmount > 0">
                              <view class="bill-box-label">优惠金额</view>
                              <view class="bill-box-con">
                                <view class="amount"> -<mc-numdot :number="item.TotalFreeAmount" unitSize="12" numSize="16" dotSize="16"></mc-numdot> </view>
                              </view>
                            </view>
                            <view class="bill-box-p">
                              <view class="bill-box-label bill-sz15 fc_default f-bold">待付金额</view>
                              <view class="bill-box-con fc_default">
                                <mc-numdot class="amount" :number="item.OrderPrice" numSize="24" dotSize="19"></mc-numdot>
                              </view>
                            </view>
                          </template>
                        </view>
                      </view>
                      <view class="bill-box-footer" v-if="item.PaymentOrderStatus === 1">
                        <view class="payment-btns">
                          <button class="payment-btn payment-btn-default" hover-class="none" :data-orderid="item.OrderID" :data-index="index" @tap="handleCancelOrder">
                            取消订单
                            <view v-if="item.IsAliSCF" class="font10">选用的权益将被退还</view>
                          </button>
                          <button v-if="item.BtnCanPay" class="payment-btn payment-btn-primary" hover-class="none" :data-item="item" @tap="handlePay">去支付</button>
                          <button v-else class="payment-btn payment-btn-disabled" hover-class="none">
                            不可支付
                            <view class="font10">取消或在下单小程序支付</view>
                          </button>
                        </view>
                      </view>
                    </view>
                  </view>

                  <!-- 已登录 -->
                  <view class="bill-login-box" v-if="isLogin && !userData.isTimeout">
                    <view class="login-header">
                      <view class="login-mall-info">
                        <image class="logo" :src="mallData.Logo"></image>
                        <view class="name">{{ mallData.Name }}</view>
                      </view>
                    </view>
                    <view class="login-body">
                      <view class="login-user-info">
                        <view class="user-avatar" :style="userData.AvatarFormatUrl"></view>
                        <view class="info-inner">
                          <view class="title">
                            <view class="nick-name" v-if="userData.NickName">
                              {{ userData.NickName }}
                            </view>
                            <view class="vip-logo" v-if="userData.CardTitle">
                              {{ userData.CardTitle }}
                            </view>
                          </view>
                          <view class="desc" v-if="userData.CardTitle"
                            ><text class="unit">积分</text><text class="bonus">{{ userData.Bonus }}</text></view
                          >
                        </view>
                      </view>
                      <view class="pay-order-btn" @click="gotoPage" :data-url="payOrderUrl">我的买单记录<view class="arrow-r"></view> </view>
                    </view>
                  </view>
                </view>

                <!-- 系统异常 -->
                <view class="bill-login-box" v-if="isLogin && userData.isTimeout">
                  <view class="login-tip">抱歉，用户系统异常，暂不可用</view>
                  <view class="login-header">
                    <view class="login-mall-info">
                      <image class="logo" :src="mallData.Logo"></image>
                      <view class="name" v-if="mallData.Name">{{ mallData.Name }}</view>
                    </view>
                    <view class="login-btn login-btn-disabled">登录/注册</view>
                    <image class="gift-icon" mode="widthFix" src="https://i1.mallcoo.cn/sp_mall/74cat588-5b57-4063-9026-1e3251329c1f.png" />
                  </view>
                </view>

                <!-- 未登录 -->
                <view class="bill-login-box" v-if="!isLogin">
                  <view class="login-tip">Hi~登录商场会员买单有惊喜哦~</view>
                  <view class="login-header">
                    <view class="login-mall-info">
                      <image class="logo" :src="mallData.Logo"></image>
                      <view class="name" v-if="mallData.Name">{{ mallData.Name }}</view>
                    </view>
                    <view class="login-btn login-btn-primary" @tap="handleGoLogin">登录/注册</view>
                    <image class="gift-icon" mode="widthFix" src="https://i1.mallcoo.cn/sp_mall/74cat588-5b57-4063-9026-1e3251329c1f.png" />
                  </view>
                </view>

                <!-- 输入买单金额 -->
                <view class="g-bill-box">
                  <view class="jd-bt-link" v-if="isSupportJdBt">
                    <image class="icon-img" src="https://i1.mallcoo.cn/sp_mall/6aq9jffc-928f-4dd0-bb22-83367bcb9364.png" alt mode="widthFix"></image>
                    <view class="inner-con">
                      <view class="title">买单即享分期</view>
                      <view class="desc">本商户买单支持分期购(白条)</view>
                    </view>
                    <view class="bt-link-btn" @tap="handleGotoJDBt">激活分期额度</view>
                  </view>
                  <view class="bill-box-header">
                    <view class="title">我要买单</view>
                  </view>
                  <view v-if="bannerUrl" class="bill-box-banner has-banner" :style="'background-image: url(' + bannerUrl + ');'">
                    <view class="bill-box-banner-inner">
                      <image class="logo" :src="shopData.Logo" />
                      <text class="shop-name">{{ shopData.Name }}</text>
                    </view>
                  </view>
                  <view v-else class="bill-box-banner no-banner">
                    <view class="bill-box-banner-inner">
                      <image class="logo" :src="shopData.Logo" />
                      <text class="shop-name">{{ shopData.Name }}</text>
                    </view>
                  </view>
                  <view class="bill-payment-amount" :class="{ 'bill-payment-amount--bb0': mcPayConfig.useAlipaySCF }">
                    <view class="label" v-if="mcPayConfig.useAlipaySCF">消费金额</view>
                    <view class="label" v-else>买单金额</view>
                    <view class="bill-payment-control">
                      <mc-numkeyboard
                        ref="PaymentPrice"
                        name="paymentPrice"
                        :value="paymentPrice"
                        placeholder="请输入买单金额"
                        @keyboardshow="handleKeyboardShow($event, 'paymentPrice')"
                        @keyboardhide="handleKeyboardHide($event, 'paymentPrice')"
                        :scrolltop="pagescrolltop"
                        :readonly="keyBoardReadOnly"
                        @confirm="handleKeyBoardConfirm"
                        @focus="handleKeyBoardFocus"
                        @input="handleKeyBoardInput"
                      ></mc-numkeyboard>
                    </view>
                  </view>

                  <template v-if="mcPayConfig.useAlipaySCF">
                    <view class="dis_flex">
                      <view class="bill-price-tip">
                        <view>请向店员询问您的消费金额并输入</view>
                        <view>如金额不正确可能使得您的优惠权益无法使用</view>
                      </view>
                    </view>
                  </template>
                  <template v-else>
                    <view class="bill-without-amount">
                      <view class="label" v-if="!hideNotPartInPriceLabel">不参与优惠金额</view>
                      <view class="bill-payment-control">
                        <mc-numkeyboard
                          ref="NotPartInPrice"
                          name="notPartInPrice"
                          :value="notPartInPrice"
                          placeholder="输入不参与优惠金额（如酒水、套餐等）"
                          @keyboardshow="handleKeyboardShow($event, 'notPartInPrice')"
                          @keyboardhide="handleKeyboardHide($event, 'notPartInPrice')"
                          :scrolltop="pagescrolltop"
                          :readonly="keyBoardReadOnly"
                          @confirm="handleKeyBoardConfirm"
                          @focus="handleKeyBoardFocus"
                          @input="handleKeyBoardInput"
                        ></mc-numkeyboard>
                      </view>
                    </view>
                    <view :class="'bill-discount-amount ' + (freeAmount > 0 ? 'bill-discount-amount--open' : '')">
                      <view class="bill-discount-inner">
                        <view class="label">优惠金额</view>
                        <view class="amount font-bold">-<mc-numdot :number="freeAmount" numSize="15"></mc-numdot></view>
                      </view>
                    </view>
                  </template>
                </view>
              </view>
            </view>
            <view class="bill-discount">
              <template v-if="showDiscountModal">
                <mc-freeamount v-if="mcPayConfig.useAlipaySCF" ref="freeamountRef"></mc-freeamount>
                <mc-discount
                  ref="discountModal"
                  :dType="-1"
                  :mallID="mid"
                  :busiType="2"
                  :extraData="extraData"
                  :refreshData="refreshData"
                  :topHeight="dcTopHeight"
                  :isDisabled="isDisabled"
                  :freeAmount="freeAmount"
                  @RefreshEvent="discountRefresh"
                  @DisabledEvent="handleCloseKeyBoard"
                ></mc-discount>
              </template>
            </view>
          </view>
        </view>

        <template v-if="mcPayConfig.useAlipaySCF">
          <view class="fixed-bottom" v-if="paymentPrice > 0 && isClose">
            <view class="bottom-tip2">请在10分钟内完成买单，超时将自动退回您选择的权益</view>
            <view class="bottom-submits">
              <view class="desc-link" v-if="cdid" @tap="handleShowDescModal">商户说明</view>
              <view class="content"
                ><text class="label">合计优惠：</text>
                <view class="bill-amount">
                  <mc-numdot :number="freeAmount" numSize="22" dotSize="19"></mc-numdot>
                </view>
              </view>
              <view class="btn btn-disabeld" v-if="isBtnDisabled"><view class="bill-loading-ani"></view>下单中</view>
              <view class="btn" v-else @tap="handleCreateOrder"> 确认并付款 </view>
            </view>
          </view>
        </template>
        <template v-else>
          <view class="fixed-bottom" v-if="paymentPrice > 0 && isClose">
            <view class="bottom-tip" v-if="isShowCompensation">买单实付金额至多只能优惠至0.01元</view>
            <view class="bottom-submits">
              <view class="desc-link" v-if="cdid" @tap="handleShowDescModal">商户说明</view>
              <view class="content"
                ><text class="label">实付款：</text>
                <view class="bill-amount">
                  <mc-numdot :number="actualPaymentPrice" numSize="22" dotSize="19"></mc-numdot>
                </view>
              </view>
              <view class="btn btn-disabeld" v-if="isBtnDisabled"><view class="bill-loading-ani"></view>下单中</view>
              <view class="btn" v-else @tap="handleCreateOrder"> 确认买单 </view>
            </view>
          </view>
        </template>
      </view>
    </view>

    <mc-poppay ref="popPay" :errorJump="false" @closeCB="closepay"></mc-poppay>
    <mc-modal ref="mcModal"></mc-modal>
    <mc-modal ref="mcModal1"></mc-modal>
    <mc-modal ref="mcModal2"></mc-modal>
    <mc-popdes :show="showDesc" title="商户说明" subTitle="商户对此买单订单的说明" confirmText="知道了" :content="payDesc" @confirm="confirmDescCallBack"></mc-popdes>
  </view>
</template>

<script>
  import WxCountUp from '@/libs/utils/extra_library/countup.js'
  import mcNumkeyboard from './components/mc-numkeyboard/mc-numkeyboard'
  import mcNumdot from './components/mc-numdot/mc-numdot'
  import mcPopdes from './components/mc-popdes/mc-popdes'
  import mcFreeamount from './components/mc-freeamount/mc-freeamount'

  import { mapGetters } from 'vuex'
  import myMixin from './utils/mixin'

  export default {
    mixins: [myMixin],
    data() {
      return {
        url: '',
        shopId: 0,
        buyType: 4,
        btnType: 2,
        swiperIdx: 0,
        paymentPrice: 0,
        notPartInPrice: 0,
        actualPaymentPrice: 0,
        isClose: false,
        showBg: false,
        keyboardStyle: '',
        extraData: {},
        refreshData: {},
        userData: {},
        shopData: {},
        mallData: {},
        bannerUrl: '',
        rightsModelList: [],
        waitPayOrderList: [],
        pagescrolltop: 0,
        hideNotPartInPriceLabel: true,
        isBtnDisabled: false,
        isShowCompensation: false,
        showDiscountModal: false,
        freeAmount: 0,
        interval: 1000,
        localStartTime: 0,
        count: 0,
        keyBoardReadOnly: false,
        isDisabled: false,
        mpAccountName: '',
        mpAccountUserId: 0,
        preUserOrderId: '',
        isSupportJdBt: false,
        jdBtUrl: '',
        showDesc: false,
        payDesc: '',
        cdid: '',
        name: '',
        isAddCache: false,
        isLogin: false,
        dcTopHeight: 0,
        payOrderUrl: '',
        outShopId: 0,
        isFromSCFBack: false, // 商场付支付返回
        firstLoad: true,
        payExtraData: {},
        timer: null,
        mcPayConfig: {
          useAlipaySCF: false,
        },
      }
    },
    components: {
      mcNumkeyboard,
      mcNumdot,
      mcPopdes,
      mcFreeamount,
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'homePageUrl', 'lightUid', 'wxOpenId', 'miniOpenId', 'platform', 'isInsideWechat']),
    },
    watch: {
      url: {
        immediate: true,
        handler(val) {
          if (val) {
            const path = `/v/index/index?mid=${this.mid}&url=${encodeURIComponent(val)}`
            this.shareData = Object.assign({}, this.shareData, {
              path,
            })
          }
        },
      },
    },
    onLoad() {
      this.countUp = new WxCountUp(
        'actualPaymentPrice',
        0,
        {
          decimalPlaces: 2,
          duration: 0.5,
        },
        this
      )
      const { bt, sid, payment_price, notpartin_price, mp_accountname, mp_userId, IsSignUp, actStatus, cdid } = this.$Route.query

      this.shopId = sid
      this.paymentPrice = payment_price || 0
      this.notPartInPrice = notpartin_price || 0
      this.buyType = bt || 4
      this.isLogin = this.$common.isLogin()
      this.mpAccountName = mp_accountname || ''
      this.mpAccountUserId = mp_userId || 0
      this.payOrderUrl = `/v/capital/mallcoopay/orderList?sid=${this.shopId}`

      if (this.buyType == 3) {
        this.keyBoardReadOnly = this.paymentPrice > 0
      }

      if (this.notPartInPrice > 0) {
        this.hideNotPartInPriceLabel = false
      }

      if (IsSignUp || actStatus == 1) {
        this.addMXFQUserInfo()
      }

      if (cdid) {
        this.cdid = cdid
        this.getDesc()
      } else {
        this.cdid = ''
      }

      if (this.platform === 'mp-alipay') {
        this.mcPayConfig.useAlipaySCF = true
      }

      this.getShopDetail()
      this.getMallDetail()
      this.calcPay(this.paymentPrice > 0 ? 'scroll' : 'notscroll')

      this.updateTopHeightLayout()
      // #ifdef MP-WEIXIN || H5
      uni.onWindowResize(this.updateTopHeightLayout)
      // #endif
    },

    onShow() {
      if (this.isFromSCFBack) {
        this.resetPayData()
      }
      this.getMcPayConfig()
      this.getData()
      setTimeout(
        () => {
          this.getWaitPayOrderList()
        },
        this.isFromSCFBack ? 800 : 0
      )
      this.isFromSCFBack = false
    },

    onHide() {
      this.destoryCountDown()
    },

    onUnload() {
      this.destoryCountDown()
      if (this.preUserOrderId) {
        this.handleOutPreOrderCache()
      }
      // #ifdef MP-WEIXIN || H5
      this.updateTopHeightLayout && uni.offWindowResize(this.updateTopHeightLayout)
      // #endif
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '优惠买单',
      }
    },
    methods: {
      updateTopHeightLayout() {
        this.dcTopHeight = this.$common.isLogin() ? this.calcTopHeight(570) : 0
      },
      calcTopHeight(w) {
        const res = uni.getSystemInfoSync()
        const rpxValue = w * (res.windowWidth / 750)
        const totalHeight = rpxValue + this.navigationBarHeight
        return totalHeight
      },
      destoryCountDown() {
        if (this.timer) {
          clearTimeout(this.timer)
          this.timer = null
          this.count = 0
        }
      },

      // 获取商户买单开通状态
      async getMcPayConfig() {
        if (this.firstLoad) {
          uni.showLoading({
            mask: true,
            title: '',
          })
        }

        let source = 1
        if (this.platform === 'mp-weixin') {
          source = 1 // 微信小程序
        } else if (this.platform === 'h5') {
          source = 2 // H5
        } else if (this.platform === 'mp-alipay') {
          source = 3 // 支付宝小程序
        }

        try {
          const res = await this.$axios({
            url: 'api/mallcoopay/MallPay/GetStatus',
            data: {
              MallID: this.mid,
              ShopID: this.shopId,
              Source: source,
              CBUrl: this.domain.slice(0, -1) + this.url, // TODO
            },
          })

          if (res?.m === 1 && res.d) {
            const result = res.d

            let errMsg = ''
            if (!result.IsNormal && !result.IsAlipaySCF) {
              errMsg = `当前商户尚未支持扫码买单，敬请期待`
            } else if (!result.IsAlipaySCF && result.IsNormal) {
              if (!(this.platform === 'mp-weixin' || (this.platform === 'h5' && this.isInsideWechat))) {
                errMsg = `当前商户买单请使用<div style="display:inline-block;vertical-align:middel;width:20px;height:20px;"><img src="https://i1.mallcoo.cn/sp_mall/71del2d4-0470-4f8c-9171-9462627abc84.png" style="width: 100%;height:100%;" /></div>微信扫码打开`
              }
            } else if (!result.IsNormal && result.IsAlipaySCF) {
              if (this.platform !== 'mp-alipay') {
                errMsg = `当前商户买单请使用<div style="display:inline-block;vertical-align:middel;width:20px;height:20px;"><img src="https://i1.mallcoo.cn/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" style="width:100%;height:100%;" /></div>支付宝扫码打开`
              }
            }

            if (errMsg) {
              this.$nextTick(() => {
                this.$showModal({
                  name: 'mcModal1',
                  title: '提示',
                  content: errMsg,
                  useRichText: true,
                  showCancel: false,
                  success: (res) => {
                    if (res.confirm) {
                      this.$common.goRoutePage({ url: this.homePageUrl, routeType: 'replaceAll' })
                    }
                  },
                })
              })
            } else {
              this.isSupportJdBt = result.IsSupportMXFQJD
              this.jdBtUrl = result.MXFQJDUrl
              if (result.IsAlipaySCF && this.platform === 'mp-alipay') {
                this.getOutShopId()
                this.mallPayUserAuthorize()
              }
            }
          } else {
            if (this.platform === 'mp-alipay') {
              this.$nextTick(() => {
                this.$showModal({
                  name: 'mcModal1',
                  title: '提示',
                  content: res?.msg || '获取买单状态异常',
                  confirmText: '立即重试',
                  cancelText: '返回首页',
                  success: (res) => {
                    if (res.confirm) {
                      this.firstLoad = true
                      this.getMcPayConfig()
                    } else if (res.cancel) {
                      this.$common.goRoutePage({ url: this.homePageUrl, routeType: 'replaceAll' })
                    }
                  },
                })
              })
            }
          }
        } catch (e) {}

        if (this.firstLoad) {
          uni.hideLoading()
          this.firstLoad = false
        }
      },

      getData() {
        if (!this.showDiscountModal && this.rightsModelList.length) {
          this.rightsModelList = []
        }
        this.$store.dispatch('user/addUuidInfo', { busiType: 2 })
        Promise.all([this.getUserInfo()]).then(() => {
          if ((this.buyType == 2 || this.buyType == 3) && this.mpAccountName && !this.isAddCache) {
            this.createPreOrderCache()
          }
        })
      },

      handleGoLogin() {
        this.$common.goAuthPage({ url: this.url })
      },

      async cancleOrder(orderId, cb) {
        uni.showLoading({
          mask: true,
          title: '正在取消订单...',
        })

        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/CancelOrder',
          data: {
            OrderID: orderId,
            UUID: this.lightUid,
          },
        })

        uni.hideLoading()

        if (res.m === 1) {
          cb()
        } else if (res.m === 1132) {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            mask: true,
            title: '操作异常，该订单已取消，请勿重复操作！',
          })
          setTimeout(() => {
            this.getWaitPayOrderList()
          }, 2000)
        } else if (res.m === 1135) {
          this.$showModal({
            name: 'mcModal2',
            title: '订单取消失败',
            content: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
            showCancel: false,
            success: (res) => {},
          })
        }
      },

      async handleOutPreOrderCache() {
        await this.$axios({
          url: 'api/mallcoopay/MallPay/OutPreOrderCache',
          data: {
            MallID: this.mid,
            PreUserOrderId: this.preUserOrderId,
          },
        })
      },

      async addMXFQUserInfo() {
        await this.$axios({
          url: 'api/mallcoopay/MallPay/AddMXFQUserInfo',
          data: {
            MallID: this.mid,
          },
        })
      },

      async getWaitPayOrderList() {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderList',
          data: {
            MallID: this.mid,
            ShopID: this.shopId,
            UUID: this.lightUid,
            OrderStatus: 1,
          },
        })
        if (!this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          const waitPayOrderList = result.map((item) => {
            const orderSnapshot = `/v/capital/mallcoopay/orderSnapshot?orderid=${item.OrderID}&sid=${item.ShopID}`
            const orderDetail = `/v/capital/mallcoopay/orderDetail?orderid=${item.OrderID}&sid=${item.ShopID}`
            const CountTime = new Date(item.ExpireDate.replace(/\./g, '/')).getTime() - new Date(item.NowDate.replace(/\./g, '/')).getTime()

            let ShopLogo = ''
            if (!this.$common.isNullOrEmpty(item.ShopLogo)) {
              ShopLogo = this.$common.formatImgUrl(item.ShopLogo, 72, 72, 1, 100, '_raw')
            } else {
              ShopLogo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
            }

            return {
              CountTime,
              ItemUrl: item.PaymentOrderStatus === 1 ? orderSnapshot : orderDetail,
              ShopLogo,
              ShopID: item.ShopID,
              OrderID: item.OrderID,
              PayOrderID: item.PayOrderID,
              PaymentOrderStatus: item.PaymentOrderStatus,
              PaymentAmount: this.$common.priceToYuan(item.PaymentAmount),
              TotalFreeAmount: this.$common.priceToYuan(item.TotalFreeAmount),
              OrderPrice: this.$common.priceToYuan(item.OrderPrice),
              SCFBizNo: item.SCFBizNo,
              IsAliSCF: item.IsAliSCF,
              BtnCanPay: this.checkCanUsePay(item.IsAliSCF),
              isShow: true,
            }
          })
          this.count = 0
          this.waitPayOrderList = waitPayOrderList
          this.localStartTime = new Date().getTime()
          this.calcTime()
        } else {
          this.waitPayOrderList = []
        }
      },

      onPageScroll(e) {
        this.pagescrolltop = e.scrollTop

        if (e.scrollTop > this.statusBarHeight) {
          if (!this.showBg) {
            this.showBg = true
          }
        } else {
          if (this.showBg) {
            this.showBg = false
          }
        }
      },

      async getOutShopId() {
        try {
          const res = await this.$axios({
            url: 'api/mallcoopay/MallPay/GetOutShopID',
            data: {
              MallID: this.mid,
              ShopID: this.shopId,
            },
          })
          if (res.m === 1 && res.d) {
            this.outShopId = res.d.OutShopID
          }
        } catch (e) {
          this.getOutShopId()
        }
      },

      handleCreateOrder() {
        this.$common.throttle(async () => {
          let alipaySCF = {}
          let currentSource = 0
          this.isBtnDisabled = true

          // 支付宝商场付
          if (this.mcPayConfig.useAlipaySCF) {
            if (!this.outShopId) {
              this.$common.showToast('下单失败，请重试')
              this.isBtnDisabled = false
              return
            }
            alipaySCF = {
              IsAliSCF: true,
              AliUserID: this.miniOpenId,
              OutShopID: this.outShopId,
            }
            currentSource = 1
            // 下单前需要再校验一次用户是否授权
            try {
              const res1 = await this.$axios({
                url: 'api/mallcoopay/MallPay/GetSCFUserAuth',
                data: {
                  MallID: this.mid,
                  AliUID: this.miniOpenId,
                },
              })
              if (res1?.m === -1 || (res1.m === 1 && !res1?.d?.IsAgree)) {
                this.$common.showToast('用户未授权, 请刷新页面后重试')
                this.isBtnDisabled = false
                return
              }
            } catch (e) {}
          }

          const res = await this.$axios({
            url: 'api/mallcoopay/MallPay/CreateOrder',
            data: {
              MallID: this.mid,
              ShopID: this.shopId,
              BuyType: this.buyType, //（买单方式 1|线下物料码，2|猫管家商户码，3|猫管家指定金额, 4|应用内链接进入）
              PaymentPrice: this.$common.signFigures(this.paymentPrice * 100),
              NotPartInPrice: this.$common.signFigures(this.notPartInPrice * 100),
              FreeAmount: this.$common.signFigures(this.freeAmount * 100),
              RightsModelList: this.rightsModelList,
              MallName: this.mallData.Name,
              UUID: this.lightUid,
              WxOpenID: this.wxOpenId,
              MPAccountName: this.mpAccountName,
              MPAccountUserId: this.mpAccountUserId,
              PreUserOrderId: this.preUserOrderId,
              CDescriptionID: this.cdid || '',
              CurrentSource: currentSource,
              ...alipaySCF,
            },
          })

          if (res?.m === 1134) {
            this.$showModal({
              name: 'mcModal1',
              title: '下单失败',
              content: '支付下单失败，已取消当前订单并退回权益。请重试或联系商场服务人员。',
              showCancel: false,
              cancelText: '确定',
              success: (res) => {
                if (res.confirm) {
                  this.isFromSCFBack = false
                  this.resetPayData()
                  this.getWaitPayOrderList()
                }
              },
            })
            return
          }

          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            this.preUserOrderId = ''

            if (result.PayOrderID) {
              if (this.mcPayConfig.useAlipaySCF) {
                this.isFromSCFBack = true
              }
              this.payExtraData = {
                orderId: result.OrderID,
                shopId: result.ShopID,
              }
              this.openMallcooPay({
                id: result.PayOrderID,
                extra: {
                  channel: currentSource,
                  checkSCFUserAuth: false,
                },
                fail: (res) => {
                  // 支付宝商场付支付失败，重置页面数据
                  this.isFromSCFBack = false
                  this.resetPayData()
                  this.getWaitPayOrderList()
                  this.$common.showToast(res.errMsg)
                },
                success: (res) => {
                  this.$common.goRoutePage({ url: `/v/capital/mallcoopay/paymentResult`, routeType: 'replaceAll', query: { orid: this.payExtraData.orderId, sid: this.payExtraData.shopId } })
                },
              })
            } else {
              if (result.OrderID) {
                this.$common.goRoutePage({ url: `/v/capital/mallcoopay/paymentResult`, routeType: 'replaceAll', query: { orid: result.OrderID, error: res.m !== 1 ? encodeURIComponent(res.e || '') : '', sid: result.ShopID } })
              } else {
                this.$common.showToast(res.e)
              }
            }
          } else {
            this.$common.goRoutePage({
              url: '/v/capital/mallcoopay/error',
              query: {
                sid: this.shopId,
                error: res.e ? encodeURIComponent(res.e) : '',
              },
              routeType: 'replaceAll',
            })
          }
        })()
      },

      closepay() {
        this.resetPayData()
        this.getWaitPayOrderList()
      },

      handleSwiperChage(e) {
        this.swiperIdx = e.detail.current
      },

      handleCloseKeyBoard() {
        this.$refs.PaymentPrice && this.$refs.PaymentPrice.handleConfirm()
        this.$refs.NotPartInPrice && this.$refs.NotPartInPrice.handleConfirm()
      },

      handleKeyBoardInput(e) {
        const { name, value } = e.detail
        this[name] = value
        if (this.showDiscountModal) {
          this.resetDiscount()
          this.showDiscountModal = false
        }
      },

      handleKeyBoardFocus(e) {
        const { name } = e.detail
        if (name === 'paymentPrice') {
          this.$refs.NotPartInPrice && this.$refs.NotPartInPrice.handleConfirm()
        } else if (name === 'notPartInPrice') {
          this.$refs.PaymentPrice && this.$refs.PaymentPrice.handleConfirm()
        }
        this.isDisabled = true
      },

      handleKeyBoardConfirm(e) {
        const { name, value } = e.detail
        this[name] = value
        this.isDisabled = false
        this.calcPay(this.paymentPrice > 0 ? 'scroll' : 'notscroll')
      },

      handleKeyboardShow(e, name) {
        if (name === 'notPartInPrice') {
          this.hideNotPartInPriceLabel = false
        }
        this.keyboardStyle = `${e.detail.keyboardStyle}`
        this.$nextTick(() => {
          uni.pageScrollTo({
            scrollTop: this.paymentPrice > 0 ? 0 : e.detail.scrollTop,
          })
        })
      },

      handleKeyboardHide(e, name) {
        if (name === 'notPartInPrice') {
          if (this[name] == 0) {
            this.hideNotPartInPriceLabel = true
          }
        }
        this.keyboardStyle = ''
      },

      calcPay(scroll = '') {
        let payBaseUrl = ''
        if (this.buyType == 2 || this.buyType == 3) {
          payBaseUrl = `/v/capital/mallcoopay/index?bt=${this.buyType}&mid=${this.mid}&sid=${this.shopId}&mp_accountname=${this.mpAccountName}&mp_userId=${this.mpAccountUserId}`
        } else {
          payBaseUrl = `/v/capital/mallcoopay/index?bt=${this.buyType}&mid=${this.mid}&sid=${this.shopId}`
        }

        if (scroll === 'scroll' && !this.isClose) {
          setTimeout(function () {
            uni.pageScrollTo({
              duration: 0,
              scrollTop: 0,
            })
          }, 50)

          this.isClose = true
        } else if (scroll === 'notscroll' && this.isClose) {
          this.isClose = false
        }

        if (this.paymentPrice > 0 && +this.notPartInPrice > +this.paymentPrice) {
          this.notPartInPrice = this.paymentPrice
        }

        this.url = `${payBaseUrl}&payment_price=${this.paymentPrice}&notpartin_price=${this.notPartInPrice}`

        if (this.paymentPrice > 0 && !this.showDiscountModal) {
          const needPayAmount = this.$common.signFigures(this.paymentPrice * 100) - this.$common.signFigures(this.notPartInPrice * 100)
          const actualPaymentPrice = this.$common.priceToYuan(this.$common.signFigures(this.paymentPrice * 100))

          if (needPayAmount > 0) {
            this.extraData = {
              MallID: this.mid,
              BusiID: '',
              NeedPayAmount: needPayAmount,
              canUse: true,
              mType: 0,
              ExtendFields: JSON.stringify({
                ShopID: this.shopId,
                UUID: this.lightUid,
              }),
              timetip: new Date().valueOf(),
            }
            this.refreshData = {}
            this.showDiscountModal = true
            setTimeout(() => {
              this.discountModal = this.$refs.discountModal
              this.discountModal.getRightsModelList()
            }, 100)
          }

          this.setActualPaymentPrice(actualPaymentPrice)
        }
      },

      resetDiscount() {
        this.freeAmount = 0
        this.isShowCompensation = false
        this.rightsModelList = []
      },

      setActualPaymentPrice(num) {
        if (this.isIos) {
          this.countUp.update(num)
        } else {
          setTimeout(() => {
            this.countUp.update(num)
          }, 200)
        }
      },

      async getShopDetail() {
        const res = await this.$axios({
          url: 'api/home/shop/get',
          data: {
            ID: this.shopId,
            MallID: this.mid,
          },
        })
        if (!this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          if (!this.$common.isNullOrEmpty(result.Logo)) {
            result.Logo = this.$common.formatImgUrl(result.Logo, 160, 160)
          } else {
            result.Logo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
          }
          if (!this.$common.isNullOrEmpty(result.Photo)) {
            this.bannerUrl = this.$common.formatImgUrl(result.Photo, 638, 240, 1, 100, '_raw')
          }
          this.shopData = result
        } else {
          this.shopData = {
            Name: '',
            Logo: 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png',
          }
        }
      },

      async getMallDetail() {
        const res = await this.$axios({
          url: 'api/home/Mall/Get',
          data: {
            ID: this.mid,
          },
        })
        if (!this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          if (result.Logo) {
            result.Logo = this.$common.formatImgUrl(result.Logo, 80, 80)
          } else {
            result.Logo = 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png'
          }
          this.mallData = result
        } else {
          this.mallData = {
            Name: '',
            Logo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
          }
        }
      },

      async createPreOrderCache() {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/CreatePreOrderCache',
          data: {
            ShopID: this.shopId,
            MPAccountName: this.mpAccountName,
            UUID: this.lightUid,
            NickName: this.userData.NickName,
            Avatar: this.userData.Avatar,
          },
        })
        if (res.m === 1) {
          this.preUserOrderId = res.d?.PreUserOrderId || ''
          this.isAddCache = true
        }
      },

      getUserInfo() {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/mallcoopay/MallPay/GetUserInfo',
            data: {
              MallID: this.mid,
            },
          })

          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d

              if (result.Bonus > 9999) {
                if (result.Bonus > 1000000) {
                  result.Bonus = '100w+'
                } else {
                  result.Bonus = parseInt((result.Bonus / 10000) * 10) / 10 + 'w'
                }
              }

              if (!this.$common.isNullOrEmpty(result.Avatar)) {
                result.AvatarFormatUrl = `background-image:url(${this.$common.formatImgUrl(result.Avatar, 130, 130, 1, 100, '_raw')})`
              } else {
                result.AvatarFormatUrl = 'background-image:url(https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg)'
              }

              this.userData = result
              resolve()
            }
          }
        })
      },

      discountRefresh(e) {
        const { Amount, AllowanceAmount } = e.detail.data
        const PartInDiscountAmount = this.$common.signFigures(this.paymentPrice * 100) - this.$common.signFigures(this.notPartInPrice * 100)
        let actualPaymentPrice = 0
        this.rightsModelList = JSON.parse(JSON.stringify(this.discountModal.getRightsModelList().list))

        if (+Amount >= +PartInDiscountAmount) {
          if (AllowanceAmount > 0) {
            actualPaymentPrice = this.$common.priceToYuan(this.$common.signFigures(this.notPartInPrice * 100) + 1)
            this.isShowCompensation = !(this.notPartInPrice > 0)
            this.freeAmount = this.$common.priceToYuan(PartInDiscountAmount)
          } else {
            actualPaymentPrice = this.notPartInPrice
            this.isShowCompensation = false
            this.freeAmount = this.$common.priceToYuan(PartInDiscountAmount)
          }
        } else {
          actualPaymentPrice = this.$common.priceToYuan(this.$common.signFigures(this.paymentPrice * 100) - Amount)
          this.isShowCompensation = false
          this.freeAmount = this.$common.priceToYuan(Amount)
        }

        this.setActualPaymentPrice(actualPaymentPrice)

        this.refreshData = {
          needFresh: true,
          data: actualPaymentPrice * 100,
          timetip: new Date().valueOf(),
        }

        if (this.mcPayConfig.useAlipaySCF) {
          this.$nextTick(() => {
            this.$refs.freeamountRef.render({
              value: this.freeAmount,
              isShow: this.freeAmount > 0,
            })
          })
        }
      },

      handleCancelOrder(e) {
        if (this.isDisabled) return
        const { orderid, index } = e.currentTarget.dataset
        this.$showModal({
          title: '提示',
          content: '是否确认取消订单？',
          success: (res) => {
            if (res.confirm) {
              this.$common.throttle(() => {
                this.cancleOrder(orderid, () => {
                  this.waitPayOrderList[index].isShow = false
                })
              }, 1000)()
            }
          },
        })
      },

      handlePay(e) {
        if (this.isDisabled) return
        const { item } = e.currentTarget.dataset
        const { PayOrderID, SCFBizNo, OrderID, IsAliSCF, ShopID } = item
        this.payExtraData = {
          orderId: OrderID,
          shopId: ShopID,
        }
        this.openMallcooPay({
          id: IsAliSCF ? SCFBizNo : PayOrderID,
          extra: {
            channel: IsAliSCF ? 1 : 0,
            checkSCFUserAuth: true,
          },
          fail: (res) => {
            this.resetPayData()
            this.getWaitPayOrderList()
            this.$common.showToast(res.errMsg)
          },
          success: (res) => {
            this.$common.goRoutePage({ url: `/v/capital/mallcoopay/paymentResult`, routeType: 'replaceAll', query: { orid: this.payExtraData.orderId, sid: this.payExtraData.shopId } })
          },
        })
      },

      resetPayData() {
        this.setActualPaymentPrice(0)
        this.url = `/v/capital/mallcoopay/index?bt=4&mid=${this.mid}&sid=${this.shopId}&payment_price=0&notpartin_price=0`
        this.mpAccountName = ''
        this.mpAccountUserId = 0
        this.buyType = 4
        this.freeAmount = 0
        this.paymentPrice = 0
        this.notPartInPrice = 0
        this.isClose = false
        this.showDiscountModal = false
        this.keyBoardReadOnly = false
        this.hideNotPartInPriceLabel = true
        this.isBtnDisabled = false
        this.rightsModelList = []
        this.cdid = ''
        this.payDesc = ''
      },

      startCountDown(i) {
        if (this.waitPayOrderList[i].CountTime < 0) {
          this.waitPayOrderList[i].CountDownText = ''
          this.waitPayOrderList[i].isShow = false
        } else {
          this.waitPayOrderList[i].CountDownText = this.$common.formatDuring(this.waitPayOrderList[i].CountTime)
          this.waitPayOrderList[i].CountTime -= this.interval
        }
      },

      calcTime() {
        this.setCountTime()

        const offset = new Date().getTime() - (this.localStartTime + this.count * this.interval)
        let nextTime = this.interval - offset
        if (nextTime < 0) {
          nextTime = 0
        }
        this.count++

        if (!this.waitPayOrderList.some((item) => item.isShow)) {
          this.destoryCountDown()
        } else {
          this.timer = setTimeout(() => {
            this.calcTime()
          }, nextTime)
        }
      },

      setCountTime() {
        this.waitPayOrderList.forEach((item, index) => {
          if (item.isShow) {
            this.startCountDown(index)
          }
        })
      },

      handleGotoJDBt() {
        if (this.jdBtUrl) {
          this.$common.goRoutePage({ url: this.jdBtUrl, isH5: true })
        }
      },

      async getDesc() {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetShopDesc',
          data: {
            ID: this.cdid,
          },
        })
        if (res.m === 1) {
          this.payDesc = res.d?.Desc || ''
        }
      },

      confirmDescCallBack() {
        this.showDesc = false
      },

      handleShowDescModal() {
        this.showDesc = true
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import './assets/common.scss';

  $new_bill_bg: linear-gradient(180deg, #fbdca7 0%, rgba(#fbdca7, 0) 100%) !default;

  %box {
    border-radius: 16rpx;
    background: $block-bg-white;
    box-shadow: 0 0 20rpx 0 rgba(#ccc, 0.3);
  }

  .block-close {
    overflow: hidden;
    visibility: hidden;
    animation: close 0.25s linear forwards;
    & + .g-bill-box {
      margin-top: 0;
    }
  }

  .bill-home-wrapper {
    position: relative;
  }

  .payment-btns {
    display: flex;
    .payment-btn {
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      flex-direction: column;
      height: 80rpx;
      font-size: $h3-font-size;
      border-radius: 44rpx;
      &-default {
        color: $gray-300;
        border: 1px solid #eee;
      }
      &-primary {
        background: $btn-bg;
        font-weight: bold;
        color: $white;
      }
      &-disabled {
        background: #ddd;
        font-weight: bold;
        color: $white;
      }
      & + .payment-btn {
        margin-left: 36rpx;
      }
    }
  }

  .bill-top-gradient {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    padding-bottom: 400rpx;
    background: $new_bill_bg;
  }

  @keyframes close {
    0% {
      max-height: 50vh;
      opacity: 1;
    }
    100% {
      max-height: 0;
      opacity: 0;
    }
  }

  .bill-headbg {
    .navbar {
      background: $new_bill_bg !important;
    }
  }

  .bill-scroll-body {
    min-height: 100vh;
  }

  .bill-wrap-inner {
    padding: 35rpx $padlr_normal 28rpx;
  }

  .bill-discount {
    padding: 0 $padlr_normal;
  }

  .g-bill-box-list {
    .g-bill-box {
      &:nth-child(1) {
        margin-top: 0 !important;
      }
    }
  }

  .bill-login-box {
    padding: 20rpx 22rpx;
    margin-top: 28rpx;
    @extend %box;
    .login-header {
      display: flex;
      align-items: center;
      background: #f8f5f0;
      border-radius: 14rpx;
      position: relative;
      padding: 24rpx;
      .gift-icon {
        position: absolute;
        width: 88rpx;
        top: -62rpx;
        right: 40rpx;
      }
    }
    .login-mall-info {
      display: flex;
      align-items: center;
      flex: 1;
      min-width: 0;
      overflow: hidden;
      .logo {
        width: 72rpx;
        height: 72rpx;
        border-radius: 12rpx;
        margin-right: 16rpx;
      }
      .name {
        flex: 1;
        min-width: 0;
        font-size: 30rpx;
        line-height: 34rpx;
        font-weight: 500;
        color: #444;
        word-break: break-all;
        @extend %ellipsis;
      }
    }

    .login-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      margin-left: auto;
      width: 156rpx;
      height: 56rpx;
      border-radius: 23rpx;
      color: $white;
      font-size: $h5-font-size;
      line-height: 1;
      &-primary {
        background: $btn-bg;
      }
      &-disabled {
        background: #ddd;
      }
      .arrow-r {
        border-color: $white;
        width: 12rpx;
        height: 12rpx;
      }
    }

    .login-tip {
      margin-top: 28rpx;
      margin-bottom: 24rpx;
      font-size: 34rpx;
      color: #444444;
      font-weight: 500;
      word-break: break-all;
    }

    .login-body {
      display: flex;
      .pay-order-btn {
        display: flex;
        align-items: center;
        margin-left: auto;
        font-size: 22rpx;
        color: #909399;
        .arrow-r {
          border-color: #ddd;
          width: 12rpx;
          height: 12rpx;
        }
      }
    }

    .login-user-info {
      display: flex;
      flex: 1;
      min-width: 0;
      align-items: center;
      margin-top: 27rpx;
      margin-bottom: 18rpx;
      .user-avatar {
        width: 90rpx;
        height: 90rpx;
        border-radius: 50%;
        margin-right: 19rpx;
        background-size: cover;
        background-repeat: no-repeat;
      }
      .info-inner {
        flex: 1;
        min-width: 0;
        .nick-name {
          font-weight: bold;
          max-width: 80%;
          margin-right: 8rpx;
          @extend %ellipsis;
        }
        .title {
          display: flex;
          align-items: center;
          font-size: $h4-font-size;
        }
        .desc {
          display: flex;
          align-items: center;
          margin-top: 8rpx;
          .unit {
            font-size: 22rpx;
            margin-right: 4rpx;
            color: $gray-300;
          }
          .bonus {
            font-size: 24rpx;
            color: $theme-color;
          }
        }
        .vip-logo {
          display: flex;
          align-items: center;
          border: 2rpx solid $theme-color;
          border-radius: 15rpx;
          height: 30rpx;
          padding: 0 12rpx;
          font-size: 18rpx;
          color: $theme-color;
        }
      }
    }
  }

  .g-bill-box {
    margin-top: 28rpx;
    padding-top: 28rpx;
    @extend %box;
    max-height: 50vh;
    &--hide {
      max-height: 0;
      overflow: hidden;
      visibility: hidden;
      transition: all 0.3s;
      padding: 0;
      margin: 0;
    }
    .bill-box-header {
      display: flex;
      align-items: center;
      padding: 0 24rpx;
      .title {
        font-size: 36rpx;
        font-weight: bold;
      }
      .logo {
        margin-left: auto;
        width: 50rpx;
        height: 50rpx;
        border-radius: 8rpx;
      }
    }

    .bill-box-banner {
      margin: 24rpx auto 0;
      .bill-box-banner-inner {
        position: relative;
        display: flex;
        align-items: center;
        .logo {
          width: 72rpx;
          height: 72rpx;
          border-radius: 12rpx;
          margin-right: 16rpx;
        }
        .shop-name {
          flex: 1;
          min-width: 0;
          font-size: 30rpx;
          word-break: break-all;
          font-weight: 500;
        }
      }
      &.has-banner {
        position: relative;
        padding: 24rpx;
        width: 100%;
        max-width: 638rpx;
        height: 240rpx;
        overflow: hidden;
        border-radius: 24rpx;
        background-size: cover;
        background-position: center center;
        background-repeat: no-repeat;
        &::before {
          content: '';
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          background-image: linear-gradient(180deg, rgba(0, 0, 0, 0.48) 0%, rgba(0, 0, 0, 0.12) 99%);
        }
        .bill-box-banner-inner {
          .shop-name {
            text-shadow: 0 2rpx 8rpx rgba(0, 0, 0, 0.18);
            color: #fff;
          }
        }
      }
      &.no-banner {
        width: 100%;
        max-width: 638rpx;
        padding: 24rpx;
        background: #f6f6f6;
        border-radius: 14rpx;
        .bill-box-banner-inner {
          .shop-name {
            color: #444;
          }
        }
      }
    }
    .bill-payment-amount {
      position: relative;
      display: flex;
      align-items: center;
      margin-top: 13rpx;
      padding: 0 24rpx;
      /deep/ .keyboard-input-control {
        padding: 36rpx 0;
      }
      &:not(.bill-payment-amount--bb0) {
        &::after {
          content: '';
          position: absolute;
          left: 24rpx;
          right: 24rpx;
          bottom: 0;
          height: 2rpx;
          background: #f4f4f4;
        }
      }
      .label {
        font-size: $h4-font-size;
        color: $gray-400;
      }
      /deep/ .keyboard-input {
        font-size: 48rpx;
      }
    }
    .bill-payment-control {
      flex: 1;
      min-width: 0;
    }
    .bill-without-amount {
      display: flex;
      align-items: center;
      padding: 0 24rpx;
      /deep/ .keyboard-input-control {
        padding: 36rpx 0 40rpx;
      }
      .label {
        font-size: $h4-font-size;
        color: $gray-400;
      }
      /deep/ .keyboard-input {
        font-size: $h4-font-size;
      }
    }
    .bill-discount-amount {
      background: rgba-theme-color(0.2);
      color: $theme-color;
      border-radius: 0 0 16rpx 16rpx;
      max-height: 0;
      overflow: hidden;
      transition: all 0.3s linear;
      &--open {
        max-height: 25vh;
      }
      .bill-discount-inner {
        padding: 32rpx 24rpx;
        display: flex;
        align-items: center;
      }
      .label {
        font-size: $h3-font-size;
      }
      .amount {
        margin-left: auto;
      }
    }
    .bill-price-tip {
      display: inline-block;
      font-size: 24rpx;
      color: #f76a49;
      padding: 10rpx 16rpx;
      position: relative;
      line-height: 28rpx;
      text-align: right;
      background: rgba(#f76a49, 0.12);
      border-radius: 8rpx;
      margin-bottom: 32rpx;
      margin-left: auto;
      margin-right: 24rpx;
      &::before {
        content: '';
        position: absolute;
        right: 50rpx;
        top: -30.5rpx;
        width: 0;
        height: 0;
        border-style: solid;
        border-width: 16rpx;
        border-color: transparent transparent rgba(#f76a49, 0.12) transparent;
      }
    }
    .bill-box-ps {
      margin-top: 41rpx;
      padding: 0 24rpx;
    }
    .bill-box-p {
      display: flex;
      align-items: flex-end;
      & + .bill-box-p {
        margin-top: 32rpx;
      }
      .bill-box-label {
        color: $gray-400;
      }
      .bill-box-con {
        display: flex;
        margin-left: auto;
        align-items: baseline;
      }
    }
    .bill-box-footer {
      margin-top: 44rpx;
      padding: 0 24rpx 32rpx;
    }
  }

  .bottom-submits {
    display: flex;
    padding: 16rpx $padlr_normal calc(16rpx + var(--safe-bottom));
    background: $block-bg-white;
    .content {
      flex-wrap: wrap;
      align-self: center;
      margin-left: auto;
      .label {
        font-size: $h5-font-size;
        color: $gray-300;
      }
      .bill-amount {
        min-width: 0;
        margin-right: 19rpx;
        color: $theme-color;
      }
    }
    .btn {
      width: 224rpx;
      line-height: 80rpx;
      text-align: center;
      border-radius: 88rpx;
      font-weight: bold;
      font-size: 32rpx;
      color: #fff;
      background: $btn-bg;
      &.btn-disabled {
        background: linear-gradient(0, $gray-100 0%, $gray-100 100%);
        color: #fff;
      }
    }
  }

  .jd-bt-link {
    display: flex;
    align-items: center;
    padding: 26rpx 16rpx;
    border-radius: 16rpx;
    background: #fff6f0;
    margin: 0 24rpx 23rpx;
    .icon-img {
      width: 88rpx;
      height: auto;
      margin-right: 12rpx;
    }
    .inner-con {
      flex: 1;
      min-width: 0;
      .title {
        font-size: 28rpx;
        color: #ffa46f;
      }
      .desc {
        font-size: 20rpx;
        color: #909399;
        margin-top: 7rpx;
      }
    }
    .bt-link-btn {
      min-width: 144rpx;
      padding: 9rpx 14rpx;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 20rpx;
      color: #ffa46f;
      border: 1rpx solid #ffa662;
      border-radius: 48rpx;
    }
  }

  .desc-link {
    margin-right: 10rpx;
    font-size: 24rpx;
    color: #40abff;
    align-self: center;
    white-space: nowrap;
  }
</style>

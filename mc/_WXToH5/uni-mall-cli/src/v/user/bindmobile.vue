<template>
  <view>
    <mc-head title="绑定手机号"></mc-head>
    <view :style="wrapStyle"> </view>
    <!--授权/获取手机号-->
    <mcGetmobile
      style="height: 100%"
      ref="mc_getMobile_component"
      gmTitle="绑定手机号"
      gmLogo="https://i1.mallcoo.cn/sp_mall/74u9rc64-3198-41d5-bdae-2b582fa12d29.png"
      @mc_gm_submit="checkForm"
      @mc_gm_getPhoneNumber="getPhoneNumber"
      gmSMSType="5"
      :gmIsBindMobile="gmIsBindMobile"
      :gmIsHidden="gmishidden"
      :gmIsShow="isShowGetMobile"
    ></mcGetmobile>
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>
<script>
  import mcGetmobile from './components/mc-getmobile/mc-getmobile'
  export default {
    data() {
      return {
        mobile: null,
        graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
        verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
        finishVeriyGraphicVCode: false, // 是否完成校验
        isGraphicVcode: false, // 是否开启图形验证码
        graphicVcode: '', // 图形验证码输入值
        graphicVcodeKeyword: '', // 图形验证码原始值
        mobileVcode: '',
        redirectUrl: '',
        disabled: false,
        isShowGetMobile: false,
        //授权/获取手机号
        gmishidden: false,
        isCouponBindMobile: false,
        type: '',
        disabledLogin1: false,
        gmIsBindMobile: true,
      }
    },
    components: {
      mcGetmobile,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.type = this.options?._type || ''
      this.redirectUrl = this.options?.redirectUrl || this.$store.getters.homePageUrl
      if (this.$common.isNullOrEmpty(this.options?.gmishidden)) {
        // #ifdef H5
        this.gmishidden = true
        //  #endif
        // #ifndef H5
        this.gmishidden = false
        //  #endif
      } else {
        this.gmishidden = this.options?.gmishidden
      }
      this.isCouponBindMobile = this.options?.isCouponBindMobile
    },
    methods: {
      /**
       * 小程序自动获取手机号
       */
      getPhoneNumber: function () {
        this.disabled = 'disabled'
        const paramD = this.$refs.mc_getMobile_component.getPhoneNumberParamD
        if (paramD) {
          if (JSON.stringify(paramD).length > 2) {
            this.bindMobile(paramD)
          } else {
            this.disabled = false
          }
        }
      },
      checkForm: function () {
        const { selAreaCode, mobile, graphicVcode, mobileVcode, graphicVCodeType, graphicVcodeKeyword, verifySlideTokenCRequest, isGraphicVcode } = this.$refs.mc_getMobile_component
        const internationalMobile = this.$common.getInternationalMobile(selAreaCode, mobile)

        this.internationalMobile = internationalMobile
        this.mobile = mobile
        this.graphicVcode = graphicVcode
        this.mobileVcode = mobileVcode
        this.selAreaCode = selAreaCode
        this.graphicVCodeType = graphicVCodeType
        this.graphicVcodeKeyword = graphicVcodeKeyword
        this.verifySlideTokenCRequest = verifySlideTokenCRequest
        this.isGraphicVcode = isGraphicVcode

        this.bindMobile()
      },

      getVerifyGraphicParams: function () {
        // 如果开启了图形验证码
        let extraParams = {}
        if (this.isGraphicVcode) {
          if (this.graphicVCodeType === 1) {
            // 自研
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              GraphicType: 2,
              Keyword: this.graphicVcodeKeyword,
              GraphicVCode: this.graphicVcode,
            }
          } else if (this.graphicVCodeType === 2) {
            // 京东
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              VerifySlideTokenCRequest: this.verifySlideTokenCRequest,
            }
          }
        }
        return extraParams
      },

      async bindMobile(param = {}) {
        // #ifdef MP-WEIXIN
        wx.login({
          success: async (data) => {
            this.releaBindMobile({ ...param, authCode: data.code })
          },
          fail: (err) => {
            this.$common.showToast('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
          },
        })
        // #endif
        // #ifndef MP-WEIXIN
        this.releaBindMobile(param)
        // #endif
      },
      async releaBindMobile(param) {
        var url = ''
        let postData = {}
        if (param.type === 'auth') {
          url = `api/user/user/BindMobileV2`
          postData = {
            AuthCode: param.authCode,
            SNSType: this.$store.state.base.snsType, //平台类型
            MallID: getApp().globalData.mallId,
            MiniAppID: param.AppID || '',
            Code: param.Code,
            EncryptedData: param.EncryptedData || '',
            Iv: param.Iv || '',
          }
        } else {
          url = `api/user/user/CheckAndBindMobileV2`
          const extraParams = this.getVerifyGraphicParams()
          postData = {
            Mobile: this.internationalMobile,
            MallID: this.$store.getters.mid,
            SNSType: this.$store.state.base.snsType, //平台类型
            SMSType: 5, //短信验证码类型
            VCode: this.mobileVcode,
            Keyword: this.graphicVcodeKeyword,
            Scene: 1,
            GraphicType: 2,
            GraphicVCode: this.graphicVcode,
            AuthCode: param?.authCode,
            InternationalMobileCode: this.new_InternationalMobileCode,
            ...extraParams,
          }
        }
        const res = await this.$axios({ url, data: postData })
        if (res.m === 1) {
          if (res.d.IsBindSucess) {
            this.disabled = false
            if (!this.mobile) {
              this.mobile = res.d.Mobile
            }
            this.$store.commit('user/setMobile', res.d.Mobile || this.internationalMobile || '')
            if (this.isCouponBindMobile) {
              //券绑定手机号成功后刷新券页面
              if (getCurrentPages().length > 1) {
                const pages = getCurrentPages()[getCurrentPages().length - 2]
                if (pages.closeBindMobile) {
                  pages.closeBindMobile()
                } else {
                  /**
                   *  两种方式一种单独弹出券码 toast 时候mcquanToast
                   *  第二种券点击后弹出券码mcquan
                   * */
                  const BindComponents = pages.$refs?.mcquan?.length ? pages.$refs?.mcquan[0]?.$refs?.mcQuanCodeToast : null
                  const BindComponents1 = pages.$refs?.mcquanToast?.$refs?.mcQuanCodeToast

                  if (BindComponents && BindComponents?.closeBindMobile) {
                    BindComponents.closeBindMobile()
                  }
                  if (BindComponents1 && BindComponents1?.closeBindMobile) {
                    BindComponents1.closeBindMobile()
                  }
                }
                uni.showModal({
                  title: '提示',
                  content: '手机号绑定成功,重新点击查看券码',
                  confirmText: '知道了',
                  showCancel: false,
                  success: (res) => {
                    uni.navigateBack({
                      delta: 1,
                    })
                  },
                })
              }
              return false
            } else {
              if (this.type == 'obc') {
                setTimeout(() => {
                  this.$common.goRoutePage({ url: `v/user/obc/index?redirectUrl=${encodeURIComponent(this.redirectUrl)}`, routeType: 'replace' })
                  return false
                }, 500)
              }
              this.$common.goRoutePage({ url: decodeURIComponent(this.redirectUrl), routeType: 'replace' })
              return false
            }
          }
        } else {
          this.getPhoneCode()
          this.disabled = false
          if (!this.mobile) {
            this.mobile = res.d.Mobile
          }
          this.$store.commit('user/setMobile', res.d.Mobile || this.internationalMobile || '')
          if (res.d.IsBindSucess) {
            this.$store.commit('user/setMobile', res.d.Mobile || this.internationalMobile || '')
            if (this.isCouponBindMobile) {
              if (getCurrentPages().length > 1) {
                const pages = getCurrentPages()[getCurrentPages().length - 2]
                pages.closeBindMobile()
                uni.navigateBack({
                  delta: 1,
                })
              }
            } else {
              if (this.type == 'obc') {
                setTimeout(() => {
                  this.$common.goRoutePage({ url: `v/user/obc/index?redirectUrl=${encodeURIComponent(this.redirectUrl)}`, routeType: 'replace' })
                  return false
                }, 500)
              }
              this.$common.goRoutePage({ url: decodeURIComponent(this.redirectUrl), routeType: 'replace' })
            }
            return false
          }
          this.$common.showToast(res.e) //ui_ctrl.showTip(res.e)
        }
      },
      getPhoneCode: function () {
        // #ifdef MP-WEIXIN
        wx.login({
          success: (data) => {
            this.code = data.code
          },
          fail: (err) => {
            this.$common.showToast('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
          },
        })
        // #endif
      },
      //更换手机号
      mcChangeMobile: function () {},
      //暂不绑定
      cancelBind: function () {
        uni.navigateBack({
          delta: 1,
        })
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: $page-bg;
    min-height: 100vh;
  }
</style>

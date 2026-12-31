<template>
  <view>
    <mc-head title="绑定手机号"></mc-head>
    <view :style="wrapStyle"> </view>
    <!--授权/获取手机号-->
    <mcGetmobile
      style="height: 100%"
      ref="mc_getMobile_component"
      gmTitle="绑定手机号"
      gmLogo="logophone1.png"
      @_mc_gm_submit="checkForm"
      @_mc_gm_getPhoneNumber="getPhoneNumber"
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
        isGraphicVcode: false,
        mobile: null,
        graphicVcode: null,
        mobileVcode: null,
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

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getAgreement()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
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
      async getAgreement() {
        const res = await this.$axios({
          url: `api/user/MallCardSetting/GetForOpenCard`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1) {
          this.isGraphicVcode = res.d.IsRegVerifiCode
          // if (!!this.isGraphicVcode) {
          //   this.getGraphicVcode()
          // }
        }
      },
      checkForm: function () {
        const internationalMobileCode = this.$refs.mc_getMobile_component.selAreaCode
        const mobile = this.$refs.mc_getMobile_component.mobile
        const int_mobile = this.$common.getInternationalMobile(internationalMobileCode, mobile)
        if (!int_mobile || !this.$common.isMobile(int_mobile)) {
          this.disabledLogin1 = false
          this.$common.showToast('请输入正确的手机号')
          return false
        }
        const graphicVcode = this.$refs.mc_getMobile_component.graphicVcode
        if (this.isGraphicVcode) {
          if (!graphicVcode) {
            this.disabled = false
            this.$common.showToast('请输入正确的图形验证码')
            return false
          }
        }
        const mobileCode = this.$refs.mc_getMobile_component.mobileVcode
        if (!mobileCode) {
          this.disabled = false
          this.$common.showToast('请输入正确的短信验证码')
          return false
        }
        this.internationalMobile = int_mobile
        this.mobile = mobile
        this.graphicVcode = graphicVcode
        this.mobileVcode = mobileCode
        this.bindMobile()
      },
      async bindMobile(param = {}) {
        const postData = {
          Mobile: this.internationalMobile,
          MallID: this.$store.getters.mid,
          SNSType: this.$store.state.base.snsType,
          //平台类型
          SMSType: 5,
          //短信验证码类型
          VCode: this.mobileVcode,
          OauthID: this.$store.getters.miniOpenId,
          Keyword: this.$refs.mc_getMobile_component.graphicVcodeKeyword,
          Scene: 1,
          GraphicType: 2,
          GraphicVCode: this.graphicVcode,
          AppID: param.AppID || '',
          Code: this.code || param.Code,
          InternationalMobileCode: this.new_InternationalMobileCode,
          EncryptedData: param.EncryptedData || '',
          Iv: param.Iv || '',
        }
        const res = await this.$axios({ url: `a/liteapp/api/identitys/CheckAndBindMobile`, data: postData })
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
                  const BindComponents = pages.$refs.bindmoblie.length > 0 ? pages.$refs.bindmoblie[0] : null
                  if (BindComponents && BindComponents.closeBindMobile) {
                    BindComponents.closeBindMobile()
                  }
                }
                uni.navigateBack({
                  delta: 1,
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
          if (res.m == 326) {
            //手机号已绑定用户，合并积分
            if (this.isCouponBindMobile) {
              if (getCurrentPages().length > 1) {
                const pages = getCurrentPages()[getCurrentPages().length - 2]
                const couponBindMobileShowDataContent = {
                  status: true,
                  showData: {
                    showType: 2,
                    nickName: res.d.NickName,
                    mobile: this.mobile,
                  },
                }
                pages.couponBindMobileShowDataContent = couponBindMobileShowDataContent
                pages.showDataBindMobile()
                uni.navigateBack({
                  delta: 1,
                })
              }
            } else {
              this.$showModal({
                title: '提示',
                content: `该手机号已被(${res.d.NickName})使用,合并现有积分到该卡？`,
                cancelText: '合并', // 取消按钮文案
                confirmText: '更换其他手机号', // 确定按钮文案
                success: (res) => {
                  // 如果不需回调函数可删除
                  if (res.confirm) {
                    this.mcChangeMobile()
                    // 点击确定
                  } else if (res.cancel) {
                    this.mcCancelChangeMobile()
                    // 点击取消
                  }
                },
              })
            }

            return
          } else if (res.m == 322) {
            //手机号已绑定微信，更换手机号
            if (this.isCouponBindMobile) {
              if (getCurrentPages().length > 1) {
                const pages = getCurrentPages()[getCurrentPages().length - 2]
                const couponBindMobileShowDataContent = {
                  status: true,
                  showData: {
                    showType: 1,
                    nickName: res.d.NickName,
                    mobile: this.mobile,
                  },
                }
                pages.couponBindMobileShowDataContent = couponBindMobileShowDataContent
                pages.showDataBindMobile()
                uni.navigateBack({
                  delta: 1,
                })
              }
            } else {
              this.$showModal({
                title: '提示',
                content: `该手机号已被(${res.d.NickName})使用`,
                cancelText: '取消', // 取消按钮文案
                confirmText: '更换其他手机号', // 确定按钮文案
                success: (res) => {
                  // 如果不需回调函数可删除
                  if (res.confirm) {
                    this.mcChangeMobile()
                    // 点击确定
                  } else if (res.cancel) {
                    this.mcChangeMobile()
                    // 点击取消
                  }
                },
              })
            }
            return false
          }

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
      //合并积分
      async merge() {
        var postData = {
          UserID: this.$store.getters.uid,
          Mobile: this.internationalMobile,
          MallID: this.$store.getters.mid,
          WeChatOpenID: this.$store.getters.wxOpenId,
          WeChatMiniProgramOpenID: this.$store.getters.miniOpenId,
          SNSType: this.$store.state.base.snsType,
        }
        const res = await this.$axios({ url: `a/liteapp/api/identitys/MergeWX`, data: postData })
        if (res.m === 1) {
          this.$store.commit('user/setMobile', res.d.Mobile || '')
          this.$store.commit('user/setToken', `${res.d.Token},${res.d.ProjectType}`)
          this.$store.commit('user/setUid', res.d.UID)
          this.$common.showToast('合并成功')
          setTimeout(() => {
            if (this.type === 'obc') {
              this.$common.goRoutePage({ url: `v/user/obc/index?redirectUrl=${encodeURIComponent(this.redirectUrl)}`, routeType: 'replace' })
              return false
            } else {
              this.$common.goRoutePage({ url: decodeURIComponent(this.redirectUrl), routeType: 'replace' })
            }
          }, 500)
        } else {
          this.$common.showToast('合并失败，请重试')
        }
      },
      //不更换手机号
      mcCancelChangeMobile: function () {
        this.merge()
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
<style></style>

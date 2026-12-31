import wx_login from './wx_login'
import h5_login from './h5_login'
import union_login from './union_login'
import ali_cardflow from './ali_cardflow'
import ali_login from './ali_login'
import { mapState, mapGetters } from 'vuex'
import ucommon from './ucommon'
import store from '@/store/index'
import appNative from '@/libs/utils/util/appNative'

// #ifdef H5
import Vue from 'vue'
import vueCupUi from '@/static/js/unionpay/vue-cup-ui.common.js'
import '@/static/css/unionpay/vue-cup-ui.css'
if (window.isInsideWallet) {
  Vue.use(vueCupUi)
}
// #endif

export default {
  data() {
    return {
      loginType: 1, // 1快捷、2短信
      animatezoom: true,
      mallName: '商场名称',
      logodata: { width: 168, height: 168 },
      logodata_old: { width: 168, height: 168 },
      mallLogo: '',
      opts: {},
      redirectUrl: '',
      aliCardstate: 0, //0不弹 1开卡中 2成功 3失败
      waitTimeLoading: 5,
      waitTimeSuccess: 3,
      // 防止点击与倒计时回调同时生效
      aliDisableAuto: false,
      viewHidden: true,
      hidden: true,
      animateslide: true,
      isGraphicVcode: false,
      graphicVcodeImg: null,
      mobileV: null,
      graphicVcode: null,
      mobileVcode: null,
      disabledLoginBtn: 'disabled',
      disabled: false,
      disabledLogin: false,
      currentID: '37',
      areaCode: [],
      selAreaCode: '86',
      internationalMobile: null,
      btnVcodeText: '获取验证码',
      btnVcodeDisabled: false,
      t_countdown: null,
      showadvice: true, //显示广告位
      imgheight: '200',
      imgUrl: '',
      defaultProps: { label: 'name', value: 'ID' },
      isShowPicker: false,
      // 卡配置
      mallCardSetting: {
        openCardList: [],
        hasPwd: false,
        isRegisterOpenCard: true,
        IsBindCard: false,
      },
      // 云mall卡
      isAliMall: false,
      isAliCardOpend: false,
      skipSuccessPage: false,
      // 页面onshow执行后,再只需支付宝领卡回调
      isAliShowAct: false,
      isAliCallbackRes: {},
      timesInterval: null,
      // 云闪付
      unionpay: { IsSelected: false },
      // 用户协议
      agreement: {
        ID: '',
        IsEnable: false,
        TipsCopywritingPrefix: '',
        IsOpenUserAgreement: false,
        IsAgreementContent: false,
        AgreementName: '',
        AgreementShowType: 0,
        AgreementVersionName: '',
        PrivacyAgreementName: '',
        IsForcedConfirmation: true,
        IsDefultChecked: false,
      },
      isConfirmAgreement: false,
      agreementData: {
        userAgreementList: [],
        isShow: false,
      },
      acceptAgreementData: {},
      useUserAuthorize: true,
      password: '', //h5账号密码登录时候需要
      passwordLog: {
        isSupport: false, // 是否支持密码入口
        isAccountLog: false,
        passwordInvisible: false, //密码是否显示
      },
      aliBtnClass: '',
    }
  },
  computed: {
    ...mapState({
      isOpenXunLianCard: (state) => state['c-userCard'].isOpenXunLianCard,
      outStringConfig: (state) => state['c-userCard'].outStringConfig,
    }),
    ...mapGetters(['platform', 'mid', 'isInsideWallet']),
    loginName() {
      return this.platform === 'mp-weixin' ? '微信快捷登录' : '支付宝快捷登录'
    },
    alipayBtnClass() {
      return this.platform === 'mp-alipay' ? 'highbtn--alipay ' : ''
    },
    isShowNormalBtn() {
      return (this.agreement.IsOpenUserAgreement && !this.agreement.IsDefultChecked) || (this.agreementData.userAgreementList.length && !this.isConfirmAgreement)
    },
  },
  async onLoad(opts = {}) {
    uni.showLoading({
      title: '加载中',
    })
    const $c = this.$common
    // 兼容h5环境下options中参数被深度解码问题
    // #ifdef H5
    Object.keys(opts).forEach((key) => {
      opts[key] = this.$common.getQueryString(this.$Route.fullPath, key)
    })
    // #endif
    opts.redirectUrl = $c.deepDecodeURIComponent(opts.redirectUrl)
    this.opts = opts
    // 重定向url优先级,参数/上一页/为空时去首页
    const $route = getCurrentPages()[getCurrentPages().length - 2]
    this.redirectUrl = opts.redirectUrl || $route?.$page?.fullPath || this.$store.getters.homePageUrl
    this.skipSuccessPage = opts.skipSuccessPage === '1'
    this.$store.commit('base/setRegBussinessSrc', this.handleUrl(this.redirectUrl))
    // #ifdef H5
    uni.hideLoading()
    if (this.isInsideWallet) {
      union_login.initLoad.call(this, opts)
    } else {
      h5_login.initLoad.call(this, opts)
    }
    // #endif

    // #ifdef MP-WEIXIN
    uni.hideLoading()
    wx_login.initLoad.call(this, opts)
    // #endif

    // #ifdef MP-ALIPAY
    const { IsSelected } = await this.$store.dispatch('user/getAliConfig')
    if (IsSelected) {
      this.isAliMall = true
      // 支付宝开卡
      ali_cardflow.initLoad.call(this, opts)
    } else {
      // 经典用户流程
      ali_login.initLoad.call(this, opts)
    }
    // #endif

    // 获取协议
    this.getAgreement()
  },
  async onShow() {
    if (this.isAliMall) {
      ali_cardflow.initShow.call(this)
    }
    if (this.isInsideWallet) {
      union_login.initShow.call(this)
    }
  },
  methods: {
    async getAgreement() {
      const res = await this.$axios({
        url: `api/user/Agreement/GetNewUserAgreementConfig`,
        data: {
          MallID: this.mid,
        },
      })
      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        if (!res.d.IsOpenUserAgreement) return
        let agreement = {}
        if (res.d.UserAgreement) {
          const Type = res.d.Type
          const { AgreementShowType } = res.d.UserAgreement
          if (AgreementShowType === 0 || AgreementShowType === 1) {
            const { ID, AgreementDiyContent, AgreementName, PrivacyAgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.UserAgreement
            agreement = {
              ID,
              IsEnable: true,
              TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
              IsOpenUserAgreement: true,
              IsAgreementContent: true,
              AgreementShowType,
              AgreementDiyContent,
              AgreementName,
              PrivacyAgreementName,
              IsForcedConfirmation,
              IsDefultChecked,
              Type,
              UserAgreementID: ID,
              Config: {
                Title: AgreementName,
                ID,
                Type,
                AgreementShowType,
              },
              Config1: {
                Title: PrivacyAgreementName,
                ID,
                Type,
                AgreementShowType,
              },
            }
          } else if (AgreementShowType === 2) {
            if (res.d.CustomUserAgreementList?.length) {
              if (res.d.CustomUserAgreementList.length === 1) {
                const { ID, TipsCopywritingPrefix, IsAgreementContent, AgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.CustomUserAgreementList[0]
                agreement = {
                  ID,
                  IsEnable: true,
                  TipsCopywritingPrefix: TipsCopywritingPrefix || '我已阅读并同意',
                  IsOpenUserAgreement: true,
                  IsAgreementContent,
                  AgreementShowType,
                  AgreementDiyContent: '',
                  AgreementName,
                  PrivacyAgreementName: '',
                  IsForcedConfirmation,
                  IsDefultChecked,
                  Type,
                  UserAgreementID: res.d.UserAgreement.ID,
                  Config: {
                    Title: AgreementName,
                    ID,
                    Type,
                    AgreementShowType,
                  },
                }
              } else {
                res.d.CustomUserAgreementList.forEach(function (item) {
                  item.AgreementShowType = AgreementShowType
                  item.Type = Type
                  item.UserAgreementID = res.d.UserAgreement.ID
                  item.Config = {
                    Title: item.AgreementName,
                    ID: item.ID,
                    Type,
                    AgreementShowType,
                  }
                })
                this.agreementData.userAgreementList = res.d.CustomUserAgreementList
              }
            }
          }
          if (Object.keys(agreement).length) {
            this.agreement = agreement
            this.setSigleAgreementData()
          }
        }
      }
    },
    checkIsConfirmAgreement() {
      if (this.agreement.IsOpenUserAgreement && !this.agreement.IsDefultChecked) {
        this.$common.showToast('请勾选用户协议')
        return false
      }
      if (this.agreementData.userAgreementList.length && !this.isConfirmAgreement) {
        this.agreementData.isShow = true
        return false
      }
      return true
    },
    handleConfirmAgreement(e) {
      this.acceptAgreementData = e.detail
      this.isConfirmAgreement = true
      this.agreementData.isShow = false

      // 如果是手机号登录，点击授权后直接发起登录
      if (!this.useUserAuthorize) {
        this.handleLogin()
      }
    },
    handleCancelAgreement() {
      this.isConfirmAgreement = false
      this.agreementData.isShow = false
    },
    async acceptCurrentAgreement(e) {
      const { type, userAgreementID, agreementShowType, agreementIDList } = e.detail

      let obj = {
        Type: type,
        UserAgreementID: userAgreementID,
      }

      // 标准版和自定义 (不管登录接口是否已授权过，只要是登录都手动授权一次)
      if (agreementShowType === 0 || agreementShowType === 1) {
        await this.$axios({
          url: 'api/user/Agreement/NewUserAgreementConfirm',
          data: {
            MallID: this.mid,
            UserID: this.uid,
            ...obj,
          },
        })
      }

      // 自定义2.0
      if (agreementShowType === 2 && agreementIDList?.length) {
        obj = {
          ...obj,
          CustomAgreementIDList: agreementIDList,
          IsConfirmationCustomAgreement: true,
        }
        await this.$axios({
          url: 'api/user/Agreement/NewUserAgreementConfirm',
          data: {
            MallID: this.mid,
            UserID: this.uid,
            ...obj,
          },
        })
      }
    },
    handleUrl(url) {
      if (!this.$Route.query || url.indexOf('?') > -1) return url
      const queryObj = this.$Route.query
      url += '?'
      Object.keys(queryObj).forEach((item) => {
        url += `${item}=${queryObj[item]}&`
      })
      this.redirectUrl = url
      return url
    },
    aliOnComplated() {
      ali_cardflow.aliOnComplated.call(this)
    },
    gotoUser() {
      ali_cardflow.gotoUser.call(this)
    },
    //跳转至用户注册协议页
    showAgreement(e) {
      const { type, config } = e.currentTarget.dataset
      this.$common.goRoutePage({
        url: '/v/general/customeagreement',
        query: {
          agreementType: type,
          config: encodeURIComponent(encodeURIComponent(JSON.stringify(config))), // 编两次码，解决goPage跳转问题，后续处理了此处只需编一次码
        },
      })
    },
    //微信快捷登录
    loginTap(e) {
      if (!this.checkIsConfirmAgreement()) {
        this.disabled = false
        return
      }
    },
    decryptPhoneNumber(e) {
      // #ifdef MP-ALIPAY
      ali_login.getAliPhoneNumber.call(this, e)
      // #endif

      // #ifdef MP-WEIXIN
      wx_login.getPhoneNumberWx.call(this, e)
      // #endif
    },
    //获取后台配置logo大小
    getlogoScale(e) {
      const { width, height } = e.detail
      if (width / height > 1) {
        //图片横向，则以高度为168rpx，宽度自适应
        this.logodata_old.width = 168 * (width / height)
        this.logodata_old.height = 168
      } else {
        //图片纵向，则以宽度为168rpx，高度自适应
        this.logodata_old.width = 168
        this.logodata_old.height = 168 / (width / height)
      }
      this.logodata = this.logodata_old
    },
    //切换至手机号登录
    showloginpg() {
      return new Promise(async (resolve) => {
        this.hidden = false
        this.animatezoom = false
        this.animateslide = false
        this.disabledLoginBtn = 'disabled'
        this.useUserAuthorize = false

        const logodata_old = this.logodata_old
        const logodata_new = {}
        //重新处理logo图片宽高
        if (logodata_old.width / logodata_old.height > 1) {
          //图片横向
          logodata_new.width = 150
          logodata_new.height = 150 / (logodata_old.width / logodata_old.height)
        } else {
          //图片纵向
          logodata_new.width = 150 * (logodata_old.width / logodata_old.height)
          logodata_new.height = 150
        }
        this.logodata = logodata_new
        if (this.isGraphicVcode) {
          await this.getGraphicVcode()
        }
        resolve()
      })
    },

    //返回快捷登录页
    backlog() {
      const logodata_old = this.logodata_old

      this.hidden = true
      this.animatezoom = true
      this.animateslide = true
      this.graphicVcodeKeyword = ''
      this.graphicVcode = ''
      this.mobileVcode = ''
      this.useUserAuthorize = true

      this.logodata = logodata_old
    },
    //忘记密码登陆
    gotopasswordreset() {
      this.$common.goRoutePage({ url: `v/user/passwordrest/index?ispasswordreset=true&mobile=${this.$common.getInternationalMobile(this.selAreaCode, this.mobileV)}&redirectUrl=${encodeURIComponent(this.redirectUrl)}` })
    },
    //使用账号登录
    accountChange() {
      this.passwordLog.isAccountLog = !this.passwordLog.isAccountLog
      this.$forceUpdate()
    },
    //校验登录信息
    async checkForm() {
      if (this.disabledLoginBtn) {
        return false
      }
      const mobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobileV)
      if (!mobile || !this.$common.isMobile(mobile)) {
        this.$common.showToast('请输入正确的手机号')
        return false
      }
      this.internationalMobile = mobile
      if (this.passwordLog.isAccountLog) {
        if (this.$common.isNullOrEmpty(this.password)) {
          this.$common.showToast('请输入登录密码')
          return false
        }
      } else {
        if (this.isGraphicVcode) {
          if (!this.graphicVcode) {
            this.$common.showToast('请输入正确的图形验证码')
            return false
          }
        }
        if (!this.mobileVcode) {
          this.$common.showToast('请输入正确的短信验证码')
          return false
        }
      }
      if (!this.checkIsConfirmAgreement()) {
        return
      }

      this.handleLogin()
    },
    // handleLogin
    async handleLogin() {
      this.disabled = false
      let postdata = {
        loginType: 2,
        keyword: this.graphicVcodeKeyword,
        mobile: this.internationalMobile,
        vcode: this.mobileVcode,
        graphicvcode: this.graphicVcode,
      }
      if (this.passwordLog.isAccountLog) {
        postdata = {
          isAccountLog: this.passwordLog.isAccountLog,
          GraphicType: 2,
          GraphicVCode: this.graphicVcode,
          Keyword: this.graphicVcodeKeyword,
          LoginType: 1,
          Mobile: this.internationalMobile,
          OauthID: null,
          Pwd: this.password,
          SNSType: this.$store.state.base.snsType,
          Scene: 4,
          VCode: '',
        }
      }
      const { m, e } = await this.$store.dispatch('user/classicsReg', postdata)
      this.loginCb({ m, e })
    },
    // loginCb
    async loginCb({ m, e }) {
      if (m === 1) {
        // 先判断是否开过讯联卡
        if (!this.isOpenXunLianCard) {
          const that = this
          // 从store里匹配当前商场配置
          let currMallConfig = this.outStringConfig.find((item) => {
            return parseInt(item.mid) === that.mid
          })
          // 匹配不到再请求接口
          if (!currMallConfig) {
            const outStringConfig = await this.$store.dispatch('c-userCard/setOutStringConfig')
            currMallConfig = outStringConfig.find((item) => {
              return parseInt(item.mid) === that.mid
            })
          }
          const out_string = currMallConfig?.out_string
          my.addCardAuth({
            url: `https://memberprod.alipay.com/account/openform/activecard.htm?app_id=2015121600989527&template_id=20190730000000001774605000300925&__webview_options__=canPullDown%3dNO%26transparentTitle%3dauto&out_string=${out_string}&isv_app_id=2017041906824519&callback=https%3A%2F%2Fcard.ipay.so%2Falipay%2Fauth`,
            success: (res) => {
              my.request({
                url: res.callbackUrl,
                data: {},
                timeout: 0,
                dataType: '',
                success: (result) => {
                  // 无效
                },
                fail: (e) => {},
                complete: async (e) => {
                  that.$store.dispatch('c-userCard/setIsOpenXunLianCard', true)
                  // 接着再走猫酷开卡流程
                  that.openCardProcess()
                },
              })
            },
            fail: (res) => {},
          })
        } else {
          // 直接走猫酷开卡流程
          this.openCardProcess()
        }
      } else {
        let errtips = e
        if (this.passwordLog.isAccountLog) {
          switch (m) {
            case 329: //手机号不存在
              errtips = '手机号不存在'
              break
            case 312:
            case 328:
              errtips = '用户名或密码错误，请重试。如果连续输错五次，系统将暂时冻结您密码登录功能。'
              break
            case 330:
              errtips = '您的账号已冻结'
              break
            case 331:
              errtips = '您的账号已删除'
              break
            case 332: //短信验证码错误
            case 1801:
            case 2203:
              //图形验证码、短信验证码 输入超过5次后，清空图形验证码、短信验证码的输入框
              break
          }
        }
        this.$common.showToast(errtips)
      }
    },

    // 猫酷开卡流程
    async openCardProcess() {
      this.submitAgreementData()
      if (!this.passwordLog.isAccountLog) {
        const res = await ucommon.getMallCardConf.call(this)
        if (res.d.SyncState === 0 || res.d.SyncState === 3) {
          if (this.mallCardSetting.isRegisterOpenCard) {
            this.goRoutePage({ url: '/v/user/obc/index', routeType: 'replace', query: { redirectUrl: encodeURIComponent(this.redirectUrl), skipSuccessPage: this.skipSuccessPage } })
            return false
          }
        } else if (this.$store.getters.isInsideWallet && this.unionpay.IsSelected) {
          // 激活云闪付卡
          await this.$store.dispatch('user/cardActivate')
        }
      }
      if (store.getters.isInsideMcApp_Android) {
        appNative.goBackHome()
        return
      }
      this.goRoutePage({ url: this.redirectUrl, routeType: 'replaceAll' })
    },

    // 提交用户协议数据
    submitAgreementData() {
      this.acceptCurrentAgreement({
        detail: this.acceptAgreementData,
      })
    },

    //勾选用户协议
    agreementClick() {
      this.agreement.IsDefultChecked = !this.agreement.IsDefultChecked
      this.setSigleAgreementData()
    },

    //自定义2.0单选
    setSigleAgreementData() {
      if (this.agreement.AgreementShowType === 2) {
        if (this.agreement.IsDefultChecked) {
          this.acceptAgreementData = {
            type: this.agreement.Type,
            userAgreementID: this.agreement.UserAgreementID,
            agreementShowType: this.agreement.AgreementShowType,
            agreementIDList: [this.agreement.ID],
          }
        } else {
          this.acceptAgreementData = {}
        }
      } else {
        if (this.agreement.IsDefultChecked) {
          this.acceptAgreementData = {
            type: this.agreement.Type,
            userAgreementID: this.agreement.UserAgreementID,
            agreementShowType: this.agreement.AgreementShowType,
          }
        } else {
          this.acceptAgreementData = {}
        }
      }
    },

    getUserAuthorize(e) {
      if (e.type === 'mobile') {
        // #ifdef MP-ALIPAY || MP-WEIXIN
        this.decryptPhoneNumber(e.result)
        // #endif

        // #ifdef H5
        if (this.isInsideWallet) {
          this.unionMobileCode(e.result)
        }
        // #endif
      }
    },
    inputName(name, e) {
      this[name] = e.detail.value
      this.getdisabledLogin()
    },
    //获取填写的手机号码
    getMobile: function (e) {
      this.mobileV = e.detail.value
      this.getdisabledLogin()
    },

    //获取填写的图形验证码
    getGraphicVCode: function (e) {
      this.graphicVcode = e.detail.value
      this.getdisabledLogin()
    },

    //获取填写的手机短信验证码
    getMobileVCode(e) {
      this.mobileVcode = e.detail.value
      this.getdisabledLogin()
    },

    getdisabledLogin() {
      let disabledLoginBtn = 'disabled'
      if (!!this.mobileV && !!this.mobileVcode) {
        if (this.isGraphicVcode && !!this.graphicVcode) {
          disabledLoginBtn = ''
        } else if (!this.isGraphicVcode && !this.graphicVcode) {
          disabledLoginBtn = ''
        }
      }
      if (this.passwordLog.isAccountLog && !this.$common.isNullOrEmpty(this.mobileV) && !this.$common.isNullOrEmpty(this.password)) {
        disabledLoginBtn = ''
      }
      this.disabledLoginBtn = disabledLoginBtn
    },

    //获取图形验证码
    getGraphicVcode() {
      return new Promise(async (resolve) => {
        const res = await this.$axios({
          url: 'api/user/GraphicVcode/Get',
          data: {
            MallID: this.mid,
            Scene: 1,
            Type: 2,
            Width: 60,
            Height: 30,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (this.isGraphicVcode) {
            this.graphicVcodeImg = res.d.Image || ''
            this.graphicVcodeKeyword = res.d.Keyword
          }
        }
        resolve()
      })
    },

    //发送（获取）短信验证码
    async getVcode() {
      if (this.btnVcodeDisabled) {
        return
      }
      const int_mobile = this.$common.getInternationalMobile(this.selAreaCode, this.mobileV)
      if (!int_mobile || !this.$common.isMobile(int_mobile)) {
        this.$common.showToast('请输入正确的手机号')
        return false
      }
      this.internationalMobile = int_mobile
      if (this.isGraphicVcode && !this.graphicVcode) {
        this.$common.showToast('请输入正确的图形验证码')
        return false
      }
      this.btnVcodeDisabled = 'disabled'
      const res = await this.$axios({
        url: 'api/user/User/GetCode',
        data: {
          MallID: this.mid,
          Mobile: this.internationalMobile,
          SMSType: 1,
          Scene: 1,
          GraphicType: 2,
          Keyword: this.graphicVcodeKeyword,
          GraphicVCode: this.graphicVcode,
        },
      })
      if (res?.m === 1) {
        this.countdown()
        this.$common.showToast('验证码发送成功')
      } else {
        this.$common.showToast(res?.e || '验证码发送失败')
      }
      this.btnVcodeDisabled = false
    },

    //验证码倒计时
    countdown() {
      this.btnVcodeDisabled = 'disabled'
      let n = 60
      this.t_countdown = setInterval(() => {
        if (n === 0) {
          clearInterval(this.t_countdown)
          n = 60
          this.btnVcodeText = '获取验证码'
          this.btnVcodeDisabled = false
          return false
        }
        this.btnVcodeText = n-- + '秒后重试'
      }, 1000)
    },

    /**
     * 国际手机号区号 触发按钮
     */
    showPicker() {
      if (this.areaCode.length === 0) return
      this.isShowPicker = true
    },

    /**
     * 国际手机号区号 选中
     */
    confirmCodePicker(e) {
      this.currentID = e.obj.ID
      this.Code = e.obj.Code
      this.selAreaCode = e.obj.Code
    },
    // 广告加载回调
    adImgLoad() {
      //获取广告位图片高度
      uni
        .createSelectorQuery()
        .select('#imgUrl')
        .boundingClientRect((res1) => {
          this.imgheight = res1.height
        })
        .exec()
    },
    //授权联登
    unionMobileCode(result) {
      if (result.code) {
        union_login.getUnionPhoneNumber.call(this, result.code)
      }
    },
    //密码明文
    handlepwdisvisible() {
      this.passwordLog.passwordInvisible = !this.passwordLog.passwordInvisible
    },
  },
  onUnload() {
    this.timesInterval && clearInterval(this.timesInterval)
  },
}

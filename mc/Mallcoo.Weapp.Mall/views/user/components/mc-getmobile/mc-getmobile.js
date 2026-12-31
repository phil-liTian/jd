// components/mc-getmobile/mc-getmobile.js
import common from '../../../../utils/common.js'
import api from '../../../../utils/config/api.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    gmIsHidden: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this.setData({
          _isHidden: newVal,
        })
      },
    },
    gmIsShow: {
      type: Boolean,
      value: true,
      observer: function(val) {
        this.setData({
          _isShow: val,
        })
      },
    },
    //输入的手机号
    gmMobile: {
      type: String,
      value: null,
      observer: function(newVal) {
        this.setData({
          mobile: newVal,
        })
      },
    },
    //输入的图形验证码
    gmGraphicVcode: {
      type: String,
      value: null,
      observer: function(val) {
        this.setData({
          graphicVcode: val,
        })
      },
    },
    //输入的短信验证码
    gmMobileVcode: {
      type: String,
      value: null,
      observer: function(val) {
        this.setData({
          mobileVcode: val,
        })
      },
    },
    //页面logo下展示的的title
    gmTitle: {
      type: String,
      value: null,
      observer: function(newVal) {
        this.setData({
          title: newVal,
        })
      },
    },
    gmLogo: {
      type: String,
      value: null,
      observer: function(newVal) {
        this.setData({
          logo: newVal,
        })
      },
    },
    gmSMSType: {
      type: String,
      value: '5',
      observer: function(newVal) {
        this.setData({
          smsType: parseInt(newVal),
        })
      },
    },
    gmIsBindMobile: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this.setData({
          isBindMobile: newVal,
        })
      },
    },
    gmInternationalMobile: {
      type: String,
      value: null,
      observer: function(newVal) {
        this.setData({
          internationalMobile: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: true,
    _isHidden: false,
    code: null,
    selAreaCode: '86',
    areaCode: [],
    mobile: null,
    title: null,
    logo: null,
    internationalMobile: null,
    internationalMobileCode: null,
    btnVcodeText: '获取验证码',
    mobileVcode: null,
    loadGraphicPlugin: false, // 新版图形验证码插件是否加载
    graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
    verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
    isGraphicVcode: false, // 是否开启图形验证码
    graphicVcode: '', // 图形验证码输入值
    graphicVcodeImg: '', // 图形验证码图片
    graphicVcodeKeyword: '', // 图形验证码原始值
    isOpenVerify: false, // 是否展示验证弹窗
    disabledLoginBtn: 'disabled-login',
    smsType: 5,
    isBindMobile: false,
    getPhoneNumberParamD: {},
    t_countdown: null,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 获取
     */
    getMallCardSetting: function() {
      common.invokeAPI(
        api.UserGetMallCardSetting,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            this.setData({
              isGraphicVcode: res.d.IsRegVerifiCode,
            })
          },
        }
      )
    },
    gm_getPhoneNumber: function(e) {
      var self = this
      self.setData({
        disabled: 'disabled',
      })
      common.getcode(function(code) {
        var pnEvent = e.detail
        if (pnEvent.errMsg.indexOf('ok') > 0) {
          var paramD = {
            Code: code,
            AppID: getApp().globalData.appId,
            EncryptedData: pnEvent.encryptedData,
            Iv: pnEvent.iv,
          }
          self.setData({
            getPhoneNumberParamD: paramD,
          })
        }
        self.triggerEvent('_mc_gm_getPhoneNumber')
      })
    },
    /**
     * 获取微信手机号的code
     */
    gm_getPhoneCode: function() {
      var self = this
      common.getcode(function(code) {
        self.setData({
          code: code,
        })
      })
    },
    gm_showMobile: function() {
      var self = this
      self.setData({
        _isHidden: true,
      })
    },

    /**
     * 国际手机号区号 触发按钮
     */
    gm_showPicker: function() {
      if (this.data.areaCode.length == 0) return
      this.selectComponent('#areaCodeComponent').showAreaCodePop()
    },

    /**
     * 国际手机号区号 选中
     */
    confirmCodePicker: function(e) {
      this.setData({
        currentID: e.detail.codeData.ID,
        Code: e.detail.codeData.Code,
        selAreaCode: e.detail.codeData.Code,
      })
    },

    /**
     * 获取国际手机号code
     */
    getMallConfig: function() {
      var self = this
      common.invokeAPI(
        api.HomeGetMallConfig,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res.d.IsInternationalMobileNumber) {
              self.setData({
                areaCode: res.d.InternationalMobileCodeList,
              })
            }
            console.log(self.data.areaCode)
          },
        }
      )
    },

    //获取填写的手机号码
    gm_getMobile: function(e) {
      this.setData({ mobile: e.detail.value })
      this.disabledLogin()
    },

    /**
     * 获取填写的手机短信验证码
     */
    gm_getMobileVCode: function(e) {
      this.setData({ mobileVcode: e.detail.value })
      this.disabledLogin()
    },

    // 触发验证码插件
    triggerVerifyGraphicVcode(options) {
      if (this.data.isOpenVerify) return
      this.data.isOpenVerify = true
      this.selectComponent('#mcJdCode')?.init({
        mobileScene: 1,
        versionScene: 'register',
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail, loadPlugin } = data
            if (version === 1) {
              this.setData({
                loadGraphicPlugin: loadPlugin,
                graphicVCodeType: version,
                graphicVcode: detail.graphicVcode,
                graphicVcodeKeyword: detail.graphicVcodeKeyword,
                verifySlideTokenCRequest: {},
              })
            } else if (version === 2) {
              this.setData({
                loadGraphicPlugin: loadPlugin,
                graphicVCodeType: version,
                verifySlideTokenCRequest: detail,
              })
            }
            typeof options.success === 'function' && options.success()
          } else if (type === 'fail') {
            typeof options.fail === 'function' && options.fail()
          }
          this.disabledLogin()
          this.data.isOpenVerify = false
        },
      })
    },

    getVerifyGraphicParams: function() {
      let extraParams = {}
      if (this.data.isGraphicVcode) {
        if (this.data.graphicVCodeType === 1) {
          // 自研
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            GraphicType: 2,
            Keyword: this.data.graphicVcodeKeyword,
            GraphicVCode: this.data.graphicVcode,
          }
        } else if (this.data.graphicVCodeType === 2) {
          // 京东
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            VerifySlideTokenCRequest: this.data.verifySlideTokenCRequest,
          }
        }
      }
      return extraParams
    },

    sendMessage: function() {
      // 如果开启了图形验证码
      const extraParams = this.getVerifyGraphicParams()

      const paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: this.data.internationalMobile,
        SMSType: this.data.smsType,
        Scene: 1,
        ...extraParams,
      }
      common.invokeAPI(common.formatSlideRequestUrl(`${api.ApiRootUrl_User}User/GetCode`, this.data.loadGraphicPlugin), paramD, {
        successCallback: () => {
          this.countdown()
          common.showToast('验证码发送成功')
        },
        errorCallback: res => {
          common.showToast(res.e || '验证码发送失败')
        },
      })
    },

    /**
     * 发送（获取）短信验证码
     */
    gm_getVcode: function() {
      if (this.data.btnVcodeDisabled) return
      const internationalMobile = common.getInternationalMobile(this.data.selAreaCode, this.data.mobile)
      if (!internationalMobile || !common.isMobile(internationalMobile)) {
        common.showToast('请输入正确的手机号')
        return false
      }
      this.setData({
        internationalMobile,
      })

      // 如果开启了图形验证码校验
      if (this.data.isGraphicVcode) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.sendMessage()
          },
        })
      } else {
        this.sendMessage()
      }
    },

    countdown: function() {
      var self = this
      self.setData({
        btnVcodeDisabled: 'disabled',
      })
      var n = 60
      self.data.t_countdown = setInterval(function() {
        if (n == 0) {
          clearInterval(self.data.t_countdown)
          n = 60
          self.setData({
            btnVcodeText: '获取验证码',
            btnVcodeDisabled: false,
          })
          return false
        }
        self.setData({
          btnVcodeText: n-- + '秒后重试',
        })
      }, 1000)
    },

    disabledLogin: function() {
      let disabledLoginBtn = 'disabled-login'
      if (!!this.data.mobile !== '' && !!this.data.mobileVcode) {
        if (this.data.isGraphicVcode) {
          if (
            (this.data.graphicVCodeType === 1 && !!this.data.graphicVcode) ||
            (this.data.graphicVCodeType === 2 && this.data.verifySlideTokenCRequest?.VerifyToken)
          ) {
            disabledLoginBtn = ''
          }
        } else {
          disabledLoginBtn = ''
        }
      }
      this.setData({
        disabledLoginBtn: disabledLoginBtn,
      })
    },

    /**
     * 提交
     */
    gm_submit: function() {
      if (this.data.disabledLoginBtn) {
        return false
      }
      var int_mobile = common.getInternationalMobile(this.data.selAreaCode, this.data.mobile)
      if (!int_mobile || !common.isMobile(int_mobile)) {
        common.showToast('请输入正确的手机号')
        return false
      }
      this.setData({
        internationalMobile: int_mobile,
      })
      if (!this.data.mobileVcode) {
        common.showToast('请输入正确的短信验证码')
        return false
      }
      this.triggerEvent('_mc_gm_submit')
    },
    onTap: function() {
      this.triggerEvent('customevent')
    },
    //显示
    showGetMobilePop: function() {
      this.setData({
        _isShow: true,
      })
    },
    mc_bm_bindMobile: function() {
      var gotoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(this.pageUrl)
      common.goRoutePage(gotoUrl)
      return false
    },
    /**
     * 暂不绑定
     */
    gm_cancelBind: function() {
      wx.navigateBack({
        delta: 1,
      })
    },
  },
  ready: function() {
    this.getMallCardSetting()
    this.getMallConfig()
    this.gm_getPhoneCode()
  },
})

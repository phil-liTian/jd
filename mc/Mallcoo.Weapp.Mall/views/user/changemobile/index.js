const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mobile: '',
      mobileS: '',
      isGraphicVcode: false,
      oldNoteCode: '', //短信验证码1
      newNoteCode: '', //短信验证码2
      isCountDown: false, //是否获取短信验证码
      timer: '', //定时器名字
      countNum: 60,
      disabledstep: 'disabled', //下一步
      disabledchange: 'disabled', //确认修改
      newtel: '', //新手机号
      step1: true, //进度
      callbackUrl: '',
      areaCode: [],
      selAreaCode: '86',
      internationalMobile: null,
      loadGraphicPlugin: false, // 新版图形验证码插件是否加载
      // 原手机号图形验证码
      oldGraphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
      oldVerifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
      oldGraphicVcode: '', // 图形验证码输入值（自研）
      oldGraphicVcodeKeyword: '', // 图形验证码原始值（自研）
      // 新手机号图形验证码
      newGraphicVCodeType: 1,
      newVerifySlideTokenCRequest: {},
      newGraphicVcode: '',
      newGraphicVcodeKeyword: '',
      isOpenVerify: false, // 是否展示验证弹窗
    },

    //输入新短信验证码
    bindnewNoteCode: function(e) {
      var msg = e.detail.value
      let disabledchange = this.data.disabledchange
      disabledchange = msg ? '' : 'disabled'
      this.setData({
        newNoteCode: msg,
        disabledchange: disabledchange,
      })
    },
    //输入新手机号
    bindnewtel: function(e) {
      var msg = e.detail.value
      this.setData({
        newtel: msg,
      })
    },
    //清除内容
    clearnewtel: function() {
      this.setData({
        newtel: '',
      })
    },
    //获取输入的图形验证码内容
    bindoldNoteCode: function(e) {
      var msg = e.detail.value
      let disabledstep = this.data.disabledstep
      disabledstep = msg ? '' : 'disabled'
      this.setData({
        oldNoteCode: msg,
        disabledstep,
      })
    },
    //国际手机号区号 触发按钮
    showPicker: function() {
      if (this.data.areaCode.length == 0) return
      this.selectComponent('#areaCodeComponent').showAreaCodePop()
    },
    //获取会员卡配置
    getMallCardSetting: function() {
      let self = this
      var url = api.ApiRootUrl_User + 'mallcardsetting/GetMallCardSettingAndMallConfig'
      var data = { MallID: getApp().globalData.mallId }
      common.invokeAPI(url, data, {
        successCallback: function(res) {
          if (!res.d.IsAllowChangeMobile) {
            common.showToast('本商场暂不支持更换手机号，请联系商场服务人员~')
            wx.navigateBack({})
          }

          self.fillCheckMobile()

          //显示图形验证码
          if (res.d.IsRegVerifiCode) {
            self.setData({
              isGraphicVcode: res.d.IsRegVerifiCode,
            })
          }
        },
        errorCallback: function(err) {
          if (err) {
            common.showToast(err.e)
          } else {
            common.showToast('加载失败，请稍后重试')
          }
        },
      })
    },
    mobileSecret: function(mobilestr) {
      if (!common.isNullOrEmpty(mobilestr)) {
        var showMobile = common.mobileDimmed(mobilestr)
        this.setData({
          mobileS: showMobile,
        })
      }
    },
    //展示验证手机页面，并且填充此页
    fillCheckMobile: function() {
      let self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUser', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            var showMobile = res.d.Mobile
            self.mobileSecret(showMobile)
            showMobile = self.showInternationalMobile(showMobile)

            if (showMobile) {
              self.setData({
                mobile: showMobile,
              })
            }
          }
        },
      })
    },
    // 触发验证码插件
    triggerVerifyGraphicVcode(options) {
      if (this.data.isOpenVerify) return
      this.data.isOpenVerify = true
      this.selectComponent('#mcJdCode')?.init({
        mobileScene: 3,
        versionScene: 'changemobile',
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail, loadPlugin } = data
            if (version === 1) {
              if (this.data.step1) {
                this.setData({
                  loadGraphicPlugin: loadPlugin,
                  oldGraphicVCodeType: version,
                  oldGraphicVcode: detail.graphicVcode,
                  oldGraphicVcodeKeyword: detail.graphicVcodeKeyword,
                  oldVerifySlideTokenCRequest: {},
                })
              } else {
                this.setData({
                  loadGraphicPlugin: loadPlugin,
                  newGraphicVCodeType: version,
                  newGraphicVcode: detail.graphicVcode,
                  newGraphicVcodeKeyword: detail.graphicVcodeKeyword,
                  newVerifySlideTokenCRequest: {},
                })
              }
            } else if (version === 2) {
              if (this.data.step1) {
                this.setData({
                  loadGraphicPlugin: loadPlugin,
                  oldGraphicVCodeType: version,
                  oldVerifySlideTokenCRequest: detail,
                })
              } else {
                this.setData({
                  loadGraphicPlugin: loadPlugin,
                  newGraphicVCodeType: version,
                  newVerifySlideTokenCRequest: detail,
                })
              }
            }
            typeof options.success === 'function' && options.success()
          } else if (type === 'fail') {
            typeof options.fail === 'function' && options.fail()
          }
          this.data.isOpenVerify = false
        },
      })
    },
    // 获取图形验证码参数（原手机号）
    getOldVerifyGraphicParams: function() {
      let extraParams = {}
      if (this.data.isGraphicVcode) {
        if (this.data.oldGraphicVCodeType === 1) {
          // 自研
          extraParams = {
            GraphicVCodeType: this.data.oldGraphicVCodeType,
            GraphicType: 2,
            Keyword: this.data.oldGraphicVcodeKeyword,
            GraphicVCode: this.data.oldGraphicVcode,
          }
        } else if (this.data.oldGraphicVCodeType === 2) {
          // 京东
          extraParams = {
            GraphicVCodeType: this.data.oldGraphicVCodeType,
            VerifySlideTokenCRequest: this.data.oldVerifySlideTokenCRequest,
          }
        }
      }
      return extraParams
    },
    // 获取图形验证码参数（新手机号）
    getNewVerifyGraphicParams: function() {
      let extraParams = {}
      if (this.data.isGraphicVcode) {
        if (this.data.newGraphicVCodeType === 1) {
          // 自研
          extraParams = {
            GraphicVCodeType: this.data.newGraphicVCodeType,
            GraphicType: 2,
            Keyword: this.data.newGraphicVcodeKeyword,
            GraphicVCode: this.data.newGraphicVcode,
          }
        } else if (this.data.newGraphicVCodeType === 2) {
          // 京东
          extraParams = {
            GraphicVCodeType: this.data.newGraphicVCodeType,
            VerifySlideTokenCRequest: this.data.newVerifySlideTokenCRequest,
          }
        }
      }
      return extraParams
    },
    //验证新手机号验证码
    getNoteCode: function() {
      var int_mobile = common.getInternationalMobile(this.data.selAreaCode, this.data.newtel)
      if (common.isNullOrEmpty(int_mobile) || !common.isMobile(int_mobile)) {
        common.showToast('请输入正确的手机号')
        return false
      }
      this.setData({
        internationalMobile: int_mobile,
      })

      // 如果开启了图形验证码校验
      if (this.data.isGraphicVcode) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.sendNewMobileCode()
          },
        })
      } else {
        this.sendNewMobileCode()
      }
    },
    // 发送新手机号验证码
    sendNewMobileCode: function() {
      const extraParams = this.getNewVerifyGraphicParams()
      var url = common.formatSlideRequestUrl(api.ApiRootUrl_User + 'user/CheckChangeMobileForSendCode', this.data.loadGraphicPlugin)
      var postData = {
        Mobile: this.data.internationalMobile,
        MallID: getApp().globalData.mallId,
        SMSType: 7,
        Scene: 3,
        ...extraParams,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.d.IsMobileHas) {
            //如果手机号已存在，请更换其他手机号码
            common.showToast('该手机号已存在，请更换其他手机号码。')
          } else {
            //如果手机号不存在，则验证码发送成功
            if (res.d.IsSendCode) {
              this.setData({
                isCountDown: true,
                countNum: 60,
              })
              this.countdown()
              common.showToast('验证码发送成功')
            }
          }
        },
        errorCallback: res => {
          common.showToast(res.e || '验证码发送失败')
        },
      })
    },
    //验证原手机号 发送短信验证码
    getCode: function() {
      // 如果开启了图形验证码校验
      if (this.data.isGraphicVcode) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.sendOldMobileCode()
          },
        })
      } else {
        this.sendOldMobileCode()
      }
    },
    // 发送原手机号验证码
    sendOldMobileCode: function() {
      const extraParams = this.getOldVerifyGraphicParams()
      var mobile = this.getShowInternationalMobile(this.data.mobile)
      var url = common.formatSlideRequestUrl(api.ApiRootUrl_User + 'user/GetCodeForChangeMobile', this.data.loadGraphicPlugin)
      var postData = {
        Mobile: mobile,
        MallID: getApp().globalData.mallId,
        SMSType: 7,
        Scene: 3,
        ...extraParams,
      }
      common.invokeAPI(url, postData, {
        successCallback: () => {
          this.countdown()
          this.setData({
            isCountDown: true,
          })
          common.showToast('验证码发送成功')
        },
        errorCallback: res => {
          common.showToast(res.e || '验证码发送失败')
        },
      })
    },
    //获取验证码后倒计时
    //倒计时
    countdown: function() {
      let that = this
      let countNum = this.data.countNum
      this.setData({
        timer: setInterval(function() {
          countNum--
          that.setData({
            countNum: countNum,
          })
          //倒计时过程
          if (countNum == 0) {
            clearInterval(that.data.timer)
            //关闭定时器之后
            that.setData({
              isCountDown: false,
              countNum: 60,
            })
          }
        }, 1000),
      })
    },
    //验证原手机号 验证短信验证码
    checkCode: function() {
      //显示图形验证码
      const extraParams = this.getOldVerifyGraphicParams()
      var mobile = this.getShowInternationalMobile(this.data.mobile)
      var url = api.ApiRootUrl_User + 'user/CheckCodeForChangeMobile'
      var postData = {
        Mobile: mobile,
        MallID: getApp().globalData.mallId,
        SMSType: 7,
        VCode: this.data.oldNoteCode,
        Scene: 3,
        ...extraParams,
      }
      common.invokeAPI(url, postData, {
        successCallback: () => {
          clearInterval(this.data.timer)
          this.setData({
            step1: false,
            isCountDown: false, //是否获取短信验证码
            timer: '', //定时器名字
            countNum: 60,
          })
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    //点击下一步按钮
    nextStep: function() {
      var mobile = this.data.mobile.trim()
      if (common.isNullOrEmpty(mobile)) {
        common.showToast('请输入正确的手机号')
        return false
      }
      mobile = this.getShowInternationalMobile(mobile)
      var code = this.data.oldNoteCode
      if (common.isNullOrEmpty(code)) {
        common.showToast('请输入正确的手机验证码')
        return false
      }

      this.checkCode()
    },
    confirmCodePicker: function(e) {
      console.log(e.detail.codeData)
      this.setData({
        currentID: e.detail.codeData.ID,
        Code: e.detail.codeData.Code,
        selAreaCode: e.detail.codeData.Code,
      })
    },

    //确认修改
    submitTel: function() {
      let self = this
      var int_mobile = common.getInternationalMobile(self.data.selAreaCode, self.data.newtel)
      if (common.isNullOrEmpty(int_mobile) || !common.isMobile(int_mobile)) {
        common.showToast('请输入正确的手机号')
        return false
      }

      var code = self.data.newNoteCode
      if (common.isNullOrEmpty(code)) {
        common.showToast('请输入正确的验证码')
        return false
      }

      const extraParams = this.getNewVerifyGraphicParams()
      var postData = {
        MallID: getApp().globalData.mallId,
        Mobile: int_mobile,
        VCode: code,
        SMSType: 7,
        Scene: 3,
        ...extraParams,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/CheckChangeMobileForCheckCode', postData, {
        successCallback: function(res) {
          if (res.d.IsMobileHas) {
            //如果手机号已存在，请更换其他手机号码
            common.showToast('该手机号已存在，请更换其他手机号码。')
          } else {
            //如果手机号不存在，继续注册
            if (res.d.IsCodeSuccess) {
              common.showToast('更换手机号成功')
              common.setCookie(siteCommon.Cookie_Mobile, int_mobile || '')
              common.goRoutePage(self.data.callbackUrl)
            } else {
              common.showToast('请输入正确的手机验证码')
              return false
            }
          }
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getMallCardSetting() //
      this.setData({
        callbackUrl: decodeURIComponent(options.redirectUrl),
      })
      this.getInternationalMobileCode()
    },
    //选择国际区号
    getInternationalMobileCode: function() {
      let self = this
      var url = api.ApiRootUrl_Home + 'MallConfig/GetByMallID'
      var data = { MallID: getApp().globalData.mallId }
      common.invokeAPI(url, data, {
        successCallback: function(res) {
          if (res.d.IsInternationalMobileNumber) {
            self.setData({
              areaCode: res.d.InternationalMobileCodeList,
            })
          }
        },
      })
    },
    //显示带国际区号的手机号:+244 18900000000
    showInternationalMobile: function(mobile) {
      var arrMobile = mobile.split('-')
      var strMobile = ''
      if (arrMobile.length > 1) {
        strMobile = '+'
        arrMobile.forEach(function(item) {
          strMobile += item + ' '
        })
      } else if (arrMobile.length == 1) {
        strMobile = '+86 ' + mobile
      }
      return strMobile.trim()
    },
    //获取显示带国际区号的手机号:+244 18900000000——》244-18900000000
    getShowInternationalMobile: function(mobile) {
      var arrMobile = mobile.replace('+', '').split(' ')
      var strMobile = ''
      if (arrMobile.length > 1) {
        for (var i = 0; i < arrMobile.length; i++) {
          if (arrMobile[i] == '86') {
            continue
          }
          strMobile += arrMobile[i] + '-'
        }
        strMobile = strMobile.substring(0, strMobile.lastIndexOf('-'))
      } else if (arrMobile.length == 1) {
        strMobile = mobile
      }
      return strMobile.trim()
    },
  })
)

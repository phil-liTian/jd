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
      newPassword: '',
      loadGraphicPlugin: false, // 新版图形验证码插件是否加载
      graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
      verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
      isGraphicVcode: false, // 是否开启图形验证码
      graphicVcode: '', // 图形验证码输入值
      graphicVcodeImg: '', // 图形验证码图片
      graphicVcodeKeyword: '', // 图形验证码原始值
      isOpenVerify: false, // 是否展示验证弹窗
      phonecode: '',
      disabledreset: 'disabled', //重置密码
      cangetnote: false, //获取验证码是否可点
      isCountDown: false, //开始倒计时
      timer: '', //定时器名字
      countNum: 60,
    },

    //输入新密码
    inputNewPwd: function(e) {
      this.setData({
        newPassword: e.detail.value,
        disabledreset: e.detail.value ? '' : 'disabled',
      })
    },
    //获取输入的验证码内容
    inputCode: function(e) {
      this.setData({
        phonecode: e.detail.value,
      })
    },
    //重置密码  清空新密码
    clearnewresetpwd: function() {
      this.setData({
        newPassword: '',
        disabledreset: false,
      })
    },

    //是否需要图形验证码
    fillPasswordRest: function() {
      var url = api.ApiRootUrl_Home + 'MallConfig/GetByMallID'
      var data = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(url, data, {
        successCallback: res => {
          //显示图形验证码
          if (res.d?.IsRegVerifiCode) {
            this.setData({
              isGraphicVcode: res.d.IsRegVerifiCode,
            })
          }
        },
      })
    },

    // 触发验证码插件
    triggerVerifyGraphicVcode(options) {
      if (this.data.isOpenVerify) return
      this.data.isOpenVerify = true
      this.selectComponent('#mcJdCode')?.init({
        mobileScene: 2,
        versionScene: 'passwordreset',
        success: e => {
          const { type, data } = e
          const { version, detail, loadPlugin } = data
          if (type === 'success') {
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
          this.data.isOpenVerify = false
        },
      })
    },

    sendMessage: function() {
      // 如果开启了图形验证码
      const extraParams = this.getVerifyGraphicParams()

      const postData = {
        Mobile: this.data.mobile,
        MallID: getApp().globalData.mallId,
        SMSType: 4,
        Scene: 2,
        ...extraParams,
      }
      common.invokeAPI(common.formatSlideRequestUrl(`${api.ApiRootUrl_User}User/GetCode`, this.data.loadGraphicPlugin), postData, {
        successCallback: () => {
          this.setData({
            isCountDown: true,
          })
          this.countdown()
          common.showToast('验证码发送成功')
        },
        errorCallback: res => {
          common.showToast(res.e || '验证码发送失败')
        },
      })
    },

    //获取手机验证码
    getCode: function() {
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

    //确认修改
    submitReset: function() {
      if (common.isNullOrEmpty(this.data.phonecode)) {
        common.showToast('请输入正确的验证码')
        return false
      }
      if (common.isNullOrEmpty(this.data.newPassword)) {
        common.showToast('请输入您的密码')
        return false
      }
      if (!common.isPwd(this.data.newPassword)) {
        common.showToast('请输入 6-20 位数字与字母组合的密码。')
        return false
      }

      // 如果开启了图形验证码
      const extraParams = this.getVerifyGraphicParams() // 此处都传，后端不做处理
      const postData = {
        MallID: getApp().globalData.mallId,
        Pwd: this.data.newPassword,
        Mobile: this.data.mobile,
        VCode: this.data.phonecode,
        SMSType: 4,
        Scene: 2,
        ...extraParams,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/UpdateUserPwd', postData, {
        successCallback: () => {
          common.showToast('密码重置成功')
          common.goRoutePage(this.domain + 'a/user/' + getApp().globalData.mallId + '/info', 'redirectTo')
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.fillPasswordRest() //调用接口是否显示图形验证码
      const mobile =
        !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null'
          ? common.getCookie(siteCommon.Cookie_Mobile)
          : ''
      this.setData({
        mobile,
      })
      if (!common.isNullOrEmpty(mobile)) {
        this.mobileSecret()
      }
    },
    mobileSecret: function() {
      if (!common.isNullOrEmpty(this.data.mobile)) {
        var showMobile = common.mobileDimmed(this.data.mobile)
        this.setData({
          mobileS: showMobile,
        })
      }
    },
  })
)

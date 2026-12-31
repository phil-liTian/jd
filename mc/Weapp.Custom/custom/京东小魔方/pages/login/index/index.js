import util from '../../../extra/login/util'
let plugin = requirePlugin('jdLoginPlugin')
let fm = require('../../../extra/login/fm.min.js')
let config = util.getLoginConfig()

Page({
  data: {
    config,
    stopClick: false,
    checkboxChecked: !config.author,
  },
  smsloginResListener(res = {}) {
    if (this.data.checkboxChecked || this.data.userBtn) {
      util.handleJump(res.detail)
    } else {
      this.showLoad('useBtn')
    }
  },
  showLoad(type) {
    // wx.showToast({
    //   title: '请阅读并勾选页面底部协议',
    //   icon: "none",
    //   duration: 3000
    // })
    // if(type.detail){
    // 	console.log(type.detail)
    // }
    this.setData({ selfTipsDialog: true, [type.detail || type]: true })
  },
  changeCheckbox(e) {
    this.setData({ checkboxChecked: e.detail })
  },
  needAuthor() {
    if (!this.data.checkboxChecked) {
      this.showLoad('smsBtn')
    }
  },
  getPhoneNumber(event = {}) {
    debugger
    let { stopClick } = this.data
    if (stopClick) {
      wx.showToast({
        icon: 'none',
        title: '请不要重复点击',
      })
      return
    }
    this.setData({
      stopClick: true,
    })
    let { detail } = event
    let { iv, encryptedData, errno = -1 } = detail
    if ('1400001' === `${errno}`) {
      /**
       * https://developers.weixin.qq.com/miniprogram/dev/framework/open-ability/getPhoneNumber.html
       *
       * 小程序快捷登录已欠费，默认跳转到短信验证码/账号密码登录页
       */
      util.handleJump({
        pluginUrl: plugin.formatPluginPage('main'),
      })
      return
    }
    plugin.clickLog({
      event,
      eid: 'WLogin_Diversion_Wechat',
    })
    if (!iv || !encryptedData) {
      this.setData({ stopClick: false })
      return
    }
    wx.showLoading({
      title: '加载中',
    })
    this.setData({
      detail,
    })
    this.mobileLogin()
    plugin.clickLog({
      event,
      eid: 'WLogin_DiversionWechat_Allow',
    })
  },
  mobileLogin() {
    let { code, detail } = this.data
    let { iv, encryptedData } = detail
    if (!code || !iv || !encryptedData) return

    const startClick = () => {
      wx.hideLoading()
      this.setData({
        stopClick: false,
      })
    }
    plugin
      .WXMobileLogin({
        iv,
        encryptedData,
        code,
      })
      .then(res => {
        if ([32, 33].indexOf(res.err_code) >= 0) return plugin.loginRequest({})
        if (res.err_code == 124) return this.getWxcode() // 风控提示用户去浏览器解除 重新获取code
        return res
      })
      .then(res => {
        let { pt_key, rsa_modulus, guid } = res
        if (!pt_key && rsa_modulus && guid) {
          // login 返回
          res.pluginUrl = plugin.formatPluginPage('main')
        }
        // startClick()
        util.handleJump(res)
      })
      .catch(res => {
        startClick()
        console.jdLoginLog(res)
      })
  },
  getWxcode() {
    wx.login({
      success: (res = {}) => {
        this.setData({
          code: res.code,
        })
      },
    })
  },
  onLoad(options) {
    plugin.onLoginSuccess(data => {
      console.jdLoginLog(data, '登录成功')
    })
    let { riskFail } = options
    this.setData({
      config: util.getLoginConfig(options),
    })
    //风控失败不重置缓存
    if (!riskFail) {
      util.setLoginParamsStorage(options)
    }
    plugin.setLog({
      url: 'pages/login/index/index',
      pageId: 'WLogin_Diversion',
    })
    util.setCustomNavigation()
    this.getWxcode()
    this.setFingerData()
  },
  setFingerData() {
    fm.config(this, { bizKey: plugin.bizKey })
    fm.init()
    fm.getEid((res = {}) => {
      plugin.setJdStorageSync('finger_tk', res.tk)
    })
  },
  // 拒绝协议
  reject() {
    // let {rejectReturnPage, rejectPageType} = this.data.config;
    // if(rejectReturnPage){
    //   wx[`${rejectPageType}` || 'rejectTo']({url:rejectReturnPage})
    // }else{
    //   wx.navigateBack()
    // }
    this.setData({ selfTipsDialog: false, userBtn: false, smsBtn: false })
  },
  onShow() {
    plugin.pvLog()
  },
})

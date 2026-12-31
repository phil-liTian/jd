// components/mc-verifymobile/mc-verifymobile.js
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')

Component({
  options: {
    multipleSlots: true,
  },

  /**
   * 组件的属性列表（均由 init(options) 传入，无需在页面 wxml 上逐个绑定）
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    show: false, // 是否显示弹窗
    maskClosable: true, // 点击遮罩是否可关闭弹窗，默认可关闭
    mobileS: '', // 脱敏手机号
    memo: '若原手机号已停用，请联系商场工作人员进行处理', // 提示文案
    confirmText: '验证并导出', // 确认按钮文案

    phonecode: '', // 短信验证码输入值
    disabled: true, // 确认按钮是否禁用
    isCountDown: false, // 是否倒计时中
    countNum: 60,
    timer: null,

    // 图形验证码相关（与原页面保持一致）
    loadGraphicPlugin: false, // 新版图形验证码插件是否加载
    graphicVCodeType: 1, // 图形验证码类型 1: 自研、2: 京东
    graphicVcode: '', // 自研图形验证码输入值
    graphicVcodeKeyword: '', // 自研图形验证码原始值
    verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
    isOpenVerify: false, // 是否正在展示图形验证码弹窗
  },

  lifetimes: {
    detached: function() {
      this.clearTimer()
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 打开验证弹窗（命令式调用入口）
     * @param {Object} options
     * @param {String}  options.mobile          真实手机号（发送短信用）
     * @param {String}  options.mobileS         脱敏手机号（展示用）
     * @param {Boolean} options.isGraphicVcode  是否开启图形验证码校验
     * @param {Number}  options.smsType         短信类型（必传）
     * @param {Number}  options.scene           短信场景（必传）
     * @param {Number}  options.mobileScene     图形验证码老版业务场景（必传）
     * @param {String}  options.versionScene    图形验证码新版业务场景（必传）
     * @param {String}  options.confirmText     确认按钮文案
     * @param {String}  options.memo            提示文案
     * @param {Boolean} options.maskClosable    点击遮罩是否可关闭弹窗，默认 true
     * @param {Function} options.success        验证通过回调，参数 { vcode }
     * @param {Function} options.fail           取消/关闭回调，参数 { type: 'cancel' | 'close' }
     */
    init: function(options) {
      options = options || {}
      // 保存本次调用配置
      this._config = {
        mobile: options.mobile || '',
        isGraphicVcode: !!options.isGraphicVcode,
        smsType: options.smsType,
        scene: options.scene,
        mobileScene: options.mobileScene,
        versionScene: options.versionScene,
      }
      this._success = typeof options.success === 'function' ? options.success : null
      this._fail = typeof options.fail === 'function' ? options.fail : null

      this.setData({
        show: true,
        maskClosable: options.maskClosable === false ? false : true,
        mobileS: options.mobileS || '',
        memo: options.memo || this.data.memo,
        confirmText: options.confirmText || this.data.confirmText,
        // 重置输入态
        phonecode: '',
        disabled: true,
        graphicVcode: '',
        graphicVcodeKeyword: '',
        verifySlideTokenCRequest: {},
        isCountDown: false,
        countNum: 60,
      })
      this.clearTimer()
    },

    // 输入短信验证码
    inputCode: function(e) {
      this.setData({ phonecode: e.detail.value })
      this.checkBtn()
    },

    // 校验确认按钮可用状态
    checkBtn: function() {
      this.setData({ disabled: common.isNullOrEmpty(this.data.phonecode) })
    },

    // 触发图形/滑块验证码插件（复用原页面逻辑，自动判断版本，不写死普通验证码）
    triggerVerifyGraphicVcode: function(callback) {
      if (this.data.isOpenVerify) return
      this.data.isOpenVerify = true
      const jdcode = this.selectComponent('#mcJdCode')
      if (!jdcode) {
        this.data.isOpenVerify = false
        return
      }
      jdcode.init({
        mobileScene: this._config.mobileScene,
        versionScene: this._config.versionScene,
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
            typeof callback === 'function' && callback()
          }
          this.data.isOpenVerify = false
        },
      })
    },

    // 组装图形验证码参数（复用原页面逻辑）
    getVerifyGraphicParams: function() {
      let extraParams = {}
      if (this._config.isGraphicVcode) {
        if (this.data.graphicVCodeType === 1) {
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            GraphicType: 2,
            Keyword: this.data.graphicVcodeKeyword,
            GraphicVCode: this.data.graphicVcode,
          }
        } else if (this.data.graphicVCodeType === 2) {
          extraParams = {
            GraphicVCodeType: this.data.graphicVCodeType,
            VerifySlideTokenCRequest: this.data.verifySlideTokenCRequest,
          }
        }
      }
      return extraParams
    },

    // 发送短信验证码
    sendMessage: function() {
      const extraParams = this.getVerifyGraphicParams()
      const postData = {
        Mobile: this._config.mobile,
        MallID: getApp().globalData.mallId,
        SMSType: this._config.smsType,
        Scene: this._config.scene,
        ...extraParams,
      }
      common.invokeAPI(common.formatSlideRequestUrl(`${api.ApiRootUrl_User}User/GetCode`, this.data.loadGraphicPlugin), postData, {
        successCallback: () => {
          this.startCountdown()
          common.showToast('验证码发送成功')
        },
        errorCallback: res => {
          common.showToast(res.e || '验证码发送失败')
        },
      })
    },

    // 获取短信验证码（复用原页面 getCode 逻辑）
    getCode: function() {
      if (this.data.isCountDown) return
      if (this._config.isGraphicVcode) {
        this.triggerVerifyGraphicVcode(() => {
          this.sendMessage()
        })
      } else {
        this.sendMessage()
      }
    },

    // 倒计时
    startCountdown: function() {
      let countNum = 60
      this.setData({ isCountDown: true, countNum: countNum })
      this.clearTimer()
      const timer = setInterval(() => {
        countNum--
        this.setData({ countNum: countNum })
        if (countNum <= 0) {
          this.clearTimer()
          this.setData({ isCountDown: false, countNum: 60 })
        }
      }, 1000)
      this.setData({ timer: timer })
    },

    clearTimer: function() {
      if (this.data.timer) {
        clearInterval(this.data.timer)
        this.setData({ timer: null })
      }
    },

    // 取消
    onCancel: function() {
      this.close('cancel')
    },

    // 点击遮罩（受 maskClosable 控制）
    onMaskTap: function() {
      if (!this.data.maskClosable) return
      this.close('close')
    },

    // 确认（验证并导出）
    onConfirm: function() {
      if (this.data.disabled) return
      if (common.isNullOrEmpty(this.data.phonecode)) {
        common.showToast('请输入正确的验证码')
        return
      }
      const vcode = this.data.phonecode
      const cb = this._success
      this.hide()
      typeof cb === 'function' && cb({ vcode })
    },

    // 关闭弹窗（点击遮罩/取消），type: 'cancel' | 'close'
    close: function(type) {
      const cb = this._fail
      this.hide()
      typeof cb === 'function' && cb({ type: type || 'close' })
    },

    // 隐藏弹窗并清理状态
    hide: function() {
      this.clearTimer()
      this.setData({ show: false, isCountDown: false, countNum: 60 })
    },

    // 阻止冒泡
    noop: function() {},
  },
})

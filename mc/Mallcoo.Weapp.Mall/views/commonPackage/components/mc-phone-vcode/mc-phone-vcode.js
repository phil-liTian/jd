// views/commonPackage/components/mc-phone-vcode/mc-phone-vcode.js
import common from '../../../../utils/common.js'

Component({
  properties: {},

  data: {
    isShow: false,
    title: '验证码',
    content: '请输入发送给您的4位数字验证码',
    numCount: 4,
    mobile: '',
    maskMobile: '',
    countdown: 0,
    countdownInterval: null,

    // 输入相关
    codeArray: ['', '', '', ''],
    currentIndex: -1,
    isInputFocused: false,

    // 按钮状态
    isSending: false,
    isLoading: false,
    cancelText: '取消',
    confirmText: '确认',
    closeOnMask: false,

    // 回调配置
    callbackOptions: null,
    sendCodeUrl: '',
    sendCodeParams: {},

    // 用于同步隐藏 input 的 value
    syncValue: '',
  },

  lifetimes: {
    attached() {
      console.log('[mc-phone-vcode] 组件已挂载')
    },
    detached() {
      this.clearAllTimers()
    },
  },

  methods: {
    /**
     * 初始化并显示组件
     */
    init(options) {
      const {
        mobile = '',
        title = '短信验证码',
        content = '请输入发送给您的4位数字验证码',
        cancelText = '取消',
        confirmText = '确认',
        closeOnMask = false,
        sendCodeUrl = '',
        sendCodeParams = {},
      } = options

      this.clearAllTimers()

      this.setData({
        isShow: true,
        mobile,
        maskMobile: this.maskMobileNumber(mobile),
        title,
        content,
        cancelText,
        confirmText,
        closeOnMask,
        sendCodeUrl,
        sendCodeParams,
        codeArray: ['', '', '', ''],
        currentIndex: -1,
        isInputFocused: false,
        isSending: false,
        isLoading: false,
        countdown: 0,
        callbackOptions: options,
        syncValue: '',
      })
    },

    maskMobileNumber(mobile) {
      if (!mobile || mobile.length !== 11) return mobile
      return mobile.substring(0, 3) + '****' + mobile.substring(7)
    },

    clearAllTimers() {
      if (this.data.countdownInterval) {
        clearInterval(this.data.countdownInterval)
        this.data.countdownInterval = null
      }
    },

    // ==================== 输入相关逻辑 ====================

    /**
     * 处理验证码输入
     */
    handleCodeInput(e) {
      const value = e.detail.value.replace(/\D/g, '')
      const { codeArray } = this.data

      // 比较长度判断是输入还是删除
      const currentCode = codeArray.join('')

      if (value.length < currentCode.length) {
        // 删除操作
        this.doDelete()
      } else if (value.length > currentCode.length) {
        // 输入操作：只处理新增的部分
        const newChar = value.charAt(codeArray.filter(v => v !== '').length)
        if (newChar) {
          this.doInput(newChar)
        }
      }
    },

    /**
     * 执行输入逻辑
     * @param {string} char 要输入的单个字符
     */
    doInput(char) {
      const { codeArray, numCount } = this.data

      // 找到第一个空位置
      let targetIndex = codeArray.findIndex(v => v === '')
      if (targetIndex === -1) return // 已满

      const newCodeArray = [...codeArray]
      newCodeArray[targetIndex] = char

      let newCurrentIndex = targetIndex + 1
      let newIsInputFocused = true

      // 如果已输入4位，自动失去焦点
      if (newCodeArray.filter(v => v !== '').length >= numCount) {
        newCurrentIndex = -1
        newIsInputFocused = false
      }

      this.setData({
        codeArray: newCodeArray,
        currentIndex: newCurrentIndex,
        isInputFocused: newIsInputFocused,
        syncValue: newCodeArray.join(''),
      })
    },

    /**
     * 处理点击验证码格子
     * - 点击任意格子都可以聚焦
     */
    handleDigitClick() {
      const { codeArray } = this.data

      // 找到最后一个非空位置
      let lastFilledIndex = -1
      for (let i = 0; i <= codeArray.length - 1; i++) {
        if (codeArray[i] == '') {
          lastFilledIndex = i
          break
        }
      }

      if (lastFilledIndex === -1) {
        lastFilledIndex = codeArray.length - 1
      }

      this.setData({
        currentIndex: lastFilledIndex,
        isInputFocused: true,
      })
    },

    /**
     * 处理输入框获得焦点
     */
    handleInputFocus() {
      this.setData({
        isInputFocused: true,
      })
    },

    /**
     * 处理输入框失去焦点
     */
    handleInputBlur() {
      this.setData({
        isInputFocused: false,
      })
    },

    /**
     * 执行删除逻辑
     * - 从最后一个已填充的位置开始删除
     * - 删除后数字位置保持不变
     */
    doDelete() {
      const { codeArray, currentIndex } = this.data
      const newCodeArray = [...codeArray]
      if (currentIndex === 0) return

      let newCurrentIndex = -1
      if (currentIndex === codeArray.length - 1 && newCodeArray[currentIndex] !== '') {
        newCodeArray[currentIndex] = ''
        newCurrentIndex = currentIndex
      } else {
        newCodeArray[currentIndex - 1] = ''
        newCurrentIndex = currentIndex - 1
      }

      this.setData({
        codeArray: newCodeArray,
        currentIndex: newCurrentIndex,
        isInputFocused: true,
        syncValue: newCodeArray.join(''),
      })
    },

    // ==================== 发送验证码 ====================

    handleSendCode: common.throttle(async function() {
      if (this.data.countdown > 0 || this.data.isSending) return

      this.setData({ isSending: true })

      try {
        await this.sendVerificationCode()
        this.startCountdown(120)
        common.showToast('验证码已发送', 'success')
      } catch (error) {
        console.error('[mc-phone-vcode] 发送验证码失败:', error)
        common.showToast(error.message || '发送失败，请重试')
        this.data.callbackOptions?.sendError?.(error)
      } finally {
        this.setData({ isSending: false })
      }
    }, 1000),

    sendVerificationCode() {
      return new Promise((resolve, reject) => {
        const params = {
          MallID: getApp().globalData?.mallId,
          ...this.data.sendCodeParams,
        }

        let url = this.data.sendCodeUrl
        if (!url) {
          const scene = this.data.callbackOptions?.scene || ''
          if (scene === 'parkpay') {
            url = `${getApp().globalData.domain}api/park/vcode/SendSmsVCode`
          }
        }

        common.invokeAPI(url, params, {
          successCallback: res => {
            if (res.m === 1) {
              resolve(res)
            } else {
              const error = new Error(res.e || '发送失败')
              error.code = res.m
              error.response = res
              reject(error)
            }
          },
          errorCallback: res => {
            const error = new Error(res.e || '发送失败')
            error.code = res.m
            error.response = res
            reject(error)
          },
        })
      })
    },

    startCountdown(seconds = 120) {
      this.setData({ countdown: seconds })

      this.data.countdownInterval = setInterval(() => {
        const newCountdown = this.data.countdown - 1
        if (newCountdown <= 0) {
          this.setData({ countdown: 0 })
          clearInterval(this.data.countdownInterval)
          this.data.countdownInterval = null
        } else {
          this.setData({ countdown: newCountdown })
        }
      }, 1000)
    },

    // ==================== 底部按钮 ====================

    handleCancel() {
      if (this.data.isLoading) return
      this.close()
      this.data.callbackOptions?.fail?.({ type: 'cancel', data: {} })
    },

    handleConfirm: common.throttle(async function() {
      const verifyCode = this.data.codeArray.join('')

      if (verifyCode.length !== this.data.numCount) {
        common.showToast(`请输入${this.data.numCount}位验证码`)
        return
      }

      if (this.data.isLoading) return
      this.setData({ isLoading: true })

      try {
        this.data.callbackOptions?.success?.({
          type: 'success',
          data: {
            mobile: this.data.mobile,
            verifyCode,
          },
        })
        this.close()
      } catch (error) {
        console.error('[mc-phone-vcode] 确认失败:', error)
        common.showToast(error.message || '验证失败，请重试')
      } finally {
        this.setData({ isLoading: false })
      }
    }, 500),

    handleMaskClick() {
      if (this.data.closeOnMask) {
        this.close()
        this.data.callbackOptions?.fail?.({ type: 'mask', data: {} })
      }
    },

    close() {
      this.clearAllTimers()
      this.setData({
        isShow: false,
        isInputFocused: false,
        currentIndex: -1,
      })
    },

    // ==================== 暴露给外部的方法 ====================

    triggerSendCode() {
      this.handleSendCode()
    },

    reset() {
      this.clearAllTimers()
      this.setData({
        codeArray: ['', '', '', ''],
        currentIndex: -1,
        isInputFocused: false,
        countdown: 0,
        isSending: false,
        isLoading: false,
        syncValue: '',
      })
    },
  },
})

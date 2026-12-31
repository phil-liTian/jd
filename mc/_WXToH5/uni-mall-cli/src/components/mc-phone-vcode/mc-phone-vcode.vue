<template>
  <div v-if="isShow">
    <!-- 遮罩层 -->
    <div class="mc-phone-vcode-mask" @click="handleMaskClick"></div>

    <!-- 弹窗容器 -->
    <div class="mc-phone-vcode-container">
      <!-- 标题 -->
      <div class="mc-phone-vcode-header">
        <div class="mc-phone-vcode-title">{{ title }}</div>
      </div>

      <!-- 主体内容 -->
      <div class="mc-phone-vcode-body">
        <div class="mc-phone-vcode-content">{{ content }}</div>
        <div class="mc-phone-vcode-mobile">{{ maskMobile }}</div>
      </div>

      <!-- 验证码输入框 -->
      <div class="mc-phone-vcode-input-wrapper" @click="handleDigitClick">
        <div class="mc-phone-vcode-code-container">
          <div v-for="(item, index) in numCount" :key="index" class="mc-phone-vcode-digit" :class="{ 'mc-phone-vcode-digit--active': currentIndex === index && isInputFocused }">
            <span v-if="codeArray[index]">{{ codeArray[index] }}</span>
          </div>
        </div>
        <input
          ref="hiddenInput"
          class="mc-phone-vcode-hidden-input"
          type="tel"
          inputmode="numeric"
          :maxlength="numCount"
          :value="syncValue"
          :focus="isInputFocused"
          @input="handleCodeInput"
          @blur="handleInputBlur"
          @focus="handleInputFocus"
        />
      </div>

      <!-- 发送验证码钮 -->
      <div class="mc-phone-vcode-send-wrapper">
        <button class="mc-phone-vcode-send-btn" :class="{ disabled: countdown > 0 || isSending }" :disabled="countdown > 0 || isSending" @click="handleSendCode">
          {{ countdown > 0 ? '重新发送(' + countdown + 's)' : '发送验证码' }}
        </button>
      </div>

      <!-- 底部按钮 -->
      <div class="mc-phone-vcode-footer">
        <button class="mc-phone-vcode-btn mc-phone-vcode-btn--cancel" :disabled="isLoading" @click="handleCancel">
          {{ cancelText }}
        </button>
        <button class="mc-phone-vcode-btn mc-phone-vcode-btn--confirm" :class="{ disabled: syncValue.length !== numCount }" :disabled="syncValue.length !== numCount || isLoading" @click="handleConfirm">
          {{ confirmText }}
        </button>
      </div>
    </div>
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    name: 'McPhoneVcode',

    data() {
      return {
        isShow: false,
        title: '短信验证码',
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

        // 节流时间戳
        _lastSend: 0,
        _lastConfirm: 0,
      }
    },

    computed: {
      ...mapGetters(['mid']),
    },

    beforeDestroy() {
      this.clearAllTimers()
    },

    methods: {
      /**
       * 初始化并显示组件
       * @param {Object} options mobile/title/content/scene/sendCodeUrl/sendCodeParams/success/fail
       */
      init(options = {}) {
        const { mobile = '', title = '短信验证码', content = '请输入发送给您的4位数字验证码', cancelText = '取消', confirmText = '确认', closeOnMask = false, sendCodeUrl = '', sendCodeParams = {} } = options

        this.clearAllTimers()

        this.isShow = true
        this.mobile = mobile
        this.maskMobile = this.maskMobileNumber(mobile)
        this.title = title
        this.content = content
        this.cancelText = cancelText
        this.confirmText = confirmText
        this.closeOnMask = closeOnMask
        this.sendCodeUrl = sendCodeUrl
        this.sendCodeParams = sendCodeParams
        this.codeArray = ['', '', '', '']
        this.currentIndex = -1
        this.isInputFocused = false
        this.isSending = false
        this.isLoading = false
        this.countdown = 0
        this.callbackOptions = options
        this.syncValue = ''
      },

      maskMobileNumber(mobile) {
        if (!mobile || mobile.length !== 11) return mobile
        return mobile.substring(0, 3) + '****' + mobile.substring(7)
      },

      clearAllTimers() {
        if (this.countdownInterval) {
          clearInterval(this.countdownInterval)
          this.countdownInterval = null
        }
      },

      // ==================== 输入相关逻辑 ====================

      handleCodeInput(e) {
        // 直接以输入框实际值为准,重建 codeArray(兼容 PC 键盘/移动端软键盘/粘贴)
        let value = (e.target.value || '').replace(/\D/g, '')
        if (value.length > this.numCount) {
          value = value.slice(0, this.numCount)
        }

        const newCodeArray = ['', '', '', '']
        for (let i = 0; i < this.numCount; i++) {
          newCodeArray[i] = value.charAt(i) || ''
        }

        this.codeArray = newCodeArray
        this.syncValue = value

        // 回填输入框的值,保证受控 input 与内部状态一致(去除非数字字符后的结果)
        if (e.target.value !== value) {
          e.target.value = value
        }

        // 更新当前高亮格子
        if (value.length >= this.numCount) {
          this.currentIndex = -1
          this.isInputFocused = false
          this.blurInput()
        } else {
          this.currentIndex = value.length
          this.isInputFocused = true
        }
      },

      handleDigitClick() {
        // 点击格子区域时聚焦隐藏输入框,弹起键盘/激活 PC 输入
        this.currentIndex = this.syncValue.length >= this.numCount ? this.numCount - 1 : this.syncValue.length
        this.isInputFocused = true
        this.$nextTick(() => {
          this.focusInput()
        })
      },

      // 获取隐藏 input 的真实 DOM 节点(兼容 uni-app 编译后 ref 可能指向组件实例的情况)
      getInputEl() {
        const ref = this.$refs.hiddenInput
        if (!ref) return null
        // H5 原生节点直接可用
        if (typeof ref.focus === 'function') return ref
        // uni-app 组件实例:尝试取其 $el 或内部真实 input
        if (ref.$el) {
          if (typeof ref.$el.focus === 'function') return ref.$el
          const inner = ref.$el.querySelector?.('input')
          if (inner) return inner
        }
        return null
      },

      focusInput() {
        const el = this.getInputEl()
        if (el && typeof el.focus === 'function') el.focus()
      },

      blurInput() {
        const el = this.getInputEl()
        if (el && typeof el.blur === 'function') el.blur()
      },

      handleInputFocus() {
        this.isInputFocused = true
      },

      handleInputBlur() {
        this.isInputFocused = false
      },

      // ==================== 发送验证码 ====================

      async handleSendCode() {
        const now = Date.now()
        if (now - this._lastSend < 1000) return
        this._lastSend = now

        if (this.countdown > 0 || this.isSending) return
        this.isSending = true

        try {
          await this.sendVerificationCode()
          this.startCountdown(120)
          this.$common.showToast('验证码已发送')
        } catch (error) {
          this.$common.showToast(error?.message || '发送失败,请重试')
        } finally {
          this.isSending = false
        }
      },

      sendVerificationCode() {
        return new Promise((resolve, reject) => {
          const params = {
            MallID: this.mid,
            ...this.sendCodeParams,
          }

          let url = this.sendCodeUrl
          if (!url) {
          const scene = this.callbackOptions?.scene || ''
            if (scene === 'parkpay') {
              url = 'api/park/vcode/SendSmsVCode'
            }
          }

          this.$axios({ url, data: params })
            .then((res) => {
              // 拦截器在部分场景(无 data / 登录态失效跳转)会返回 undefined,做空值保护避免抛技术性错误
              if (res && res.m === 1) {
                resolve(res)
              } else {
                reject(new Error(res?.e || '发送失败'))
              }
            })
            .catch((res) => {
              reject(new Error(res?.e || '发送失败'))
            })
        })
      },

      startCountdown(seconds = 120) {
        this.countdown = seconds
        this.countdownInterval = setInterval(() => {
          const newCountdown = this.countdown - 1
          if (newCountdown <= 0) {
            this.countdown = 0
            clearInterval(this.countdownInterval)
            this.countdownInterval = null
          } else {
            this.countdown = newCountdown
          }
        }, 1000)
      },

      // ==================== 底部按钮 ====================

      handleCancel() {
        if (this.isLoading) return
        this.close()
        this.callbackOptions?.fail?.({ type: 'cancel', data: {} })
      },

      async handleConfirm() {
        const now = Date.now()
        if (now - this._lastConfirm < 500) return
        this._lastConfirm = now

        const verifyCode = this.codeArray.join('')
        if (verifyCode.length !== this.numCount) {
          this.$common.showToast(`请输入${this.numCount}位验证码`)
          return
        }
        if (this.isLoading) return
        this.isLoading = true

        try {
          this.callbackOptions?.success?.({
            type: 'success',
            data: {
              mobile: this.mobile,
              verifyCode,
            },
          })
          this.close()
        } catch (error) {
          this.$common.showToast(error?.message || '验证失败,请重试')
        } finally {
          this.isLoading = false
        }
      },

      handleMaskClick() {
        if (this.closeOnMask) {
          this.close()
          this.callbackOptions?.fail?.({ type: 'mask', data: {} })
        }
      },

      close() {
        this.clearAllTimers()
        this.isShow = false
        this.isInputFocused = false
        this.currentIndex = -1
      },

      // ==================== 暴露给外部的方法 ====================

      triggerSendCode() {
        this.handleSendCode()
      },

      reset() {
        this.clearAllTimers()
        this.codeArray = ['', '', '', '']
        this.currentIndex = -1
        this.isInputFocused = false
        this.countdown = 0
        this.isSending = false
        this.isLoading = false
        this.syncValue = ''
      },
    },
  }
</script>

<style lang="scss" scoped>
  .mc-phone-vcode-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(#000, 0.5);
    z-index: 200;
  }

  .mc-phone-vcode-container {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 600rpx;
    border-radius: 24rpx;
    padding: 48rpx 48rpx 40rpx;
    background: $bg-overlay;
    z-index: 201;
    box-sizing: border-box;
  }

  .mc-phone-vcode-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 32rpx;

    .mc-phone-vcode-title {
      flex: 1;
      font-size: 34rpx;
      font-weight: $font-weight-medium;
      color: $text-lv1;
      text-align: center;
    }
  }

  .mc-phone-vcode-body {
    text-align: center;
    margin-bottom: 40rpx;

    .mc-phone-vcode-content {
      font-size: 26rpx;
      color: $text-lv2;
      line-height: 1.6;
      margin-bottom: 16rpx;
    }

    .mc-phone-vcode-mobile {
      font-size: 30rpx;
      color: $text-lv1;
      font-weight: $font-weight-medium;
    }
  }

  .mc-phone-vcode-input-wrapper {
    position: relative;
    margin-bottom: 32rpx;
  }

  .mc-phone-vcode-code-container {
    display: flex;
    justify-content: space-between;
    gap: 16rpx;
  }

  .mc-phone-vcode-digit {
    flex: 1;
    height: 88rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    background: $bg-nestblock;
    border-radius: 12rpx;
    border: 2rpx solid $line-border;
    position: relative;
    font-size: $h1-font-size;
    font-weight: $font-weight-bold;
    color: $text-lv1;
    transition: all 0.2s ease;

    &--active {
      border-color: $theme-color;
      background: $bg-overlay;
    }
  }

  .mc-phone-vcode-hidden-input {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    opacity: 0;
    border: none;
    background: transparent;
    color: transparent;
    caret-color: transparent;
    cursor: pointer;
    z-index: 2;
  }

  .mc-phone-vcode-send-wrapper {
    margin-bottom: 40rpx;
  }

  .mc-phone-vcode-send-btn {
    width: 100%;
    height: 80rpx;
    line-height: 80rpx;
    font-size: 30rpx;
    background: $bg-btn;
    color: $text-btn;
    border: none;
    border-radius: 40rpx;
    cursor: pointer;

    &.disabled,
    &[disabled] {
      background: $bg-nestblock;
      color: $text-lv3;
      cursor: not-allowed;
    }
  }

  .mc-phone-vcode-footer {
    display: flex;
    gap: 24rpx;
  }

  .mc-phone-vcode-btn {
    flex: 1;
    height: 80rpx;
    line-height: 80rpx;
    font-size: 30rpx;
    font-weight: $font-weight-medium;
    border-radius: 40rpx;
    border: none;
    margin: 0;
    padding: 0;
    cursor: pointer;

    &::after {
      border: none;
    }

    &--cancel {
      background: $bg-nestblock;
      color: $text-lv2;
    }

    &--confirm {
      background: $bg-btn;
      color: $text-btn;

      &.disabled,
      &[disabled] {
        background: $bg-nestblock;
        color: $text-lv3;
        cursor: not-allowed;
      }
    }
  }
</style>

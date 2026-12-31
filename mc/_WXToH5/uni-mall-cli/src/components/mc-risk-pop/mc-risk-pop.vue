<template>
  <div>
    <!-- 图形验证码 / 京东滑块 -->
    <div v-if="isShow">
      <!-- 自研图形验证码(version1 / 支付宝降级) -->
      <div v-if="useOld">
        <div class="mcap-modal-mask"></div>
        <div class="mcap-modal">
          <div class="mcap-modal-header">
            <div class="mcap-modal-title">安全验证</div>
          </div>
          <div class="mcap-modal-body">
            <input type="text" v-model="graphicVcode" :disabled="isLoading" class="mcap-modal-input" placeholder="图形验证码" maxlength="20" />
            <div class="mcap-modal-graphic">
              <img v-if="graphicVcodeImg" :src="graphicVcodeImg" class="mcap-modal-graphic__img" alt="验证码" @click="getGraphicVcode" />
              <span class="uiconfont uicon-refresh" @click="getGraphicVcode"></span>
            </div>
          </div>
          <div class="mcap-modal-footer">
            <div class="mcap-footer-buttons">
              <button class="mcap-footer-button mcap-footer-button--default" @click="handleCancel" :disabled="isLoading">取消验证</button>
              <button class="mcap-footer-button" :class="graphicVcode === '' ? 'mcap-footer-button--disabled' : 'mcap-footer-button--primary'" :disabled="graphicVcode === ''" @click="handleConfirm"> 确认 </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 短信验证码(version3) -->
    <mc-phone-vcode ref="phoneVcode" />
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'
  import McPhoneVcode from '@/components/mc-phone-vcode/mc-phone-vcode.vue'
  import jdcaptcha from '@/libs/utils/extra_library/jdcaptcha'

  export default {
    name: 'McRiskPop',

    components: { McPhoneVcode },

    data() {
      return {
        bizType: '', // AI_TICKET, MEMBER, PARK
        appId: 0,
        sceneId: 0,
        versionScene: '', // register/passwordreset/changemobile/login/ai_ticket_submit/parkpay
        mobileScene: 0, // 老版业务场景: 注册1/重置密码2/修改手机3/登录4
        sessionId: '',
        ipAddress: '',
        userAgent: '',
        callbackOptions: null,
        useOld: false,
        graphicVcodeImg: '',
        graphicVcode: '',
        graphicVcodeKeyword: '',
        isLoading: false,
        loadPlugin: false,
        showLoading: false,
        isShow: false,
        riskMobile: '',
        sendCodeParams: {},
        verifyResultConfirmed: false,
        jcapInstance: null,
        _lastConfirm: 0,
      }
    },

    computed: {
      ...mapGetters(['mid']),
      // 支付宝小程序环境无法使用京东图形验证码,强制降级自研验证码
      isAlipayEnv() {
        let flag = false
        // #ifdef MP-ALIPAY
        flag = true
        // #endif
        return flag
      },
    },

    async mounted() {
      console.log('[mc-risk-pop] 组件已挂载')
      // #ifdef H5
      jdcaptcha.loadSdk()
      // #endif
      if (!this.userAgent) {
        this.userAgent = this.getUserAgent()
      }
    },

    beforeDestroy() {
      this.jcapInstance = null
    },

    methods: {
      // ==================== 通用工具 ====================

      getUserAgent() {
        // #ifdef H5
        return (typeof navigator !== 'undefined' && navigator.userAgent) || ''
        // #endif
        // #ifndef H5
        try {
          const res = uni.getSystemInfoSync()
          return `MiniProgram/${res.version} OS/${res.system} Model/${res.model} Language/${res.language}`
        } catch (e) {
          return ''
        }
        // #endif
      },

      getClientType() {
        return 'wxapp' // 先默认写死
      },

      getVerifyParms(verify = false) {
        const params = {
          ClientType: this.getClientType(),
          IP: this.ipAddress,
          UserAgent: this.userAgent,
        }
        if (verify) {
          return {
            ...params,
            AppId: this.appId,
            SceneId: this.sceneId,
            SessionId: this.sessionId,
          }
        }
        return params
      },

      // ==================== 接口:版本/sessionId/图形码 ====================

      /**
       * 获取验证码版本 1-自研 2-京东
       */
      getCaptchaVersion() {
        return new Promise((resolve, reject) => {
          const params = { MallID: this.mid, Scene: this.versionScene }
          let url = ''
          if (this.bizType === 'PARK') {
            url = 'api/park/vcode/GetCaptchaVersion'
          } else {
            url = 'api/user/GraphicVcode/GetCaptchaVersion'
          }
          this.$axios({ url, data: params })
            .then((res) => {
              if (res.m === 1 && res.d) resolve(res.d)
              else reject()
            })
            .catch(() => reject())
        })
      },

      getSessionId() {
        return new Promise((resolve, reject) => {
          const params = this.getVerifyParms()
          let url = ''
          if (this.bizType === 'AI_TICKET') {
            url = 'api/photobonus/ticket/risk/getSlideSessionId'
          } else if (this.bizType === 'MEMBER') {
            url = 'api/user/GraphicVcode/GetSlideSessionId'
          } else if (this.bizType === 'PARK') {
            url = 'api/park/vcode/GetSlideSessionId'
          }
          this.$axios({ url, data: params })
            .then((res) => {
              if (this.bizType === 'AI_TICKET') {
                if (res.m === 1 && res.d?.bizCode === 1 && res.d.data) {
                  resolve({ sessionId: res.d.data.sessionId, appId: res.d.data.appId, sceneId: res.d.data.sceneId })
                } else {
                  reject({})
                }
              } else if (res.m === 1 && res.d) {
                resolve({ sessionId: res.d.SessionId, appId: res.d.AppId, sceneId: res.d.SceneId })
              } else {
                reject({})
              }
            })
            .catch((res) => {
              if (res?.e) this.$common.showToast(res.e)
              reject({})
            })
        })
      },

      /**
       * 获取自研图形验证码
       */
      getGraphicVcode() {
        if (this.isLoading) return
        this.$axios({
          url: 'api/user/GraphicVcode/Get',
          data: { MallID: this.mid, Scene: this.mobileScene, Type: 2, Width: 60, Height: 30 },
        })
          .then((res) => {
            if (res.m === 1 && res.d) {
              this.graphicVcodeImg = res.d.Image || ''
              this.graphicVcodeKeyword = res.d.Keyword
            }
          })
          .catch((e) => {
            console.error('[mc-risk-pop] 获取图形验证码失败:', e)
          })
      },

      /**
       * 校验自研图形验证码
       */
      checkGraphicVcode() {
        return new Promise((resolve) => {
          this.$axios({
            url: 'api/user/GraphicVcode/CheckWeb',
            data: {
              MallID: this.mid,
              Scene: this.mobileScene,
              Type: 2,
              Keyword: this.graphicVcodeKeyword,
              VCode: this.graphicVcode,
            },
          })
            .then((res) => {
              if (res.m === 1) {
                resolve(true)
              } else {
                this.$common.showToast(res.e || '验证码校验失败')
                resolve(false)
              }
            })
            .catch(() => {
              this.$common.showToast('验证码校验失败')
              resolve(false)
            })
        })
      },

      // ==================== 京东云滑块(仅 H5) ====================

      async runJdcaptcha() {
        // #ifdef H5 || MP-WEIXIN
        await this.$nextTick()
        if (!window.captchaLoadJS) {
          this.useOld = true
          this.getGraphicVcode()
          return
        }
        this.jcapInstance = await jdcaptcha.runCaptcha({
          sessionId: this.sessionId,
          appId: this.appId,
          onSuccess: (data) => this.onSuccess(data),
          onFailure: (error) => this.onFailure(error),
          onCancel: () => this.onJcapCancel(),
        })
        if (!this.jcapInstance) {
          this.useOld = true
          this.getGraphicVcode()
        }
        // #endif
        // #ifndef H5
        // 非 H5 端不支持京东 Web SDK,降级自研验证码
        this.useOld = true
        this.getGraphicVcode()
        // #endif
      },

      onSuccess(data) {
        console.log('[mc-risk-pop] 京东验证成功:', data)
        this.verifyResultConfirmed = true
        const params = this.getVerifyParms(true)
        this.callbackOptions?.success?.({
          type: 'success',
          data: {
            version: 2,
            detail: {
              ip: this.ipAddress,
              verifySlideTokenCRequest: { VerifyToken: data?.vt || '', ...params },
            },
            loadPlugin: this.loadPlugin,
          },
        })
        this.close()
      },

      onFailure(error) {
        console.log('[mc-risk-pop] 京东验证失败:', error)
        if (error && error.code !== 16807) {
          this.callbackOptions?.fail?.({ type: 'fail', data: {} })
        }
      },

      onJcapCancel() {
        console.log('[mc-risk-pop] 京东验证取消')
        setTimeout(() => {
          if (!this.verifyResultConfirmed) {
            this.callbackOptions?.fail?.({ type: 'fail', data: {} })
          }
        }, 1500)
        this.close()
      },

      // ==================== 短信验证码(version3) ====================

      initSmsCode() {
        const phoneVcode = this.$refs.phoneVcode
        if (!phoneVcode) return
        phoneVcode.init({
          mobile: this.riskMobile,
          scene: this.versionScene,
          sendCodeParams: this.sendCodeParams || {},
          success: (res) => {
            console.log('[mc-risk-pop] 短信验证码验证成功:', res)
            this.callbackOptions?.success?.({
              type: 'success',
              data: {
                version: 3,
                detail: { VerifyCode: res.data.verifyCode },
              },
            })
          },
          fail: (res) => {
            console.log('[mc-risk-pop] 短信验证码操作失败:', res)
            this.callbackOptions?.fail?.({ type: 'fail', data: {} })
          },
        })
      },

      // ==================== 交互 ====================

      async handleConfirm() {
        const now = Date.now()
        if (now - this._lastConfirm < 500) return
        this._lastConfirm = now

        if (this.graphicVcode === '') return
        if (this.isLoading) return
        this.isLoading = true

        const isValid = await this.checkGraphicVcode()
        if (isValid) {
          this.callbackOptions?.success?.({
            type: 'success',
            data: {
              version: 1,
              detail: {
                ip: this.ipAddress,
                graphicVcode: this.graphicVcode,
                graphicVcodeKeyword: this.graphicVcodeKeyword,
              },
              loadPlugin: this.loadPlugin,
            },
          })
          this.close()
        } else {
          this.isLoading = false
        }
      },

      handleCancel() {
        if (this.isLoading) return
        this.close()
        this.callbackOptions?.fail?.({ type: 'fail', data: {} })
      },

      close() {
        this.isShow = false
        this.isLoading = false
      },

      // ==================== 初始化编排 ====================

      /**
       * @param {Object} options mobileScene/versionScene/bizType/riskCheckType/riskMobile/sendCodeParams/showLoading/success/fail
       */
      async init(options = {}) {
        const { mobileScene, versionScene, bizType, showLoading, riskCheckType, riskMobile, sendCodeParams } = options

        this.mobileScene = mobileScene || 1
        this.versionScene = versionScene
        this.showLoading = showLoading || false
        this.sendCodeParams = sendCodeParams || {}
        this.callbackOptions = options
        this.bizType = bizType
        this.verifyResultConfirmed = false
        this.graphicVcode = ''
        this.graphicVcodeImg = ''

        if (!this.ipAddress) this.ipAddress = await this.$common.getIP()
        if (!this.userAgent) this.userAgent = this.getUserAgent()

        // 指定短信验证码(version3)
        if (riskCheckType === 3) {
          this.riskMobile = riskMobile
          this.initSmsCode()
          return
        }

        this.isShow = true
        this.useOld = false

        // 支付宝环境无法使用京东图形验证码,强制降级自研验证码
        if (this.isAlipayEnv) {
          this.useOld = true
          this.loadPlugin = false
          this.getGraphicVcode()
          return
        }

        await this.initJdcaptcha()
      },

      /**
       * 版本探测 + 京东滑块初始化(最多重试3次)
       */
      async initJdcaptcha() {
        let sessionId = null
        let retryCount = 0
        let lastVersion = 0
        const maxRetries = 3

        while (retryCount < maxRetries) {
          try {
            const version = await this.getCaptchaVersion()
            lastVersion = version
            this.useOld = version === 1
            if (version === 1) {
              this.loadPlugin = false
              this.getGraphicVcode()
              break
            }
            const params = await this.getSessionId()
            if (params.sessionId) {
              sessionId = params.sessionId
              this.appId = params.appId
              this.sceneId = params.sceneId
            }
            if (sessionId) break
          } catch (e) {
            console.error('[mc-risk-pop] 获取sessionId失败,重试:', retryCount + 1, e)
          }
          retryCount++
        }

        if (!sessionId && retryCount >= maxRetries) {
          try {
            const finalVersion = await this.getCaptchaVersion()
            lastVersion = finalVersion
            this.useOld = finalVersion === 1
            if (finalVersion === 1) {
              this.loadPlugin = false
              this.getGraphicVcode()
            }
          } catch (e) {
            this.useOld = lastVersion === 1
            if (lastVersion === 1) this.getGraphicVcode()
          }
        } else if (sessionId) {
          this.sessionId = sessionId
          this.loadPlugin = true
          await this.runJdcaptcha()
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .mcap-modal-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 200;
    background: rgba(#000, 0.5);
  }

  .mcap-modal {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    max-width: 80%;
    width: 640rpx;
    border-radius: 24rpx;
    padding: 64rpx 48rpx 48rpx;
    background: $bg-overlay;
    z-index: 201;

    &-title {
      font-size: 34rpx;
      color: $text-lv1;
      text-align: center;
      font-weight: $font-weight-medium;
    }

    &-body {
      margin-top: 8rpx;
      margin-bottom: 40rpx;
      padding: 32rpx 0;
      display: flex;
      align-items: center;
      border-bottom: 2rpx solid $line-border;

      & input {
        flex: 1;
        min-width: 0;
        font-size: $h3-font-size;
        background: none;
        color: $text-lv1;
        border: none;
        outline: none;

        &::placeholder {
          color: $text-lv3;
        }
      }
    }

    &-graphic {
      display: flex;
      align-items: center;

      &__img {
        width: 146rpx;
        height: 64rpx;
        cursor: pointer;
      }

      .uiconfont {
        font-size: $h3-font-size;
        color: $text-lv3;
        margin-left: 15rpx;
        cursor: pointer;
      }
    }

    &-footer {
      .mcap-footer-buttons {
        display: flex;
        gap: 32rpx;
      }

      .mcap-footer-button {
        flex: 1;
        font-size: $h3-font-size;
        font-weight: $font-weight-medium;
        border-radius: 40rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        height: 80rpx;
        cursor: pointer;
        border: none;
        outline: none;
        transition: all 0.3s ease;

        &:disabled {
          cursor: not-allowed;
        }

        &--disabled {
          color: $text-lv1;
          background: $bg-nestblock;
          opacity: 0.7;
        }

        &--default {
          color: $text-lv1;
          background: $bg-nestblock;
        }

        &--primary {
          color: $text-btn;
          background: $bg-btn;
        }
      }
    }
  }
</style>

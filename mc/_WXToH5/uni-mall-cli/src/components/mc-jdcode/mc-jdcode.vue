<template>
  <div v-if="isShow">
    <!-- 遮罩层 -->
    <div v-if="useOld" class="mcap-modal-mask"></div>

    <!-- 老版本回退弹窗 -->
    <div v-if="useOld" class="mcap-modal">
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
          <button class="mcap-footer-button" :loading="isLoading" :class="graphicVcode === '' ? 'mcap-footer-button--disabled' : 'mcap-footer-button--primary'" :disabled="graphicVcode === ''" @click="handleConfirm"> 确认 </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'
  import jdcaptcha from '@/libs/utils/extra_library/jdcaptcha'

  export default {
    name: 'McJdcode',

    data() {
      return {
        appId: 0,
        sceneId: 0,
        versionScene: '', // 新版业务场景: register、passwordreset、changemobile、login
        mobileScene: 0, // 老版业务场景: 注册1、重置密码2、修改手机3、登录4
        isShow: false,
        useOld: false,
        graphicVcode: '',
        graphicVcodeImg: '',
        graphicVcodeKeyword: '',
        jcapInstance: null,
        failureRecords: [],
        sessionId: '',
        ipAddress: '',
        userAgent: '',
        callbackOptions: null,
        isLoading: false,
      }
    },

    computed: {
      ...mapGetters(['mid']),
    },

    async mounted() {
      console.log('[mc-jdcode] 组件已挂载')
      // 动态加载京东云验证码 SDK
      jdcaptcha.loadSdk()
    },

    beforeDestroy() {
      // 销毁京东云验证码实例
      if (this.jcapInstance) {
        this.jcapInstance = null
      }
    },

    methods: {
      /**
       * 获取验证码版本
       * 返回：1-自研图形验证码，2-京东图形验证码
       */
      getCaptchaVersion: function () {
        return new Promise(async (resolve, reject) => {
          try {
            const res = await this.$axios({
              url: `api/user/GraphicVcode/GetCaptchaVersion`,
              data: {
                MallID: this.mid,
                Scene: this.versionScene,
              },
            })
            if (res.m === 1 && res.d) {
              resolve(res.d)
            } else {
              reject()
            }
          } catch (e) {
            reject()
          }
        })
      },

      // 获取 UserAgent
      getUserAgent() {
        return navigator.userAgent || ''
      },

      // 获取 sessionId
      async getSessionId() {
        const params = this.getVerifyParms()

        try {
          const res = await this.$axios({
            url: `api/user/GraphicVcode/GetSlideSessionId`,
            data: params,
          })

          if (res.m === 1 && res.d) {
            return { sessionId: res.d.SessionId, appId: res.d.AppId, sceneId: res.d.SceneId }
          }
          return {}
        } catch (e) {
          console.error('[mc-jdcode] 获取sessionId失败:', e)
          throw e
        }
      },

      // 获取客户端类型
      getClientType() {
        return 'wxapp' // 先默认写死
      },

      // 获取验证参数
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
        } else {
          return params
        }
      },

      // 获取自研图形验证码
      async getGraphicVcode() {
        if (this.isLoading) return
        try {
          const res = await this.$axios({
            url: 'api/user/GraphicVcode/Get',
            data: {
              MallID: this.mid,
              Scene: this.mobileScene,
              Type: 2,
              Width: 60,
              Height: 30,
            },
          })
          if (res.m === 1 && res.d) {
            this.graphicVcodeImg = res.d.Image || ''
            this.graphicVcodeKeyword = res.d.Keyword
          }
        } catch (e) {
          console.error('[mc-jdcode] 获取图形验证码失败:', e)
        }
      },

      // 初始化京东云验证码
      async initJdcaptcha() {
        try {
          // 获取 sessionId
          let sId = null
          let retryCount = 0
          let lastVersion = 0
          const maxRetries = 3

          while (retryCount < maxRetries) {
            try {
              // 每次调用 getSessionId 之前先获取验证码版本
              const version = await this.getCaptchaVersion()
              lastVersion = version
              console.log('[mc-jdcode] 第', retryCount + 1, '次获取验证码版本:', version)

              // 根据版本设置是否使用旧版验证码
              this.useOld = version === 1

              // 如果是自研版本，直接获取图形验证码并结束
              if (version === 1) {
                this.getGraphicVcode()
                break
              }

              // 如果是京东版本，尝试获取 sessionId
              const params = await this.getSessionId()
              if (params.sessionId) {
                sId = params.sessionId
                // 暂存参数，用于回传校验
                this.appId = params.appId
                this.sceneId = params.sceneId
              }
              if (sId) {
                break
              }
            } catch (e) {
              console.error('[mc-jdcode] 获取sessionId失败，重试次数:', retryCount + 1, e)
            }
            retryCount++
          }

          // 如果3次都失败，触发回退逻辑
          if (!sId && retryCount >= maxRetries) {
            console.log('[mc-jdcode] 接口调用3次都失败，最后一次获取验证码版本')
            try {
              const finalVersion = await this.getCaptchaVersion()
              lastVersion = finalVersion
              this.useOld = finalVersion === 1
              console.log('[mc-jdcode] 最终使用验证码版本:', finalVersion)
              if (finalVersion === 1) {
                this.getGraphicVcode()
              }
            } catch (e) {
              console.error('[mc-jdcode] 获取最终验证码版本失败，使用默认版本:', e)
              this.useOld = lastVersion === 1
              if (lastVersion === 1) {
                this.getGraphicVcode()
              }
            }
          } else if (sId) {
            this.sessionId = sId
            // 等待 DOM 更新
            await this.$nextTick()
            // 通过公共模块获取全局共享实例并发起验证，避免多实例导致的 DOM 残留问题
            this.jcapInstance = await jdcaptcha.runCaptcha({
              sessionId: this.sessionId,
              appId: this.appId,
              onSuccess: (data) => {
                this.handleJdcaptchaSuccess(data)
              },
              onFailure: (error) => {
                this.handleJdcaptchaFail(error)
              },
              onCancel: () => {
                this.handleJdcaptchaClose()
              },
            })
          }
        } catch (e) {
          console.error('[mc-jdcode] 初始化京东云验证码失败:', e)
        }
      },

      // 京东云验证码成功回调
      handleJdcaptchaSuccess(data) {
        console.log('[mc-jdcode] 京东云验证码成功:', data)
        const params = this.getVerifyParms(true)

        this.callbackOptions?.success?.({
          type: 'success',
          data: {
            version: 2, // 京东
            detail: {
              VerifyToken: data.vt,
              ...params,
            },
          },
        })

        this.close()
      },

      // 京东云验证码失败回调
      handleJdcaptchaFail(error) {
        console.log('[mc-jdcode] 京东云验证码失败:', error)
        // 非验证码未通过的报错，都返回fail
        if (error?.code !== 16807) {
          this.callbackOptions?.success?.({
            type: 'fail',
            data: {},
          })
        }
      },

      // 京东云验证码关闭回调
      handleJdcaptchaClose() {
        console.log('[mc-jdcode] 京东云验证码关闭')
        this.callbackOptions?.success?.({
          type: 'fail',
          data: {},
        })
      },

      // 校验普通二维码
      async checkGraphicVcode() {
        try {
          const res = await this.$axios({
            url: `api/user/GraphicVcode/CheckWeb`,
            data: {
              MallID: this.mid,
              Scene: this.mobileScene,
              Type: 2,
              Keyword: this.graphicVcodeKeyword,
              VCode: this.graphicVcode,
            },
          })
          if (res.m === 1) {
            return true
          } else {
            this.$common?.showToast(res.e || '验证码校验失败')
            return false
          }
        } catch (e) {
          this.$common?.showToast('验证码校验失败')
          return false
        }
      },

      // 确认
      async handleConfirm() {
        if (this.graphicVcode === '') return
        if (this.isLoading) return
        this.isLoading = true

        // 校验图形验证码
        const isValid = await this.checkGraphicVcode()
        if (isValid) {
          this.callbackOptions?.success?.({
            type: 'success',
            data: {
              version: 1, // 自研
              detail: {
                graphicVcode: this.graphicVcode,
                graphicVcodeKeyword: this.graphicVcodeKeyword,
              },
            },
          })
          this.success()
        } else {
          this.error()
        }
      },

      // 取消
      handleCancel() {
        this.callbackOptions?.success?.({
          type: 'fail',
          data: {},
        })
        this.close()
      },

      // 遮罩点击
      handleMaskClick() {
        this.handleCancel()
      },

      // 关闭弹窗
      close() {
        this.isShow = false
      },

      success() {
        this.isShow = false
        if (this.isLoading) {
          this.isLoading = false
        }
      },

      error() {
        if (this.isLoading) {
          this.isLoading = false
        }
      },

      // 初始化验证码
      async init(options = {}) {
        const { mobileScene: mScene, versionScene: vScene } = options

        // 如果业务有传入使用业务的，没有传入就直接使用默认的
        this.mobileScene = mScene
        this.versionScene = vScene

        // 暂存相关回调配置
        this.callbackOptions = options

        // 显示弹窗
        this.isShow = true
        this.useOld = false
        this.graphicVcode = ''
        this.graphicVcodeImg = ''

        // 获取 IP 和 UserAgent
        if (!this.ipAddress) {
          this.ipAddress = await this.$common.getIP()
        }
        if (!this.userAgent) {
          this.userAgent = this.getUserAgent()
        }

        // 初始化插件
        await this.initJdcaptcha()
      },
    },
  }
</script>

<style lang="scss" scoped>
  /* 遮罩层 */
  .mcap-modal-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 200;
    background: rgba(#000, 0.5);
  }

  /* 弹窗 */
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

    // 弹窗头部
    &-header {
    }

    // 弹窗标题
    &-title {
      font-size: 34rpx;
      color: $text-lv1;
      text-align: center;
      font-weight: $font-weight-medium;
    }

    // 弹窗主体
    &-body {
      margin-top: 8rpx;
      margin-bottom: 40rpx;
      padding: 32rpx 0;
      display: flex;
      align-items: center;
      border-bottom: 2rpx solid $line-border;

      // 输入框
      & input {
        flex: 1;
        min-width: 0;
        font-size: $h2-font-size;
        background: none;
        color: $text-lv1;
        border: none;
        outline: none;

        &::placeholder {
          color: $text-lv3;
        }
      }
    }
    // 图形验证码区域
    &-graphic {
      display: flex;
      align-items: center;

      // 图形验证码图片
      &__img {
        width: 146rpx;
        height: 64rpx;
        cursor: pointer;
      }

      // 图标字体
      .uiconfont {
        font-size: $h3-font-size;
        color: $text-lv5;
        margin-left: 15rpx;
        cursor: pointer;
      }
    }

    // 弹窗底部
    &-footer {
      // 按钮组
      .mcap-footer-buttons {
        display: flex;
        gap: 32rpx;
      }

      // 按钮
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

        // 禁用状态
        &:disabled {
          cursor: not-allowed;
        }

        // 禁用按钮样式
        &--disabled {
          color: $text-lv1;
          background: $bg-nestblock;
          opacity: 0.7;
        }

        // 默认按钮样式
        &--default {
          color: $text-lv1;
          background: $bg-nestblock;
        }

        // 主要按钮样式
        &--primary {
          color: $text-btn;
          background: $bg-btn;
        }
      }
    }
  }
</style>

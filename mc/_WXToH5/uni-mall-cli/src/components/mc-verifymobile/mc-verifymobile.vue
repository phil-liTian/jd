<template>
  <view class="mc-verifymobile" v-if="show" @touchmove.stop.prevent="noop">
    <view class="vm-mask" @click="onMaskTap"></view>
    <view class="vm-dialog" @click.stop="noop">
      <view class="vm-title">验证手机号</view>
      <view class="vm-mobile">
        <text class="vm-mobile-label">当前手机号</text>
        <text class="vm-mobile-num">{{ mobileS }}</text>
      </view>
      <view class="vm-memo">{{ memo }}</view>
      <view class="vm-graphic" v-if="initConfig.isGraphicVcode && !isUserNewGraphic">
        <input class="vm-graphic-input" type="text" :value="graphicVcode" @input="getGraphicVCode" placeholder="图形验证码" placeholder-style="color:#ccc;" maxlength="4" />
        <view class="vm-graphic-pic">
          <image v-if="graphicVcodeImg" :src="graphicVcodeImg" class="vm-graphic-img" @click="getGraphicVcode"></image>
          <view v-else class="vm-graphic-placeholder" @click="getGraphicVcode">点击获取</view>
          <view class="uiconfont uicon-refresh vm-graphic-refresh" @click="getGraphicVcode"></view>
        </view>
      </view>
      <view class="vm-field">
        <input class="vm-input" type="number" placeholder="短信验证码" :value="phonecode" @input="inputCode" placeholder-style="color:#ccc;" />
        <view class="vm-codebtn" @click="getCode">
          <text v-if="isCountDown">{{ countNum }}S</text>
          <text v-else>获取验证码</text>
        </view>
      </view>
      <view class="vm-btns">
        <view class="vm-btn-cancel" @click="onCancel">取消</view>
        <view class="vm-btn-confirm" :class="{ disabled }" @click="onConfirm">{{ confirmText }}</view>
      </view>
    </view>
    <!-- 图形验证码插件（仅 H5 环境渲染） -->
    <mc-jdcode v-if="isUserNewGraphic" ref="verifyMcJdcodeRef"></mc-jdcode>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcJdcode from '@/components/mc-jdcode/mc-jdcode.vue'

  export default {
    name: 'McVerifymobile',
    components: {
      'mc-jdcode': mcJdcode,
    },
    data() {
      return {
        show: false,
        maskClosable: true,
        mobileS: '',
        memo: '若原手机号已停用，请联系商场工作人员进行处理',
        confirmText: '验证并导出',
        phonecode: '',
        disabled: true,
        isCountDown: false,
        countNum: 60,
        timer: null,
        // 图形验证码相关
        loadGraphicPlugin: false,
        graphicVCodeType: 1,
        graphicVcode: '',
        graphicVcodeImg: '',
        graphicVcodeKeyword: '',
        verifySlideTokenCRequest: {},
        isOpenVerify: false,
        // init 配置
        initConfig: {},
        successCb: null,
        failCb: null,
      }
    },
    computed: {
      ...mapGetters(['platform']),
      isUserNewGraphic() {
        return false // ['h5'].includes(this.platform)
      },
    },
    methods: {
      init(options) {
        options = options || {}
        // 保存本次调用配置
        this.initConfig = {
          mobile: options.mobile || '',
          isGraphicVcode: !!options.isGraphicVcode,
          smsType: options.smsType,
          scene: options.scene,
          mobileScene: options.mobileScene,
          versionScene: options.versionScene,
        }
        this.successCb = typeof options.success === 'function' ? options.success : null
        this.failCb = typeof options.fail === 'function' ? options.fail : null

        this.maskClosable = options.maskClosable !== false
        this.mobileS = options.mobileS || ''
        this.memo = options.memo || this.memo
        this.confirmText = options.confirmText || '验证并导出'
        // 重置输入态
        this.phonecode = ''
        this.disabled = true
        this.graphicVcode = ''
        this.graphicVcodeImg = ''
        this.graphicVcodeKeyword = ''
        this.verifySlideTokenCRequest = {}
        this.isCountDown = false
        this.countNum = 60
        this.show = true
        this.clearTimer()
        // 非 H5 环境：开启图形验证码时获取图形验证码图片
        if (this.initConfig.isGraphicVcode && !this.isUserNewGraphic) {
          this.getGraphicVcode()
        }
      },

      triggerVerifyGraphicVcode(callback) {
        if (this.isOpenVerify) return
        this.isOpenVerify = true
        const jdcode = this.$refs.verifyMcJdcodeRef
        if (!jdcode) {
          this.isOpenVerify = false
          return
        }
        jdcode.init({
          mobileScene: this.initConfig.mobileScene,
          versionScene: this.initConfig.versionScene,
          success: (e) => {
            const { type, data } = e
            const { version, detail, loadPlugin } = data
            if (type === 'success') {
              if (version === 1) {
                this.loadGraphicPlugin = loadPlugin
                this.graphicVCodeType = version
                this.graphicVcode = detail.graphicVcode
                this.graphicVcodeKeyword = detail.graphicVcodeKeyword
                this.verifySlideTokenCRequest = {}
              } else if (version === 2) {
                this.loadGraphicPlugin = loadPlugin
                this.graphicVCodeType = version
                this.verifySlideTokenCRequest = detail
              }
              typeof callback === 'function' && callback()
            }
            this.isOpenVerify = false
          },
        })
      },

      getVerifyGraphicParams() {
        let extraParams = {}
        if (this.initConfig.isGraphicVcode) {
          if (this.graphicVCodeType === 1) {
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              GraphicType: 2,
              Keyword: this.graphicVcodeKeyword,
              GraphicVCode: this.graphicVcode,
            }
          } else if (this.graphicVCodeType === 2) {
            extraParams = {
              GraphicVCodeType: this.graphicVCodeType,
              VerifySlideTokenCRequest: this.verifySlideTokenCRequest,
            }
          }
        }
        return extraParams
      },

      // 获取图形验证码图片（非 H5 环境）
      async getGraphicVcode() {
        const res = await this.$axios({
          url: 'api/user/GraphicVcode/Get',
          data: {
            MallID: this.$store.getters.mid,
            Scene: this.initConfig.scene,
            Type: 2,
            Width: 60,
            Height: 30,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.graphicVcodeImg = res.d.Image || ''
          this.graphicVcodeKeyword = res.d.Keyword
        }
      },

      // 刷新图形验证码（非 H5 环境）
      refreshGraphicVcode() {
        this.graphicVcode = ''
        this.getGraphicVcode()
      },

      // 记录用户输入的图形验证码
      getGraphicVCode(e) {
        this.graphicVcode = e.detail.value
      },

      async sendMessage() {
        const extraParams = this.getVerifyGraphicParams()
        const postData = {
          Mobile: this.initConfig.mobile || '',
          MallID: this.$store.getters.mid,
          SMSType: this.initConfig.smsType,
          Scene: this.initConfig.scene,
          ...extraParams,
        }
        try {
          const res = await this.$axios({
            url: this.$common.formatSlideRequestUrl('api/user/User/GetCode', this.isUserNewGraphic),
            data: postData,
          })
          if (res.m === 1) {
            this.startCountdown()
            this.$common.showToast('验证码发送成功')
          } else {
            this.$common.showToast(res && res.e ? res.e : '验证码发送失败')
          }
        } catch (err) {
          this.$common.showToast('验证码发送失败')
        }
      },

      getCode() {
        if (this.isCountDown) return
        if (this.initConfig.isGraphicVcode) {
          if (this.isUserNewGraphic) {
            // H5 环境：走京东验证码插件
            this.triggerVerifyGraphicVcode(() => {
              this.sendMessage()
            })
          } else {
            // 非 H5 环境：校验普通图形验证码输入
            if (!this.graphicVcode) {
              this.$common.showToast('请输入正确的图形验证码')
              return
            }
            this.sendMessage()
          }
        } else {
          this.sendMessage()
        }
      },

      startCountdown() {
        this.clearTimer()
        let countNum = 60
        this.isCountDown = true
        this.countNum = countNum
        this.timer = setInterval(() => {
          countNum--
          this.countNum = countNum
          if (countNum <= 0) {
            this.clearTimer()
            this.isCountDown = false
            this.countNum = 60
          }
        }, 1000)
      },

      clearTimer() {
        if (this.timer) {
          clearInterval(this.timer)
          this.timer = null
        }
      },

      inputCode(e) {
        this.phonecode = e.detail.value
        this.disabled = this.$common.isNullOrEmpty(this.phonecode)
      },

      onCancel() {
        this.close('cancel')
      },

      onMaskTap() {
        if (!this.maskClosable) return
        this.close('close')
      },

      onConfirm() {
        if (this.disabled) return
        if (this.$common.isNullOrEmpty(this.phonecode)) {
          this.$common.showToast('请输入正确的验证码')
          return
        }
        const vcode = this.phonecode
        const cb = this.successCb
        this.hide()
        typeof cb === 'function' && cb({ vcode })
      },

      // 关闭弹窗（点击遮罩/取消），type: 'cancel' | 'close'
      close(type) {
        const cb = this.failCb
        this.hide()
        typeof cb === 'function' && cb({ type: type || 'close' })
      },

      hide() {
        this.clearTimer()
        this.show = false
        this.isCountDown = false
        this.countNum = 60
      },

      noop() {},
    },
  }
</script>

<style lang="scss" scoped>
  .mc-verifymobile {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    z-index: 100;
    display: flex;
    align-items: center;
    justify-content: center;

    .vm-mask {
      position: fixed;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: rgba(#000, 0.5);
    }

    .vm-dialog {
      position: relative;
      width: 600rpx;
      padding: 48rpx 40rpx 40rpx;
      background: $bg-overlay;
      border-radius: 24rpx;
      z-index: 1;

      .vm-title {
        font-size: $h2-font-size;
        font-weight: $font-weight-bold;
        color: $text-lv1;
        text-align: center;
      }

      .vm-mobile {
        display: flex;
        align-items: center;
        justify-content: center;
        margin-top: 24rpx;

        &-label {
          font-size: $h4-font-size;
          color: $text-lv2;
        }

        &-num {
          font-size: $h3-font-size;
          color: $text-lv1;
          font-weight: $font-weight-medium;
          margin-left: 16rpx;
        }
      }

      .vm-memo {
        font-size: $font-size-base;
        color: $text-lv2;
        text-align: center;
        margin-top: 12rpx;
        line-height: 1.5;
      }

      .vm-graphic {
        display: flex;
        align-items: center;
        margin-top: 24rpx;
        border-bottom: 1rpx solid $line-border;
        padding-bottom: 16rpx;

        &-input {
          flex: 1;
          font-size: $h3-font-size;
          color: $text-lv1;
          height: 60rpx;
        }

        &-pic {
          display: flex;
          align-items: center;
          margin-left: 16rpx;
        }

        &-img {
          width: 120rpx;
          height: 60rpx;
        }

        &-placeholder {
          width: 120rpx;
          height: 60rpx;
          font-size: $font-size-base;
          color: $text-lv3;
          display: flex;
          align-items: center;
          justify-content: center;
        }

        &-refresh {
          font-size: $h3-font-size;
          color: $text-lv3;
          margin-left: 6rpx;
          display: inline-block;
          cursor: pointer;
        }
      }

      .vm-field {
        display: flex;
        align-items: center;
        margin-top: 32rpx;
        border-bottom: 2rpx solid $line-border;
        padding-bottom: 16rpx;

        .vm-input {
          flex: 1;
          font-size: $h3-font-size;
          color: $text-lv1;
          height: 60rpx;
        }

        .vm-codebtn {
          font-size: $h4-font-size;
          color: $theme-color;
          white-space: nowrap;
          padding-left: 16rpx;
        }
      }

      .vm-btns {
        display: flex;
        margin-top: 40rpx;
        gap: 24rpx;

        .vm-btn-cancel,
        .vm-btn-confirm {
          flex: 1;
          height: 80rpx;
          line-height: 80rpx;
          text-align: center;
          font-size: 30rpx;
          border-radius: 44rpx;
        }

        .vm-btn-cancel {
          color: $text-lv4;
          border: 2rpx solid $line-border;
        }

        .vm-btn-confirm {
          color: $text-btn;
          background: $bg-btn;

          &.disabled {
            color: $text-btn-disabled;
            background: $bg-btn-disabled;
          }
        }
      }
    }
  }
</style>

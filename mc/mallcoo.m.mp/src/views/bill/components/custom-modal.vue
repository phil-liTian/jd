<template>
  <div v-if="isShow" @touchmove.stop.prevent>
    <!-- mask -->
    <div :class="'mc-modal-mask animated ' + (isShowInner ? 'fadeIn' : 'fadeOut')" @touchmove.stop.prevent @click.stop="handleClickMask"></div>

    <!-- modal -->
    <div :class="'mc-modal animated ' + (isShowInner ? 'fadeIn' : 'fadeOut')">
      <div class="mc-modal-dialog">
        <div class="mc-modal-content">
          <!-- header -->
          <div class="mc-modal-header" v-if="defaultOptions.title !== '' || defaultOptions.showCloseBtn" @touchmove.stop.prevent>
            <div class="mc-modal-title">
              {{ defaultOptions.title !== "" ? defaultOptions.title : "" }}
            </div>
            <div class="mc-modal-closebtn" v-if="defaultOptions.showCloseBtn" @click="hideModal"></div>
          </div>
          <!-- header -->

          <!-- body -->
          <div class="mc-modal-body" :disable-scroll="defaultOptions.disableScroll">
            <div class="mc-modal-default-text" v-if="defaultOptions.content !== ''">
              {{ defaultOptions.content }}
            </div>
            <template v-else>
              <slot></slot>
            </template>
          </div>
          <!-- body -->

          <!-- footer -->
          <div
            v-if="defaultOptions.showCancel || defaultOptions.showConfirm"
            :class="
              'mc-modal-footer ' +
                (defaultOptions.showCancel && defaultOptions.showConfirm ? 'df-isb' : 'df-ic') +
                (!defaultOptions.showCancel || !defaultOptions.showConfirm ? ' mc-modal-footer--only' : '')
            "
            disable-scroll="true"
          >
            <button
              v-if="defaultOptions.showCancel"
              @click.stop="handleCancel"
              class="mc-modal-btn mc-modal-btn--cancel"
              :class="{
                'mc-modal-btn--disabled': defaultOptions.countDownButton === 'cancel' && defaultOptions.countDown,
              }"
              :style="'color:' + defaultOptions.cancelColor"
              hover-class="none"
            >
              {{ defaultOptions.cancelText }}
              {{ defaultOptions.countDownButton === "cancel" && defaultOptions.countDown ? "(" + defaultOptions.countDown + "s)" : "" }}
            </button>
            <button
              v-if="defaultOptions.showConfirm"
              @click.stop="handleConfirm"
              class="mc-modal-btn mc-modal-btn--confirm"
              :class="{
                'mc-modal-btn--disabled': defaultOptions.countDownButton === 'confirm' && defaultOptions.countDown,
              }"
              :style="'color:' + defaultOptions.confirmColor"
              hover-class="none"
            >
              {{ defaultOptions.confirmText }}
              {{ defaultOptions.countDownButton === "confirm" && defaultOptions.countDown ? "(" + defaultOptions.countDown + "s)" : "" }}
            </button>
          </div>
          <!-- footer -->
        </div>
      </div>
    </div>
  </div>
</template>

<script>
// 弹窗默认配置
const modalOptions = {
  title: "", // 标题
  content: "", // 内容
  maskClose: false, // 点击蒙层是否关闭弹窗
  showCloseBtn: false, // 是否显示右上角叉号
  showCancel: true, // 是否显示取消按钮
  showConfirm: true, // 是否显示确定按钮
  cancelText: "取消", // 取消按钮文案
  confirmText: "确定", // 确定按钮文案
  cancelColor: "#444444", // 取消按钮字体颜色
  confirmColor: "#ffffff", // 确定按钮字体颜色
  cancelAutoClose: true, // 点击取消按钮是否自动关闭弹窗
  confirmAutoClose: true, // 点击确定按钮是否自动关闭弹窗
  disableScroll: true, // 主体内容部分是否禁止拖动
  countDownButton: "", // 使用倒计时的按钮
  countDown: 0, // 倒计时时间
  success: () => {}, // 点击回调事件
}
export default {
  data() {
    return {
      isShow: false,
      isShowInner: false,
      defaultOptions: { ...modalOptions },
      timer: null,
    }
  },
  beforeDestroy() {
    this.destroyCountDown()
  },
  methods: {
    destroyCountDown() {
      if (this.timer) {
        clearInterval(this.timer)
        this.timer = null
      }
    },
    handleCountDowm() {
      this.timer = setInterval(() => {
        this.defaultOptions.countDown -= 1
        if (this.defaultOptions.countDown === 0) {
          this.destroyCountDown()
        }
      }, 1000)
    },
    showModal(options) {
      this.defaultOptions = { ...this.defaultOptions, ...options }
      this.isShow = true
      this.isShowInner = true
      if (this.defaultOptions.countDownButton) {
        this.handleCountDowm()
      }
    },
    hideModal() {
      this.isShowInner = false
      this.isShow = false
      this.getDefaultOptions()
      this.destroyCountDown()
    },
    handleConfirm() {
      if (this.defaultOptions.countDownButton === "confirm" && this.defaultOptions.countDown !== 0) return
      this.defaultOptions.success({ confirm: true, cancel: false })
      if (this.defaultOptions.confirmAutoClose) {
        this.hideModal()
      }
    },
    handleCancel() {
      if (this.defaultOptions.countDownButton === "cancel" && this.defaultOptions.countDown !== 0) return
      this.defaultOptions.success({ confirm: false, cancel: true })
      if (this.defaultOptions.cancelAutoClose) {
        this.hideModal()
      }
    },
    handleClickMask() {
      if (this.defaultOptions.maskClose) {
        this.hideModal()
      }
    },
    getDefaultOptions() {
      this.defaultOptions = { ...modalOptions }
    },
  },
}
</script>

<style lang="scss" scoped>
@mixin flexform() {
  display: flex;
  align-items: center;
  justify-content: center;
}

.mc-modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 1002;
  animation-duration: 300ms;
  @include flexform();
}

.mc-modal-mask {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 1001;
  animation-duration: 300ms;
  background-color: rgba(#000, 0.4);
}

.mc-modal-dialog {
  width: 295px;
  padding: 0 0 24px;
  background-color: #fff;
  border-radius: 8px;
  .mc-modal-header {
    position: relative;
    padding-top: 32px;
    .mc-modal-title {
      font-size: 18px;
      font-weight: 600;
      color: #444;
      text-align: center;
      line-height: 18px;
    }
    .mc-modal-closebtn {
      position: absolute;
      right: 15px;
      top: 29px;
      transform: rotate(45deg);
      width: 20px;
      height: 20px;
      &:before,
      &:after {
        content: "";
        display: inline-block;
        width: 20px;
        height: 2px;
        border-radius: 5px;
        background: #000;
        font-weight: bold;
      }
      &:after {
        transform: rotate(90deg);
        margin-left: -20px;
      }
    }
  }

  .mc-modal-body {
    .mc-modal-default-text {
      font-size: 16px;
      color: #666;
      text-align: center;
      word-break: break-all;
      padding: 32px 16px;
    }
  }

  .mc-modal-footer {
    @include flexform();
    padding: 0 16px;
    .mc-modal-btn {
      @include flexform();
      width: 126px;
      height: 40px;
      font-size: 16px;
      border-radius: 20px;
      outline: none;
      & + .mc-modal-btn {
        margin-left: 12px;
      }
      &--confirm {
        background: $bg_blue;
        color: #fff;
      }
      &--cancel {
        background: #f8f8f8;
        color: #444;
        border: 1px solid rgba(#555, 0.1);
      }
      &--disabled {
        opacity: 0.6;
      }
    }
    &---only {
      .mc-modal-btn {
        width: 160px;
      }
    }
  }
}
</style>

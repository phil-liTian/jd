<template>
  <view v-if="isShow" @touchmove.stop.prevent="preventTouchMove" :disable-scroll="defaultOptions.disableScroll" :class="defaultOptions.modalClass">
    <!-- mask -->
    <view :class="'mc-modal-mask animated ' + (isShowInner ? 'fadeIn' : 'fadeOut')" @click.stop="handleClickMask"></view>

    <!-- modal -->
    <view :class="'mc-modal animated ' + (isShowInner ? 'fadeIn' : 'fadeOut')">
      <view class="mc-modal-dialog">
        <view class="mc-modal-content">
          <!-- header -->
          <view class="mc-modal-header" :style="defaultOptions.content !== '' ? 'padding-bottom:0' : ''" v-if="defaultOptions.title !== '' || defaultOptions.showCloseBtn" disable-scroll="true">
            <view class="mc-modal-title">
              {{ defaultOptions.title !== '' ? defaultOptions.title : '' }}
            </view>
            <view class="mc-modal-closebtn" v-if="defaultOptions.showCloseBtn" @click="hideModal"></view>
          </view>
          <!-- header -->

          <!-- body -->
          <view class="mc-modal-body">
            <view class="mc-modal-default-text" v-if="defaultOptions.content !== ''">
              <template v-if="defaultOptions.useRichText">
                <mc-richtext :text="defaultOptions.content"></mc-richtext>
              </template>
              <template v-else>{{ defaultOptions.content }}</template>
            </view>
            <template v-else>
              <slot></slot>
            </template>
          </view>
          <!-- body -->

          <!-- footer -->
          <view
            v-if="defaultOptions.showCancel || defaultOptions.showConfirm"
            :class="'mc-modal-footer ' + (defaultOptions.showCancel && defaultOptions.showConfirm ? 'df-isb' : 'df-ic') + (!defaultOptions.showCancel || !defaultOptions.showConfirm ? ' mc-modal-footer--only' : '')"
            disable-scroll="true"
          >
            <button v-if="defaultOptions.showCancel" @click.stop="handleCancel" class="mc-modal-btn mc-modal-btn--cancel" :style="'color:' + defaultOptions.cancelColor" hover-class="none">{{ defaultOptions.cancelText }}</button>
            <button v-if="defaultOptions.showConfirm" @click.stop="handleConfirm" class="mc-modal-btn mc-modal-btn--confirm" :style="'color:' + defaultOptions.confirmColor" hover-class="none">{{ defaultOptions.confirmText }}</button>
          </view>
          <!-- footer -->
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcRichtext from '@/components/mc-richtext/mc-richtext'
  // 弹窗默认配置
  const modalOptions = {
    title: '', // 标题
    content: '', // 内容
    maskClose: false, // 点击蒙层是否关闭弹窗
    showCloseBtn: false, // 是否显示右上角叉号
    showCancel: true, // 是否显示取消按钮
    showConfirm: true, // 是否显示确定按钮
    cancelText: '取消', // 取消按钮文案
    confirmText: '确定', // 确定按钮文案
    cancelColor: '#444444', // 取消按钮字体颜色
    confirmColor: '#ffffff', // 确定按钮字体颜色
    cancelAutoClose: true, // 点击取消按钮是否自动关闭弹窗
    confirmAutoClose: true, // 点击确定按钮是否自动关闭弹窗
    disableScroll: true, // 主体内容部分是否禁止拖动, 如果外部有slot里有scroll-view的场景，在支付宝环境设置了高度，需要滚动，可将此变量设置为false
    useRichText: false, // 使用富文本渲染
    modalClass: '',
    success: () => {}, // 点击回调事件
  }

  export default {
    components: {
      mcRichtext,
    },
    data() {
      return {
        isShow: false,
        isShowInner: false,
        defaultOptions: { ...modalOptions },
      }
    },
    methods: {
      showModal(options) {
        this.defaultOptions = { ...this.defaultOptions, ...options }
        this.isShow = true
        this.isShowInner = true
      },
      hideModal() {
        this.isShowInner = false
        this.isShow = false
        this.getDefaultOptions()
      },
      handleConfirm() {
        this.defaultOptions.success({ confirm: true, cancel: false })
        if (this.defaultOptions.confirmAutoClose) {
          this.hideModal()
        }
      },
      handleCancel() {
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
    width: 590rpx;
    padding: 0 0 48rpx;
    background-color: $block-bg-white;
    border-radius: 16rpx;
    .mc-modal-header {
      position: relative;
      padding: 64rpx 0;
      .mc-modal-title {
        font-size: $h2-font-size;
        font-weight: 600;
        color: $level1-font-color;
        text-align: center;
        line-height: 36rpx;
      }
      .mc-modal-closebtn {
        position: absolute;
        right: 30rpx;
        top: 58rpx;
        transform: rotate(45deg);
        width: 40rpx;
        height: 40rpx;
        &:before,
        &:after {
          content: '';
          display: inline-block;
          width: 40rpx;
          height: 4rpx;
          border-radius: 10rpx;
          background: $black;
          font-weight: bold;
        }
        &:after {
          transform: rotate(90deg);
          margin-left: -40rpx;
        }
      }
    }

    .mc-modal-body {
      .mc-modal-default-text {
        font-size: $h3-font-size;
        color: $gray-400;
        text-align: center;
        word-break: break-all;
        padding: 64rpx $padlr_normal;
      }
    }

    .mc-modal-footer {
      @include flexform();
      padding: 0 32rpx;
      .mc-modal-btn {
        @include flexform();
        width: 252rpx;
        height: 80rpx;
        font-size: 32rpx;
        border-radius: 40rpx;
        outline: none;
        & + .mc-modal-btn {
          margin-left: 24rpx;
        }
        &--confirm {
          background: $btn-bg;
          color: $white;
        }
        &--cancel {
          background: #f8f8f8;
          color: $level1-font-color;
          border: 1rpx solid rgba(#555, 0.1);
        }
      }
      &--only {
        .mc-modal-btn {
          min-width: 320rpx;
          padding: 0 32rpx;
        }
      }
    }
  }
</style>

<template>
  <view class="modal" disable-scroll="true" v-if="isShow">
    <!--
      标准弹框（标题 内容 按钮）
      内容只能是一行文案 modalType==normal
      内容只自定义 modalType==customCon
    -->
    <view class="modal-dialog" v-if="modalType == 'normal' || modalType == 'customCon'">
      <view class="modal-title" v-if="isShowTitle">{{ title }}</view>
      <view class="modal-close" @tap="maskCancel" v-if="isShowCloseIco"></view>
      <view class="modal-content" v-if="modalType == 'normal'"> {{ content }} </view>
      <template v-else>
        <slot></slot>
      </template>

      <!--按钮-->
      <template v-if="hasBtn">
        <!--两个按钮-->
        <template v-if="btnType == 1">
          <view class="modal-btns df-isb">
            <view class="modal-btn modal-btn-cancel" @tap.stop="btnCancel">{{ cancelText }}</view>
            <view class="modal-btn modal-btn-confirm" @tap.stop="btnConfirm">{{
              confirmText
            }}</view>
          </view>
        </template>
        <!--一个高亮按钮-->
        <template v-if="btnType == 2">
          <view class="modal-btns modal-btn-only">
            <view class="modal-btn modal-btn-confirm" @tap.stop="btnConfirm">{{
              confirmText
            }}</view>
          </view>
        </template>
        <!--一个灰色线框按钮-->
        <template v-if="btnType == 3">
          <view class="modal-btns modal-btn-only">
            <view class="modal-btn modal-btn-cancel" @tap.stop="btnCancel">{{ cancelText }}</view>
          </view>
        </template>
      </template>
    </view>

    <view class="modal-dialog--quan1" v-else-if='modalType == "customQuan1"'>
      <view class='modal-title--quan fontBold' v-if='isShowTitle'>{{title}}</view>
      <slot></slot>
      <block v-if="hasBtn">
        <view class="modal-btns--quan">
          <view class='modal-btn--quan modal-btn-confirm1 font16' @tap.stop='btnConfirm'>
            {{confirmText}}
          </view>
        </view>
      </block>
    </view>

    <!--遮罩-->
    <view class="mask" @tap="maskCancel" @touchmove.stop.prevent="preventTouchMove"></view>
  </view>
</template>

<script>
  export default {
    data() {
      return {}
    },

    components: {},
    props: {
      //是否显示弹框
      isShow: {
        type: Boolean,
        default: false,
      },
      //是否显示关闭按钮
      isShowCloseIco: {
        type: Boolean,
        default: false,
      },
      //弹框类型
      modalType: {
        type: String,
        default: 'normal',
      },
      //按钮类型  默认是2个
      btnType: {
        type: String,
        default: '1',
      },
      //是否显示标题
      isShowTitle: {
        type: Boolean,
        default: true,
      },
      //标题内容
      title: {
        type: String,
        default: '提示',
      },
      //弹框内容
      content: {
        type: String,
        default: '',
      },
      //是否显示按钮
      hasBtn: {
        type: Boolean,
        default: true,
      },
      //是否点击蒙屏取消
      isShowMaskCancel: {
        type: Boolean,
        default: true,
      },
      //取消文案
      cancelText: {
        type: String,
        default: '取消',
      },
      //确定文案
      confirmText: {
        type: String,
        default: '确定',
      },
    },
    options: {
      multipleSlots: true,
    },
    methods: {
      btnCancel(e) {
        this.$emit('cancelCallBack')
        this.$emit('update:isShow', false)
      },

      btnConfirm(e) {
        this.$emit('confirmCallBack')
        this.$emit('update:isShow', false)
      },

      maskCancel() {
        if (this.isShowMaskCancel) {
          this.$emit('update:isShow', false)
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .df-ic {
    display: flex;
    justify-content: center;
    align-items: center;
  }

  .df-isb {
    display: flex;
    justify-content: space-between;
  }

  .modal {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 9000;
  }
  .mask {
    width: 100%;
    height: 100%;
    height: 100vh;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    background-color: rgba(0, 0, 0, 0.4);
    display: block;
  }

  .modal-dialog--quan1 {
    width: 600rpx;
    background-color: #fff;
    border-radius: 16rpx;
    box-sizing: border-box;
    z-index: 3000;
    height: 60%; 

    .modal-btns--quan {
      padding: 32rpx 0 50rpx;
      text-align: center;
    }

    .modal-btn--quan {
      display: inline-block;
      border-radius: 40rpx;
      text-align: center;
      width: 252rpx;
      height: 80rpx;
      line-height: 80rpx;
    }

    .modal-btn-confirm1 {
      background: #f9f9f9;
      color: #333333;
      border: 2rpx solid rgba(5, 5, 5, 0.1);
      border-radius: 40rpx;
    }
  }

  .modal-dialog {
    width: 590rpx;
    background-color: $block-bg-white;
    border-radius: 16rpx;
    padding-top: 32rpx;
    padding-bottom: 48rpx;
    box-sizing: border-box;
    z-index: 10000;
    position: relative;
    .modal-title {
      font-size: $h2-font-size;
      font-weight: $font-weight-bold;
      color: $level1-font-color;
      text-align: center;
      line-height: 36rpx;
      margin: 32rpx 0 48rpx;
      padding: 0 $padlr_normal;
    }
    .modal-close {
      position: absolute;
      right: 30rpx;
      top: 40rpx;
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
      }
      &:after {
        transform: rotate(90deg);
        margin-left: -40rpx;
      }
    }

    .modal-content {
      font-size: $h3-font-size;
      text-align: center;
      color: $gray-400;
      padding: 0 $padlr_normal;
    }

    .modal-btns {
      margin-top: 64rpx;
      padding: 0 36rpx;
      .modal-btn {
        border-radius: 40rpx;
        text-align: center;
        flex: 1;
        line-height: 80rpx;
        font-size: $h3-font-size;
        margin: 0 15rpx;
        &.modal-btn-confirm {
          background: $btn-bg;
          color: $white;
        }

        &.modal-btn-cancel {
          background: #f8f8f8;
          color: $level1-font-color;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
        }
      }
    }
    .modal-btn-only {
      .modal-btn {
        width: 320rpx;
        margin: 0 auto;
      }
    }
  }
</style>

<template>
  <div v-if="isShow">
    <div class="mask" @click="hide" @touchmove.stop.prevent="stopPageScroll"></div>
    <div class="dialog dialog__in" :style="dialogContent.height">
      <div class="dialog__header">
        <div class="title">{{ dialogContent.title }}</div>
        <div class="desc" v-if="!!dialogContent.subTit">{{ dialogContent.subTit }}</div>
      </div>
      <div class="dialog__body">
        <slot></slot>
      </div>
      <div>
        <div class="bottom-btns">
          <button class="bottom-btn bottom-btn--default font16 marr10" v-if="dialogContent.showCancel" @click="handleCancel">
            取消
          </button>
          <button class="bottom-btn font16" @click="handleConfirm">
            {{ dialogContent.comfirmText }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    isShow: {
      type: Boolean,
      default: false,
    },
    dialogContent: {
      type: Object,
      default: {
        title: '',
        subTit: '',
        showCancel: true,
        comfirmText: '确定',
        height: 'height:50%',
      },
    },
  },
  name: 'Loading',
  data() {
    return {}
  },

  methods: {
    hide() {
      this.$emit('cancle')
    },
    stopPageScroll() {},
    handleCancel() {
      this.$emit('cancle')
    },
    handleConfirm() {
      setTimeout(() => {
        this.$emit('confirm')
      }, 300)
    },
  },
}
</script>

<style lang="scss">
@import '~@/assets/advertisement/css/_variables';

.dialog {
  position: fixed;
  bottom: 0;
  left: 0;
  width: 100%;
  z-index: 100;
  background: $bg_white;
  border-radius: 12px 12px 0 0;
  overflow: hidden;
  height: 60%;
  transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &__in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
  &__header {
    padding: 10px 16px;
    text-align: center;
    .title {
      font-size: 16px;
      color: #444;
      font-weight: $font-weight-medium;
    }
    .desc {
      font-size: 12px;
      color: #909399;
      margin-top: 5px;
    }
  }
  &__body {
    max-height: 68vh;
    -webkit-overflow-scrolling: touch;
    padding: 0 16px 16px;
    padding-bottom: 100px;
    overflow: scroll;
  }
  .bottom-btns {
    display: flex;
    align-items: center;
    padding: 8px $padlr_normal;
    background: $bg_white;
    position: fixed;
    bottom: 0;
    .bottom-btn {
      flex: 1;
      &--disabled {
        background: #ddd;
      }
      &--default {
        background: #ebeef5;
        color: #606266;
      }
    }
    @include iphoneX {
      padding-bottom: 20px !important;
    }
  }
}
</style>

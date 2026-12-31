<template>
  <div v-if="isShow">
    <div class="yod-pop-mask" @touchmove.stop.prevent></div>
    <div class="yod-pop-modal">
      <div class="yod-pop-header">
        <div class="yod-pop-title">{{ title }}</div>
        <div class="yod-pop-closebtn" @click="handleClick('close')">
          <svg-icon iconClass="close" className="icon-close"></svg-icon>
        </div>
      </div>
      <div class="yod-pop-body">
        <slot></slot>
      </div>
      <div class="yod-pop-footer">
        <div class="yod-pop-btns">
          <button class="yod-pop-btn yod-pop-btn--cancel" @click="handleClick('cancel')">取消</button>
          <button class="yod-pop-btn yod-pop-btn--confirm" @click="handleClick('confirm')">确定</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    title: {
      type: String,
      default: '',
    },
    isShow: {
      type: Boolean,
      default: false,
    },
  },
  methods: {
    handleClose(e) {
      this.$emit('modalclick', { type: e })
    },
    handleClick(e) {
      this.$emit('modalclick', { type: e })
    },
  },
}
</script>

<style>
body.body-fixed {
  position: fixed;
}
</style>
<style lang="scss" scoped>
.yod-pop-mask {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(#000, 0.5);
  z-index: 1000;
}
.yod-pop-modal {
  position: fixed;
  width: 95%;
  max-width: 375px;
  left: 50%;
  top: 50%;
  transform: translate(-50%, -50%);
  border-radius: 8px;
  background: #fff;
  z-index: 1001;
}

.yod-pop-header {
  position: relative;
  padding: 16px 12px;
  .yod-pop-title {
    font-weight: bold;
    line-height: 1.5;
    font-size: 16px;
    color: rgba(47, 53, 66, 0.85);
  }
  .yod-pop-closebtn {
    position: absolute;
    top: 16px;
    right: 10px;
    font-size: 20px;
    color: #c3c3c3;
    cursor: pointer;
  }
}
.yod-pop-body {
  padding: 0 12px;
}

.yod-pop-footer {
  padding: 16px 12px 24px;
  .yod-pop-btns {
    .yod-pop-btn {
      display: inline-block;
      vertical-align: top;
      min-width: 49px;
      height: 24px;
      line-height: 24px;
      font-size: 14px;
      text-align: center;
      border-radius: 4px;
      cursor: pointer;
      & + .yod-pop-btn {
        margin-left: 8px;
      }
      &--cancel {
        background: #f6f7f7;
        border: 1px solid rgba(212, 219, 231, 0.3);
        color: #8c939e;
      }
      &--confirm {
        background: #38bdbf;
        color: #fff;
      }
    }
    text-align: right;
  }
}
</style>

<template>
  <div
    class="custom-switch"
    :class="{
      'custom-switch--active': value === activeValue,
      'custom-switch--disabled': disabled,
    }"
    @click="handleToggle"
  >
    <div
      class="custom-switch-inner"
      :style="{
        background: value === activeValue ? activeColor : inactiveColor,
      }"
    >
      <div class="custom-switch-indicator">
        <div v-if="loading" class="custom-icon">
          <div class="iconfont icon-loading is-loading"></div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    value: {
      type: [Number, String, Boolean],
      default: false,
    },
    activeValue: {
      type: [Number, String, Boolean],
      default: true,
    },
    inactiveValue: {
      type: [Number, String, Boolean],
      default: false,
    },
    activeColor: {
      type: String,
      default: "#5aace2",
    },
    inactiveColor: {
      type: String,
      default: "#cccccc",
    },
    disabled: {
      type: Boolean,
      default: false,
    },
    loading: {
      type: Boolean,
      default: false,
    },
    beforeChange: {
      type: Function,
      default: null,
    },
  },
  data() {
    return {}
  },
  methods: {
    async handleToggle(e) {
      if (this.disabled || this.loading) return
      let currentValue = this.value

      // switch 状态改变前的钩子， 返回 false 或者返回 Promise 且被 reject 则停止切换
      if (this.beforeChange !== null && typeof this.beforeChange === "function") {
        try {
          const isTrue = await this.beforeChange(e)
          if (!isTrue) return
        } catch (e) {
          return
        }
      }

      if (currentValue === this.activeValue) {
        currentValue = this.inactiveValue
      } else {
        currentValue = this.activeValue
      }

      this.$emit("input", currentValue)
      this.$emit("change", currentValue)
    },
  },
}
</script>

<style lang="scss">
@keyframes rotating {
  0% {
    transform: rotate(0);
  }
  100% {
    transform: rotate(360deg);
  }
}

.custom-switch {
  display: inline-block;
  .custom-switch-inner {
    position: relative;
    width: 40px;
    height: 24px;
    display: inline-block;
    vertical-align: middle;
    border-radius: 14px;
  }
  .custom-switch-indicator {
    background: #fff;
    width: 22px;
    height: 22px;
    border-radius: 50%;
    position: relative;
    display: inline-block;
    top: 1px;
    left: 1px;
    transition: left 0.3s ease;
    box-shadow: 0 1px 1px 1px rgba(0, 0, 0, 0.3);
    .custom-icon {
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      line-height: 1;
    }
    .iconfont {
      font-size: 14px;
      color: #aaa;
      margin-right: 0 !important;
    }
  }
  &--active {
    .custom-switch-indicator {
      left: 17px;
    }
  }
  &--disabled {
    opacity: 0.5;
  }
}

.is-loading {
  animation: rotating 2s linear infinite;
}
</style>

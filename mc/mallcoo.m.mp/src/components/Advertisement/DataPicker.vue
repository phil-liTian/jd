<template>
  <div v-if="isShow">
    <div class="mask" @click="hide" @touchmove.stop.prevent="stopPageScroll"></div>
    <div class="picker-date-model" :class="{ in: isMove }" @touchmove.stop.prevent="stopPageScroll">
      <div class="scroll-content">
        <wx-picker-view v-model="pickerValue" indicator-style="height: 50px;" style="width: 100%; height: 300px;" @change="getPickIndex">
          <wx-picker-view-column style="line-height: 50px;text-align: center;font-size: 14px;font-weight: bold;">
            <div v-for="(item, index) in range" style="line-height: 50px;" :key="index">
              {{ item[rangeKey] }}
            </div>
          </wx-picker-view-column>
        </wx-picker-view>
      </div>
      <div class="bill-bottom-btns dis-flex">
        <div class="bill-bottom-btn bill-bottom-btn--default flex-1" @click="handleCancel">
          取消
        </div>
        <div class="bill-bottom-btn bill-bottom-btn--primary flex-1 ml10" @click="handleConfirm">
          确定
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    value: {
      type: Array,
      default: () => [0]
    },
    rangeKey: {
      type: String,
      default: ""
    },
    range: {
      type: Array,
      default: () => []
    }
  },
  components: {},
  data() {
    return {
      pickerIndex: [],
      isShow: false,
      isMove: false
    }
  },
  methods: {
    stopPageScroll() {},
    show() {
      this.pickerValue = this.value
      this.isShow = true
      setTimeout(() => {
        this.isMove = true
      }, 0)
    },
    hide() {
      this.isMove = false
      setTimeout(() => {
        this.isShow = false
      }, 300)
    },
    handleConfirm() {
      this.hide()

      setTimeout(() => {
        this.$emit("change", this.pickerIndex)
      }, 300)
    },
    handleCancel() {
      this.hide()
    },
    getPickIndex(e) {
      this.pickerIndex = e
      this.$emit("columnchange", e)
    }
  }
}
</script>

<style lang="scss">
@import "~@/assets/advertisement/css/variables";

.ml10 {
  margin-left: 10px;
}
.picker-date-model {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  width: 100%;
  background: #fff;
  border-radius: 11px 11px 0 0;
  overflow: hidden;
  z-index: 100;
  transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
}
.bill-bottom-btns {
  display: flex;
  align-items: center;
  padding: 8px 16px;
  background: #fff;
  .bill-bottom-btn {
    flex: 1;
  }
  @include iphoneX {
    padding-bottom: 20px !important;
  }
  @include iphoneXR {
    padding-bottom: 20px !important;
  }
  @include iphoneX_MAX {
    padding-bottom: 20px !important;
  }
}

.bill-bottom-btn {
  width: 100%;
  height: 40px;
  line-height: 40px;
  text-align: center;
  border: 0 none;
  font-size: 16px;
  color: #fff;
  background: $bg_blue;
  border-radius: 22px;
  &--disabled {
    background: #ddd;
  }
  &--default {
    background: #ebeef5;
    color: #606266;
  }
}
</style>

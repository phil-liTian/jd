<template>
  <div v-if="isShow">
    <div @touchmove.stop.prevent="preventTouchMove" class="mask" @click="hide"></div>
    <div @touchmove.stop.prevent="preventTouchMove" class="picker-date-model" :class="{ in: isMove }">
      <div class="scroll-content">
        <wx-picker-view :value="pickerValue" indicator-style="height: 50px;" style="width: 100%; height: 300px" @change="getPickIndex">
          <wx-picker-view-column class="picker-view-column">
            <div class="picker-view" v-for="(item, index) in range" :key="index">
              {{ item[rangeKey] }}
            </div>
          </wx-picker-view-column>
        </wx-picker-view>
      </div>
      <div class="bill-bottom-btns dis-flex">
        <div class="bill-bottom-btn bill-bottom-btn--default flex-1 marr10" @click="handleCancel">取消</div>
        <div class="bill-bottom-btn flex-1" @click="handleConfirm">确定</div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    value: {
      type: Array,
      default: () => [0],
    },
    rangeKey: {
      type: String,
      default: "",
    },
    range: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      pickerIndex: [],
      isShow: false,
      isMove: false,
      pickerValue: [],
    }
  },
  methods: {
    preventTouchMove() {},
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
      this.pickerIndex = e.detail.value
    },
  },
}
</script>

<style lang="scss" scoped>
.mask {
  z-index: 101;
}
.picker-date-model {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  width: 100vw;
  background: #fff;
  border-radius: 11px 11px 0 0;
  overflow: hidden;
  z-index: 101;
  // transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
  .picker-view-column {
    line-height: 50px;
    text-align: center;
    font-size: 14px;
    font-weight: bold;
  }
}
</style>

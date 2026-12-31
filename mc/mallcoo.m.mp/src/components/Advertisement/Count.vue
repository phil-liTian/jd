<template>
  <div class="mc_count countType2 clearfixed">
    <div class="minus" :class="{ minus_disabled: isMin }" @click="btnMinus"></div>
    <input id="s-inpu" type="number" class="num" :value="input" @blur="blurshow" @input="blurshow" data-maxcount="" />
    <div class="plus" :class="{ plus_disabled: isMax }" @click="btnPlus"></div>
  </div>
</template>

<script>
import common_ad from '@/utils/common_ad'
export default {
  props: {
    min: {
      type: String,
      value: 0,
    },
    max: {
      type: Number,
      value: 5,
    },
    v: {
      type: String,
      value: 1,
    },
  },
  data() {
    return {
      input: 0,
      isMin: false,
      isMax: false,
      grade: 1,
    }
  },
  created() {
    this.initNum()
  },
  methods: {
    initNum: function() {
      let v = this.v
      if (this.v > this.max) {
        v = this.max
      } else if (this.v < this.min) {
        v = this.min
      }
      this.updateVal(v)
    },
    getInput() {
      return this.input
    },
    updateVal(v) {
      this.input = v
      this.isDisabled()
    },
    btnPlus: common_ad.throttle(function() {
      if (this.input < this.max) {
        let v = Math.min(parseInt(this.input) + this.grade, this.max)
        this.updateVal(v)
      }
    }, 500),
    btnMinus: common_ad.throttle(function() {
      if (this.input > this.min) {
        let v = Math.max(parseInt(this.input) - this.grade, this.min)
        this.updateVal(v)
      }
    }, 500),
    isDisabled() {
      this.isMin = false
      this.isMax = false
      if (this.input == this.min) {
        this.isMin = true
      }
      if (this.input == this.max) {
        this.isMax = true
      }
      const countDetail = {
        count: this.input,
      }
      this.$emit('callback', countDetail)
    },
    inputshow(e) {
      var v = e.detail.value
      if (v != '') {
        if (v > this.max) {
          v = this.max
        } else if (v < this.min) {
          v = this.min
        }
        this.updateVal(v)
      }
    },
    blurshow(e) {
      var v = e.detail.value
      if (v != '') {
        if (v > this.max) {
          v = this.max
        } else if (v < this.min) {
          v = this.min
        }
        this.updateVal(v)
      }
    },
  },
}
</script>

<style lang="scss">
@import '~@/assets/advertisement/css/_variables';
/*加减控件*/
.mc_count {
  display: inline-block;
  .minus,
  .plus,
  .num {
    float: left;
    width: 32px;
    height: 32px;
    background-color: #f4f4f4;
    text-align: center;
    position: relative;
  }
  .minus:before,
  .plus:before,
  .plus:after {
    content: '';
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    width: 12px;
    height: 2px;
    border-radius: 2px;
    background-color: $theme-color;
  }
  .plus:after {
    transform: translate(-50%, -50%) rotate(90deg);
  }
  .num {
    -webkit-appearance: none;
    width: 64px;
    margin: 0 2px;
    border: none;
    border-radius: 0;
    line-height: normal;
    font-size: 16px;
    text-align: center;
  }
  .minus_disabled:before,
  .plus_disabled:before,
  .plus_disabled:after {
    background-color: #999 !important;
  }
}
// 样式2
.countType2 {
  .minus,
  .plus {
    float: left;
    width: 24px;
    height: 24px;
    background-color: #eee;
    text-align: center;
    position: relative;
    border-radius: 4px;
  }
  .minus:before,
  .plus:before,
  .plus:after {
    content: '';
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    width: 12px;
    height: 2px;
    border-radius: 2px;
    background-color: #999;
  }
  .plus:after {
    transform: translate(-50%, -50%) rotate(90deg);
  }
  .num {
    float: left;
    width: 34px;
    height: 24px;
    -webkit-appearance: none;
    margin: 0 2px;
    border: none;
    border-radius: 0;
    line-height: normal;
    font-size: 16px;
    text-align: center;
    min-height: 24px;
    background-color: #fff;
  }
  .minus_disabled:before,
  .plus_disabled:before,
  .plus_disabled:after {
    background-color: #ccc !important;
  }
}
</style>

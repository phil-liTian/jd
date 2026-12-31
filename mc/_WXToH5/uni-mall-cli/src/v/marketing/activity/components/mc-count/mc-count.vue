<template>
  <view :class="'mc_count ' + (countTypeProps == 'small' ? 'countType2' : '') + ' clearfixed'" @tap.stop="catTap">
    <text :class="'minus ' + (isMin ? 'minus_disabled' : ' ')" @tap.stop="btnMinus"></text>
    <input id="s-inpu" type="number" controlled="true" :class="'num ' + (isNotEnough ? 'red_border' : '')" :value="input" @blur.stop="blurshow" @input="inputshow" data-maxcount :disabled="isTrueProps" />
    <text :class="'plus ' + (isMax ? 'plus_disabled' : ' ')" @tap.stop="btnPlus"></text>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        input: 0,
        id: 0,
        isMin: false,
        isMax: false,
        isTrueProps: false,
        isNotEnough: false,
        countTypeProps: 'normal',
      }
    },

    components: {},
    props: {
      min: {
        type: Number,
        default: 0,
      },
      max: {
        type: Number,
        default: 5,
      },
      v: {
        type: Number,
        default: 1,
      },
      grade: {
        type: Number,
        default: 1,
      },
      isTrue: {
        type: Boolean,
        default: false,
      },
      countType: {
        type: String,
        default: 'normal',
      },
      sessionID: {
        type: Number,
        default: 0,
      },
      notEnough: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      isTrue: {
        handler: function (a) {
          this.isTrueProps = a
        },
        immediate: true,
      },
      countType: {
        handler: function (newVal) {
          let val = 'normal'

          if (newVal == 'normal' || newVal == 'small') {
            val = newVal
          }

          this._setCountType(val)
        },
        immediate: true,
      },
      sessionID: {
        handler: function (val) {
          this.id = val
        },
        immediate: true,
      },
      notEnough: {
        handler: function (val) {
          this.isNotEnough = val
        },
        immediate: true,
      },
      v: {
        handler: function (val) {
          this.initNum(true)
        },
        immediate: true,
      },
      max: {
        handler: function (val) {
          this.initNum(true)
        },
        immediate: true,
      },
    },
    options: {
      addGlobalClass: true,
    },

    created() {
      this._throttledPlus = this.$common.throttle(function () {
        if (this.input < this.max) {
          const v = Math.min(parseInt(this.input) + this.grade, this.max)
          this.updateVal(v)
        }
      }, 500)
      this._throttledMinus = this.$common.throttle(function () {
        if (this.input > this.min) {
          const v = Math.max(parseInt(this.input) - this.grade, this.min)
          this.updateVal(v)
        }
        if (this.input == this.min) {
          this.$emit('cancel', { detail: { id: this.id } })
        }
      }, 500)
    },

    mounted() {
      this.initNum()
    },

    methods: {
      initNum: function (notIntiTriggerEvent) {
        let v = this.v

        if (this.v > this.max) {
          v = this.max
        } else if (this.v < this.min) {
          v = this.min
        }

        this.updateVal(v, notIntiTriggerEvent)
      },

      getInput() {
        return this.input
      },

      updateVal(v, notIntiTriggerEvent) {
        this.input = v
        this.isDisabled(notIntiTriggerEvent)
      },
      btnPlus: function (e) {
        this._throttledPlus()
      },
      btnMinus: function (e) {
        this._throttledMinus()
      },

      isDisabled(notIntiTriggerEvent) {
        this.isMin = false
        this.isMax = false

        if (this.input == this.min) {
          this.isMin = true
        }

        if (this.input == this.max) {
          this.isMax = true
        }

        if (!notIntiTriggerEvent) {
          const countDetail = {
            count: this.input,
            id: this.id,
          }
          this.$emit('callback', {
            detail: countDetail,
          })
        }
      },

      inputshow(e) {
        var v = e.detail.value
        this.input = v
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
        } else {
          v = this.min
          this.updateVal(v)
        }
      },

      _setCountType(val) {
        this.countTypeProps = val
      },

      catTap() {},
    },
  }
</script>
<style lang="scss" scoped>
  @charset "UTF-8";
  /*加减控件*/
  .mc_count {
    display: inline-block;
    margin-top: 24rpx;
    margin-right: 10rpx;
    .minus,
    .plus,
    .num {
      float: left;
      width: 68rpx;
      height: 68rpx;
      background-color: $bg-gray-color;
      text-align: center;
      position: relative;
      border-radius: 4rpx;
    }
    .minus:before,
    .plus:before,
    .plus:after {
      content: '';
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      width: 24rpx;
      height: 4rpx;
      border-radius: 4rpx;
      background-color: $theme-color;
    }
    .plus:after {
      transform: translate(-50%, -50%) rotate(90deg);
    }
    .num {
      -webkit-appearance: none;
      width: 100rpx;
      margin: 0 4rpx;
      border: none;
      border-radius: 0;
      line-height: normal;
      font-size: $h3-font-size;
      text-align: center;
      border-radius: 4rpx;
    }
    .minus_disabled:before,
    .plus_disabled:before,
    .plus_disabled:after {
      background-color: $gray-300 !important;
    }
    .red_border {
      border: 2rpx solid #f56c6c;
    }
  }
  // 样式2
  .countType2 {
    .minus,
    .plus {
      float: left;
      width: 48rpx;
      height: 48rpx;
      background-color: #eee;
      text-align: center;
      position: relative;
      border-radius: 8rpx;
    }
    .minus:before,
    .plus:before,
    .plus:after {
      content: '';
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      width: 24rpx;
      height: 4rpx;
      border-radius: 4rpx;
      background-color: #999;
    }
    .plus:after {
      transform: translate(-50%, -50%) rotate(90deg);
    }
    .num {
      float: left;
      width: 68rpx;
      height: 48rpx;
      -webkit-appearance: none;
      margin: 0 4rpx;
      border: none;
      border-radius: 0;
      line-height: normal;
      font-size: $h3-font-size;
      text-align: center;
      min-height: 48rpx;
      background-color: #fff;
    }
    .minus_disabled:before,
    .plus_disabled:before,
    .plus_disabled:after {
      background-color: #ccc !important;
    }
  }
</style>

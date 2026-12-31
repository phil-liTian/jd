<template>
  <view class="layout">
    <text :style="unitSize ? 'font-size:' + unitSize * 2 + 'rpx' : ''">{{ unit }}</text>
    <text :style="numSize ? 'font-size:' + numSize * 2 + 'rpx' : ''">{{ num }}</text>
    <text :style="dotSize ? 'font-size:' + dotSize * 2 + 'rpx' : ''" v-if="dot">{{ dot }}</text>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        num: '',
        dot: '',
      }
    },
    props: {
      unit: {
        type: String,
        default: '￥',
      },
      unitSize: {
        type: [Number, String],
        default: 12,
      },
      numSize: {
        type: [Number, String],
        default: 12,
      },
      dotSize: {
        type: [Number, String],
        default: 12,
      },
      number: {
        type: [Number, String],
        default: '',
      },
    },
    watch: {
      number: {
        handler: function (newVal, oldVal) {
          this.splitNumber(newVal)
        },
        immediate: true,
      },
    },
    methods: {
      splitNumber(s) {
        if (s !== '' && s !== null) {
          const n = (s + '').split('.')
          if (n.length === 2) {
            this.num = n[0]
            this.dot = '.' + n[1]
          } else {
            this.num = n[0]
          }
        }
      },
    },
  }
</script>
<style scoped>
  .layout {
    display: inline-block;
  }
</style>

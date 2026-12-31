<template>
  <view class="ei-input-inner">
    <view class="box_flex">
      <slot></slot>
    </view>
    <view class="ei-del-btn" v-if="showDel" @click.stop="handleClear"><view class="uiconfont uicon-shanchu"></view></view>
  </view>
</template>

<script>
  export default {
    props: {
      value: {
        type: [String, Number],
        default: '',
      },
    },
    data() {
      return {
        showDel: false,
      }
    },
    watch: {
      value: {
        handler(val) {
          this.showDel = val !== ''
        },
        deep: true,
        immediate: true,
      },
    },
    methods: {
      handleClear() {
        this.$emit('clear', {
          detail: {
            value: '',
          },
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .ei-input-inner {
    display: flex;
    align-items: center;
    width: 100%;
    .ei-del-btn {
      padding: 6rpx 10rpx;
      margin-left: 5px;
      .uiconfont {
        font-size: 28rpx;
        color: #c0c0c0;
      }
    }
  }
</style>

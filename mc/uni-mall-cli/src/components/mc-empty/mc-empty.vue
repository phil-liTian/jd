<template>
  <view class="mc-empty" :style="'padding-top:' + paddingTop">
    <image v-if="src" :src="src" class="empty-img"></image>
    <view class="empty-text">{{ text }}</view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        paddingTop: '',
      }
    },
    props: {
      // 文字提示
      text: {
        type: String,
        value: '暂无数据',
      },
      // 图片路径(绝对路径)
      src: {
        type: String,
        value: '',
      },
      // 组件到上一个元素的间距,单位rpx
      marginTop: {
        type: [String, Number],
        value: 0,
        observer(val) {},
      },
    },
    watch: {
      marginTop: {
        handler: function (newVal, oldVal) {
          this.paddingTop = typeof newVal === 'number' ? newVal + 'rpx' : newVal
        },
        immediate: true,
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mc-empty {
    text-align: center;
    .empty-img {
      display: block;
      width: 354rpx;
      height: 208rpx;
      margin: 0 auto 60rpx;
    }
    .empty-text {
      font-size: 28rpx;
      color: #666;
    }
  }
</style>

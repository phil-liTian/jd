<script>
export default {
  data() {
    return {
      isShow: false
    }
  },
  props: {
    text: {
      type: String,
      default: ''
    },
  },
  methods: {
    changeShow() {
      this.isShow = !this.isShow
    }
  }
}
</script>

<template>
  <view @click="changeShow">
    <view :class="isShow ? 'info' : 'info hide'">
      {{ text }}
    </view>
<!--    <view class="btn" @click="changeShow">{{ isShow ? '收起' : '显示全部' }}</view>-->
  </view>
</template>

<style scoped lang="scss">
.info {
  color: rgba(0, 0, 0, 1);
  font-size: 26rpx;
  padding-top: 22rpx;
  padding-left: 40rpx;
  word-break: break-all;
}

.hide {
  overflow: hidden; /* 隐藏超出部分 */
  text-overflow: ellipsis; /* 显示省略号 */
  display: -webkit-box; /* 使用WebKit的box模型 */
  -webkit-box-orient: vertical; /* 设置box的方向为垂直 */
  -webkit-line-clamp: 5; /* 设置最多显示5行 */
}
.btn{
  display: flex;
  flex-direction: row-reverse;
  padding-top: 10rpx;
  color: #2a53ee;
}
</style>

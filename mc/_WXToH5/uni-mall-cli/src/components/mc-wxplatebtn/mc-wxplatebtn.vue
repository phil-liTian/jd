<template>
  <view class="wxplate-btn df-ic" @click="handleChoosePlate">
    <image src="https://i1.mallcoo.cn/sp_mall/7c28342d-8380-43d3-a97d-d09192ad6bc5.png"></image>
    微信车牌
  </view>
</template>

<script>
  export default {
    data() {
      return {}
    },
    methods: {
      handleChoosePlate() {
        if (uni.chooseLicensePlate) {
          uni.chooseLicensePlate({
            success: (res) => {
              this.$emit('select', { plateNumber: res.plateNumber })
            },
          })
        } else {
          uni.showModal({
            title: '提示',
            content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
            showCancel: false,
          })
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .df-ic {
    display: flex;
    justify-content: center;
    align-items: center;
  }

  .wxplate-btn {
    border: 1px solid #ddd;
    border-radius: 40rpx;
    padding: 0 16rpx;
    height: 56rpx;
    box-sizing: border-box;
    font-size: 24rpx;
    color: #444;
    background-color: #fff;
    margin-right: 0;
    image {
      width: 32rpx;
      height: 32rpx;
      display: inline-block;
      vertical-align: middle;
      margin-right: 8rpx;
    }
  }
</style>

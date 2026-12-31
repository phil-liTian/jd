<template>
  <!--components/mc-star/mc-star.wxml-->
  <view class="urating">
    <view v-for="(item, index) in starList" :key="index" :class="'urating-item ' + (num - item == 1 ? 'urating-item--half' : num > item ? 'urating-item--full' : '')">
      <view class="urating-item-left" @tap="handleClickStar" :data-star="item + 1"></view>
      <view class="urating-item-right" @touchstart="handleClickStar" @touchmove="handleClickStar" :data-star="item + 2"></view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        num: 0,
        starList: [0, 2, 4, 6, 8],
      }
    },

    components: {},
    props: {
      star: {
        type: Number,
        default: 0,
      },
    },
    watch: {
      star: {
        handler: function (newVal, oldVal) {
          if (newVal != oldVal) {
            this.num = newVal
          }
        },
        immediate: true,
      },
    },
    methods: {
      handleClickStar: function (e) {
        var star = e.currentTarget.dataset.star
        if (this.num == 1 && star == 1) star = 0
        this.num = star
        this.$emit('getstar', {
          detail: {
            star: this.num,
          },
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .urating {
    display: inline-block;
    margin-right: 8rpx;
    .urating-item {
      position: relative;
      display: inline-block;
      vertical-align: top;
      width: 40rpx;
      height: 40rpx;
      margin-right: 24rpx;
      background-image: url('https://i1.mallcoo.cn/sp_mall/68j0ofba-aa24-4e9e-80de-30d91c318f13.png');
      background-repeat: no-repeat;
      background-size: 40rpx 40rpx;
      &--full {
        background-image: url('https://i1.mallcoo.cn/sp_mall/64j9o6eb-63c5-41ca-8459-8ef9870d03d6.png');
      }
      &--half {
        background-image: url('https://i1.mallcoo.cn/sp_mall/6djcocc4-c74a-490d-b3bb-3020bde0f3f4.png');
      }
      &-left {
        position: absolute;
        left: 0;
        top: 0;
        width: 50%;
        height: 100%;
      }
      &-right {
        position: absolute;
        right: 0;
        top: 0;
        width: 50%;
        height: 100%;
      }
    }
  }
</style>

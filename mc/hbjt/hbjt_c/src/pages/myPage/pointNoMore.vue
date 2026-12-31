<template>
  <view class="bottom-hint" v-if="type!=='more'">
    <block v-if="type==='noMore'">
      <view class="bottom-hint-no-more">
        <view class="hint-line"></view>
        <view class="hint-text">我是有底线的</view>
        <view class="hint-line"></view>
      </view>
    </block>
    <block v-if="type==='empty'">
      <view :class="customClass" class="no-data"  :style="{height:nodeHeight}">
		  <slot>{{title}}</slot>
      </view>
    </block>

  </view>
</template>

<script>
export default {
  name: "pointNoMore",
  props:{
    type:{
      type:String,
      default:'empty'
    },
    nodeHeight:{
      type:String,
      default:'80vh'
    },
    title: {
      type:String,
      default:'暂无数据'
    },
	customClass:{
		type:String,
		default:'',
	}
  },
}
</script>

<style lang="scss" scoped>

.bottom-hint {

  .bottom-hint-no-more{
    height: calc(10vh + 80rpx);
    padding-bottom: 10vh;
    display: flex;
    justify-content: center;
    align-items: center;
    .hint-line {
      width: 96rpx;
      height: 1rpx;
      background: #C7C7C7;
    }
    .hint-text {
      margin: 20rpx 15rpx;
      font-size: 24rpx;
      color: #C7C7C7;
      line-height: 23rpx;
    }
  }

  .no-data{
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 24rpx;
    color: #C7C7C7;
  }
}

</style>

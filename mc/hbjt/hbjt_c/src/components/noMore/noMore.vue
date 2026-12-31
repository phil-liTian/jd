<template>
  <view class="bottom-hint" v-if="show">
    <block v-if="pageNum * pageSize >= total && total > 0">
      <view class="bottom-hint-no-more">
        <view class="hint-line"></view>
        <view class="hint-text">我是有底线的</view>
        <view class="hint-line"></view>
      </view>
    </block>
    <block v-if="total === 0">
      <view :class="customClass" class="no-data"  :style="{height:nodeHeight}">
		  <slot>{{title}}</slot>
      </view>
    </block>

  </view>
</template>

<script>
export default {
  name: "noMore",
  props:{
    total:{
      type:Number,
      default:0,
    },
    show:{
      type:Boolean,
      default: true,
    },
    pageNum:{
      type:Number,
      default:1,
    },
    pageSize:{
      type:Number,
      default:10,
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
  mounted() {

  }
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

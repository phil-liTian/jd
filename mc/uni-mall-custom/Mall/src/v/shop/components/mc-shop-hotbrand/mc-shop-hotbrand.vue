<template>
  <view class="hotbrand">
    <view class="hdpic-box" v-if="hotitemsData.BranWallPhoto">
      <image class="hdpic" :src="hotitemsData.BranWallPhoto" mode="heightFix"></image>
    </view>
    <view class="blist">
      <view v-for="(item, index) in hotitemsData.RecommendShopList" :key="index" class="item" @tap="gotoPage" :data-url="item.Url">
        <image :src="item.Photo"></image>
        <view class="bname">{{ item.Name }}</view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        imageWidth: 0,
      }
    },
    props: {
      //外部传入数据
      hotitemsData: {
        type: Object,
        default: () => {},
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*商户潮牌推荐*/
  .hotbrand {
    background: #fff;
    padding-top: 20rpx;
    .hdpic-box {
      text-align: center;
      margin-bottom: 10rpx;
      .hdpic {
        height: 45rpx;
        object-fit: contain;
      }
    }
    .blist {
      display: flex;
      flex-wrap: wrap;
      flex-direction: row;
      justify-content: flex-start;
      .item {
        width: 25%;
        text-align: center;
        margin-top: 22rpx;
        image {
          width: 120rpx;
          height: 120rpx;
          border: 1rpx $border-gray-color solid;
          border-radius: 10rpx;
        }
        .bname {
          display: block;
          font-size: 20rpx;
          color: $level1-font-color;
          font-weight: bold;
          padding: 12rpx 0 2rpx;
          max-width: 8em;
          @extend %ellipsis;
          text-align: center;
          margin: 0 auto;
        }
      }
    }
  }
</style>

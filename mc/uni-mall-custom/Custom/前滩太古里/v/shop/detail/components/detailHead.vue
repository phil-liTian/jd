<template>
  <view>
    <!-- 有头图 page_logo-->
    <template v-if="shopDetailData.shopPhoto">
      <view class="headtop" v-if="shopDetailData.shopPhoto">
        <image class="img" :src="shopDetailData.shopPhoto"></image>
      </view>
      <view class="page_logo">
        <view class="page_absolute">
          <text class="tag" :style="'background:' + shopDetailData.ConerColor" v-if="shopDetailData.Corner">{{ shopDetailData.Corner }}</text>
          <text class="tag-o" v-if="shopDetailData.tagOShow">{{ shopDetailData.OpStatus }}</text>
          <image class="img" id="shopLogo" :src="shopDetailData.logo"></image>
        </view>
        <view class="shop-det-top">
          <view class="title" id="shopName">
            <text>{{ shopDetailData.Name }}</text>
          </view>
          <view class="cost-price" v-if="shopDetailData.PerCost">￥{{ shopDetailData.PerCost }}/人</view>
        </view>
        <text class="gotobill" v-if="shopDetailData.MallcooPayHomeUrl && shopDetailData.HasResv" :data-url="shopDetailData.MallcooPayHomeUrl" @tap="gotoPage">去买单></text>
      </view>
    </template>
    <!-- 有头图 end-->

    <!-- 无头图 page_logo2-->
    <template v-else>
      <view class="page_logo2">
        <view class="page_relative">
          <text class="tag" :style="'background:' + shopDetailData.ConerColor" v-if="shopDetailData.Corner">{{ shopDetailData.Corner }}</text>
          <text class="tag-o" v-if="shopDetailData.tagOShow">即将开业</text>
          <image class="img" id="shopLogo" :src="shopDetailData.logo"></image>
        </view>
        <view class="shop-det-top">
          <view class="title" id="shopName">{{ shopDetailData.Name }}</view>
          <view class="cost-price" v-if="shopDetailData.PerCost">￥{{ shopDetailData.PerCost }}/人</view>
        </view>
        <text class="gotobill" v-if="shopDetailData.MallcooPayHomeUrl && shopDetailData.HasResv" :data-url="shopDetailData.MallcooPayHomeUrl" @tap="gotoPage">去买单></text>
      </view>
    </template>
    <!-- 无头图 end -->

    <!-- 卡优惠 -->
    <view :class="'shop_coupon ' + (toggleDropDown ? 'drop-down' : '')" v-if="shopDetailData.PromotionInfo" :data-dropvalue="hiddenArrow ? '' : '1'" @tap="dropDown">
      <text id="couponTagID" class="coupon_style">卡优惠</text>
      <view class="coupon_detail" id="couponDetailID">
        <mc-richtext class="xheditorReset" :text="shopDetailData.PromotionInfo"></mc-richtext>
      </view>
      <view class="arrowtb" v-if="!hiddenArrow"></view>
    </view>

    <view class="detail_list">
      <view class="base_info">
        <view class="left">
          <view class="tit" v-if="isAddress && shopDetailData.AddressExt">{{ shopDetailData.AddressExt }}</view>
          <view class="time" v-if="shopDetailData.BusinessHours">营业时间：{{ shopDetailData.BusinessHours }}</view>
        </view>
        <view class="right">
<!--          <view :class="'box ' + (shopDetailData.TelphoneString ? 'line' : '')" v-if="isAddress && shopDetailData.HasMap && shopDetailData.AddressExt" :data-url="shopDetailData.mapURL" @tap="gotoPage">-->
<!--            <view class="uiconfont uicon-bianzu"></view>-->
<!--            <view class="text">到这去</view>-->
<!--          </view>-->
          <view class="box" v-if="shopDetailData.TelphoneString" @tap="openPhoneModal">
            <view class="uiconfont uicon-tel"></view>
            <view class="text">联系商家</view>
            <mc-phonemodal :isShow="isShowPhoneModal" :phone="shopDetailData.TelphoneString" @close="closePhoneModal"></mc-phonemodal>
          </view>
        </view>
      </view>

      <!-- 排号 -->
      <view class="item" v-if="shopDetailData.HasQueue && shopDetailData.shopQueueStatusList.isNeednLineUp">
        <view class="left">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/6en0ref9-21f5-4765-b9b2-12b389709ad5.png"></image>
          <text class="tit">排号</text>
          <text class="info fc_default">{{ shopDetailData.shopQueueStatusList.numStr }}</text>
          <text class="info">{{ shopDetailData.shopQueueStatusList.statusStr }}</text>
        </view>
        <text class="right" :data-url="shopDetailData.shopQueueStatusList.lineUpUrl" @tap="gotoPage">领号</text>
      </view>

      <view class="item" v-if="canBuy">
        <!-- 影院 -->
        <view class="left">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/68n1r452-9b5c-4e74-8b1e-cab1f9ad196f.png"></image>
          <text class="tit">影院</text>
          <text class="info">特惠购买电影票</text>
        </view>
        <text class="right" @tap="gotoPage" :data-url="cinemaUrl">购票</text>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    props: ['shopDetailData'],
    data() {
      return {
        isAddress: 1,
        hiddenArrow: true,
        toggleDropDown: false,
        canBuy: false, //电影是否有配置信息
        isShowPhoneModal: false,
        cinemaUrl: '',
      }
    },
    computed: {},
    mounted() {
      setTimeout(() => {
        this.isShowToggleArrow()
      }, 300)
    },
    methods: {
      dropDown(e) {
        if (e.currentTarget.dataset.dropvalue === '') return
        this.toggleDropDown = !this.toggleDropDown
      },

      // 打开电话弹窗
      openPhoneModal() {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal() {
        this.isShowPhoneModal = false
      },

      //优惠是否展示箭头
      isShowToggleArrow() {
        const query = uni.createSelectorQuery().in(this).select('#couponDetailID')
        query.boundingClientRect().exec((res) => {
          if (res[0] == null) return
          uni
            .createSelectorQuery()
            .in(this)
            .selectAll('#couponDetailID')
            .boundingClientRect()
            .exec((res1) => {
              if (res1[0][0] == null) return
              if (res1[0][0].height > 24) {
                this.hiddenArrow = false
                this.toggleDropDown = true
              } else {
                this.hiddenArrow = true
                this.toggleDropDown = false
              }
            })
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .headtop {
    position: relative;

    .img {
      width: 100%;
      height: 564rpx;
    }
  }

  /* 商家详情-有头图样式*/
  .page_logo {
    position: relative;
    min-height: 138rpx;
    padding: 32rpx 42rpx 32rpx 270rpx;
    background-color: $block-bg-white;

    .title {
      @include ellipsis(2);
      color: $black;
      font-size: 38rpx;
      line-height: 40rpx;
      max-height: 80rpx;
    }
  }

  .page_absolute {
    position: absolute;
    top: 0;
    left: 32rpx;
    margin-top: -100rpx;
  }

  .page_relative {
    position: relative;
    background-color: $block-bg-white;
  }

  .page_absolute,
  .page_relative {
    .img {
      width: 200rpx;
      height: 200rpx;
      border: 1rpx solid #dfdfdf;
      box-shadow: 0 2rpx 28rpx 0rpx rgba(0, 0, 0, 0.06);
      border-radius: 8rpx;
    }

    .tag {
      position: absolute;
      top: 0;
      left: 0;
      z-index: 1;
      padding: 5rpx 10rpx;
      height: 40rpx;
      font-size: $h5-font-size;
      background-color: $theme-color;
      color: $white;
      border-top-right-radius: 16rpx;
      border-bottom-left-radius: 16rpx;
    }

    .tag-o {
      position: absolute;
      bottom: 0;
      left: 0;
      z-index: 1;
      width: 100%;
      font-size: $font-size-base;
      padding: 1rpx 0;
      border-radius: 0 0 8rpx 8rpx;
      color: $white;
      text-align: center;
      background-color: #ccc;
    }
  }

  .shop-det-top {
    flex: 1;
    padding-right: 100rpx;
    .cost-price {
      font-size: $h5-font-size;
      color: $level2-font-color;
      padding: 20rpx 0;
    }
  }
  .gotobill {
    background-image: $btn-bg;
    color: $white;
    padding: 10rpx 20rpx;
    border-radius: 24rpx 0 0 24rpx;
    position: absolute;
    right: 0;
    top: 50%;
    transform: translate(0, -50%);
    font-size: $h5-font-size;
  }

  /*商家详情-无头图样式*/
  .page_logo2 {
    display: flex;
    align-items: center;
    padding: 32rpx;
    background-color: $block-bg-white;
    position: relative;

    .title {
      @include ellipsis(2);
      color: $black;
      font-size: 38rpx;
      line-height: 40rpx;
      max-height: 80rpx;
    }

    .page_absolute {
      position: static;
      top: 0;
      left: 0;
      margin-top: 0;
      display: inline-block;
      width: 200rpx;
      height: 200rpx;
    }

    .shop-det-top {
      padding-left: 28rpx;
    }
  }

  /*到这去-拨打-营业时间-排号-预定-买单-影院*/
  .detail_list {
    padding-left: 32rpx;
    padding-right: 32rpx;
    background: $white;
    .base_info {
      border-top: 1rpx $border-gray-color solid;
      @include flexform(2);
      padding-top: 32rpx;
      padding-bottom: 32rpx;
      .left {
        max-width: 70%;
        .tit {
          font-size: $h4-font-size;
          color: $level1-font-color;
          letter-spacing: 0;
          line-height: 28rpx;
          word-break: keep-all;
          @extend %ellipsis;
        }
        .time {
          font-size: $h5-font-size;
          color: $level2-font-color;
          letter-spacing: 0;
          line-height: 28rpx;
          margin-top: 8rpx;
          word-break: keep-all;
        }
      }
      .right {
        display: flex;
        .box {
          @include flexform(1, column);
          padding-left: 20rpx;
        }
        .line {
          height: 50%;
          padding-right: 20rpx;
          border-right: 1rpx $border-gray-color solid;
        }
        .text {
          font-size: $font-size-base;
          color: $level2-font-color;
          letter-spacing: 0;
          text-align: center;
          margin-top: 4rpx;
        }
        .img {
          width: 32rpx;
          height: 32rpx;
        }
        .uiconfont:before {
          color: $theme-color;
          font-size: $h2-font-size;
        }
      }
    }
    .item {
      @include flexform(2);
      border-top: 1rpx $border-gray-color solid;
      padding-top: 32rpx;
      padding-bottom: 32rpx;
      .left {
        .img {
          width: 25rpx;
          height: 25rpx;
        }
        .tit {
          font-size: $h4-font-size;
          color: $level1-font-color;
          letter-spacing: 0;
          line-height: 28rpx;
          margin-left: 10rpx;
          margin-right: 10rpx;
        }
        .info {
          font-size: $h5-font-size;
          color: $level2-font-color;
          letter-spacing: 0;
          line-height: 24rpx;
          margin-left: 10rpx;
        }
      }
      .right {
        width: 112rpx;
        height: 48rpx;
        line-height: 48rpx;
        background-color: rgba(214, 176, 114, 0.12);
        border-radius: 24rpx;
        font-size: $h5-font-size;
        color: $theme-color;
        text-align: center;
        font-weight: $font-weight-medium;
      }
    }
  }

  .caption .state .cur {
    color: $theme-color;
  }

  /*-卡优惠*/
  .shop_coupon {
    position: relative;
    padding: 0 32rpx 34rpx;
    background-color: $block-bg-white;
    line-height: 32rpx;
    color: $level2-font-color;
    overflow: hidden;
    .coupon_style {
      float: left;
      margin-right: 18rpx;
      border-radius: 16rpx;
      padding: 4rpx 10rpx;
      font-size: $font-size-base;
      color: $white;
      background: $lg-btn-bg;
    }
    .coupon_detail {
      padding-right: 25rpx;
      font-size: $h4-font-size;
      line-height: 40rpx;
      word-break: break-all;
      display: inline-block;
      max-width: 82%;
    }
    .arrowtb {
      position: absolute;
      right: 32rpx;
      top: 0;
      padding: 6rpx;
      transition: transform ease 0.3s;
      &:before {
        content: '';
        @include kxtriangle(top, 12rpx, $level2-font-color);
      }
    }
    &.drop-down {
      .arrowtb {
        top: -4rpx;
        &::before {
          transform: rotate(135deg);
        }
      }
      .coupon_detail {
        height: 40rpx;
        overflow: hidden;
      }
    }
  }
</style>

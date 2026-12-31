/**
* @author: houmouren
* @description: 优惠券列表页
* @date: 2023-08-01 11:45:15
*/
<template>
  <view class="coupon-list">
    <!-- description: 列表-->
    <view class="coupon-list-all">

      <view
          v-for="(item, index) in couponList"
          :key="index"
          @tap.stop="toChecked(item)"
          class="coupon center-horizontally"
          :style="{background:`url(${couponBackground[item.couponType]})  no-repeat top/100%`}">
        <view class="left-block">
          <view class="coupon-type center-all" :style="{background: item.couponType === 0 ? '#498BFC' : '#FDAE15'}">
            {{ item.couponType === 0 ? '满减券' : '折扣券' }}
          </view>
          <view class="coupon-name">{{ item.couponName }}</view>
          <!--          <view class="coupon-astrict">144个服务区通用</view>-->
          <block>
            <view class="coupon-date">{{ item.useEndTime }}过期</view>
          </block>
        </view>
        <view class="right-block centre-horizontal ">
          <view class="coupon-face-m pos-rlt"
                v-if="item.couponType === 0"
                :style="{fontSize:item.discount.length > 4 ? '36rpx':'60rpx'}">
            {{ item.discount }}
          </view>
          <view class="coupon-face-z pos-rlt"
                v-else
                :style="{fontSize:item.discount.length > 4 ? '36rpx':'60rpx'}">
            {{ Number(item.onSale * 10).toFixed(1) }}
          </view>
          <view class="coupon-condition">满{{ item.min }}可用</view>
          <view class="coupon-check">
            <image class="select-this" v-if="checked === item.id"
                   src="https://jtminio.chudaoyi.com/hbjt-prod/kr3inr9gwlcolsdppenu.png"></image>
            <view class="not-this" v-else></view>
          </view>
          <view>

          </view>
        </view>
      </view>
    </view>

    <no-more :total="couponList.length" :pageNum="1" :pageSize="couponList.length"/>
  </view>

</template>

<script>
import {getCouponList, receiveCoupon} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  name: "couponList",
  data() {
    return {
      tabIndex: '2',
      pageParams: {
        pageNo: 0,
        pageSize: 20,
        total: 0,
      },
      couponList: [],
      checked: '',
      couponBackground: {
        0: 'https://jtminio.chudaoyi.com/hbjt-prod/klhggp7sjgapfmt6px9t.png',
        1: 'https://jtminio.chudaoyi.com/hbjt-prod/apwcioinqrspxwutenn6.png',
        2: 'https://jtminio.chudaoyi.com/hbjt-prod/v7u8lxpzds0b4nk2nuh9.png',
        3: 'https://jtminio.chudaoyi.com/hbjt-prod/eolmqyysfmr56ub1g828.png',
      }
    }
  },
  methods: {

    /**
     * @description: 跳转详情
     * @date: 2023-08-11 14:31:32
     * @params: info
     */
    goDetailPage(info) {
      uni.navigateTo({
        url: `/pages/coupon/couponDetail?couponId=${info.id}&couponState=${this.tabIndex}`,
      })
    },

    /**
     * @description: 选中优惠券
     * @date: 2023-08-14 13:37:31
     * @params:
     */
    toChecked(item) {
      this.checked = item.id;
      console.log(item)
      getApp().globalData.couponInfo = item
      uni.navigateBack();
    }

  },

  onLoad(options) {
    this.checked = Number(options.checked);
  },
  onShow() {
    this.couponList = getApp().globalData.couponList;
    console.log(this.couponList)
  },
}

</script>

<style lang="scss" scoped>
.coupon-list {
  padding-bottom: 100px;

  .pos-abs {
    position: absolute;
  }

  .pos-rlt {
    position: relative;
  }

  //水平居中
  .center-horizontally {
    display: flex;
    align-items: center;
  }

  //垂直居中
  .centre-horizontal {
    display: flex;
    flex-direction: column;
    align-items: center;
  }

  //水平垂直居中
  .center-all {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  //底部对齐
  .bottom-align {
    display: flex;
    align-items: baseline;
  }

  .scroll-h {
    width: 710rpx;
    margin: 30rpx 0 20rpx;
    flex-direction: row;
    white-space: nowrap;

    .list-bar {
      display: flex;
    }

    .tab-item {
      width: 25%;
      height: 55rpx;
      display: flex;
      justify-content: space-between;
      flex-direction: column;
      align-items: center;
    }

    .tab-item-title {
      color: #666666;
      flex-wrap: nowrap;
      white-space: nowrap;
    }

    .tab-item-title-active {
      color: #131313;
      font-weight: 700;
      font-size: 30rpx;
    }

    .line-view {
      background: url("https://jtminio.chudaoyi.com/hbjt-prod/wgaqet8f044pfrx2i8e7.png") no-repeat top/100%;
      height: 14rpx;
      width: 40rpx;
      margin: 0 auto;
      z-index: 999;
    }
  }

  .coupon-list-all {
    margin: 0 20rpx;

    .coupon {
      width: 710rpx;
      height: 220rpx;
      border-radius: 20rpx;
      margin-bottom: 20rpx;
      margin-top: 20rpx;

      .left-block {
        width: 490rpx;
        height: 220rpx;
        padding: 30rpx 36rpx 0;
        display: flex;
        flex-direction: column;

        .coupon-type {
          width: 82rpx;
          height: 34rpx;
          border-radius: 6rpx;
          font-size: 22rpx;
          font-weight: bold;
          color: #FFFFFF;
        }

        .coupon-name {
          width: 450rpx;
          font-size: 36rpx;
          font-weight: bold;
          line-height: 46rpx;
          height: 92rpx;
          color: #2D2D2D;
          margin-top: 18rpx;
          overflow: hidden;
          text-overflow: ellipsis;
          display: -webkit-box;
          word-break: break-all;
          -webkit-line-clamp: 2;
          -webkit-box-orient: vertical;
        }

        .coupon-astrict {
          width: 450rpx;
          color: #2D2D2D;
          line-height: 28rpx;
          overflow: hidden;
          text-overflow: ellipsis;
          display: -webkit-box;
          word-break: break-all;
          -webkit-line-clamp: 1;
          -webkit-box-orient: vertical;
          margin-top: 5rpx;
        }

        .coupon-date {
          font-size: 22rpx;
          color: #2D2D2D;
          //margin-top: 20rpx;
          line-height: 24rpx;
        }
      }

      .right-block {
        width: 220rpx;
        height: 220rpx;
        justify-content: center;
        border-radius: 0 20rpx 20rpx 0;


        .coupon-face-m {
          font-size: 60rpx;
          font-weight: bold;
          color: #FFFFFF;
          margin-left: 20rpx;


          &:before {
            content: '￥';
            position: absolute;
            top: 50%;
            transform: translateY(-50%);
            left: -25rpx;
            font-size: 25rpx;
          }
        }

        .coupon-face-z {
          font-size: 60rpx;
          font-weight: bold;
          color: #FFFFFF;
          margin-right: 20rpx;

          &:before {
            content: '折';
            position: absolute;
            top: 15rpx;
            right: -25rpx;
            font-size: 20rpx;
          }
        }

        .coupon-condition {
          line-height: 21rpx;
          font-size: 22rpx;
          color: #FFFFFF;
        }

        .coupon-check {
          margin-top: 26rpx;
          width: 40rpx;
          height: 40rpx;
          box-sizing: border-box;

          .select-this {
            width: 40rpx;
            height: 40rpx;

          }

          .not-this {
            width: 40rpx;
            height: 40rpx;
            background: #FFFFFF;
            border: 2rpx solid #E6E6E6;
            border-radius: 20rpx;
            box-sizing: border-box;
          }
        }

        .get-btn {
          width: 160rpx;
          height: 60rpx;
          background: #FFFFFF;
          border-radius: 30rpx;
          color: #2D2D2D;
          margin-top: 16rpx;
          padding: 0;
        }
      }
    }
  }
}

</style>

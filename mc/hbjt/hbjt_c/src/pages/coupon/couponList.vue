/**
* @author: houmouren
* @description: 优惠券列表页
* @date: 2023-08-01 11:45:15
*/
<template>
  <view class="coupon-list">
    <!-- description: tab-->
    <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
      <view class="list-bar">
        <view v-for="(tab,index) in tabLists" :key="tab.channelCode" class="tab-item" :id="tab.channelCode"
              :data-current="index"
              @click="chooseTab(tab)">
          <view class="tab-item-title" :class="tabIndex === tab.channelCode ? 'tab-item-title-active' : ''">
            {{ tab.serviceName }}
          </view>
          <view :class="tabIndex === tab.channelCode ? 'line-view' : ''"></view>
        </view>
      </view>
    </scroll-view>
    <!-- description: 列表-->
    <view class="coupon-list-all">

      <view
          v-for="(item, index) in couponList"
          :key="index"
          @tap="goDetailPage(item)"
          class="coupon center-horizontally"
          :style="{background:`url(${couponBackground[Number(tabIndex) > 2 ? (tabIndex-1) : item.couponType]})  no-repeat top/100%`}">
        <view class="left-block">
          <view class="tag-view">
            <view class="coupon-type center-all" :style="{background: item.couponType === 0 ? '#498BFC' : '#FDAE15'}">
              {{ item.couponType === 0 ? '满减券' : '折扣券' }}
            </view>
            <view class="coupon-type center-all type-view"
                  :style="{background: item.couponType === 0 ? '#498BFC' : '#FDAE15'}">{{
                item.businessType === 1 ? '楚道驿购券' : item.businessType === 2 ? '加油券' : item.businessType === 3 ? '充电券' : item.businessType === 101 ? '能源便利店券' : ''
              }}
            </view>
          </view>

          <view class="coupon-name">{{ item.couponName }}</view>
          <!--          <view class="coupon-astrict">144个服务区通用</view>-->
          <block v-if="tabIndex === '1'">
            <view class="coupon-date">{{ item.getEndTime }}<text class="ml10" />过期</view>
          </block>
          <block v-if="tabIndex === '2'">
            <view class="coupon-date">{{ item.useEndTime }}<text class="ml10" />过期</view>
          </block>
          <block v-if="tabIndex === '3'">
            <view class="coupon-date">{{ item.useTime }}<text class="ml10" />使用</view>
          </block>
          <block v-if="tabIndex === '4'">
            <view class="coupon-date">{{ item.useEndTime }}<text class="ml10" />过期</view>
          </block>
        </view>
        <view class="right-block centre-horizontal ">
          <view class="coupon-face-m pos-rlt"
                v-if="item.couponType === 0"
                :style="{fontSize:item.discount&&item.discount.length > 4 ? '36rpx':'60rpx'}">
            {{ item.discount }}
          </view>
          <view class="coupon-face-z pos-rlt"
                v-else
                :style="{fontSize:item.discount&&item.discount.length > 4 ? '36rpx':'60rpx'}">
            {{ Number(item.onSale*10).toFixed(1) }}
          </view>
          <view class="coupon-condition">满{{ item.min }}可用</view>
          <button
              v-if="tabIndex === '1' || tabIndex === '2'"
              class="get-btn center-all cu-btn"
              @click.stop="getCoupon(item,index)">
            {{ tabIndex === '1' ? '立即领取' : '去使用' }}
          </button>
        </view>
      </view>
    </view>

    <no-more :total="pageParams.total" :pageNum="pageParams.pageNo" :pageSize="pageParams.pageSize"/>
  </view>

</template>

<script>
import {getCouponList, receiveCoupon} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  name: "couponList",
  data() {
    return {
      tabIndex: '1',
      tabLists: [
        {
          serviceName: '待领取',
          channelCode: '1',
        }, {
          serviceName: '待使用',
          channelCode: '2',
        }, {
          serviceName: '已使用',
          channelCode: '3',
        }, {
          serviceName: '已过期',
          channelCode: '4'
        },
      ],
      pageParams: {
        pageNo: 1,
        pageSize: 20,
        total: 0,
      },
      couponList: [],
      couponBackground: {
        0: 'https://jtminio.chudaoyi.com/hbjt-prod/klhggp7sjgapfmt6px9t.png',
        1: 'https://jtminio.chudaoyi.com/hbjt-prod/apwcioinqrspxwutenn6.png',
        2: 'https://jtminio.chudaoyi.com/hbjt-prod/v7u8lxpzds0b4nk2nuh9.png',
        3: 'https://jtminio.chudaoyi.com/hbjt-prod/eolmqyysfmr56ub1g828.png',
      }
    }
  },
  methods: {
    chooseTab(tab) {
      this.tabIndex = tab.channelCode;
      this.pageParams.pageNo = 1;
      this.couponList.length = 0;
      this.getCoupons(true);
    },

    getCoupons(showLoading) {
      if (showLoading) {
        uni.showLoading();
      }
      const $this = this;
      getCouponList({
        tabType: this.tabIndex,
        pageNo: this.pageParams.pageNo,
        pageSize: this.pageParams.pageSize,
      }).then(((res) => {
        if (res.errno === 0) {
          $this.pageParams.total = res.data.total;
          if ($this.pageParams.pageNo > 1) {
            if (res.data.records.length === 0) {
              $this.pageParams.pageNo--;
            } else {
              $this.couponList.push(...res.data.records);
            }
          } else {
            $this.couponList = res.data.records;
          }

        }
      })).finally(() => {
        uni.hideLoading();
      })
    },

    /**
     * @description: 跳转详情
     * @date: 2023-08-11 14:31:32
     * @params: info
     */
    goDetailPage(info) {
      let id = '';
      if(this.tabIndex === '1'){
        id = info.couponId;
      }else if(this.tabIndex === '2'){
        id = info.useId;
      }else{
        return
      }
      uni.navigateTo({
        url: `/pages/coupon/couponDetail?couponId=${id}&couponState=${this.tabIndex}`,
      })
    },

    /**
     * @description: 领取操
     * @date: 2023-08-11 14:31:20
     * @params: info
     */
    getCoupon:throttle(function (info,index){
      const $this = this;
      if(this.tabIndex === '1'){//领券
        receiveCoupon({
          couponId: info.couponId,
        }).then(res => {
          if (res.errno === 0) {
            this.couponList.slice(index,1);
            uni.showToast({
              title: '领取成功',
              icon: 'success'
            })
            if(!res.data){
              $this.couponList.splice(index,1)
            }
          }
        })
      } else {
        //去使用
        if (info.businessType === 3) {
          uni.navigateToMiniProgram({
            appId: 'wx215704b67d86b274',
            path: 'pages/index/index'
          })
        } else {
          if (info.checkType === 1) {
            uni.switchTab({
              url: '/pages/index/shop'
            })
          } else {
            this.goDetailPage(info)

          }
        }
      }

    })
  },

  onLoad(options) {
    this.tabIndex = options.tabIndex
  },
  onShow(){
    this.getCoupons(true);
  },
  onReachBottom() {
    this.pageParams.pageNo += 1;
    this.getCoupons();

  }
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
      background: url("https://jtminio.chudaoyi.com/hbjt-prod/d1li3thwlpf4opd8hqkq.png") no-repeat top/100%;
      height: 14rpx;
      width: 40rpx;
      margin: 0 auto;
      z-index: 999;
    }
  }

  .ml10{
    margin-left: 10rpx;
  }
  .coupon-list-all {
    margin: 0 20rpx;
    .coupon {
      width: 710rpx;
      height: 220rpx;
      border-radius: 20rpx;
      margin-bottom: 20rpx;

      .left-block {
        width: 490rpx;
        height: 220rpx;
        padding: 30rpx 36rpx 0;
        display: flex;
        flex-direction: column;

        .tag-view {
          display: flex;

          .type-view {
            margin-left: 10rpx;
            padding: 0 10rpx;
          }
        }

        .coupon-type {
          min-width: 82rpx;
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

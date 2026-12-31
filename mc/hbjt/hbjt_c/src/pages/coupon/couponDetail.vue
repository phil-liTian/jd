/**
* @author: houmouren
* @description: 优惠券详情
* @date: 2023-08-01 15:49:54
*/

<template>
  <view class="coupon-detail" v-if="showView">
    <!-- description: 优惠券-->
    <view
        class="coupon center-horizontally"
        :style="{background:`url(${couponBackground[coupon.couponType]})  no-repeat top/100%`}">
      <view class="left-block">
<!--        <view class="coupon-type center-all" :style="{background: coupon.couponType === 0 ? '#498BFC' : '#FDAE15'}">-->
<!--          {{ coupon.couponType === 0 ? '满减券' : '折扣券' }}-->
<!--        </view>-->
        <view class="tag-view">
            <view class="coupon-type center-all" :style="{background: coupon.couponType === 0 ? '#498BFC' : '#FDAE15'}">
              {{ coupon.couponType === 0 ? '满减券' : '折扣券' }}
            </view>
            <view class="coupon-type center-all type-view"
                  :style="{background: coupon.couponType === 0 ? '#498BFC' : '#FDAE15'}">{{
                coupon.businessType === 1 ? '楚道驿购券' : coupon.businessType === 2 ? '加油券' : coupon.businessType === 3 ? '充电券' : coupon.businessType === 101 ? '能源便利店券' : ''
              }}
            </view>
          </view>
        <view class="coupon-name">{{ coupon.couponName }}</view>
        <!--          <view class="coupon-astrict">144个服务区通用</view>-->
        <block v-if="couponState === '1'">
          <view class="coupon-date">{{ coupon.getEndTime }}
            <text class="ml10"/>
            过期
          </view>
        </block>
        <block v-if="couponState === '2'">
          <view class="coupon-date">{{ coupon.useEndTime }}
            <text class="ml10"/>
            过期
          </view>
        </block>
      </view>
      <view class="right-block centre-horizontal ">
        <view class="coupon-face-m pos-rlt"
              v-if="coupon.couponType === 0"
              :style="{fontSize:coupon.discount.length > 4 ? '36rpx':'60rpx'}">
          {{ coupon.discount }}
        </view>
        <view class="coupon-face-z pos-rlt"
              v-else
              :style="{fontSize:coupon.discount.length > 4 ? '36rpx':'60rpx'}">
          {{ Number(coupon.onSale * 10).toFixed(1) }}
        </view>
        <view class="coupon-condition">满{{ coupon.min }}可用</view>
        <button
            v-if="couponState === '1' || couponState === '2' && coupon.checkType === 1"
            class="get-btn center-all cu-btn"
            @click.stop="goDoSomething()">
          {{ couponState === '1' ? '立即领取' : '去使用' }}
        </button>
      </view>
    </view>
    <!-- description: 类型-->
    <view class="coupon-type-title">
      <text>优惠券类型：</text>
      <view class="center-horizontally">
        {{ coupon.checkType === 1 ? '线上' : '线下' }}券
        {{ coupon.businessType === 1 ? '楚道驿购券' : coupon.businessType === 2 ? '加油券' : coupon.businessType === 3 ? '充电券' : coupon.businessType === 101 ? '能源便利店券' : '' }}
      </view>
    </view>

    <!-- description: 二维码-->
    <view class="qr-code center-all" v-if="coupon.checkType === 2 && couponState === '2'">
      <text>待使用</text>
      <image :src="qrImg"></image>
    </view>

    <!-- description: 优惠券说明-->
    <view class="coupon-explain">
      <text>优惠券说明：</text>
      <textarea
          :disabled="true"
          placeholder="暂无说明"
          auto-height
          :disable-default-padding="true"
          maxlength="500"
          v-model="coupon.instructions">

      </textarea>
    </view>

    <!-- description: 底部按钮-->
    <view class="footer-btn centre-horizontal" v-if="coupon.checkType === 1">
      <button class="cu-btn" @tap="goDoSomething()">{{ couponState === '1' ? '立即领取' : '去使用' }}</button>
    </view>

    <!--充电桩券-->
    <view class="footer-btn centre-horizontal" v-if="coupon.businessType === 3 && couponState === '2'">
      <button class="cu-btn" @tap="toChargingMini()">去使用</button>
      <view class="tip">具体优惠信息请在楚道驿能查看</view>
    </view>

  </view>
</template>

<script>
import qrcode from "@/common/utils/weapp-qrcode.js"
import {throttle} from "@/common/util";
import {getWaitingGetDetail, getWaitingUseDetail, receiveCoupon} from "@/common/requestUtil/api";

export default {
  name: "couponDetail",
  data() {
    return {
      qrImg: '',
      orderNumber: '09012',
      couponBackground: {
        0: 'https://jtminio.chudaoyi.com/hbjt-prod/klhggp7sjgapfmt6px9t.png',
        1: 'https://jtminio.chudaoyi.com/hbjt-prod/apwcioinqrspxwutenn6.png',
        2: 'https://jtminio.chudaoyi.com/hbjt-prod/v7u8lxpzds0b4nk2nuh9.png',
        3: 'https://jtminio.chudaoyi.com/hbjt-prod/eolmqyysfmr56ub1g828.png',
      },
      couponId: '',
      couponState: '1',
      coupon: {
        id: '', //优惠券id
        couponType: '', //优惠券类型，0是满减券，1是折扣券
        couponName: "", //优惠券名称
        couponImg: '', //图片没有这个字段
        useStartTime: '', //可用开始时间
        useEndTime: '', //可用结束时间
        getStartTime: "", //领券开始时间
        getEndTime: "", //领券截至时间
        min: '', //最少消费金额才能使用优惠券-消费门槛
        discount: '', //满减面值
        goodsUseType: '', //限制使用范围 0：无限制 1：品类 2：品牌 3：指定商品
        get: '',//领取按钮状态是否可领取
        instructions: ''
      },
      showView: false
    }
  },
  methods: {

    setTitle() {
      uni.setNavigationBarTitle({
        title: this.couponState === '1' ? '待领取优惠券' : '待使用优惠券'
      })
    },

    /**
     * @description: 优惠券详情未领取
     * @date: 2023-08-11 16:31:04
     * @params:
     */
    getWaitingGetDetails() {
      const $this = this;
      uni.showLoading();
      getWaitingGetDetail({
        couponId: this.couponId,
      }).then(({data}) => {
        $this.coupon = {...data}
        if ($this.coupon.checkType === 2) {
          $this.createErcode($this.coupon.id);
        }
      }).finally(() => {
        uni.hideLoading();
        $this.showView = true;
      })
    },

    /**
     * @description: 优惠券详情未使用
     * @date: 2023-08-11 16:31:15
     * @params:
     */
    getWaitingUseDetails() {
      uni.showLoading();
      const $this = this;
      getWaitingUseDetail({
        couponId: this.couponId,
      }).then(({data}) => {
        $this.coupon = {...data}
        $this.couponState = '2';
        if ($this.coupon.checkType === 2) {
          $this.createErcode($this.coupon.id);
        }
      }).finally(() => {
        uni.hideLoading();
        this.showView = true;

      })
    },
    goDoSomething: throttle(function () {
      if (this.couponState === '1') { //领取
        this.getCouponList()
      } else { //去使用
        if (this.coupon.businessType === 3) {
          this.toChargingMini()
        } else {
          uni.switchTab({
            url: '/pages/index/shop'
          })
        }
      }
    }),

    toChargingMini: throttle(function () {
      uni.navigateToMiniProgram({
        appId: 'wx215704b67d86b274',
        path: 'pages/index/index'
      })
    }),

    /**
     * @description: 领取
     * @date: 2023-08-11 14:31:20
     * @params: info
     */
    getCouponList() {
      const _this = this;
      console.log(this)
      uni.showLoading();
      receiveCoupon({
        couponId: this.couponId,
      }).then(res => {
        if (res.errno === 0) {

          uni.showToast({
            title: '领取成功',
            icon: 'success'
          })
          const instructionsTemp = _this.coupon.instructions
          _this.coupon = res.data.userCoupon;
          _this.coupon.checkType = res.data.userCoupon.couponLineType;
          _this.couponState = '2';
          _this.coupon.instructions = instructionsTemp
          if (_this.coupon.checkType === 2) {
            _this.couponId = res.data.userCoupon.useId;
            _this.createErcode(_this.coupon.id);
          }
          _this.setTitle()

          // _this.getWaitingUseDetails();
        }
      }).finally(() => {
        uni.hideLoading();
      })
    },

    /**
     * @description: 生成二维码
     * @date: 2023-08-12 10:04:27
     * @params:
     */
    createErcode(couponId) {
      this.qrImg = qrcode.drawImg(JSON.stringify(couponId), {
        typeNumber: 4,
        errorCorrectLevel: 'M',
        size: 500
      })
    }
  },
  onLoad(options) {
    this.couponId = options.couponId;
    this.couponState = options.couponState;
    if (options.couponState === '1') {
      this.getWaitingGetDetails();
    } else {
      this.getWaitingUseDetails();
    }
    this.setTitle()
  },

}
</script>

<style lang="scss" scoped>
.coupon-detail {
  padding: 30rpx 20rpx;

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

  .coupon {
    width: 710rpx;
    height: 220rpx;
    border-radius: 20rpx;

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

  .ml10 {
    margin-left: 10rpx;
  }

  .qr-code {
    width: 710rpx;
    height: 424rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    flex-direction: column;
    margin-top: 22rpx;

    text {
      margin-bottom: 20rpx;
      font-size: 32rpx;
      font-weight: bold;
      color: #2D2D2D;
    }

    image {
      width: 270rpx;
      height: 270rpx;
    }
  }

  .coupon-explain {
    margin-top: 32rpx;
    padding-bottom: 200rpx;

    text {
      font-size: 30rpx;
      font-weight: bold;
      color: #2D2D2D;
    }

    textarea {
      width: 650rpx;
      background: #FFFFFF;
      border-radius: 20rpx;
      margin-top: 21rpx;
      font-size: 24rpx;
      color: #666666;
      padding: 25rpx 30rpx;
      z-index: 10;
      box-sizing: content-box;
    }
  }

  .coupon-type-title {
    margin-top: 31rpx;

    text {
      font-size: 30rpx;
      font-weight: bold;
      color: #2D2D2D;
    }

    view {
      width: 710rpx;
      height: 70rpx;
      background: #FFFFFF;
      border-radius: 20rpx;
      margin-top: 21rpx;
      font-size: 24rpx;
      color: #666666;
      padding-left: 30rpx;
    }
  }

  .footer-btn {
    width: 750rpx;
    height: 160rpx;
    background: #FFFFFF;
    position: fixed;
    bottom: 0;
    left: 0;
    z-index: 999;

    button {
      width: 500rpx;
      height: 70rpx;
      background: #3388FF;
      border-radius: 10rpx;
      font-size: 26rpx;
      font-weight: 500;
      color: #FFFFFF;
      margin-top: 20rpx;
    }

    .tip {
      font-size: 22rpx;
      color: #666666;
    }
  }
}

</style>

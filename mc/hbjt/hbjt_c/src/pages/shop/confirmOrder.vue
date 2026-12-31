<template>
  <view class="confirm-order">
    <view class="address-view">
      <view class="service-icon"></view>
      取货：{{ shopInfo.serviceName }}
    </view>

    <view class="order-view">
      <view class="title">{{ shopInfo.shopName }}
        <view class="tel" @tap="toCall" v-if="shopInfo.tel"></view>
      </view>

      <view class="o-goods-view">
        <scroll-view
            class="scroll-goods-list"
            :scroll-x="true"
            :show-scrollbar="false">
          <view class="goods-list">
            <view class="img-view" v-for="(item,index) in cartList" :key="index">
              <image class="img" mode="aspectFill" :src="item.goodsPicUrl?item.goodsPicUrl:defaultImg"></image>
              <view class="g-num">X{{ item.goodsCount }}</view>
            </view>
          </view>
        </scroll-view>
        <view class="all-num" @tap="ifOrderList = true">
          共{{ cartNum }}件
          <view class="arrow-right"/>
        </view>
      </view>

      <view class="dis-view">
        <view class="dis-item">
          <view class="dis-text-0">已优惠</view>
          <view class="dis-text-1 dis-text-2">
            <text style="font-size: 22rpx">￥</text>
            {{ couponPrice }}
          </view>
        </view>

        <view class="dis-item">
          <view class="dis-text-0">小计</view>
          <view class="dis-text-1">
            <text style="font-size: 22rpx">￥</text>
            {{ totalPrice }}
          </view>
        </view>

      </view>

    </view>
    <view class="dis-view dis-view-2" v-if="!paySuccess">
      <view class="dis-item">
        <view class="dis-text-0">优惠券</view>

        <view class="dis-text-1" style="align-items: center" v-if="couponPrice>0" @click="toCouponList">

          <block v-if="couponInfo.couponType==0">
            满{{ couponInfo.min }}-{{ couponInfo.discount }}
          </block>
          <block v-else>
            满{{ couponInfo.min }}打{{ Number(couponInfo.onSale * 10).toFixed(1) }}折
          </block>

          <view class="arrow-right"/>
        </view>

        <view class="dis-text-3" v-else>当前无可用优惠券</view>

      </view>

      <view class="dis-item">
        <view class="dis-text-0">发票</view>
        <view class="dis-text-3">该店不支持线上开票请联系商家</view>
      </view>

    </view>


    <view class="to-pay-view" v-if="!paySuccess">
      <view class="to-pay-body">
        <view class="price-view">
          <view class="price-1">
            <text style="font-size: 22rpx;font-weight: normal">合计</text>
            <text style="font-size: 22rpx">￥</text>
            {{ totalPrice }}
          </view>
          <view class="price-3" v-if="couponPrice>0">
            <text style="font-size: 22rpx">已优惠</text>
            <text style="font-size: 18rpx">￥</text>
            {{ couponPrice }}
          </view>
        </view>
        <button class="to-buy-btn cu-btn" @tap="toConfirm">
          去支付
        </button>
      </view>
    </view>


    <view class="qr-view" v-if="paySuccess">
      <view class="qr-title">使用凭证</view>

      <view class="o-view">
        <view class="use-number" v-if="orderInfo.orderVoucher">
          {{ orderInfo.type == 0 ? 'A' : orderInfo.type == 2 ? 'R' : '' }}{{ orderInfo.orderVoucher }}
        </view>
        <image class="qr-img" :src="qrImg"></image>
        <view class="order-number">订单号：{{ orderInfo.orderCode }}</view>

      </view>

      <view class="line-view">
        <view class="c-left"></view>
        <view class="c-line"></view>
        <view class="c-right"></view>
      </view>

      <view class="tip-view">
        <view>您可以随时在“我的-我的订单”中查看券码</view>
        <view>请妥善保管好您的券码，不要泄露</view>
      </view>

    </view>

    <view class="order-goods-view" v-if="ifOrderList" @tap.stop="closeList">
      <view class="l-view">
        <view class="l-title" @tap.stop="">订单清单
          <view class="l-close" @tap.s.stop="closeList"></view>
        </view>

        <view class="l-goods-list" @tap.stop="">
          <view class="goods-item" v-for="(item,index) in cartList" :key="index">
            <image class="goods-img" :src="item.goodsPicUrl?item.goodsPicUrl:defaultImg"></image>
            <view class="goods-info">
              <view class="goods-name">{{ item.goodsName }}</view>
              <view class="goods-bottom">
                <view class="goods-price">
                  <text style="font-size: 22rpx">￥</text>
                  {{ item.goodsPrice }}
                </view>

                <view class="price-2">
                  <view style="font-size: 18rpx">￥</view>
                  {{ item.goodsPrice }}
                </view>
              </view>
            </view>

            <view class="g-nums">x{{ item.goodsCount }}</view>
          </view>
        </view>


      </view>

    </view>

  </view>
</template>

<script>

import qrcode from "@/common/utils/weapp-qrcode.js"
import {throttle, funCalc, accSub, multiplyDown} from "@/common/util";
import {creatOrder, orderpay, orderDetail} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      qrImg: '',

      ifOrderList: false,

      paySuccess: false,//是否支付成功

      //店铺信息
      shopInfo: {
        shopId: '',
        shopName: '',
        serviceName: '',
        serviceAreaWay: '',
        tel: ''
      },

      cartList: [],
      shopType: '',

      cartNum: 0,
      price: 0,//总价
      couponPrice: 0,//优惠价
      totalPrice: 0,//优惠后价格

      couponInfo: {},//优惠券信息

      userCouponId: "",
      ids: [],
      orderId: '',

      orderInfo: {
        orderVoucher: '',
        type: '',
        orderCode: ''
      },
      defaultImg: this.$defaultImg
    }
  },
  methods: {
    calc() {
      this.cartNum = 0
      this.price = 0
      this.couponPrice = 0
      this.totalPrice = 0
      this.ids = []

      this.cartList.forEach(item => {

        this.ids.push(item.id)

        //总价
        this.price = funCalc([this.price, funCalc([item.goodsPrice, item.goodsCount], 2)], 1,)
        this.cartNum += item.goodsCount
      })


      this.calcCouponPrice()

      //优惠后价格
      this.totalPrice = accSub(this.price, this.couponPrice)

      uni.hideLoading()
    },

    calcCouponPrice() {
      if (!this.couponInfo.id) {
        return;
      }

      if (this.shopType != 2) return

      /**
       * couponType 0满减 1满折
       * goodsUseType 限制使用范围 0无限制 1品类 2品牌 3指定商品
       * min 门槛
       * discount 优惠金额
       * onSale 折扣
       */

      let discount = 0

      if (this.couponInfo.couponType == 0) {
        // if (this.couponInfo.goodsUseType == 0) {
        this.couponPrice = this.couponInfo.discount.toFixed(2)
        // } else if (this.couponInfo.goodsUseType == 3) {
        //   this.couponPrice = this.couponInfo.discount.toFixed(2)
        // }

      } else {
        if (this.couponInfo.goodsUseType == 0) {
          this.couponPrice = multiplyDown([this.price, accSub(1, this.couponInfo.onSale)])

        } else if (this.couponInfo.goodsUseType == 3) {
          let checkGoods = this.cartList.filter(item0 => (this.couponInfo.goodsUseIdList).includes(item0.goodsId))
          if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])) > Number(discount)) {
            this.couponPrice = multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])
          }
        } else if (this.couponInfo.goodsUseType == 2) {
          let checkGoods = this.cartList.filter(item0 => (this.couponInfo.goodsUseIdList).includes(item0.goodsBrandId))
          if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])) > Number(discount)) {
            this.couponPrice = multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])
          }
        } else if (this.couponInfo.goodsUseType == 1) {
          let checkGoods = this.cartList.filter(item0 => (this.couponInfo.goodsUseIdList).includes(item0.goodsCategoryId))
          if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])) > Number(discount)) {
            this.couponPrice = multiplyDown([this.getPrice(checkGoods), accSub(1, this.couponInfo.onSale)])
          }
        }
      }
    },
    getPrice(list) {
      let price = 0.00
      list.forEach(item => {
        price = funCalc([price, funCalc([item.goodsPrice, item.goodsCount], 2)], 1,)
      })
      return price
    },

    toConfirm: throttle(function () {
      let that = this

      uni.requestSubscribeMessage({
        tmplIds: ['JBzORycseIgnwCVV1VHj9rld0WEE4c0Sx4-9FLMYCoE'],
        complete(res) {
          console.log(res)
          uni.showLoading({
            mask: true
          });

          that.toPay()
        }
      })
    }),


    toPay() {
      let that = this

      let data = {
        shopType: this.shopType,
        orderSource: 0,
        orderType: this.shopType == 2 ? 0 : 2,
        shopId: this.shopInfo.shopId,
        userCouponId: this.userCouponId,
        carList: this.ids
      }

      creatOrder(data).then(res => {
        that.orderId = res.data.toString()
        that.toRefresh()
        orderpay({orderId: res.data}).then(payRes => {

          console.log('------------123132---')
          uni.requestPayment({
            provider: 'wxpay',
            timeStamp: payRes.data.timeStamp,
            nonceStr: payRes.data.nonceStr,
            package: payRes.data.packageValue,
            signType: payRes.data.signType,
            paySign: payRes.data.paySign,
            success: function (res) {
              uni.hideLoading()
              that.getOrderDetail();
              uni.showToast({
                title: '支付成功',
              });

              uni.setNavigationBarTitle({
                title: '购买成功'
              });

              that.paySuccess = true

            },
            fail: function (err) {
              uni.hideLoading()
              uni.showToast({
                title: '支付失败',
                icon: 'none'
              });

              setTimeout(() => {
                uni.redirectTo({
                  url: `/pages/order/orderDetails?orderId=${that.orderId}`
                })
              }, 1000);

            }
          });


        }).catch(err => {
          uni.showToast({
            title: '支付失败',
            icon: 'none'
          });

          setTimeout(() => {
            uni.redirectTo({
              url: `/pages/order/orderDetails?orderId=${that.orderId}`
            })
          }, 1000);


        });

      })

    },

    getOrderDetail() {
      uni.showLoading();
      let qrCode = parseInt(new Date().getTime() / 1000) + this.orderId
      this.qrImg = qrcode.drawImg(qrCode, {
        typeNumber: 4,
        errorCorrectLevel: 'M',
        size: 500
      })

      orderDetail({
        orderId: this.orderId,
      }).then((res) => {
        if (res.errno === 0) {
          this.orderInfo = res.data
        }
      }).finally(() => {
        uni.hideLoading();
      })
    },

    //刷新前一页
    toRefresh() {
      let pages = getCurrentPages();
      let prevPage = pages[pages.length - 2]?.$vm;
      prevPage ? prevPage.ifRefresh = true : ""
    },

    toCall() {
      uni.makePhoneCall({
        phoneNumber: this.shopInfo.tel
      });
    },

    closeList() {
      this.ifOrderList = false
    },

    toCouponList() {
      uni.navigateTo({
        url: `/pages/coupon/couponCheckList?checked=${this.couponInfo.id}`//选中的优惠券id
      })
    }
  },

  onLoad(options) {
    uni.setNavigationBarTitle({
      title: '确认订单'
    });
    this.shopInfo = uni.getStorageSync('shopInfo')

    uni.showLoading()
    this.shopType = options.shopType
    this.cartList = JSON.parse(options.cartList)

  },
  onShow() {
    if (this.shopType == 2) {
      this.couponInfo = getApp().globalData.couponInfo ? getApp().globalData.couponInfo : {}
      this.userCouponId = this.couponInfo.id ? this.couponInfo.id : ''
    }

    this.calc()

  },
}
</script>

<style lang="scss" scoped>
.confirm-order {
  padding: 30rpx 20rpx 0;
  color: #2d2d2d;

  .address-view {
    background: white;
    min-height: 88rpx;
    border-radius: 10rpx;
    display: flex;
    align-items: center;
    padding: 0 35rpx;
    margin: 10 30rpx;

    .service-icon {
      width: 29rpx;
      height: 34rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/rx427rx8oz7c47rpmzfc.png");
      background-repeat: no-repeat;
      background-size: 100%;
      margin-right: 18rpx;
    }

  }

  .order-view {
    background: white;
    padding: 15rpx 30rpx 30rpx;
    margin-top: 20rpx;
    border-radius: 20rpx;
    margin-bottom: 16rpx;

    .title {
      font-size: 32rpx;
      font-weight: bold;
      display: flex;
      align-items: center;
      justify-content: space-between;

      .tel {
        width: 61rpx;
        height: 61rpx;
        background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/eougy39xzezojngrhlvd.png");
        background-repeat: no-repeat;
        background-size: 100%;
      }
    }

    .o-goods-view {
      margin: 15rpx 0 30rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;

      .scroll-goods-list {
        width: 525rpx;

        .goods-list {
          display: flex;

          .img-view {
            background: #f2f2f2;
            width: 120rpx;
            height: 120rpx;
            margin-right: 13rpx;
            border-radius: 20rpx;
            position: relative;

            .img {
              width: 120rpx;
              height: 120rpx;
              border-radius: 20rpx;
            }

            .g-num {
              height: 20rpx;
              min-width: 36rpx;
              line-height: 20rpx;
              padding: 0 10rpx;
              background: #999999;
              color: white;
              font-size: 14rpx;
              text-align: center;
              position: absolute;
              left: 0;
              bottom: 0;
              border-bottom-left-radius: 20rpx;
              border-top-right-radius: 14rpx;
            }
          }
        }


      }


      .all-num {
        position: relative;
        display: flex;
        align-items: center;
        height: 100rpx;
      }


    }

  }

  .arrow-right {
    width: 10rpx;
    height: 17rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/79m7veg7pnt9szv64n0a.png");
    background-repeat: no-repeat;
    background-size: 100% 100%;
    margin-left: 9rpx;
  }

  .dis-view {
    .dis-item {
      display: flex;
      align-items: center;
      justify-content: space-between;

      &:last-child {
        margin-top: 20rpx
      }

      .dis-text-1 {
        font-weight: bold;
        font-size: 30rpx;
        display: flex;
        align-items: baseline;
      }

      .dis-text-2 {
        color: #f2270c;
      }

      .dis-text-3 {
        font-size: 22rpx;
        color: #999999;
      }


    }
  }

  .dis-view-2 {
    background: white;
    padding: 30rpx;
    border-radius: 20rpx;
  }


  .to-pay-view {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    width: 100vw;
    padding: 0 20rpx 0 50rpx;
    background-color: white;
    padding-bottom: constant(safe-area-inset-bottom);
    padding-bottom: env(safe-area-inset-bottom);

    .to-pay-body {
      height: 120rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;
    }


    .price-view {
      display: flex;
      flex-direction: column;


      .price-1 {
        font-size: 30rpx;
        font-weight: bold;
      }


      .price-3 {
        color: #f2270c;
        font-size: 24rpx;
      }


    }


    .to-buy-btn {
      width: 170rpx;
      height: 60rpx;
      padding: 0;
      font-size: 22rpx;
      font-weight: bold;
      background: #3388ff;
      color: white;
      border-radius: 10rpx;
    }

  }


  .order-goods-view {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    height: 100vh;
    width: 100vw;
    background: rgba(1, 1, 1, 0.5);
    z-index: 999;
    padding-bottom: constant(safe-area-inset-bottom);
    padding-bottom: env(safe-area-inset-bottom);

    .l-view {
      width: 100vw;
      background: white;
      height: 920rpx;
      position: absolute;
      bottom: 0;
      border-top-left-radius: 20rpx;
      border-top-right-radius: 20rpx;

      .l-title {
        font-size: 36rpx;
        font-weight: bold;
        height: 90rpx;
        line-height: 90rpx;
        text-align: center;
        position: relative;

        .l-close {
          position: absolute;
          right: 10rpx;
          top: 10rpx;
          width: 38rpx;
          height: 38rpx;
          background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/c7wp605f1peblk64kuq6.png");
          background-repeat: no-repeat;
          background-position: center;
          background-size: 18rpx 18rpx;
        }
      }

      .l-goods-list {
        overflow-y: scroll;
        height: 830rpx;
      }

      .goods-item {
        display: flex;
        align-items: center;
        padding: 20rpx 20rpx 0;


        &:last-child {
          padding-bottom: calc(constant(safe-area-inset-bottom) + 20rpx);
          padding-bottom: calc(env(safe-area-inset-bottom) + 20rpx);
        }

        .goods-img {
          background: #f2f2f2;
          width: 160rpx;
          height: 160rpx;
          border-radius: 10rpx;
        }

        .goods-info {
          height: 160rpx;
          width: 490rpx;
          padding: 10rpx 20rpx;
          display: flex;
          flex-direction: column;
          justify-content: space-between;
          font-weight: bold;
          color: #2d2d2d;

          .goods-name {
            overflow: hidden;
            text-overflow: ellipsis;
            display: -webkit-box;
            word-break: break-all;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
          }

          .goods-bottom {
            display: flex;
            align-items: baseline;

            .goods-price {
              font-weight: bold;
              font-size: 30rpx;
            }

            .price-2 {
              font-size: 24rpx;
              margin-left: 20rpx;
              color: #999999;
              text-decoration: line-through;
              display: flex;
              align-items: baseline;
            }
          }
        }

        .g-nums {
          color: #666666;
          height: 160rpx;
          width: 60rpx;
          padding-top: 10rpx;
          text-align: end;
        }
      }

    }


  }


  .qr-view {
    background: white;
    border-radius: 20rpx;
    margin-top: 20rpx;
    padding: 30rpx 0;

    .qr-title {
      font-size: 32rpx;
      font-weight: bold;
      margin-left: 30rpx;
    }

    .o-view {
      display: flex;
      flex-direction: column;
      align-items: center;

      .use-number {
        font-size: 32rpx;
        font-weight: bold;
      }

      .qr-img {
        width: 270rpx;
        height: 270rpx;
        margin-top: 25rpx;
      }

      .order-number {
        color: #666666;
        margin-top: 35rpx;
      }
    }

    .line-view {
      height: 60rpx;
      margin-top: 10rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;

      .c-left {
        background-color: #f2f2f2;
        height: 26rpx;
        width: 13rpx;
        border-radius: 0 13rpx 13rpx 0;
      }

      .c-right {
        background-color: #f2f2f2;
        height: 26rpx;
        width: 13rpx;
        border-radius: 13rpx 0 0 13rpx;
      }

      .c-line {
        width: 655rpx;
        height: 1rpx;
        border-top: 1rpx dashed #e6e6e6;
      }

    }

    .tip-view {
      color: #666666;
      text-align: center;
    }
  }

}
</style>

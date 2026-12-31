<template>
  <view class="shop-cart">

    <view class="goods-view" v-if="showGoods||showDiscount" @tap.stop="closePop">

      <view class="goods-view-0" v-if="showGoods">
        <view class="text-0" v-if="shopType==2">已减{{ couponPrice }}元</view>
        <view class="choose-all-view">
          <view class="v-0">
            <view class="v-0" @tap.stop="checkedAll">
              <view :class="ifcheckedAll?'checked':'checkbox'"/>
              <view class="all-text-0">全选</view>
            </view>
            <view class="all-text-1">（已选{{ cartNum }}件）</view>
          </view>

          <view class="del-all" @tap.stop="delAll" v-if="cartList.length">
            <view class="del-all-icon"></view>
            清空
          </view>
        </view>


        <scroll-view scroll-y="true" class="goods-list-view">

          <view class="goods-item" v-for="(item,index) in cartList" :key="index" @tap.stop="goDetail(item.goodsId)">
            <view class="check-view" @tap.stop="checkedItem(item,index)">
              <view :class="item.checked?'checked':'checkbox'"></view>
            </view>

            <image class="goods-img" :src="item.goodsPicUrl?item.goodsPicUrl:defaultImg"></image>
            <view class="goods-info">
              <view class="goods-name">{{ item.goodsName }}</view>
              <view class="goods-bottom">
                <view class="goods-price">
                  <text style="font-size: 22rpx">￥</text>
                  {{ item.goodsPrice }}
                </view>

                <view class="num-view" v-if="item.goodsCount>0">
                  <view class="reduce" @tap.stop="updataNum(item.goodsId,item.goodsCount-1,index)"></view>
                  <view class="number-view" @tap.stop="">
                    <view class="number-detail">{{ item.goodsCount }}</view>
                  </view>
                  <view class="plus" :class="{'plus-disable':item.goodsCount>=99}"
                        @tap.stop="updataNum(item.goodsId,item.goodsCount+1,index,$event)"></view>
                </view>

                <view class="plus-0" @tap.stop="updataNum(item.goodsId,item.goodsCount+1,index,$event)" v-else></view>

              </view>
            </view>
          </view>
        </scroll-view>
      </view>

      <view class="discount-view" v-if="showDiscount">

        <view class="dis-title">优惠明细</view>
        <view class="dis-item">
          <view class="dis-text-0">订单原价</view>
          <view class="dis-text-1">
            <text>￥</text>
            {{ price }}
          </view>
        </view>
        <view class="dis-item">
          <view class="dis-text-0">优惠减免</view>
          <view class="dis-text-1 dis-text-2">
            <text>￥</text>
            {{ couponPrice }}
          </view>
        </view>
        <view class="dis-item">
          <view class="dis-text-0">实际支付</view>
          <view class="dis-text-1">
            <text>￥</text>
            {{ totalPrice }}
          </view>
        </view>

      </view>

    </view>


    <view class="cart-view">
      <view class="cart-view-0">
        <view class="icon-num" @tap="goodsShow">
          <view class="cart-icon"></view>
          <uni-badge class="num-view" :text="cartNum"/>
        </view>

        <view class="price-view">
          <view class="price-view-0">
            <view class="price-1">
              <text style="font-size: 22rpx">￥</text>
              {{ totalPrice }}
            </view>
            <view class="price-2" v-if="shopType==2">
              <view style="font-size: 18rpx">￥</view>
              {{ price }}
            </view>
          </view>
          <block v-if="shopType==2">
            <view class="price-3" v-if="!showGoods && !showDiscount">已优惠{{ couponPrice }}</view>
            <view class="price-3 arrow-view" v-else @tap="discountShow">
              优惠明细
              <view :class="showDiscount?'arrow-down':'arrow-top'"></view>
            </view>

          </block>


        </view>
      </view>

      <button class="to-buy-btn" @tap="toConfirm" :class="cartNum>0?'cu-btn':'dis-btn'">
        去结算
      </button>

    </view>
    <cart-animation ref="cartAnimation"></cart-animation>

  </view>
</template>

<script>
import {throttle, funCalc, multiplyDown, accSub} from "@/common/util";
import {getCouponByShop} from "@/common/requestUtil/api";

export default {
  props: {
    num: {
      type: Number,
      default: 0
    },

    shopId: {
      type: String,
      default: ''
    },

    shopType: {
      type: String,
      default: ''
    },

    cartList: {
      type: Array,
      default: []
    },


  },

  data() {
    return {
      showGoods: false,
      showDiscount: false,
      allNum: 0,
      cartNum: 0,
      price: 0,//总价
      couponPrice: 0,//优惠价
      totalPrice: 0,//优惠后价格

      ifcheckedAll: true,
      couponList: [],
      couponId: '',
      couponInfo: {},
      defaultImg: this.$defaultImg
    }
  },
  watch: {
    async cartList(newVal, oldVal) {
      this.price = 0
      this.allNum = 0
      this.cartNum = 0
      this.couponPrice = 0
      this.totalPrice = 0

      this.cartList.forEach(item => {
        this.allNum += item.goodsCount

        if (item.checked) {
          //总价
          this.price = funCalc([this.price, funCalc([item.goodsPrice, item.goodsCount], 2)], 1,)

          //总数量
          this.cartNum += item.goodsCount
        }
      })

      this.ifcheckedAll = this.allNum == this.cartNum;

      await this.getCouponList();

      this.calcCouponPrice();


      //优惠后价格
      this.totalPrice = accSub(this.price, this.couponPrice)

    },
    shopId(newVal, oldVal) {
      // if (this.shopType == 2) this.getCouponList();
    }
  },

  methods: {

    //优惠券计算
    calcCouponPrice() {
      /**
       * couponType 0满减 1满折
       * goodsUseType 限制使用范围 0无限制 1品类 2品牌 3指定商品
       * min 门槛
       * discount 优惠金额
       * onSale 折扣
       */

      let useList = [] //可用的券
      let discount = 0.00

      let checkedCartList = this.cartList.filter(item => item.checked)

      this.couponList.forEach(item => {

        if (item.couponType == 0) {//满减

          if (item.goodsUseType == 0) {//无限制
            if (this.price >= item.min) {
              useList.push(item)
            }

          } else if (item.goodsUseType == 3) {//指定商品
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsId))
            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }
          } else if (item.goodsUseType == 2) {
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsBrandId))
            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }
          } else if (item.goodsUseType == 1) {
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsCategoryId))
            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }
          }

          // console.log((item.goodsUseType == 0 ? '无限制' : item.goodsUseType == 1 ? '品类' : item.goodsUseType == 2 ? '品牌' : item.goodsUseType == 3 ? '指定商品' : '') +
          //     '---满减：' + item.min + '-' + item.discount)

        } else {//满折
          if (item.goodsUseType == 0) {
            if (this.price >= item.min) {
              useList.push(item)
            }
          } else if (item.goodsUseType == 3) {
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsId))

            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }

          } else if (item.goodsUseType == 2) {
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsBrandId))
            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }

          } else if (item.goodsUseType == 1) {
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsCategoryId))
            if (this.getPrice(checkGoods) > item.min) {
              useList.push(item)
            }

          }

          // console.log((item.goodsUseType == 0 ? '无限制' : item.goodsUseType == 1 ? '品类' : item.goodsUseType == 2 ? '品牌' : item.goodsUseType == 3 ? '指定商品' : '') +
          //     '------满折：' + item.min + '-' + item.onSale)
        }
      })

      // console.log('---可用的券---', useList)

      useList.forEach(item => {
        if (item.couponType == 0) {

          if (Number(multiplyDown([item.discount, 1])) >= Number(discount)) {
            discount = multiplyDown([item.discount, 1])
            this.couponInfo = item
          }

        } else {
          if (item.goodsUseType == 0) {
            if (Number(multiplyDown([this.price, accSub(1, item.onSale)])) >= Number(discount)) {
              discount = multiplyDown([this.price, accSub(1, item.onSale)])
              this.couponInfo = item
            }
          } else if (item.goodsUseType == 3) {//指定商品
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsId))

            if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])) > Number(discount)) {
              discount = multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])
              this.couponInfo = item
            }
          } else if (item.goodsUseType == 2) {//品牌
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsBrandId))


            if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])) >= Number(discount)) {
              discount = multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])
              this.couponInfo = item
            }
          } else if (item.goodsUseType == 1) {//品类
            let checkGoods = checkedCartList.filter(item0 => (item.goodsUseIdList).includes(item0.goodsCategoryId))

            if (Number(multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])) >= Number(discount)) {
              discount = multiplyDown([this.getPrice(checkGoods), accSub(1, item.onSale)])
              this.couponInfo = item
            }
          }


        }


      })

      this.couponPrice = discount
      if (useList.length == 0) {
        this.couponInfo = {}
      }

      getApp().globalData.couponList = useList
      getApp().globalData.couponInfo = this.couponInfo

    },

    getPrice(list) {
      let price = 0.00
      list.forEach(item => {
        price = funCalc([price, funCalc([item.goodsPrice, item.goodsCount], 2)], 1,)
      })
      return price
    },

    checkedAll() {
      this.cartList.forEach(item => {
        item.checked = !this.ifcheckedAll
      })
      this.$emit('refreshCart', this.cartList)
      uni.setStorageSync('cartList', this.cartList);

    },
    checkedItem(item, index) {

      this.cartList[index].checked = !item.checked

      this.$emit('refreshCart', this.cartList)
      uni.setStorageSync('cartList', this.cartList);
    },


    updataNum: throttle(function (goodsId, goodsCount, index, event) {
      if (goodsCount >= 100) {
        return
      }
      if (goodsCount > 0) {
        this.$emit('updataNum', goodsId, goodsCount, -1, (result) => {
          if (event && result == 1) {
            this.$refs.cartAnimation.touchOnGoods(event);
          }
        })
      } else {
        this.$emit('delAll', [goodsId], -1, false)
      }
    }, 500),


    delAll() {
      let that = this
      let ids = []
      this.cartList.forEach(item => {
        ids.push(item.goodsId)
      })

      uni.showModal({
        title: '提示',
        content: '确认清空购物车？',
        success: function (res) {
          if (res.confirm) that.$emit('delAll', ids, -1, true)
        }
      });


    },


    toConfirm: throttle(function () {

      if (this.cartNum <= 0) {
        return
      }
      let cartList = this.cartList.filter(item => item.checked)
      uni.navigateTo({
        url: `/pages/shop/confirmOrder?shopType=${this.shopType}&cartList=${JSON.stringify(cartList)}`
      })
    }),

    goDetail(goodsId) {
      uni.navigateTo({
        url: `/pages/shop/goodsDetail?goodsId=${goodsId}&shopId=${this.shopId}&shopType=${this.goodsType}`
      })

    },
    goodsShow() {
      if (this.cartList.length <= 0) return
      this.showGoods = !this.showGoods
      this.showDiscount = false
    },

    discountShow() {
      this.showDiscount = !this.showDiscount
      this.showGoods = false
    },

    closePop() {
      this.showDiscount = false
      this.showGoods = false
    },

    /**
     * @description: 获取当前店铺优惠券
     * @date: 2023-08-14 15:05:17
     * @params:
     */
    async getCouponList() {
      const that = this;

      if (that.shopType != 2) return

      if (that.couponList.length > 0) return;

      await getCouponByShop({
        shopId: that.shopId
      }).then((res) => {
        if (res.errno === 0) {
          that.couponList = res.data;
        }
      })
    }
  },

  created() {
  },
}
</script>

<style lang="scss" scoped>
.shop-cart {
  width: 100vw;
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  margin: 0 auto;
  z-index: 999;
  //background-color: white;
  color: #2d2d2d;
  box-sizing: border-box;
  overflow: hidden;
  display: flex;
  flex-direction: column;

  .goods-view {
    height: 100vh;
    width: 100vw;
    background: rgba(1, 1, 1, 0.5);
    z-index: 9999;
    padding-bottom: constant(safe-area-inset-bottom);
    padding-bottom: env(safe-area-inset-bottom);

    .goods-view-0 {
      position: absolute;
      bottom: calc(constant(safe-area-inset-bottom) + 120rpx);
      bottom: calc(env(safe-area-inset-bottom) + 120rpx);
      border-top-left-radius: 20rpx;
      border-top-right-radius: 20rpx;
      background: white;

      .checkbox {
        height: 30rpx;
        width: 30rpx;
        border-radius: 50%;
        border: #007AFF solid 1rpx;
      }

      .checked {
        height: 30rpx;
        width: 30rpx;
        background: url(https://jtminio.chudaoyi.com/hbjt-prod/chl1mk9j49h1kdvuy0ec.png) no-repeat;
        background-size: 100% 100%;
      }

      .text-0 {
        border-top-left-radius: 20rpx;
        border-top-right-radius: 20rpx;
        background: #f2f7ff;
        color: #666666;
        font-size: 22rpx;
        height: 60rpx;
        line-height: 60rpx;
        text-align: center;
        border-bottom: #f2f2f2 solid 1rpx;
      }

      .choose-all-view {
        height: 90rpx;
        border-bottom: #e6e6e6 solid 1rpx;
        padding: 0 20rpx;
        display: flex;
        align-items: center;
        justify-content: space-between;

        .v-0 {
          display: flex;
          align-items: center;
          height: 100%;
        }

        .all-text-0 {
          font-weight: bold;
          margin-left: 20rpx;
        }

        .all-text-1 {
          font-size: 22rpx
        }

        .del-all {
          color: #666666;
          font-size: 22rpx;
          display: flex;
          align-items: center;
          height: 100%;

          .del-all-icon {
            width: 18rpx;
            height: 20rpx;
            background: url(https://jtminio.chudaoyi.com/hbjt-prod/dg241eveaxdyjoa06jzs.png) no-repeat;
            background-size: 100%;
            margin-right: 10rpx;
          }
        }

      }

      .goods-list-view {
        width: 100vw;
        background: white;
        height: 710rpx;

        .goods-item {
          display: flex;
          align-items: center;
          padding-top: 20rpx;

          .check-view {
            width: 70rpx;
            height: 100rpx;
            display: flex;
            justify-content: center;
            align-items: center;


          }


          &:last-child {
            padding-bottom: 20rpx
          }

          .goods-img {
            background: #f2f2f2;
            width: 160rpx;
            height: 160rpx;
            border-radius: 10rpx;
          }

          .goods-info {
            flex: 1;
            height: 160rpx;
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
              -webkit-line-clamp: 1;
              -webkit-box-orient: vertical;
            }

            .goods-bottom {
              display: flex;
              justify-content: space-between;

              .goods-price {
                font-weight: bold;
                font-size: 30rpx;
              }

              .plus-0 {
                width: 44rpx;
                height: 44rpx;
                border: 1rpx solid #e6e6e6;
                position: relative;
                border-radius: 50%;

                &:before {
                  background: #2d2d2d;
                  width: 14rpx;
                  height: 2rpx;
                  content: '';
                  position: absolute;
                  top: 50%;
                  left: 50%;
                  transform: translate(-50%, -50%);
                  border-radius: 1rpx;
                }

                &:after {
                  transform: rotate(90deg);
                  background: #2d2d2d;
                  width: 2rpx;
                  height: 14rpx;
                  content: '';
                  position: absolute;
                  top: 50%;
                  left: 50%;
                  transform: translate(-50%, -50%);
                  border-radius: 1rpx;
                }
              }

              .num-view {
                display: flex;
                width: 128rpx;
                height: 44rpx;
                border: 2rpx solid #e6e6e6;
                border-radius: 22rpx;

                .reduce {
                  width: 40rpx;
                  height: 100%;
                  border-right: 1rpx solid #e6e6e6;
                  position: relative;
                }

                .reduce:before,
                .plus:before {
                  width: 14rpx;
                  height: 2rpx;
                  content: '';
                  position: absolute;
                  top: 50%;
                  left: 50%;
                  transform: translate(-50%, -50%);
                  border-radius: 1rpx;
                  background: #C7C7C7;
                }

                .number-view {
                  width: 44rpx;
                  flex: 1;
                  height: 100%;
                  text-align: center;
                  height: 44rpx;
                  display: flex;
                  align-items: center;
                  justify-content: center;
                }

                .number-detail {
                  font-size: 22rpx;
                  line-height: 22rpx;
                  transform: translateY(-2rpx);
                }

                .plus {
                  width: 40rpx;
                  height: 100%;
                  border-left: 1rpx solid #e6e6e6;
                  position: relative;

                  &:before {
                    background: #2d2d2d;
                  }

                  &:after {
                    transform: rotate(90deg);
                    background: #2d2d2d;
                    width: 2rpx;
                    height: 14rpx;
                    content: '';
                    position: absolute;
                    top: 50%;
                    left: 50%;
                    transform: translate(-50%, -50%);
                    border-radius: 1rpx;
                  }
                }

                .plus-disable {
                  &:before {
                    background: #C7C7C7;
                  }

                  &:after {
                    background: #C7C7C7;
                  }
                }

              }
            }
          }
        }
      }

    }


    .discount-view {
      width: 100vw;
      height: 535rpx;
      position: absolute;
      bottom: calc(constant(safe-area-inset-bottom) + 120rpx);
      bottom: calc(env(safe-area-inset-bottom) + 120rpx);
      border-top-left-radius: 20rpx;
      border-top-right-radius: 20rpx;
      background: white;
      padding: 40rpx 20rpx 0;
      color: #2d2d2d;
      font-weight: bold;

      text {
        font-size: 22rpx;
      }

      .dis-title {
        color: #131313;
        font-size: 36rpx;
        text-align: center;
      }

      .dis-item {
        display: flex;
        height: 105rpx;
        align-items: center;
        justify-content: space-between;
        border-bottom: #e6e6e6 solid 1rpx;

        &:last-child {
          border-bottom: none
        }

        .dis-text-0 {

        }

        .dis-text-1 {
          font-size: 30rpx;
        }

        .dis-text-2 {
          color: #f2270c;
        }
      }

    }
  }


  .cart-view {
    width: 100vw;
    height: calc(constant(safe-area-inset-bottom) + 120rpx);
    height: calc(env(safe-area-inset-bottom) + 120rpx);
    padding: 0 20rpx 0 30rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
    background-color: white;
    border-top: #f2f2f2 solid 1rpx;
    padding-bottom: constant(safe-area-inset-bottom);
    padding-bottom: env(safe-area-inset-bottom);


    .cart-view-0 {
      display: flex;
      align-items: center;

      .icon-num {
        position: relative;

        .cart-icon {
          width: 60rpx;
          height: 57rpx;
          background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/ylhpatijymu0p7sc1sou.png");
          background-repeat: no-repeat;
          background-size: 100%;
        }

        .num-view {
          position: absolute;
          top: -15rpx;
          right: -10rpx;
        }
      }


      .price-view {
        display: flex;
        flex-direction: column;
        margin-left: 20rpx;

        .price-view-0 {
          display: flex;
          align-items: baseline;

          .price-1 {
            font-size: 30rpx;
            font-weight: bold;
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

        .price-3 {
          font-size: 24rpx;
          font-weight: bold;
        }

        .arrow-view {
          display: flex;
          align-items: center;
        }

        .arrow-top {
          margin-left: 7rpx;
          margin-top: 6rpx;
          width: 12rpx;
          height: 12rpx;
          border-top: 4rpx solid #2d2d2d;
          border-right: 4rpx solid #2d2d2d;
          transform: rotate(-45deg);
          -webkit-transform: rotate(-45deg);
          -ms-transform: rotate(-45deg);
        }


        .arrow-down {
          margin-left: 7rpx;
          content: "";
          border-right: 4rpx solid #2d2d2d;
          border-bottom: 4rpx solid #2d2d2d;
          width: 12rpx;
          height: 12rpx;
          transform: matrix(0.71, 0.71, -0.71, 0.71, 0, 0);
        }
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
      margin: 0;
    }

    .dis-btn {
      background: #999999;
    }


  }
}
</style>

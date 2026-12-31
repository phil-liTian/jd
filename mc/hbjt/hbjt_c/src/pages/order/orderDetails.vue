<template>
  <view class="order-details">
    <view class="address-view">
      <view class="service-icon"></view>
      取货：{{ orderInfo.serviceAreaName }}
    </view>

    <view class="order-view">
      <view class="title">{{ orderInfo.shopName }}
        <view class="tel" @tap="toCall" v-if="orderInfo.shopPhone"></view>
      </view>

      <view class="o-goods-view">
        <scroll-view
            class="scroll-goods-list"
            :scroll-x="true"
            :show-scrollbar="false">
          <view class="goods-list">
            <view class="img-view" v-for="(item,index) in orderInfo.goodsList" :key="index"
                  @tap.stop="toGoodsDetail(item.goodsId,item.type)">
              <image class="img" mode="aspectFill" :src="item.mainPic?item.mainPic:defaultImg"/>
              <view class="g-num">X{{ item.goodsCount }}</view>
            </view>
          </view>
        </scroll-view>
        <view class="all-num" @tap="ifOrderList = true" v-if="orderInfo.goodsCountSum">
          共{{ orderInfo.goodsCountSum }}件
          <view class="arrow-right"/>
        </view>
      </view>

      <view class="dis-view">
        <view class="dis-item">
          <view class="dis-text-0">已优惠</view>
          <view class="dis-text-1 dis-text-2">
            <text style="font-size: 22rpx">￥</text>
            {{ orderInfo.discountAmt }}
          </view>
        </view>

        <view class="dis-item">
          <view class="dis-text-0">小计</view>
          <view class="dis-text-1">
            <text style="font-size: 22rpx">￥</text>
            {{ orderInfo.payAmt }}
          </view>
        </view>

      </view>

    </view>
    <view class="status-view" v-if="status==0">

      <view class="order-number j-center">订单号：{{ orderInfo.orderCode }}</view>
      <view class="order-time j-center" style="font-weight: bold" v-if="showTime[0]">{{
          `${showTime[0]}:${showTime[1]}`
        }}
      </view>

    </view>
    <view class="status-view" v-if="status==1">

      <view class="status-text-0 j-center" v-if="orderInfo.season==3">
        该订单超时未核销，已关闭。
      </view>
      <view class="status-text-0 j-center" v-else>
        该订单已关闭，请重新选购下单
      </view>

      <view class="order-number j-center">订单号：{{ orderInfo.orderCode }}</view>
      <view class="order-time j-center">{{ orderTime }}</view>

    </view>

    <view class="status-view" v-if="status==5||status===6||status===7">
      <view class="status-text-0">
        <block v-if="status==5">待退款</block>
        <block v-if="status==6">订单已退款</block>
        <block v-if="status==7">商户已拒绝退款</block>

        <view class="dis-text-1">
          <text style="font-size: 22rpx">￥</text>
          {{ orderInfo.payAmt }}
        </view>
      </view>
      <view class="status-text-1">
        <block v-if="status==5">退款申请已提交，等待商家处理中。</block>
        <block v-if="status==6">退款金额将原路返回到支付账户中</block>
        <block v-if="status==7">请联系服务区或商家进行处理。</block>
      </view>
      <view class="status-text-1">订单号：{{ orderInfo.orderCode }}</view>
    </view>


    <view class="to-pay-view" v-if="status===0||status===2||status===3||status===4">
      <view class="to-pay-body" v-if="status===2||status===3">
        <button class="to-buy-btn cu-btn" @tap="toCcancelOrder">取消订单</button>
      </view>
      <view class="to-pay-body" v-if="status===4">
        <button class="to-buy-btn cu-btn" @tap="toApplyFor">申请退款</button>
      </view>
      <view class="to-pay-body" v-if="status===0">
        <button class="to-buy-btn to-buy-btn2 cu-btn" @tap="toCcancelOrder">取消订单</button>
        <button class="to-buy-btn to-buy-btn0 cu-btn" @tap="toConfirm">继续支付</button>
      </view>
    </view>


    <view class="qr-view" v-if="status==2||status==3||status==4">
      <view class="qr-title">核销凭证
        <view class="qr-status">{{ statusMap[orderInfo.status] }}</view>
      </view>

      <view class="o-view">
        <view class="use-number" v-if="orderInfo.orderVoucher">
          {{ orderInfo.type == 0 ? 'A' : orderInfo.type == 2 ? 'R' : '' }}{{ orderInfo.orderVoucher }}
        </view>
        <image class="qr-img" :src="qrImg" :class="{'gray':status==4}"></image>
        <view class="order-number">订单号：{{ orderInfo.orderCode }}</view>
        <view class="order-time">{{ orderTime }}</view>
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
          <view class="goods-item" v-for="(item,index) in orderInfo.goodsList" :key="index"
                @tap.stop="toGoodsDetail(item.goodsId,item.type)">
            <image class="goods-img" mode="aspectFill" :src="item.mainPic?item.mainPic:defaultImg"/>
            <view class="goods-info">
              <view class="goods-name">{{ item.goodsTitle }}</view>
              <view class="goods-bottom">
                <view class="goods-price">
                  <text style="font-size: 22rpx">￥</text>
                  {{ item.goodsPayPrice }}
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

    <view class="remind-view" v-if="ifRemind">
      <view class="remind-body">
        <view class="title-view">
          <view class="line"></view>
          <view class="title">友情提示</view>
          <view class="line"></view>
        </view>
        <view class="l-close" @tap.stop="cancelRefund"></view>

        <view class="des-view">
          <view>确认要发起退款吗？</view>
          <view>建议在退款前与商家进行联系~</view>
        </view>

        <view class="btn-view">
          <button class="btn btn-0 cu-btn" @tap="toOrderRefund">确认</button>
          <button class="btn btn-1 cu-btn" @tap="cancelRefund">取消</button>
        </view>

      </view>
    </view>

  </view>
</template>

<script>

import qrcode from "@/common/utils/weapp-qrcode.js"
import {throttle} from "@/common/util";
import {orderpay, orderDetail, cancelOrder, orderRefund} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      orderInfo: {
        serviceAreaName: '',
        shopName: '',
        goodsList: [],
        orderCode: '',
        shopPhone: '',
        goodsCountSum: '',
        orderVoucher: '',
        type: '',//0商超 2餐饮
        status: '',
        discountAmt: '',
        payAmt: '',
        season: ''//关闭原因 0:主动取消，1：15分钟，2：30分钟 3：24小时
      },
      status: '',

      orderTime: '',

      orderId: '',

      ifOrderList: false,
      qrImg: '',

      ifRemind: false,

      statusMap: {
        0: '待支付',
        1: '已关闭',
        2: '已付款',
        3: '待使用',
        4: '已完成',
        5: '待退款',
        6: '已退款',
        7: '已拒绝退款'
      },

      showTime: ["", ""],
      timeInterval: null,
      defaultImg: this.$defaultImg
    }
  },
  methods: {
    toConfirm: throttle(function () {
      let that = this

      uni.requestSubscribeMessage({
        tmplIds: ['JBzORycseIgnwCVV1VHj9rld0WEE4c0Sx4-9FLMYCoE'],
        complete(res) {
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
        orderId: this.orderId,
      };
      orderpay(data).then(payRes => {

        uni.requestPayment({
          provider: 'wxpay',
          timeStamp: payRes.data.timeStamp,
          nonceStr: payRes.data.nonceStr,
          package: payRes.data.packageValue,
          signType: payRes.data.signType,
          paySign: payRes.data.paySign,
          success: function (res) {
            console.log('success:' + JSON.stringify(res));
            uni.hideLoading()
            uni.showToast({
              title: '支付成功',
            });

            that.toRefresh()
            that.getOrderDetail()

          },
          fail: function (err) {
            console.log('fail:' + JSON.stringify(err));
            uni.hideLoading()
            uni.showToast({
              title: '支付失败',
              icon: 'none'
            });
          }
        });


      }).catch(err => {
        uni.hideLoading()
        uni.showToast({
          title: '支付失败',
          icon: 'none'
        });

      });


    },


    //订单详情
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
          this.status = this.orderInfo.status

          this.orderInfo.goodsCountSum = this.getCount(this.orderInfo.goodsList)


          switch (this.status) {
            case 0:
              uni.setNavigationBarTitle({
                title: '待支付订单'
              });
              this.getCountdown(this.orderInfo.createTime)
              break;
            case 1:
              this.orderTime = this.orderInfo.closeTime
              break;
            case 2:
            case 3:
              this.orderTime = this.orderInfo.payTime
              break;
            case 4:
            case 5:
              this.orderTime = this.orderInfo.completeTime
              break;
            case 6:
              this.orderTime = this.orderInfo.refundCompleteTime
              break;
            case 7:
              this.orderTime = this.orderInfo.refuseRefundTime
              break;
            default:
              break;
          }


        }
      }).finally(() => {
        uni.hideLoading();
      })
    },


    getCountdown(createTime) {
      const that = this;
      const endTime = (new Date(createTime).getTime() + 1000 * 60 * 15) / 1000;

      this.timeInterval = setInterval(() => {
        //获取当前时间戳并换算为秒做单位
        const current = Date.parse(new Date()) / 1000
        //时间戳相差多少秒
        let diff = endTime - current;
        //判断是否过时
        if (diff > 0) {
          let m = Math.floor(((diff % (3600 * 24)) % (60 * 60)) / 60)
          let s = Math.floor(diff % 60)
          m = m < 10 ? "0" + m : m;
          s = s < 10 ? "0" + s : s;
          that.showTime = [m, s]
        } else if (diff == 0) {
          that.showTime = ["00", "00"];
          clearInterval(this.timeInterval);
          that.status = 1
          that.orderInfo.season = 0
          that.orderTime = that.getYyMmDdHhMmSs(endTime);
          that.toRefresh()
          uni.setNavigationBarTitle({
            title: '订单详情'
          });
        }
      }, 1000)

    },

    /**
     * 格式化时间
     */
    getYyMmDdHhMmSs(endTime) {
      const date = new Date(parseInt(endTime) * 1000)
      const year = date.getFullYear()
      const month = date.getMonth() + 1
      const day = date.getDate()
      const hours = date.getHours()
      const minu = date.getMinutes()
      const second = date.getSeconds()
      const arr = [month, day, hours, minu, second]
      arr.forEach((item, index) => {
        arr[index] = item < 10 ? '0' + item : item
      })
      return (
          year +
          '-' +
          arr[0] +
          '-' +
          arr[1] +
          ' ' +
          arr[2] +
          ':' +
          arr[3] +
          ':' +
          arr[4]
      )
    },


    getCount(list) {
      let goodsCount = 0
      list.forEach(item => {
        goodsCount += item.goodsCount
      })
      return goodsCount
    },

    //取消订单
    toCcancelOrder() {
      let that = this
      uni.showModal({
        title: '提示',
        content: '确认取消订单？',
        success: function (res) {
          if (res.confirm) {
            uni.showLoading();

            cancelOrder({
              orderId: that.orderId,
            }).then((res) => {
              if (res.errno === 0) {
                uni.showToast({
                  title: '取消成功',
                })
              }
              that.toRefresh()
              that.getOrderDetail()
            }).catch((res) => {
            }).finally(() => {
              uni.hideLoading();
            })
          }
        }
      });


    },

    toApplyFor() {
      this.ifRemind = true
    },

    //退款
    toOrderRefund() {
      uni.showLoading();

      orderRefund({
        orderId: this.orderId,
      }).then((res) => {
        if (res.errno === 0) {
          uni.showToast({
            title: '申请成功',
          })
          this.toRefresh()
          this.getOrderDetail()
        }

      }).catch((res) => {
      }).finally(() => {
        this.cancelRefund()
        // uni.hideLoading();
      })
    },

    //刷新列表页
    toRefresh() {
      let pages = getCurrentPages();
      let prevPage = pages[pages.length - 2].$vm;

      if (pages[pages.length - 2].route == 'pages/order/myOrder') {
        prevPage.ifRefresh = true
      }
    },

    cancelRefund() {
      this.ifRemind = false
    },

    toGoodsDetail(goodsId, type) {
      uni.navigateTo({
        url: `/pages/shop/goodsDetail?goodsId=${goodsId}&shopId=${this.orderInfo.shopId}&shopType=${type}`
      })
    },


    toCall() {
      uni.makePhoneCall({
        phoneNumber: this.orderInfo.shopPhone
      });
    },

    closeList() {
      this.ifOrderList = false
    },

  },

  onLoad(options) {
    this.orderId = options.orderId

    this.getOrderDetail()
  },

  onUnload() {
    clearInterval(this.timeInterval);
  }

}
</script>

<style lang="scss" scoped>
.order-details {
  padding: 30rpx 20rpx 0;
  color: #2d2d2d;
  overflow-y: scroll;
  height: calc(100vh - constant(safe-area-inset-bottom) - 110rpx);
  height: calc(100vh - env(safe-area-inset-bottom) - 110rpx);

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
    margin: 20rpx 0;
    border-radius: 20rpx;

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


  .status-view {
    background: white;
    min-height: 143rpx;
    border-radius: 20rpx;
    margin-bottom: 20rpx;
    padding: 30rpx;
    display: flex;
    flex-direction: column;
    justify-content: space-between;

    .status-text {
      font-weight: bold;
      height: 100%;
      align-items: center;
      display: flex;
      justify-content: center;
    }

    .status-text-0 {
      font-weight: bold;
      display: flex;
      justify-content: space-between;
    }

    .j-center {
      display: flex;
      justify-content: center;
    }

    .status-text-1 {
      font-size: 22rpx;
      color: #999999;
    }

    .dis-text-1 {
      font-weight: bold;
      font-size: 30rpx;
      display: flex;
      align-items: baseline;
    }

    .order-number {
      color: #666666;
      margin-top: 10rpx;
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


  .to-pay-view {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    width: 100vw;
    padding: 0 20rpx 0 50rpx;
    background-color: white;
    border-top: #f2f2f2 solid 1rpx;
    padding-bottom: constant(safe-area-inset-bottom);
    padding-bottom: env(safe-area-inset-bottom);

    .to-pay-body {
      height: 110rpx;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .to-buy-btn {
      width: 500rpx;
      height: 70rpx;
      padding: 0;
      font-size: 26rpx;
      background: #3388ff;
      color: white;
      border-radius: 10rpx;
    }

    .to-buy-btn0 {
      width: 315rpx;
    }

    .to-buy-btn2 {
      width: 315rpx;
      background: white;
      color: #3388ff;
      border: #3388ff solid 1rpx;
      margin-right: 20rpx;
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
    padding: 30rpx 0;
    margin-bottom: 20rpx;

    .qr-title {
      display: flex;
      justify-content: space-between;
      align-items: center;
      font-size: 32rpx;
      font-weight: bold;
      padding: 0 30rpx;

      .qr-status {
        font-size: 26rpx;
        font-weight: normal;
        color: #f2270c;
      }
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

      .gray {
        filter: opacity(0.5);
      }

      .order-number {
        color: #666666;
        margin-top: 35rpx;
      }

      .order-time {
        color: #666666;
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


  .remind-view {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    height: 100vh;
    width: 100vw;
    background: rgba(1, 1, 1, 0.5);
    z-index: 9999;

    .remind-body {
      background: white;
      border-radius: 20rpx;
      width: 630rpx;
      height: 570rpx;
      margin: 50% auto 0;
      color: #2d2d2d;
      position: relative;

      .title-view {
        display: flex;
        align-items: center;
        justify-content: center;
        padding-top: 80rpx;

        .line {
          width: 60rpx;
          height: 2rpx;
          background: #2d2d2d;
        }

        .title {
          font-size: 36rpx;
          font-weight: bold;
          margin: 0 28rpx;
        }
      }

      .l-close {
        position: absolute;
        right: 20rpx;
        top: 20rpx;
        width: 38rpx;
        height: 38rpx;
        background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/c7wp605f1peblk64kuq6.png");
        background-repeat: no-repeat;
        background-position: center;
        background-size: 18rpx 18rpx;
      }

      .des-view {
        font-size: 30rpx;
        text-align: center;
        padding-top: 80rpx;
      }

      .btn-view {
        padding-top: 105rpx;
        text-align: center;

        .btn {
          width: 240rpx;
          height: 70rpx;
          padding: 0;
          font-size: 26rpx;
        }

        .btn-0 {
          border: #3388ff solid 1rpx;
          background: white;
          color: #3388ff;
          border-radius: 5rpx;
        }

        .btn-1 {
          background: #3388ff;
          color: white;
          border-radius: 5rpx;
          margin-left: 20rpx;
        }
      }

    }

  }

}
</style>

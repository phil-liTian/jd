<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="申请退款"></mc-head>
    <view class="aftersale" :style="wrapStyle">
      <view class="aftersale-head">
        <view class="goods dis_flex">
          <image class="left dis_flex" :src="goods.ProductPhoto"></image>
          <view class="right">
            <view class="name">{{ goods.ProductName }}</view>
            <view class="info dis_flex">
              <view class="money">
                <text v-if="goods.Points > 0">{{ goods.Points }}{{ jifen }}<text v-if="goods.SalePrice > 0">+</text></text>
                <text v-if="goods.SalePrice > 0">{{ goods.SalePrice }}元</text>
                <text v-if="goods.SalePrice <= 0 && goods.Points < 0">{{ goods.SalePrice }}元</text>
              </view>
              <text>×{{ goods.Quantity }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="aftersale-main">
        <view class="item dis_flex">
          <view class="left">申请数量</view>
          <view class="right money">
            <mc-count :v="maxLimit" countType="small" :min="goods.ProductSource3TP == 2 ? maxLimit : minLimit" :max="maxLimit" @callback="callbackA" :isTrue="goods.ProductSource3TP == 2 ? 'true' : false"></mc-count>
            <view class="moneytips" v-if="!goods.CanRefundSingle"><view class="tipsimage"></view>该商品不支持拆分数量退款</view>
          </view>
        </view>
        <view class="item dis_flex">
          <view class="left">退款金额</view>
          <view class="right money">
            <text v-if="allPoints > 0">{{ allPoints }}{{ jifen }}<text v-if="allPrice > 0">+</text></text>
            <text v-if="allPrice > 0">{{ allPrice }}元</text>
            <view class="moneytips" v-if="goods.ExpensesType != 0 && orderStatus == 2">运费（如有）将在整笔订单均退款完成后退还</view>
          </view>
        </view>
        <view class="item dis_flex">
          <view class="left">退款原因</view>
          <view class="right choice"
            ><text @tap="showrefundf"><text v-if="refundReason == ''">请选择></text>{{ refundReason }}</text></view
          >
        </view>
        <view class="item">
          <view class="left">退款说明</view>
          <textarea :placeholder="holderval" @blur="inforinput" auto-height placeholder-class="placeholderclass"></textarea>
        </view>
      </view>
    </view>
    <view class="fixb_btn">
      <view class="tip" v-if="goods.ProductSource3TP != 5">
        <view class="tit">提交后，将本单商品放回购物车中</view>
        <switch class="switch" :checked="switchCheced" @change="switchBtn"></switch>
      </view>
      <button :class="disabled ? 'disabled' : 'btn2'" :disabled="disabled" v-if="goods.IsAllowReturn" @tap="submit" style="width: 100%">提交申请</button>
      <button class="disabled" disabled="disabled" v-else @tap="submit">当前不支持售后</button>
    </view>

    <!-- 退款原因弹框 -->
    <view class="refund" v-if="showrefund" @tap="hiderefund">
      <view class="main" @tap.stop="catchtapfuc">
        <view class="title">退款原因</view>
        <scroll-view scroll-y style="max-height: 600rpx" catchtouchmove="true">
          <view class="list">
            <view
              v-for="(item, index) in refundarray"
              :key="index"
              :class="'item dis_flex ' + (seclectindex == index ? 'current' : '')"
              :data-selectreason="item.ApplyReasonName"
              @tap="selectrefund"
              :data-secletcindex="index"
              :currentval="item.ApplyReasonName"
            >
              <view class="item-name">{{ item.ApplyReasonName }}</view>
            </view>
          </view>
        </scroll-view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        orderId: '',
        orderDetailId: '',
        goods: {},
        maxLimit: 20,
        minLimit: 1,
        allPrice: 0,
        allPoints: 0,
        refundInput: '',
        refundReason: '',
        refundCount: 1,
        showrefund: false,
        disabled: true,
        seclectindex: -1,
        refundarray: [
          {
            ApplyReasonName: '七天无理由退换货',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '商品有破损',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '款式颜色不对',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '买多了/买错了',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '空包裹/少货',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '认为是假货',
            ApplyReasonId: 0,
          },
          {
            ApplyReasonName: '其他(请在下方退款说明中写明)',
            ApplyReasonId: 0,
          },
        ],
        switchCheced: true,
        //是否添加到购物车
        refundType: '',
        //1表示申请售后
        holderval: '如需特殊说明可在此处填写',
        orderStatus: 0,
        jifen: '',
      }
    },

    components: {},
    props: {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.orderId = options.orderId
      this.orderDetailId = options.orderDetailId
      this.orderStatus = options.orderStatus
      this.jifen = this.$store.getters.ext.jifen
      this.refundType = this.$common.isNullOrEmpty(options.refundType) ? '0' : options.refundType
      if (this.refundType == '1') {
        this.refundarray = ['商品损坏/包装脏污', '少/错商品', '发错货', '商品与页面描述不符', '价格变化', '不想要了', '质量问题', '其他']
      }
      this.getdata()
      this.getRefundReason()
    },
    methods: {
      switchBtn(e) {
        this.switchCheced = !this.switchCheced
      },
      async getRefundReason() {
        const res = await this.$axios({ url: `api/shopping/Order/GetApplyReason?_mid=${this.$store.getters.mid}&orderDetailId=${this.orderDetailId}`, data: {} })
        if (res?.d?.ApplyReasonList) {
          this.refundarray = res.d.ApplyReasonList
        }
      },

      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({ url: `api/shopping/Order/GetOrderDetailById?_mid=${this.$store.getters.mid}&orderDetailId=${this.orderDetailId}`, data: {} })
        if (res?.d) {
          uni.hideLoading()
          const data = res.d
          data.ProductPhoto = this.$common.formatImgUrl(data.ProductPhoto.replace('//i1.mallcoo.cn/', ''), 80 * 2, 80 * 2, 1, 100)
          data.SalePrice = parseFloat(data.SalePrice).toFixed(2)
          data.Points = parseFloat(data.Points).toFixed(2)
          const qtyLimit = res.d.MaxRefundQuantity //res.d.Quantity - res.d.BackQuantity;
          this.minLimit = qtyLimit > 0 ? (res.d.CanRefundSingle ? 1 : qtyLimit) : 0
          this.maxLimit = qtyLimit
          this.disabled = qtyLimit <= 0
          this.goods = data
          this.calculate(qtyLimit)
        } else {
          uni.hideLoading()
          this.$common.showToast(res?.e || '请求失败，请重试')
        }
      },
      //提交
      async submit() {
        if (this.$common.isNullOrEmpty(this.refundReason)) {
          this.$common.showToast('请选择退款原因')
          return
        }
        const url =
          'api/shopping/' +
          'Order/ApplyReturnOrder?_mid=' +
          this.$store.getters.mid +
          '&orderDetailId=' +
          this.orderDetailId +
          '&orderId=' +
          this.orderId +
          '&backQuantity=' +
          this.refundCount +
          '&returnNote=' +
          this.refundInput +
          '&returnReason=' +
          this.refundReason +
          '&returnReasonId=' +
          this.refundarray[this.seclectindex].ApplyReasonId +
          '&toShoppingCart=' +
          this.switchCheced
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1) {
          uni.showToast({
            title: '退款成功',
            icon: '',
            image: '',
            duration: 0,
            mask: true,
            success: (res1)=> {
              this.$common.goRoutePage({ url: `/v/shopping/order/applyrefunddetail?returnOrderId=${res.d.ID}&orderId=${res.d.OrderID}&isapplyrefund=true&shopid=${this.goods.ShopID}` })
            },
            fail: function (res) {},
            complete: function (res) {},
          })
          this.disabled = true
        } else {
          this.$common.showToast(res?.e || '请求失败，请重试')
        }
      },
      //退款原因输入
      inforinput: function (e) {
        var text = e.detail.value
        this.refundInput = text
      },
      //加减控件
      callbackA: function (e) {
        this.calculate(e.detail.count)
      },
      calculate: function (count) {
        const price = this.goods.SalePrice
        const points = this.goods.Points
        let total = parseFloat(count * price).toFixed(2)
        let totalPoints = parseFloat(count * points).toFixed(2)
        let showPost = false
        if (count == this.goods.Quantity - this.goods.BackQuantity) {
          totalPoints = this.goods.SubTotalPoints2
          total = this.goods.SubTotalPrice2
        }
        if (this.goods.MaxRefundQuantity == count) {
          showPost = this.goods.ShowPostFee
        }
        if (showPost) {
          total += this.goods.PostFee
        }
        this.goods.ShowPostFee1 = showPost
        this.refundCount = count
        this.allPrice = parseFloat(total).toFixed(2)
        this.allPoints = totalPoints
      },
      showrefundf() {
        this.showrefund = true
        this.holderval = ''
      },

      //隐藏弹框
      hiderefund() {
        this.showrefund = false
        this.holderval = '如需特殊说明可在此处填写'
      },
      catchtapfuc() {},
      selectrefund(e) {
        this.seclectindex = e.currentTarget.dataset.secletcindex
        this.refundReason = e.currentTarget.dataset.selectreason
        this.showrefund = false
        this.disabled = this.maxLimit <= 0
        this.holderval = this.$common.isNullOrEmpty(this.refundInput) ? '如需特殊说明可在此处填写' : ''
      },
    },
  }
</script>
<style lang="scss" scoped>
  .aftersale {
    .aftersale-head {
      padding: 20rpx 32rpx;
      margin-bottom: 20rpx;
      background: #fff;
      .goods {
        .left {
          width: 160rpx;
          height: 160rpx;
          border-radius: 8rpx;
          background: $bg-gray-color;
          image {
            width: 150rpx;
            margin: 0 auto;
          }
        }
        .right {
          width: 526rpx;
          padding-left: 32rpx;
          .name {
            overflow: hidden;
            color: #444;
            font-size: 32rpx;
            margin-bottom: 20rpx;
          }
          .info {
            color: #999;
            font-size: 24rpx;
            .money {
              color: $theme-color;
              font-size: 36rpx;
              flex: 1;
            }
          }
          .fail {
            display: inline-block;
            padding: 0 30rpx;
            background: rgba(247, 106, 73, 0.12);
            line-height: 40rpx;
            font-size: 24rpx;
            color: #f96942;
            font-weight: bold;
            margin-top: 10rpx;
            border-radius: 20rpx;
          }
        }
      }
    }
    .aftersale-main {
      background: #fff;
      padding: 0 32rpx;
      .item {
        padding: 32rpx 0;
        .left {
          flex: 1;
          font-size: 32rpx;
          color: $gray-500;
        }
        .money {
          color: $theme-color;
          font-size: 36rpx;
          position: relative;
          .moneytips {
            position: absolute;
            right: 0;
            bottom: -32rpx;
            color: #999;
            word-break: keep-all;
            white-space: nowrap;
            font-size: 22rpx;
            .tipsimage {
              background-image: url('https://i1.mallcoo.cn/sp_mall/65m8c599-9f6e-4314-9c53-f59b0497ffa6.png');
              width: 24rpx;
              height: 24rpx;
              background-size: cover;
              right: 270rpx;
              position: absolute;
            }
          }
        }
        .choice {
          text {
            font-size: 28rpx;
            color: $gray-300;
          }
        }
        textarea {
          margin: 30rpx 0;
          font-size: 32rpx;
        }
        .placeholderclass {
          color: $gray-200;
        }
      }
    }
  }
  .fixb_btn {
    display: flex;
    flex-direction: column;
    .tip {
      display: flex;
      justify-content: space-between;
      padding: 32rpx 0;
      align-items: center;
      .tit {
        font-size: 28rpx;
        color: #999999;
        letter-spacing: 0;
        text-align: right;
        line-height: 28rpx;
      }
    }
    button {
      padding: 24rpx;
    }
  }

  .refund {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.6);
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      animation: movetop 0.5s forwards;
      .title {
        text-align: center;
        font-size: 32rpx;
        color: #444;
        margin-bottom: 20rpx;
      }
      .list {
        .item {
          border-top: 1rpx solid $bg-gray-color;
          padding: 20rpx 0;
          min-height: 88rpx;
          .item-name {
            flex: 1;
            font-size: 32rpx;
            color: #444;
          }
          &.current {
            &::after {
              display: block;
              content: '';
              width: 10rpx;
              height: 40rpx;
              border-color: $theme-color;
              border-style: solid;
              border-width: 0 5rpx 5rpx 0;
              transform: rotate(45deg);
            }
          }
        }
      }
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
</style>

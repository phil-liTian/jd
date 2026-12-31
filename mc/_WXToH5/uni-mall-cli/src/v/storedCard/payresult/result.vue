<template>
  <view>
    <mc-head backdelta="1" homeurl="123" title="支付结果" backgroundValue="transparent"></mc-head>
    <view class="storedlist gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view class="list">
          <view class="item">
            <view class="m-box">
              <image class="img" :src="resultData.img"></image>
              <view class="tit">{{ resultData.tit }}</view>
              <view class="sub sub_gray" v-if="resultData.orderType == 2">系统稍后会进行充值</view>
              <view class="sub sub_green" v-if="resultData.orderType == 1 && resultData.price != ''"> ￥{{ resultData.price }}</view>
            </view>
            <view class="dis_flex storebtns">
              <button class="btn" @click="returnIndex">返回</button>
              <button class="btn btn_cur" @click="HandleNormBtn">{{ resultData.btnText }}</button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        id: 0,
        //订单id
        resultData: {
          img: '',
          tit: '',
          orderType: 0,
          price: '',
          btnText: '',
        },
      }
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.id = options.orderTradeNo
      this.getData()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      //获取订单信息
      async getData() {
        const res = await this.$axios({
          url: `api/prevaluecard/order/payResult`,
          data: {
            mallId: this.$store.getters.mid,
            orderTradeNo: this.id,
          },
        })

        if (res.m === 1) {
          if (res?.d?.data?.payOrderState == 3) {
            this.resultData = {
              status: 'success',
              tit: '支付成功',
              btnText: '查看订单',
              orderType: res.d.data.orderType,
              price: res.d.data.payOrderAmount,
              img: 'https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png',
            }
          } else {
            this.resultData = {
              status: 'fail',
              tit: '支付失败',
              btnText: '重新购买',
              orderType: 0,
              price: '',
              img: 'https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png',
            }
          }
        } else {
          this.resultData = {
            status: 'fail',
            tit: '支付失败',
            btnText: '重新购买',
            orderType: 0,
            price: '',
            img: 'https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png',
          }
        }
      },

      /**
       *查看订单
       */
      showOrder: function () {
        const url = `v/storedCard/storedlist/index${this.resultData.orderType != 0 ? `?orderType=${this.resultData.orderType}` : ''}`
        this.$common.goRoutePage({ url: url })
      },

      //处理
      HandleNormBtn() {
        if (this.resultData.status === 'fail') {
          this.returnIndex()
        } else {
          this.showOrder()
        }
      },

      /**
       * 返回储值卡首页
       *
       */
      returnIndex() {
        this.$common.goRoutePage({ url: `v/storedCard/storedlist/index` })
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import '../assets/common';
  .storedlist {
    .list {
      border-radius: 16rpx;
      .item {
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
        background-color: #fff;
        border-radius: 16rpx;
        padding: 24rpx 24rpx 48rpx;
        margin-bottom: 20rpx;
        .m-box {
          display: flex;
          justify-content: center;
          align-items: center;
          padding-bottom: 24rpx;
          margin: 64rpx;
          flex-direction: column;
          .img {
            width: 120rpx;
            height: 120rpx;
          }
          .tit {
            font-size: 24rpx;
            color: rgba(0, 0, 0, 0.85);
            letter-spacing: 0;
            margin: 24rpx 0;
          }
          .sub {
            &_gray {
              font-size: 24rpx;
              color: #909399;
            }
            &_green {
              font-size: 28rpx;
              color: $theme-color;
            }
          }
        }
      }
    }
  }
</style>

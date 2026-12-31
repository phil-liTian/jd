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
              <!-- <view class="sub sub_gray" v-if="resultData.orderType == 2">充值中，请稍后</view> -->
              <view class="sub sub_green" v-if="resultData.orderType == 1 && resultData.price != ''"> ￥{{ resultData.price }}</view>
            </view>
            <view class="dis_flex storebtns">
              <button class="btn" data-url="/v/alipayfund/fundlist" @click="gotoPage">我的{{ fundname }}</button>
              <button class="btn btn_cur" data-url="/v/alipayfund/orderList" @click="gotoPage">查看订单</button>
            </view>
          </view>
        </view>
        <view class="recomment" @click="handlerecommentURL" v-if="recomment.img != '' && recomment.openRecPosition">
          <image class="reimg" :src="recomment.img"></image>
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
        orderNo: '',
        //订单id
        resultData: {
          img: '',
          tit: '',
          orderType: 0,
          price: '',
          btnText: '',
        },
        fundname: '',
        recomment: { img: '', url: '', openRecPosition: false },
      }
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.fundname = this.$common.getCookie(`${this.$store.getters.mid}_fundname`) || '专用金'
      this.id = options?.id
      this.orderNo = options?.orderno
      this.getData()
      this.getRecomment()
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
      handlerecommentURL: function () {
        this.$common.goRoutePage({ url: this.recomment.url, isH5: true })
      },
      //获取推荐位配置
      async getRecomment() {
        const res = await this.$axios({
          url: `api/alipaypvc/mallConfig/getByMallId`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.d?.bizCode === 1 && res.d?.data) {
          this.recomment = {
            img: this.$common.formatImgUrl(res.d.data.recPositionImage, 343 * 2, 174 * 2),
            url: res.d.data.sysfunctionResUrl,
            openRecPosition: res.d.data.openRecPosition,
          }
        }
      },
      //获取订单信息
      async getData() {
        const res = await this.$axios({
          url: `api/alipaypvc/order/getOne`,
          data: {
            mallId: this.$store.getters.mid,
            id: this.id,
            orderNo: this.orderNo,
          },
        })

        if (res.d?.bizCode === 1 && res.d?.data) {
          const result = res.d.data
          if (result?.orderStatus == 5) {
            this.resultData = {
              status: 'success',
              tit: '支付成功',
              btnText: '查看订单',
              orderType: 1,
              price: result.amount,
              img: 'https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png',
            }
          } else if (result.orderStatus == 4) {
            this.resultData = {
              status: 'fail',
              tit: '转入中，请稍后',
              btnText: '重新购买',
              orderType: 2,
              price: '',
              img: 'https://i1.mallcoo.cn/sp_mall/77k73c4b-bceb-4f29-a6ab-7e454ae1f569.png',
            }
          } else if (result.orderStatus == 1) {
            this.resultData = {
              status: 'fail',
              tit: '待支付',
              btnText: '重新购买',
              orderType: 2,
              price: '',
              img: 'https://i1.mallcoo.cn/sp_mall/77k73c4b-bceb-4f29-a6ab-7e454ae1f569.png',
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
    },
  }
</script>
<style lang="scss" scoped>
  @import './assets/common';
  .gl_hd {
    height: 200rpx;
  }
  .storedlist {
    .list {
      border-radius: 16rpx;
      margin: 32rpx;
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
    .recomment {
      margin: 32rpx;
      .reimg {
        width: 686rpx;
        height: 348rpx;
        border-radius: 16rpx;
      }
    }
  }
</style>

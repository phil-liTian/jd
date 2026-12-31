<template>
  <view>
    <mc-head title="支付结果"></mc-head>
    <view :style="wrapStyle" v-if="resultData">
      <mc-resulttip
        :statusText="resultData.statusText"
        :defaultBtnText="resultData.defaultBtnText"
        :primaryBtnText="resultData.primaryBtnText"
        @defaultevent="handleEvent(resultData.binddefaultevent)"
        @primaryevent="handleEvent(resultData.bindprimaryevent)"
        :iconType="resultData.iconType"
        :iconColor="resultData.iconColor"
      >
      </mc-resulttip>
    </view>
    <!--mc-poppay组件-->
    <mc-poppay ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        _oid: '',
        //订单id
        resultData: {},
        //web域名
        payOrder: null,
      }
    },

    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this._oid = options.oid
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
    },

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
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })

        var postData = {
          MallID: this.mid,
          OrderID: this._oid,
        }
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftPayOrder',
          data: postData,
        })
        if (res.m === 1) {
          uni.hideLoading()
          const payOrder = res.d
          const payStatus = payOrder.PayStatus
          let resultData = {}

          if (payStatus === 1) {
            resultData = {
              statusText: '支付中',
              defaultBtnText: '继续兑换',
              primaryBtnText: '查看订单',
              binddefaultevent: 'returnIndex',
              bindprimaryevent: 'showOrder',
              iconType: 'success',
              iconColor: '#45bb44',
            }
          } else if (payStatus == 2 || payStatus == 5) {
            resultData = {
              statusText: '支付成功',
              defaultBtnText: '继续兑换',
              primaryBtnText: '查看订单',
              binddefaultevent: 'returnIndex',
              bindprimaryevent: 'showOrder',
              iconType: 'success',
              iconColor: '#45bb44',
            }
          } else if (payStatus == 3 || payStatus == 4) {
            resultData = {
              statusText: '交易失败',
              defaultBtnText: '查看订单',
              primaryBtnText: '继续兑换',
              binddefaultevent: 'showOrder',
              bindprimaryevent: 'returnIndex',
              iconType: 'warn',
              iconColor: '#fd6a5f',
            }
          } else {
            resultData = {
              statusText: '支付失败',
              defaultBtnText: '查看订单',
              primaryBtnText: '重新支付',
              binddefaultevent: 'showOrder',
              bindprimaryevent: 'rePay',
              iconType: 'warn',
              iconColor: '#fd6a5f',
            }
          }
          this.resultData = Object.assign({}, this.resultData, resultData)
          this.payOrder = payOrder
        } else {
          uni.hideLoading()
          if (res.m === 320) {
            this.$common.goAuthPage({ url: this.pageUrl })
          } else {
            this.$common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          }
        }
      },
      handleEvent: function (e) {
        if (e === 'showOrder') {
          this.showOrder()
        } else if (e === 'returnIndex') {
          this.returnIndex()
        } else if (e === 'rePay') {
          this.rePay()
        }
      },
      /**
       *查看订单
       */
      showOrder: function () {
        this.$common.goRoutePage({
          url: '/v/marketing/gift/order/detail?rid=' + this._oid,
        })
      },

      /**
       * 返回积分换礼首页
       *
       */
      returnIndex: function () {
        this.$common.goRoutePage({ url: '/v/marketing/gift/index' })
      },

      /**
       * 重新支付
       */
      rePay: function () {
        if (this.payOrder) {
          this.$refs.popPay.accquireOrderInfo(this.payOrder.PayOrderId)
        } else {
          this.$common.showToast('重新支付失败')
        }
      },
    },
  }
</script>
<style scoped lang="scss">
  page {
    background: #fff;
  }
</style>

<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view :style="wrapStyle" v-if="resultData">
      <mc-resulttip
        :statusText="resultData.statusText"
        :btnCount="resultData.btnCount"
        :describeText="resultData.describeText"
        :defaultBtnText="resultData.defaultBtnText"
        @defaultevent="handleEvent(resultData.binddefaultevent)"
        :iconType="resultData.iconType"
        :iconColor="resultData.iconColor"
        :primaryBtnText="resultData.defaultBtnText"
        @primaryevent="handleEvent(resultData.binddefaultevent)"
      >
      </mc-resulttip>
    </view>
    <!--mc-poppay组件-->
    <mc-poppay ref="popPay"></mc-poppay>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        pageTitle: '',
        orderNo: '',
        payOrderID: '',
        //订单id
        resultData: null,
        //web域名
        payOrder: null,
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.orderNo = this.options.orderNo
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
    },
    methods: {
      async getdata() {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const postData = {
          MallID: this.$store.getters.mid,
          OrderNo: this.orderNo,
        }
        const res = await this.$axios({
          url: `a/vip/API/order/getpayresult`,
          data: postData,
        })
        if (res.m === 1) {
          uni.hideLoading()
          const it = res.d
          const payOrder = res.d
          let resultData = {}
          let stateDesc = '购买失败'
          let stateInfo = '购买失败，请重试或联系系统管理员'
          let buyCategoryDesc = '购买'
          let btntext = ''
          const title = it.Title
          if (it.BuyCategory === 2) {
            buyCategoryDesc = '续费'
          }

          if (it.BuyCategory === 3) {
            buyCategoryDesc = '兑换'
          }
          switch (it.PayOrderState) {
            case 1:
              stateDesc = '待支付'
              stateInfo = '您还未支付该订单，请去支付'
              btntext = '去支付'
              break
            case 2:
              stateDesc = '支付中'
              stateInfo = '订单支付中，请您稍等片刻'
              btntext = '支付中请稍等'
              break
            case 3:
              stateDesc = it.BuyCategory === 3 ? '兑换成功' : '购买成功'
              stateInfo = '您成功' + buyCategoryDesc + '了' + title + '，快去享受特权吧！'
              btntext = '查看' + title + '权益'
              break
            default:
              stateDesc = '购买失败'
              stateInfo = '订单支付异常，请重试或联系系统管理员'
              btntext = '重新' + buyCategoryDesc
              break
          }
          resultData = {
            statusText: stateDesc,
            describeText: stateInfo,
            defaultBtnText: btntext,
            binddefaultevent: 'returnIndex',
            iconType: 'success',
            iconColor: '$redtip-color',
            btnCount: 1,
          }
          this.resultData = resultData
          this.payOrder = payOrder
        } else {
          uni.hideLoading()
          if (res.m === 320) {
            this.$common.goAuthPage({ url: this.pageUrl })
          } else {
            this.$common.showToast(this.$common.isNullOrEmpty(res.e) ? '网络异常,请重试' : res.e)
          }
        }
      },
      handleEvent(funcname) {
        if (funcname === 'returnIndex') {
          this.returnIndex()
        }
      },
      /**
       *会员权益
       */
      returnIndex: function () {
        if (this.payOrder.PayOrderState == 3) {
          //支付成功
          this.$common.goRoutePage({
            url: `/v/home/payvip/index`,
            routeType: 'replaceAll',
          })
        }

        if (this.payOrder.PayOrderState != 3 && this.payOrder.PayOrderState != 2) {
          //支付成功else{
          this.rePay()
        }
      },
      /**
       * 重新支付
       */
      rePay: function () {
        if (this.payOrder) {
          this.$refs.popPay.accquireOrderInfo(this.payOrder.PayOrderID)
        } else {
          this.$common.showToast('重新支付失败')
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>

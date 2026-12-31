<template>
  <view>
    <!--views/activity/record/result.wxml-->
    <mc-head title="支付结果"></mc-head>
    <view class="result" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="infoendMain">
        <view :class="'infoend-top ' + (pay.PayState == 1 ? '' : 'infoend-fail')"
          ><!-- 失败加类名 infoend-fail -->
          <view class="infoend-top-img"></view>
          <text class="infoend-statu">{{ result }}</text>
          <text class="infoend-tips">{{ resultInfo }}</text>
        </view>
        <view class="result-foot" v-if="pay.PayState != 1">
          <button class="acct-btn font16" @tap="manualTap">{{ manual }}</button>
        </view>
      </view>
    </view>
    <!-- mc-modal弹框组件 -->
    <mc-modal ref="showDiscountMcModal">
      <view class="result model">
        <view class="infoendMain">
          <view class="infoend-top">
            <!--失败时加infoend-fail-->
            <view class="infoend-top-img"></view>
            <text class="infoend-statu">{{ signUpTitle }}</text>
            <text class="f_color999 font14">{{ signUpResult }}</text>
          </view>
        </view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        orderNo: '',
        pay: {
          PayState: 0,
        },
        //count: 3,
        result: '支付成功',
        resultInfo: '支付成功，活动订单提交成功',
        manual: ' 手动跳转',
        //setTimeInterval: "",
        signUpTitle: '提交成功',
        signUpResult: '',
        customdata: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.orderNo = this.options.id || ''
      this.getOrderPayState()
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
    onHide: function () {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      async getOrderPayState() {
        let pay = this.pay
        const that = this
        var postData = {
          OrderNo: this.orderNo,
        }
        const res = await this.$axios({ url: `api/hui/Activity/GetOrderPayState`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          pay = res.d
          const state = res.d.PayState
          that.pay = pay
          if (state == 1) {
            //that.timeInterval();
            that.getActivityInfo()
          } else if (state == 2) {
            that.result = '待支付'
            that.resultInfo = '未完成支付，请重新支付'
            that.manual = '去支付'
          } else if (state == 3) {
            that.result = '支付超时'
            that.resultInfo = '当前支付超时导致订单已关闭，请重新报名精彩活动'
            that.manual = '返回活动列表'
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      manualTap: function () {
        if (this.pay.PayState == 2) {
          const detail = `v/marketing/activity/record/detail?id=${this.pay.PromotionID}&oid=${this.pay.OrderID}&sessionid=${this.pay.SessionID}`
          this.$common.goRoutePage({ url: detail })
        } else if (this.pay.PayState == 3) {
          const list = `v/marketing/promotion/index?t=1`
          this.$common.goRoutePage({ url: list })
        }
      },
      async getActivityInfo() {
        let signUpResult
        const that = this
        var postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.pay.PromotionID,
          UserToken: this.$common.getAuthToken(),
          Version: 2,
        }
        const res = await this.$axios({ url: `api/hui/Activity/GetActivityInfo`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          let _bonus = false
          let _price = false
          let _audit = false
          let signUpTitle = '提交成功'

          if (res.d.IsDeductionBonus) {
            _bonus = true
          }

          if (res.d.IsNeedFee) {
            _price = true
          }

          if (res.d.IsAudit) {
            _audit = true
          }

          if (_audit) {
            if (_price) {
              //单金额支付
              signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额'
            }

            if (_bonus && _price) {
              //混合支付
              signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额和' + that.$store.getters.ext.jifen
            }
          } else {
            //无需审核
            signUpTitle = '报名成功'
            signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
          }
          that.signUpTitle = signUpTitle
          that.signUpResult = signUpResult
          that.$showModal({
            name: 'showDiscountMcModal',
            cancelText: '返回列表首页',
            confirmText: '查看报名详情',
            success: (res) => {
              if (res.confirm) {
                that.checkDetail()
              } else if (res.cancel) {
                that.backToList()
              }
            },
          })
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      checkDetail: function () {
        if (this.pay.SessionID > 0) {
          const signUpDetail = `v/marketing/activity/record/detail?id=${this.pay.PromotionID}&oid=${this.pay.OrderID}&sessionid=${this.pay.SessionID}`
          this.$common.goRoutePage({ url: signUpDetail })
        } else {
          const myActivity = `v/marketing/activity/record/index`
          this.$common.goRoutePage({ url: myActivity })
        }
      },
      backToList: function () {
        var pages = getCurrentPages() //当前页面栈

        let index = 0

        for (var i in pages) {
          if (pages[i].route == 'v/marketing/promotion/index') {
            index = i
          }
        }

        if (index != 0) {
          const number = pages.length - index - 1
          uni.navigateBack({
            delta: number,
          })
        } else {
          const list = `v/marketing/promotion/index?t=1`
          this.$common.goRoutePage({ url: list })
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .result {
    .infoendMain {
      .infoend-top {
        padding-top: 120rpx;
        text-align: center;
        .infoend-top-img {
          width: 128rpx;
          height: 128rpx;
          border-radius: 70rpx;
          background: url('https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png');
          background-size: 100% 100%;
          margin: 0 auto;
          font-size: 100rpx;
        }
        > text {
          display: block;
          text-align: center;
          width: 80%;
          margin: 30rpx auto 0;
        }
        > .infoend-statu {
          font-size: $h3-font-size;
          color: $common-color;
        }
        > .infoend-tips {
          font-size: $h4-font-size;
          margin-top: 20rpx;
          color: #999;
          line-height: 40rpx;
        }
        &.infoend-fail {
          .infoend-statu {
            color: $redtip-color;
          }
        }
      }
      .result-foot {
        .acct-btn {
          margin: 120rpx auto 0;
          width: 296rpx;
          height: 80rpx;
          line-height: 80rpx;
          border-radius: 50rpx;
          color: $gray-300;
          background: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
        }
      }
    }
  }
  .model {
    padding: 0 0 30rpx;
    margin-top: 10rpx !important;
    text-align: center;
  }
</style>

<template>
  <view>
    <mc-head :backgroundValue="backgroundValue"></mc-head>

    <template v-if="withdrawalOrderId">
      <view class="bill__top-tips bill__top-tips--suc" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content box_flex taC">
            <view class="title">
              <template v-if="isLoading">
                <text class="spinner"></text>
                <text class="text">申请中...</text>
              </template>
              <template v-else>
                <text class="uiconfont uicon-suc"></text>
                <text class="text">提现申请成功</text>
              </template>
            </view>
            <view class="desc">预计将在15分钟内完成 请在提现详情中查看</view>
          </view>
        </view>
      </view>

      <view class="bill-wrap">
        <view class="bill-pannel">
          <view class="bill-pannel-con2">
            <view class="bill-pannel-item2">
              <view class="bill-item-p">
                <view class="bill-item-p-inner">
                  <view>
                    <view class="name">提现方式</view>
                  </view>
                  <view class="content">{{ withdrawData.TransferChannelDescription }}</view>
                </view>
              </view>
              <view class="bill-item-p">
                <view class="bill-item-p-inner">
                  <view>
                    <view class="name">提现金额</view>
                  </view>
                  <view class="content">￥{{ withdrawData.AmountDesc }}</view>
                </view>
              </view>
            </view>
            <!-- 去收款 -->
            <div v-if="showButton" class="mart10">
              <button class="bill-bottom-btn font14" @click="handleMerchantTransfer">
                <div class="taC">
                  去收款
                  <div v-if="remainingTime" class="font11" style="opacity: 0.7">
                    {{ remainingTime }}
                  </div>
                </div>
              </button>
            </div>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button v-if="!showButton && !isLoading" class="btn1" @click="handleBack">返回</button>
        <button class="btn1" @click="handleGoDetail">提现详情</button>
      </view>
    </template>

    <template v-else>
      <view class="bill__top-tips" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content box_flex taC">
            <view class="title">
              <text class="uiconfont uicon-fail"></text>
              <text class="text">提现失败</text>
            </view>
            <view class="desc">失败原因：{{ error }}</view>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button class="btn1" @click="handleBack">返回</button>
      </view>
    </template>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        withdrawData: {},
        withdrawalOrderId: 0,
        tempWithOrderId: 0,
        error: '',
        backgroundValue: 'rgba(255, 255, 255, 0)',
        currentTime: new Date(),
        endTime: null,
        remainingTime: '剩余 00:00:00',
        timer: null,
        showButton: false,
        isConfirm: false,
        pollTimer: null,
        isLoading: true,
      }
    },
    computed: {
      ...mapGetters(['mid', 'appId']),
    },
    onLoad: function (options) {
      const { withdrawalOrderId, tempWithOrderId, error } = this.$Route.query

      if (withdrawalOrderId) {
        this.withdrawalOrderId = withdrawalOrderId
      }

      if (tempWithOrderId) {
        this.tempWithOrderId = tempWithOrderId
      }

      if (error) {
        this.error = decodeURIComponent(error)
      }

      if (withdrawalOrderId) {
        this.getOrderInfo()
      }
    },
    onUnload() {
      this.timer && clearInterval(this.timer)
      this.pollTimer && clearInterval(this.pollTimer)
    },
    methods: {
      handleBack() {
        this.$common.goBack()
      },

      startCountdown() {
        this.timer = setInterval(() => {
          this.updateCountdown()
        }, 1000)
        this.updateCountdown()
      },

      updateCountdown() {
        this.currentTime = new Date()

        // 如果当前时间已经超过结束时间
        if (this.currentTime >= this.endTime) {
          this.remainingTime = '剩余 00:00:00'
          this.showButton = false
          clearInterval(this.timer)
          return
        }

        this.showButton = true

        // 计算剩余时间（毫秒）
        const diff = this.endTime - this.currentTime

        // 转换为小时、分钟、秒
        const hours = Math.floor(diff / (1000 * 60 * 60))
        const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60))
        const seconds = Math.floor((diff % (1000 * 60)) / 1000)

        // 格式化显示
        this.remainingTime = '剩余 ' + [hours.toString().padStart(2, '0'), minutes.toString().padStart(2, '0'), seconds.toString().padStart(2, '0')].join(':')

        // 如果剩余时间小于等于0，隐藏按钮
        if (diff <= 0) {
          this.showButton = false
          clearInterval(this.timer)
        }
      },

      handleMerchantTransfer() {
        if (!uni.canIUse('requestMerchantTransfer')) {
          uni.showModal({
            content: '你的微信版本过低，请更新至最新版本。',
            showCancel: false,
          })
          return
        }
        if (this.isConfirm) return
        this.isConfirm = true
        uni.requestMerchantTransfer({
          mchId: this.withdrawData.MchId,
          appId: this.appId,
          package: this.withdrawData.PackageInfo,
          success: async () => {
            this.isConfirm = false
            await this.confirmReceipt()
            this.getOrderInfo()
          },
          fail: (res) => {
            this.isConfirm = false
          },
        })
      },

      async getOrderInfo() {
        this.timer && clearInterval(this.timer)
        this.pollTimer && clearInterval(this.pollTimer)
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/GetWithdrawalDetail`,
          data: {
            MallId: this.mid,
            WithdrawalOrderId: this.withdrawalOrderId,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          res.d.AmountDesc = this.$common.priceToYuan(res.d.Amount)
          this.withdrawData = res.d

          // 提现中，判断是否展示去收款按钮
          if (res.d.IsUseUserConfirmMode) {
            if (res.d.WithdrawState === 2) {
              this.isLoading = false
              clearInterval(this.timer)
              const applyTime = new Date(res.d.CreateTime)
              this.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
              this.startCountdown()
            } else if (res.d.WithdrawState === 1) {
              this.startPolling()
            } else {
              this.showButton = false
              this.isLoading = false
            }
          } else {
            this.showButton = false
            this.isLoading = false
          }
        }
      },

      confirmReceipt() {
        return new Promise(async (resolve) => {
          try {
            await this.$axios({
              url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/ConfirmReceipt`,
              data: {
                MallId: this.mid,
                WithdrawalOrderId: this.withdrawalOrderId,
              },
            })
          } catch (e) {}
          resolve()
        })
      },

      startPolling() {
        if (this.pollTimer) {
          clearInterval(this.pollTimer)
        }

        // 设置轮询定时器，每2秒查询一次
        this.pollTimer = setInterval(async () => {
          // 查询订单信息
          const res = await this.$axios({
            url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/GetWithdrawalDetail`,
            data: {
              MallId: this.mid,
              WithdrawalOrderId: this.withdrawalOrderId,
            },
          })

          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            // 如果WithdrawState状态变化了，停止轮询
            if (res.d.WithdrawState !== 1) {
              this.isLoading = false
              clearInterval(this.pollTimer)
              // 如果状态已变为2，则启动倒计时
              if (res.d.IsUseUserConfirmMode && res.d.WithdrawState === 2) {
                this.withdrawData.MchId = res.d.MchId
                this.withdrawData.PackageInfo = res.d.PackageInfo
                clearInterval(this.timer)
                const applyTime = new Date(res.d.CreateTime)
                this.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
                this.startCountdown()
              }
            }
          }
        }, 2000)
      },

      handleGoDetail() {
        this.$common.goRoutePage({
          url: `/v/capital/withdraw/detail`,
          query: {
            withdrawalOrderId: this.withdrawalOrderId,
            tempWithOrderId: this.tempWithOrderId,
          },
        })
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: $block-bg-white;
  }
</style>

<style lang="scss" scoped>
  /deep/ .navbar {
    .title,
    .mc-head-title {
      color: $white;
    }
  }

  .bill-bottom-btn {
    width: 100%;
    height: 80rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    border: 0 none;
    font-size: 32rpx;
    color: $white;
    background: $btn-bg;
    border-radius: 44rpx;

    &--disabled {
      background: #ddd;
    }

    &--default {
      background: #ebeef5;
      color: #606266;
    }
  }

  .bill-wrap {
    padding: 0 $padlr_normal;
  }

  .bill__top-tips {
    position: relative;
    &::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: $btn-bg;
    }
    &--suc {
      &::before {
        bottom: -66rpx;
      }
    }
    .tips-inner {
      position: relative;
      display: flex;
      align-items: center;
      padding: 28rpx 100rpx 42rpx;
    }
    .tips-inner-content {
      .title {
        display: flex;
        align-items: center;
        justify-content: center;
        .spinner {
          display: inline-block;
          vertical-align: middle;
          border: 8rpx solid rgba(255, 255, 255, 0.3);
          width: 54rpx;
          height: 54rpx;
          border-radius: 50%;
          border-left-color: #ffffff;
          animation: spin 1s infinite linear;
          margin-right: 10rpx;
        }
        .uiconfont {
          font-size: 42rpx;
          color: #fff;
          margin-right: 8rpx;
        }
        .text {
          font-size: 42rpx;
          color: #fff;
          font-weight: bold;
        }
      }
      .desc {
        margin-top: 15px;
        line-height: 1.3;
        color: #fff;
        white-space: pre-wrap;
      }
    }
  }

  .bill-pannel {
    position: relative;
    border-radius: 16rpx;
    background: #fff;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.12);

    & + .bill-pannel {
      margin-top: 28rpx;
    }

    .bill-pannel-title {
      font-size: 32rpx;
      padding: 34rpx 24rpx;
    }

    .bill-pannel-con {
      padding: 0 24rpx 37rpx;
    }

    .bill-pannel-con2 {
      padding: 32rpx;
    }

    .bill-pannel-item {
      padding: 24rpx 0;
      position: relative;

      &::after {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        width: 100%;
        height: 1px;
        background: #eee;
        transform: scaleY(0.5);
        transform-origin: 0 0;
      }

      .bill-item-p {
        & + .bill-item-p {
          margin-top: 28rpx;
        }
      }
    }

    .bill-pannel-item2 {
      padding: 12rpx 0;

      .bill-item-p {
        & + .bill-item-p {
          margin-top: 40rpx;
        }
      }
    }

    .bill-item-p {
      & + .bill-item-p {
        margin-top: 24rpx;
      }

      .bill-item-p-inner {
        display: flex;
        font-size: 28rpx;
        word-break: break-all;

        .name {
          color: $gray-400;
        }

        .remark {
          color: $gray-300;
          font-size: 24rpx;
          margin-top: 4rpx;
        }

        .content {
          flex: 1;
          min-width: 0;
          text-align: right;
          margin-left: auto;
          padding-left: 20rpx;
        }

        .img {
          width: 34rpx;
          height: 34rpx;
          border-radius: 4rpx;
          display: inline-block;
          vertical-align: middle;
        }
      }
    }

    &--sm {
      .bill-item-p {
        .bill-item-p-inner {
          font-size: 26rpx;
        }
      }
    }
  }

  @keyframes spin {
    0% {
      transform: rotate(0deg);
    }
    100% {
      transform: rotate(360deg);
    }
  }
</style>

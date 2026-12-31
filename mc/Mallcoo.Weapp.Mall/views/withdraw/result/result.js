// views/shop/list/index.js
const util = require('../../../utils/util/util.js')
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    data: {
      withdrawData: {},
      withdrawalOrderId: 0,
      tempWithOrderId: 0,
      error: '',
      delta: 2,
      backgroundValue: 'rgba(255, 255, 255, 0)',
      currentTime: new Date(),
      endTime: null,
      remainingTime: '剩余 00:00:00',
      timer: null,
      showButton: false,
      isConfirm: false,
      pollTimer: null,
      isLoading: true,
    },
    onLoad: function(options) {
      const withdrawalOrderId = options.withdrawalOrderId
      const tempWithOrderId = options.tempWithOrderId
      const error = options.error
      if (withdrawalOrderId) {
        this.setData({
          withdrawalOrderId,
        })
      }
      if (tempWithOrderId) {
        this.setData({
          tempWithOrderId,
        })
      }
      if (error) {
        this.setData({
          error,
        })
      }
      if (withdrawalOrderId) {
        this.getOrderInfo()
      }
    },
    onUnload() {
      this.data.timer && clearInterval(this.data.timer)
      this.data.pollTimer && clearInterval(this.data.pollTimer)
    },
    handleBack() {
      wx.navigateBack({ delta: 1 })
    },
    handleGoDetail() {
      common.goRoutePage(
        `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/detail?mallID=${getApp().globalData.mallId}&withdrawalOrderId=${
          this.data.withdrawalOrderId
        }&tempWithOrderId=${this.data.tempWithOrderId}`
      )
    },
    startCountdown() {
      this.data.timer = setInterval(() => {
        this.updateCountdown()
      }, 1000)
      this.updateCountdown()
    },
    updateCountdown() {
      this.data.currentTime = new Date()

      // 如果当前时间已经超过结束时间
      if (this.data.currentTime >= this.data.endTime) {
        this.setData({
          remainingTime: '剩余 00:00:00',
          showButton: false,
        })
        clearInterval(this.data.timer)
        return
      }

      this.setData({
        showButton: true,
      })

      // 计算剩余时间（毫秒）
      const diff = this.data.endTime - this.data.currentTime

      // 转换为小时、分钟、秒
      const hours = Math.floor(diff / (1000 * 60 * 60))
      const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60))
      const seconds = Math.floor((diff % (1000 * 60)) / 1000)

      // 格式化显示
      this.setData({
        remainingTime: '剩余 ' + [hours.toString().padStart(2, '0'), minutes.toString().padStart(2, '0'), seconds.toString().padStart(2, '0')].join(':'),
      })

      // 如果剩余时间小于等于0，隐藏按钮
      if (diff <= 0) {
        this.setData({
          showButton: false,
        })
        clearInterval(this.data.timer)
      }
    },
    handleMerchantTransfer() {
      if (!wx.canIUse('requestMerchantTransfer')) {
        wx.showModal({
          content: '你的微信版本过低，请更新至最新版本。',
          showCancel: false,
        })
        return
      }
      if (this.data.isConfirm) return
      this.data.isConfirm = true
      wx.requestMerchantTransfer({
        mchId: this.data.withdrawData.MchId,
        appId: getApp().globalData.appId,
        package: this.data.withdrawData.PackageInfo,
        success: async () => {
          this.data.isConfirm = false
          await this.confirmReceipt()
          this.getOrderInfo()
        },
        fail: res => {
          this.data.isConfirm = false
        },
      })
    },
    getOrderInfo() {
      this.data.timer && clearInterval(this.data.timer)
      this.data.pollTimer && clearInterval(this.data.pollTimer)
      const url = api.ApiRoutUrl_MallcooTranfer + 'api/Withdrawal/GetWithdrawalDetail'
      const postData = {
        MallId: getApp().globalData.mallId,
        WithdrawalOrderId: this.data.withdrawalOrderId,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          console.log('res-----d:', res.d)
          if (res.m == 1) {
            if (!common.isNullOrEmpty(res.d)) {
              const result = res.d
              result.AmountDes = common.priceToYuan(result.Amount)

              this.setData({
                withdrawData: result,
              })

              // 提现中，判断是否展示去收款按钮
              if (result.IsUseUserConfirmMode) {
                if (result.WithdrawState === 2) {
                  this.setData({
                    isLoading: false,
                  })
                  clearInterval(this.data.timer)
                  const applyTime = new Date(result.CreateTime)
                  this.data.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
                  this.startCountdown()
                } else if (result.WithdrawState === 1) {
                  this.startPolling()
                } else {
                  this.setData({
                    showButton: false,
                    isLoading: false,
                  })
                }
              } else {
                this.setData({
                  showButton: false,
                  isLoading: false,
                })
              }
            }
          }
        },
        errorCallback: res => {},
      })
    },

    confirmReceipt() {
      return new Promise(resolve => {
        const url = api.ApiRoutUrl_MallcooTranfer + 'api/Withdrawal/ConfirmReceipt'
        const postData = {
          MallId: getApp().globalData.mallId,
          WithdrawalOrderId: this.data.withdrawalOrderId,
        }
        common.invokeAPI(url, postData, {
          completeCallback: res => {
            resolve()
          },
        })
      })
    },

    startPolling() {
      if (this.data.pollTimer) {
        clearInterval(this.data.pollTimer)
      }

      // 设置轮询定时器，每2秒查询一次
      this.data.pollTimer = setInterval(() => {
        // 查询订单信息
        const url = api.ApiRoutUrl_MallcooTranfer + 'api/Withdrawal/GetWithdrawalDetail'
        const postData = {
          MallId: getApp().globalData.mallId,
          WithdrawalOrderId: this.data.withdrawalOrderId,
        }
        common.invokeAPI(url, postData, {
          successCallback: res => {
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              const result = res.d
              // 如果WithdrawState状态变化了，停止轮询
              if (result.WithdrawState !== 1) {
                this.setData({
                  isLoading: false,
                })
                clearInterval(this.data.pollTimer)
                // 如果状态已变为2，则启动倒计时
                if (result.IsUseUserConfirmMode && result.WithdrawState === 2) {
                  this.setData({
                    'withdrawData.MchId': result.MchId,
                    'withdrawData.PackageInfo': result.PackageInfo,
                  })
                  clearInterval(this.data.timer)
                  const applyTime = new Date(result.CreateTime)
                  this.data.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
                  this.startCountdown()
                }
              }
            }
          },
          errorCallback: () => {},
        })
      }, 2000)
    },
  })
)

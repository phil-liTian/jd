// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

//Page Build
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mallId: 0,
      withdrawalOrderId: 0,
      tempWithOrderId: 0,
      isCloseOrderInfo: true,
      refreshText: true,
      list: [],
      withdrawData: {},
      totalCount: 0,
      PageIndex: 1,
      PageSize: 10,
      backgroundValue: 'rgba(255, 255, 255, 0)',
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      currentTime: new Date(),
      endTime: null,
      remainingTime: '剩余 00:00:00',
      timer: null,
      showButton: false,
      isConfirm: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      const withdrawalOrderId = options.withdrawalOrderId || 0
      const tempWithOrderId = options.tempWithOrderId || 0
      const mallId = options.mallID
      if (mallId) {
        this.setData({
          mallId,
        })
      }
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
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.getOrderList()
      this.getOrderInfo()
    },

    onUnload() {
      this.data.timer && clearInterval(this.data.timer)
    },

    //关闭窗口,重置数据
    onHide: function() {},

    onShow: function() {},

    handleClipboardData(e) {
      let c = e.currentTarget.dataset.id
      wx.setClipboardData({
        data: c,
        success: function(res) {
          common.showToast('已复制提现号：' + c)
        },
      })
    },
    handleRefresh() {
      this.setData({
        PageIndex: 1,
        noData: false,
      })
      this.getOrderList()
      this.getOrderInfo()
    },
    handleLoadMore() {
      this.getOrderList()
    },
    getOrderList() {
      this.pullDownComponent.loadingStatus(1)

      let { tempWithOrderId, PageIndex, PageSize } = this.data

      let url = api.ApiRoutUrl_MallcooTranfer + 'api/transferOrder/GetTransferOrders'
      let postData = {
        MallId: getApp().globalData.mallId,
        TempWithOrderId: tempWithOrderId,
        PageIndex,
        PageSize,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            if (!common.isNullOrEmpty(res.d)) {
              const result = res.d.Data
              result.forEach(item => {
                item.Amount = common.priceToYuan(item.Amount)
                item.CreateTime = common.dateFormat(item.CreateTime, 'yyyy-MM-dd HH:mm:ss')
              })
              let totalCount = res.d.TotalCount
              let list = PageIndex === 1 ? result : this.data.list.concat(result)

              this.setData({
                totalCount,
                list,
                PageIndex: PageIndex++,
              })

              this.pullDownComponent.loadingStatus(2, result.length === PageSize)
            } else {
              if (PageIndex === 1) {
                this.setData({
                  list: [],
                })
              }
              this.pullDownComponent.loadingStatus(0, PageIndex === 1)
            }
          }
        },
        errorCallback: res => {
          this.pullDownComponent.loadingStatus(-1)
        },
      })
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
      let url = api.ApiRoutUrl_MallcooTranfer + 'api/Withdrawal/GetWithdrawalDetail'
      let postData = {
        MallId: getApp().globalData.mallId,
        WithdrawalOrderId: this.data.withdrawalOrderId,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            if (!common.isNullOrEmpty(res.d)) {
              const result = res.d
              result.AmountDes = common.priceToYuan(result.Amount)
              result.ChargeDes = common.priceToYuan(result.Charge)
              result.ActualAmountDes = common.priceToYuan(result.ActualAmount)
              if (result.CompleteTime) {
                result.CompleteTime = common.dateFormat(result.CompleteTime, 'yyyy-MM-dd HH:mm:ss')
              }
              result.FailReason = common.strWrap(result.FailReason, 13)
              result.TransferChannelDescription = common.strWrap(result.TransferChannelDescription, 20)
              result.IDStr = common.strWrap(result.ID, 20)

              this.setData({
                withdrawData: result,
              })

              // 提现中，判断是否展示去收款按钮
              if (result.IsUseUserConfirmMode && result.WithdrawState === 2) {
                clearInterval(this.data.timer)
                const applyTime = new Date(result.CreateTime)
                this.data.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
                this.startCountdown()
              } else {
                this.setData({
                  showButton: false,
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
    showMoreOrderInfo: function() {
      let isCloseOrderInfo = this.data.isCloseOrderInfo
      this.setData({
        isCloseOrderInfo: !isCloseOrderInfo,
      })
    },
  })
)

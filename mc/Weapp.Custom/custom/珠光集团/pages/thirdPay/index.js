const master = require('../../utils/app/master.js')

Page(
  master.build({
    data: {
      payParams: null,
      paySuccessPage: '',
      payFailPage: '',
    },

    onShow: function () {
      // 保留空方法用于后续扩展
    },

    /**
     * 页面加载时处理支付参数并调起支付
     * @param {Object} options URL查询参数
     */
    onLoad: function (options) {
      // 验证必需参数
      const requiredParams = [
        'timeStamp',
        'nonceStr',
        'prepayId',
        'signType',
        'paySign',
        'paySuccessPage',
        'payFailPage',
      ]
      const missingParams = requiredParams.filter(param => !options[param])

      if (missingParams.length > 0) {
        console.error('缺少必需参数:', missingParams.join(', '))
        wx.showToast({
          title: '支付参数不完整',
          icon: 'none',
        })
        return
      }

      // 解码URL编码的参数
      const prepayId = decodeURIComponent(options.prepayId)
      const paySuccessPage = decodeURIComponent(options.paySuccessPage)
      const payFailPage = decodeURIComponent(options.payFailPage)

      // 保存跳转页面地址
      this.setData({
        paySuccessPage: paySuccessPage,
        payFailPage: payFailPage,
      })

      // 构建支付参数
      const payParams = {
        timeStamp: options.timeStamp,
        nonceStr: options.nonceStr,
        package: `prepay_id=${prepayId}`,
        signType: options.signType,
        paySign: decodeURIComponent(options.paySign),
        success: () => {
          if (this.data.paySuccessPage) {
            wx.redirectTo({
              url: `/pages/index/index?url=${encodeURIComponent(
                this.data.paySuccessPage
              )}`,
            })
          } else {
            wx.navigateBack()
          }
        },
        fail: () => {
          if (this.data.payFailPage) {
            wx.redirectTo({
              url: `/pages/index/index?url=${encodeURIComponent(
                this.data.payFailPage
              )}`,
            })
          } else {
            wx.showToast({
              title: '支付失败',
              duration: 2000,
              icon: 'none',
            })
            setTimeout(() => {
              wx.navigateBack()
            }, 2000)
          }
        },
      }

      // 调起支付
      wx.requestPayment(payParams)
    },
  })
)

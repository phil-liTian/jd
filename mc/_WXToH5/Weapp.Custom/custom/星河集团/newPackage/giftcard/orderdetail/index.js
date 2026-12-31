const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      orderdetail: {}, // 订单详情
      cardIndexUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`, // 储值卡首页
      time: {}, // 倒计时时间
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: '',
      dateNow: 0, // 服务器当前时间
      isShow: false, // 支付弹框
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      this.data.id = options?.id
    },

    // 处理定时器
    handleInterval () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      // todo 开启定时器
      this.timeInterval()
    },
    timeInterval () {
      var setTimeInterval = setInterval(() => {
        this.countdown()
      }, 1000)
      this.setData({
        setTimeInterval,
      })
    },

    // 倒计时处理
    countdown () {
      // obj:dom对象 end:过期时间
      let orderdetail = this.data.orderdetail
      // 付款倒计时
      var end = +new Date(orderdetail.paymentDeadline)
      let dateNow = Date.now()
      if (dateNow < end) {
        var leftTime = parseInt((end - dateNow) / 1000) || '00'
        var d = parseInt(leftTime / 3600 / 24)
        var h = parseInt((leftTime / 3600) % 24)
        var m = parseInt((leftTime / 60) % 60)
        var s = parseInt(leftTime % 60)
        // var s = leftTime % 60 // 秒
        // var m = parseInt((leftTime / 60) % 60) // 分
        this.setData({
          time: { h: h, m: m, s: s },
        })
        console.log('time', this.data.time)
        dateNow += 1000
        this.setData({
          dateNow,
        })
      } else {
        clearInterval(this.data.setTimeInterval)
        orderdetail.orderStatus = 1
        orderdetail.orderStatus = '超时取消'
      }
      this.setData({
        orderdetail,
      })
    },

    // 获取订单详情
    GetOrderDetail () {
      let postData = {
        MallID: getApp().globalData.mallId,
        id: this.data.id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardOrderDetail`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (result.cardType == 0) {
              result.cardImage = 'https://i1.mallcoo.cn/sp_mall/7fk0a1ca-8a7b-4782-ab07-87acd635e180.png'
            } else {
              result.cardImage = common.formatImgUrl(result.cardDetailImage, 670, 375, 1, 100, '_raw')
            }
            if (result.orderStatus == 0) {
              this.handleInterval()
              result.StatusName = '待支付'
            } else if (result.orderStatus == 1) {
              result.StatusName = '已取消'
            } else if (result.orderStatus == 2) {
              result.StatusName = '缴费失败'
            } else if (result.orderStatus == 3) {
              result.StatusName = result.cardType == 0 ? '充值成功' : '购卡成功'
            } else if (result.orderStatus == 4) {
              result.StatusName = result.cardType == 0 ? '充值失败' : '购卡失败'
            } else {
              result.StatusName = '退款成功'
            }

            if (result.cardType == 0) {
              result.displayAmounttotal = result.displayAmount
              result.expansionAmounttotal = result.expansionAmount
              result.deductionAmounttotal = !common.isNullOrEmpty(result.deductionAmount) ? result.deductionAmount.toFixed(2) : ''
            } else {
              result.displayAmounttotal = (result.displayAmount * result.num).toFixed(2)
              result.expansionAmounttotal = (result.expansionAmount * result.num).toFixed(2)
              result.deductionAmounttotal = !common.isNullOrEmpty(result.deductionAmount) ? result.deductionAmount.toFixed(2) : ''
            }
            this.setData({
              orderdetail: result,
            }, () => {
              this.getinvoicing()
            })
          }
        },
      })
    },

    // 取消订单
    ordercancel () {
      let postData = {
        MallID: getApp().globalData.mallId,
        orderID: this.data.orderdetail.ID,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CancelOrder`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            common.showToast('订单取消成功')
            setTimeout(() => {
              common.goRoutePage(this.data.cardIndexUrl)
            }, 300)
          }
        },
      })
    },

    // 点击去支付
    gotopay () {
      this.setData({
        isShow: true,
      })
      this.popPay.accquireOrderInfo(this.data.orderdetail.payOrderID)
    },

    // 关闭支付组件
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },

    // 复制功能地址
    copytext (e) {
      console.log('复制')
      var text = e.currentTarget.dataset.textcopy
      console.log('text', text)
      wx.setClipboardData({
        data: text,
        success: function (res) {
          common.showToast('订单编号复制成功')
        },
        fail: function (err) {
          console.log(err)
        },
      })
    },

    //开发票
    oinvoice () {
      let data = this.data.orderdetail
      console.log('data', data)
      data.invoiceStatus = common.isNullOrEmpty(data.invoiceStatus) ? 0 : data.invoiceStatus
      switch (data.invoiceStatus) {
        case 0:
        case 1:
        case -1:
        case -3:
        case -4:
          //预下单超时 || 预下单成功 || 开票失败 ||申请失败 
          //如果有returnUrl说明已产生发票信息 出开票组件弹框
          if (this.data.returndata.returnUrl) {
            console.log('returnUrl', this.data.returndata.returnUrl)
            common.goRoutePage(this.data.returndata.returnUrl)
          } else {
            //跳转标准的开发票页
            let url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/apply?orderno=${data.invoiceNo}`
            console.log('url', url)
            common.goRoutePage(url)
          }
          break
        case 2:
        case 3:
          //开票中||开票成功,跳转标准发票详情
          common.goRoutePage(
            `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/detail?orderno=${data.invoiceNo}`
          )
          break
      }
    },

    //获取returnUrl
    getinvoicing () {
      let postData = {
        MallID: `${getApp().globalData.mallId}`,
        orderIds: [this.data.orderdetail.ID],
      }
      let url = `${getApp().globalData.domain}api/customv3/XingHe/invoicing`
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            this.setData({
              returndata: result,
            })
          }
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.GetOrderDetail()
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)

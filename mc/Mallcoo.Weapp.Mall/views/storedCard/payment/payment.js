const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      payOid: 0, //支付中心交易单号
      accountversion: '',
      times: '',
      orderTime: '',
      cardObj: {
        cardList: [],
        totalBalance: 0,
        orderAmount: 0,
      },
      noticeURL: '',
      intervalStarted: false,
      setTimeInterval: '',
      dateNow: '',
      showTime: '',
      dialogObj: {
        show: false,
        content: '',
        type: 'nocard', //nocard直接返回上一个页面，其他则不处理
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        payOid: options.orderId,
        accountversion: options?.accountversion,
        noticeURL: `${this.domain}a/vip/${getApp().globalData.mallId}/order/Agreement?agreementType=storecardinfo`,
      })
      this.getData()
    },
    //获取订单信息
    getData() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let self = this
      var postData = {
        mallId: getApp().globalData.mallId,
        payOrderId: self.data.payOid,
      }
      var url = `${api.ApiRootUrl_storedCard}pay/getUserCards`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res?.d?.data?.cardList?.length) {
            let result = res.d.data
            result.exprieTime = new Date(result.expireTime).getTime() + 15 * 60 * 1000
            self.setData({
              cardObj: result,
              dateNow: new Date(result.serviceTime).getTime() + 15 * 60 * 1000,
            })
            if (result.notEnough) {
              self.setData({
                dialogObj: {
                  show: true,
                  content: '当前储值卡余额不足',
                  type: '',
                },
              })
            } else {
              self.handleInterval()
            }
          } else {
            self.setData({
              dialogObj: {
                show: true,
                content: '当前无可用储值卡',
                type: 'nocard',
              },
            })
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          self.setData({
            dialogObj: {
              show: true,
              content: '当前无可用储值卡',
              type: 'nocard',
            },
          })
        },
      })
    },

    //处理选中储值卡
    checkhandler(e) {
      let index = e.currentTarget.dataset.index
      let itemcur = this.data.cardObj.cardList[index]
      itemcur.choiced = !itemcur.choiced
      this.setData({
        [`cardObj.cardList[${index}]`]: itemcur,
      })
    },
    /**
     * 返回储值卡首页
     *
     */
    handlePay() {
      let self = this
      let cards = self.data.cardObj.cardList.filter(item => item.choiced).map(item => item.cardNo)
      if (cards?.length < 1) {
        common.showToast('请选择储值卡')
        return
      }
      wx.showModal({
        title: '提示',
        content: '确定使用储值卡支付订单金额？',
        confirmColor: '#f5a623',
        success(res) {
          if (res.confirm) {
            self.handleSurepay(cards)
          }
        },
      })
    },
    handleSurepay(cards) {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        mallId: getApp().globalData.mallId,
        payOrderId: self.data.payOid,
        cardNoList: cards,
        version: this.data.accountversion,
      }
      var url = `${api.ApiRootUrl_storedCard}pay/orderPay`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res.d?.bizCode === 1 && res.d?.data.success) {
            wx.hideLoading()
            common.showToast(res?.d?.msg || '支付成功')
            common.goRoutePage(self.data.cardObj.returnUrl, 'reLaunch')
          } else {
            wx.hideLoading()
            self.setData({
              dialogObj: {
                show: true,
                content: res?.d?.msg,
                type: '',
              },
            })
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          self.setData({
            dialogObj: {
              show: true,
              content: err?.d?.msg,
              type: '',
            },
          })
        },
      })
    },
    handleInterval() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function() {
      let dateNow = this.data.dateNow
      let showTime = ''
      if (this.data.cardObj.exprieTime > dateNow) {
        showTime = this.wen(parseInt((this.data.cardObj.exprieTime - dateNow) / 1000))
      } else {
        //倒计时结束
        wx.navigateBack({
          delta: 1,
        })
        this.setData({
          intervalStarted: false,
        })
        clearInterval(this.data.setTimeInterval)
      }
      dateNow += 1000
      this.setData({
        showTime,
        dateNow: dateNow,
      })
    },
    wen: function(leftTime) {
      let s = leftTime % 60
      let m = parseInt((leftTime / 60) % 60)
      let h = parseInt((leftTime / 3600) % 24)
      let ss = s < 10 ? '0' + s : s
      let mm = m < 10 ? '0' + m : m
      let hh = h < 10 ? '0' + h : h
      return `${mm}分${ss}秒`
    },
    closeDiscountPop() {
      this.setData({
        ['dialogObj.show']: false,
      })
      // if (this.data.dialogObj.type === 'nocard') {
      wx.navigateBack({
        delta: 1,
      })
      // }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (this.data.cardObj.cardList?.length > 0) {
        this.handleInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)

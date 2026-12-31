import { getAmountExchangeRule } from '../../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ispopshow: false,
      items: [],
      recordInfo: {},
      giftAPIDomain: getApp().globalData.domain + 'api/gift/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      vCodeUrl: getApp().globalData.domain + 'a/home/',
      codeUrl: '',
      code: '',
      isSiconIime: false, //倒计时是否显示
      time: null, //倒计时时间
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '', //定时器
      mutipay: false, //
      mallId: getApp().globalData.mallId,
      domain: getApp().globalData.domain,
      isComfirm: false,
      proportion: -1,
    },
    //弹框
    showpop: function(evet) {
      console.log(evet)
      let _this = this
      this.setData({
        ispopshow: true,
        codeUrl: _this.data.vCodeUrl + evet.currentTarget.dataset.url,
        code: evet.currentTarget.dataset.code,
      })
    },
    confirm: function() {
      this.setData({
        ispopshow: false,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        mallId: options.mallId,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
      this.getAmountExchangeRule()
    },

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      })
        .then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.setData({
              proportion: res.d.data.Proportion,
            })
          }
          this.giftOrderDetail()
        })
        .catch(err => {
          this.giftOrderDetail()
        })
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
    onUnload: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
    /**
     * 获取兑换详情
     */
    giftOrderDetail: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        id: _this.options.rid,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GiftOrderDetail',
        postData,
        {
          successCallback: function(res) {
            var recordInfo = res.d
            recordInfo.Photo = common.formatImgUrl(recordInfo.Photo, 750, 375, 4)
            if (recordInfo.Thumbnail) {
              recordInfo.Thumbnail = common.formatImgUrl(recordInfo.Thumbnail, 750, 375, 4)
            }
            _this.handleData(recordInfo) //绑定数据
            // 倒计时
            _this.timeInterval()
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1,
      )
    },
    /**
     * 取消订单
     */
    cancelOrder: function() {
      let _this = this
      let modal_info = {
        title: '确定要取消订单吗？',
        content: '订单取消后系统会返回扣除的积分！',
        cancel: 'confirmfunction',
        confirm: 'cancelfunction',
        confirmText: '确定',
        cancelText: '取消',
      }
      _this.setData({
        isComfirm: true,
        modal: modal_info,
      })
    },
    /**
     * 处理数据
     */
    handleData: function(recordInfo) {
      let allMoney = recordInfo.RealFee + '积分'
      if (recordInfo.GiftPayType == 1) {
        allMoney += ' + ' + this.data.proportion > 0 ? (this.data.proportion * (recordInfo.AllMoney * 1000)) / 1000 + '绿心' : recordInfo.AllMoney + '元'
      }
      let statusName = ''
      switch (recordInfo.Status) {
        case 1:
          statusName = '兑换成功'
          break
        case 2:
          if (recordInfo.GiftPayType == 0) {
            statusName = '兑换中'
          } else {
            statusName = '待支付'
          }
          break
        case -3:
          statusName = '已取消'
          break
        default:
          statusName = '兑换失败'
          break
      }
      let data = [
        {
          name: '兑换编号',
          con: recordInfo.OrderNo,
        },
        {
          name: '兑换时间',
          con: recordInfo.CreateTime,
        },
        {
          name: '兑换数量',
          con: recordInfo.RealCount,
        },
        // {
        //   name: '总价',
        //   con: allMoney
        // }
      ]
      if (recordInfo.DiscountMoney > 0) {
        //let discountMoney = this.data.proportion > 0 ? this.data.proportion * recordInfo.DiscountMoney + '绿心' : recordInfo.DiscountMoney + '元'
        let payMoney = recordInfo.RealFee > 0 ? recordInfo.RealFee + getApp().globalData.jifen + ' + ' : ''
        payMoney += this.data.proportion > 0 ? (this.data.proportion * (recordInfo.DiscountMoney * 1000)) / 1000 + '绿心' : recordInfo.PayMoney + '元'
        data.push({
          name: '支付',
          con: payMoney,
        })
      }
      data.push({
        name: '状态',
        con: statusName,
      })
      if (recordInfo.Status != 1 && recordInfo.Status != 2) {
        let reduceFeeStatusName = ''
        if (recordInfo.Status == -3) {
          reduceFeeStatusName = '用户取消'
        } else if (recordInfo.ReduceFeeStatus == 4) {
          reduceFeeStatusName = '积分扣除失败'
        } else if (recordInfo.ReduceFeeStatus == 2) {
          reduceFeeStatusName = '积分扣除超时'
        } else if (recordInfo.ReduceFeeStatus == 3) {
          reduceFeeStatusName = '积分已退还'
        } else if (recordInfo.PayStatus == -2) {
          reduceFeeStatusName = '支付超时'
        } else if (recordInfo.ReduceFeeStatus == 1 && recordInfo.SendCouponStatus == 0) {
          reduceFeeStatusName = '发券失败'
        } else if (recordInfo.ReduceFeeStatus == 0 && recordInfo.SendCouponStatus == 0) {
          reduceFeeStatusName = '积分扣除失败'
        } else {
          reduceFeeStatusName = '用户取消'
        }
        data.push({
          name: '失败原因',
          con: reduceFeeStatusName,
        })
      }
      data.push({
        name: '兑换方式',
        con: recordInfo.ExpressType == 1 ? '快递' : '到店兑换',
      })
      if (recordInfo.IsShowTakePlace) {
        data.push({
          name: '兑换地址',
          con: recordInfo.TakePlace,
        })
      } else if (recordInfo.ExpressType == 1) {
        data.push({
          name: '收货地址',
          con: recordInfo.ShippingName + '\t\t\t\t' + recordInfo.ShippingMobile + '\r\n' + recordInfo.ProvincialAreas + '\r\n' + recordInfo.ShippingAddress,
        })
      }
      let time = null
      if (recordInfo.Status == 2 && recordInfo.PayStatus == 1 && recordInfo.CountdownSeconds > 0) {
        time = {
          minute: Math.floor(recordInfo.CountdownSeconds / 60).toFixed(0),
          second: recordInfo.CountdownSeconds % 60,
        }
      }
      this.setData({
        items: data,
        recordInfo: recordInfo,
        time: time,
        mutipay: recordInfo.Status == 1 && recordInfo.GiftPayType == 1 && recordInfo.PayStatus == 2,
      })
    },
    /**
     * 开启定时器
     */
    timeInterval: function() {
      var _this = this
      if (_this.data.intervalStarted) {
        return
      }
      var setTimeInterval = setInterval(function() {
        _this.countdown()
      }, 1000)
      _this.setData({
        setTimeInterval: setTimeInterval,
        intervalStarted: true,
      })
    },
    /**
     * 倒计时
     */
    countdown: function() {
      let _this = this
      let order = this.data.recordInfo
      let time = null
      order.CountdownSeconds--
      if (order.Status == 2 && order.PayStatus == 1 && order.CountdownSeconds > 0) {
        time = {
          minute: Math.floor(order.CountdownSeconds / 60).toFixed(0),
          second: order.CountdownSeconds % 60,
        }
      } else if (order.Status == 2 && order.PayStatus == 1 && order.CountdownSeconds <= 0) {
        common.invokeAPI(
          _this.data.giftAPIDomain + 'giftmanager/CancelGiftOrder',
          { mid: getApp().globalData.mallId, id: _this.options.rid, m: common.getUid(), ito: true },
          {
            successCallback: function(res) {
              common.showToast('您的订单已取消！', 'success')
              _this.setData({
                intervalStarted: false,
              })
              clearInterval(_this.data.setTimeInterval)
              _this.giftOrderDetail()
            },
            errorCallback: function(res) {
              if (res.Code == 320) {
                let pageUrl = this.pageUrl
                common.goAuthPage(encodeURIComponent(pageUrl))
                return false
              }
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            },
          },
          1,
        )
      }
      this.setData({
        time: time,
      })
    },
    //关闭
    closepal: function() {
      this.setData({
        isShow: false,
      })
    },
    payOrder: function() {
      this.popPay.accquireOrderInfo(this.data.recordInfo.PayOrderId)
      this.setData({
        isShow: true,
      })
    },
    cancelfunction: common.throttle(function() {
      let _this = this
      this.setData({
        isComfirm: false,
      })
      var postData = {
        mid: getApp().globalData.mallId,
        id: _this.options.rid,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/CancelGiftOrder',
        postData,
        {
          successCallback: function(res) {
            common.showToast('您的订单已取消！', 'success')
            _this.giftOrderDetail()
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1,
      )
    }),
    confirmfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
    }),
  }),
)

const { formatMoney } = require('../../../extra/extraUtils/money')
// views/payment/index/detail.js

const common = require('../../../utils/common.js')
const $SiteDomain_API = 'api/pay/'
const $SiteDomain = 'a/pay/'
const master = require('../../../utils/app/master.js')
const PUtil = require('../utils/PUtil.js')
const $mid = getApp().globalData.mallId

/**
 * 支付状态
 */
var payState = {
  /**
   * 待支付
   */
  Watting: 1,
  /**
   * 支付中
   */
  Paying: 2,
  /**
   * 支付成功
   */
  Success: 3,
  /**
   * 交易关闭
   */
  Closed: 4,
}


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    _oid: '',//订单编号
    istogle: true,
    paylist: [ ],
    toglist: [],
    relist: [],
    State:0,
    orderData: {},//订单信息
    itemIcon: '',//头部物品图（租借板块跳转时通过 url 的 img 参数透传，缺省用默认图标）
    isShow: false, //支付弹框是否显示
    isPaying:false,
  },
  //设置退款进度
  renderRefund: function (refundList) {
    //设置支付渠道
    for (var i = 0; i < refundList.length; i++) {
      this.getOrderLog(refundList[i])
    }
  },

  getOrderLog: function (orderNO) {
    let self = this
    var relist = this.data.relist
    var postData = {
      OrderNo: orderNO,
      MallId: getApp().globalData.mallId,
    }
    //退款详情页
    var refundDetailUri = `${self.domain}a/pay/${getApp().globalData.mallId}/pay/refunddetail?id=${orderNO}`
    common.invokeAPI(`${self.domain + $SiteDomain_API}pay/GetOrderLog`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var d = res.d
        var c = {
          count: `-${formatMoney(d.Amount)}元`,
        }
        if (d.Logs.length > 0)
        {
          c.time = d.Logs[0].EventTime
          c.refundRedirect = refundDetailUri
          relist.push(c)
          self.setData({relist: relist})
        }
      },
      errorCallback: function (res) {
        console.log(`错误= ${JSON.stringify(res)}`)
      },
    })
  },
  
  getdata: function () {
    let self = this
    var postData = {
      OrderId: this.data._oid,
      DataSource: 10,
      MallId: getApp().globalData.mallId,
      SupportAliOpenPay: false,
    }
    //是否需要登录
    var needLogin = common.isLogin()
    var url = needLogin == true ? 'pay/getorderinfo' : 'pay/GetOrderInfoWithOutLogin'
    common.invokeAPI(self.domain + $SiteDomain_API + url, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var d = res.d
        //设置退款进度
        self.renderRefund(d.RefundList)

        if (d.State == payState.Paying || d.State == payState.Watting) {
          //付款倒计时
          self.countDown(d.ExpireTime)
        }  
        //设置订单主题信息
        var order = {
          Amount: d.Amount.toFixed(2),
          StateString: PUtil.getPayStateStr(d.State),
          State: d.State,
          OrderTitle: d.OrderTitle,
          OrderType: d.OrderType,
        }
        self.setData({
          orderData: order,
        })
        if (d.State == payState.Paying || d.State == payState.Watting)
        {
          self.setData({
            isPaying: true,
          })
        }
        var payInfolist = []
        if (d.State == payState.Success)
        {
          payInfolist.push({
            name: '支付方式',
            con: d.PayChannel,
          })
          payInfolist.push({
            name: '支付时间',
            con: d.PaymentTime,
          })
        }
        payInfolist.push({
          name: '支付单号',
          con: PUtil.processOrderNo(self.data._oid),
        })
        if (d.State == payState.Success) {
          payInfolist.push({
            name: '支付方订单号',
            con: PUtil.processOrderNo(d.TransactionId),
          })
        }

        self.setData({
          paylist: payInfolist,
        })
        var orderInfoList = []
        //设置订单信息
        for (var key in d.OrderInfo) {       
          orderInfoList.push({
            tag: key,
            con: d.OrderInfo[key],
          })
        } 
        self.setData({
          toglist: orderInfoList,
        })
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        self.setData({
          isPaying: false,
        })
      },
    })

  },
  //隐藏收缩
  rotatetap () {
    this.setData({
      istogle: !this.data.istogle,
    })
  },

  countDown: function (end) {
    if (typeof end === 'String' || typeof end === 'string') {
      end = end.replace(/-/g, '/')
    } else {
      return
    }
    var endD = +new Date(end)
    var now = +new Date()
    var leftTime = parseInt((endD - now) / 1000)
    leftTime = leftTime <= 0 ? 0 : leftTime
    var time = {}
    if (leftTime <= 0) {
      time.minute = 0
      time.second = 0
      time.leftTime = 0
    }
    else {
      var s = leftTime % 60
      var m = parseInt(leftTime / 60 % 60)

      time.minute = m
      time.second = s
      time.leftTime = leftTime
    }

    this.setData({
      time: time,
    })

    setTimeout(() => {
      this.countDown(end)
    }, 1000)
  },
  //弹框
  paytab: function () {
    let self = this
    self.popPay.accquireOrderInfo(this.data._oid)
    this.setData({
      isShow: true,
    })
  },
  closepal: function () {
    this.setData({
      isShow: false,
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      _oid: options.id,
      itemIcon: this.getItemIcon(options.img),
    })
    this.getdata()
  },

  //租借板块跳转时通过 img 参数透传的物品图（url 编码），其他来源没有该参数时返回空串走默认图标
  getItemIcon: function (img) {
    if (common.isNullOrEmpty(img)) return ''
    try {
      return decodeURIComponent(img)
    } catch (e) {
      return img
    }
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

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
}))
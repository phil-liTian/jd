// views/park/ParkFee/FeeSnapShot/FeeSnapShot.js
var util = require('../../utils/util.js')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '停车信息',
      orderid: 0,
      isShow_modal: false,
      content_modal: '',
      freeAmount: 0,
      infoItem: {},
      rightsModelList: [],
      isNormal: false,
      timeStr: '',
      ywtype_modal: 0, // 默认0用来跳转到url，2,刷新当前页面，1，3.取消订单，其他情况设置其他值
      isShowTitle_modal: false,
      title_modal: '',
      bttype_modal: 1,
      cancelText_modal: '取消',
      confirmText_modal: '确认',
      isOprate: false,

      isBtnDisWrapShow: false,
      isShow_Pay: false,
      // 埋点信息
      _st_data: {
        _cp: 'ParkFee_FeeSnapShot',
        _tit: '停车信息',
      },

      timeSpan: 0, // 系统时间和本地时间的时间差额
      expireDate: '',
      setTimeInterval: null,
      isGetData: false,
      shareData: {
        ShareTitle: '停车信息',
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        mallID: app.globalData.mallId,
        pid: parseInt(options.pid || 8),
        plate: decodeURIComponent(options.plate || ''),
        barcode: decodeURIComponent(options.barcode || ''),
        orderid: parseInt(options.orderid || 0),
        orderNo: options.orderNo,
      })
      // this.changeParentData();
      this.getData()
    },
    changeParentData: function () {
      var pages = getCurrentPages() // 当前页面栈
      if (pages.length > 1) {
        var beforePage = pages[pages.length - 2] // 获取上一个页面实例对象
        if (beforePage.changeData) {
          beforePage.changeData() // 触发父页面中的方法
        }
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
      // this.getData();
      if (this.data.isGetData && this.data.setTimeInterval == null) {
        this.coutDownDiff()
      }
      this.setData({
        isBtnDisWrapShow: false,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      if (this.data.setTimeInterval != null) {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.data.isGetData = false
      if (this.data.setTimeInterval != null) {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null
      }
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? `${shareUrl}&` : `${shareUrl}?`}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    init (res) {
      this.initdata(res, function () {})
    },
    initdata: function (res, callback) {
      const curHandle = this
      if (res != null) {
        // res.createTime = util.formatTime(new Date(res.createTime));
        curHandle.setData({
          infoItem: res,
          isNormal: true,
        })
        if (res.expiredTime) {
          if (res.serverTime) {
            // 系统时间
            var serviceD = new Date(res.serverTime.replace(/-/g, '/')).getTime()
            // 获取系统时间和本地时间的差额
            curHandle.data.timeSpan = serviceD - new Date().getTime()
            curHandle.data.expireDate = res.expiredTime
            console.log('curHandle.data.res', curHandle.data)
            curHandle.coutDownDiff()
          } else {
            curHandle.countDown(res.expiredTime)
          }
        }

        if (callback) {
          callback()
        }
      }
    },
    coutDownDiff () {
      const curHandle = this
      let timer = curHandle.data.timeSpan
      let end = curHandle.data.expireDate
      let endD = +new Date(end.replace(/-/g, '/'))
      let time = {}
      // 获取此刻服务器时间
      let nowServiceTime = new Date().getTime() + timer
      // 获取过期时间与当前服务器时间的差值
      let spanMillisecond = endD - nowServiceTime
      // 剩余秒数
      let leftTime = parseInt(spanMillisecond / 1000)
      console.log('spanMillisecond, leftTime, timer, endD', spanMillisecond, leftTime, timer, endD)
      if (leftTime > 0) {
        var s = leftTime % 60
        var m = parseInt((leftTime / 60) % 60)
        time.minute = this.zeroFill(m)
        time.second = this.zeroFill(s)
        time.leftTime = leftTime
      } else {
        clearInterval(curHandle.data.setTimeInterval)
        time.minute = '00'
        time.second = '00'
        time.leftTime = 0
        curHandle.setData({
          timeStr: '00分00秒',
          isShow_modal: true,
          isShowTitle_modal: false,
          content_modal: '订单超时，请重新下单',
          bttype_modal: 1,
          confirmText_modal: '确认',
          ywtype_modal: 0,
          isShow_Pay: false,
        })
        return
      }
      let str = `${time.minute}分${time.second}秒`
      curHandle.setData({
        timeStr: str,
      })

      if (curHandle.data.setTimeInterval == null) {
        curHandle.data.setTimeInterval = setInterval(function () {
          curHandle.coutDownDiff()
        }, 1000)
        curHandle.data.isGetData = true
      }
    },
    zeroFill: function (str) {
      // 补零方法，str为数字字符串 ，不够补零
      if (str < 10) {
        str = `0${str}`
      }
      return str
    },
    countDown: function (end) {
      const curHandle = this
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
        time.minute = '00'
        time.second = '00'
        time.leftTime = 0

        curHandle.setData({
          isShow_modal: true,
          isShowTitle_modal: false,
          content_modal: '订单超时，请重新下单',
          bttype_modal: 1,
          confirmText_modal: '确认',
          ywtype_modal: 0,
          isShow_Pay: false,
        })
      } else {
        var s = leftTime % 60
        var m = parseInt((leftTime / 60) % 60)

        time.minute = this.zeroFill(m)
        time.second = this.zeroFill(s)
        time.leftTime = leftTime
      }

      let str = `${time.minute}分${time.second}秒`
      curHandle.setData({
        timeStr: str,
      })

      setTimeout(() => {
        this.countDown(end)
      }, 1000)
    },
    countdownItem: function (second) {
      // seconds:秒
      const curHandle = this
      let seconds = parseInt(second)
      let clock = setInterval(function () {
        seconds--
        if (seconds <= 0) {
          clearInterval(clock)
          curHandle.setData({
            isShow_modal: true,
            isShowTitle_modal: false,
            content_modal: '订单超时，请重新下单',
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 0,
            isShow_Pay: false,
          })
        } else {
          let s = seconds % 60,
            m = parseInt(seconds / 60),
            str = `${m}分${s}秒`
          curHandle.setData({
            timeStr: str,
          })
        }
      }, 1000)
    },
    getData () {
      const curHandle = this
      // console.log(curHandle.data);
      const postData = {
        mallID: curHandle.data.mallID,
        orderNo: curHandle.data.orderNo,
        orderID: curHandle.data.orderid,
        parkType: curHandle.options.parkType,
        uuid: common.getLigthUID(),
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/ParkOrderResult`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res && res.d) {
            if (res.d.orderStatus == 1) {
              // 待支付订单状态
              curHandle.init(res.d)
            } else {
              newGoToPage(
                util.createWholeUrl(
                  `/${ 
                    curHandle.data.mallID 
                  }/Order/PayResult?parkType=${curHandle.options.parkType}&orderid=${ 
                    curHandle.data.orderid 
                  }&orderNo=${ 
                    curHandle.data.orderNo}`
                )
              )
              return false
            }
          }
        },
        errorCallback: err => {
          let msg = err.e || '请求失败'
          curHandle.setData({
            isShowTitle_modal: false,
            isShow_modal: true,
            content_modal: `${msg}，请重新下单`,
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 0,
          })
        },
      })
    },
    modal_confirm (e) {
      // console.log(e);
      const curHandle = this
      let type = e.currentTarget.dataset.ywtype
      curHandle.setData({
        isShow_modal: false,
      })
      if (type == 1) {
        curHandle.cancelOrder(true)
      } else if (type == 2) {
        curHandle.data.isOprate = false
        curHandle.getData()
      } else if (type == 3) {
        curHandle.cancelOrder(false)
      } else {
        let url =
          e.currentTarget.dataset.url ||
          util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/PayByPlate?parkType=${curHandle.options.parkType}&pid=${curHandle.data.pid}`)
        console.log(url)
        util.newGoToPage(url, 'redirectTo')
        return
      }
    },
    cancelOrder: function (isTrue) {
      const curHandle = this
      if (curHandle.data.isOprate) {
        return
      }
      curHandle.data.isOprate = true
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        orderID: curHandle.data.orderid,
        parkType: curHandle.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/CancelOrder`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          curHandle.setData({
            isShowTitle_modal: false,
            isShow_modal: true,
            content_modal: '订单取消成功',
            bttype_modal: 1,
            confirmText_modal: isTrue ? '返回缴费首页' : '确认',
            ywtype_modal: 0,
            url_modal: isTrue
              ? curHandle.data.infoItem.plateNo != ''
                ? util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/PayByPlate?parkType=${curHandle.options.parkType}&pid=${curHandle.data.pid}`)
                : curHandle.data.infoItem.barcode != ''
                  ? util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/PayByBarcode?parkType=${curHandle.options.parkType}&pid=${curHandle.data.pid}`)
                  : ''
              : util.createWholeUrl(
                `/${ 
                  curHandle.data.mallID 
                }/ParkFee/FeeDetails?pid=${ 
                  curHandle.data.pid 
                }&plate=${ 
                  curHandle.data.infoItem.plateNo 
                }&barcode=${ 
                  curHandle.data.infoItem.barcode 
                }&parkType=${curHandle.options.parkType}`
              ),
          })
        },
        errorCallback: err => {
          let msg = err.e || '请求失败'
          curHandle.setData({
            isShowTitle_modal: true,
            title_modal: '订单取消失败',
            isShow_modal: true,
            content_modal: msg,
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 0,
            url_modal: util.createWholeUrl(
              `/${ 
                curHandle.data.mallID 
              }/Order/PayResult?parkType=${curHandle.options.parkType}&orderid=${ 
                curHandle.data.orderid 
              }&orderNo=${ 
                curHandle.data.orderNo}`
            ),
          })
        },
      })
    },
    modal_cancel (e) {
      const curHandle = this
      curHandle.setData({
        isShow_modal: false,
      })
    },
    cancelOrderBtn (e) {
      const curHandle = this
      curHandle.setData({
        isShow_modal: true,
        isShowTitle_modal: true,
        title_modal: '确认要取消订单？',
        content_modal: '本订单如使用的优惠内容，取消订单后将回到您的账户中',
        bttype_modal: 2,
        cancelText_modal: '继续缴费',
        confirmText_modal: '确认取消',
        ywtype_modal: 1,
      })
    },
    payOrder (e) {
      const curHandle = this
      if (curHandle.data.isOprate || curHandle.data.isBtnDisWrapShow) {
        return
      }
      curHandle.data.isOprate = true
      curHandle.setData({
        isBtnDisWrapShow: true,
      })

      curHandle.popPay.accquireOrderInfo(curHandle.data.infoItem.payOrderID)
      curHandle.paytab()
      return
    },
    // 弹框
    paytab: function () {
      let self = this
      this.setData({
        isBtnDisWrapShow: false,
        isShow_Pay: true,
      })
    },
    closepal: function (e) {
      const curHandle = this
      curHandle.setData({
        isShow_Pay: false,
        isOprate: false,
      })
    },
  })
)

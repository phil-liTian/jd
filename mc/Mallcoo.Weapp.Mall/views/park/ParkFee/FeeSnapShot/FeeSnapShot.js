// views/park/ParkFee/FeeSnapShot/FeeSnapShot.js
var util = require('../../utils/util.js')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { encryptJson } = require('../../../../utils/util/util.js')
const tdSdk = require('../../../../utils/util/tdSdk.js')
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
      ywtype_modal: 0, //默认0用来跳转到url，2,刷新当前页面，1，3.取消订单，其他情况设置其他值
      isShowTitle_modal: false,
      title_modal: '',
      bttype_modal: 1,
      cancelText_modal: '取消',
      confirmText_modal: '确认',
      isOprate: false,
      intervalTask: null,

      isBtnDisWrapShow: false,
      isShow_Pay: false,
      //埋点信息
      _st_data: {
        _cp: 'ParkFee_FeeSnapShot',
        _tit: '停车信息',
      },

      timeSpan: 0, //系统时间和本地时间的时间差额
      expireDate: '',
      setTimeInterval: null,
      isGetData: false,
      shareData: {
        ShareTitle: '停车信息',
      },
      riskVerifyData: {}, // 风控校验参数
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        mallID: app.globalData.mallId,
        pid: parseInt(options.pid || 5),
        plate: decodeURIComponent(options.plate || ''),
        barcode: decodeURIComponent(options.barcode || ''),
        orderid: parseInt(options.orderid || 0),
      })
      this.changeParentData()
      this.getData()
    },
    changeParentData: function() {
      var pages = getCurrentPages() //当前页面栈
      if (pages.length > 1) {
        var beforePage = pages[pages.length - 2] //获取上一个页面实例对象
        if (beforePage.changeData) {
          beforePage.changeData() //触发父页面中的方法
        }
      }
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
    onHide: function() {
      if (this.data.setTimeInterval != null) {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null
      }
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.data.isGetData = false
      if (this.data.setTimeInterval != null) {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null
      }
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    _taskAbort() {
      let task = this.data.intervalTask
      if (task != null) {
        task.abort()
      }
    },
    init(res) {
      this.initdata(res, function() {})
    },
    initdata: function(res, callback) {
      const curHandle = this
      if (res != null) {
        res.Deduction = util.priceToYuan(res.ParkingFee - res.OrderPrice + res.ChargeAmount)
        res.OrderPrice = util.priceToYuan(res.OrderPrice)
        res.ParkingFee = util.priceToYuan(res.ParkingFee)
        res.PaidAmount = util.priceToYuan(res.PaidAmount)
        res.CreateTime = util.formatTime(new Date(res.CreateTime))
        curHandle.data.freeAmount = res.FreeAmount
        let rightsModelList = []
        if (res.RightsModelList != null) {
          for (var i = 0, len = res.RightsModelList.length; i < len; i++) {
            let v = res.RightsModelList[i],
              name = v.RightsName,
              val = ''
            if (v.RuleShowType === 2) {
              val += '+' + util.priceToYuan(v.Amount) + '元'
            } else {
              if (v.Amount > 0) {
                val += '-' + util.priceToYuan(v.Amount) + '元'
              }
            }
            if (v.Minutes > 0) {
              val += (val == '' ? '' : ',') + '-' + util.revert(v.Minutes)
            }
            rightsModelList.push({ name: name, value: val })
          }
        }
        curHandle.setData({
          infoItem: res,
          rightsModelList: rightsModelList,
          isNormal: true,
        })
        if (!!res.ExpireDate) {
          if (!!res.timetip) {
            //系统时间
            var serviceD = new Date(res.timetip.replace(/-/g, '/')).getTime()
            //获取系统时间和本地时间的差额
            curHandle.data.timeSpan = serviceD - new Date().getTime()
            curHandle.data.expireDate = res.ExpireDate
            console.log('curHandle.data.res', curHandle.data)
            curHandle.coutDownDiff()
          } else {
            curHandle.countDown(res.ExpireDate)
          }
        } else {
          curHandle.countdownItem(res.ExpireTime)
        }
        if (callback) {
          callback()
        }
      }
    },
    coutDownDiff() {
      const curHandle = this
      let timer = curHandle.data.timeSpan
      let end = curHandle.data.expireDate
      let endD = +new Date(end.replace(/-/g, '/'))
      let time = {}
      //获取此刻服务器时间
      let nowServiceTime = new Date().getTime() + timer
      //获取过期时间与当前服务器时间的差值
      let spanMillisecond = endD - nowServiceTime
      //剩余秒数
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
          timeStr: `00分00秒`,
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
        curHandle.data.setTimeInterval = setInterval(function() {
          curHandle.coutDownDiff()
        }, 1000)
        curHandle.data.isGetData = true
      }
    },
    zeroFill: function(str) {
      //补零方法，str为数字字符串 ，不够补零
      if (str < 10) {
        str = '0' + str
      }
      return str
    },
    countDown: function(end) {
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
    countdownItem: function(second) {
      //seconds:秒
      const curHandle = this
      let seconds = parseInt(second)
      let clock = setInterval(function() {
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
    getData() {
      const curHandle = this
      //console.log(curHandle.data);
      let postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        OrderID: curHandle.data.orderid,
        UID: curHandle.uid,
      }
      console.log(postData)
      util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/GetFeeSnapShot'), postData)
        .then(res => {
          //console.log(res);
          if (res != null && res.m != null) {
            if (res.m == 1) {
              let resData = res.d
              //uid = res.uid;
              if (res.e == '已支付') {
                util.newGoToPage(
                  util.createWholeUrl('/' + curHandle.data.mallID + '/Order/PayResult?orderid=' + curHandle.data.orderid + '&pid=' + curHandle.data.pid)
                )
                return false
              } else {
                curHandle.init(resData)
              }
            } else {
              let msg = res.e || '请求失败'
              curHandle.setData({
                isShowTitle_modal: false,
                isShow_modal: true,
                content_modal: res.m == 1163 ? '交易已成功' : msg + '，请重新下单',
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 0,
              })
            }
          }
        })
        .catch(res => {
          if (res != null && res.m != null) {
            let msg = res.e || '请求失败'
            curHandle.setData({
              isShowTitle_modal: false,
              isShow_modal: true,
              content_modal: res.m == 1163 ? '交易已成功' : msg + '，请重新下单',
              bttype_modal: 1,
              confirmText_modal: '确认',
              ywtype_modal: 0,
            })
          }
        })
    },
    modal_confirm(e) {
      //console.log(e);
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
        let url = e.currentTarget.dataset.url || util.createWholeUrl('/' + curHandle.data.mallID + '/ParkFee/PayByPlate?pid=' + curHandle.data.pid)
        console.log(url)
        util.newGoToPage(url, 'redirectTo')
        return
      }
    },
    cancelOrder: function(isTrue) {
      const curHandle = this
      if (curHandle.data.isOprate) {
        return
      }
      curHandle.data.isOprate = true
      var postData = {
        MallID: curHandle.data.mallID,
        OrderID: curHandle.data.orderid,
        UID: curHandle.uid,
      }

      util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/CancelOrderV3'), postData)
        .then(res => {
          curHandle.data.isOprate = false
          console.log(res)
          if (res != null && res.m != null) {
            if (res.m == 1) {
              curHandle.setData({
                isShowTitle_modal: false,
                isShow_modal: true,
                content_modal: '订单取消成功',
                bttype_modal: 1,
                confirmText_modal: isTrue ? '返回缴费首页' : '确认',
                ywtype_modal: 0,
                url_modal: isTrue
                  ? curHandle.data.infoItem.PlateNo != ''
                    ? util.createWholeUrl('/' + curHandle.data.mallID + '/ParkFee/PayByPlate?pid=' + curHandle.data.pid)
                    : curHandle.data.infoItem.Barcode != ''
                    ? util.createWholeUrl('/' + curHandle.data.mallID + '/ParkFee/PayByBarcode?pid=' + curHandle.data.pid)
                    : ''
                  : util.createWholeUrl(
                      '/' +
                        curHandle.data.mallID +
                        '/ParkFee/FeeDetails?pid=' +
                        curHandle.data.pid +
                        '&plate=' +
                        curHandle.data.infoItem.PlateNo +
                        '&barcode=' +
                        curHandle.data.infoItem.Barcode +
                        '&carInputType=' +
                        curHandle.data.infoItem.CarInputType
                    ),
              })
            } else {
              let msg = res.e || '请求失败'
              curHandle.setData({
                isShowTitle_modal: res.m == 1132,
                title_modal: res.m == 1132 ? '订单取消失败' : '',
                isShow_modal: true,
                content_modal: res.m == 1132 ? '该订单已取消' : msg + '，请重新下单',
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 0,
                url_modal:
                  res.m == 1132
                    ? util.createWholeUrl('/' + curHandle.data.mallID + '/Order/PayResult?orderid=' + curHandle.data.orderid + '&pid=' + curHandle.data.pid)
                    : util.createWholeUrl('/' + curHandle.data.mallID + '/ParkFee/PayByPlate?pid=' + curHandle.data.pid),
              })
            }
          }
        })
        .catch(res => {
          if (res != null && res.m != null) {
            let msg = res.e || '请求失败'
            curHandle.setData({
              isShowTitle_modal: res.m == 1132,
              title_modal: res.m == 1132 ? '订单取消失败' : '',
              isShow_modal: true,
              content_modal: res.m == 1132 ? '该订单已取消' : msg + '，请重新下单',
              bttype_modal: 1,
              confirmText_modal: '确认',
              ywtype_modal: 0,
              url_modal:
                res.m == 1132
                  ? util.createWholeUrl('/' + curHandle.data.mallID + '/Order/PayResult?orderid=' + curHandle.data.orderid + '&pid=' + curHandle.data.pid)
                  : util.createWholeUrl('/' + curHandle.data.mallID + '/ParkFee/PayByPlate?pid=' + curHandle.data.pid),
            })
          }
        })
    },
    modal_cancel(e) {
      const curHandle = this
      curHandle.setData({
        isShow_modal: false,
      })
    },
    cancelOrderBtn(e) {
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
    async payOrder() {
      const curHandle = this
      if (curHandle.data.isOprate || curHandle.data.isBtnDisWrapShow) {
        return
      }
      curHandle.data.isOprate = true
      curHandle.setData({
        isBtnDisWrapShow: true,
      })
      curHandle._cancelTask()
      const riskVerifyParams = curHandle.getRiskVerifyData()
      const tdVerifyHeaderParams = await curHandle.getTdVerifyData()
      var postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        UID: curHandle.uid || 0,
        OpenId: curHandle.data.openid,
        MCOpenId: curHandle.data.openid,
        PlateNo: curHandle.data.infoItem.PlateNo,
        Barcode: curHandle.data.infoItem.Barcode,
        OrderID: curHandle.data.orderid,
        FreeMinutes: 0,
        FreeAmount: curHandle.data.freeAmount,
        OrderPrice: util.signFigures(parseFloat(curHandle.data.infoItem.OrderPrice) * 100.0),
        ChargeAmount: curHandle.data.infoItem.ChargeAmount,
        RightsModelList: [],
        ReturnUrl: `${curHandle.data.mDomain}/${curHandle.data.mallID}/Order/PayResult?orderid=`,
        ...riskVerifyParams,
      }
      const encryptData = await encryptJson(postData)
      //车辆车费信息
      curHandle.data.intervalTask = util.invokeAPI_Task(
        util.apiPrefix('/ParkFee/PayFeeV31EnFK'),
        {
          Data: encryptData,
          Channel: 1,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: function(res) {
            curHandle.data.isOprate = false
            curHandle.resetRiskVerifyData()
            if (res?.data?.m == 1) {
              if (util.toNullTrim(res.data.d.PayOrderId) == '') {
                let url = util.createWholeUrl('/' + curHandle.data.mallID + '/Order/PayResult?orderid=' + res.data.d.OrderID + '&pid=' + curHandle.data.pid)
                util.newGoToPage(url)
              } else {
                curHandle.popPay.accquireOrderInfo(res.data.d.PayOrderId)
                curHandle.paytab()
              }
            } else if (res?.data?.m == 1125) {
              //支付价格已过期请取消订单重新下单
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: true,
                title_modal: '停车费已变动',
                content_modal: '抱歉，停车费已变动，请重新确认订单后尽快付款',
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 3,
              })
            } else if (res?.data?.m === 352 || res?.data?.m === 353) {
              // 352 行为验证码 / 353 行为图形验证码
              curHandle._handleRiskVerify(res, res.data.d.Mobile)
            } else {
              const errMsg = res?.statusCode === 404 ? '请求异常（code:404）' : res?.data?.e || ''
              const url = util.createWholeUrl('/' + curHandle.data.mallID + '/Error/Error?msg=' + encodeURIComponent(errMsg) + '&pid=' + curHandle.data.pid)
              util.newGoToPage(url)
            }
            curHandle._resetBtnState()
          },
          errorCallback: function(res) {
            curHandle.data.isOprate = false
            curHandle.resetRiskVerifyData()
            if (res?.errMsg?.indexOf('abort') > -1 || res?.errMsg?.indexOf('fail timeout') > -1) {
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: true,
                title_modal: '核对停车费用失败',
                content_modal: '向停车场核对停车费用无响应，请重试',
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 2,
              })
            } else if (res?.data?.m === 352 || res?.data?.m === 353) {
              // 352 行为验证码 / 353 行为图形验证码
              curHandle._handleRiskVerify(res, res.data.d.Mobile)
            }
            curHandle._resetBtnState()
          },
        }
      )
    },
    _cancelTask() {
      const curhandle = this
      curhandle.data.cancel_Interval = setInterval(function() {
        if (curhandle.data.isOprate) {
          curhandle._taskAbort()
          clearInterval(curhandle.data.cancel_Interval)
        }
      }, 6000)
    },
    paytab: function() {
      this.setData({
        isShow_Pay: true,
      })
    },
    closepal: function(e) {
      this.setData({
        isShow_Pay: false,
      })
    },
    // 统一处理 352/353 行为验证码触发后重新下单
    _handleRiskVerify(res, riskMobile) {
      const d = res.data.d
      const options = {
        extraData: {
          BusinessId: d.BusinessId,
          BusinessOrderNo: d.OrderTradeNo,
          IsVerify: true,
        },
        success: () => {
          this.payOrder()
        },
      }
      if (res.data.m === 352) {
        // 行为验证码（短信）
        common.showToast(res.data.e)
        this.triggerRiskVerify({ ...options, riskCheckType: 3, riskMobile })
      } else if (res.data.m === 353) {
        // 行为图形验证码
        this.triggerRiskVerify(options)
      }
    },
    // 延迟恢复下单按钮状态
    _resetBtnState() {
      setTimeout(() => {
        this.setData({ isBtnDisWrapShow: false })
      }, 200)
    },
    triggerRiskVerify(options) {
      this.selectComponent('#mcRiskPop').init({
        mobileScene: 10,
        versionScene: 'parkpay',
        bizType: 'PARK',
        riskCheckType: options.riskCheckType,
        riskMobile: options.riskMobile,
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail } = data
            if (version === 1) {
              // 自研-普通验证码
              this.data.riskVerifyData = {
                RiskVerify: {
                  Scene: 10,
                  GraphicType: version,
                  GraphicVCode: detail.graphicVcode,
                  Keyword: detail.graphicVcodeKeyword,
                },
                ...options.extraData,
              }
            } else if (version === 2) {
              // 京东-复杂验证码
              this.data.riskVerifyData = {
                RiskVerify: {
                  GraphicType: version,
                  VerifySlideTokenCRequest: {
                    verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
                    sessionId: detail.verifySlideTokenCRequest.SessionId,
                    appId: detail.verifySlideTokenCRequest.AppId,
                    sceneId: detail.verifySlideTokenCRequest.SceneId,
                    ip: detail.verifySlideTokenCRequest.IP,
                    clientType: detail.verifySlideTokenCRequest.ClientType,
                    userAgent: detail.verifySlideTokenCRequest.UserAgent,
                  },
                },
                ...options.extraData,
              }
            } else if (version === 3) {
              // 短信验证
              this.data.riskVerifyData = {
                RiskVerify: {
                  GraphicType: version,
                  SmsVcode: detail.VerifyCode,
                },
                ...options.extraData,
              }
            }
            typeof options.success === 'function' && options.success()
          } else {
            typeof options.fail === 'function' && options.fail()
          }
        },
      })
    },
    resetRiskVerifyData() {
      this.data.riskVerifyData = {}
    },
    getRiskVerifyData() {
      return this.data.riskVerifyData
    },
    getTdVerifyData() {
      return new Promise(async resolve => {
        const res = await tdSdk.getTdTerminalInfo(this)
        let data = {}
        if (res && Object.keys(res)?.length) {
          data = {
            header: {
              'TD-Requested-BlackBox': res.black_box,
            },
          }
        }
        resolve(data)
      })
    },
  })
)

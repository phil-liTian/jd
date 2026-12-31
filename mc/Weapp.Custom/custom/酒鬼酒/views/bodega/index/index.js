const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import { getFocusPhotos } from '../../../extra/apis/common'
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      wListData: [], // 酒窖列表
      pageIndex: 1,
      pageSize: 10,
      buyCount: 1,
      transfcount: 1,
      maxLimit: 50,
      islimite: false,
      isShowTrans: false, // 是否显示转赠弹框
      transdata: { index: -1 }, // 转赠传参数据
      areanum1: 9,
      areanum2: 111,
      isShowText2: true,
      textareafouce2: false,
      isShowText1: true,
      textareafouce1: false,
      ishowinput: false,
      inputval1: '赠酒鬼私定，享馥郁真情', // 转赠标题输入
      inputval2: '特别的情意，给特别的你。酒鬼私定是限量藏品级产品，源于神秘湘西，为您专属定制。', // 转赠副标题输入
      isShowPop: false, // 是否显示生成海报弹框
      reviewpics: {}, // 预览图片数据
      posterdata: '', // 转赠数据
      transidx: '', // 显示转赠订单索引
      isShow: false, // 支付弹框是否显示
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: '',
      intervalStartedpay: false, // 支付倒计时定时器
      setTimeIntervalpay: '', //
      ServiceTime: '', // 服务器当前时间
      timeDiff: 0, // 服务器当前时间与手机当前时间差
      windowHeight: '',
      popHgt: 200,
      h1: '',
      h2: '',
      h3: '',
      cancleObj: {
        show: false,
        title: '提示',
        content: '',
      },
      renNewPop: {
        show: false,
        cellid: '',
        popContent: {},
      },
      chartsPop: {
        tit: '- 数据每日 00:00 更新 -',
        subtit: '',
        cancleBtn: '', // 为空时候不显示
        confirmBtn: '',
        isShowBottomBtn: false, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        backgroundcolor: '#F7F7F7',
        isShow: false,
        height: '88%',
      },
      showinfoPopConten: {
        tit: '存酒指导价说明',
        subtit: '',
        cancleBtn: '', // 为空时候不显示
        confirmBtn: '知道了',
        isShowBottomBtn: true, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '40%',
        isShow: false,
        RuleDesc:
          '<p>平台根据每批次酒的存酒率变化，计算存酒指导价，每日24:00更新本批次酒的存酒指导价：</p><p>存酒指导价 =该批次零售价*(1+1.5*(1-该批次存酒率))</p><p>该批次存酒率= 该批次昨日累计存酒量/该批次昨日累计销售量</p>',
      },
      chartLineData: {}, // 指导价格图标
      isShowfriend: false, // 是否显示二次转赠弹框
      rTime: ['1年', '1个月'], // 续费时长
      curtime: 0,
    },
    handleInfoDialog () {
      this.setData({
        ['showinfoPopConten.isShow']: true,
        ['chartsPop.isShow']: false,
      })
    },
    closeinfopop () {
      this.setData({
        ['showinfoPopConten.isShow']: false,
      })
    },
    closechartspop () {
      this.setData({
        ['chartsPop.isShow']: false,
      })
    },
    // 弹框指导价//获取弹框数据
    handleShowCharts (e) {
      const itemdata = e.currentTarget.dataset.item
      let url = `${api.ApiRootUrl_Shopping}CustomOrder/GetOverView`
      let postData = {
        MallID: getApp().globalData.mallId,
        COrderID: itemdata.COrderID,
        COrderDetailID: itemdata.COrderDetailID,
        Batch: '',
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            let result = res.d
            result.COrderDetailID = itemdata.COrderDetailID
            result.COrderID = itemdata.COrderID
            result.GuidePrice = this.handleNullData(result.GuidePrice)
            result.GuideIncRate = result.GuideIncRate < 0 ? `${result.GuideIncRate}%` : `+${this.handleNullData(result.GuideIncRate)}%`
            result.GuideInc = result.GuideInc < 0 ? `${result.GuideInc}` : `+${this.handleNullData(result.GuideInc)}`
            result.citemarr = [
              { tit: '原价', con: this.handleNullData(result.SalePrice), class: '', unit: '元' },
              { tit: '限量', con: this.handleNullData(result.BatchQty), class: '', unit: '瓶' },
              { tit: '存酒量', con: this.handleNullData(result.DepositQty), class: '', unit: '瓶' },
              { tit: '涨幅', con: `${this.handleNullData(result.SalePriceIncRate)}%`, class: 'red', unit: '' },
              { tit: '已售', con: this.handleNullData(result.SaleQty), class: '', unit: '瓶' },
              { tit: '存酒率', con: `${this.handleNullData(result.DepositRate)}%`, class: '', unit: '' },
              {
                tit: '购买日期',
                con: result.OrderDate,
                class: '',
                unit: '',
              },
              { tit: '批次', con: result.Batch, class: '', unit: '' },
            ]
            result.ttitle = `${result.ProductName}-${result.Batch}`
            result.pagetype = 2
            this.setData({
              chartLineData: result,
              ['chartsPop.isShow']: true,
            })
          }
        },
      })
    },
    handleNullData (value) {
      if (common.isNullOrEmpty(value)) {
        return '0'
      }
      return value
    },
    handleRefresh () {
      this.setData({
        pageIndex: 1,
        wListData: [],
        curtime: 0,
      })
      this.getWinelist()
    },
    handleLoadMore () {
      this.getWinelist()
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      let miniurl = getApp().globalData.homePageUrl
      this.pullDownComponent = this.selectComponent('#pulldown')
      let posterdata = {
        bowknot: 'https://i1.mallcoo.cn/sp_mall/7d44j2b7-13b9-471c-a462-1848c2d7a029.png', // 蝴蝶结
        malllogo: 'https://i1.mallcoo.cn/sp_mall/7146j2e2-307c-496d-b169-07b599769443.png', // 商场logo
        wtit: this.data.inputval1, // 转赠标题
        wstit: this.data.inputval2, // 祝福语
        miniQrcode:
          `${api.ApiRootUrl_LiteApp
          }WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId
          }&path=${encodeURIComponent(miniurl)
          }&mallId=${getApp().globalData.mallId}`, // 分享链接地址
      }
      this.setData({
        posterdata,
      })
      this.gettopht()
    },

    // 获取列表高度
    gettopht () {
      let pgheight = getApp().globalData.windowHeight - getApp().globalData.statusBarHeight
      wx.createSelectorQuery()
        .in(this)
        .select('#olisthd')
        .boundingClientRect(rect => {
          let ht = rect.height
          let windowHeight = this.data.windowHeight
          windowHeight = pgheight - ht - 60
          this.setData({
            windowHeight,
          })
        })
        .exec()
    },

    // 获取订单数据
    getWinelist () {
      let self = this
      wx.showLoading()
      this.pullDownComponent?.loadingStatus(1)
      let mid = getApp().globalData.mallId
      var postData = {
        pi: self.data.pageIndex,
        ps: self.data.pageSize,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/GetCellarList?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          let result = res.d.WineCellars
          let ServiceTime = res.d.ServiceTime
          if (!common.isNullOrEmpty(result) && result.length > 0) {
            let wListData = result
            let reviewpics = self.data.reviewpics
            let list = this.data.wListData
            wListData.map(item => {
              reviewpics = item.Photo
              item.Photoimg = common.formatImgUrl(item.Photo, 750, 750, 0, 100, 'jpg')
              let surl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transorstore?shopid=${item.ShopID}&cellarid=${item.ID
                }&orderid=${item.COrderID}`
              // 转库地址
              item.transWareUrl = `${surl}&transfer=store&IsSend=true`
              // 寄送地址
              item.sendUrl = `${surl}&transfer=transfer&IsSend=true`
              // 总价
              item.TotalPriceShow = common.numSeparateFormat(parseFloat(item.SubTotalPrice).toFixed(2)).split('.')
              item.GuidePriceShow = common.numSeparateFormat(item.GuidePrice)
              list.push(item)
            })

            self.setData({})
            self.setData({
              wListData: list,
              ServiceTime,
              reviewpics,
              pageIndex: (this.data.pageIndex += 1),
            })
            // 储存倒计时
            self.handleInterval()
            self.handleIntervalpay()
            this.pullDownComponent?.loadingStatus(2, result.length == 10)
          } else {
            if (this.data.pageIndex === 1) {
              this.setData({
                wListData: [],
              })
            }
            this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          common.showToast(err?.e || '请求失败')
          this.pullDownComponent?.loadingStatus(-1)
        },
      })
    },
    handleIntervalpay () {
      if (this.data.wListData == null || this.data.wListData.length == 0) {
        return
      }
      if (this.data.intervalStartedpay) {
        return
      }
      this.setData({
        intervalStartedpay: true,
      })
      // todo 开启定时器
      this.timeIntervalpay()
    },
    // 处理定时器
    handleInterval () {
      if (this.data.wListData == null || this.data.wListData.length == 0) {
        return
      }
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
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    timeIntervalpay () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdownpay()
      }, 1000)
      self.setData({
        setTimeIntervalpay: setTimeInterval,
      })
    },
    countdownpay () {
      let self = this
      let list = self.data.wListData
      let dateNow = +new Date()
      if (list.length == 0) return
      list.forEach(item => {
        if (!item.ChangeUnPay) return
        var exprietime = +new Date(item.ChangeTime)
        // 如果当前时间小于储存结束时间则倒计时
        if (item.ChangeTime && dateNow < exprietime) {
          item.paystime = self.getLastTime(dateNow, exprietime, '2')
        } else {
          item.ChangeUnPay = false
        }
      })
      if (list.length > 0) {
        self.setData({
          wListData: list,
        })
      }
    },
    // 倒计时
    countdown () {
      let self = this
      let list = self.data.wListData
      let dateNow = +new Date()
      if (list.length == 0) return

      list.forEach(item => {
        var exprietime = +new Date(item.ExpireTime)
        // 如果当前时间小于储存结束时间则倒计时
        if (item.ExpireTime && dateNow < exprietime) {
          let stime = self.getLastTime(item.StartTime, dateNow)
          item.stime = stime
        }
      })
      if (list.length > 0) {
        self.setData({
          wListData: list,
        })
      }
    },

    // 年月日倒计时
    getLastTime (starttime, endtime, type) {
      let startTime = +new Date(starttime)
      var exprietime = +new Date(endtime)
      let timeDiff = (exprietime - startTime) / 1000
      let result = ''
      let months = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
      let nowYear = new Date(startTime).getFullYear()

      // 判断是不是闰年
      if ((nowYear % 4 == 0 && nowYear % 100 != 0) || nowYear % 400 === 0) months[1] = 29

      var s = parseInt(timeDiff % 60) // 秒
      var m = parseInt((timeDiff / 60) % 60) // 分
      var h = parseInt((timeDiff / 60 / 60) % 24) // 小时
      var d = parseInt(timeDiff / 60 / 60 / 24) // 天
      var y = parseInt(timeDiff / 60 / 60 / 24 / 365) // 年
      if (y > 0 && timeDiff >= 86400 * 365) {
        result += `${y}年`
      }
      if (d > 0) {
        result += `${d}天`
      }
      if (h > 0) {
        result += `${h}小时`
      }
      result += `${m}分`
      result += `${s}秒`
      if (type == '2') {
        result = `${m}:${s}`
      }
      return result
    },

    // 跳转酒窖详情
    godetail (e) {
      let idx = e.currentTarget.dataset.index
      let ID = this.data.wListData[idx].ID
      let mid = getApp().globalData.mallId
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/bodega/detail?id=${ID}&mid=${mid}`
      common.goRoutePage(url)
    },

    // 续费
    goPay: function (res) {
      var self = this
      // 仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
      self.popPay.accquireOrderInfo(res.d.PayOrderId)
      this.setData({
        isShow: true,
      })
    },
    handleRenewSucc () {
      setTimeout(() => {
        this.handleRefresh()
      }, 500)
    },
    // 关闭续费
    closepayToast: function () {
      this.setData({
        isShow: false,
      })
    }, // 姓名填写

    // 跳转我的订单页
    goorderlist () {
      // 我的订单地址
      let myorderUrl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/order/list`
      common.goRoutePage(myorderUrl, 'redirectTo')
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      this.handleRefresh()
    },

    // 预览弹框
    reviewClick (e) {
      let item = e.currentTarget.dataset.item
      common.goRoutePage(
        `${getApp().globalData.domain}a/view/shopping/winebottle?mallId=${getApp().globalData.mallId}&id=${item.COrderDetailID}&cellarId=${item.ID}`
      )
    },

    onShowTextare1 () {
      this.setData({
        ishowinput: true,
        isShowText1: false,
        textareafouce1: true,
      })
    },
    onShowTextare2 () {
      this.setData({
        ishowinput: true,
        isShowText2: false,
        textareafouce2: true,
      })
    },
    // textarea统计输入字数 blur
    textinput1 (e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval1 = this.data.inputval1
      let areanum1 = this.data.areanum1
      let posterdata = this.data.posterdata
      if (len == 0) {
        inputval1 = '赠酒鬼私定，享馥郁真情'
        areanum1 = 11
      } else if (len > 20) {
        inputval1 = value.substring(0, 20)
        areanum1 = 0
      } else if (len <= 20 && len > 0) {
        inputval1 = value
        areanum1 = 20 - len
      }
      posterdata.wtit = inputval1
      this.setData({
        textareafouce1: false,
        isShowText1: true,
        areanum1,
        inputval1,
        posterdata,
      })
    },
    // input
    textinput11 (e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let areanum1 = this.data.areanum1
      let inputval1 = this.data.inputval1
      if (len == 0) {
        inputval1 = ''
        areanum1 = 20
      } else if (len > 20) {
        inputval1 = value.substring(0, 20)
        areanum1 = 0
      } else if (len <= 20 && len > 0) {
        inputval1 = value
        areanum1 = 20 - len
      }
      this.setData({
        areanum1,
        inputval1,
      })
    },
    // input
    textinput22 (e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval2 = this.data.inputval2
      let areanum2 = this.data.areanum2
      if (len == 0) {
        inputval2 = ''
        areanum2 = 150
      } else if (len > 150) {
        inputval2 = value.substring(0, 150)
        areanum2 = 0
      } else if (len <= 150 && len > 0) {
        inputval2 = value
        areanum2 = 150 - len
      }
      this.setData({
        areanum2,
        inputval2,
      })
    },
    // blur
    textinput2 (e) {
      const value = e.detail.value
      const len = parseInt(value.length)
      let inputval2 = this.data.inputval2
      let areanum2 = this.data.areanum2
      const posterdata = this.data.posterdata
      if (len == 0) {
        inputval2 = '特别的情意，给特别的你。酒鬼私定是限量藏品级产品，源于神秘湘西，为您专属定制。'
        areanum2 = 111
      } else if (len > 150) {
        inputval2 = value.substring(0, 150)
        areanum2 = 0
      } else if (len <= 150 && len > 0) {
        inputval2 = value
        areanum2 = 150 - len
      }
      posterdata.wstit = inputval2
      this.setData({
        textareafouce2: false,
        isShowText2: true,
        inputval2,
        posterdata,
        areanum2,
      })
    },
    callbackA (e) {
      let quantity = parseInt(e.detail.count)
      this.setData({
        transfcount: quantity,
      })
    },
    // 确认转库
    confirmtransfort (e) {
      let payorderid = e.currentTarget.dataset.id
      var self = this
      self.popPay.accquireOrderInfo(payorderid)
      self.setData({
        isShow: true,
      })
    },
    // 取消转库
    cancletransport (e) {
      let ReOrderNo = e.currentTarget.dataset.id
      this.setData({
        cancleObj: {
          show: true,
          title: '提示',
          content: '确认取消转库么？',
          type: 'transport',
          id: ReOrderNo,
        },
      })
    },
    cancletransportfun () {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        MallID: mid,
        ReOrderNo: self.data.cancleObj.id,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/CancelCellarChange`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.m == 1) {
            setTimeout(() => {
              common.showToast('取消成功')
              self.handleRefresh()
            }, 300)
          }
        },
        errorCallback: function (res) {
          common.showToast(res?.e || '取消失败请重试')
        },
      })
    },
    // 确认取消转赠
    cancelModel () {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        MallID: mid,
        CellarID: self.data.transdata.WineCellarID,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/Cancel`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.m == 1) {
            self.setData({
              cancleObj: {
                show: false,
              },
            })
            setTimeout(() => {
              common.showToast('取消成功')
              common.goRoutePage(self.data.transdata.transtype == 'delivery' ? self.data.transdata.sendUrl : self.data.transdata.transWareUrl)
            }, 300)
          }
        },
        errorCallback: function (res) {
          common.showToast(res?.e || '取消失败请重试')
        },
      })
    },
    hideRefuseConModal (e) {
      if (e.type == 'cancelCallBack') {
        this.setData({
          cancleObj: {
            show: false,
          },
        })
      } else {
        if (this.data.cancleObj?.type == 'transport') {
          // 取消转库
          this.cancletransportfun()
        } else {
          // 取消转赠
          this.cancelModel()
        }
      }
    },
    // 转库或者寄送要调用转赠接口判断
    handletransport (e) {
      let item = e.currentTarget.dataset.item
      let type = e.currentTarget.dataset.type
      let transdata = this.data.transdata
      transdata.WineCellarID = item.ID
      transdata.transtype = type
      transdata.sendUrl = item.sendUrl
      transdata.transWareUrl = item.transWareUrl
      this.setData({
        transdata,
      })
      let btntype = type == 'delivery' ? '1' : '2'
      this.judgeTransfer({ type: type, ...item, btntype: btntype })
    },
    judgeTransfer (item) {
      let transdata = this.data.transdata
      var postData = {
        MallID: getApp().globalData.mallId,
        CellarID: transdata.WineCellarID,
        BtnType: item?.btntype || '0',
      }
      wx.showLoading({
        title: '请求中',
        mask: true,
      })
      var url = `${api.ApiRootUrl_Shopping}CustomGift/GetDetail?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (!common.isNullOrEmpty(item)) {
            // 弹框提示
            if (res?.d?.ID != 0) {
              this.setData({
                cancleObj: {
                  show: true,
                  title: '提示',
                  content: `确认取消转赠并${item.type == 'delivery' ? '储存' : '转库'}么？`,
                },
              })
            } else {
              common.goRoutePage(item.type == 'delivery' ? item.sendUrl : item.transWareUrl)
            }
            return
          }
          if (res?.m == 1 && res?.d && res?.d?.ID != 0) {
            console.log('之前转赠过...')
            transdata.Quantity = res.d.Quantity
            transdata.GiftCode = res.d.GiftCode
            transdata.minLimit = res.d.Quantity
            let len1 = 20 - res.d.Title.length
            let len2 = 150 - res.d.SubTitle.length
            this.setData({
              inputval1: res.d.Title,
              areanum1: len1,
              inputval2: res.d.SubTitle,
              areanum2: len2,
              buyCount: res.d.Quantity,
              transfcount: res.d.Quantity,
              transdata,
              isShowTrans: true,
            })
            this.getheight()
          } else {
            transdata.GiftCode = ''
            this.setData({
              isShowTrans: true,
              transdata,
            })
            this.getheight()
          }
        },
        errorCallback: res => {
          wx.hideLoading()
          if (common.isNullOrEmpty(item)) {
            this.setData({
              isShowTrans: true,
            })
            this.getheight()
          } else {
            common.goRoutePage(item.type == 'delivery' ? item.sendUrl : item.transWareUrl)
          }
        },
      })
    },
    handleTransferdata () {
      let transdata = this.data.transdata
      let posterdata = this.data.posterdata
      // 生成海报二维码上需要带上转赠码
      let miniurl = `${getApp().globalData.domain}a/view/shopping/transfer?mallId=${getApp().globalData.mallId}&WineCellarID=${transdata.WineCellarID
        }&GiftCode=${transdata.GiftCode}`
      posterdata.miniQrcode =
        `${api.ApiRootUrl_LiteApp
        }WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId
        }&path=${encodeURIComponent(miniurl)
        }&mallId=${getApp().globalData.mallId}`
      this.setData({
        posterdata,
        isShowTrans: false,
        isShowPop: true,
      })
      // 生成海报
      this.selectComponent('#cposter').createBill()
    },
    // 显示转赠弹框
    transferTap (e) {
      let idx = e.currentTarget.dataset.index
      let wListData = this.data.wListData
      let posterdata = this.data.posterdata
      let transdata = this.data.transdata
      posterdata.wineImg = common.formatImgUrl(wListData[idx].Photo, 600, 600, 0, 100, 'png')
      posterdata.wineImg1 = common.formatImgUrl(wListData[idx].Photo, 422, 337, 1, 100, 'png')
      // 转赠跳转数据
      transdata.WineCellarID = wListData[idx].ID
      transdata.Quantity = wListData[idx].Quantity
      transdata.minLimit = 1
      this.setData({
        posterdata,
        transdata,
        isShowTrans: true,
      })
      // 判断是否已经转赠过
      // this.judgeTransfer()
      this.getheight()
    },
    getheight () {
      // 获取转赠弹框内容高度
      wx.createSelectorQuery()
        .in(this)
        .select('.inner')
        .boundingClientRect(rect => {
          this.setData({
            h1: rect.height,
          })
        })
        .exec()

      wx.createSelectorQuery()
        .in(this)
        .select('.ft')
        .boundingClientRect(rect => {
          this.setData({
            h2: rect.height,
          })
        })
        .exec()

      wx.createSelectorQuery()
        .in(this)
        .select('.hd')
        .boundingClientRect(rect => {
          this.setData({
            h3: rect.height,
          })
        })
        .exec()

      setTimeout(() => {
        console.log('h1', this.data.h1)
        console.log('h2', this.data.h2)
        console.log('h3', this.data.h3)
        let ht = this.data.h1 - this.data.h2 - this.data.h3 / 3
        this.setData({
          popHgt: ht,
        })
      }, 1000)
    },
    // 关闭转赠弹框
    closetpop () {
      this.setData({
        isShowTrans: false,
      })
    },

    // 生成海报弹框
    sendposter () {
      // 没有转赠过则生成转赠码，再去生成海报
      this.getTransCode()
    },

    // 点击转赠好友
    sendfriend () {
      this.setData({
        isShowfriend: true,
      })
    },

    // 关闭二次确认弹框
    closefred () {
      this.setData({
        isShowfriend: false,
      })
    },

    // 转赠码
    getTransCode () {
      let self = this
      let mid = getApp().globalData.mallId
      let transdata = self.data.transdata
      var postData = {
        MallID: mid,
        WineCellarID: transdata.WineCellarID,
        Quantity: this.data.transfcount,
        Title: self.data.inputval1,
        SubTitle: self.data.inputval2,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomGift/SendAsGift?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.m == 1) {
            transdata.GiftCode = res.d.GiftCode
            self.setData({
              transdata,
            })
            self.handleTransferdata()
          }
        },
        errorCallback: function (res) {
          common.showToast(res?.e || '请求失败')
        },
      })
    },
    // 续费
    cellarRenew (e) {
      let renewtype = this.data.curtime == 0 ? '12' : '1'
      var postData = {
        CellarID: e.currentTarget.dataset.id,
        RenewType: renewtype,
      }
      wx.showLoading()
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/CellarRenewDetail?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m == 1) {
            let result = res.d
            result.MonthExpireTime = common.dateFormat(result.MonthExpireTime, 'yyyy年MM月dd日 HH:mm:ss')
            result.ExpireTime = common.dateFormat(result.ExpireTime, 'yyyy年MM月dd日 HH:mm:ss')
            result.MonthlyPrice = common.numSeparateFormat(parseFloat(result.MonthlyPrice).toFixed(2)).split('.')
            result.PayPriceshow = common.numSeparateFormat(parseFloat(result.PayPrice).toFixed(2)).split('.')
            result.ExpireTimeend = this.data.curtime == 0 ? result.ExpireTime : result.MonthExpireTime
            result.PayPrice = this.data.curtime == 0 ? result.PayPriceshow : result.MonthlyPrice
            this.setData({
              renNewPop: {
                show: true,
                cellid: e.currentTarget.dataset.id,
                popContent: result,
              },
            })
          } else {
            common.showToast(res?.e || '获取续费信息失败请重试')
          }
        },
        errorCallback: res => {
          wx.hideLoading()
          common.showToast(res?.e || '获取续费信息失败请重试')
        },
      })
    },
    norerenew () {
      this.setData({
        ['renNewPop.show']: false,
        curtime: 0,
      })
    },
    makesurerenew () {
      this.setData({
        ['renNewPop.show']: false,
      })
      let renewtype = this.data.curtime == 0 ? '12' : '1'
      var postData = {
        CellarID: this.data.renNewPop.cellid,
        RenewType: renewtype,
      }
      var url = `${api.ApiRootUrl_Shopping}CustomCellar/CellarRenew?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            if (res?.d?.Price > 0) {
              this.goPay(res)
            } else {
              common.showToast('续费成功')
              setTimeout(() => {
                this.handleRefresh()
              }, 1000)
            }
          } else {
            common.showToast(res?.e || '续费失败请重试')
          }
        },
        errorCallback: res => {
          common.showToast(res?.e || '续费失败请重试')
        },
      })
    },

    // 选择续费时长tab
    selectime (e) {
      const idx = e.currentTarget.dataset.index
      let popContent = this.data.renNewPop.popContent
      this.setData({
        curtime: idx,
        ['renNewPop.popContent.PayPrice']: idx === 0 ? popContent.PayPriceshow : popContent.MonthlyPrice,
        ['renNewPop.popContent.ExpireTimeend']: idx === 0 ? popContent.ExpireTime : popContent.MonthExpireTime,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (e) {
      if (!!e && e.from != 'button') {
        const promise = new Promise(resolve => {
          getFocusPhotos({
            Code: 'JGJHomeShareImage',
          }).then(res => {
            if (!res.d) {
              resolve({})
              return
            }
            const item = res.d[0] || {}
            console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', dealWidthImage(res.Photo))
            resolve({
              path: common.getShareUrl(decodeURIComponent(this.pageUrl)),
              imageUrl: dealWidthImage(item.Photo),
            })
          })
        })
        return {
          path: common.getShareUrl(decodeURIComponent(this.pageUrl)),
          promise,
        }
      } else {
        // 转赠弹框中的分享
        this.setData({
          isShowTrans: false,
          isShowfriend: false,
        })
        return new Promise((resolve, reject) => {
          let self = this
          let mid = getApp().globalData.mallId
          let transdata = self.data.transdata
          var postData = {
            MallID: mid,
            WineCellarID: transdata.WineCellarID,
            Quantity: self.data.transfcount,
            Title: self.data.inputval1,
            SubTitle: self.data.inputval2,
          }
          var url = `${api.ApiRootUrl_Shopping}CustomGift/SendAsGift?_mid=${mid}`
          common.invokeAPI(url, postData, {
            successCallback: function (res) {
              if (res.m == 1) {
                let transdata = self.data.transdata
                transdata.GiftCode = res.d.GiftCode
                let mid = getApp().globalData.mallId
                let img = self.data.posterdata.wineImg1
                let miniurl = `${getApp().globalData.domain}a/view/shopping/transfer?mallId=${getApp().globalData.mallId}&WineCellarID=${transdata.WineCellarID
                  }&GiftCode=${transdata.GiftCode}&mid=${mid}` // 跳转链接;
                let shareUrl = `/pages/index/index?q=${encodeURIComponent(miniurl)}`

                resolve({
                  title: self.data.inputval1,
                  path: shareUrl,
                  imageUrl: img,
                })
              } else {
                common.showToast(res?.e || '请求失败！')
              }
            },
            errorCallback: err => {
              common.showToast(err?.e || '请求失败！')
            },
          })
        })
      }
    },
  })
)

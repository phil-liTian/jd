const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      responsdata: {},
      isIos: getApp().globalData.isIos || false,
      headborder: [],
      modearray: {},
      showmail: false,
      shoppingCartIds: [],
      propertyValueIds: '',
      productId: '',
      quantity: 1,
      addrId: '',
      userAddressBox: {}, // 用户地址模块
      showaddress: false,
      shopGroup: {}, // 商户聚合（key：shopID）
      deliveryInfosForItem: {},
      rawDeliveryInfosForItem: [],
      itemList: [],
      chooseAddressUrl: '',
      totalInfo: {}, // 所有商品总价格
      canSubmit: true,
      params: {},
      shopItemIndex: 0,
      submitOrderFlag: false,
      txtIdentityName: '', // 清关信息名字
      txtIdentityNo: '', // 清关信息身份证
      // hasCustomClear:false,
      // userBonus:0,
      clientRemark: {}, // 用户留言{sid:内容}
      placeholderval: '选填，填写内容需与商家协商并确认',
      onFocus: true, // textarea焦点是否选中
      isShowText: true, // 控制显示 textarea 还是 text
      remark: '', // 用于存储textarea输入内容
      isShow: false, // 支付弹框是否显示
      ishowinput: false,
      _isShow: false,
      _bottom: '-100%',
      indexNum: 0,
      leftlist: [],
      rigthlist: [
        {
          index: 0,
          isselected: true,
          name: '上午 10:00-12:00',
          neednamestart: '10:00:00',
          neednameend: '12:00:00',
          showname: '10:00-12:00',
        },
        {
          index: 1,
          isselected: false,
          name: '下午 17:00-19:00',
          neednamestart: '17:00:00',
          neednameend: '19:00:00',
          showname: '17:00-19:00',
        },
      ],
      indexNumright: 0,
      choosetimeindex: 0,
      choosetimedata: [],
      currentDeliveryMode: {
        deliveryModelCanUse: false, // 选择第几个配送方式
      },
      tapData: [],
      selectmodeleindex: 0,
      deliverySelectedArray: [], // 选中的物流数组 选择地址后只更新地址 保存之前选择的物流方式
      // ischecked: false, //优惠是否选中
      couplist: [],
      extraData: {},
      refreshData: {},
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: '',
      seckill: {
        isHaveNoSeckill: true,
      },
      showTips: false, // 友情提醒
      confirmType: 0, // 0 表示正常 不传默认0  1 表示拼团
      gaID: 0,
      gLadderID: 0,
      gOrderID: 0,
      promotionTips: false, // 电商补差提醒
      promotionTipContent: '',
      distributerNo: '',
      daid: 0,
      subscribeMessageConfig: [
        {
          msgkey: 400, // 自提+物流订单去支付
          template: null,
        },
        {
          msgkey: 401, // 纯自提订单去支付
          template: null,
        },
        {
          msgkey: 402, // 纯物流订单去支付
          template: null,
        },
        {
          msgkey: 403, // 拼团订单去支付
          template: null,
        },
        {
          msgkey: 4002, // 寄存单下单支付以及线下打款
          template: null,
        },
      ],
      subscribeMsgkey: 0,
      channelCode: '', // 卓越大屏id
      isShowNMAConfirm: false, // 新会员活动
      nmaContent: '', // 新会员专享弹框内容
      invoiceData: { invoiceConfig: {} },
      isShowInvoice: false, //
      switchStatus: false,
      invoiceID: 0,
      transferType: '', // transfer邮寄 store 储存，
      uniqueID: '', // 储存id
      // 储存方式弹框
      showStorePop: false,
      showStorePopConten: {
        tit: '',
        subtit: '',
        isShowBottomBtn: false, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '80%',
        titleImg: '', //
        contentImg: '', //
      },
      showDeliveryTypecontent: {
        tit: '选择配送方式',
        subtit: '',
        cancleBtn: '', // 为空时候不显示
        confirmBtn: '完成',
        isShowBottomBtn: true, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '40%',
      },
      WineLabelId: 0,
      WineLabelBackId: '',
      WineWishId: '',
      WishTitle: '',
      WTFont: '',
      WishContent: '',
      WCFontSize: '',
      WCFont: '',
      COrderID: '',
      COrderDetailID: '',
      ShopID: '',
      actID: '',
      storeTypeData: {},
      currentStoreIndex: [0, 0], // 0是原来的 1 现在的
      shopGroupNew: {},
      discountdataChoose: {}, // 选择了优惠组件后的数据
      distributionCode: '',
      isSupply: false,
      inputPoint: 0, // 输入的酒币兑换
      changeInputPoint: 0, // 确认兑换的积分
      disCountPintData: { amount: 0, amountShow: '' },
      pointDialog: {
        tit: '酒币抵现',
        isShowBottomBtn: false,
        height: '40%',
        isShowClose: true,
        isShow: false,
        maxBounsShow: [],
        maxBouns: 0,
        userAllBouns: '',
      },
      jiubiDisArr: [],
      sureDiscount: false,
      DistributOrderNo: '', // 员工代下单单号
      isStaff: false, // 是否员工下单
    },
    handleJiubiRadio(e) {
      let rindex = e.currentTarget.dataset.index
      let jarr = this.data.jiubiDisArr
      jarr.forEach((item, index) => {
        item.cur = index == rindex
      })
      this.setData({
        jiubiDisArr: jarr,
        ['pointDialog.height']: rindex == 1 ? '60%' : '40%',
      })
    },
    handleShowPointDialog() {
      this.setData({
        ['pointDialog.isShow']: true,
      })
    },
    closePointPop() {
      this.setData({
        ['pointDialog.isShow']: false,
      })
    },
    handleChangePointAll() {
      this.setData({
        inputPoint: this.data.pointDialog.maxBouns,
      })
    },
    handleSaveInput() {
      this.setData({
        sureDiscount: this.data.jiubiDisArr[1].cur,
        ['pointDialog.isShow']: false,
        changeInputPoint: this.data.jiubiDisArr[1].cur ? this.data.inputPoint : this.data.changeInputPoint,
      })
      // 手动输入时候获取抵扣金额
      this.getPromotionPrice(1)
    },
    handleInputPoint(e) {
      let value = e.detail.value
      if (value > this.data.pointDialog.maxBouns) {
        value = this.data.pointDialog.maxBouns
      }
      this.setData({
        inputPoint: value,
      })
    },
    stroeInfoClick() {
      this.setData({
        showStorePop: true,
      })
    },
    closeinfopop() {
      this.setData({
        showStorePop: false,
      })
    },
    // 选择储存item
    handleStoreClick(e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        currentStoreIndex: [this.data.currentStoreIndex[0], index],
      })
      let nowstoreprice = this.data.storeTypeData.Items[this.data.currentStoreIndex[1]].UnitFee
      // let oringnalprice = this.data.storeTypeData.Items[this.data.currentStoreIndex[0]].UnitFee
      if (this.data.storeTypeData.Items[this.data.currentStoreIndex[1]].HaveFree) {
        nowstoreprice = 0
      }
      let oringnalStoreFee = parseFloat(this.data.totalInfo.storeFee)
      let nowtotalStoreFee = nowstoreprice * this.data.totalInfo.count
      let chatotal = nowtotalStoreFee - oringnalStoreFee
      let totalPrice = parseFloat(this.data.totalInfo.totalPrice) + chatotal
      totalPrice = totalPrice > 0 ? totalPrice : 0
      this.setData({
        uniqueID: this.data.storeTypeData.Items[this.data.currentStoreIndex[1]].UniqueID,
        ['totalInfo.storeFee']: parseFloat(nowtotalStoreFee).toFixed(2),
        ['totalInfo.storeFeeShow']: common.numSeparateFormat(parseFloat(nowtotalStoreFee).toFixed(2)),
        ['totalInfo.totalPrice']: parseFloat(totalPrice).toFixed(2),
        ['totalInfo.totalPriceShow']: common.numSeparateFormat(parseFloat(totalPrice).toFixed(2)).split('.'),
      })
      if (!this.data.isSupply) {
        this.getPromotionPrice(0)
      }
    },
    // 储存或者邮寄
    // handletransferType(e) {
    //   let type = e.currentTarget.dataset.type
    //   this.setData({
    //     transferType: type,
    //   })
    // },
    showInvoice() {
      this.setData({
        isShowInvoice: true,
      })
    },
    closeinvoicepop() {
      this.setData({
        isShowInvoice: false,
      })
    },
    invoiceIDFun(e) {
      this.setData({ invoiceID: e.detail })
    },

    // 友情提醒
    closedTips: function () {
      this.setData({
        showTips: false,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.data.seckill.isHaveSeckill) {
        this.getServerTime()
      }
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
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 防止预览页面过来的时候过多的参数导致异常
      let cookiedata = common.getCookie(`${getApp().globalData.mallId}_confirmOptions`)
      if (options?.flag === 'orderconfirm' && !common.isNullOrEmpty(cookiedata)) {
        options = JSON.parse(cookiedata)
      }
      // 从品鉴会三五好友下单
      if (options?.IsTastWine) {
        this.setData({
          IsTastWine: true,
          WineID: options?.wineid,
        })
      }
      var shoppingCartIdsStr = common.isNullOrEmpty(options.shoppingCartIdsStr) ? '' : JSON.parse(options.shoppingCartIdsStr)
      var propertyValueIds = common.isNullOrEmpty(options.propertyValueIds) ? '' : options.propertyValueIds
      var productId = common.isNullOrEmpty(options.productId) ? '' : options.productId
      var quantity = common.isNullOrEmpty(options.quantity) ? 0 : options.quantity
      // var addrId = common.isNullOrEmpty(common.getCookie("shoppingAddressID")) ? '' : common.getCookie("shoppingAddressID");//先从cookie 获取
      var addrId = common.isNullOrEmpty(options.addrId) ? '' : options.addrId // 先从cookie 获取
      // var seckillid = common.isNullOrEmpty(options.seckillid) ? '' : options.seckillid
      var confirmType = common.isNullOrEmpty(options.confirmType) ? 0 : options.confirmType
      let headborderList = Array.prototype.map.call([...Array(22)], (_, i) => {
        return i
      })
      this.setData({
        jifen: getApp().globalData.jifen,
        headborder: headborderList,
        shoppingCartIds: shoppingCartIdsStr,
        propertyValueIds: propertyValueIds,
        productId: productId,
        quantity: quantity,
        addrId: addrId,
        fx: options.fx || '',
        room_id: options.room_id || '',
        confirmType: confirmType,
        gLadderID: common.isNullOrEmpty(options.gLadderID) ? 0 : options.gLadderID,
        gaID: common.isNullOrEmpty(options.gaID) ? 0 : options.gaID,
        gOrderID: common.isNullOrEmpty(options.gOrderID) ? 0 : options.gOrderID,
        distributerNo: common.isNullOrEmpty(options.distributerNo) ? '' : options.distributerNo,
        daid: common.isNullOrEmpty(options.daid) ? 0 : options.daid,
        DistributOrderNo: options?.DistributOrderNo || '',
        // seckillid: seckillid,
        params: {
          shoppingCartIds: shoppingCartIdsStr,
          productId: productId,
          propertyValueIds: propertyValueIds,
          quantity: quantity,
          addrId: addrId,
          payType: null,
          deliveryTypes: {},
        },
        channelCode: options?.channelCode || '',
        // 酒鬼酒定制
        ShopID: options.shopid,
        WineLabelId: options.wineLabelID,
        WineLabelBackId: options.wineLabelBackID,
        WineWishId: options.wineWishID,
        WishTitle: decodeURIComponent(options.wishTitle) || '',
        WTFont: options.wTFont || '',
        WishContent: decodeURIComponent(options.wishContent) || '',
        WCFont: options.wCFont || '',
        WCFontSize: options?.WCFontSize || '',
        COrderID: options.COrderID || '',
        COrderDetailID: options.COrderDetailID || '',
        actID: options.actID || '',
        transferType: options?.transfer || 'transfer',
        titleImg: options?.titleImg || '', //
        contentImg: options?.contentImg || '', //
        distributionCode: options?.distributionCode || '',
        uniqueID: options?.uniqueID || '',

        UniqueCode: options?.UniqueCode || '', // h5传过来的key
        isSupply: options?.distributionCode?.indexOf('supply') >= 0 || options?.distributionCode?.indexOf('staff') >= 0,
        jiubiDisArr: [
          { tit: `不使用${getApp().globalData.jifen}`, cur: true },
          { tit: `使用${getApp().globalData.jifen}`, cur: false },
        ],
        isStaff: options?.distributionCode?.indexOf('staff') >= 0,
      })
      if (!common.isLogin() && !common.isNullOrEmpty(options)) {
        common.setCookie(`${getApp().globalData.mallId}_confirmOptions`, JSON.stringify(options))
        let comfirmURL = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/order/confirm?flag=orderconfirm`
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(comfirmURL)}`,
          'redirectTo',
        )
      } else {
        this.getdates()
        this.getdata()
      }
    },
    getsotredata(dataresult) {
      let url = `${api.ApiRootUrl_Shopping}CustomConfig/GetDepositConfig`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId, ShopID: this.data.ShopID },
        {
          successCallback: res => {
            if (res?.d && res?.m == 1) {
              let result = res.d
              let yfontarr = ['ywj-kucang', 'ywj-jiaoc', 'ywj-dongcang', 'ywj-quanc']
              let cur = 0
              res.d.Items.forEach((item, index) => {
                item.Photo = common.formatImgUrl(item.Photo, 152, 152, 0, 100, 'jpg')
                item.AmountShow = common.numSeparateFormat(parseFloat(item.UnitFee).toFixed(2))
                if (item.UnitFee > 0) {
                  // item.AmountShow = common.numSeparateFormat(parseFloat(item.Amount).toFixed(2))
                  item.pshow = `¥${item.AmountShow}/年`
                } else {
                  // item.AmountShow = '免费'
                  item.pshow = '免费'
                }
                item.yfont = yfontarr[index % 4]
                if (this.data.uniqueID == item.UniqueID) {
                  cur = index
                }
              })
              this.setData({
                storeTypeData: result,
                ['currentStoreIndex[1]']: cur,
              })
            }
            this.dealShop(dataresult)
          },
          errorCallback: err => {
            this.dealShop(dataresult)
          },
        },
      )
    },
    newAddressData(newdata) {
      // 表示地址选择的处理
      if (newdata.pageType == 0) {
        this.data.addrId = newdata.addrId
        this.getdata()
      } else if (newdata.pageType == 1) {
        this.data.invoiceData.AddrId = newdata.addrId
        this.data.invoiceData.Mobile = newdata.Mobile
        this.data.invoiceData.UserName = newdata.UserName
        this.data.invoiceData.Address = newdata.Address
        this.setData({
          invoiceData: this.data.invoiceData,
        })
        this.getdata()
      }
    },
    // 选择优惠
    checktap(e) {
      // if (e.currentTarget.dataset.index == this.data.index) {
      //   this.setData({
      //     ischecked: !this.data.ischecked,
      //   })
      // }
      let index = e.currentTarget.dataset.key
      let arrs = this.data.couplist
      if (arrs[index].ischecked == false) {
        arrs[index].ischecked = true
      } else {
        arrs[index].ischecked = false
      }
      console.log(arrs)
      this.setData({
        couplist: arrs,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      // this.getdata();
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },
    handleswitchbtn(e) {
      this.setData({
        switchStatus: e.detail,
      })
    },
    // 获取配送时间
    getdates: function () {
      var self = this
      var currentTime = Date.now()
      var currentDate = new Date(currentTime)
      var currenHours = currentDate.getHours()
      var indext = currenHours >= 18 ? 2 : 1
      var timesStamp = currentDate.getTime()
      var currenDay = currentDate.getDay()
      var dates = []
      for (var i = 0; i < 7; i++) {
        var nowstamp = timesStamp + 24 * 60 * 60 * 1000 * (i + indext)
        var week = `周${'日一二三四五六'.charAt(new Date(nowstamp).getDay())}`
        var month = new Date(nowstamp).getMonth() + 1
        var days = new Date(nowstamp).getDate()
        var str = `${month}月${days}日${week}`
        var datestr = common.dateFormat(new Date(nowstamp), 'yyyy-MM-dd')
        dates.push({
          index: i,
          isselect: i == 0 ? true : false,
          date: str,
          needdate: datestr,
          week: week,
        })
      }
      self.setData({
        leftlist: dates,
      })
    },
    onShowTextare(e) {
      // 显示textare
      var self = this
      let sid = e.currentTarget.dataset.id
      var newshopGroup = self.data.shopGroup
      newshopGroup[sid].isShowText = false

      self.setData({
        shopGroup: newshopGroup,
        ishowinput: true,
      })
    },

    // 获取数据_mid=' + getApp().globalData.mallId +
    getdata: function () {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })

      var typeurl = 'CustomOrder/Confirm'
      var url = `${api.ApiRootUrl_Shopping + typeurl}?_mid=${getApp().globalData.mallId}`
      let discode =
        !common.isNullOrEmpty(self.data.distributionCode) &&
          (self.data.distributionCode?.indexOf('supply') > -1 || self.data.distributionCode?.indexOf('staff') > -1)
          ? self.data.distributionCode.split(',')[1]
          : self.data.distributionCode
      let postdata = {
        ShoppingCartIds: self.data.shoppingCartIds,
        Quantity: self.data.quantity,
        COrderID: self.data.COrderID,
        DistributOrderNo: self.data.DistributOrderNo,
        DistributCode: discode,
        SelfBuy: self.data.distributionCode?.indexOf('supply') > -1 ? true : false,
        UniqueCode: self.data.UniqueCode,
        AddrId: self.data.addrId,
        ProductId: self.data.productId,
        PropertyValueIds: self.data.propertyValueIds,
      }
      // 品鉴会三五好友
      if (this.data.IsTastWine) {
        postdata = Object.assign({}, postdata, { IsTastWine: true })
      }
      // 分销员自用提货
      if (!common.isNullOrEmpty(self.data.distributionCode) && self.data.distributionCode?.indexOf('distributer') > -1) {
        postdata.DistributCode = ''
      }
      common.invokeAPI(url, postdata, {
        successCallback: function (res) {
          // 设置收货地址
          if (res && res.d && res.d != null) {
            let isHaveSeckill = false // 是否有秒杀商品
            let isHaveNoSeckill = false // 是否有秒杀商品
            wx.hideLoading()
            var isAllStorePickup = !res.d.judge.isOneExistsLogistics // res.d.judge.isAllSp ||
            var addid = common.isNullOrEmpty(res.d.addr) ? '' : res.d.addr.id
            var url =
              `${self.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList` +
              `?pageType=0&attrId=${addid}&callbackUrl=${encodeURIComponent(self.pageUrl)}`
            self.setData({
              chooseAddressUrl: url,
            })
            if (!common.isNullOrEmpty(res.d.addr)) {
              if (!common.isNullOrEmpty(res.d.addr.mobile)) {
                res.d.addr.mobile = common.mobileDimmed(res.d.addr.mobile)
              }
              self.setData({
                addrId: res.d.addr.id,
                userAddressBox: {
                  data: res.d.addr,
                  ishow: true,
                  btndisable: '',
                },
              })
            } else {
              self.setData({
                addrId: '',
                userAddressBox: {
                  data: {},
                },
              })
            }

            self.setData({
              showaddress: true,
            })
            let ol = res.d.ol
            let psm = res.d.psm
            let seckill = {}
            for (var i in ol) {
              if (ol[i].isinseckill) {
                isHaveSeckill = true
              } else {
                isHaveNoSeckill = true
              }
            }

            if (isHaveSeckill) {
              seckill.isHaveSeckill = true
            } else {
              seckill.isHaveSeckill = false
            }
            if (isHaveNoSeckill) {
              seckill.isHaveNoSeckill = true
            } else {
              seckill.isHaveNoSeckill = false
            }

            if (common.isNullOrEmpty(res.d.remind)) {
              res.d.remind = ''
              self.setData({
                showTips: false,
              })
            } else {
              self.setData({
                showTips: true,
              })
            }
            psm.forEach(item => {
              if (item.PromotionType === 1001) {
                item.orgPromotionPrice = item.PromotionPrice
              }
            })
            // 处理商品
            self.setData({
              seckill: seckill,
              itemList: res.d.ol,
              promList: psm,
              promListTemp: psm,
              rawDeliveryInfosForItem: res.d.fl,
              responsdata: res.d,
              ShopID: res.d.ol[0].sid,
              ['invoiceData.invoiceConfig']: res.d.config,
            })

            if (self.data.transferType == 'store') {
              self.getsotredata(res.d) // 获取储存方式
            } else {
              self.dealShop(res.d)
            }

            // self.currentDeliveryModelGet()
          }
        },
        errorCallback: function (err) {
          wx.hideLoading()
          self.setData({
            showaddress: false,
          })
          // 限购进入，直接提示后返回上一页
          if (err?.m == 803 || err?.m == 800 || err?.m == -1) {
            if (self.data.confirmType == 1) {
              self.setData({
                isShowNMAConfirm: true,
                nmaContent: err?.e || '请求失败',
              })
            } else {
              wx.showModal({
                title: err.e,
                content: '',
                showCancel: false,
                cancelText: '',
                cancelColor: '',
                confirmText: '确定',
                confirmColor: '',
                success: function (res) {
                  wx.navigateBack({})
                },
                fail: function (res) { },
                complete: function (res) { },
              })
            }
          } else {
            common.showToast(err?.e || '请求失败')
          }
        },
      })
    },
    // 处理定时器
    handleInterval: function () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      // todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    // 倒计时处理
    countdown: function () {
      // obj:dom对象 end:过期时间
      let self = this
      let shopGroup = this.data.shopGroup
      var now = self.data.serverTime
      for (var i in shopGroup) {
        for (var n in shopGroup[i].deliveryGroup) {
          for (var m in shopGroup[i].deliveryGroup[n].iidListnew) {
            let item = shopGroup[i].deliveryGroup[n].iidListnew[m]
            if (item.isinseckill) {
              let endTime = item.seckillnedTime
              var end = +new Date(common.dateFormat(endTime, 'yyyy/MM/dd HH:mm:ss'))
              if (now < end) {
                var leftTime = parseInt((end - now) / 1000)
                var s = Math.floor(leftTime % 60)
                var m = Math.floor((leftTime / 60) % 60)
                var h = Math.floor((leftTime / 60 / 60) % 24)
                var d = Math.floor(leftTime / 60 / 60 / 24)
                if (h < 10) {
                  h = `0${h}`
                }
                if (s < 10) {
                  s = `0${s}`
                }
                if (m < 10) {
                  m = `0${m}`
                }
                let surTime = {}
                surTime.hour = h
                surTime.min = m
                surTime.sec = s
                surTime.day = d
                item.surTime = surTime
              } else {
                item.isinseckill = false
                this.setData({
                  intervalStarted: false,
                })
                clearInterval(this.data.setTimeInterval)
                this.getdata()
              }
            }
          }
        }
      }
      now += 1000
      this.setData({
        shopGroup: shopGroup,
        serverTime: now,
      })
    },
    // 获取服务器时间
    getServerTime: function () {
      let self = this
      let url = `${api.ApiRootUrl_Shopping}seckill/getservertime`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            if (res.d != null) {
              let time = res.d
              let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              self.setData({
                serverTime: serverTime,
              })
              self.handleInterval()
            }
          },
          errorCallback: function (res) { },
        },
      )
    },
    // 处理商品
    dealShop: function (resdata) {
      var shopdata = resdata.ol
      var shopGroup = {}
      var itemList = resdata.ol
      var deliveryInfosForItem = {}
      var self = this
      // 商品列表
      for (var i = 0; i < shopdata.length; i++) {
        var item = shopdata[i]
        if (self.data.distributionCode?.indexOf('supply') > -1) {
          item.p2 = self.handleSupplyPrice({ price: item.p2, bkgeRate: resdata.bkgeRate, pkgSvcRate: resdata.pkgSvcRate, reBkgeRate: resdata.reBkgeRate })
        }
        if (!shopGroup.hasOwnProperty(item.sid)) {
          shopGroup[item.sid] = {
            sid: item.sid,
            sName: item.sName,
            totalPrice: 0,
            totalBonus: 0,
            totalQua: 0,
            totalDiscountBonus: 0,
            totalBonusAfterDiscount: 0,
            totalDiscountPrice: 0,
            totalPriceAfterDiscount: 0,
            itemGroup: {}, // 此商户所属的商品集合（key：productID）
            deliveryGroup: [], // 此商户所属的运输方式聚合
            remark: '', // 留言
            isShowText: true,
          }
        }
        var shop = shopGroup[item.sid]

        // 商户总积分计算
        if (((item.et & 2) == 2 || item.et == 4) && item.b >= 0) {
          shop.totalBonus += item.qua * parseFloat(item.b)
          shop.totalDiscountBonus += item.qua * parseFloat(item.dbonus)
          shop.totalBonusAfterDiscount += item.qua * parseFloat(item.b2)
        }
        // 商户总金额计算
        if (((item.et & 1) == 1 || item.et == 4) && item.p > 0) {
          shop.totalPrice += item.qua * parseFloat(item.p)
          shop.totalDiscountPrice += item.qua * parseFloat(item.dprice)
          shop.totalPriceAfterDiscount += item.qua * parseFloat(item.p2)
        }
        // 商户总商品数量
        shop.totalQua += item.qua

        // 根据item聚合的sku
        if (!shop.itemGroup.hasOwnProperty(item.iid)) {
          shop.itemGroup[item.iid] = []
        }
        item.pShow = common.numSeparateFormat(parseFloat(item.p).toFixed(2)).split('.')
        shop.itemGroup[item.iid].push(i)
      }
      // //处理限购以及库存问题 不同的定制是不同的订单
      resdata.stockList.forEach(item => {
        itemList.forEach(items => {
          if (item.ProductID == items.iid && items.proIds == item.PropertyValueIds) {
            items.maxLimit = item.Stock
            item.Stock -= 1
            item.Stock = item.Stock > 0 ? item.Stock : 0
          }
        })
      })

      // 处理配送
      // 配送方式
      for (var i = 0; i < resdata.fl.length; i++) {
        var freight = resdata.fl[i]
        if (freight.sid <= 0) {
          // 表示有商品仅支持物流，且用户未选择收货地址，所以此处直接提示用户
          wx.showModal({
            title: '',
            content: '抱歉，有选中商品不支持自提，请先填写收货地址',
            showCancel: false,
            cancelText: '',
            cancelColor: '',
            confirmText: '确定',
            confirmColor: '',
            success: function (res) { },
            fail: function (res) { },
            complete: function (res) { },
          })
          return
        }
        var deliveryItemList = self.getItemListByiidsList(freight.iidList, itemList)

        var isshowsend = false
        for (var j = 0; j < deliveryItemList.length; j++) {
          item = deliveryItemList[j]
          var price = self.getPrice({
            value: item.p,
          })
          if (item.isSBDTime) {
            isshowsend = item.isSBDTime
          }
          item.p = price
          var bonus = self.getBonus({
            value: item.b,
          })
          item.b = bonus
          // var proNames = self.getProNames(item.proNames)
          // item.proNames = proNames actType = 2创始版本 1 私定
          item.proNamesNew = item.actType == 1 ? `${item.property1name}｜${item.property2name}｜${item.winelabelname} ` : item.proNames
          var urlold = 'i1.mallcoo.cn/'
          var url = item.img
          if (url.indexOf(urlold) != -1) {
            url = url.substring(url.indexOf(urlold) + urlold.length)
          }
          var imgUrl = common.formatImgUrl(url, 750, 750, 1, 80)
          item.img = imgUrl
          item.detailurl = `${self.domain}a/custom/shopping/${getApp().globalData.mallId}/Product/Detail?id=${item.iid}`
          deliveryItemList[j] = item
        }
        freight.isshowsend = isshowsend
        freight.iidListnew = deliveryItemList
        // 商户配送方式聚合 START
        shopGroup[freight.sid].deliveryGroup.push(freight)
        // 商户配送方式聚合 END

        // 配送方式处理 START
        deliveryInfosForItem[freight.deliverKey] = {}
        // var jdcode = false;
        for (var j = 0; j < freight.l.length; j++) {
          var a =
            freight.l[j].tfn +
            (freight.l[j].JDSendCheckCode == 0 ? (freight.l[j].amount == 0 ? '  (免费)' : `  (${common.numFormat(freight.l[j].amount, 2)}元` + ')') : '(--元)')
          freight.l[j].showname = (freight.l[j].tf == 0 || self.data.addrId) && freight.l[j].JDSendCheckCode == 0 ? a : `${freight.l[j].tfn}(--元)`
          deliveryInfosForItem[freight.deliverKey][freight.l[j].tf] = freight.l[j]
        }
        // 选择地址后重新处理物流
        var deyindex = 0
        for (var dey in self.data.deliverySelectedArray) {
          if (freight.deliverKey == self.data.deliverySelectedArray[dey].deliverKey) {
            deyindex = self.data.deliverySelectedArray[dey].seclectindex
          }
        }
        freight.currentDeliveryMode = {
          deliveryModelCanUse: (freight.l[deyindex].tf <= 0 || self.data.addrId) && freight.l[deyindex].JDSendCheckCode == 0,
          deliveryModelCannotUseDesc: freight.l[deyindex].JDSendCheckMessage, // 当前配送方式是否支持
          deliveryModelCannotUseCode: freight.l[deyindex].JDSendCheckCode, // 配送不支持code
          deliveryModelCannotUseDisplay: freight.l[deyindex].JDSendCheckMessage, // 当前配送方式是否支持
          deliveryModelNeedAddress: freight.l[deyindex].tf > 0,
        }
        // 配送方式处理 END
      }

      // 清关信息展示及自动填写
      self.setCustomClear(resdata.judge.HasCustomClear)

      self.setData({
        shopGroup: shopGroup,
        shopGroupNew: shopGroup,
        deliveryInfosForItem: deliveryInfosForItem,
      })
      if (self.data.seckill.isHaveSeckill) {
        self.getServerTime()
      }

      // 设置配送方式默认选中及选择事件绑定
      self.setTransportForm()
      console.log(shopGroup)
    },
    // 拼接接口所需商品信息
    getDiscountArr() {
      const self = this
      let tempEArr = []
      self.data.itemList.forEach(item => {
        // if (!item.isinseckill){
        tempEArr.push({
          ShopID: item.sid,
          PropertyValueIds: item.proIds, // 要求传proIds替代skuid
          BuyCount: item.qua,
          Price: item.p2,
          Points: item.b2,
          SumPrice: item.sp,
          RefID: item.seckillid,
        })
        // }
      })
      let tempE = {
        ExtendIn_Items: tempEArr,
      }
      return tempE
    },
    // 优惠核心回调
    discountRefresh(e) {
      const that = this
      let data = e.detail.data
      let type = e.detail.type
      this.setData({
        discountdataChoose: { data, type },
      })
      if (type == 0) {
        that.getPromotionPrice(0)
      }
    },
    // 实时获取优惠金额
    getPromotionPrice(type, rightsListShow) {
      // rightsListShow 表示优惠组件刷新后self.discountModal?.getRightsModelList() 未及时刷新导致的错误的取到上次的操作
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let tempE = self.getDiscountArr()
      self.discountModal = this.selectComponent('#discountModal')
      let result = rightsListShow ? { list: [] } : self.discountModal?.getRightsModelList()
      let Vcodes = []
      result?.list.forEach(item => {
        let tempA = item.RightsID.split(',')
        Vcodes = Vcodes.concat(tempA)
      })

      var url = `${api.ApiRootUrl_Shopping}CustomOrder/GetPromotionPrice?_mid=${getApp().globalData.mallId}`
      let postData1 = {
        ExtendIn: JSON.stringify(tempE),
        Vcodes: Vcodes,
        UseBonus: this.data.changeInputPoint,
        DepositUniqueID: common.isNullOrEmpty(this.data.uniqueID) ? '' : this.data.uniqueID,
        Type: type,
      }
      let postData2 = Object.assign({}, postData1, { DiscountList: JSON.stringify(result?.list) })

      // 品鉴箱押金没有优惠组件,品鉴箱标准有优惠组件
      let postData = self.data.responsdata.showCouponModule ? postData2 : postData1

      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          console.log('totalInfo = ', self.data.totalInfo)
          let promList = self.data.promList
          if (res == null || res.d == null) {
            return
          }
          let list = res.d.Promotions
          let newPromList = []
          let alldiscountPrice = 0 // 总的优惠金额
          let alldiscountPoints = 0 // 总的优惠积分
          if (!common.isNullOrEmpty(res.d.Tips)) {
            self.setData({
              promotionTips: true,
              promotionTipContent: res.d.Tips,
            })
          } else {
            self.setData({
              promotionTips: false,
              promotionTipContent: res.d.Tips,
            })
          }
          for (var i in promList) {
            if (promList[i].PromotionType == 100) {
              // 秒杀的单独提出来
              newPromList.push(promList[i])
            }
          }
          if (list && list.length > 0) {
            for (var i in list) {
              newPromList.push(list[i])
            }
          }
          for (var i in newPromList) {
            alldiscountPrice += newPromList[i].PromotionPrice
            alldiscountPoints += newPromList[i].PromotionPoints
          }
          // console.log("newPromList = ", newPromList)
          // console.log("alldiscountPrice = ", alldiscountPrice)
          var del_TotalPrice = self.data.totalInfo.del_TotalPrice
          var totalstoreFee = self.data.totalInfo.storeFee
          var totalPrice = parseFloat(
            parseFloat(self.data.totalInfo.p) - parseFloat(alldiscountPrice) - parseFloat(self.data.totalInfo.memberdiscount),
          ).toFixed(2)
          var totalPoints = parseFloat(self.data.totalInfo.b - alldiscountPoints)
          totalPrice = totalPrice >= 0 ? totalPrice : 0
          alldiscountPrice = totalPrice <= 0 ? parseFloat(self.data.totalInfo.p) : alldiscountPrice
          alldiscountPrice = self.getPrice({ value: alldiscountPrice })
          let dealtotalPricevalus = parseFloat(totalPrice) + parseFloat(del_TotalPrice) + parseFloat(totalstoreFee)
          let totalPricevalue = parseFloat(self.data.totalInfo.p) - parseFloat(alldiscountPrice)
          if (self.data.sureDiscount) {
            dealtotalPricevalus = dealtotalPricevalus - parseFloat(res.d.DeductMoney)
            totalPricevalue = totalPricevalue - -parseFloat(res.d.DeductMoney)
          }
          var dealtotalPrice = self.getPrice({
            value: parseFloat(dealtotalPricevalus).toFixed(2),
          })
          totalPrice = parseFloat(totalPricevalue).toFixed(2)
          totalPrice = self.getPrice({ value: totalPrice })
          totalPoints = self.data.totalInfo.b - alldiscountPoints
          self.setData({
            disCountPintData: { amount: res.d.DeductMoney, amountShow: common.numSeparateFormat(res.d.DeductMoney) },
            promList: newPromList,
            ['totalInfo.p2']: totalPrice,
            ['totalInfo.b2']: totalPoints,
            ['totalInfo.totalPrice']: dealtotalPrice,
            ['totalInfo.totalPriceShow']: common.numSeparateFormat(dealtotalPrice).split('.'),
            ['totalInfo.alldiscountPrice']: alldiscountPrice,
          })
          if (type == 0) {
            self.setData({
              inputPoint: res.d.DeductBonus,
              changeInputPoint: res.d.DeductBonus,
              ['pointDialog.userAllBouns']: common.numSeparateFormat(res.d.UserBonus),
              ['pointDialog.maxBouns']: res.d.DeductBonus,
              ['pointDialog.maxBounsShow']: common.numSeparateFormat(res.d.DeductBonus),
            })
          }
        },
        errorCallback: function (err) {
          wx.hideLoading()
        },
      })
    },
    // 设置订单金额小计
    setOrderTotalInfo: function () {
      var self = this
      var canSubmit = true
      var totalPrice = 0
      var totalDiscountPrice = 0
      var totalPriceAfterDiscount = 0

      var totalBonus = 0
      var totalDiscountBonus = 0
      var totalBonusAfterDiscount = 0

      var totalQuantity = 0
      // 总配送金额
      var del_TotalPrice = 0
      // 总配送积分
      var del_TotalBonus = 0
      // 秒杀节省的总金额
      var seckillTotalPrice = 0

      // console.log(JSON.stringify(self.data.shopGroup))
      for (var i in self.data.shopGroup) {
        if (!self.data.shopGroup.hasOwnProperty(i)) {
          continue
        }
        for (var j in self.data.shopGroup[i].deliveryGroup) {
          for (var k in self.data.shopGroup[i].deliveryGroup[j].iidListnew) {
            // 商户总积分计算
            let item = self.data.shopGroup[i].deliveryGroup[j].iidListnew[k]
            if (((item.et & 2) == 2 || item.et == 4) && item.b >= 0) {
              totalBonus += item.qua * parseFloat(item.b)
              totalDiscountBonus += item.qua * parseFloat(item.dbonus)
              totalBonusAfterDiscount += item.qua * parseFloat(item.b2)
            }
            // 商户总金额计算
            if (((item.et & 1) == 1 || item.et == 4) && item.p > 0) {
              totalPrice += item.qua * parseFloat(item.p)
              totalDiscountPrice += item.qua * parseFloat(item.dprice)
              totalPriceAfterDiscount += item.qua * parseFloat(item.p2)
            }
            totalQuantity += item.qua
          }
        }
      }

      for (var i in self.data.promList) {
        if (self.data.promList[i].PromotionType == 100) {
          seckillTotalPrice = self.data.promList[i].PromotionPrice
        }
      }
      let totalStoreFee = 0
      // 处理配送费用
      if (self.data.transferType == 'transfer') {
        for (var i in self.data.deliveryInfosForItem) {
          var tf = self.data.params.deliveryTypes[i]
          // 选择了物流类型
          if (!common.isNullOrEmpty(tf)) {
            try {
              // totalPrice += self.data.deliveryInfosForItem[i][tf].amount;
              // totalBonus += self.data.deliveryInfosForItem[i][tf].amountToBonus;

              del_TotalBonus += self.data.deliveryInfosForItem[i][tf].amountToBonus
              del_TotalPrice += self.data.deliveryInfosForItem[i][tf].amount
            } catch (e) {
              canSubmit = canSubmit && false
            }
          } else canSubmit = canSubmit && false
        }
      } else {
        // 处理储存费用
        let nowstoredata = self.data.storeTypeData.Items[self.data.currentStoreIndex[1]]
        let amount = nowstoredata.HaveFree ? 0 : nowstoredata.UnitFee
        totalStoreFee += amount * totalQuantity
      }

      var allprice = parseFloat(totalPriceAfterDiscount) + parseFloat(del_TotalPrice) + parseFloat(totalStoreFee)
      var alldiscountPrice = self.getPrice({
        value: totalPrice - parseFloat(totalPriceAfterDiscount),
      })
      seckillTotalPrice = self.getPrice({
        value: seckillTotalPrice,
      })

      self.setData({
        totalInfo: {
          memberdiscount: self.getPrice({
            value: alldiscountPrice,
          }),
          count: totalQuantity,
          storeFee: self.getPrice({
            value: totalStoreFee,
          }),
          storeFeeShow: common.numSeparateFormat(
            self.getPrice({
              value: totalStoreFee,
            }),
          ),
          b: self.getBonus({
            value: totalBonus,
          }),
          b2: self.getBonus({
            value: totalBonusAfterDiscount,
          }),
          dbonus: self.getBonus({
            value: totalDiscountBonus,
          }),

          q: parseInt(totalQuantity),
          p: self.getPrice({
            value: totalPrice,
          }),
          pshow: self
            .getPrice({
              value: totalPrice,
            })
            .split('.'),
          p2: self.getPrice({
            value: totalPriceAfterDiscount,
          }),
          dprice: self.getPrice({
            value: totalDiscountPrice,
          }),
          del_TotalPrice: self.getPrice({
            value: del_TotalPrice,
          }),
          del_TotalBonus: self.getBonus({
            value: del_TotalBonus,
          }),
          totalPrice: self.getPrice({
            value: allprice,
          }),
          totalPriceShow: common
            .numSeparateFormat(
              self.getPrice({
                value: allprice,
              }),
            )
            .split('.'),
          seckillTotalPrice: self.getPrice({
            value: seckillTotalPrice,
          }),
          alldiscountPrice: self.getPrice({
            value: alldiscountPrice,
          }),
        },
        canSubmit: canSubmit,
      })
      console.log('totalInfo = ', self.data.totalInfo)
      // 优惠列表
      console.log('优惠列表confirm', new Date().getTime())
      var showPromotionCoupon = self.getPrice({ value: self.data.totalInfo.totalPrice - self.data.totalInfo.del_TotalPrice })

      self.handleDiscountRefreshNew(showPromotionCoupon)
      // 获取积分抵扣的金额
      if (!this.data.isSupply) {
        this.getPromotionPrice(0)
      }
    },

    // 设置配送方式默认选中
    setTransportForm: function () {
      let self = this
      for (var i = 0; i < self.data.rawDeliveryInfosForItem.length; i++) {
        var deliveryItem = self.data.rawDeliveryInfosForItem[i]
        // 如果一条运费中聚合了多个商品，则每个商品配置的配送方式肯定一样，所以只取第一个商品出来比较就行
        var item = self.getItemByID(deliveryItem.iidList[0])
        var tftype
        var deliverykey = deliveryItem.deliverKey
        // 物流和自提都显示$.inArray(1, item.dtl) != -1 && $.inArray(2, item.dtl) != -1
        if (item.dtl.indexOf(1) != -1 && item.dtl.indexOf(2) != -1) {
          deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
          tftype = deliveryItem.l[0].tf
        }
        // 只显示物流
        else if (item.dtl.indexOf(1) == -1) {
          // $.inArray(1, item.dtl) == -1
          // 获取物流中第一个物流方式，并将其作为默认选中
          deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
          tftype = deliveryItem.l[0].tf
        }
        // 只显示自提
        else if (item.dtl.indexOf(2) == -1) {
          // $.inArray(2, item.dtl) == -1
          deliveryItem.defaultvalue = [0, 0]
          tftype = 0
        }
        // 选择地址后重新处理物流
        var selectmodeleindex = 0
        for (var dey in self.data.deliverySelectedArray) {
          if (deliveryItem.deliverKey == self.data.deliverySelectedArray[dey].deliverKey) {
            tftype = self.data.deliverySelectedArray[dey].tftype
            deliverykey = self.data.deliverySelectedArray[dey].deliverKey
            deliveryItem.defaultvalue = [0, tftype]
            selectmodeleindex = self.data.deliverySelectedArray[dey].seclectindex
          }
        }
        if (self.data.deliveryInfosForItem[deliverykey]) {
          var _deli = self.data.deliveryInfosForItem[deliverykey][tftype]
          if (!_deli) {
            common.showToast('请选择您的收货地址')
            return
          }
          // 显示人民币
          // var a = _deli.tfn +  (_deli.amount == 0 ? "(免费)" : "(" + common.numFormat(_deli.amount, 2) + '元'+ ")");
          deliveryItem.deliveryName = _deli.showname
          deliveryItem.seclectindex = selectmodeleindex
          self.setData({
            selectmodeleindex: selectmodeleindex,
            // [`currentDeliveryMode.selectmodeleindex`]: selectmodeleindex,
            // currentDeliveryMode: {
            //   selectmodeleindex: selectmodeleindex,
            // },
          })
        }
        self.data.params.deliveryTypes[deliverykey] = tftype
      }
      self.setData({
        shopGroup: self.data.shopGroup,
        shopGroupNew: self.data.shopGroup,
      })
      self.currentDeliveryModelGet()
      // 设置订单金额小计
      self.setOrderTotalInfo()
    },
    // 订单提交
    async submitOrder(e) {
      var self = this
      let newPayType = e.currentTarget.dataset.paytype
      if (self.data.submitOrderFlag) {
        common.showToast('请勿重复提交订单')
        return
      }
      var data = {}
      var canSubmit = self.data.canSubmit
      if (!canSubmit) {
        common.showToast('请选择配送方式')
        return
      }

      data.addrId = self.data.addrId || ''

      // 真实姓名
      data.identityName = common.isNullOrEmpty(self.data.txtIdentityName) ? '' : self.data.txtIdentityName
      // 身份证号
      data.identityNo = common.isNullOrEmpty(self.data.txtIdentityNo) ? '' : self.data.txtIdentityNo
      // 若有商品开启了清关信息填写，则必须要填写真实姓名和身份证号
      if (self.data.responsdata.judge.HasCustomClear) {
        if (common.isNullOrEmpty(data.identityName)) {
          common.showToast('请填写真实姓名（购买的商品中，需要过海关）')
          // $("#txtIdentityName").focus;
          return
        }
        if (common.isNullOrEmpty(data.identityNo)) {
          common.showToast('请填写身份证号（购买的商品中，需要过海关）')
          // $("#txtIdentityNo").focus;
          return
        }
      }

      // 若填写了真实姓名和身份证号，则必须对其格式进行验证
      if (!common.isNullOrEmpty(data.identityName)) {
        // 验证真实姓名是否符合要求的格式（2到20位汉字）
        var reg = /^[\u4E00-\u9FA5]{2,20}$/
        if (!reg.test(data.identityName)) {
          common.showToast('您输入的真实姓名不正确，请重新输入')
          // ("#txtIdentityName").focus;
          return
        }
      }
      if (!common.isNullOrEmpty(data.identityNo)) {
        // 验证身份证号是否符合要求的格式
        var checkCardResult = common.checkIDCard(self.data.txtIdentityNo)
        if (!checkCardResult) {
          common.showToast('您输入的身份证无效，请重新输入有效证件')
          return
        }
      }
      // 选购的商品
      var buyItems = []
      var transportFormType
      for (var i in self.data.itemList) {
        var ele = self.data.itemList[i]
        var clientRemark = common.isNullOrEmpty(self.data.clientRemark[ele.sid]) ? '' : self.data.clientRemark[ele.sid]
        // 处理用户选择的配送方式
        var transportFormType = -1
        for (var j in self.data.rawDeliveryInfosForItem) {
          var deliveryItem = self.data.rawDeliveryInfosForItem[j]
          if (deliveryItem.iidList.indexOf(ele.iid) > -1) {
            transportFormType = self.data.params.deliveryTypes[deliveryItem.deliverKey]
            break // 跳出本 each 循环
          }
        }
        // console.log("ele = " + JSON.stringify(ele))
        // 商家对应选择的配送方式
        var itempushdata = {
          propertyValueIds: ele.proIds,
          productID: ele.iid,
          Quantity: ele.qua,
          DeliverType: self.data.transferType == 'transfer' ? 1 : 2,
          productName: ele.iName,
          clientRemark: clientRemark,
          transportFormType: transportFormType,
          backupfield1: ele.backupfield1,
          backupfield2: ele.backupfield2,
          seckillid: ele.seckillid,
          distributerNo: ele.disno,
          daid: ele.daid,
          channelCode: !!ele.channelCode ? ele.channelCode : self.data.channelCode,
          WineLabelId: ele.winelabelid,
          WineLabelBackId: ele.winelabelbackid,
          WineWishId: ele.winewishid,
          WishTitle: ele.wishtitle,
          WTFont: ele.wtfont,
          WishContent: ele.wishcontent,
          WCFont: ele.wcfont,
          WCFontSize: ele.wcfontsize || self.data.WCFontSize,
          TitleImg: self.data.titleImg || ele.titleimg || '', //
          ContentImg: self.data.contentImg || ele.contentImg || '', //
          TitleConfigID: ele.titleId,
          TitleTemplateID: ele.titleTemplateId,
          WCTextAlign: ele.wcTextAlign,
          WCVerticalAlign: ele.wcVerticalAlign,
        }
        if (self.data.confirmType == 1) {
          itempushdata.gaid = self.data.gaID
          itempushdata.gladderid = self.data.gLadderID
          itempushdata.gorderid = !common.isNullOrEmpty(self.data.gOrderID) ? self.data.gOrderID : 0
        }
        if (!common.isNullOrEmpty(self.data.distributerNo)) {
          itempushdata.distributerNo = `${self.data.distributerNo}`
          itempushdata.daid = parseInt(self.data.daid)
        }
        buyItems.push(itempushdata)
      }

      // if (self.data.responsdata.judge.isAllSp) {
      //   data.addrId = '';
      // }
      var isgoon = true
      if (self.data.transferType == 'transfer') {
        // 是否都支持自提
        if (!self.data.responsdata.judge.isAllSp && common.isNullOrEmpty(data.addrId)) {
          common.showToast('请选择收货地址')
          return
        }
        for (var i in self.data.shopGroup) {
          var datasend = self.data.shopGroup[i].deliveryGroup
          for (var j in datasend) {
            var itemdata = datasend[j]
            if (itemdata.defaultvalue != null && itemdata.defaultvalue.length > 1) {
              var type = itemdata.defaultvalue[1]
              var starttime = itemdata.SBDTimeStart
              var endtime = itemdata.SBDTimeEnd
              if (type == 4 && itemdata.isshowsend) {
                if (common.isNullOrEmpty(starttime)) {
                  common.showToast('请选择配送时段')
                  isgoon = false
                  break
                } else {
                  buyItems[j].SBDTimeStart = starttime
                  buyItems[j].SBDTimeEnd = endtime
                }
              }
            }
          }
        }
      }

      if (!isgoon) {
        return
      }

      // 需要用积分抵扣则判断用户积分是否充足
      if (self.data.totalInfo.b2 > 0 && self.data.totalInfo.b2 > self.data.responsdata.judge.UserBonus) {
        common.showToast(
          `${self.data.jifen}不足（总共需要${self.data.jifen}：${self.data.totalInfo.b2},您当前${self.data.jifen}：${self.data.responsdata.judge.UserBonus}）`,
        )
        return
      }

      data.itemsStr = buyItems
      data.guid = common.Guid.newGuid().toString() //
      data.type = 0 // 区分平台？
      self.setData({
        submitOrderFlag: true,
      })

      // 提交 _mid=' + getApp().globalData.mallId +
      wx.showLoading({
        title: '提交中',
        mask: true,
        success: function (res) { },
        fail: function (res) { },
        complete: function (res) { },
      })
      if (common.isNullOrEmpty(data.identityName) || data.identityName == 'null' || data.identityName == 'undefined') {
        data.identityName = ''
      }
      if (common.isNullOrEmpty(data.identityNo) || data.identityNo == 'null' || data.identityNo == 'undefined') {
        data.identityNo = ''
      }

      data.shoppingCartIds = self.data.params.shoppingCartIds
      if (common.isNullOrEmpty(data.shoppingCartIds)) {
        data.shoppingCartIds = []
      }
      let tempE = ''
      if (self.data.seckill.isHaveNoSeckill && self.data.confirmType != 1) {
        let result = self.discountModal?.getRightsModelList()
        tempE = result?.list?.length > 0 ? JSON.stringify(result.list) : ''
      }
      // 储存方式
      let DepositUniqueID = self.data.transferType == 'store' ? self.data.storeTypeData?.Items[self.data.currentStoreIndex[1]].UniqueID : ''

      console.log(`data.itemsStr = ${data.itemsStr}`)
      var urlrootStr = 'order/OrderSubmit'
      if (self.data.confirmType == 1) {
        urlrootStr = 'Group/GroupSubmit'
      }
      urlrootStr = 'CustomOrder/Submit'
      var url = `${api.ApiRootUrl_Shopping + urlrootStr}?_mid=${getApp().globalData.mallId}`
      // 线下付款
      if (newPayType == 'underLinePay') {
        url = `${api.ApiRootUrl_Shopping}/CustomOrder/OrderSubmitByRemit?_mid=${getApp().globalData.mallId}`
      }
      const applyId = await this.requestSubscribeMessageByMsgkey(4002)
      let discoden =
        self.data.distributionCode?.indexOf('supply') > -1 || self.data.distributionCode?.indexOf('staff') > -1
          ? self.data.distributionCode.split(',')[1]
          : self.data.distributionCode
      let postData = {
        ShoppingCartIds: data.shoppingCartIds,
        AddrId: self.data.addrId,
        ProductModelList: data.itemsStr,
        DataSource: 11,
        MsgAuthApplyId: applyId,
        guid: data.guid,
        IdentityName: data.identityName,
        IdentityNo: data.identityNo,
        PromotionData: tempE,
        DepositUniqueID: DepositUniqueID,
        UseBonus: self.data.sureDiscount ? self.data.changeInputPoint : '',
        DistributCode: discoden,
        SelfBuy: self.data.distributionCode?.indexOf('supply') > -1 ? true : false,
        DistributOrderNo: self.data.DistributOrderNo || '',
      }

      // 品鉴会三五好友
      if (self.data.IsTastWine) {
        postData = Object.assign({}, postData, { WineID: self.data.WineID })
      }

      if (self.data.distributionCode?.indexOf('supply') > -1) {
        postData.selfbuy = true
      }
      // 分销员自用提货
      if (!common.isNullOrEmpty(self.data.distributionCode) && self.data.distributionCode?.indexOf('distributer') > -1) {
        postData.DistributCode = ''
      }
      if (!!self.data.responsdata.config && self.data.responsdata.config.SupportInvoice && self.data.switchStatus) {
        postData.userInvoiceId = self.data.invoiceID
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          // 线下付款
          if (newPayType == 'underLinePay') {
            common.goRoutePage(
              `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${res.d.OrderTradeID}`,
              'redirectTo',
            )
          } else {
            self.goPay(res)
          }
        },
        errorCallback: function (err) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          if (typeof err.m !== 'undefined' && (err.m == 3 || err.m == 800)) {
            wx.showToast({
              icon: 'none',
              duration: 1500,
              title: err.e,
              mask: true,
            })
            setTimeout(function () {
              var homeUrl = `${self.domain}a/shopping/${getApp().globalData.mallId}`
              common.goRoutePage(homeUrl, 'reLaunch')
            }, 1500)

            return
          }
          if (self.data.confirmType == 1 && err?.m == -1) {
            self.setData({
              isShowNMAConfirm: true,
              nmaContent: err?.e || '请求失败',
            })
          } else {
            common.showToast(err?.e || '请求失败')
          }
        },
      })
    },
    // 跳转支付
    goPay: function (res) {
      var self = this

      // var goPayUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderID;
      // 仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
      if (res.d.PayType == 0 && res.d.OrderPayStatus == 2) {
        var _urlPayResult = `${self.domain}a/shopping/${getApp().globalData.mallId}/Order/PayResult?shoppingTradeNo=${res.d.OrderTradeNo}`
        common.goRoutePage(_urlPayResult, 'redirectTo')
      } else {
        self.popPay.accquireOrderInfo(res.d.PayOrderID)
        this.setData({
          isShow: true,
          ishowinput: false,
          orderTradeID: res.d.OrderTradeNo,
        })
      }
    },
    closepayToast: function () {
      this.setData({
        isShow: false,
        ishowinput: true,
      })
      let orderList = `${this.domain}a/shopping/${getApp().globalData.mallId}/Order/Detail?ordertradeno=${this.data.orderTradeID}`
      common.goRoutePage(orderList, 'redirectTo')
    }, // 姓名填写
    nameinput: function (e) {
      var text = e.detail.value
      this.setData({
        txtIdentityName: text,
      })
    },
    // 身份证输入
    idinput: function (e) {
      var text = e.detail.value
      this.setData({
        txtIdentityNo: text,
      })
    },
    // 清关信息展示及自动填写（如果之前填写过的话）
    setCustomClear: function (hasCustomClear) {
      if (!hasCustomClear) {
        return
      }
      var self = this
      var url = `${api.ApiRootUrl_Shopping}UserInfo/GetCustomClearanceInfoByUid`
      common.invokeAPI(url, {}, function (res) {
        if (res.m == 1 && res.d) {
          self.setData({
            txtIdentityName: res.d.IdentityName,
            txtIdentityNo: res.d.IdentityNo,
          })
        }
      })
    },
    // 留言输入
    clientremark: function (e) {
      var self = this
      var text = e.detail.value
      let sid = e.currentTarget.dataset.id
      var textdata = self.data.clientRemark
      textdata[sid] = text

      var newshopGroup = self.data.shopGroup
      newshopGroup[sid].remark = text
      // if (text) {
      newshopGroup[sid].isShowText = true
      newshopGroup[sid].onFocus = false
      // }

      var value = e.detail.value
      self.setData({
        clientRemark: textdata,
        // remark:text,
        onFocus: false,
        shopGroup: newshopGroup,
      })
    },
    // 打开配送方式
    checkmail: function (e) {
      var tfdata = e.currentTarget.dataset.tftype
      var shopItemIndex = e.currentTarget.dataset.shopitemindex

      for (var m in tfdata.l) {
        var deli = tfdata.l[m]
        // 选择物流后弹出的物流方式中将自提去掉
        if (deli.tf != 0) {
          deli.amount = common.numFormat(deli.amount, 2)
        }
      }
      this.setData({
        modearray: tfdata,
        shopItemIndex: shopItemIndex,
        selectmodeleindex: tfdata.seclectindex,
        showmail: true,
        // placeholderval: '',
      })
    },
    // 配送时间
    sendtime(e) {
      var tfdata = e.currentTarget.dataset.tftype
      var shopItemIndex = e.currentTarget.dataset.shopitemindex
      this.setData({
        choosetimedata: tfdata,
        choosetimeindex: shopItemIndex,
        _isShow: true,
        _bottom: '0',
        ishowinput: false,
      })
    },
    closepal: function () {
      const that = this
      that.setData({
        _isShow: false,
        _bottom: '-100%',
      }),
        setTimeout(function () {
          that.setData({
            ishowinput: true,
          })
        }, 100)
    },
    chosedate: function (e) {
      var self = this
      var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      this.setData({
        indexNum: navigitionIndex,
      })
    },
    // 选择具体时间 上午下午
    rightselected: function (e) {
      var self = this
      var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNumright
      this.setData({
        indexNumright: navigitionIndex,
      })
    },
    makesureTime: function () {
      var self = this
      var selectdata = self.data.choosetimedata
      var selectmodeleindex = self.data.choosetimeindex
      var secletcindex = self.data.choosetimeindex
      var shopid = selectdata.sid
      var sbdtimestart = `${self.data.leftlist[self.data.indexNum].needdate} ${self.data.rigthlist[self.data.indexNumright].neednamestart}`
      var sbdtimeend = `${self.data.leftlist[self.data.indexNum].needdate} ${self.data.rigthlist[self.data.indexNumright].neednameend}`
      var showtime = `${self.data.leftlist[self.data.indexNum].needdate} ${self.data.leftlist[self.data.indexNum].week} ${self.data.rigthlist[self.data.indexNumright].showname
        }`
      for (var i in self.data.shopGroup) {
        var item = self.data.shopGroup[i]
        if (item.sid == shopid) {
          item.deliveryGroup[secletcindex].SBDTimeStart = sbdtimestart
          item.deliveryGroup[secletcindex].SBDTimeEnd = sbdtimeend
          item.deliveryGroup[secletcindex].showtime = showtime
        }
      }

      self.setData({
        shopGroup: self.data.shopGroup,
      })
      self.closepal()
    },
    // 关闭
    hidemail() {
      this.setData({
        showmail: false,
        placeholderval: '选填，填写内容需与商家协商并确认',
      })
    },
    // 阻止冒泡
    catchtapfuc() { },
    // 选择配送方式
    selectmode(e) {
      var selectmodeleindex = e.currentTarget.dataset.secletcindex
      this.setData({
        selectmodeleindex: selectmodeleindex,
      })
    },
    // 选择配送方式确认
    selectmodeConfirm(e) {
      var self = this
      var selectdata = self.data.modearray
      var selectmodeleindex = self.data.selectmodeleindex

      var tftype = selectdata.l[selectmodeleindex].tf
      var secletcindex = self.data.shopItemIndex
      var deliverykey = selectdata.deliverKey
      var shopid = selectdata.sid
      self.data.params.deliveryTypes[deliverykey] = tftype
      if (self.data.deliveryInfosForItem[deliverykey]) {
        var _deli = self.data.deliveryInfosForItem[deliverykey][tftype]
        if (!_deli) {
          common.showToast('请选择您的收货地址')
          return
        }
        for (var i in self.data.shopGroup) {
          var item = self.data.shopGroup[i]
          if (item.sid == shopid) {
            item.deliveryGroup[secletcindex].deliveryName = _deli.showname
            item.deliveryGroup[secletcindex].defaultvalue = [0, tftype]
            item.deliveryGroup[secletcindex].seclectindex = selectmodeleindex

            item.deliveryGroup[secletcindex].currentDeliveryMode = {
              deliveryModelCanUse: (_deli.tf <= 0 || self.data.addrId) && _deli.JDSendCheckCode == 0,
              deliveryModelCannotUseDesc: _deli.JDSendCheckMessage,
              deliveryModelCannotUseCode: _deli.JDSendCheckCode,
              deliveryModelCannotUseDisplay: _deli.JDSendCheckMessage, // 当前配送方式是否支持
              deliveryModelNeedAddress: _deli.tf > 0,
            }
          }
        }
      }

      self.currentDeliveryModelGet()
      self.setData({
        shopGroup: self.data.shopGroup,
        showmail: false,
        placeholderval: '选填，填写内容需与商家协商并确认',
        selectmodeleindex: selectmodeleindex,
      })
      var promList = self.data.promListTemp
      console.log('promListTemp = ', self.data.promListTemp)
      self.setData({
        promList: promList,
      })
      // 设置订单金额小计
      self.setOrderTotalInfo()
      var listde = self.data.deliverySelectedArray
      if (listde > 0) {
        for (var i in slistde) {
          var items = slistde[i]
          if (item.deliverKey != selectdata.deliverKey) {
            self.data.deliverySelectedArray.push({
              shopid: shopid,
              tftype: tftype,
              deliverKey: selectdata.deliverKey,
              seclectindex: selectmodeleindex,
            })
          } else {
            if (item.tftype != tftype) {
              self.data.deliverySelectedArray[i].tftype = tftype
            }
          }
        }
      } else {
        self.data.deliverySelectedArray.push({
          shopid: shopid,
          tftype: tftype,
          deliverKey: selectdata.deliverKey,
          seclectindex: selectmodeleindex,
        })
      }
      self.setData({
        deliverySelectedArray: self.data.deliverySelectedArray,
      })

      console.log(e)
    },
    // 判断全局商品是否可以购买，是否需要地址
    currentDeliveryModelGet: function () {
      var isAllStorePickup = true
      var deliveryModelCanUse = true
      var isonlyDelivery = 0
      for (var item in this.data.rawDeliveryInfosForItem) {
        if (this.data.rawDeliveryInfosForItem[item].currentDeliveryMode && !this.data.rawDeliveryInfosForItem[item].currentDeliveryMode.deliveryModelCanUse) {
          deliveryModelCanUse = false
        }
        if (
          this.data.rawDeliveryInfosForItem[item].currentDeliveryMode &&
          this.data.rawDeliveryInfosForItem[item].currentDeliveryMode.deliveryModelNeedAddress
        ) {
          isAllStorePickup = false
          isonlyDelivery += 1
        }
      }
      // 用于判断消息模板key
      let msgkeyN = 0
      if (this.data.confirmType == 1) {
        // 用于拼团下单
        msgkeyN = 403
      } else {
        if (isAllStorePickup) {
          msgkeyN = 401 // 纯自提订单
        } else {
          if (isonlyDelivery == this.data.rawDeliveryInfosForItem.length) {
            // 纯快递
            msgkeyN = 402
          } else {
            // 部分自提 部分快递
            msgkeyN = 400
          }
        }
      }

      this.setData({
        currentDeliveryMode: {
          deliveryModelCanUse: deliveryModelCanUse,
          isAllStorePickup: isAllStorePickup,
        },
        subscribeMsgkey: msgkeyN,
      })
    },

    // 根据商品ID获取对应的商品实体
    // itemID：商品ID
    getItemByID: function (itemID) {
      var item
      var itemList = this.data.itemList
      var self = this
      for (var itemIndex = 0; itemIndex < itemList.length; itemIndex++) {
        if (self.data.itemList[itemIndex].iid == itemID) {
          item = self.data.itemList[itemIndex]
          break
        }
      }
      return item
    },
    // 根据商品ID数组获取对应的商品实体数组
    // iidList：商品ID数组
    getItemListByiidsList: function (iidList, itemList) {
      var d_itemList = []
      if (!iidList || iidList.length == 0) {
        return d_itemList
      }

      for (var i = 0; i < iidList.length; i++) {
        for (var j = 0; j < itemList.length; j++) {
          if (itemList[j].iid == iidList[i]) {
            d_itemList.push(itemList[j])
          }
        }
      }
      return d_itemList
    },
    // 获取对应价格
    // price：价格
    // et：商品计费类别
    getPrice: function (data) {
      var _price = 0
      if (!data.et || (data.et & 1) == 1 || data.et == 4) {
        _price = common.numFormat(data.value, 2)
      }
      return _price
    },
    // 获取对应积分
    // bonus：积分
    // et：商品计费类别
    getBonus: function (data) {
      var _bonus = 0
      if (!data.et || (data.et & 2) == 2 || data.et == 4) {
        _bonus = common.numFormat(data.value, 0)
      }
      return _bonus
    },
    // 错误码提示内容
    transportError: function (e) {
      var self = this
      var shopitemindex = e.currentTarget.dataset.shopitemindex
      var mallidx = e.currentTarget.dataset.mallidx
      var currentDeliveryMode = this.data.shopGroup[mallidx].deliveryGroup[shopitemindex].currentDeliveryMode
      currentDeliveryMode.deliveryModelCannotUseDisplay = `${currentDeliveryMode.deliveryModelCannotUseDesc}(${currentDeliveryMode.deliveryModelCannotUseCode})`
      this.setData({
        shopGroup: self.data.shopGroup,
      })
    },
    showErrorCode: function (e) {
      this.data.tapData.push(new Date())
      if (this.data.tapData.length >= 5) {
        this.data.tapData.splice(0, this.data.tapData.length - 5)
        // 计算第一条数据的时间
        if (new Date() - this.data.tapData[0] < 5000) {
          this.data.tapData = []
          this.transportError(e)
        }
      }
    },
    // 获取展示在C端页面的型号描述
    getProNames: function (propertyValueNames) {
      var proNames = ''
      if (common.isNullOrEmpty(propertyValueNames) || propertyValueNames == '-1') {
        return proNames
      }
      var proNameArray = propertyValueNames.split(',')
      for (var k = 0; k < proNameArray.length; k++) {
        proNames += `"${proNameArray[k]}" `
      }
      return proNames
    },
    callbackA(e) {
      let sellnum = parseInt(e.detail.count)
      let indexs = e.currentTarget.dataset.indexs
      if (!!sellnum && !!indexs && !!this.data.totalInfo?.p) {
        this.handleTotalPrice(sellnum, indexs)
      }
      this.setData({
        count: sellnum,
      })
    },
    handleTotalPrice(count, indexs) {
      let nowProductPrice = this.data.shopGroup[indexs[0]].deliveryGroup[indexs[1]].iidListnew[indexs[2]].p2
      let nowOringnalPri = this.data.shopGroup[indexs[0]].deliveryGroup[indexs[1]].iidListnew[indexs[2]].p
      let nowmemberchapri = parseFloat(nowOringnalPri - nowProductPrice)
      let orignalcount = this.data.shopGroupNew[indexs[0]].deliveryGroup[indexs[1]].iidListnew[indexs[2]].qua
      let chacount = count - orignalcount
      let totalcount = this.data.totalInfo.count + chacount
      let subtotal = 0
      subtotal = subtotal + parseFloat(nowProductPrice) * chacount
      let productTotalPrice = parseFloat(this.data.totalInfo.p2) + parseFloat(nowProductPrice) * chacount
      // 计算储存的价格
      if (this.data.transferType == 'store') {
        let storeFee = parseFloat(this.data.totalInfo.storeFee)
        let nowstoreprice = this.data.storeTypeData.Items[this.data.currentStoreIndex[1]].UnitFee
        if (this.data.storeTypeData.Items[this.data.currentStoreIndex[1]].HaveFree) {
          nowstoreprice = 0
        }
        let oringnalprice = this.data.storeTypeData.Items[this.data.currentStoreIndex[0]].UnitFee
        let chapri = parseFloat(nowstoreprice) // - parseFloat(oringnalprice)
        if (chacount != 0) {
          let nowStoreFee = parseFloat(chapri * chacount)
          // storeFee = storeFee + nowStoreFee
          let allstore = parseFloat(nowstoreprice * totalcount)
          this.setData({
            ['totalInfo.storeFee']: parseFloat(allstore).toFixed(2),
            ['totalInfo.storeFeeShow']: common.numSeparateFormat(parseFloat(allstore).toFixed(2)),
          })
          subtotal = subtotal + nowStoreFee
        }
      }
      let totaolP = parseFloat(parseFloat(this.data.totalInfo.p) + parseFloat(nowOringnalPri) * chacount).toFixed(2)
      let nowmemberciscount = parseFloat(parseFloat(this.data.totalInfo.memberdiscount) + parseFloat(nowmemberchapri) * chacount).toFixed(2)
      let totalPrice = parseFloat(this.data.totalInfo.totalPrice) + subtotal
      totalPrice = totalPrice > 0 ? totalPrice : 0
      totalPrice = parseFloat(totalPrice).toFixed(2)
      this.data.shopGroupNew[indexs[0]].deliveryGroup[indexs[1]].iidListnew[indexs[2]].qua = count
      this.data.shopGroupNew[indexs[0]].totalQua += chacount
      // 计算总优惠
      this.setData({
        ['totalInfo.memberdiscount']: nowmemberciscount,
        ['totalInfo.p']: totaolP,
        ['totalInfo.pshow']: common.numSeparateFormat(totaolP).split('.'),
        ['totalInfo.p2']: common.numSeparateFormat(parseFloat(productTotalPrice).toFixed(2)),
        ['totalInfo.totalPrice']: totalPrice,
        ['totalInfo.count']: totalcount,
        ['totalInfo.totalPriceShow']: common.numSeparateFormat(totalPrice).split('.'),
        shopGroupNew: this.data.shopGroupNew,
        [`itemList[${indexs[2]}].BuyCount`]: count,
      })

      if (!this.data.isSupply) {
        // this.getPromotionPrice(0)
        this.handleDiscountRefreshNew(totaolP)
      } else {
        // 经销商自用提货优惠
        this.data.promList.forEach(item => {
          // 1001 用经销商自用提货  1002 员工代下单
          if (item.PromotionType === 1001) {
            item.PromotionPrice = parseFloat(item.orgPromotionPrice * count).toFixed(2)
          }
        })
        this.setData({
          promList: this.data.promList,
        })
      }
    },
    handleDiscountRefreshNew(showPromotionCoupon) {
      let self = this
      // if (self.data.currentDeliveryMode.deliveryModelCanUse && self.data.confirmType != 1) {
      //   // 拼团不需要优惠信息
      //   let tempE = self.getDiscountArr()
      //   // 获取优惠信息
      //   let tempData = {
      //     MallID: getApp().globalData.mallId,
      //     NeedPayAmount: showPromotionCoupon * 100,
      //     canUse: true,
      //     ExtendFields: JSON.stringify(tempE),
      //     mType: 0,
      //     timetip: new Date().valueOf(),
      //   }

      //   self.setData({
      //     extraData: tempData,
      //   })
      // } else {
      //   // let canpro = self.data.confirmType != 1 || self.data.transferType !== 'transfer'
      //   let tempE = self.getDiscountArr()
      //   let tempData = {
      //     MallID: getApp().globalData.mallId,
      //     NeedPayAmount: showPromotionCoupon * 100,
      //     canUse: self.data.transferType !== 'transfer',
      //     ExtendFields: JSON.stringify(tempE),
      //     mType: 0,
      //     timetip: new Date().valueOf(),
      //   }
      //   self.setData({
      //     extraData: tempData,
      //   })
      // }
      let canpro = self.data.confirmType != 1 || self.data.transferType !== 'transfer'
      let tempE = self.getDiscountArr()
      let tempData = {
        MallID: getApp().globalData.mallId,
        NeedPayAmount: showPromotionCoupon * 100,
        canUse: canpro,
        ExtendFields: JSON.stringify(tempE),
        mType: 0,
        timetip: new Date().valueOf(),
      }
      self.setData({
        extraData: tempData,
      })
      if (self.data.promList.length) {
        self.getPromotionPrice(0, true)
      }
    },
    // 处理经销商自提下单时候价格优惠
    handleSupplyPrice(data) {
      let price = data.price
      return (price * data.bkgeRate) / 100 + (price * data.pkgSvcRate) / 100 + (price * data.reBkgeRate) / 100
    },
  }),
)

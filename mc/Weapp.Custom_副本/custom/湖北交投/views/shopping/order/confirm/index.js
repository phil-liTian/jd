const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { ApiRootUrl_Shopping } = require('../../../../utils/config/api.js')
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
      shoppingCartIdsStr: '',
      propertyValueIds: '',
      productId: '',
      quantity: 1,
      addrId: '',
      userAddressBox: {}, //用户地址模块
      showaddress: false,
      shopGroup: {}, //商户聚合（key：shopID）
      deliveryInfosForItem: {},
      rawDeliveryInfosForItem: [],
      itemList: [],
      chooseAddressUrl: '',
      totalInfo: {}, //所有商品总价格
      canSubmit: true,
      params: {},
      shopItemIndex: 0,
      submitOrderFlag: false,
      txtIdentityName: '', //清关信息名字
      txtIdentityNo: '', //清关信息身份证
      // hasCustomClear:false,
      // userBonus:0,
      clientRemark: {}, //用户留言{sid:内容}
      placeholderval: '选填，填写内容需与商家协商并确认',
      onFocus: true, //textarea焦点是否选中
      isShowText: true, //控制显示 textarea 还是 text
      remark: '', //用于存储textarea输入内容
      isShow: false, //支付弹框是否显示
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
        deliveryModelCanUse: false, //选择第几个配送方式
      },
      tapData: [],
      deliverySelectedArray: [], //选中的物流数组 选择地址后只更新地址 保存之前选择的物流方式
      //ischecked: false, //优惠是否选中
      couplist: [],
      extraData: {},
      refreshData: {},
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      seckill: {
        isHaveNoSeckill: true,
      },
      showTips: false, //友情提醒
      confirmType: 0, // 0 表示正常 不传默认0  1 表示拼团
      gaID: 0,
      gLadderID: 0,
      gOrderID: 0,
      promotionTips: false, //电商补差提醒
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
          msgkey: 403, //拼团订单去支付
          template: null,
        },
      ],
      subscribeMsgkey: 0,
      channelCode: '', //卓越大屏id
      isShowNMAConfirm: false, //新会员活动
      nmaContent: '', //新会员专享弹框内容
      invoiceData: { invoiceConfig: {} },
      isShowInvoice: false, //
      switchStatus: false,
      invoiceID: 0,
      selfPickUpData: {
        pickupList: [],
        selfPickUpType: 'pictime', //pictime时间 time是之前的提货方式  add地点
        pickupAddressIndex: [0, 0, 0],
        pickUpAddrIDIndex: 0,
        shopPickUpAddrIDIndex: 0,
        shopPickupAddressIndex: [0, 0],
        pickuptype: 'product' || 'shop', //外卖商品根据shop配置 其他自提根据商品配置
      },
      showDiscountPopObj: { show: false, content: '' },
      countDownTimes: [],
      isShowVirtual: false, //虚拟商品确认下单时候再次确认
      rawDeliveryInfosForItemOrg: [],
      isShowXiguaQuanConfirm: false, //西瓜券弹框确认
      xiguaQuanCheck: false,
      submitObj: { e: {}, data: {} }, //提交
      rawDeliveryInfosForItemOrg: [],
      paybtnObj: {
        name: '去支付',
        disabled: false,
      },
      stockErrMsg: { code: 1, msg: '' }, //库存不足提示内容（err.m === 9101 时赋值）
      selfpickPopTit: {
        0: '选择自提时段',
        10: '选择到店时段',
        11: '选择配送时段',
      },
      xiguaAgreementURL: '',
      addressDiaObj: {
        isShow: false,
        isShowBottomBtn: false, //显示底部按钮
        isShowClose: true,
        adduserAddressUrl: '',
      },
      isFixedStyle: false,
      pointCrashObj: {
        type: 0,
        UseBonus: 0,
        discount: '',
        itemList: { list: [], gaID: '', gOrderID: '' },
      },
    },
    // 库存不足提示
    handleStockErrTip () {
      const msg = this.data.stockErrMsg.msg
      if (msg) {
        wx.showModal({
          title: '提示',
          content: msg,
          showCancel: false,
          confirmText: '确定',
        })
      }
    },
    //满减优惠提示框
    handleDiscountPop (e) {
      let item = e.currentTarget.dataset.item
      if (
        (item.PromotionType === 2010 || item.PromotionType == 300) &&
        item.ShowTips
      ) {
        this.setData({
          showDiscountPopObj: {
            show: true,
            content:
              item.PromotionType === 2010
                ? '当前会员优惠活动有优惠预算上限，实际优惠金额以活动剩余预算金额为准。'
                : '当前满减活动有满减优惠预算上限，实际优惠金额以活动剩余预算金额为准。',
          },
        })
      }
    },
    closeDiscountPop () {
      this.setData({
        ['showDiscountPopObj.show']: false,
      })
    },
    showInvoice () {
      this.setData({
        isShowInvoice: true,
      })
    },
    closeinvoicepop () {
      this.setData({
        isShowInvoice: false,
      })
    },
    invoiceIDFun (e) {
      this.setData({ invoiceID: e.detail })
    },

    //友情提醒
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
      var shoppingCartIdsStr = common.isNullOrEmpty(
        this.options.shoppingCartIdsStr
      )
        ? ''
        : this.options.shoppingCartIdsStr
      var propertyValueIds = common.isNullOrEmpty(this.options.propertyValueIds)
        ? ''
        : this.options.propertyValueIds
      var productId = common.isNullOrEmpty(this.options.productId)
        ? ''
        : this.options.productId
      var quantity = common.isNullOrEmpty(this.options.quantity)
        ? 0
        : this.options.quantity
      // var addrId = common.isNullOrEmpty(common.getCookie("shoppingAddressID")) ? '' : common.getCookie("shoppingAddressID");//先从cookie 获取
      var addrId = common.isNullOrEmpty(this.options.addrId)
        ? ''
        : this.options.addrId //先从cookie 获取
      //var seckillid = common.isNullOrEmpty(this.options.seckillid) ? '' : this.options.seckillid
      var confirmType = common.isNullOrEmpty(options.confirmType)
        ? 0
        : options.confirmType
      let headborderList = Array.prototype.map.call([...Array(22)], (_, i) => {
        return i
      })
      this.setData({
        jifen: getApp().globalData.jifen,
        headborder: headborderList,
        shoppingCartIdsStr: shoppingCartIdsStr,
        propertyValueIds: propertyValueIds,
        productId: productId,
        quantity: quantity,
        addrId: addrId,
        fx: options.fx || '',
        room_id: options.room_id || '',
        confirmType: confirmType,
        gLadderID: common.isNullOrEmpty(options.gLadderID)
          ? 0
          : options.gLadderID,
        gaID: common.isNullOrEmpty(options.gaID) ? 0 : options.gaID,
        gOrderID: common.isNullOrEmpty(options.gOrderID) ? 0 : options.gOrderID,
        distributerNo: common.isNullOrEmpty(options.distributerNo)
          ? ''
          : options.distributerNo,
        daid: common.isNullOrEmpty(options.daid) ? 0 : options.daid,
        //seckillid: seckillid,
        params: {
          shoppingCartIdsStr: shoppingCartIdsStr,
          productId: productId,
          propertyValueIds: propertyValueIds,
          quantity: quantity,
          addrId: addrId,
          payType: null,
          deliveryTypes: {},
        },
        channelCode: options?.channelCode || '',
        xiguaAgreementURL: `${this.domain}a/vip/${
          getApp().globalData.mallId
        }/order/Agreement?agreementType=xiguaquan`,
        ['addressDiaObj.adduserAddressUrl']: `${this.domain}a/shopping/${
          getApp().globalData.mallId
        }/User/UserAddress`,
      })
      console.log(`seckillid = ${this.data.seckillid}`)
      console.log(`地址缓存${wx.getStorageSync('addrId')}`)
      this.getdates()
      this.getdata()
    },
    newAddressData (newdata) {
      //表示地址选择的处理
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
    //选择优惠
    checktap (e) {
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
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },
    handleswitchbtn (e) {
      this.setData({
        switchStatus: e.detail,
      })
    },
    //获取配送时间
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
    onShowTextare (e) {
      //显示textare
      var self = this
      let sid = e.currentTarget.dataset.id
      var newshopGroup = self.data.shopGroup
      newshopGroup[sid].isShowText = false

      self.setData({
        shopGroup: newshopGroup,
        ishowinput: true,
      })
    },

    //获取数据_mid=' + getApp().globalData.mallId +
    getdata: function () {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
        success: function (res) {},
        fail: function (res) {},
        complete: function (res) {},
      })

      var typeurl =
        self.data.confirmType == 1
          ? 'Group/GroupOrderConfirm'
          : 'order/OrderConfirm'
      var url = `${api.ApiRootUrl_Shopping + typeurl}?_mid=${
        getApp().globalData.mallId
      }&propertyValueIds=${self.data.propertyValueIds}&productId=${
        self.data.productId
      }&quantity=${self.data.quantity}&addrId=${
        self.data.addrId
      }&backupfield1=${self.data.fx}&backupfield2=${
        self.data.room_id
      }&tipsType=1`
      if (self.data.confirmType != 1) {
        url +=
          '&supportSeckill=true' +
          `&shoppingCartIdsStr=${self.data.shoppingCartIdsStr}`
      }

      let postdata = {}
      if (self.data.confirmType == 1) {
        postdata = {
          propertyValueIds: self.data.propertyValueIds,
          productId: self.data.productId,
          quantity: self.data.quantity,
          addrId: self.data.addrId,
          gaID: self.data.gaID,
          gLadderID: self.data.gLadderID,
          gOrderID: self.data.gOrderID,
        }
      }

      common.invokeAPI(url, postdata, {
        successCallback: function (res) {
          //设置收货地址
          self.productInfoHandler(res)
        },
        errorCallback: function (err) {
          if (err?.m === 9101) {
            self.productInfoHandler(err)
            self.setData({
              stockErrMsg: { code: 9101, msg: err?.e || '当前库存不足' },
            })
            return
          }
          wx.hideLoading()
          self.setData({
            showaddress: false,
          })
          //限购进入，直接提示后返回上一页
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
                fail: function (res) {},
                complete: function (res) {},
              })
            }
          } else {
            common.showToast(err?.e || '请求失败')
          }
        },
      })
    },
    //处理商品基础信息
    productInfoHandler (res) {
      let self = this
      if (res && res.d && res.d != null) {
        let isHaveSeckill = false //是否有秒杀商品
        let isHaveNoSeckill = false //是否有秒杀商品
        wx.hideLoading()
        var isAllStorePickup = !res.d.judge.isOneExistsLogistics //res.d.judge.isAllSp ||
        var addid = common.isNullOrEmpty(res.d.addr) ? '' : res.d.addr.id
        var url =
          `${self.domain}a/shopping/${
            getApp().globalData.mallId
          }/User/UserAddressList` +
          `?type=1&attrId=${addid}&callbackUrl=${encodeURIComponent(
            self.pageUrl
          )}`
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
        res.d.showDeliverFee = ![10, 11, 12, 13, 14, 30, 40].includes(
          res.d.showType
        )
        self.handleDeliveryNormal(res.d.fl)
        //处理商品
        self.setData({
          seckill: seckill,
          itemList: res.d.ol,
          ['pointCrashObj.itemList']: {
            list: res.d.ol,
            gaID: self.data.gaID,
            gOrderID: self.data.gOrderID,
            gLadderID: self.data.gLadderID,
          },
          promList: psm,
          promListTemp: psm,
          rawDeliveryInfosForItem: res.d.fl,
          rawDeliveryInfosForItemOrg: res.d.fl,
          responsdata: res.d,
          ['invoiceData.invoiceConfig']: res.d.config,
        })
        self.dealShop(res.d, res.d.fl, false)
        // self.currentDeliveryModelGet()
      }
    },
    //物流方式第一次进来提示为请选择
    handleDeliveryNormal (fl) {
      fl?.forEach(item => {
        if (item.l.length > 1) {
          item.dtl = 'first'
          item.l.unshift({
            JDSendCheckCode: -1,
            JDSendCheckMessage: null,
            PickUpList: [{ address: '请选择提货地点', id: -1 }],
            PrePickUp: true,
            amount: 0,
            amountToBonus: 0,
            fs: 0,
            tf: item.dtl,
            tfItem: item.dtl,
            tfn: '请选择配送方式',
          })
          if (item.l.length > 1) {
            item.l.forEach(items => {
              if (items.PickUpList?.length > 1) {
                items.PickUpList.unshift({ address: '请选择提货地点', id: -1 })
              }
            })
          }
        }
      })
    },
    //处理定时器
    handleInterval: function () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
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

    //倒计时处理
    countdown: function () {
      //obj:dom对象 end:过期时间
      let self = this
      let shopGroup = this.data.shopGroup
      var now = self.data.serverTime
      for (var i in shopGroup) {
        for (var n in shopGroup[i].deliveryGroup) {
          for (var m in shopGroup[i].deliveryGroup[n].iidListnew) {
            let item = shopGroup[i].deliveryGroup[n].iidListnew[m]
            if (item.isinseckill) {
              let endTime = item.seckillnedTime
              var end = +new Date(
                common.dateFormat(endTime, 'yyyy/MM/dd HH:mm:ss')
              )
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
        countDownTimes: shopGroup,
        serverTime: now,
      })
    },
    //获取服务器时间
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
              let serverTime = +new Date(
                common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')
              )
              self.setData({
                serverTime: serverTime,
              })
              self.handleInterval()
            }
          },
          errorCallback: function (res) {},
        }
      )
    },
    //处理商品
    dealShop: function (resdata, resdatafl, ispromotion) {
      var self = this
      var shopdata = resdata.ol
      var shopGroup = {}
      var itemList = resdata.ol
      var deliveryInfosForItem = {}
      //商品列表
      for (var i = 0; i < shopdata.length; i++) {
        var item = shopdata[i]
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
            itemGroup: {}, //此商户所属的商品集合（key：productID）
            deliveryGroup: [], //此商户所属的运输方式聚合
            remark: '', //留言
            isShowText: true,
          }
        }
        var shop = shopGroup[item.sid]
        //商户总积分计算
        if (((item.et & 2) == 2 || item.et == 4) && item.b >= 0) {
          shop.totalBonus += item.qua * parseFloat(item.b)
          shop.totalDiscountBonus += item.qua * parseFloat(item.dbonus)
          shop.totalBonusAfterDiscount += item.qua * parseFloat(item.b2)
        }
        //商户总金额计算
        if (((item.et & 1) == 1 || item.et == 4) && item.p > 0) {
          shop.totalPrice += item.qua * parseFloat(item.p)
          shop.totalDiscountPrice += item.qua * parseFloat(item.dprice)
          shop.totalPriceAfterDiscount += item.qua * parseFloat(item.p2)
        }
        //商户总商品数量
        shop.totalQua += item.qua

        //根据item聚合的sku
        if (!shop.itemGroup.hasOwnProperty(item.iid)) {
          shop.itemGroup[item.iid] = []
        }

        shop.itemGroup[item.iid].push(i)
      }

      //处理配送
      //配送方式
      for (var i = 0; i < resdatafl.length; i++) {
        var freight = resdatafl[i]
        if (freight.sid <= 0) {
          //表示有商品仅支持物流，且用户未选择收货地址，所以此处直接提示用户
          wx.showModal({
            title: '',
            content: '抱歉，有选中商品不支持自提，请先填写收货地址',
            showCancel: false,
            cancelText: '',
            cancelColor: '',
            confirmText: '确定',
            confirmColor: '',
            success: function (res) {},
            fail: function (res) {},
            complete: function (res) {},
          })
          return
        }
        var deliveryItemList = self.getItemListByiidsList(
          freight.iidList,
          itemList
        )
        var item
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
          // item.proNames = proNames
          item.proNamesNew =
            item.proNames.indexOf(',') > -1
              ? item.proNames.replace(',', ' ; ')
              : item.proNames
          var urlold = 'i1.chudy.cn/'
          var url = item.img
          if (url.indexOf(urlold) != -1) {
            url = url.substring(url.indexOf(urlold) + urlold.length)
          }
          item.imgUrl = common.formatImgUrl(url, 71 * 2, 67 * 2, 1, 80, 'jpg')
          item.detailurl = `${self.domain}a/shopping/${
            getApp().globalData.mallId
          }/Product/Detail?id=${item.iid}`
          deliveryItemList[j] = item
        }
        freight.isshowsend = isshowsend
        freight.iidListnew = deliveryItemList
        //选择物流以及调用优惠后需要保留之前的自提选择
        if (self.data.shopGroup[freight.sid]?.deliveryGroup?.length) {
          freight.iidListProductIds = self.data.shopGroup[
            freight.sid
          ].deliveryGroup.find(
            item => freight.deliverKey == item.deliverKey
          )?.iidListProductIds
        } else {
          freight.iidListProductIds = self.basePorductid(
            freight.iidList,
            deliveryItemList,
            ispromotion
          )
        }
        //商户配送方式聚合 START
        shopGroup[freight.sid].deliveryGroup.push(freight)
        //商户配送方式聚合 END

        //配送方式处理 START
        deliveryInfosForItem[freight.deliverKey] = {}
        // var jdcode = false;
        for (var j = 0; j < freight.l.length; j++) {
          let fltem = freight.l[j]
          fltem.tfItem = fltem?.tfItem > 0 ? fltem.tfItem : 0
          fltem.tf = fltem?.tfItem > 0 ? fltem?.tfItem : fltem.tf
          let a =
            fltem.tfn +
            (fltem.JDSendCheckCode == 0
              ? fltem.amount == 0
                ? '  (免费)'
                : `  (${common.numFormat(fltem.amount, 2)}元` + ')'
              : '(--元)')
          fltem.pickUpDayDesc = ''
          fltem.curindex = 0
          fltem.pickUpDay = -1
          if (ispromotion) {
            let nowfitem = self.data.shopGroup[freight.sid].deliveryGroup.find(
              item => freight.deliverKey == item.deliverKey
            )?.l[j]
            fltem.pickUpDayDesc = nowfitem.pickUpDayDesc
            fltem.curindex = nowfitem.curindex
            fltem.pickUpDay = nowfitem.pickUpDay
            fltem.pickUpWeekDesc = nowfitem.pickUpWeekDesc || ''
            fltem.pickUpStartTime = nowfitem.pickUpStartTime || ''
            fltem.pickUpEndTime = nowfitem.pickUpEndTime || ''
          }
          fltem.showname =
            (fltem.tf == 'first' ||
              fltem.tf == 0 ||
              fltem.tf == 10 ||
              fltem.tf == 11 ||
              self.data.addrId) &&
            fltem.JDSendCheckCode == 0
              ? a
              : fltem.tf == 'first'
                ? fltem.tfn
                : `${fltem.tfn}(--元)`
          deliveryInfosForItem[freight.deliverKey][fltem.tf] = fltem
        }
        //选择地址后重新处理物流
        var deyindex = 0
        for (var dey in self.data.deliverySelectedArray) {
          if (
            freight.deliverKey ==
            self.data.deliverySelectedArray[dey].deliverKey
          ) {
            deyindex = self.data.deliverySelectedArray[dey].seclectindex
          }
        }
        // let pickupcan = freight.pickupData?.PickUpList[freight.pickupData?.curindex].id > 0
        freight.currentDeliveryMode = {
          deliveryModelCanUse:
            (freight.l[deyindex].tf <= 0 ||
              freight.l[deyindex].tf == 10 ||
              freight.l[deyindex].tf == 11 ||
              self.data.addrId) &&
            freight.l[deyindex].JDSendCheckCode == 0,
          deliveryModelCannotUseDesc: freight.l[deyindex].JDSendCheckMessage, //当前配送方式是否支持
          deliveryModelCannotUseCode: freight.l[deyindex].JDSendCheckCode, //配送不支持code
          deliveryModelCannotUseDisplay: freight.l[deyindex].JDSendCheckMessage, //当前配送方式是否支持
          deliveryModelNeedAddress:
            freight.l[deyindex].tf != 10 &&
            freight.l[deyindex].tf != 11 &&
            freight.l[deyindex].tf > 0,
        }
        //配送方式处理 END
      }

      //清关信息展示及自动填写
      self.setCustomClear(resdata.judge.HasCustomClear)

      self.setData({
        shopGroup: shopGroup,
        deliveryInfosForItem: deliveryInfosForItem,
      })
      if (self.data.seckill.isHaveSeckill) {
        self.getServerTime()
      }

      //设置配送方式默认选中及选择事件绑定
      self.setTransportForm(ispromotion)
      console.log(shopGroup)
    },
    //拼接接口所需商品信息
    getDiscountArr () {
      const self = this
      let tempEArr = []
      self.data.itemList.forEach(item => {
        //if (!item.isinseckill){
        tempEArr.push({
          ShopID: item.sid,
          PropertyValueIds: item.proIds, //要求传proIds替代skuid
          BuyCount: item.qua,
          Price: item.p,
          Points: item.b,
          SumPrice: item.sp,
          RefID: item.seckillid,
        })
        //}
      })
      let tempE = {
        ExtendIn_Items: tempEArr,
      }
      return tempE
    },
    //优惠核心回调
    discountRefresh (e) {
      const that = this
      let data = e.detail.data
      let type = e.detail.type
      //只要选择了优惠就全部重置
      that.setData({
        ['pointCrashObj.type']: 0,
        ['pointCrashObj.UseBonus']: 0,
      })
      if (type == 0) {
        that.getPromotionPrice('needclear')
      }
    },

    //实时获取优惠金额
    getPromotionPrice (paramsdata) {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
        success: function (res) {},
        fail: function (res) {},
        complete: function (res) {},
      })
      let tempE = self.getDiscountArr()
      let result = self.discountModal?.getRightsModelList()
      let Vcodes = []
      result?.list?.forEach(item => {
        let tempA = item.RightsID.split(',')
        Vcodes = Vcodes.concat(tempA)
      })
      let postData = {
        ExtendIn: JSON.stringify(tempE),
        Vcodes: Vcodes,
        DiscountList: JSON.stringify(result?.list),
        addrId: self.data.addrId,
      }

      if (self.data.pointCrashObj?.type == 1) {
        postData = { ...postData, ...self.data.pointCrashObj }
      }

      var url = `${
        api.ApiRootUrl_Shopping
      }Order/GetPromotionPriceWithTips?_mid=${getApp().globalData.mallId}`
      if (self.data.gaID > 0) {
        url = `${api.ApiRootUrl_Shopping}Order/GetPromotionPriceForGroup?_mid=${
          getApp().globalData.mallId
        }`
        postData = {
          ...postData,
          gaID: self.data.gaID,
          gOrderID: self.data.gOrderID,
          gLadderID: self.data.gLadderID,
        }
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          console.log('totalInfo = ', self.data.totalInfo)
          let promList = self.data.promList
          if (res == null || res.d == null) {
            return
          }
          if (['first', 'needclear'].includes(paramsdata)) {
            self.handleDeliveryNormal(res.d.OrderConfirmDeliverList)
            self.setData({
              rawDeliveryInfosForItem:
                res.d.OrderConfirmDeliverList ||
                self.data.rawDeliveryInfosForItemOrg,
            })
            self.dealShop(
              self.data.responsdata,
              self.data.rawDeliveryInfosForItem,
              true
            )
          }
          let list = res.d.Promotions
          let newPromList = []
          let alldiscountPrice = 0 //总的优惠金额
          let alldiscountPoints = 0 //总的优惠积分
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
              //秒杀的单独提出来
              newPromList.push(promList[i])
            }
          }
          if (list && list.length > 0) {
            for (var i in list) {
              //积分抵扣只有在选择了以后才计算
              if (list[i].PromotionType == 900) {
                if (self.data.pointCrashObj?.type == 1) {
                  newPromList.push(list[i])
                }
              } else {
                newPromList.push(list[i])
              }
            }
          }
          for (var i in newPromList) {
            alldiscountPrice += newPromList[i].PromotionPrice
            alldiscountPoints += newPromList[i].PromotionPoints
          }
          //console.log("newPromList = ", newPromList)
          //console.log("alldiscountPrice = ", alldiscountPrice)
          alldiscountPrice = parseFloat(alldiscountPrice).toFixed(2)
          var del_TotalPrice = self.data.totalInfo.del_TotalPrice
          if (self.data)
            var totalPrice =
              parseFloat(self.data.totalInfo.p) - parseFloat(alldiscountPrice)
          var totalPoints = self.data.totalInfo.b - alldiscountPoints
          totalPrice = totalPrice >= 0 ? totalPrice : 0
          alldiscountPrice =
            totalPrice <= 0
              ? parseFloat(self.data.totalInfo.p)
              : alldiscountPrice
          alldiscountPrice = self.getPrice({ value: alldiscountPrice })
          var dealtotalPrice = self.getPrice({
            value:
              parseFloat(totalPrice) +
              parseFloat(del_TotalPrice) +
              parseFloat(self.data.totalInfo.parkingFee),
          })
          totalPrice = self.getPrice({
            value:
              parseFloat(self.data.totalInfo.p) - parseFloat(alldiscountPrice),
          })
          totalPoints = self.data.totalInfo.b - alldiscountPoints
          self.setData({
            promList: newPromList,
            ['totalInfo.p2']: totalPrice,
            ['totalInfo.b2']: totalPoints,
            ['totalInfo.totalPrice']: dealtotalPrice,
            ['totalInfo.alldiscountPrice']: alldiscountPrice,
          })
          if (paramsdata == 'needclear') {
            self.setData({
              ['pointCrashObj.discount']: {
                Vcodes: Vcodes,
                DiscountList: JSON.stringify(result?.list),
                addrId: self.data.addrId,
                isClear: true,
              },
            })
          }
        },
        errorCallback: function (err) {
          wx.hideLoading()
        },
      })
    },
    //设置订单金额小计
    setOrderTotalInfo: function (countTypes) {
      var self = this
      var canSubmit = true
      var totalPrice = 0
      var totalDiscountPrice = 0
      var totalPriceAfterDiscount = 0

      var totalBonus = 0
      var totalDiscountBonus = 0
      var totalBonusAfterDiscount = 0

      var totalQuantity = 0
      //总配送金额
      var del_TotalPrice = 0
      //总配送积分
      var del_TotalBonus = 0
      //秒杀节省的总金额
      var seckillTotalPrice = 0

      //console.log(JSON.stringify(self.data.shopGroup))
      for (var i in self.data.shopGroup) {
        if (!self.data.shopGroup.hasOwnProperty(i)) {
          continue
        }
        //积分兑换
        totalBonus += self.data.shopGroup[i].totalBonus //小计金额
        //积分兑换
        totalDiscountBonus += self.data.shopGroup[i].totalDiscountBonus //优惠金额
        //积分兑换
        totalBonusAfterDiscount +=
          self.data.shopGroup[i].totalBonusAfterDiscount //优惠之后的金额

        //金额兑换
        totalPrice += parseFloat(
          self.getPrice({
            value: self.data.shopGroup[i].totalPrice,
          })
        )

        totalDiscountPrice += parseFloat(
          self.getPrice({
            value: self.data.shopGroup[i].totalDiscountPrice,
          })
        )
        totalPriceAfterDiscount += parseFloat(
          self.getPrice({
            value: self.data.shopGroup[i].totalPriceAfterDiscount,
          })
        )

        //购买数量
        totalQuantity += self.data.shopGroup[i].totalQua
      }

      for (var i in self.data.promList) {
        if (self.data.promList[i].PromotionType == 100) {
          seckillTotalPrice = self.data.promList[i].PromotionPrice
        }
      }

      //处理配送费用
      for (var i in self.data.deliveryInfosForItem) {
        var tf = self.data.params.deliveryTypes[i]
        //选择了物流类型
        console.log(self.data.currentDeliveryMode, 'ddddd')
        if (
          !common.isNullOrEmpty(tf) &&
          self.data.currentDeliveryMode.deliveryModelCanUse
        ) {
          try {
            // totalPrice += self.data.deliveryInfosForItem[i][tf].amount;
            // totalBonus += self.data.deliveryInfosForItem[i][tf].amountToBonus;

            del_TotalBonus +=
              self.data.deliveryInfosForItem[i][tf].amountToBonus
            del_TotalPrice += self.data.deliveryInfosForItem[i][tf].amount
          } catch (e) {
            canSubmit = canSubmit && false
          }
        } else {
          canSubmit = canSubmit && false
        }
      }
      let parkingfee = 0
      var allprice =
        parseFloat(totalPriceAfterDiscount) + parseFloat(del_TotalPrice)
      let tfmodel = null

      if (
        self.data.responsdata.showParkingFee &&
        !(self.data.responsdata.showType == 30 && self.data.modearray.tf == 10)
      ) {
        // 外卖订单且不是堂食的时候需要包装费
        allprice += self.data.responsdata.ParkingFee
        parkingfee = self.data.responsdata.ParkingFee
      }
      var alldiscountPrice = self.getPrice({
        value: totalPrice - parseFloat(totalPriceAfterDiscount),
      })
      seckillTotalPrice = self.getPrice({
        value: seckillTotalPrice,
      })
      self.setData({
        totalInfo: {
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
          seckillTotalPrice: self.getPrice({
            value: seckillTotalPrice,
          }),
          parkingFee: self.getPrice({ value: parkingfee }),
          alldiscountPrice: self.getPrice({
            value: alldiscountPrice,
          }),
        },
        canSubmit: canSubmit,
      })
      self.handlePaybottomBtns()
      self.getPromotionPrice(countTypes)
      if (countTypes === 'first') {
        console.log('totalInfo = ', self.data.totalInfo)
        //优惠列表
        console.log('优惠列表confirm', new Date().getTime())
        var showPromotionCoupon = self.getPrice({
          value: self.data.totalInfo.p2,
        })
        let tempE = self.getDiscountArr()
        //获取优惠信息
        let tempData = {
          MallID: getApp().globalData.mallId,
          NeedPayAmount: showPromotionCoupon * 100,
          canUse: self.data.confirmType != 1,
          ExtendFields: JSON.stringify(tempE),
          mType: 0,
          timetip: new Date().valueOf(),
        }
        self.setData({
          extraData: tempData,
        })
      }
    },

    //设置配送方式默认选中isfirst 首次进入时候需要调用优惠核心
    setTransportForm: function (ispromotion) {
      let self = this
      for (var i = 0; i < self.data.rawDeliveryInfosForItem.length; i++) {
        var deliveryItem = self.data.rawDeliveryInfosForItem[i]
        //如果一条运费中聚合了多个商品，则每个商品配置的配送方式肯定一样，所以只取第一个商品出来比较就行
        var item = self.getItemByID(deliveryItem.iidList[0])
        var tftype
        var deliverykey = deliveryItem.deliverKey
        //物流和自提都显示$.inArray(1, item.dtl) != -1 && $.inArray(2, item.dtl) != -1
        if (item.dtl.indexOf(1) != -1 && item.dtl.indexOf(2) != -1) {
          deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
          tftype = deliveryItem.l[0].tf
        }
        //只显示物流
        else if (item.dtl.indexOf(1) == -1) {
          //$.inArray(1, item.dtl) == -1
          //获取物流中第一个物流方式，并将其作为默认选中
          deliveryItem.defaultvalue = [0, deliveryItem.l[0].tf]
          tftype = deliveryItem.l[0].tf
        }
        //只显示自提
        else if (item.dtl.indexOf(2) == -1) {
          //$.inArray(2, item.dtl) == -1
          deliveryItem.defaultvalue = [0, 0]
          tftype = 0
          //自提下分为堂食10，及时送11
          if (self.data.responsdata.showType == 30) {
            tftype = deliveryItem.dtl
          }
        }
        //选择地址后重新处理物流
        var selectmodeleindex = 0
        //外卖订单处理默认选中
        if (self.data.responsdata.showType == 30) {
          selectmodeleindex = deliveryItem.l.findIndex(
            item => item.tf === tftype
          )
        }
        for (var dey in self.data.deliverySelectedArray) {
          let dtem = self.data.deliverySelectedArray[dey]
          if (deliveryItem.deliverKey == dtem.deliverKey) {
            tftype = dtem.tftype
            deliverykey = dtem.deliverKey
            deliveryItem.defaultvalue = [0, tftype]
            selectmodeleindex = dtem.seclectindex
          }
        }
        if (self.data.deliveryInfosForItem[deliverykey]) {
          var _deli = self.data.deliveryInfosForItem[deliverykey][tftype]
          if (!_deli) {
            common.showToast('请选择您的收货地址')
            return
          }
          //显示人民币
          //var a = _deli.tfn +  (_deli.amount == 0 ? "(免费)" : "(" + common.numFormat(_deli.amount, 2) + '元'+ ")");
          deliveryItem.deliveryName = _deli.showname
          deliveryItem.pickupData = _deli
          deliveryItem.seclectindex = selectmodeleindex
          self.setData({
            modearray: _deli,
            ['currentDeliveryMode.selectmodeleindex']: selectmodeleindex,
            // currentDeliveryMode: {
            //   selectmodeleindex: selectmodeleindex,
            // },
          })
        }
        self.data.params.deliveryTypes[deliverykey] = tftype
      }
      self.setData({
        shopGroup: self.data.shopGroup,
      })
      self.currentDeliveryModelGet()
      //设置订单金额小计
      self.setOrderTotalInfo(ispromotion ? '' : 'first')
    },
    //订单提交
    submitOrder: function (e) {
      var self = this
      var data = {}
      if (self.data.currentDeliveryMode.hasNochooseDelivery) {
        common.showToast('请先选择配送方式')
        return
      }
      if (!self.data.currentDeliveryMode.deliveryModelCanUse) {
        // common.showToast('请先配置收货地址')
        self.setData({
          ['addressDiaObj.isShow']: true,
        })
        return
      }
      if (self.data.submitOrderFlag) {
        common.showToast('请勿重复提交订单')
        return
      }
      var canSubmit = self.data.canSubmit
      if (!canSubmit) {
        common.showToast('请选择配送方式')
        return
      }
      data.addrId = self.data.addrId || ''
      //真实姓名
      data.identityName = common.isNullOrEmpty(self.data.txtIdentityName)
        ? ''
        : self.data.txtIdentityName
      //身份证号
      data.identityNo = common.isNullOrEmpty(self.data.txtIdentityNo)
        ? ''
        : self.data.txtIdentityNo
      //若有商品开启了清关信息填写，则必须要填写真实姓名和身份证号
      if (self.data.responsdata.judge.HasCustomClear) {
        if (common.isNullOrEmpty(data.identityName)) {
          common.showToast('请准确填写实名信息')
          //$("#txtIdentityName").focus;
          return
        }
        if (common.isNullOrEmpty(data.identityNo)) {
          common.showToast('请准确填写实名信息')
          //$("#txtIdentityNo").focus;
          return
        }
      }

      //若填写了真实姓名和身份证号，则必须对其格式进行验证
      if (!common.isNullOrEmpty(data.identityName)) {
        //验证真实姓名是否符合要求的格式（2到20位汉字）
        var reg = /^[\u4E00-\u9FA5]{2,20}$/
        if (!reg.test(data.identityName)) {
          common.showToast('您输入的真实姓名不正确，请重新输入')
          //("#txtIdentityName").focus;
          return
        }
      }
      if (!common.isNullOrEmpty(data.identityNo)) {
        //验证身份证号是否符合要求的格式
        var checkCardResult = common.checkIDCard(self.data.txtIdentityNo)
        if (!checkCardResult) {
          common.showToast('您输入的身份证无效，请重新输入有效证件')
          return
        }
      }
      //选购的商品
      var buyItems = []
      var transportFormType
      for (var i in self.data.itemList) {
        var ele = self.data.itemList[i]
        var clientRemark = common.isNullOrEmpty(self.data.clientRemark[ele.sid])
          ? ''
          : self.data.clientRemark[ele.sid]
        //处理用户选择的配送方式
        var transportFormType = -1
        for (var j in self.data.rawDeliveryInfosForItem) {
          var deliveryItem = self.data.rawDeliveryInfosForItem[j]
          if (deliveryItem.iidList.indexOf(ele.iid) > -1) {
            transportFormType =
              self.data.params.deliveryTypes[deliveryItem.deliverKey]
            break //跳出本 each 循环
          }
        }
        //console.log("ele = " + JSON.stringify(ele))
        //商家对应选择的配送方式
        var itempushdata = {
          propertyValueIds: ele.proIds,
          productID: ele.iid,
          qiantity: ele.qua,
          productName: ele.iName,
          clientRemark: clientRemark,
          transportFormType: transportFormType,
          backupfield1: ele.backupfield1,
          backupfield2: ele.backupfield2,
          seckillid: ele.seckillid,
          distributerNo: ele.disno,
          daid: ele.daid,
          channelCode: !!ele.channelCode
            ? ele.channelCode
            : self.data.channelCode,
        }
        if (self.data.confirmType == 1) {
          itempushdata.gaid = self.data.gaID
          itempushdata.gladderid = self.data.gLadderID
          itempushdata.gorderid = !common.isNullOrEmpty(self.data.gOrderID)
            ? self.data.gOrderID
            : 0
        }
        if (!common.isNullOrEmpty(self.data.distributerNo)) {
          itempushdata.distributerNo = `${self.data.distributerNo}`
          itempushdata.daid = parseInt(self.data.daid)
        }

        buyItems.push(itempushdata)
      }
      //是否都支持自提
      if (
        !self.data.responsdata.judge.isAllSp &&
        common.isNullOrEmpty(data.addrId)
      ) {
        common.showToast('请选择收货地址')
        return
      }
      // if (self.data.responsdata.judge.isAllSp) {
      //   data.addrId = '';
      // }
      var isgoon = true
      let DeliveryInfo = {}
      for (var i in self.data.shopGroup) {
        var datasend = self.data.shopGroup[i].deliveryGroup
        datasendfor: for (var j in datasend) {
          var itemdata = datasend[j]
          if (
            itemdata.defaultvalue != null &&
            itemdata.defaultvalue.length > 1
          ) {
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
          let iidlistpro = itemdata.iidListProductIds
          if (self.data.responsdata.showType == 30) {
            const pickdata = itemdata.pickupData
            let selfpickadd = {
              0: '选择自提地点',
              10: '选择就餐地点',
              11: '选择提货地点',
            }
            if (pickdata.PickUpList[pickdata.curindex].id < 0) {
              common.showToast(selfpickadd[pickdata.tfItem])
              isgoon = false
              break
            }
            DeliveryInfo = {
              TransportForm: pickdata.tfItem,
              PickUpDay: pickdata.pickUpDay,
              PickUpStartTime: pickdata.pickUpStartTime,
              PickUpEndTime: pickdata.pickUpEndTime,
              PickUpAddrID: pickdata.PickUpList[pickdata.curindex].id,
            }
          } else {
            for (var iidindex in iidlistpro) {
              let iiditem = iidlistpro[iidindex]
              if (
                iiditem.pickupData.prePickUp &&
                itemdata.defaultvalue[1] == 0 &&
                common.isNullOrEmpty(iiditem.pickupData.pickUpDayDesc)
              ) {
                // 预约提货
                common.showToast('请选择提货时间')
                isgoon = false
                break datasendfor
              }
            }
          }
          iidlistpro.forEach(iiditem => {
            buyItems.forEach(buyitem => {
              if (
                iiditem.products[0].iid == buyitem.productID &&
                iiditem.pickupData.prePickUp
              ) {
                buyitem.pickUpAddrID =
                  iiditem.pickupData.pickUpList[iiditem.pickupData.curindex].id
                buyitem.pickUpDay = iiditem.pickupData.pickUpDay
                buyitem.pickUpStartTime = iiditem.pickupData.pickUpStartTime
                buyitem.pickUpEndTime = iiditem.pickupData.pickUpEndTime
              }
            })
          })
        }
      }
      if (!isgoon) {
        return
      }
      //需要用积分抵扣则判断用户积分是否充足
      if (
        self.data.totalInfo.b2 > 0 &&
        self.data.totalInfo.b2 > self.data.responsdata.judge.UserBonus
      ) {
        wx.showModal({
          title: `${self.data.jifen}不足`,
          showCancel: false,
          content: `总共需要${self.data.jifen}:${self.data.totalInfo.b2},您当前${self.data.jifen}:${self.data.responsdata.judge.UserBonus}`,
          success (res) {},
        })
        return
      }
      data.itemsStr = JSON.stringify(buyItems)
      data.guid = common.Guid.newGuid().toString() //
      data.type = 0 //区分平台？
      data.DeliveryInfo = DeliveryInfo
      //西瓜券
      const xiguaauth = common.getCookie(`${common.getUid()}xiguaauth`)
      //虚拟储值卡提示输入手机号
      if ([10, 11, 12, 13, 14, 40].includes(self.data.responsdata.showType)) {
        if ([11, 13, 14].includes(self.data.responsdata.showType)) {
          if (common.isNullOrEmpty(self.data.responsdata.rechargeMobile)) {
            common.showToast('请填写手机号')
            return
          } else if (!common.isMobile(self.data.responsdata.rechargeMobile)) {
            common.showToast('请填写正确的手机号')
            return
          }
        } else if (self.data.responsdata.showType == 40) {
          // 福禄充值
          let resdata = self.data.responsdata
          let componentselet = this.selectComponent('#orderRecharge').data
          let inputdata = componentselet.inputData
          let arrMultiDropdown = componentselet.arrMultiDropdown
          let recharge = []
          if (arrMultiDropdown.range.info?.length) {
            for (let j in arrMultiDropdown.range) {
              if (
                common.isNullOrEmpty(arrMultiDropdown?.selectVal[j]?.address)
              ) {
                common.showToast('请选择充值信息')
                return
              } else {
                recharge.push({
                  name: '充值信息',
                  code: 'ChargeGameName',
                  value: arrMultiDropdown?.selectVal[j].selected[0].name,
                })
                recharge.push({
                  name: '所在区',
                  code: 'ChargeGameRegion',
                  value: arrMultiDropdown?.selectVal[j].selected[1].name,
                })
                recharge.push({
                  name: '所在服',
                  code: 'ChargeGameSrv',
                  value: arrMultiDropdown?.selectVal[j].selected[2].name,
                })
              }
            }
          }
          for (let i in inputdata) {
            let inputitem = inputdata[i]
            if (common.isNullOrEmpty(inputitem.value)) {
              common.showToast(`请填写${inputitem.name}`)
              return
            }
            recharge.push({
              name: inputitem.name,
              code: i,
              value: inputitem.value,
            })
          }
          resdata.recharge = recharge
          resdata.inputData = inputdata
          resdata.arrMultiDropdown = arrMultiDropdown
          resdata.showDeliverFee = ![10, 11, 12, 13, 14, 30, 40].includes(
            resdata.showType
          )
          self.setData({
            responsdata: resdata,
          })
        } else if (self.data.responsdata.showType == 12) {
          if (common.isNullOrEmpty(self.data.responsdata.rechargeMobile)) {
            common.showToast('请填写充值账号')
            return
          }
        }
        self.setData({
          isShowVirtual: true,
          isFixedStyle: true,
          submitObj: { e, data },
        })
      } else if (self.data.responsdata?.showType == 20 && xiguaauth != 'has') {
        //虚拟西瓜券提示协议同意
        self.setData({
          isShowXiguaQuanConfirm: true,
          submitObj: { e, data },
        })
      } else {
        self.submitOrderRequest(e, data)
      }
    },
    inputStockMobile (e) {
      this.setData({
        'responsdata.rechargeMobile': e.detail.value,
      })
    },
    submitOrderRequest (e, data) {
      let self = this

      //西瓜券新增参数
      if (self.data.responsdata?.showType == 20) {
        const xiguaauth = common.getCookie(`${common.getUid()}xiguaauth`)
        data.AgreementType =
          self.data.xiguaQuanCheck || xiguaauth == 'has' ? 1 : 0
      }
      self.setData({
        submitOrderFlag: true,
      })
      //提交 _mid=' + getApp().globalData.mallId +
      wx.showLoading({
        title: '提交中',
        mask: true,
        success: function (res) {},
        fail: function (res) {},
        complete: function (res) {},
      })
      if (
        common.isNullOrEmpty(data.identityName) ||
        data.identityName == 'null' ||
        data.identityName == 'undefined'
      ) {
        data.identityName = ''
      }
      if (
        common.isNullOrEmpty(data.identityNo) ||
        data.identityNo == 'null' ||
        data.identityNo == 'undefined'
      ) {
        data.identityNo = ''
      }
      data.shoppingCartIds = self.data.params.shoppingCartIdsStr
      if (common.isNullOrEmpty(data.shoppingCartIds)) {
        data.shoppingCartIds = ''
      }
      let tempE = ''
      if (self.data.seckill.isHaveNoSeckill && self.data.confirmType != 1) {
        let result = self.discountModal.getRightsModelList()
        tempE = result.list.length > 0 ? JSON.stringify(result.list) : ''
      }

      console.log(`data.itemsStr = ${data.itemsStr}`)
      var urlrootStr = 'order/OrderSubmit'
      if (self.data.confirmType == 1) {
        urlrootStr = 'Group/GroupSubmit'
      }
      var url = `${api.ApiRootUrl_Shopping + urlrootStr}?_mid=${
        getApp().globalData.mallId
      }`

      let postData = {
        shoppingCartIds: data.shoppingCartIds,
        dataSource: 11,
        guid: data.guid,
        itemsStr: data.itemsStr,
        addrId: self.data.addrId,
        identityName: data.identityName,
        identityNo: data.identityNo,
        promotionData: tempE,
        msgAuthApplyId: e?.applyId,
        RechargeMobile: self.data.responsdata.rechargeMobile,
        AgreementType: data.AgreementType,
        DeliveryInfo: data.DeliveryInfo,
        useBonus:
          self.data.pointCrashObj.type > 0
            ? self.data.pointCrashObj.UseBonus
            : 0,
      }
      if (
        !!self.data.responsdata.config &&
        self.data.responsdata.config.SupportInvoice &&
        self.data.switchStatus
      ) {
        postData.userInvoiceId = self.data.invoiceID
      }
      if (self.data.responsdata.showType == 40) {
        postData.RechargeList = self.data.responsdata.recharge
      }
      //腾讯广告标识
      const wxext = wx.getLaunchOptionsSync()
      if (!common.isNullOrEmpty(wxext?.query?.gdt_vid)) {
        postData.GdtVid = wxext.query.gdt_vid
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          self.goPay(res)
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
              var homeUrl = `${self.domain}a/shopping/${
                getApp().globalData.mallId
              }`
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
    //跳转支付
    goPay: function (res) {
      var self = this

      //var goPayUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderID;
      //仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
      if (res.d.PayType == 0 && res.d.OrderPayStatus == 2) {
        var _urlPayResult = `${self.domain}a/shopping/${
          getApp().globalData.mallId
        }/Order/PayResult?shoppingTradeNo=${res.d.OrderTradeNo}`
        common.goRoutePage(_urlPayResult, 'redirectTo')
      } else {
        self.popPay.accquireOrderInfo(res.d.PayOrderID)
        this.setData({
          isShow: true,
          ishowinput: false,
          orderTradeID: res.d.OrderTradeID,
        })
      }
    },
    closepayToast: function () {
      this.setData({
        isShow: false,
        ishowinput: true,
      })
      let orderList = `${this.domain}a/shopping/${
        getApp().globalData.mallId
      }/Order/Detail?orderTradeId=${this.data.orderTradeID}&distributerNo=${
        this.data.distributerNo
      }&daid=${this.data.daid}`
      console.log(orderList)
      common.goRoutePage(orderList, 'redirectTo')
    }, //姓名填写
    nameinput: function (e) {
      var text = e.detail.value
      this.setData({
        txtIdentityName: text,
      })
    },
    //身份证输入
    idinput: function (e) {
      var text = e.detail.value
      this.setData({
        txtIdentityNo: text,
      })
    },
    //清关信息展示及自动填写（如果之前填写过的话）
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
    //留言输入
    clientremark: function (e) {
      var self = this
      var text = e.detail.value
      let sid = e.currentTarget.dataset.id
      var textdata = self.data.clientRemark
      textdata[sid] = text

      var newshopGroup = self.data.shopGroup
      newshopGroup[sid].remark = text
      //if (text) {
      newshopGroup[sid].isShowText = true
      newshopGroup[sid].onFocus = false
      //}

      var value = e.detail.value
      self.setData({
        clientRemark: textdata,
        // remark:text,
        onFocus: false,
        shopGroup: newshopGroup,
      })
    },
    //打开配送方式
    checkmail: function (e) {
      var tfdata = e.currentTarget.dataset.tftype
      var shopItemIndex = e.currentTarget.dataset.shopitemindex
      for (var m in tfdata.l) {
        var deli = tfdata.l[m]
        //选择物流后弹出的物流方式中将自提去掉
        if (deli.tf != 0) {
          deli.amount = common.numFormat(deli.amount, 2)
        }
      }
      this.setData({
        modearray: tfdata,
        responsdata: this.data.responsdata,
        shopItemIndex: shopItemIndex,
        showmail: true,
      })
    },
    handlePaybottomBtns () {
      //是外卖且是及时送的时候
      let tf = this.data.modearray.tf
      if (this.data.responsdata.showType == 30 && tf == 11) {
        let qisongpay =
          this.data.responsdata.ParkingFee + +this.data.totalInfo.p
        let chapay = parseFloat(
          this.data.responsdata.startAmount - qisongpay
        ).toFixed(2)
        if (chapay > 0) {
          this.setData({
            paybtnObj: {
              name: `差${parseFloat(chapay).toFixed(2)}起送`,
              disabled: true,
            },
          })
        }
      } else {
        this.setData({
          paybtnObj: {
            name: '去支付',
            disabled: false,
          },
        })
      }
      if (this.data.stockErrMsg?.code == 9101) {
        this.setData({
          paybtnObj: {
            name: '当前收货地址库存不足',
            disabled: true,
          },
        })
      }
    },
    //商户自提
    sendShopPickupTimes (e) {
      let index = e.currentTarget.dataset.shopitemindex
      var tfdata = e.currentTarget.dataset.tftype
      let url = `${
        getApp().globalData.domain
      }api/shopping/takeout/product/GetPickUpTimeList`
      common.invokeAPI(
        url,
        {
          MallID: getApp().globalData.mallId,
          shopId: tfdata.sid,
          TransportForm: tfdata.pickupData.tf,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d) {
              let result = res.d
              result.forEach(item => {
                item.date = item.DateDesc
                item.Items.forEach(items => {
                  items.name = items.Desc
                })
              })
              let indexkey = `${index.join('')}`
              let nowpickdata = this.data.selfPickUpData
              nowpickdata.indexkey = indexkey
              if (nowpickdata[indexkey]) {
                nowpickdata[indexkey].leftNum =
                  nowpickdata[indexkey].leftNum || 0
                nowpickdata[indexkey].rightNum =
                  nowpickdata[indexkey].rightNum || 0
                nowpickdata[indexkey].shopPickupAddressIndex = index
              } else {
                nowpickdata[indexkey] = {
                  leftNum: 0,
                  shopPickupAddressIndex: index,
                  rightNum: 0,
                }
              }
              nowpickdata.selfPickUpType = 'pictime'
              nowpickdata.pickuptype = 'shop'
              nowpickdata.tf = tfdata.pickupData.tf
              this.setData({
                leftlist: result,
                rigthlist: result[nowpickdata[indexkey].leftNum].Items,
                _isShow: true,
                isFixedStyle: true,
                _bottom: '0',
                ishowinput: false,
                selfPickUpData: nowpickdata,
              })
            } else {
              common.showToast(res?.d?.msg || '获取自提时间失败')
            }
          },
          errorCallback: res => {
            common.showToast(res?.err || '获取自提时间失败')
          },
        }
      )
    },
    //自提时间
    sendPickupTimes (e) {
      let index = e.currentTarget.dataset.shopitemindex
      var tfdata = e.currentTarget.dataset.tftype
      let url = `${
        getApp().globalData.domain
      }api/shopping/Product/GetPickUpTimeList`
      common.invokeAPI(
        url,
        {
          MallID: getApp().globalData.mallId,
          ProductID: tfdata.products[0].iid,
        },
        {
          successCallback: res => {
            if (res?.m === 1 && res?.d) {
              let result = res.d
              result.forEach(item => {
                item.date = item.DateDesc
                item.Items.forEach(items => {
                  items.name = items.Desc
                })
              })
              let indexkey = `${index.join('')}`
              let nowpickdata = this.data.selfPickUpData
              nowpickdata.indexkey = indexkey
              if (nowpickdata[indexkey]) {
                nowpickdata[indexkey].leftNum =
                  nowpickdata[indexkey].leftNum || 0
                nowpickdata[indexkey].rightNum =
                  nowpickdata[indexkey].rightNum || 0
                nowpickdata[indexkey].pickupAddressIndex = index
              } else {
                nowpickdata[indexkey] = {
                  leftNum: 0,
                  pickupAddressIndex: index,
                  rightNum: 0,
                }
              }
              nowpickdata.selfPickUpType = 'pictime'
              nowpickdata.pickuptype = 'product'
              this.setData({
                leftlist: result,
                rigthlist: result[nowpickdata[indexkey].leftNum].Items, //this.data.indexNum
                _isShow: true,
                isFixedStyle: true,
                _bottom: '0',
                ishowinput: false,
                selfPickUpData: nowpickdata,
              })
            } else {
              common.showToast(res?.d?.msg || '获取自提时间失败')
            }
          },
          errorCallback: res => {
            common.showToast(res?.err || '获取自提时间失败')
          },
        }
      )
    },
    // 自提地点
    handlePickupAddtessItem (e) {
      let index = e.currentTarget.dataset.index
      let selfpicdata = this.data.selfPickUpData
      let pickuptype = selfpicdata.pickuptype

      if (pickuptype === 'shop') {
        selfpicdata[selfpicdata.indexkey].shopPickUpAddrIDIndex = index
        this.setData({
          selfPickUpData: selfpicdata,
          // ['selfPickUpData.shopPickUpAddrIDIndex']: index,
        })
      } else {
        selfpicdata[selfpicdata.indexkey].pickUpAddrIDIndex = index
        this.setData({
          selfPickUpData: selfpicdata,
          // ['selfPickUpData.pickUpAddrIDIndex']: index,
        })
      }
    },
    sendPickupAddress (e) {
      let picuptype = e.currentTarget.dataset.pickuptype
      let itemdata = e.currentTarget.dataset.tftype
      if (
        itemdata?.pickupData?.tfItem != 11 &&
        this.data.responsdata.showType == 30
      ) {
        return
      }
      let pilist =
        picuptype === 'product'
          ? itemdata.pickupData.pickUpList
          : itemdata.pickupData.PickUpList
      let index = e.currentTarget.dataset.shopitemindex
      let nowpickdata = this.data.selfPickUpData
      nowpickdata.selfPickUpType = 'add'
      nowpickdata.pickupList = pilist
      nowpickdata.pickuptype = picuptype
      let indexkey = `${index.join('')}`
      nowpickdata.indexkey = indexkey
      if (picuptype === 'product') {
        if (nowpickdata[indexkey]) {
          nowpickdata[indexkey].pickupAddressIndex = index
          nowpickdata[indexkey].pickUpAddrIDIndex =
            nowpickdata[indexkey].pickUpAddrIDIndex || 0
        } else {
          nowpickdata[indexkey] = {
            pickupAddressIndex: index,
            pickUpAddrIDIndex: 0,
          }
        }
      } else {
        if (nowpickdata[indexkey]) {
          nowpickdata[indexkey].shopPickupAddressIndex = index
          nowpickdata[indexkey].shopPickUpAddrIDIndex =
            nowpickdata[indexkey].shopPickUpAddrIDIndex || 0
        } else {
          nowpickdata[indexkey] = {
            shopPickupAddressIndex: index,
            shopPickUpAddrIDIndex: 0,
          }
        }
      }
      this.setData({
        _isShow: true,
        isFixedStyle: true,
        _bottom: '0',
        ishowinput: false,
        selfPickUpData: nowpickdata,
      })
    },
    //配送时间
    sendtime (e) {
      var tfdata = e.currentTarget.dataset.tftype
      var shopItemIndex = e.currentTarget.dataset.shopitemindex
      this.setData({
        choosetimedata: tfdata,
        choosetimeindex: shopItemIndex,
        _isShow: true,
        isFixedStyle: true,
        _bottom: '0',
        ishowinput: false,
        ['selfPickUpData.selfPickUpType']: 'time',
      })
    },
    closepal: function () {
      const that = this
      that.setData({
        _isShow: false,
        isFixedStyle: false,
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
      let selfpicdata = self.data.selfPickUpData
      var navigitionIndex =
        e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      selfpicdata[selfpicdata.indexkey].leftNum = navigitionIndex
      this.setData({
        indexNum: navigitionIndex,
        selfPickUpData: selfpicdata,
        rigthlist: this.data.leftlist[navigitionIndex].Items,
      })
    },
    //选择具体时间 上午下午
    rightselected: function (e) {
      var self = this
      let selfpicdata = self.data.selfPickUpData
      var navigitionIndex =
        e != undefined ? e.currentTarget.dataset.index : self.data.indexNumright
      selfpicdata[selfpicdata.indexkey].rightNum = navigitionIndex
      this.setData({
        indexNumright: navigitionIndex,
        selfPickUpData: selfpicdata,
      })
    },
    makesureTime () {
      var self = this
      if (
        this.data.selfPickUpData.selfPickUpType === 'add' ||
        this.data.selfPickUpData.selfPickUpType === 'pictime'
      ) {
        let { pickuptype, indexkey } = this.data.selfPickUpData
        let shopGroupnew = this.data.shopGroup
        let indexObj = self.data.selfPickUpData[indexkey] //this.data.indexNum
        let pickdata = ''
        if (pickuptype == 'shop') {
          pickdata =
            shopGroupnew[indexObj.shopPickupAddressIndex[0]].deliveryGroup[
              indexObj.shopPickupAddressIndex[1]
            ].pickupData
        } else {
          pickdata =
            shopGroupnew[indexObj.pickupAddressIndex[0]].deliveryGroup[
              indexObj.pickupAddressIndex[1]
            ].iidListProductIds[indexObj.pickupAddressIndex[2]].pickupData
        }
        if (this.data.selfPickUpData.selfPickUpType === 'pictime') {
          pickdata.pickUpDay = this.data.leftlist[indexObj.leftNum].Day
          pickdata.pickUpStartTime = this.data.rigthlist[
            indexObj.rightNum
          ].StartTime
          pickdata.pickUpEndTime = this.data.rigthlist[
            indexObj.rightNum
          ].EndTime
          pickdata.pickUpDayDesc = `${
            this.data.leftlist[indexObj.leftNum].DateDesc
          }`
          pickdata.pickUpWeekDesc = `${
            this.data.leftlist[indexObj.leftNum].WeekDesc
          }`
        } else {
          pickdata.curindex =
            pickuptype == 'shop'
              ? indexObj.shopPickUpAddrIDIndex
              : indexObj.pickUpAddrIDIndex
        }
        self.closepal()
        this.setData({
          shopGroup: shopGroupnew,
        })
        return
      }
      var selectdata = self.data.choosetimedata
      var selectmodeleindex = self.data.choosetimeindex
      var secletcindex = self.data.choosetimeindex
      var shopid = selectdata.sid
      var sbdtimestart = `${self.data.leftlist[self.data.indexNum].needdate} ${
        self.data.rigthlist[self.data.indexNumright].neednamestart
      }`
      var sbdtimeend = `${self.data.leftlist[self.data.indexNum].needdate} ${
        self.data.rigthlist[self.data.indexNumright].neednameend
      }`
      var showtime = `${self.data.leftlist[self.data.indexNum].needdate} ${
        self.data.leftlist[self.data.indexNum].week
      } ${self.data.rigthlist[self.data.indexNumright].showname}`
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
    //关闭
    hidemail () {
      this.setData({
        showmail: false,
        placeholderval: '选填，填写内容需与商家协商并确认',
      })
    },
    //阻止冒泡
    catchtapfuc () {},
    //选择配送方式
    selectmode (e) {
      var self = this
      var selectdata = e.currentTarget.dataset.secletcdata
      var selectmodeleindex = e.currentTarget.dataset.secletcindex
      // selectmodeleindex = selectmodeleindex > -1 ? selectmodeleindex : 0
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
            item.deliveryGroup[secletcindex].pickupData = _deli
            item.deliveryGroup[secletcindex].defaultvalue = [0, tftype]
            item.deliveryGroup[secletcindex].seclectindex = selectmodeleindex
            item.deliveryGroup[secletcindex].currentDeliveryMode = {
              deliveryModelCanUse:
                (_deli.tf <= 0 ||
                  _deli.tf == 10 ||
                  _deli.tf == 11 ||
                  self.data.addrId) &&
                _deli.JDSendCheckCode == 0,
              deliveryModelCannotUseDesc: _deli.JDSendCheckMessage,
              deliveryModelCannotUseCode: _deli.JDSendCheckCode,
              deliveryModelCannotUseDisplay: _deli.JDSendCheckMessage, //当前配送方式是否支持
              deliveryModelNeedAddress:
                _deli.tf != 10 && _deli.tf != 11 && _deli.tf > 0,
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
      let marr = self.data.modearray
      marr.tf = self.data.modearray.l[self.data.selectmodeleindex].tf
      self.setData({
        promList: promList,
        modearray: marr,
      })
      //设置订单金额小计
      self.setOrderTotalInfo('selectModel')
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
    //判断全局商品是否可以购买，是否需要地址
    currentDeliveryModelGet: function () {
      var isAllStorePickup = true
      var deliveryModelCanUse = true
      var isonlyDelivery = 0
      var hasNochooseDelivery = false //包含未选择物流方式的
      this.data.rawDeliveryInfosForItem.forEach(item => {
        if (!item?.currentDeliveryMode?.deliveryModelCanUse) {
          deliveryModelCanUse = false
        }
        if (item?.currentDeliveryMode?.deliveryModelNeedAddress) {
          isAllStorePickup = false
          isonlyDelivery += 1
        }
        if (item.deliveryName === '请选择配送方式') {
          hasNochooseDelivery = true
        }
      })
      //用于判断消息模板key
      let msgkeyN = 0
      if (this.data.confirmType == 1) {
        //用于拼团下单
        msgkeyN = 403
      } else {
        if (isAllStorePickup) {
          msgkeyN = 401 //纯自提订单
        } else {
          if (isonlyDelivery == this.data.rawDeliveryInfosForItem.length) {
            // 纯快递
            msgkeyN = 402
          } else {
            //部分自提 部分快递
            msgkeyN = 400
          }
        }
      }

      this.setData({
        currentDeliveryMode: {
          deliveryModelCanUse: deliveryModelCanUse,
          isAllStorePickup: isAllStorePickup,
          hasNochooseDelivery,
        },
        subscribeMsgkey: msgkeyN,
      })
    },

    //根据商品ID获取对应的商品实体
    //itemID：商品ID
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
    //根据商品ID数组获取对应的商品实体数组
    //iidList：商品ID数组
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
    //自提地点需要相同的productid 分组
    basePorductid (iidList, itemList) {
      var d_itemList = []
      if (!iidList || iidList.length == 0) {
        return d_itemList
      }
      iidList.forEach((item, index) => {
        d_itemList[index] = { products: [], pickupData: {} }
      })

      for (var i = 0; i < iidList.length; i++) {
        for (var j = 0; j < itemList.length; j++) {
          if (itemList[j].iid == iidList[i]) {
            d_itemList[i].products.push(itemList[j])
            d_itemList[i].pickupData = {
              prePickUp: itemList[j].prePickUp,
              pickUpList: itemList[j].pickUpList,
              curindex: 0,
              pickUpDayDesc: '',
              pickUpDay: -1,
              pickUpWeekDesc: '',
              pickUpStartTime: '',
              pickUpEndTime: '',
            }
          }
        }
      }
      return d_itemList
    },
    //获取对应价格
    //price：价格
    //et：商品计费类别
    getPrice: function (data) {
      var _price = 0
      if (!data.et || (data.et & 1) == 1 || data.et == 4) {
        _price = common.numFormat(data.value, 2)
      }
      return _price
    },
    //获取对应积分
    //bonus：积分
    //et：商品计费类别
    getBonus: function (data) {
      var _bonus = 0
      if (!data.et || (data.et & 2) == 2 || data.et == 4) {
        _bonus = common.numFormat(data.value, 0)
      }
      return _bonus
    },
    //错误码提示内容
    transportError: function (e) {
      var self = this
      var shopitemindex = e.currentTarget.dataset.shopitemindex
      var mallidx = e.currentTarget.dataset.mallidx
      var currentDeliveryMode = this.data.shopGroup[mallidx].deliveryGroup[
        shopitemindex
      ].currentDeliveryMode
      currentDeliveryMode.deliveryModelCannotUseDisplay = `${currentDeliveryMode.deliveryModelCannotUseDesc}(${currentDeliveryMode.deliveryModelCannotUseCode})`
      this.setData({
        shopGroup: self.data.shopGroup,
      })
    },
    showErrorCode: function (e) {
      this.data.tapData.push(new Date())
      if (this.data.tapData.length >= 5) {
        this.data.tapData.splice(0, this.data.tapData.length - 5)
        //计算第一条数据的时间
        if (new Date() - this.data.tapData[0] < 5000) {
          this.data.tapData = []
          this.transportError(e)
        }
      }
    },
    //获取展示在C端页面的型号描述
    getProNames: function (propertyValueNames) {
      var proNames = ''
      if (
        common.isNullOrEmpty(propertyValueNames) ||
        propertyValueNames == '-1'
      ) {
        return proNames
      }
      var proNameArray = propertyValueNames.split(',')
      for (var k = 0; k < proNameArray.length; k++) {
        proNames += `"${proNameArray[k]}" `
      }
      return proNames
    },
    handleVirtualCancel () {
      this.setData({
        isShowVirtual: false,
        isFixedStyle: false,
      })
    },
    handleVirtualConfirm () {
      this.submitOrderRequest(this.data.submitObj.e, this.data.submitObj.data)
      this.handleVirtualCancel()
    },
    handleXiGuaQuanConfirm () {
      this.setData({
        isShowXiguaQuanConfirm: false,
      })
      if (!this.data.xiguaQuanCheck) {
        common.showToast('请同意协议')
        return
      }
      common.setCookie(`${common.getUid()}xiguaauth`, 'has')
      //调用提交接口
      this.submitOrderRequest(this.data.submitObj.e, this.data.submitObj.data)
    },
    handleXiGuaQuanCancel () {
      this.setData({
        isShowXiguaQuanConfirm: false,
      })
    },
    handleXGQCheck () {
      this.setData({
        xiguaQuanCheck: !this.data.xiguaQuanCheck,
      })
    },
    handleAddressDiaCancel () {
      this.setData({
        ['addressDiaObj.isShow']: false,
      })
    },
    //从微信导入地址
    getWXAddress: function () {
      let self = this
      self.handleAddressDiaCancel()
      wx.chooseAddress({
        success (res) {
          var isFrequent = true
          var data = {
            provinceName: res.provinceName,
            cityName: res.cityName,
            countyName: res.countyName,
            townName: res.townName || '',
            // regionAddress: res.provinceName + res.cityName + res.countyName,
            userName: res.userName,
            mobile: res.telNumber,
            zipcode: res.postalCode,
            address: res.detailInfo,
            isFrequent: isFrequent,
          }
          common.goRoutePage(
            `${
              self.data.addressDiaObj.adduserAddressUrl
            }?wxAddress=${JSON.stringify(data)}&pageType=${self.data.pageType}`
          )
        },
        fail (res) {
          if (res.errMsg.indexOf('cancel') > 0) {
            common.showToast('用户取消')
          } else {
            common.showToast('您已拒绝授权，可删除小程序重新发起授权申请')
          }
        },
      })
    },

    //新增
    addAddress: function () {
      let self = this
      var isFrequent = true
      self.handleAddressDiaCancel()
      common.goRoutePage(
        `${self.data.addressDiaObj.adduserAddressUrl}?isFrequent=${isFrequent}&pageType=${self.data.pageType}`
      )
    },
    //积分抵现结果
    pointFormCrashResultHandler (crash) {
      this.setData({
        pointCrashObj: {
          type: crash?.detail.type,
          UseBonus: crash?.detail?.UseBonus,
        },
      })
      // if (crash.detail?.type == 1) {
      this.getPromotionPrice('first')
      // }
    },
  })
)

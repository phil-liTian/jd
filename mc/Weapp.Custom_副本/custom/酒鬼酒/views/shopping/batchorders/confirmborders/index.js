const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      changeInputPoint: 0, //确认兑换的积分
      sureDiscount: false,
      disCountPintData: { amount: 0, amountShow: '' },
      jiubiDisArr: [],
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
      responsdata: {},
      extraData: {},
      totalInfo: {},
      submitOrderFlag: false,
      switchStatus: false,
      invoiceID: '',
      skuList: [],
      jifen: '',
      invoiceData: {},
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
      //手动输入时候获取抵扣金额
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

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let skuList = options?.skulist || ''
      skuList = common.isNullOrEmpty(skuList) ? [] : JSON.parse(skuList)

      this.setData({
        skuList: skuList,
        jifen: getApp().globalData.jifen,
        jiubiDisArr: [
          { tit: `不使用${getApp().globalData.jifen}`, cur: true },
          { tit: `使用${getApp().globalData.jifen}`, cur: false },
        ],
      })
      this.getdata()
    },
    //发票修改
    newAddressData(newdata) {
      //表示地址选择的处理
      if (newdata.pageType == 1) {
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

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
      this.discountModal = this.selectComponent('#discountModal')
    },
    handleswitchbtn(e) {
      this.setData({
        switchStatus: e.detail,
      })
    },

    //获取数据_mid=' + getApp().globalData.mallId +
    getdata: function() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let postdata = {
        MallID: getApp().globalData.mallId,
        SkuList: this.data.skuList,
      }
      let url = `${api.ApiRootUrl_Shopping}BatchCustom/Order/Confirm?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postdata, {
        successCallback: res => {
          wx.hideLoading()
          //设置收货地址
          if (res?.d?.ol?.length) {
            let list = res.d.ol
            let allMoney = 0 // { realValue: 0, showValue: 0 }
            let allCount = 0
            list.forEach(item => {
              item.img = common.formatImgUrl(item.img.replace('//i1.mallcoo.cn/', ''), 168, 168)
              item.pShow = common.numSeparateFormat(parseFloat(item.p).toFixed(2)).split('.')
              item.proNames = item.proNames?.replace(',', ' | ')
              allMoney += parseFloat(item.qua * item.p)
              allCount += item.qua
            })
            let pshow = parseFloat(common.numSeparateFormat(allMoney.toFixed(2)))
              .toFixed(2)
              .split('.')
            this.setData({
              responsdata: res.d,
              totalInfo: {
                p: allMoney.toFixed(2),
                totalPrice: allMoney.toFixed(2),
                totalPriceShow: pshow,
                b: 0,
                b2: 0,
                count: allCount,
              },
            })
            let tempE = this.getDiscountArr()
            let tempData = {
              MallID: getApp().globalData.mallId,
              NeedPayAmount: parseFloat(allMoney.toFixed(2)) * 100,
              canUse: true,
              ExtendFields: JSON.stringify(tempE),
              mType: 0,
              timetip: new Date().valueOf(),
            }
            this.setData({
              extraData: tempData,
            })
            //获取积分抵扣的金额
            this.getPromotionPrice(0)
          } else {
            common.showToast(res?.e || '请求失败')
            setTimeout(() => {
              wx.navigateBack({
                delta: 1,
              })
            }, 1000)
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err?.e || '请求失败')
          setTimeout(() => {
            wx.navigateBack({
              delta: 1,
            })
          }, 1000)
        },
      })
    },

    //拼接接口所需商品信息
    getDiscountArr() {
      const self = this
      let tempEArr = []
      self.data.responsdata.ol.forEach(item => {
        //if (!item.isinseckill){
        tempEArr.push({
          ShopID: item.sid,
          PropertyValueIds: item.proIds, //要求传proIds替代skuid
          BuyCount: item.qua,
          Price: item.p2,
          Points: item.b2,
          SumPrice: item.sp,
          RefID: 0,
        })
        //}
      })
      let tempE = {
        ExtendIn_Items: tempEArr,
      }
      return tempE
    },
    //优惠核心回调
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
    //实时获取优惠金额
    getPromotionPrice(type) {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let tempE = self.getDiscountArr()
      let result = self.discountModal?.getRightsModelList()
      let Vcodes = []
      result?.list.forEach(item => {
        let tempA = item.RightsID.split(',')
        Vcodes = Vcodes.concat(tempA)
      })

      var url = api.ApiRootUrl_Shopping + 'CustomOrder/GetPromotionPrice?_mid=' + getApp().globalData.mallId

      common.invokeAPI(
        url,
        {
          ExtendIn: JSON.stringify(tempE),
          Vcodes: Vcodes,
          DiscountList: common.isNullOrEmpty(result?.list) ? '[]' : JSON.stringify(result?.list),
          UseBonus: this.data.changeInputPoint,
          DepositUniqueID: '',
          Type: type,
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            console.log('totalInfo = ', self.data.totalInfo)
            let promList = self.data.promList
            if (res == null || res.d == null) {
              return
            }
            let list = res.d.Promotions
            let newPromList = []
            let alldiscountPrice = 0 //总的优惠金额
            let alldiscountPoints = 0 //总的优惠积分
            for (var i in promList) {
              if (promList[i].PromotionType == 100) {
                //秒杀的单独提出来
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
            //console.log("newPromList = ", newPromList)
            //console.log("alldiscountPrice = ", alldiscountPrice)
            //var del_TotalPrice = self.data.totalInfo.del_TotalPrice
            // var totalstoreFee = self.data.totalInfo.storeFee
            var totalPrice = parseFloat(parseFloat(self.data.totalInfo.p) - parseFloat(alldiscountPrice)).toFixed(2)
            var totalPoints = parseFloat(self.data.totalInfo.b - alldiscountPoints)
            totalPrice = totalPrice >= 0 ? totalPrice : 0
            alldiscountPrice = totalPrice <= 0 ? parseFloat(self.data.totalInfo.p) : alldiscountPrice
            alldiscountPrice = self.getPrice({ value: alldiscountPrice })
            let dealtotalPricevalus = parseFloat(totalPrice) // + parseFloat(del_TotalPrice) + parseFloat(totalstoreFee)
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
              [`totalInfo.p2`]: totalPrice,
              [`totalInfo.b2`]: totalPoints,
              [`totalInfo.totalPrice`]: dealtotalPrice,
              [`totalInfo.totalPriceShow`]: common.numSeparateFormat(dealtotalPrice).split('.'),
              [`totalInfo.alldiscountPrice`]: alldiscountPrice,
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
          errorCallback: function(err) {
            wx.hideLoading()
          },
        },
      )
    },

    //订单提交
    async submitOrder(e) {
      var self = this
      let newPayType = e.currentTarget.dataset.paytype
      if (self.data.submitOrderFlag) {
        common.showToast('请勿重复提交订单')
        return
      }
      self.setData({
        submitOrderFlag: true,
      })
      wx.showLoading({
        title: '提交中',
        mask: true,
      })
      let tempE = ''
      let result = self.discountModal?.getRightsModelList()
      tempE = result?.list?.length > 0 ? JSON.stringify(result.list) : ''
      var url = api.ApiRootUrl_Shopping + 'BatchCustom/Order/Submit' + '?_mid=' + getApp().globalData.mallId
      //线下付款
      if (newPayType == 'underLinePay') {
        url = `${api.ApiRootUrl_Shopping}BatchCustom/Order/SubmitByRemit?_mid=${getApp().globalData.mallId}`
      }
      let postData = {
        ProductModelList: self.data.skuList,
        promotionData: tempE,
        UseBonus: self.data.sureDiscount ? self.data.changeInputPoint : '',
      }
      if (self.data.responsdata?.config?.SupportInvoice && self.data.switchStatus) {
        postData.userInvoiceId = self.data.invoiceID
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          //线下付款
          if (newPayType == 'underLinePay') {
            common.goRoutePage(
              `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${
                res.d.OrderTradeID
              }&type=batch`,
              'redirectTo',
            )
          } else {
            self.goPay(res)
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          common.showToast(err?.e || '请求失败')
        },
      })
    },
    //跳转支付
    goPay: function(res) {
      var self = this

      //var goPayUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderID;
      //仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
      if (res.d.PayType == 0 && res.d.OrderPayStatus == 2) {
        var _urlPayResult = self.domain + 'a/custom/' + getApp().globalData.mallId + '/shopping/batchorders/payresult?shoppingTradeNo=' + res.d.OrderTradeNo
        common.goRoutePage(_urlPayResult, 'redirectTo')
      } else {
        self.popPay.accquireOrderInfo(res.d.PayOrderID)
        this.setData({
          isShow: true,
          ishowinput: false,
          OrderTradeNo: res.d.OrderTradeNo,
          OrderTradeID: 0,
        })
      }
    },
    closepayToast: function() {
      let mid = getApp().globalData.mallId
      this.setData({
        isShow: false,
        ishowinput: true,
      })
      let orderList = `${getApp().globalData.domain}a/custom/${mid}/shopping/batchorders/batchdetail?ordertradeno=${this.data.OrderTradeNo}&orderid=${
        this.data.OrderTradeID
      }&_mid=${mid}`
      common.goRoutePage(orderList, 'redirectTo')
    }, //姓名填写

    //阻止冒泡
    catchtapfuc() {},
    //获取对应价格
    //price：价格
    //et：商品计费类别
    getPrice: function(data) {
      var _price = 0
      if (!data.et || (data.et & 1) == 1 || data.et == 4) {
        _price = common.numFormat(data.value, 2)
      }
      return _price
    },
    //获取对应积分
    //bonus：积分
    //et：商品计费类别
    getBonus: function(data) {
      var _bonus = 0
      if (!data.et || (data.et & 2) == 2 || data.et == 4) {
        _bonus = common.numFormat(data.value, 0)
      }
      return _bonus
    },
  }),
)

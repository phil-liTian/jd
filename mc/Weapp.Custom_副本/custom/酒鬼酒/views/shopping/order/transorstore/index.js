const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headborder: [],
      chooseAddressUrl: '',
      showaddress: false,
      userAddressBox: {},
      transferType: '', //transfer邮寄 store 储存，
      // 储存方式弹框
      showStorePop: false,
      showStorePopConten: {
        tit: '',
        subtit: '',
        cancleBtn: '', //为空时候不显示
        confirmBtn: '',
        isShowBottomBtn: false, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
        height: '80%',
      },
      ShopID: '',
      storeTypeData: {},
      currentStoreIndex: -1,
      cellarID: '', //酒窖详情id
      COrderID: '',
      detaildata: {}, //商户聚合（key：shopID）,
      addrId: '',
      count: '1',
      pagetitle: '',
      submitOrderFlag: false,
      isShow: false, //支付组件
      IsSend: false, //是否配送
      fixdataold: {}, //当前页传给h5的数据
      fixdata: {}, //h5传回的所有数据
      h5choosedata: {}, //h5传回的关于定制信息的数据
      paydata: {},
      invoiceData: { AddrId: '' },
      subscribeMessageConfig: [
        {
          msgkey: 4003, // 转库
          template: null,
        },
      ],
      isShowConfirmAlert: false,
      submitDialogData: {
        postData: {},
        url: '',
      },
      isShowPreview: false, //是否显示预览弹框
      reviewpics: {}, //预览图片数据
      reviewtype: '',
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
    //选择储存item
    handleStoreClick(e) {
      let index = e.currentTarget.dataset.index
      if (this.data.storeTypeData.Items[index].nochoose) {
        return
      }
      let sedata = this.data.storeTypeData.Items[index].UnitFee
      let orserverfee = parseFloat(this.data.detaildata.ServiceFee)
      let count = this.data.count
      let cha = sedata - orserverfee
      let serverfee = cha > 0 ? cha * count : 0.0
      let subfee = parseFloat(serverfee).toFixed(2)
      let serverAllFeeORGShow = parseFloat(sedata * count).toFixed(2)
      let serverAllFeePRO = parseFloat(parseFloat(sedata * count) - parseFloat(serverfee)).toFixed(2)
      this.setData({
        currentStoreIndex: index,
        ['detaildata.serverAllFeeShow']: common.numSeparateFormat(subfee),
        ['detaildata.serverShowSplit']: common.numSeparateFormat(subfee).split('.'),
        ['detaildata.serverAllFeePRO']: serverAllFeePRO,
        ['detaildata.serverAllFeeORGShow']: common.numSeparateFormat(serverAllFeeORGShow),
      })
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
      let headborderList = Array.prototype.map.call([...Array(22)], (_, i) => {
        return i
      })
      if (!common.isNullOrEmpty(options?.data)) {
        let data = decodeURIComponent(options.data)
        console.log('data', data)
        this.setData(
          {
            transferType: 'transfer',
            pagetitle: '寄送',
            fixdata: JSON.parse(data),
            IsSend: true,
            cellarID: this.data.fixdata.cellid || '',
            COrderID: this.data.fixdata.COrderID || '',
            ShopID: this.data.fixdata.ShopID || '',
          },
          () => {
            this.getArguments(() => {
              //必须在获取了修改后的定制信息后再调用当前页面数据
              this.getdata()
            })
          },
        )
      } else {
        this.setData({
          transferType: options?.transfer || 'transfer',
          IsSend: options?.IsSend || false,
          cellarID: options?.cellarid || '',
          COrderID: options.orderid || '',
          ShopID: options.shopid || '',
        })
        if (this.data.transferType == 'store') {
          this.setData({
            pagetitle: '转库',
          })
        } else {
          this.setData({
            pagetitle: '寄送',
          })
        }
        this.getdata()
      }
      this.setData({
        headborder: headborderList,
      })
    },

    //从h5预览页过来时解析key获取参数
    getArguments(callback) {
      let fixdata = this.data.fixdata
      let url = `${api.ApiRootUrl_Shopping}CustomActivity/GetArguments?uniqueCode=${fixdata.UniqueCode}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: res => {
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              let result = res.d
              this.setData({
                h5choosedata: result,
              })
              console.log('h5choosedata', this.data.h5choosedata)
            } else {
              common.showToast(res?.e)
            }
            callback && callback()
          },
          errorCallback: err => {
            common.showToast(err?.e)
          },
        },
      )
    },
    //修改酒标以及寄语
    gocustommade() {
      let transcount = this.data.count
      let cellarID = this.data.cellarID || this.data.fixdata.cellid
      let ShopID = this.data.ShopID || this.data.fixdata.ShopID
      let COrderID = this.data.COrderID || this.data.fixdata.COrderID
      let AddrID = this.data.addrId || this.data.fixdata.AddrID
      let UniqueCode = this.data.fixdata?.UniqueCode
      let aurl = ''
      if (!common.isNullOrEmpty(this.data.fixdata)) {
        aurl = `&UniqueCode=${UniqueCode}&shopcartid=${cellarID}&ShopID=${ShopID}&AddrID=${AddrID}&COrderID=${COrderID}&transcount=${transcount}`
      } else {
        aurl = `&shopcartid=${cellarID}&ShopID=${ShopID}&AddrID=${AddrID}&COrderID=${COrderID}&transcount=${transcount}`
      }
      let url = `${this.domain}a/view/shopping/newpreview?fixtype=fixTransfer${aurl}&mallId=${getApp().globalData.mallId}&isauth=${
        common.isLogin() ? 'login' : 'none'
      }`
      common.goRoutePage(url)
    },
    getsotredata() {
      let url = `${api.ApiRootUrl_Shopping}CustomConfig/GetDepositConfig`
      common.invokeAPI(
        url,
        { MallID: getApp().globalData.mallId, ShopID: this.data.ShopID },
        {
          successCallback: res => {
            if (res?.d && res?.m == 1) {
              let result = res.d
              let yfontarr = ['ywj-kucang', 'ywj-jiaoc', 'ywj-dongcang', 'ywj-quanc']
              res.d.Items.forEach((item, index) => {
                item.Photo = common.formatImgUrl(item.Photo, 152, 152, 0, 100, 'jpg')
                item.AmountShow = common.numSeparateFormat(parseFloat(item.UnitFee).toFixed(2))
                if (item.UnitFee > 0) {
                  item.pshow = `¥${item.AmountShow}/年`
                } else {
                  item.pshow = '免费'
                }
                item.yfont = yfontarr[index % 4]
                if (item.UniqueID == this.data.detaildata.DUniqueID) {
                  item.nochoose = true
                }
              })
              this.setData({
                storeTypeData: result,
              })
            }
          },
        },
      )
    },
    newAddressData(newdata) {
      //表示地址选择的处理
      if (newdata.pageType == 1) {
        this.setData({
          ['invoiceData.AddrId']: newdata.addrId,
          addrId: newdata.addrId,
        })
        this.getdata()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    //获取数据_mid=' + getApp().globalData.mallId +
    getdata: function() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var typeurl = 'CustomCellar/GetCellarDetail'
      var url = api.ApiRootUrl_Shopping + typeurl + '?_mid=' + getApp().globalData.mallId
      let postdata = {
        ID: self.data.cellarID || self.data.fixdata?.cellid || '',
        ShopID: self.data.ShopID || self.data.fixdata?.ShopID || '',
        AddrID: self.data.addrId || self.data.fixdata?.AddrID || '',
        IsSend: self.data.IsSend,
      }
      //变更酒标寄语后回到当前页将获取到的定制信息传给接口获取变更后的数据
      if (!common.isNullOrEmpty(self.data.h5choosedata?.ActID)) {
        postdata.Customize = self.data.h5choosedata
        postdata.Customize.WishSubTitle = self.data.h5choosedata.WishContent
        postdata.Customize.TitleConfigID = self.data.h5choosedata.TitleID
        postdata.Customize.TemplateConfigID = self.data.h5choosedata.TitleTemplateID
      }
      common.invokeAPI(url, postdata, {
        successCallback: function(res) {
          //设置收货地址
          wx.hideLoading()
          if (res?.d) {
            var addid = common.isNullOrEmpty(res.d.UserAddressModel) ? '' : res.d.UserAddressModel.id
            var url =
              self.domain +
              'a/shopping/' +
              getApp().globalData.mallId +
              '/User/UserAddressList' +
              '?pageType=1&attrId=' +
              addid +
              '&callbackUrl=' +
              encodeURIComponent(self.pageUrl)
            self.setData({
              chooseAddressUrl: url,
            })
            if (!common.isNullOrEmpty(res.d.UserAddressModel)) {
              if (!common.isNullOrEmpty(res.d.UserAddressModel.mobile)) {
                res.d.UserAddressModel.mobile = common.mobileDimmed(res.d.UserAddressModel.mobile)
              }
              self.setData({
                addrId: res.d.UserAddressModel.id,
                ['invoiceData.AddrId']: res.d.UserAddressModel.id,
                userAddressBox: {
                  data: res.d.UserAddressModel,
                  ishow: true,
                  btndisable: '',
                },
              })
            } else {
              self.setData({
                addrId: '',
                ['invoiceData.AddrId']: '',
                userAddressBox: {
                  data: {},
                },
              })
            }
            self.setData({
              showaddress: true,
            })
            self.dealShop(res)
          }
        },
        errorCallback: function(err) {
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
                success: function(res) {
                  wx.navigateBack({})
                },
                fail: function(res) {},
                complete: function(res) {},
              })
            }
          } else {
            common.showToast(err?.e || '请求失败')
          }
        },
      })
    },
    dealShop(res) {
      let h5choosedata = this.data.h5choosedata
      let result = res.d.wineCellar
      result.MaxQuantity = result.Quantity
      result.Quantity = this.data.fixdata?.transcount > 0 ? this.data.fixdata.transcount : result.Quantity
      result.Photo = common.formatImgUrl(result.Photo.replace('//i1.mallcoo.cn', ''), 750, 750, 1, 100)
      result.WineTitlePreImg = result.WineTitlePreImg || h5choosedata?.TitleImg
      result.WinesContentPreImg = result.WinesContentPreImg || h5choosedata?.ContentImg
      result.desc = `${result.PropertyValueName1} | ${result.PropertyValueName2} | ${result.WineLabel}`
      let serfee = result.ServiceFee * result.Quantity
      serfee = '0.00' // parseFloat(serfee).toFixed(2)
      result.serverAllFeeShow = common.numSeparateFormat(serfee)
      result.serverAllFeeORGShow = common.numSeparateFormat(serfee)
      result.serverAllFeePRO = 0.0
      result.serverShowSplit = common.numSeparateFormat(serfee).split('.')
      result.orgserfee = serfee

      //定制信息
      let savedata = {
        ActID: result.ID,
        ProductID: result?.ProductID,
        Property1ValueID: result?.Property1ValueID,
        Property2ValueID: result?.Property2ValueID,
        WineLabelId: result?.WineLabelId,
        WineLabelBackId: result.WineLabelBackId,
        WishTitle: result.WishTitle,
        WTFont: result.WTFont,
        WishContent: result.WishSubTitle,
        WCFont: result.WCFont,
        WCFontSize: result.WCFontSize,
        WCTextAlign: result.WCTextAlign,
        WCVerticalAlign: result.WCVerticalAlign,
        Price: result.SalePrice,
        TitleImg: result.TitleImg,
        ContentImg: result.ContentImg,
        Year: result.year,
        TitleID: result?.TitleID || '0',
        TitleTemplateID: result?.TitleTemplateID || '0',
      }
      this.setData({
        detaildata: result,
        fixdataold: {
          ...savedata,
          ShopID: result?.ShopID,
          cellid: this.data.cellarID,
          AddrID: this.data.addrId,
          COrderID: this.data.COrderID,
          transcount: result.Quantity,
        },
      })
      if (this.data.transferType == 'store') {
        this.getsotredata() //获取储存方式
      }
    },

    //订单提交
    async submitOrder(e) {
      var self = this
      if (self.data.submitOrderFlag) {
        common.showToast('请勿重复提交订单')
        return
      }
      let postData = {
        COrderID: self.data.COrderID,
        CellarID: self.data.cellarID,
        Quantity: self.data.count,
      }
      let h5choosedata = self.data.h5choosedata
      let url = `${api.ApiRootUrl_Shopping}CustomCellar/CellarDelivery?_mid=${getApp().globalData.mallId}`
      if (self.data.transferType == 'transfer') {
        if (common.isNullOrEmpty(self.data.addrId)) {
          common.showToast('请先选择收货地址')
          return
        }
        postData.AddrID = self.data.addrId || ''
        if (!common.isNullOrEmpty(h5choosedata?.Year)) {
          h5choosedata.TemplateConfigID = h5choosedata.TitleTemplateID
          postData = {
            ...h5choosedata,
            Quantity: self.data.count,
            ShopID: self.data.fixdata.ShopID,
            CellarID: self.data.fixdata.cellid,
            AddrID: self.data.fixdata.AddrID,
            COrderID: self.data.fixdata.COrderID,
            transcount: self.data.fixdata.transcount,
          }
        } else {
          postData = { ...postData, ...self.data.fixdataold }
        }
      } else {
        let applyId = await this.requestSubscribeMessageByMsgkey(4003)
        url = `${api.ApiRootUrl_Shopping}CustomCellar/CellarChange?_mid=${getApp().globalData.mallId}`
        let storedata = self.data.storeTypeData.Items
        if (self.data.currentStoreIndex < 0) {
          common.showToast('请先选择储存方式')
          return
        }
        postData.DepositUniqueID = storedata[self.data.currentStoreIndex].UniqueID
        postData.msgAuthApplyId = applyId
      }

      //提交 _mid=' + getApp().globalData.mallId +
      self.setData({
        submitDialogData: {
          postData: postData,
          url: url,
        },
      })
      //需要提示
      if (self.data.detaildata.FreeTips && self.data.transferType === 'store') {
        self.setData({
          isShowConfirmAlert: true,
        })
      } else {
        this.handlePostURL()
      }
    },
    handlePostURL() {
      let self = this
      wx.showLoading({
        title: '提交中',
        mask: true,
      })
      self.setData({
        submitOrderFlag: true,
      })
      common.invokeAPI(this.data.submitDialogData.url, this.data.submitDialogData.postData, {
        successCallback: function(res) {
          wx.hideLoading()
          self.setData({
            submitOrderFlag: false,
          })
          if (res?.m == 1) {
            if (res?.d?.Price > 0) {
              self.setData({
                paydata: res.d,
              })
              self.goPay(res)
            } else {
              let url = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/bodega/index`
              common.goRoutePage(url, 'redirectTo')
            }
          } else {
            common.showToast(res?.e || '请求失败')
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
    handleConfirmBtn() {
      this.setData({
        isShowConfirmAlert: false,
      })
      this.handlePostURL()
    },
    handleCloaseConfirm() {
      this.setData({
        isShowConfirmAlert: false,
      })
    },
    //跳转支付
    goPay: function(res) {
      var self = this
      self.popPay.accquireOrderInfo(res.d.PayOrderId)
      self.setData({
        isShow: true,
      })
    },
    //
    //支付取消
    closepayToast() {
      this.setData({
        isShow: false,
      })
      let url = `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/bodega/index`
      common.goRoutePage(url, 'redirectTo')
    },
    callbackA(e) {
      if (e?.detail?.count > 0) {
        let sellnum = parseInt(e.detail.count)
        this.setData({
          count: sellnum,
        })
        if (this.data.transferType == 'store' && this.data.currentStoreIndex > -1 && !!this.data.detaildata && !!this.data.storeTypeData?.Items) {
          let sedata = this.data.storeTypeData.Items[this.data.currentStoreIndex].UnitFee
          let orserverfee = parseFloat(this.data.detaildata.ServiceFee)
          let cha = sedata - orserverfee
          let serverfee = cha > 0 ? cha * sellnum : 0.0
          let subfee = parseFloat(serverfee).toFixed(2)
          let serverAllFeeORGShow = parseFloat(sedata * sellnum).toFixed(2) //选中的储存服务费
          let serverAllFeePRO = parseFloat(parseFloat(sedata * sellnum) - parseFloat(serverfee)).toFixed(2)
          this.setData({
            ['detaildata.serverAllFeeShow']: common.numSeparateFormat(subfee),
            ['detaildata.serverShowSplit']: common.numSeparateFormat(subfee).split('.'),
            ['detaildata.serverAllFeePRO']: serverAllFeePRO,
            ['detaildata.serverAllFeeORGShow']: common.numSeparateFormat(serverAllFeeORGShow),
          })
        }
      }
    },

    //预览弹框
    reviewClick(e) {
      const url = e.currentTarget.dataset.url
      const type = e.currentTarget.dataset.type
      this.setData({
        reviewpics: url,
        isShowPreview: true,
        reviewtype: type,
      })
    },

    //阻止冒泡
    catchtapfuc() {},
  }),
)

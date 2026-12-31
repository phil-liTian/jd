// views/shopping/components/mc-invoice/mc-invoice.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShowInvoiceN: {
      type: Boolean,
      value: false,
      observer: function (val) {
        this.setData({
          isShowInvoice: val,
        })
        if (val) {
          this.setData({
            chooseAddressUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList?type=1&attrId=$0&pageType=1`,
          })
          this.getInvoiceData()
        }
      },
    },
    showInvoicedata: {
      type: Object,
      observer: function (val) {
        this.setData({
          invoiceData: { ...this.data.invoiceData, ...val },
        })
      },
    },
    orderid: {
      type: [String, Number],
      observer: function (val) { },
    },
    BCOrderTradeId: {
      type: [String, Number],
      observer: function (val) { },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    invoiceData: {},
    switchStatus: false,
    btndisable: '',
    saveBtnclick: false,
    invoiceContentHeight: 300,
    hiddenDetail: true,
    iscompany: true,
    chooseAddressUrl: '',
    iscustom: true, //新增普票于专票区分
    iscollapse: true,//是否折叠默认折叠
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //内容折叠
    taptoggle () {
      this.setData({
        iscollapse: !this.data.iscollapse
      })
    },
    gotoAddressPage () {
      common.goRoutePage(this.data.chooseAddressUrl)
    },
    toggleDetail () {
      this.setData({
        hiddenDetail: !this.data.hiddenDetail,
      })
    },
    handleInvoiceTypeBtn (e) {
      let btntype = e.currentTarget.dataset.type
      if (btntype === 'nocustome' && !this.data.invoiceData?.invoiceConfig?.SupportVATInvoice) {
        common.showToast(this.data.invoiceData?.invoiceConfig?.VATInvoiceTips)
        return
      }
      this.setData({
        iscustom: btntype == 'custome',
      })

      this.checkBtn()
    },
    handlebtntype (e) {
      let btntype = e.currentTarget.dataset.type
      this.data.invoiceData.TitleType = btntype == 'company' ? 2 : 1
      this.setData({
        iscompany: btntype == 'company',
        invoiceData: this.data.invoiceData,
      })
      this.checkBtn()
    },
    inputname: function (e) {
      let self = this
      var value = e.detail.value
      let type = e.currentTarget.dataset.type
      self.data.invoiceData[`${type}`] = value
      self.checkBtn()
    },
    switchChange () {
      let self = this
      self.setData({
        switchStatus: !self.data.switchStatus,
      })
      this.triggerEvent('handleswitchbtn', self.data.switchStatus)

      if (!self.data.switchStatus) {
        this.setData({
          invoiceContentHeight: 300,
        })
      } else {
        this.handleInvoiceHeight()
      }
    },
    closenorm () {
      this.triggerEvent('invoicepopClose')
    },
    //获取微信发票信息
    goWXInvoiceCenter () {
      let self = this
      wx.chooseInvoiceTitle({
        success: result => {
          if (!!result) {
            self.data.invoiceData.TaxNO = result.taxNumber
            self.data.invoiceData.Title = result.title
            self.data.invoiceData.CompanyAddress = result.companyAddress
            self.data.invoiceData.CompanyMobile = result.telephone
            self.data.invoiceData.CompanyBank = result.bankName
            self.data.invoiceData.BackAccount = result.bankAccount
            self.setData({
              invoiceData: self.data.invoiceData,
            })
            self.setData({
              iscompany: result.type == 0,
              ['invoiceData.TitleType']: result.type == 0 ? 2 : 1,
            })
            self.checkBtn()
          }
        },
        fail: res => { },
      })
    },

    checkBtn: function () {
      let self = this
      if (
        common.isNullOrEmpty(self.data.invoiceData.Title) ||
        (this.data.iscustom && this.data.iscompany && common.isNullOrEmpty(this.data.invoiceData.TaxNO)) ||
        (!this.data.iscustom &&
          (common.isNullOrEmpty(this.data.invoiceData.TaxNO) ||
            common.isNullOrEmpty(this.data.invoiceData.CompanyAddress) ||
            common.isNullOrEmpty(this.data.invoiceData.CompanyMobile) ||
            common.isNullOrEmpty(this.data.invoiceData.CompanyBank) ||
            common.isNullOrEmpty(this.data.invoiceData.BackAccount)))
      ) {
        self.setData({
          btndisable: 'disabled',
          saveBtnclick: false,
        })
      } else {
        self.setData({
          btndisable: '',
        })
      }
    },
    getInvoiceData () {
      let self = this
      let postData = {
        MallID: getApp().globalData.mallId,
        InvoiceOrderNo: self.data.orderdetail.invoiceNo,
      }
      common.invokeAPI(
        api.ApiRootUrl_Invoicecenter + 'InvoiceOrder/QueryInvoiceOrder',
        postData,
        {
          successCallback: res => {
            if (!!res && !!res.d) {
              self.setData({
                invoiceData: { ...res.d, invoiceConfig: self.data.invoiceData.invoiceConfig },
                chooseAddressUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList?type=1&attrId=${res.d.AddrId
                  }&pageType=1`,
              })
            }
            self.checkBtn()
          },
        },
      )
    },

    saveInvoiceClick () {
      let self = this
      if (self.data.btndisable != '') {
        return
      }
      self.setData({
        saveBtnclick: true,
      })

      let indata = self.data.invoiceData
      indata.TitleType = self.data.iscompany ? 2 : 1
      indata.orderid = self.data.orderid
      indata.BCOrderTradeId = self.data.BCOrderTradeId
      indata.InvoiceType = self.data.iscustom ? 1 : 2
      if (common.isNullOrEmpty(indata.Title)) {
        common.showToast('抬头不能为空')
        return
      }
      if (this.data.iscompany && common.isNullOrEmpty(indata.TaxNO)) {
        common.showToast('税号不能为空')
        return
      }
      if (!common.isNullOrEmpty(indata.Email) && !common.isEmail(indata.Email)) {
        common.showToast('邮箱填写错误，请重新填写')
        return
      }
      let url = `${api.ApiRootUrl_Invoicecenter}InvoiceOrder/OpenInvoice?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, indata, {
        successCallback: function (res) {
          self.closenorm()
          if (res.d.bizCode == 1) {
            common.showToast('保存成功')
            self.triggerEvent('invoiceID', res.d.ID)
          } else {
            common.showToast('保存失败')
          }
        },
        errorCallback (err) {
          common.showToast(err.e)
        },
      })
    },
    handleInvoiceHeight () {
      let self = this
      wx.createSelectorQuery()
        .in(self)
        .select('#invoicePop')
        .boundingClientRect(rect => {
          wx.createSelectorQuery()
            .in(self)
            .select('#invoiceBtm')
            .boundingClientRect(rect1 => {
              setTimeout(() => {
                self.setData({
                  invoiceContentHeight: parseInt(rect?.height - rect1?.height) - 130,
                })
              }, 500)
            })
            .exec()
        })
        .exec()
    },
  },
})

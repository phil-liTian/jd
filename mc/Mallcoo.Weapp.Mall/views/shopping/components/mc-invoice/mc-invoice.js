// views/shopping/components/mc-invoice/mc-invoice.js
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShowInvoiceN: {
      type: Boolean,
      value: false,
      observer: function(val) {
        if (!val) {
          this.setData({
            isShowInvoice: false,
          })
          return
        }
        this.setData({
          isShowInvoice: false,
          chooseAddressUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList?type=1&attrId=$0&pageType=1`,
        })
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
        this.getInvoiceData({
          success: () => {
            this.setData(
              {
                isShowInvoice: true,
              },
              () => {
                wx.nextTick(() => {
                  if (this.data.invoiceData?.isAgain) {
                    this.handleScrollHeight()
                  }
                })
              }
            )
          },
          complete: () => {
            wx.hideLoading()
          },
        })
      },
    },
    showInvoicedata: {
      type: Object,
      observer: function(val) {
        this.setData({
          invoiceData: { ...this.data.invoiceData, ...val },
        })
      },
    },
    orderid: {
      type: [String, Number],
      observer: function(val) {},
    },
    BCOrderTradeId: {
      type: [String, Number],
      observer: function(val) {},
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
    iscompany: false,
    chooseAddressUrl: '',
    iscustom: true, //新增普票于专票区分
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoAddressPage() {
      common.goRoutePage(this.data.chooseAddressUrl)
    },
    toggleDetail() {
      this.setData({
        hiddenDetail: !this.data.hiddenDetail,
      })
    },
    handleInvoiceTypeBtn(e) {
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
    handlebtntype(e) {
      let btntype = e.currentTarget.dataset.type
      this.data.invoiceData.TitleType = btntype == 'company' ? 2 : 1
      this.setData({
        iscompany: btntype == 'company',
        invoiceData: this.data.invoiceData,
      })
      this.checkBtn()
    },
    inputname: function(e) {
      let self = this
      var value = e.detail.value
      let type = e.currentTarget.dataset.type
      self.data.invoiceData[`${type}`] = value
      self.checkBtn()
    },
    switchChange() {
      let self = this
      self.setData({
        switchStatus: !self.data.switchStatus,
      })
      this.triggerEvent('handleswitchbtn', self.data.switchStatus)
      this.handleScrollHeight()
    },
    handleScrollHeight() {
      if (!this.data.switchStatus) {
        this.setData({
          invoiceContentHeight: 300,
        })
      } else {
        this.handleInvoiceHeight()
      }
    },
    closenorm() {
      this.triggerEvent('invoicepopClose')
    },
    //获取微信发票信息
    goWXInvoiceCenter() {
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
        fail: res => {
          if(res.errMsg?.indexOf('not supported')>-1){
            common.showToast('当前系统暂不支持')
          }
        },
      })
    },

    checkBtn: function() {
      let self = this
      const data = self.data
      const isPersonal = data.iscustom && !data.iscompany
      let disable = false
      // 所有类型邮箱必填且需校验格式
      if (common.isNullOrEmpty(data.invoiceData.Email) || !common.isEmail(data.invoiceData.Email)) {
        disable = true
      }
      if (isPersonal) {
        // 个人电子发票：邮箱必填且需校验格式（已在上面的通用校验中处理）
      } else if (data.iscustom && data.iscompany) {
        // 企业电子发票：抬头和税号必填
        if (common.isNullOrEmpty(data.invoiceData.Title) || common.isNullOrEmpty(data.invoiceData.TaxNO)) {
          disable = true
        }
      } else if (!data.iscustom) {
        // 增值税专用发票：抬头、税号及开户信息五要素必填
        if (
          common.isNullOrEmpty(data.invoiceData.Title) ||
          common.isNullOrEmpty(data.invoiceData.TaxNO) ||
          common.isNullOrEmpty(data.invoiceData.CompanyAddress) ||
          common.isNullOrEmpty(data.invoiceData.CompanyMobile) ||
          common.isNullOrEmpty(data.invoiceData.CompanyBank) ||
          common.isNullOrEmpty(data.invoiceData.BackAccount)
        ) {
          disable = true
        }
      }
      if (disable) {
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
    getInvoiceData(option = {}) {
      let self = this
      let url = `${api.ApiRootUrl_Shopping}UserInfo/GetUserInvoice?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: res => {
            if (!!res && !!res.d) {
              self.setData({
                switchStatus: self.data.invoiceData.isAgain,
                iscustom: res.d.InvoiceType == 1,
                iscompany: res.d.TitleType == 2,
                invoiceData: { ...res.d, invoiceConfig: self.data.invoiceData.invoiceConfig },
                chooseAddressUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/User/UserAddressList?type=1&attrId=${
                  res.d.AddrId
                }&pageType=1`,
              })
            }
            self.checkBtn()
            if (typeof option.success === 'function') {
              option.success(res)
            }
          },
          errorCallback: err => {
            if (typeof option.error === 'function') {
              option.error(err)
            }
          },
          completeCallback: () => {
            if (typeof option.complete === 'function') {
              option.complete()
            }
          },
        }
      )
    },
    saveInvoiceClick() {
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
      const isPersonal = this.data.iscustom && !this.data.iscompany
      if (!isPersonal && common.isNullOrEmpty(indata.Title)) {
        common.showToast('抬头不能为空')
        return
      }
      if (this.data.iscompany && common.isNullOrEmpty(indata.TaxNO)) {
        common.showToast('税号不能为空')
        return
      }
      // 所有类型邮箱必填且需校验格式
      if (common.isNullOrEmpty(indata.Email)) {
        common.showToast('邮箱不能为空')
        return
      }
      if (!common.isEmail(indata.Email)) {
        common.showToast('邮箱填写错误，请重新填写')
        return
      }
      // if (common.isNullOrEmpty(indata.CompanyMobile)) {
      //   common.showToast('电话填写错误，请重新填写')
      //   return
      // }
      let url = `${api.ApiRootUrl_Shopping}UserInfo/SaveInvoice?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, indata, {
        successCallback: function(res) {
          self.closenorm()
          if (res.m == 1) {
            common.showToast('保存成功')
            self.triggerEvent('invoiceID', res.d.ID)
          } else {
            common.showToast('保存失败')
          }
        },
        errorCallback(err) {
          common.showToast(err.e)
        },
      })
    },
    handleInvoiceHeight() {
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

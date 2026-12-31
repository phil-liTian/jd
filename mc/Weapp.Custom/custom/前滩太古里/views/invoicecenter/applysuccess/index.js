// views/applysuccess/index.js
let $SiteDomain = ''

let $mid = ''

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
import {getMallExtentionConfig} from '../../../extra/apis/common'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderNo: '',
      wxAuthUrl: '',
      statusText: '已提交开票申请',
      isCustomSlot: true,
      hiddenPop: true,
      wxDisabled: true,
      emailDisabled: true,
      emailAddress: '',
      authurl: '',
      appid: '',
      isIphoneX: getApp().globalData.isIphoneX || false,
      headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      backurl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      $SiteDomain = `${this.domain}a/invoicecenter/`

      $mid = getApp().globalData.mallId
      this.data.orderNo = this.options.orderno
      // if (common.isNullOrEmpty(this.options.isback)) {
      //   this.getWxAuthUrl();
      // }
      this.setData({
        backurl: `${this.domain}a/invoicecenter/${$mid}/invoice/list`,
      })
      this.getConfig()

    },
    getConfig () {
      getMallExtentionConfig({
        ConfigKey: 'invoiceResultText',
      }).then(res => {
        if(res.d) {
          this.setData({
            invoiceResultText: res.d.ConfigValue,
          })
        }
      })

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },


    stopPageScroll () {
      return
    },

    getWxAuthUrl () {
      let postData = {
        MallID: $mid,
        ReturnUrl: `${this.pageUrl}&isback = 1`,
        InvoiceOrderNo: this.data.orderNo,
        Source: 'wxa',
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(`${api.ApiRootUrl_Invoicecenter}Weixin/GetWxAuthUrl`, postData, {
        successCallback: res => {
          wx.hideLoading()
          // this.setData({
          // 	hiddenPop: false,
          // })
          if (res == null || res.d == null) return
          var urlstring = res.d
          var parametsArr = urlstring.split('@')
          this.setData({
            appid: parametsArr[0],
            authurl: parametsArr[1],
            wxDisabled: false,

          })
        },
        errorCallback: res => {
          wx.hideLoading()
          // this.setData({
          // 	hiddenPop: false,
          // })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    inputCallBack (e) {

      let inputName = e.detail.inputName

      this.setData({
        [inputName]: e.detail.value,
      })

      if (!common.isNullOrEmpty(e.detail.value) && common.isEmail(e.detail.value)) {
        this.setData({
          emailDisabled: false,
        })
      } else {
        this.setData({
          emailDisabled: true,
        })
      }
    },

    addToWxCardBg () {
      let self = this
      if (this.data.wxDisabled) return
      wx.navigateToMiniProgram({
        appId: this.data.appid,
        path: this.data.authurl.replace('undefined', ''),
        success (res) {
          self.closeSendPop()

        }, fail (error) {
          console.log(error)
        },
      })
      // common.goRoutePage(this.data.wxAuthUrl)
    },

    sendEmail () {
      let self = this
      if (this.data.emailDisabled) return

      var postData = {
        MallID: $mid,
        InvoiceOrderNo: this.data.orderNo,
        Email: this.data.emailAddress,
      }

      common.invokeAPI(
        `${api.ApiRootUrl_Invoicecenter}InvoiceOrder/SendInvoiceEmail`,
        postData,
        {
          successCallback: res => {
            self.closeSendPop()
          },
          errorCallback: res => {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        }
      )
    },

    finishSend () {
      if (!common.isNullOrEmpty(this.options.callbackurl)) {
        common.goRoutePage(this.options.callbackurl)
      } else {
        wx.navigateBack({
          delta: 2,
        })
      }
    },

    closeSendPop () {
      this.setData({
        hiddenPop: true,
        emailAddress: '',
        emailDisabled: true,
      })
    },
  })
)

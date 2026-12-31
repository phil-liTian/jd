const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    data: {
      txtInput: '',
      isShowComfirm: false,
      isCanExchange: false,
      isExchanging: false,
      redeemRes: {},
      code: '',
    },

    onReady: function() {},
    onShow: function() {},
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    onShow: function() {
      if(this.data.isExchanging) {
        wx.hideLoading()
        this.setData({
          isExchanging: false
        })
      }
    },
    onHide: function() {},
    onLoad: function(options) {
      this.setData({
        code: options.code ? options.code : ''
      })
      if(!common.isNullOrEmpty(this.data.code)) {
        this.setData({
          txtInput: this.data.code,
          isCanExchange: true
        })
      }
      this.getConfig()
    },

    getConfig: function() {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        api.ApiRootUrl_Gift + 'RedeemCode/GetRedeemCodeConfig',
        {
          mid: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            var data = res.d
            if (data.Photo) {
              data.Photo = common.formatImgUrl(data.Photo, 750, 440, 1, 80, 'jpg')
            }
            self.setData({
              config: data,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            common.showToast(res.e)
          },
        }
      )
    },

    // 键盘输入触发
    bindinput: function(event) {
      let txtInput = event.detail.value
      let isCanExchange = txtInput.length > 0 ? true : false
      this.setData({
        txtInput: txtInput,
        isCanExchange: isCanExchange,
      })
    },
    clear: function() {
      this.setData({
        txtInput: '',
        isCanExchange: false,
      })
    },
    closepop: function() {
      this.setData({
        isShowComfirm: false,
      })
    },
    exchange: function() {
      if (!this.data.isCanExchange) {
        return
      }
      let self = this
      wx.showLoading({
        title: '验证中，请稍后',
      })
      this.setData({
        isExchanging: true
      })
      common.invokeAPI(
        api.ApiRootUrl_Gift + 'RedeemCode/DoRedeem',
        {
          mid: getApp().globalData.mallId,
          c: this.data.txtInput,
          oid: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) ? common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) : common.getCookie(siteCommon.Cookie_WxOpenIDName) ? common.getCookie(siteCommon.Cookie_WxOpenIDName) : '',
          _s: 9
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1) {
              self.setData({
                isShowComfirm: true,
                redeemRes: res.d,
                txtInput: '',
                isCanExchange: false,
              })
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            self.setData({
              txtInput: '',
              isCanExchange: false,
            })
            common.showToast(res.e)
          },
          tokenInvalid:function(){
            //doNoting
            wx.hideLoading()
            let url = this.pageUrl
            const reg = RegExp(/\?/)
            url += reg.test(url) == -1 ? '&code=' + self.data.txtInput : '?code=' + self.data.txtInput
            console.log(url)
            common.goAuthPage(url);
          }
        }
      )
    },
    confirm: function() {
      if (this.data.redeemRes && this.data.redeemRes.PageUrl) {
        common.goRoutePage(this.data.redeemRes.PageUrl)
      }
    },
    history: function() {
      common.goRoutePage(`${this.domain}a/gift/${getApp().globalData.mallId}/RedeemCode/list`)
    },
    onShareAppMessage: function() {},
  })
)

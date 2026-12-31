const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const getInstance = require('../../extra/extraUtils/index.js').default

Page(
  master.build({

    data: {
      ...(function () {
        const {mallId} = getApp().globalData
        return {
          mallId,
        }
      }()),
      code: '',
      showPrivatement: false,
      agreeDetail: '',
      portalAgrees: [],
      readed: false,
    },
    onReady () {
      this.toast = this.selectComponent('#toast')
    },
    onLoad: function () {
      this._getPortalAgree()
    },
    onShow: function (options) {
      console.log('show options', this.options)
      console.log('this', this.pageUrl)
      const authPortal = wx.getStorageSync('authPortal')
      if (authPortal) {
        wx.removeStorageSync('authPortal')
        const homePageUrl = getApp().globalData.homePageUrl
        common.goRoutePage(homePageUrl, 'reLaunch')
      }
      const serviceCode = wx.getStorageSync('serviceCode')
      if (serviceCode) {
        console.log('show serviceCode', serviceCode)
        if (common.isLogin()) {
          var postData = {
            MallId: getApp().globalData.mallId,
          }
          common.invokeAPI(`${this.domain}api/user/user/GetUserAndMallCard`, postData, {
            successCallback: res => {
              const PhoneNumber = common.getCookie(siteCommon.Cookie_Mobile)
              if (res.d.CardNo) {
                const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
                this._authPortal(wxMNPOpenID, PhoneNumber, serviceCode, 1)
                wx.removeStorageSync('serviceCode')
              }
            },
          })
        }
      }

      if (options && options._wxOpenID) {
        // 如有openid，则调用login，生成用户
        // wx.getStorageSync('_wx_openid', options._wxOpenID);
      }
    },
    showPrivate (e) {
      const detail = e.currentTarget.dataset.detail
      this.setData({
        showPrivatement: true,
        agreeDetail: detail,
      })
    },
    closePopup () {
      this.setData({
        showPrivatement: false,
      })
    },
    async _getPortalAgree () {
      const {mallId} = getApp().globalData

      const postData1 = {
        mallid: getApp().globalData.mallId,
        id: mallId === 10435 ? 13978 : 11219,
      }

      const postData3 = {
        mallid: getApp().globalData.mallId,
        id: mallId === 10435 ?11220:  18168,
      }
      const agree1 = await common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, postData1)
      const agree3 = await common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, postData3)

      const portalAgrees = [agree1, agree3]
      this.setData({
        portalAgrees,
      })
    },
    getPhoneCode: function () {
      var self = this
      common.getcode(function (code) {
        self.setData({
          code: code,
        })
      })
    },
    _readAgree () {
      const readed = this.data.readed
      this.setData({
        readed: !readed,
      })
    },
    loginTap () {
      const readed = this.data.readed
      if (!readed) {
        common.showToast('请先勾选并同意相关协议')

        return
      }
    },
    _getPhoneNumber (e) {
      let that = this
      var pnEvent = e.detail
      if (pnEvent.errMsg.indexOf('ok') > 0) {
        common.getcode(function (code) {
          const param = {
            MallID: getApp().globalData.mallId,
            Code: code,
            AppID: getApp().globalData.appId,
            EncryptedData: pnEvent.encryptedData,
            Iv: pnEvent.iv,
          }
          common.invokeAPI(`${getApp().globalData.domain}api/user/Wechat/DecryptedMobile`, param, {
            successCallback: res => {
              const PhoneNumber = res.d.PhoneNumber
              const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
              const serviceCode = that.options.URL_TOKEN || ''
              that._authPortal(wxMNPOpenID, PhoneNumber, serviceCode)
            },
          })
        })
      }
    },
    _authPortal (wxMNPOpenID, PhoneNumber, serviceCode, userRole = 0) {
      console.log('认证页portal认证参数', `手机号：${PhoneNumber}serviceCode：`, serviceCode)

      getInstance({
        openId: wxMNPOpenID,
        userId: PhoneNumber,
        token: '123456',
        serviceCode: serviceCode,
      })
        .then(secureNetwork => {
          console.log('secureNetwork', secureNetwork)
          const option = { userRole }
          secureNetwork
            .auth(option)
            .then(ret => {
              console.log('认证页面ret是否认证成功', ret)
              if (ret.status) {
                const homePageUrl = getApp().globalData.homePageUrl
                common.goRoutePage(homePageUrl, 'reLaunch')
              }
            })
            .catch(e => {
              console.log('secureNetwork err', e)
              if (e.code === 50013) {
                common.showToast('请在设置中允许微信访问-本地网络', 'none', 4000)
              } else {
                this.toast.showToast(`${e.message}`)
                // this.toast.showToast(`请先使用该终端连接LIVATWH-FREE，并完成认证后再进行扫码`)
              }
            })
        })
        .catch(err => {
          console.log('getInstance err', err)
          // this.toast.showToast(`请先使用该终端连接LIVATWH-FREE，并完成认证后再进行扫码`)

          this.toast.showToast(`${err.message}`)
        })
    },
    goRegi () {
      let self = this
      const readed = this.data.readed
      if (!readed) {
        common.showToast('请先勾选并同意相关协议')
        return
      }
      const isLogin = common.isLogin()
      if (isLogin) {
        const userMobile = common.getCookie(siteCommon.Cookie_Mobile)
        const serviceCode = self.options.URL_TOKEN
        if (serviceCode) {
          const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          self._authPortal(wxMNPOpenID, userMobile, serviceCode, 1)
        }
      } else {
        console.log('未登录')
        if (self.options.URL_TOKEN) {
          const URL_TOKEN = self.options.URL_TOKEN
          wx.setStorageSync('serviceCode', URL_TOKEN)
        }
        common.goAuthPage(this.pageUrl)
      }
      // let backUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/portal?URL_TOKEN=${self.options.URL_TOKEN}`
      // let urlnew = `${getApp().globalData.authPageRoute}?${self._formatParams()}`
      // var getOpenIDUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/MP/AcceptWeiXinOpenID?'
      // getOpenIDUrl += 'callbackUrl=' + encodeURIComponent(urlnew)
      // getOpenIDUrl += '&redirectUrl=' + encodeURIComponent(backUrl)
      // common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
    },
  })
)

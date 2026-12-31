import getDoubleMemberUrl from '../../extra/extraUtils/getDoubleMemberUrl'
import {isDoubleMember} from '../../extra/apis/user/index'
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const {getModulesByName} = require('../../extra/apis/common')
import parseTemplate from '../../extra/extraUtils/parseTemplate'
import getInstance from './sdk/getInstance'

export default function () { 
  return master.build({
    data: {

      ...(function () {
        const {mallId, statusBarHeight} = getApp().globalData
        return {
          navigationBarHeight: statusBarHeight + 44,
          mallId,
        }
      }()),
      code: '',
      showPrivatement: false,
      agreeDetail: '',
      portalAgrees: [],
      readed: false,
      showDoubleMember: false,
    },
    onReady () {
      this.toast = this.selectComponent('#toast')
    },
    onLoad: function () {
      this._getPortalAgree()
    },
    onShow () {
      if (this.options.authPortal) {
        this.successHandler()
      }
    // const serviceCode = wx.getStorageSync('serviceCode')
    // if (serviceCode) {
    //   console.log('show serviceCode', serviceCode)
    //   if (common.isLogin()) {
    //     var postData = {
    //       MallId: getApp().globalData.mallId,
    //     }
    //     common.invokeAPI(`${this.domain}api/user/user/GetUserAndMallCard`, postData, {
    //       successCallback: res => {
    //         const PhoneNumber = common.getCookie(siteCommon.Cookie_Mobile)
    //         if (res.d.CardNo) {
    //           const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    //           this._authPortal(wxMNPOpenID, PhoneNumber, serviceCode, 1)
    //           wx.removeStorageSync('serviceCode')
    //         }else{
    //           common.showToast('您的会员状态异常，请联系客服台')
    //         }
    //       },
    //       errorCallback () {
    //         common.showToast('您的会员状态异常，请联系客服台')
    //       },
    //     })
    //   }
    // }
    //
    // if (options && options._wxOpenID) {
    //   // 如有openid，则调用login，生成用户
    //   // wx.getStorageSync('_wx_openid', options._wxOpenID);
    // }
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
      /* 隐私条款 */
      const article1 = {
        10435:13978,
        10553: 11219,
        12720: 22205,
      }
      /* 上网协议 */
      const article3 = {
        10435: 11220,
        10553: 18168,
        12720: 22204,
      }
      try {
        const res = await getModulesByName({
          templateName: 'portal设置',
        })
        if(res.bizCode === 1) {
          const articleList = res.data?.find(n => n.name === '协议')?.elementList || []
          article1[mallId] = article1[mallId] || parseTemplate(articleList?.find(n => n.name === '隐私条款'), ['id'])?.id
          article3[mallId] = article3[mallId] || parseTemplate(articleList?.find(n => n.name === '上网协议'), ['id'])?.id

          const photoList = res.data?.find(n => n.name === '图片')?.elementList || []
          const textImage =  parseTemplate(photoList?.find(n => n.name === '文字图片'), ['photo'])?.photo
          this.setData({
            textImage: common.formatImgUrl(textImage, null, null, 1, 100, '_raw'),
          })
        }
      }catch(e){
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
      }
      const agree1 = await common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, {
        mallid: mallId,
        id: article1[mallId],
      })
      const agree3 = await common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`,  {
        mallid: mallId,
        id: article3[mallId],
      })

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
    cancelHandler () {
      this.setData({
        showDoubleMember: false,
      })
      const homePageUrl = getApp().globalData.homePageUrl
      common.goRoutePage(homePageUrl, 'reLaunch')
    },
    confirmHandler () {
      this.setData({
        showDoubleMember: false,
      })
      const homePageUrl = getApp().globalData.homePageUrl
      const doubleMemberUrl = getDoubleMemberUrl({
        callbackUrl: homePageUrl,
        appName: 'Portal',
      })
      common.goRoutePage(doubleMemberUrl)
    },
    successHandler () {
      if(!common.isLogin()) {
        this.setData({
          showDoubleMember: true,
        })
      }else {
        isDoubleMember().then(res => {
          const ismember = res.d
          if(ismember) {
            const homePageUrl = getApp().globalData.homePageUrl
            setTimeout(() => {
              common.showToast('上网成功')
            }, 500)
            setTimeout(() => {
              common.goRoutePage(homePageUrl, 'reLaunch')
            }, 3000)
          }else {
            this.setData({
              showDoubleMember: true,
            })
          }
        }).catch(() => {
          this.setData({
            showDoubleMember: true,
          })
        })
      }
      wx.removeStorageSync('authPortal')

    },
    _authPortal (wxMNPOpenID, PhoneNumber, serviceCode, userRole = 0) {
    // const {mallId} = getApp().globalData
      getInstance({
        openId: wxMNPOpenID,
        userId: PhoneNumber,
        token: '123456',
        serviceCode: serviceCode,
      })
        .then(secureNetwork => {
          const option = { userRole }
          secureNetwork
            .auth(option)
            .then(ret => {
              if (ret.status) {
                this.successHandler()
              }
            })
            .catch(e => {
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
      // eslint-disable-next-line @typescript-eslint/no-this-alias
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
        if (self.options.URL_TOKEN) {
          const URL_TOKEN = self.options.URL_TOKEN
          wx.setStorageSync('serviceCode', URL_TOKEN)
        }
        const {domain, mallId} =getApp().globalData
        common.goAuthPage(`${domain}a/custom/${mallId}/hj/portal?${common.objToQueryString(this.options)}`)
      }
    },
  })
}
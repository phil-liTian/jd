// pages/privacy/privacy.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const changeMall = require('../../utils/app/changeMall.js')
import privacyConfig from '../../utils/app/privacyAgreement.js'

Page(
  master.build({
    data: {
      type: '',
      agreementVersionName: '',
      privacyTipsContent: '',
      defaultPrivacyTipsContent:
        '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
      agreementId: '',
      list: [],
      fromUrl: '',
      isSubmit: false,
      isShowPrivacy: false,
      useOriginRoute: false,
      needAuthorization: false,
      privacyContractName: '',
      privacyChecked: true,
      privacyShaking: false,
      // '' 为首屏/版本变化强拦截；onNeed 为运行期敏感接口触发
      mode: '',
    },
    async onLoad (options) {
      this.data.fromUrl = options.fromUrl ? decodeURIComponent(options.fromUrl) : ''
      this.data.useOriginRoute = options.useOriginRoute === 'true' ? true : false
      this.data.mode = options.mode || ''
      const { needAuthorization, privacyContractName } = await this.getCurrentPrivacySetting()
      this.setData({
        needAuthorization,
        privacyContractName,
      })
      this.getPrivacyData()
    },
    showAgreement (e) {
      const { config, type } = e.currentTarget.dataset
      if (type === 'wx_private') {
        wx.openPrivacyContract({
          success: () => null,
          fail: () => null,
        })
      } else {
        wx.navigateTo({
          url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}&name=privacy`,
        })
      }
    },
    handleDisagree () {
      if (this.data.mode === 'onNeed') {
        privacyConfig.resolvePrivacyAuth('disagree')
        wx.navigateBack({ delta: 1, fail: () => null })
        return
      }
      privacyConfig.setUserDeclined(true)
      common.removeCookie('_privacy_agreement')
      this.redirectToFromPage()
    },
    togglePrivacyCheck () {
      this.setData({ privacyChecked: !this.data.privacyChecked })
    },
    resetPrivacyShake () {
      this.setData({ privacyShaking: false })
    },
    checkPrivacyAgreement () {
      if (this.data.privacyChecked) return true
      this.setData({ privacyShaking: true })
      return false
    },
    handleAgree () {
      if (!this.checkPrivacyAgreement()) return
      privacyConfig.setUserDeclined(false)
      if (this.data.needAuthorization) {
        changeMall.params.hasInitExecute = false
      }
      if (this.data.agreementId) {
        if (this.data.isSubmit) return
        this.data.isSubmit = true
        this.saveData(() => {
          this.data.isSubmit = false
          if (this.data.mode === 'onNeed') {
            privacyConfig.resolvePrivacyAuth('agree')
            wx.navigateBack({ delta: 1, fail: () => null })
          } else {
            this.redirectToFromPage()
          }
        })
      } else if (this.data.mode === 'onNeed') {
        privacyConfig.resolvePrivacyAuth('agree')
        wx.navigateBack({ delta: 1, fail: () => null })
      } else {
        this.redirectToFromPage()
      }
      // 动作埋点
      common.saAddEventArg({
        eventarg: 'baa1f9',
      })
    },
    onUnload () {
      // 用户通过物理返回等方式离开时必须回调，否则被拦截的敏感接口会一直挂起
      if (this.data.mode === 'onNeed') {
        privacyConfig.resolvePrivacyAuth('disagree')
      }
    },
    saveData (cb) {
      const currentMallId = getApp().globalData.mallId
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/PrivacyAgreementAuth`,
        {
          UserAgreementID: this.data.agreementId,
          Type: this.data.type,
          MallID: currentMallId,
          LightUserID: common.getLigthUID(),
          UserID: common.getUid(),
          DataSource: 11,
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              let privacyAgreements = JSON.parse(common.getCookie('_privacy_agreement') || '[]')
              const d = {
                id: this.data.agreementId,
                uid: common.getUid() || 0,
                lightUid: common.getLigthUID(),
                mid: currentMallId,
                type: this.data.type, // 协议类型： 1商场， 2集团
              }
              let existingPrivacy = null
              if (this.data.type === 1) {
                existingPrivacy = privacyAgreements.find(item => {
                  return item.mid === currentMallId
                })
              }
              if (this.data.type === 2) {
                existingPrivacy = privacyAgreements.find(item => {
                  return item.type === 2
                })
              }
              if (!existingPrivacy) {
                privacyAgreements.push(d)
              } else {
                existingPrivacy.id = d.id
              }
              common.setCookie('_privacy_agreement', JSON.stringify(privacyAgreements))
            }
            cb && cb()
          },
          errorCallback: () => {
            cb && cb()
          },
        }
      )
    },
    getPrivacyData () {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetNewPrivacyAgreement`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            // 与标准版一致，兼容接口返回数字或字符串状态码
            // eslint-disable-next-line eqeqeq
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              const { ID, Type, AgreementShowType, AgreementVersionName, AgreementDiyContent, PrivacyAgreementName, PrivacyTipsContent } = res.d
              let list = []
              if (AgreementShowType === 0 || AgreementShowType === 1) {
                list = [
                  {
                    ID,
                    TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                    IsAgreementContent: true,
                    PrivacyAgreementName: `《${PrivacyAgreementName}》`,
                    AgreementDiyContent,
                    AgreementShowType,
                    Type,
                    Config: {
                      Title: PrivacyAgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                  },
                ]
              } else if (AgreementShowType === 2) {
                if (res.d.CustomUserAgreementList?.length) {
                  res.d.CustomUserAgreementList.forEach(item => {
                    item.AgreementShowType = AgreementShowType
                    item.Type = Type
                    item.Config = {
                      Title: item.AgreementName,
                      ID: item.ID,
                      Type,
                      AgreementShowType,
                    }
                    item.AgreementName = `《${item.AgreementName}》`
                  })
                  list = res.d.CustomUserAgreementList
                }
              }
              this.setData({
                list,
                type: Type,
                agreementVersionName: AgreementVersionName || '协议授权',
                privacyTipsContent: PrivacyTipsContent || this.data.defaultPrivacyTipsContent,
                agreementId: ID,
                isShowPrivacy: true,
              })
            } else {
              this.checkNeedAuth()
            }
          },
          errorCallback: () => {
            this.checkNeedAuth()
          },
        }
      )
    },
    redirectToFromPage () {
      if (this.data.fromUrl) {
        if (this.data.useOriginRoute) {
          wx.reLaunch({
            url: this.data.fromUrl,
          })
        } else {
          common.goRoutePage(this.data.fromUrl, 'reLaunch')
        }
      } else {
        common.goHomePage('reLaunch')
      }
    },
    checkNeedAuth () {
      // 判断是否开启微信隐私协议
      if (this.data.needAuthorization) {
        this.setData({
          list: [
            {
              ID: '',
              TipsCopywritingPrefix: '我已阅读并同意',
              IsAgreementContent: true,
              AgreementShowType: 'wx',
              AgreementName: this.data.privacyContractName,
            },
          ],
          agreementVersionName: '隐私协议授权',
          privacyTipsContent: this.data.defaultPrivacyTipsContent,
          isShowPrivacy: true,
        })
      }
    },
    getCurrentPrivacySetting () {
      return new Promise(resolve => {
        if (wx.getPrivacySetting) {
          wx.getPrivacySetting({
            success: res => {
              if (res.needAuthorization) {
                resolve({ needAuthorization: true, privacyContractName: res.privacyContractName })
              } else {
                resolve({ needAuthorization: false, privacyContractName: '' })
              }
            },
            fail: () => {
              resolve({ needAuthorization: false, privacyContractName: '' })
            },
          })
        } else {
          resolve({ needAuthorization: false, privacyContractName: '' })
        }
      })
    },
  })
)

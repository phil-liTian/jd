// pages/privacy/privacy.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const changeMall = require('../../utils/app/changeMall.js')
import {getOpenId} from '../../utils/auth/getOpenId.js'
import { getConsent,consentHandler } from '../../extra/apis/customv3.js'
import {getMallExtentionConfig} from '../../extra/apis/common.js'
Page(
  master.build({
    data: {
      type: '',
      agreementVersionName: '',
      privacyTipsContent: '',
      defaultPrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
      agreementId: '',
      list: [],
      fromUrl: '',
      isSubmit: false,
      isShowPrivacy: true,
      useOriginRoute: false,
      needAuthorization: false,
      privacyContractName: '',
    },
    async onLoad (options) {
      this.getCustomConfig()
      this.data.fromUrl = decodeURIComponent(options.fromUrl)
      this.data.useOriginRoute = options.useOriginRoute === 'true' ? true : false

      const { needAuthorization, privacyContractName } = await this.getCurrentPrivacySetting()
      this.setData({
        needAuthorization,
        privacyContractName,
      })
      const openId = await getOpenId()
      getConsent({
        uuid: openId || '',
      }).then(res => {
        if(res.bizCode === 1 && !res.data) {
          this.setData({
            needAuthorization: true,
            agreementVersionName: '隐私政策',
            isShowPrivacy: true,
            list: [],
          })
        }
      })
      
      // this.getPrivacyData()
    },
    getCustomConfig () {
      getMallExtentionConfig({
        ConfigKey: 'HJ_Member_Routes',
      }).then(res => {
        this.setData({
          urlJson: JSON.parse(res.d.ConfigValue || '{}'),
        })
      }).catch((res) => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
      })
    },
    showAgreement (e) {
      const { config, type } = e.currentTarget.dataset
      if (type === 'wx_private') {
        wx.openPrivacyContract({
          success: res => {},
          fail: res => {},
        })
      } else {
        wx.navigateTo({
          url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}&name=privacy`,
        })
      }
    },
    handleDisagree () {
      wx.exitMiniProgram({
        success: () => {
          common.removeCookie('_privacy_agreement')
        },
      })
    },
    async handleAgree () {
      if (this.data.needAuthorization) {
        changeMall.params.hasInitExecute = false
      }
      if (this.data.isSubmit) return
      this.data.isSubmit = true
      const openId = await getOpenId()
      consentHandler({
        uuid: openId || '',
      }).then((res) => {
        if(res.bizCode !== 1) {
          return
        }
        this.data.isSubmit = false
        this.redirectToFromPage()
      })
      // 动作埋点
      common.saAddEventArg({
        eventarg: 'baa1f9',
      })
    },
    saveData (cb) {
      const cur_mid = getApp().globalData.mallId
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/PrivacyAgreementAuth`,
        {
          UserAgreementID: this.data.agreementId,
          Type: this.data.type,
          MallID: cur_mid,
          LightUserID: common.getLigthUID(),
          UserID: common.getUid(),
          DataSource: 11,
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              let _privacy_agreement = JSON.parse(common.getCookie('_privacy_agreement') || '[]')
              const d = {
                id: this.data.agreementId,
                uid: common.getUid() || 0,
                lightUid: common.getLigthUID(),
                mid: cur_mid,
                type: this.data.type, // 协议类型： 1商场， 2集团
              }
              let o_privacy = null
              if (this.data.type === 1) {
                o_privacy = _privacy_agreement.find(item => {
                  return item.mid === cur_mid
                })
              }
              if (this.data.type === 2) {
                o_privacy = _privacy_agreement.find(item => {
                  return item.type === 2
                })
              }
              if (!o_privacy) {
                _privacy_agreement.push(d)
              } else {
                o_privacy.id = d.id
              }
              common.setCookie('_privacy_agreement', JSON.stringify(_privacy_agreement))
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
                agreementVersionName: AgreementVersionName,
                privacyTipsContent: PrivacyTipsContent || this.data.defaultPrivacyTipsContent,
                agreementId: ID,
                isShowPrivacy: true,
              })
            } else {
              this.checkNeedAuth()
            }
          },
          errorCallback: res => {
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

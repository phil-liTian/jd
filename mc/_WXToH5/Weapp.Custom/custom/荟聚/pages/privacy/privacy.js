// pages/privacy/privacy.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const changeMall = require('../../utils/app/changeMall.js')
const privacyConfig = require('../../utils/app/privacyAgreement.js')
import {getOpenId} from '../../utils/auth/getOpenId.js'
import { getConsent,consentHandler } from '../../extra/apis/customv3.js'
import { getCustomConfig, getMallExtentionConfig } from '../../extra/apis/common.js'
const { shouldHideMemberAgreement } = require('../../extra/extraUtils/mallConfig')

// 隐私弹窗顶部提示说明文案默认值（富文本 HTML）
// 配置中心 HJPrivacyAgreements.privacyDescContent 未配置时使用
const DEFAULT_PRIVACY_DESC = '<p>亲爱的用户，感谢您的信任与使用，作为商业综合体服务平台，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则，内容包括：</p><p>为向您提供注册荟聚俱乐部会员、会员积分及权益、荟聚宝贝儿童乐园等基本服务功能，我们将根据业务功能需要收集和处理您的个人信息，包括手机号码、短信验证码、微信账号、微信头像、微信昵称等。具体收集的个人信息类型、处理目的和使用规则请参见《隐私政策》“我们如何收集和使用您的个人信息”。</p><p>如您拒绝提供相关必要个人信息，可能导致我们无法向您提供相应基本功能服务。如您拒绝提供扩展功能服务所需的个人信息，不会影响您使用基本功能服务，但可能导致我们无法向您提供相应扩展功能服务。</p>'

Page(
  master.build({
    data: {
      type: '',
      agreementVersionName: '',
      privacyTipsContent: '',
      defaultPrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
      // 隐私弹窗顶部提示说明文案（富文本 HTML），来自配置中心 HJPrivacyAgreements.privacyDescContent
      privacyDescContent: DEFAULT_PRIVACY_DESC,
      agreementId: '',
      list: [],
      fromUrl: '',
      isSubmit: false,
      isShowPrivacy: true,
      useOriginRoute: false,
      needAuthorization: false,
      privacyContractName: '',
      // 是否隐藏会员章程
      hideMemberAgreement: false,
      // 隐私协议列表（从配置中心读取）
      privacyAgreementList: [],
    },
    async onLoad (options) {
      this.getCustomConfig()
      this.data.fromUrl = decodeURIComponent(options.fromUrl)
      this.data.useOriginRoute = options.useOriginRoute === 'true' ? true : false

      // 设置是否隐藏会员章程
      const mallId = getApp().globalData.mallId
      this.setData({
        hideMemberAgreement: shouldHideMemberAgreement(mallId),
      })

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
            agreementVersionName: '荟聚隐私政策提示',
            isShowPrivacy: true,
            list: [],
          })
        }
      })
      
      // this.getPrivacyData()
    },
    getCustomConfig () {
      // 获取会员路由配置（用于《会员章程》跳转链接）
      getMallExtentionConfig({
        ConfigKey: 'HJ_Member_Routes',
      }).then(res => {
        this.setData({
          urlJson: JSON.parse(res.d.ConfigValue || '{}'),
        })
      })
      // 获取隐私协议列表（配置中心）
      getCustomConfig({ key: 'HJPrivacyAgreements' })
        .then(res => {
          const raw = res?.data?.configValuesJson
          if (!raw) return
          const cfg = JSON.parse(raw)
          // 配置中心返回的协议列表
          const list = cfg.privacyAgreementList || []
          this.setData({
            privacyAgreementList: list,
            privacyDescContent: cfg.privacyDescContent || DEFAULT_PRIVACY_DESC,
          })
        })
        .catch(err => {
          console.warn('[privacy] 配置读取失败', err)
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
      // 标记用户在当前会话中拒绝了隐私协议，首页加载时不再触发拦截（防止循环）
      privacyConfig.setUserDeclined(true)
      common.removeCookie('_privacy_agreement')
      // 不退出小程序，直接跳到首页
      common.goHomePage('reLaunch')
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

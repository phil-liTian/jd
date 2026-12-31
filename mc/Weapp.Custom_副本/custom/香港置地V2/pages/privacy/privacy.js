// pages/privacy/privacy.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const changeMall = require('../../utils/app/changeMall.js')
const privacyConfig = require('../../utils/app/privacyAgreement.js')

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
      isShowPrivacy: false,
      useOriginRoute: false,
      needAuthorization: false,
      privacyContractName: '',
      isConfirmDisabled: false,
      isDefaultTitle: false,
      // 入口模式：'' 首次启动/版本变化强拦截（原逻辑）；'onNeed' 运行期接口触发（需回调微信 resolve）
      mode: '',
    },
    async onLoad(options) {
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
    showAgreement(e) {
      const { config, type } = e.currentTarget.dataset
      if (type === 'wx_private') {
        wx.openPrivacyContract({
          success: () => {},
          fail: () => {},
        })
      } else {
        wx.navigateTo({
          url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}&name=privacy`,
        })
      }
    },
    toggleCheck(e) {
      const { index } = e.currentTarget.dataset
      const list = this.data.list
      const checked = !list[index].IsDefultChecked
      this.setData({
        [`list[${index}].IsDefultChecked`]: checked,
        isConfirmDisabled: list.some((item, i) => (i === index ? !checked : !item.IsDefultChecked)),
      })
    },
    handleDisagree() {
      // 运行期接口触发入口：回调微信本次接口 fail，navigateBack 回原页继续浏览（下次触发接口会再次弹）
      if (this.data.mode === 'onNeed') {
        privacyConfig.resolvePrivacyAuth('disagree')
        wx.navigateBack({ delta: 1, fail: () => {} })
        return
      }
      // 首次启动强拦截入口：标记用户在当前会话中拒绝了隐私协议，首页加载时不再触发拦截（防止循环）
      privacyConfig.setUserDeclined(true)
      common.removeCookie('_privacy_agreement')
      // 拒绝也优先回来源页
      this.redirectToFromPage()
    },
    handleAgree() {
      if (this.data.isConfirmDisabled) return
      privacyConfig.setUserDeclined(false)
      if (this.data.needAuthorization) {
        changeMall.params.hasInitExecute = false
      }
      if (this.data.agreementId) {
        if (this.data.isSubmit) return
        this.data.isSubmit = true
        this.saveData(() => {
          this.data.isSubmit = false
          // 运行期接口触发入口：saveData 完成后回调微信放行被拦截的接口，并回原页
          if (this.data.mode === 'onNeed') {
            privacyConfig.resolvePrivacyAuth('agree')
            wx.navigateBack({ delta: 1, fail: () => {} })
          } else {
            this.redirectToFromPage()
          }
        })
      } else if (this.data.mode === 'onNeed') {
        // 无业务协议（仅微信隐私协议）：直接回调微信放行并回原页
        privacyConfig.resolvePrivacyAuth('agree')
        wx.navigateBack({ delta: 1, fail: () => {} })
      } else {
        this.redirectToFromPage()
      }
      // 动作埋点
      common.saAddEventArg({
        eventarg: 'baa1f9',
      })
    },
    onUnload() {
      // 兜底：运行期入口下用户未点按钮（如物理返回/手势关闭）直接离开页面时，
      // 必须回调 resolve，否则被微信拦截的接口会一直挂起（重复调用安全，已 resolve 过则为空操作）
      if (this.data.mode === 'onNeed') {
        privacyConfig.resolvePrivacyAuth('disagree')
      }
    },
    saveData(cb) {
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
    getPrivacyData() {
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
                    IsDefultChecked: true,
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
                    item.IsDefultChecked = true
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
                isDefaultTitle: !AgreementVersionName,
                privacyTipsContent: PrivacyTipsContent || this.data.defaultPrivacyTipsContent,
                agreementId: ID,
                isShowPrivacy: true,
                isConfirmDisabled: false,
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
    redirectToFromPage() {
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
    checkNeedAuth() {
      // 判断是否开启微信隐私协议
      if (this.data.needAuthorization) {
        this.setData({
          list: [
            {
              ID: '',
              TipsCopywritingPrefix: '我已阅读并同意',
              IsAgreementContent: true,
              IsDefultChecked: true,
              AgreementShowType: 'wx',
              AgreementName: this.data.privacyContractName,
            },
          ],
          agreementVersionName: '隐私协议授权',
          isDefaultTitle: true,
          privacyTipsContent: this.data.defaultPrivacyTipsContent,
          isShowPrivacy: true,
          isConfirmDisabled: false,
        })
      }
    },
    getCurrentPrivacySetting() {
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

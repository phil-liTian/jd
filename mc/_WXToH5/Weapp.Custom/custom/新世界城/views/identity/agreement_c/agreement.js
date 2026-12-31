// views/identity/agreement/agreement.js
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    needAuth: false,
    /**
     * 页面的初始数据
     */
    data: {
      id: '', // 老版本协议
      type: '',
      name: '',
      title: '',
      content: '',
      config: { // 新版本协议
        // Title: 协议标题
        // ID: 协议ID
        // Type:  1:商场协议；2:集团协议
        // AgreementShowType: 协议显示模式（0:标准，1:自定义，2:自定义2.0）
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        config: options.config ? JSON.parse(decodeURIComponent(options.config) || {}) : {},
        type: options.type || 'agre',
        name: options.name || 'user',
        id: options.id || '',
      })
      
      if (this.data.id) {
        // 兼容老版本，用于定制项目过渡，后续可考虑删除（有id场景）
        if (this.data.name === 'user') {
          this.getOldUserAgreement()
        } else if (this.data.name === 'privacy') {
          this.getOldPrivacyAgreement()
        }
      } else {
        if (this.data.name === 'user') {
          if (Object.keys(this.data.config).length) {
            // 最新标准版本
            this.getUserAgreement()
          } else {
            // 兼容老版本，用于定制项目过渡，后续可考虑删除（无id场景）
            this.getUserAgreementConfig()
          }
        } else if (this.data.name === 'privacy') {
          this.getPrivacyAgreement()
        }
      }
    },

    // 获取新版本用户协议配置
    getUserAgreementConfig () {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetNewUserAgreementConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: (res) => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              if (res.d.IsOpenUserAgreement && res.d.UserAgreement) {
                const { AgreementShowType } = res.d.UserAgreement
                const Type = res.d.Type
                // 只兼容0: 标准场景
                if (AgreementShowType === 0) {
                  const { ID, AgreementName, PrivacyAgreementName } = res.d.UserAgreement
                  this.setData({
                    config: {
                      Title: this.data.type === 'agre'? AgreementName : PrivacyAgreementName,
                      ID,
                      Type,
                      AgreementShowType,
                    },
                  })
                  this.getUserAgreement()
                }
              }
            }
          },
        }
      )
    },

    // 新版本用户协议
    getUserAgreement () {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetUserAgreementContent`,
        {
          MallID: getApp().globalData.mallId,
          ID: this.data.config.ID,
          Type: this.data.config.Type,
          AgreementShowType: this.data.config.AgreementShowType,
        },
        {
          successCallback: res => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              const { AgreementContent, PrivacyAgreementContent } = res.d
              if (this.data.type === 'agre') {
                this.setData({
                  title: this.data.config.Title,
                  content: AgreementContent,
                })
              } else if (this.data.type === 'private') {
                this.setData({
                  title: this.data.config.Title,
                  content: PrivacyAgreementContent,
                })
              }
            }
          },
        }
      )
    },

    // 新版本游客隐私协议
    getPrivacyAgreement () {
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/GetPrivacyAgreementContent`,
        {
          MallID: getApp().globalData.mallId,
          ID: this.data.config.ID,
          Type: this.data.config.Type,
          AgreementShowType: this.data.config.AgreementShowType,
        },
        {
          successCallback: res => {
            if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
              const { AgreementContent } = res.d
              this.setData({
                title: this.data.config.Title,
                content: AgreementContent,
              })
            }
          },
        }
      )
    },

    // 格式化老版本用户协议
    getFormatOldUserAgreement (d, type) {
      let agreementName = '用户协议'
      let agreementContent = ''

      const { IsOpenUserAgreement, UserAgreement, CustomUserAgreementList } = d

      if (IsOpenUserAgreement && UserAgreement) {
        const { AgreementName, AgreementContent, PrivacyAgreementName, PrivacyAgreementContent, AgreementShowType } = UserAgreement
        if (AgreementShowType === 0) {
          if (!common.isNullOrEmpty(AgreementName) && type === 'agre') {
            agreementName = AgreementName
            agreementContent = AgreementContent
          }
          if (!common.isNullOrEmpty(PrivacyAgreementName) && type === 'private') {
            agreementName = PrivacyAgreementName
            agreementContent = PrivacyAgreementContent
          }
        } else if (AgreementShowType === 2) {
          if (CustomUserAgreementList?.length) {
            const agreementItem = CustomUserAgreementList.find(item => item.ID == this.data.id)
            if (agreementItem) {
              agreementName = agreementItem.AgreementName
              agreementContent = agreementItem.AgreementContent
            }
          }
        }
      }

      return { agreementName, agreementContent }
    },

    // 格式化老版本游客隐私协议
    getFormatOldPrivacyAgreement (d) {
      let agreementName = '隐私协议'
      let agreementContent = ''

      if (d) {
        const { PrivacyAgreementName, PrivacyAgreementContent, AgreementShowType, CustomUserAgreementList } = d
        if (AgreementShowType === 0) {
          if (!common.isNullOrEmpty(PrivacyAgreementName)) {
            agreementName = PrivacyAgreementName
            agreementContent = PrivacyAgreementContent
          }
        } else if (AgreementShowType === 2) {
          if (CustomUserAgreementList?.length) {
            const agreementItem = CustomUserAgreementList.find(item => item.ID == this.data.id)
            if (agreementItem) {
              agreementName = agreementItem.AgreementName
              agreementContent = agreementItem.AgreementContent
            }
          }
        }
      }

      return { agreementName, agreementContent }
    },

    // 老版本用户协议
    getOldUserAgreement () {
      common.invokeAPI(`${api.ApiRootUrl_User}Agreement/GetUserAgreementConfig`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: (res) => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            const { agreementName, agreementContent } = this.getFormatOldUserAgreement(res.d, this.data.type)
            this.setData({
              title: agreementName,
              content: agreementContent,
            })
          }
        },
      })
    },

    // 老版本游客隐私协议
    getOldPrivacyAgreement () {
      common.invokeAPI(`${api.ApiRootUrl_User}Agreement/GetPrivacyAgreement`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: (res) => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            const { agreementName, agreementContent } = this.getFormatOldPrivacyAgreement(res.d)
            this.setData({
              title: agreementName,
              content: agreementContent,
            })
          }
        },
      })
    },
  })
)

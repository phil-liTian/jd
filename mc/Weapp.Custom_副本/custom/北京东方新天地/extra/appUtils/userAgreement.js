/**
 * 用户协议版本管理
 * @author shenyang
 * @datetime 2020-3-23
 */
var common = require('../common.js')
const siteCommon = require('../config/site.js')
var agreement = {
  params: {
    hasInitExecute: false,
  },
}

/** 第一次进入小程序的时候，进行的一些处理 */
agreement.execute = function (page) {
  var api = require('../config/api.js')
  if (!common.isLogin() || agreement.params.hasInitExecute) return false
  var postData = {
    MallID: getApp().globalData.mallId,
    UserID: common.getUid(),
  }
  var api = require('../config/api.js')
  common.invokeAPI(`${api.ApiRootUrl_User}Agreement/NewCheckUserAgreementConfirm`, postData, {
    successCallback: function (res) {
      if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
        if (res.d.IsNeedConfirmation) {
          let userAgreementList = []
          if (res.d.UserAgreement) {
            const Type = res.d.Type
            const { ID, AgreementShowType, AgreementDiyContent, AgreementName, PrivacyAgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.UserAgreement
            if (AgreementShowType === 0 || AgreementShowType === 1) {
              var userAgreementItem={
                ID,
                TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                IsAgreementContent: true,
                AgreementName,
                PrivacyAgreementName,
                AgreementDiyContent,
                IsForcedConfirmation,
                IsDefultChecked,
                AgreementShowType,
                Type,
                UserAgreementID: ID,
                Config: {
                  Title: AgreementName,
                  ID,
                  Type,
                  AgreementShowType,
                },
                Config1: {
                  Title: PrivacyAgreementName,
                  ID,
                  Type,
                  AgreementShowType,
                },
              }
              // 新版本用户协议内容
              common.invokeAPI(
                `${api.ApiRootUrl_User}Agreement/GetUserAgreementContent`,
                {
                  MallID: getApp().globalData.mallId,
                  ID: userAgreementItem.ID,
                  Type: userAgreementItem.Type,
                  AgreementShowType: userAgreementItem.AgreementShowType,
                },
                {
                  successCallback: res => {
                    if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
                      const { AgreementContent, PrivacyAgreementContent } = res.d
                      userAgreementItem.AgreementContent=AgreementContent
                    }
                    userAgreementList.push(userAgreementItem)
                    if (common.isNullOrEmpty(page.data.layoutData)) {
                      page.setData({
                        layoutData: {
                          agreement: {
                            userAgreementList: userAgreementList,
                            isShow: true,
                          },
                        },
                      })
                    } else {
                      page.setData({
                        ['layoutData.agreement']: {
                          userAgreementList: userAgreementList,
                          isShow: true,
                        },
                      })
                    }
                  },
                }
              )
         
            } else if (AgreementShowType === 2) {
              if (res.d.CustomUserAgreementList?.length) {
                res.d.CustomUserAgreementList.forEach(item => {
                  item.AgreementShowType = AgreementShowType
                  item.Type = Type
                  item.UserAgreementID = res.d.UserAgreement.ID
                  item.Config = {
                    Title: item.AgreementName,
                    ID: item.ID,
                    Type,
                    AgreementShowType,
                  }
                })
                userAgreementList = res.d.CustomUserAgreementList
              }
              if (common.isNullOrEmpty(page.data.layoutData)) {
                page.setData({
                  layoutData: {
                    agreement: {
                      userAgreementList: userAgreementList,
                      isShow: true,
                    },
                  },
                })
              } else {
                page.setData({
                  ['layoutData.agreement']: {
                    userAgreementList: userAgreementList,
                    isShow: true,
                  },
                })
              }
            }
          }
        }
      }
    },
  })
  page.acceptCallBack = function (e, cb) {
    const { type, userAgreementID, agreementShowType, agreementIDList } = e.detail

    let obj = {
      Type: type,
      UserAgreementID: userAgreementID,
    }

    if (agreementShowType === 2) {
      obj = {
        ...obj,
        CustomAgreementIDList: agreementIDList,
        IsConfirmationCustomAgreement: true,
      }
    }

    const postData = {
      MallID: getApp().globalData.mallId,
      UserID: common.getUid(),
      ...obj,
    }
    var api = require('../config/api.js')
    common.invokeAPI(`${api.ApiRootUrl_User}Agreement/NewUserAgreementConfirm`, postData, {
      successCallback: function (res) {
        agreement.params.hasInitExecute = true
        if (res.m == 1) {
          page.setData({
            ['layoutData.agreement']: {
              isShow: false,
              userAgreementList: [],
            },
          })
          if (typeof cb === 'function') cb()
        } else {
          common.showToast(`e = ${res.e}`)
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      },
    })
  }
  page.notAcceptCallBack = function () {
    var requestData = {
      UserID: common.getUid(),
      OpenID: common.getWxOpenId() || '',
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
      successCallback: function (res) {
        if (res.m == 1) {
          agreement.params.hasInitExecute = false
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName)
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        common.showToast(res.e)
      },
    })
  }
}

module.exports = agreement

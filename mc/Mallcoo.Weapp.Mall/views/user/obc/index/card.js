const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const ApiRootUrl_User = getApp().globalData.domain + 'api/user'
const statistics = require("../../../../utils/statistics/statistics.js");


// 获取线下卡列表，空为新用户，走普通开卡流程
const getCardList = function (self) {
  return new Promise(async (resolve) => {
    const postData = {
      MallID: getApp().globalData.mallId,
      Mobile: self.data.mobile,
      BindSearchType: 1,
      UserInfo: self.data.settings
    }
    common.invokeAPI(api.UserGetThirdCardList, postData, {
      successCallback: function (res) {
        if (res.m === 1) {
          const cardList = res.d?.ThirdCardList
          // 存在线下卡
          if (cardList?.length) {
            self.setData({
              disabled: false,
            })
            const bindCardField = JSON.parse(res.d.OVList)
            const thirdList = []
            for (let card of cardList) {
              card.CardPhoto = common.formatImgUrl(card.CardPhoto, 750, 0, 3)
              thirdList.push(card)
            }
            self.setData({
              bindCardField: bindCardField,
              cardNo: bindCardField[0].CardNo,
              refID: bindCardField[0].RefID,
              thirdCardList: thirdList,
            })
            common.setCookie(siteCommon.Cookie_User_OBC_RefID, bindCardField[0].RefID)
            return resolve(true)
          }
          // 换卡找不到卡，自动退出
          if (self.data.actType === 'changecard') {
            common.showToast('没有找到会员卡，请联系商场客服人员处理~')
            self.setData({
              disabled: 'disabled',
            })
            setTimeout(function () {
              wx.navigateBack({
                delta: 1,
              })
            }, 2000)
          }
        }
        resolve(false)
      },
      errorCallback: function () {
        resolve(false)
      },
    })
  })
}

// 手动调用一次确认协议接口
const acceptCurrentAgreement = function (e) {
  const { agreementShowType, agreementIDList } = e.detail
  if (agreementShowType === 0 || agreementShowType === 1) return // 标准和自定义不需要手动确认
  const obj = agreementShowType === 2 ? {
    IsConfirmationCustomAgreement: true,
    CustomAgreementIDList: agreementIDList,
  } : {};
  const postData = {
    MallID: getApp().globalData.mallId,
    UserID: common.getUid(),
    ...obj,
  }
  common.invokeAPI(api.ApiRootUrl_User + 'Agreement/UserAgreementConfirm', postData, {
    successCallback: function (res) { },
    errorCallback: function (res) { }
  })
}

// 经典开绑卡
const classic = {
  //开卡 绑卡
  openOrBindCard: function (self) {
    let url = api.UserOpenOrBindCard
    let postData = {
      MallID: getApp().globalData.mallId,
      Mobile: self.data.mobile,
      mcSetting: self.data.settings,
      SNSType: 3,
      RefID: self.data.refID,
      DataSource: 11,
      InvitedUID: self.data.refID ? '' : common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
      BusinessSourceID: self.data.params.businessSourceID,
      BusinessSourceData: self.data.params.businessSourceData,
      OauthID: '',
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    }

    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        // 动作埋点-开卡成功-携带外部渠道
        const ss = wx.getLaunchOptionsSync().query?.ss;
        if(ss){
          statistics.trackOpts.utm.sceneSource = ss
          statistics.trackOpts.user.uid = common.getUid()
          common.saAddEventArg({
            eventarg: '49de4b'
          });
        }
        // 跳过成功页，直接返回
        if (self.data.params.isGoSuccessPage == 0) {
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          return
        }
        let gotoUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/success";
        common.goRoutePage(gotoUrl, 'reLaunch');
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false,
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员')
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        } else {
          common.showToast(res.e)
        }
      },
    })
  },
  //选卡
  chooseCard: function (self) {
    const postData = {
      MallID: getApp().globalData.mallId,
      SNSType: 3,
      mcSetting: self.data.settings,
      RefID: self.data.refID,
      DataSource: 11,
      InvitedUID: '',
    }
    common.invokeAPI(api.UserChangeCard, postData, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        var redirectUrl = self.data.redirectUrl || getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center'
        common.goRoutePage(redirectUrl, 'reLaunch')
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false,
        })
        common.showToast(res.e)
      },
    })
  },
}

// 微信会员卡
const wxcard = {
  // 注册开卡
  async openCard(self) {
    const MiniAuthCode = await common.getcodeSync().catch(() => {})
    const riskVerifyParams = self.getRiskVerifyData()
    const tdVerifyHeaderParams = await self.getTdVerifyData()
    const ip = await common.getIP()
    common.invokeAPI(
      `${ApiRootUrl_User}/WeixinMember/OpenOrBindCardV2_Encrypt_Risk`,
      {
        MallID: getApp().globalData.mallId,
        MiniAuthCode,
        MiniAppID: getApp().globalData.appId,
        userInfo: self.data.settings,
        SNSType: 3,
        InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
        DataSource: 11,
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
        LightUID: common.getCookie('_light_uid'),
        ip,
        ...riskVerifyParams,
      },
      {
        ...tdVerifyHeaderParams,
        successCallback: (res) => {
          self.resetRiskVerifyData()
          const token = res.d?.Token
          if (token) {
            common.setCookie(siteCommon.Cookie_TokenName, token + ',' + res.d.ProjectType)
            common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
            // 动作埋点-开卡成功-携带外部渠道
            const ss = wx.getLaunchOptionsSync().query?.ss;
            if(ss){
              statistics.trackOpts.utm.sceneSource = ss
              statistics.trackOpts.user.uid = common.getUid()
              common.saAddEventArg({
                eventarg: '49de4b'
              });
            }
            acceptCurrentAgreement({ detail: self.data.acceptAgreementData })
            // 跳过成功页，直接返回
            if (self.data.params.isGoSuccessPage == 0) {
              common.goRoutePage(self.data.redirectUrl, 'reLaunch')
              return
            }
            let gotoUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + `/success?${self._formatParams()}`;
            common.goRoutePage(gotoUrl, 'reLaunch');
          }
        },
        errorCallback: function (res) {
          self.resetRiskVerifyData()
          self.setData({
            disabled: false,
          })
          if (res.m === 353 || res.m === 354) {
            // 触发风控验证
            self.triggerRiskVerify({
              success: () => {
                wxcard.openCard(self)
              },
              fail: () => {
                self.setData({ disabled: false })
              },
            })
          } else if (res.m == 307) {
            common.showToast('已是本商场会员')
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          } else {
            common.showToast(res.e)
          }
        },
      }
    )
  }
}

// 避免下一环节提交显示资料不完整，需提前验证卡信息
const checkMallCard = async function (self) {
  let settings = self.data.settings
  const cardSetting = self.data.mallCardSetting
  let postData = {
    MallID: getApp().globalData.mallId,
    Mobile: self.data.mobile,
    mcSetting: settings,
  }
  common.invokeAPI(api.UserCheckMallCard, postData, {
    successCallback: async function () {
      if (self.data.wxCard) {
        wxcard.openCard(self)
      } else {
        //如果需要设置密码
        if (cardSetting.HavePassword) {
          common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
          wx.redirectTo({
            url: `/views/user/obc/password/password?${self._formatParams()}`,
          })
        } else {
          classic.openOrBindCard(self)
        }
      }
    },
    errorCallback: function (res) {
      self.setData({
        disabled: false,
      })
      common.showToast(res.e)
    },
  })
}


module.exports = { checkMallCard, classic, wxcard, getCardList }
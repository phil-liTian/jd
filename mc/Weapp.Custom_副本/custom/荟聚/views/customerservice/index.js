const common = require('../../utils/common.js')
const app = getApp()
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')

Page(
  master.build({
    //needAuth:true,
    data: {
    },
    onReady: function () { },
    onShow: function () { },
    onHide: function () { },
    onLoad: function () {
      this.GetCustomConfig("customerserviceConfig", function (configval,Bonus,expiredBonus,ClearTime) {
        let clientId = ""
        let user_labels = {
          "isvip": "false",
          Bonus,
          expiredBonus,
          ClearTime
        }
        if (expiredBonus == 0) {
          delete user_labels.ClearTime
        }
        let customField = {
          "user_labels":user_labels
        }
        console.log('customField',customField)
        if (common.isLogin()) {
          clientId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          customField.user_labels.isvip = "true"
        } else {
          clientId = common.Guid.newGuid().toString().replace("-", "")
        }
        configval += `&clientId=${clientId}&customField=${JSON.stringify(customField)}`
        common.goRoutePage(configval, 'redirectTo');
      })
    },
     async GetCustomConfig (key, callback) {
      const params = {
        MallID: getApp().globalData.mallId,
      };
      const {d} = await common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserExpiredBonus`,params)
      const expiredBonus = d.Bonus;
      const clearTime =  common.dateFormat(d.ClearTime.replace(/-/g,'/'),'yyyy-MM-dd');
      const ret = await common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`,{MallId:getApp().globalData.mallId})
      const Bonus = ret.d.Bonus;
      let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: key,
      }
      common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            if (callback) {
              callback(res.d.ConfigValue,Bonus,expiredBonus,clearTime)
            }
          }
        },
        errorCallback(err) {
          wx.showToast({
            title: typeof res.e == 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    }
  })
)

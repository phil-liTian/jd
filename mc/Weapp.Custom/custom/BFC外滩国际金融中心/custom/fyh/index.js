const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      fyhRightsConfigData: null,
      userInfo: null,
      isShowPop: false,
      CardConfig: null,
      moreRightUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bfc/fyhRights`
    },
    onLoad: function(options) {},
    onShow: function() {
      this.getFYHRightsConfig()
      this.getCustomUserInfo()
    },
    ///获取FYH首页配置
    getFYHRightsConfig: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'BFC_FYHRights_Resource',
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
        postData,
        {
          isShowLoading: true,
          successCallback: function(res) {
            let configValue = JSON.parse(res.d.ConfigValue)
            _this.setData({
              fyhRightsConfigData: configValue || null,
            })
            console.log(_this.data.fyhRightsConfigData)
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    getFYHRightsCardConfig: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'BFC_FYHRights_CardConfig',
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
        postData,
        {
          isShowLoading: true,
          successCallback: function(res) {
            let configValue = JSON.parse(res.d.ConfigValue)
            _this.setData({
              CardConfig: configValue || null,
            })
            _this.getCustomUserInfo()
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    //获取用户信息包括FYH信息
    getCustomUserInfo: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      //RewardType 0.可领取 1.已领取 2.可升级
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/bfc/GetMemberInfoForFYH',
        postData,
        {
          successCallback: function(res) {
            var userInfo = res.d || null
            if (userInfo) {
              userInfo.Mobile = _this.formatMobile(userInfo.Mobile)
              _this.setData({ userInfo: userInfo })
              // _this.setData({ userInfo: _this.formatUserInfo(userInfo) })
            }
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    //领取奖励
    receiveFYHAward: function() {
      let _this = this
      if (this.data.userInfo || this.data.userInfo.fyhCardCode != "1" || this.data.userInfo.fyhCardCode != "2" || this.data.userInfo.fyhCardCode != "3") {
        let postData = {
          MallID: getApp().globalData.mallId,
          CardCode: this.data.userInfo.fyhCardCode,
        }
        //RewardType 0.可领取 1.已领取 2.可升级
        common.invokeAPI(
          getApp().globalData.domain + 'api/custom/bfc/ReceiveFYHAward',
          postData,
          {
            successCallback: function(res) {
              _this.setData({
                isShowPop: true,
                userInfo: null,
              })
              _this.getCustomUserInfo()
            },
            errorCallback: function(res) {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            },
          },
          1
        )
      } else {
        common.showToast('领取奖励失败')
        return
      }
    },
    colsePop: function() {
      this.setData({
        isShowPop: false,
      })
    },
    /**
     * 影藏电话号码中间四位
     */
    formatMobile: function(mobile) {
      if (common.isNullOrEmpty(mobile)) {
        return mobile
      } else {
        let reg = /(\d{3})\d{4}(\d{4})/
        return mobile.replace(reg, '$1****$2')
      }
    },
    formatUserInfo: function(userInfo) {
      var CardConfig = this.data.CardConfig
      if (CardConfig) {
         CardConfig.some(function(item) {
          if (item.bfcCardLevel == userInfo.CardLevel) {
            userInfo.bfcCardTitle = item.bfcCardTitle
            userInfo.fyhCardTitle = item.fyhCardTitle,
            userInfo.fyhCardCode=item.fyhCardCode
          }
          return item.CardCode == userInfo.CardCode
        })
      }
      return userInfo
    },
  })
)

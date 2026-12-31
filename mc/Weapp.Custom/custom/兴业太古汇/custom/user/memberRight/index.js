const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pageJson: {},
      checkBirthdayCoupon:false,
      CheckUpgradeCoupon:false,
      UpgradeUrl:getApp().globalData.domain + 'a/custom/'+getApp().globalData.mallId+'/'+"xytgh/UpgradeGift?t=2",
      BirthdayUrl:getApp().globalData.domain + 'a/custom/'+getApp().globalData.mallId+'/'+"xytgh/UpgradeGift?t=1",
      annualDiscountUrl:getApp().globalData.domain + 'a/custom/'+getApp().globalData.mallId+'/'+"xytgh/discount",
      isCard:true,//是否是会员
      CardNo:null,
    },
    onShow: function() {
      this.getUserAndMallCard()
      this.getMyTagName()
      this.getXGHTagConfig()
      this.CheckBirthdayCoupon()
      this.CheckUpgradeCoupon()
    },
    //获取用户标签(定制)
    getMyTagName: function() {
      let _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/XYTGH/GetUserTag', postData, {
        successCallback: function(res) {
          console.log(res)
          let UserTags = res.d
          let pageJson = _this.data.pageJson
          pageJson.UserTags = UserTags
          pageJson = _this.convertUserTag(pageJson)
          _this.setData({
            pageJson: pageJson,
          })
        },
        errorCallback: function(res) {}
      })
    },
    //获取太古汇相关配置（定制）
    getXGHTagConfig: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'XYTGH_TagConfig',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          let ConfigValue = JSON.parse(res.d.ConfigValue)
          let pageJson = _this.data.pageJson
          pageJson.CardBg = ConfigValue.CardBg
          pageJson.TagBg = ConfigValue.TagBg
          pageJson.TagName = ConfigValue.TagName
          pageJson = _this.convertUserTag(pageJson)
          _this.setData({
            pageJson: pageJson,
          })
        },
        errorCallback: function(err) {},
      })
    },
    convertUserTag: function(data) {
      if (data.TagName && data.UserTags) {
        if (data.UserTags.some(item => item == data.TagName)) {
          data.UserTagName = data.TagName
        }
      }
      console.log(data)
      return data
    },
    getUserAndMallCard:function(){
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true 
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
        successCallback:function(res){
          let info = res.d
          let avatar = info.Avatar
          let pageJson = _this.data.pageJson
          if (!common.isNullOrEmpty(avatar)) {
            info.Avatar =common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw');
          } else {
            info.Avatar =getApp().globalData.defaultImgUrl;
          }
          pageJson.UserInfo = info
          _this.setData({
            pageJson: pageJson,
            isCard:info.CardNo?true:false,
            CardNo:info.CardNo
          })
        },
        errorCallback: function(res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    ///生日礼
    CheckBirthdayCoupon:function(){
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/XYTGH/CheckBirthdayCoupon', postData, {
        successCallback:function(res){
          console.log(res,"CheckBirthdayCoupon")
          _this.setData({
            checkBirthdayCoupon:res.d,
          })
        },
        errorCallback: function(res) {
          console.log(res,"CheckBirthdayCoupon")
        },
      })
    },
    //升级礼
    CheckUpgradeCoupon:function(){
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/XYTGH/CheckUpgradeCoupon', postData, {
        successCallback:function(res){
          console.log(res,"CheckUpgradeCoupon")
          _this.setData({
            CheckUpgradeCoupon:res.d,
          })
        },
        errorCallback: function(res) {
          console.log(res,"CheckUpgradeCoupon")
        },
      })
    },
    gotoPage:function(e){
      if (this.data.CardNo) 
      {
        common.goRoutePage(e.currentTarget.dataset.url)
      } else {
        let Obc = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(this.pageUrl)
        common.goRoutePage(Obc)
      }
    },
    gotoObc: function() {
      let Obc = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(this.pageUrl)
      common.goRoutePage(Obc)
    },
  })
)

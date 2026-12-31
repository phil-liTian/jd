const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
    },
    //
    onLoad: function(options) {
      var _this=this;
      _this.getUserAndMallCard();
    },
    //显示
    onShow: function() {},
    //获取用户信息
    getUserAndMallCard: function() {
      let _this = this;
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
          successCallback: function(res) 
          {
            var userInfo=res.d
            if(res && res.d && res.d.CardNo && !common.isNullOrEmpty(res.d.CardNo)){
              wx.navigateToMiniProgram({
                appId: 'wx4621ed5799843520',
                path: `/pages/asset/asset?from=MALLCOO&mallCardNo=${userInfo.CardNo}&SystemAppId=612c44e1c3b5f558c4172ba0`,
                // envVersion:'trial',
                success(res) {
                  if (getCurrentPages().length == 1) { //说明当前是第一页
                    common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`, "reLaunch");
                  } else {
                    wx.navigateBack({
                      delta: 1
                    })
                  }
                }
              })
            }else {
              common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(_this.pageUrl)}`, "redirectTo")
            }
          },
          errorCallback: function(res) {
          }
        });
    },
  }
))

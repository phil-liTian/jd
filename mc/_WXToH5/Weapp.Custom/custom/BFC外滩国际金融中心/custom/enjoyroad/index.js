const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      isTab:'',
      rewardType:'',
      cookeKey:'rewardType'
    },
    onLoad: function() {
        
    },
    onShow: function()
    {
      if (!common.isLogin()) {
        let url = this.pageUrl
        common.goAuthPage(url)
      }
      var rewardType=common.getCookie(`cookeKey${getApp().globalData.mallId}`)||"";
      console.log(rewardType,"rewardType")
      this.setData({
        rewardType:rewardType,
        isTab:rewardType=="1"||rewardType=="2"||rewardType=="3"?"2":"1"
      })
      console.log(this.data)
    },
    receiveEnjoyRoadReward:function(){
      let _this = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/BFC/ReceiveEnjoyRoadReward',
        postData,
        {
          successCallback: function(res) {
            var rewardType=res.d
            if(rewardType=="1"||rewardType=="2"||rewardType=="3"){
              wx.hideLoading()
              common.setCookie(`cookeKey${getApp().globalData.mallId}`,res.d)
              _this.setData({
                rewardType:res.d,
                isTab:2
              })
            }else
            {
              common.showToast('网络异常,请重试')
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.Code == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(encodeURIComponent(pageUrl))
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
    gotoEnjoyRoad:function(){
       common.goRoutePage(`${getApp().globalData.domain}a/redirect/${getApp().globalData.mallId}/navigateToMiniProgram?appId=wx3207ea5333ed52dc&path=&params=`);
    }
  })
)

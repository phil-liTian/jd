//logs.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const backgroundAudioManager = wx.getBackgroundAudioManager()
var plugin = requirePlugin("chatbot"); 

Page(master.build({
  data: {
    data:{
      NaviRightStyle:1,
      NaviLeftText:"客服机器人",
      NaviLeftStyle:1
    }
  },
  onLoad: function (options) {
    this.getUserAndMallCard()
  },
  getQueryCallback: function (e) {
    // console.error(e)
   
  },
  goBackHome: function () {
    wx.navigateBack({
      delta: 1
    })
  },
  back:function() {
    this.goBackHome()
  },
  initplugin:function(Avatar,NickName){
    var _this = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'wxconversationConfig',
    }
    common.invokeAPI(_this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: function (res) {
        var ConfigValue = res.d.ConfigValue
        var wxconversationConfig = JSON.parse(ConfigValue)
        _this.setData({"NaviLeftText":wxconversationConfig.title})
        let initConfig={
          openid:common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
          textToSpeech: true,
          userHeader: Avatar,
          userName:NickName,
          success: () => {
            _this.setData({
              flag: true
            })
          },
          fail: error => {}
        }
        Object.assign(initConfig,wxconversationConfig)
        plugin.init(initConfig);
      },
    })
  },
  //获取会员的一些登录信息
  getUserAndMallCard: function () {
   let  _this=this
    if (!common.isLogin()) {
      return
    }
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
      successCallback: function (res) {
        if (res.d) {
          if (common.isNullOrEmpty(res.d.Avatar)) {
            res.d.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'           
          } else if (res.d.Avatar.indexOf('http') < 0) {
            res.d.Avatar = 'https://i1.mallcoo.cn/' + res.d.Avatar.replace(/\//g, '').replace(/sp_mall/g,'sp_mall/')
          }
          _this.initplugin(res.d.Avatar,res.d.NickName)
        }
      },
      errorCallback: function (res) { },
    }
    )
  },
}))

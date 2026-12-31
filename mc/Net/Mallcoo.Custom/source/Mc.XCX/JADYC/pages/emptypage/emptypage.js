const utils = require("../../utils/util.js");
const app=getApp();
Page({

  /**
   * 页面的初始数据
   */
  data: {
    minePath: ""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var path = decodeURIComponent(options.openUrl);
    var openmini = utils.getQueryString(path,"openmini");
    if (openmini != null) {
      // 跳转至指定小程序
      if (openmini == "1")
      {
          // 车场小程序
          wx.navigateToMiniProgram({
            appId: app.globalData.parkAppID,
            extraData: {
              openUrl: path,
            },
            envVersion: "trial",
            success:function(res){
              
            }
          })
      }else{

        var wxpath = path.substring(0, path.indexOf("?"));
        var wxmobile = utils.getQueryString(path, "mobile");
        wx.navigateToMiniProgram({
          appId: openmini,
          path: wxpath,
          extraData: {
            mobile: wxmobile,
          },
          envVersion: "trial",
          success: function (res) {

          }
        })
      }
      return;
    }
    this.setData({
      minePath: path// decodeURIComponent(options.openUrl)
    })
  },
  onShareAppMessage: function (e) {
    return {
      title: '听说懂浪漫的人都来了？上海静安大悦城吃喝玩乐+恋爱约会姿势，戳！',
      path: 'pages/index/index',
      imageUrl: "https://i1.mallcoo.cn/sp_mall/6e36od04-f069-45dd-9510-6129acbe2fed_1678x1078_4_0_80.jpg"
    }
  }
})
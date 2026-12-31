const app = getApp()

Page({
  data: {
    parkUrl:"https://m.mallcoo.cn/a/parking/10024/home/index"
  },
 
  onLoad: function (options) {
  },
  onShow: function (options)
  {
    if (typeof (options)!='undefined')
    {
      this.setData({
        parkUrl: decodeURIComponent(options.referrerInfo.extraData.openUrl)
      });
    }
  }
})

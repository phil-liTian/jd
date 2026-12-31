const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({
  data: {
    TARGET_URL: "",
    giftIDList:[],
  },
  onLoad: function(option) {
    //var url = this.getURL();
    //common.goRoutePage(url);
    // this.setData({
    //   TARGET_URL: url
    // });
    this.GetMallExtentionConfig()
  },
  getURL: function() {
    //在这里添加更多兑换链接
    var urls = [
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=103314',
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=92252',
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=103313',
    ];
    var length = urls.length;
    var index = Math.floor(length * Math.random());
    return urls[index];
  },
   //获取配置
   GetMallExtentionConfig: function () {
    var that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'SMGC_ARGift',
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback(res) {
        if (res.d) {
          var ConfigValue = res.d.ConfigValue
          if (ConfigValue != null) {
            var config = JSON.parse(ConfigValue)||[]
            var length = config.length;
            var index = Math.floor(length * Math.random());
            var gid=config[index]
            var url=getApp().globalData.domain+"a/gift/"+getApp().globalData.mallId+"/detail?gid="+gid
            console.log(url,"跳转的url")
            common.goRoutePage(url,"redirectTo");
          }
        }
      },
      errorCallback(err) { },
    })
  },

}))
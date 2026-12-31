const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      pageTitle: '',
      currentProject: '',
      choiceList: [],
      backType: 0,
    },
    onLoad: function(options) {
      if(options){
        var backType = options.key;
        if(!common.isNullOrEmpty(backType)){
          this.setData({
            backType: 1,
          })
        }
      }
      this.getMallList()
      
    },
    //获取MallList
    getMallList: function() {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'YTC_Home_MallList',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              var malls = JSON.parse(ConfigValue)
              that.setData({ choiceList: malls.citys })
            }
          }
        },
        errorCallback(err) {},
      })
    },
    changeMall: function(e) {
      let mallid = e.currentTarget.dataset.id
      let appid=e.currentTarget.dataset.appid
      if(appid&&appid!=getApp().globalData.appId){
        wx.navigateToMiniProgram({
          appId: appid,
          path: `/pages/index/index?q=${encodeURIComponent(getApp().globalData.domain+"a/home/"+mallid)}`,
        })
        return 
      }
      let url = getApp().globalData.domain + 'a/home/' + mallid

      if(this.data.backType == 1){
        url = getApp().globalData.domain + 'a/shopping/' + mallid
      }
      //getApp().setMallId(mallid)
      // common.switchMall()
      common.setCookie('selectMallId', mallid)
      common.setCookie('c_selectMallId', mallid, 1)
      common.removeCookie('cancelSelectMallId')

      // common.goRoutePage(url, 'reLaunch') //清掉之前的页面

      wx.navigateTo({
        url: '/pages/index/index?q=' + encodeURIComponent(url),
      })
      
    },
  })
)

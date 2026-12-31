const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      pageTitle: '招商花园城',
      currentProject: '',
      choiceList: [],
      backType: 0,
      currentMallid:getApp().globalData.mallId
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
        ConfigKey: 'ZSHYC_Home_MallList',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              var malls = JSON.parse(ConfigValue)
              that.setData({ choiceList: malls.Citys,currentMallid:getApp().globalData.mallId })
            }
          }
        },
        errorCallback(err) {},
      })
    },
    changeMall: function(e) {
      let mallid = e.currentTarget.dataset.id
      let configInfo = e.currentTarget.dataset.info

      if(mallid == getApp().globalData.mallId){
        wx.navigateBack()
      }else{
        if (configInfo) {
          var pathUrl = getApp().globalData.domain + 'a/liteapp/' + getApp().globalData.mallId + '/navigateToMiniProgram?appId='
          let appid = configInfo.AppID
          if (!common.isNullOrEmpty(appid)) {
            pathUrl = pathUrl + appid
          }
          let path = configInfo.Path
          if (!common.isNullOrEmpty(path)) {
            pathUrl = pathUrl + '&path=' + encodeURIComponent(path)
          }
          let extData = configInfo.ExtraData
          if (!common.isNullOrEmpty(extData)) {
            pathUrl = pathUrl + '&params=' + encodeURIComponent(extData)
          }
          if (!common.isNullOrEmpty(appid)) {
            common.goRoutePage(pathUrl)
          }
        }

      }
    },

  })
)

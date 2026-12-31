const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      pageTitle: '中南集团',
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
        ConfigKey: 'ZNJT_Home_MallList',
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
      let url = getApp().globalData.domain + 'a/home/' + mallid

      if(this.data.backType == 1){
        url = getApp().globalData.domain + 'a/shopping/' + mallid
      }
      common.setCookie('selectMallId', mallid)
      common.setCookie('c_selectMallId', mallid, 1)
      common.removeCookie('cancelSelectMallId')
      wx.navigateTo({
        url: '/pages/index/index?q=' + encodeURIComponent(url),
      })
      
    },
  })
)

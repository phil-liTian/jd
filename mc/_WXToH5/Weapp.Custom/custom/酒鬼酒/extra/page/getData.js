/**
 * 首页、个人中心、自定义页面通用接口
 * @author shenyang
 * @datetime 2020-7-3
 */
const common = require('../../utils/common.js')

//获取对外接口数据
var getPageSource = function(callback, postData, errorCallback) {
  var domain = getApp().globalData.domain
  ;(postData.MallID = getApp().globalData.mallId),
    common.invokeAPI(domain + 'a/liteapp/api/lapp/gethomepage', postData, {
      successCallback: function(res) {
        callback(res)
      },
      errorCallback: errorCallback,
      retryCount: 2,
    })
}

var getPageData = function(page, postData, templateMaping, callback, errorCallback) {
  getPageSource(
    function(res) {
      const resJson = JSON.parse(res.d)
      var globalSetting = resJson?.Page?.GlobalSetting
      var pageId = JSON.parse(res.d).Page.DraftID
      var pageTitle = resJson?.Page?.PageSettingName
      if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
        globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
      }
      page.setData({
        globalSetting: globalSetting,
        pageId: pageId,
        pageTitle: pageTitle,
      })
      var json = resJson?.ExItemList
      json.push(resJson?.Page?.BottomMenu)
      for (var item in json) {
        var seek = false
        var item2 = templateMaping.find(n => json[item] && (n.key === json[item].Name || n.key === json[item].PageAsse))
        if (item2) {
          if (json[item].PageAsse == 2) {
            if (!json[item].hasOwnProperty('IndexMenuType')) {
              //为了兼容老版数据没有IndexMenuType字段的情况
              if (postData.PageType == 1) {
                //首页
                json[item].IndexMenuType = 0
              } else {
                //个人中心
                json[item].IndexMenuType = 1
              }
            }
            if (json[item].IndexMenuType == 0) {
              json[item].template = item2?.value + 'CCode'
            } else {
              json[item].template = item2?.valueCenter + 'CCode'
            }
          } else {
            json[item].template = item2.value + 'CCode'
          }
          json[item] = item2.convert(json[item])
          seek = true
        }
        if (!seek) {
          //没有进入基本配置中
          json[item] = null
        }
      }
      console.log(json, '处理好的json')
      callback(json, globalSetting)
    },
    postData,
    errorCallback,
  )
}

module.exports = {
  getPageData: getPageData,
}

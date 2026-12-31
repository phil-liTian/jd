import common from '@/libs/utils/common.js'
import store from '@/store'
import axios from '@/libs/utils/util/request.js'

//获取对外接口数据
var getPageSource = async function (callback, postData, errorCallback) {
  postData.MallID = store.getters.mid
  const res = await axios({
    url: `${process.env.VUE_APP_API_LITEAPP}/lapp/gethomepage`,
    data: postData,
  })
  if (res.m === 1) {
    callback(res)
  } else {
    errorCallback(res)
  }
}

var getPageData = function (page, postData, templateMaping, callback, errorCallback) {
  getPageSource(
    function (res) {
      var globalSetting = JSON.parse(res.d).Page.GlobalSetting
      var pageId = JSON.parse(res.d).Page.DraftID
      var pageTitle = JSON.parse(res.d).Page.PageSettingName

      if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
        globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
      }
      page.globalSetting = globalSetting
      page.pageId = pageId
      page.pageTitle = pageTitle
      page.Sa = {
        ...page.Sa,
        id: pageId,
        tit: pageTitle,
      }
      var json = JSON.parse(res.d).ExItemList
      json.push(JSON.parse(res.d).Page.BottomMenu)

      for (var item in json) {
        var seek = false

        for (var item2 in templateMaping) {
          if (json[item] && templateMaping[item2].key == json[item].PageAsse) {
            if (json[item].PageAsse == 2) {
              // console.log('json[item].IndexMenuType == ' + json[item].IndexMenuType)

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

              // console.log('json[item].IndexMenuType == ' + json[item].IndexMenuType)

              if (json[item].IndexMenuType == 0) {
                json[item].template = templateMaping[item2].value + 'CCode'
              } else {
                json[item].template = templateMaping[item2].valueCenter + 'CCode'
              }
            } else {
              json[item].template = templateMaping[item2].value + 'CCode'
            }

            json[item] = templateMaping[item2].convert(json[item])
            seek = true
            continue
          }
        }

        if (!seek) {
          //没有进入基本配置中
          json[item] = null
        }
      }

      // console.log(json, '处理好的json')
      callback(json, globalSetting)
    },
    postData,
    errorCallback
  )
}

module.exports = {
  getPageData: getPageData,
}

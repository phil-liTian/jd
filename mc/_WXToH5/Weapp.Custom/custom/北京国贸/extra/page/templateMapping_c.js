import common from '../../utils/common'
import {getPageObj} from '../extraUtils/extraUtils'
module.exports = {
  templates: [
    {
      key: '首页-用户组件',
      value: 'customHomeUser',
      convert: function (data) {
        return data
      },
    },
    {
      key: '首页-活动组件',
      value: 'customHomeActivity',
      convert: function (data) {
        return data
      },
    },
    {
      key: '会员中心-用户组件',
      value: 'customCenterUser',
      convert: function (data) {
        return data
      },
    },
    {
      key: '会员中心-会员权益组件',
      value: 'customCenterRight',
      convert: function (data) {
        return data
      },
    },
    {
      key: '会员中心-服务组件',
      value: 'customCenterService',
      convert: function (data) {
        return data
      },
    },
    {
      key: '会员中心-退出',
      value: 'customCenterLogout',
      convert: function (data) {
        return data
      },
    },
    {
      key: 11,
      value: 'bottomMenu',
      convert: function (data) {
        function getUrl (url){
          return url?.replace(/\?.*/, '' ).replace(/(https:)?\/\//, '')
        }
        const that = getPageObj(0)
        for (var i = 0; i < data.ItemList.length; i++) {
          var photo = common.formatImgUrl(data.ItemList[i].Photo, data.ItemList[i].PhotoWidth, data.ItemList[i].PhotoHeight, 1, 80, '_raw')
          data.ItemList[i].Photo = photo
          let pageUrl = getUrl(decodeURIComponent(that.pageUrl))
          data.ItemList[i].isCurrent = pageUrl && pageUrl === getUrl(data.ItemList[i].Url)
        }
        return data
      },
    },
  ],
}

import common from '../../utils/common'
module.exports = {
  templates: [
    {
      key: '西岸金融-小程序-首页-头部组件',
      value: 'customHeader',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-Banner',
      value: 'customBanner',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-常用菜单',
      value: 'customCommonMenu',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-新店',
      value: 'customNewShop',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-最新活动',
      value: 'customNewActivity',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-积分兑礼',
      value: 'customPointExchange',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-券组件',
      value: 'customCoupon',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-浮标',
      value: 'customFloatIcon',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-周边信息',
      value: 'customNearby',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-报名提醒',
      value: 'activityTips',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-我的Banner',
      value: 'customUserBanner',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-头部组件',
      value: 'customUserHeader',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-会员卡组件',
      value: 'customUserCard',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-首页-种草瀑布流',
      value: 'contentList',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-会员权益',
      value: 'customUserRight',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-尊贵会员权益',
      value: 'customNobleUserRight',
      convert: function(data) {
        return data
      },
    },
    {
      key: '西岸金融-小程序-个人中心-会员等级',
      value: 'customMemberLevel',
      convert: function(data) {
        return data
      },
    },
    {
      key: 11,
      value: 'bottomMenu',
      convert: function(data) {
        const that = getCurrentPages().pop()

        function getUrl(url) {
          return url?.replace(/\?.*/, '').replace(/(https:)?\/\//, '')
        }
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

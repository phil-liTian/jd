const common = require('../../utils/common.js')
module.exports = {
    templates: [{
        key: '新鸿基-小程序-首页Tab组件',
        value: 'customHomeTemp',
        PageAsse:2,
        convert: function (data) {
          return data
        },
      },
      {
        key: '新鸿基-小程序-首页-用户信息组件',
        value: 'customUserInfo',
        convert: function (data) {
          data.isLogin = common.isLogin()
          return data
        },
      },
      {
        key: '新鸿基-小程序-积分换礼组件',
        value: 'customGift',
        convert: function (data) {
          return data
        },
      },
      {
        key: '新鸿基-小程序-个人中心组件',
        value: 'customCenterInfo',
        convert: function (data) {
          data.isLogin = common.isLogin()
          return data
        },
      },
      {
        key: '新鸿基-小程序-首页-直播组件',
        value: 'customLive',
        convert: function (data) {
          data.isLogin = common.isLogin()
          return data
        },
      },
      {
        key: '新鸿基-小程序-限时秒杀组件',
        value: 'customSale',
        convert: function (data) {
          data.isLogin = common.isLogin()
          return data
        },
      },
      {
        key: '新鸿基-小程序-滚动消息组件',
        value: 'customScrollMessage',
        convert: function (data) {
          data.isLogin = common.isLogin()
          return data
        },
      }],
  }
  
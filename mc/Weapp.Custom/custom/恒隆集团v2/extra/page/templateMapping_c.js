module.exports = {
  templates: [
    {
      key: '恒隆集团-小程序-首页-头部组件',
      value: 'customHomeNav',
      convert: function (data) {
        return {
          ...data,
          className: 'custom-nav',

        }
      },
    },
    {
      key: '恒隆集团-小程序-首页-会员卡片组件',
      value: 'customHomeUserCard',
      convert: function (data) {
        return data
      },
      hooks: [ {hook: 'autologinCallback',handlers: ['getUserAndMallCard', 'UnReadNoticeCount'] }, {hook: 'onShow',handlers: ['getUserAndMallCard', 'UnReadNoticeCount'] }],
    },
    {
      key: '恒隆集团-小程序-首页-热门活动组件',
      value: 'customHomeHotActivity',
      convert: function (data) {
        return data
      },
    },
    {
      key: '恒隆集团-小程序-首页-菜单组件',
      value: 'customHomeMenu',
      convert: function (data) {
        return data
      },
    },
    {
      key: '恒隆集团-小程序-首页-会员礼遇组件',
      value: 'customHomeMemberGift',
      convert: function (data) {
        return {
          ...data,
          component: 'customHomePointsArea',
        }
      },
    },
    {
      key: '恒隆集团-小程序-首页-积分专区组件',
      value: 'customHomePointsArea',
      convert: function (data) {
        return {
          ...data,
          component: 'customHomePointsArea',
        }
      },
    },
    {
      key: '恒隆集团-小程序-个人中心-用户信息组件',
      value: 'customCenterUserInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '恒隆集团-小程序-自定义页面-privilege组件',
      value: 'privilegePage',
      convert: function (data) {
        return data
      },
    },
  ],
}

module.exports = {
  templates: [
    {
      key: '成都光环-小程序-个人中心-会员卡',
      value: 'userCenterUserInfo',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-个人中心-会员进度',
      value: 'userCenterUserLevelProgress',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-个人中心-菜单集合',
      value: 'userCenterMenus',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-首页-品牌推荐',
      value: 'homeBrandRecommend',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-首页-精选活动',
      value: 'homePickedActivity',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-首页-活动切换',
      value: 'homeChooseActivity',
      convert: function(data) {
        return data
      },
    },
    {
      key: '成都光环-小程序-首页-限时优惠',
      value: 'homeLimitedFree',
      convert: function(data) {
        return data
      },
    },
  ],
}

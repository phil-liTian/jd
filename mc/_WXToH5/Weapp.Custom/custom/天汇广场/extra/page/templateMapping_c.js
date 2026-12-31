module.exports = {
  templates: [
    {
      key: '天汇广场-小程序-首页-会员信息',
      value: 'customUserMemberInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '天汇广场-小程序-首页-福利券',
      value: 'welfareCoupon',
      convert: function (data) {
        return data
      },
    },
    {
      key: `天汇广场-小程序-首页-${getApp().globalData.jifen}商城`,
      value: 'pointsMall',
      convert: function (data) {
        return data
      },
    },
    {
      key: '天汇广场-小程序-首页-会员活动',
      value: 'memberActivity',
      convert: function (data) {
        return data
      },
    },
    {
      key: '天汇广场-小程序-个人中心-升降级',
      value: 'userCenterUpgrade',
      convert: function (data) {
        return data
      },
    },
  ],
}
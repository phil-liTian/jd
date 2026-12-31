module.exports = {
  templates: [
    {
      key: '万泰汇-小程序-首页-个人信息',
      value: 'customHomeUserInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '万泰汇-小程序-首页-福利券',
      value: 'customHomeCoupon',
      convert: function (data) {
        return data
      },
    },
    {
      key: '万泰汇-小程序-个人中心-升降级',
      value: 'wtUpgradeLevel',
      convert: function (data) {
        return data
      },
    },
  ],
}

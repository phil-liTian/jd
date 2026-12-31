module.exports = {
  templates: [
    {
      key: '个人中心-会员卡',
      value: 'userCenterUserInfo',
      convert: function (data) {
        return data
      },
    },
    {
      key: '个人中心-会员进度',
      value: 'userCenterUserLevelProgress',
      convert: function (data) {
        return data
      },
    },
    {
      key: '个人中心-菜单集合',
      value: 'userCenterMenus',
      convert: function (data) {
        return data
      },
    },
    {
      key: '首页-固底组件',
      value: 'customHomeBottomTab',
      convert: function (data) {
        return data
      },
    },
  ],
}

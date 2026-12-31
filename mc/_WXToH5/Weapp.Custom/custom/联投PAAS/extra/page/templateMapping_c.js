module.exports = {
  templates: [
    {
      key: '湖北联投-小程序-首页-天气',
      value: 'weatherComponent',
      convert: function (data) {
        return data
      },
    },
    {
      key: '湖北联投-小程序-首页-头条',
      value: 'newsComponent',
      convert: function (data) {
        return data
      },
    },
    {
      key: '湖北联投-小程序-首页-精品推荐',
      value: 'recommendComponent',
      convert: function (data) {
        return data
      },
    },
    {
      key: '湖北联投-小程序-首页-关注账号',
      value: 'followAccountComponent',
      convert: function (data) {
        return data
      },
    },

    {
      key: '湖北联投-小程序-我的-用户信息',
      value: 'userInfoComponent',
      convert: function (data) {
        return data
      },
    },
    {
      key: '湖北联投-小程序-我的-订阅和关注',
      value: 'userGoFollowComponent',
      convert: function (data) {
        return data
      },
    },
  ],
}

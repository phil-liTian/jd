module.exports = {
  templates: [
    {
      key: '太古集团-小程序-AiAgent-悬浮球',
      value: 'aiAgentFloating',
      convert: function (data) {
        data.showBall = true
        return data
      },
    },
    {
      key: '太古集团-小程序-AiAgent-开场动画',
      value: 'aiAgentAnimation',
      convert: function (data) {
        return data
      },
    },
    {
      key: '三亚太古里-小程序-首页-Tab',
      value: 'sytglHomeTab',
      convert: function (data) {
        return data
      },
    },
    {
      key: '三亚太古里-小程序-首页-用户信息',
      value: 'sytglHomeUserInfo',
      convert: function (data) {
        return data
      },
    },
  ],
}

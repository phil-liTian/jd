const {jifen} = getApp().globalData
module.exports = {
  templates: [
    {
    key: `前滩太古里-小程序-自定义页面-${jifen}清零提醒组件`,
    value: 'clearPointTips',
      convert: function (data) {
        return data
      },
    },
    {
      key: `前滩太古里-小程序-自定义页面-${jifen}换礼组件`,
      value: 'giftCategory',
      convert: function (data) {
        return data
      },
    },
  ],
}

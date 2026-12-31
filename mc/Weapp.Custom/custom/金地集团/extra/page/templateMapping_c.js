let extjson = wx.getExtConfigSync ? wx.getExtConfigSync() : {}
module.exports = {
  templates: [
    {
      key: `金地集团-小程序-${extjson.jifen}清零组件`,
      value: 'jdjtGlobalResetJifen',
      convert: function(data) {
        return data
      },
    },
  ],
}

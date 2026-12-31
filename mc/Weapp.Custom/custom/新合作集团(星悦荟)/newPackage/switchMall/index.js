const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {

    },
    onLoad:function(options){
      wx.reLaunch({
        url:`/pages/index/index?q=${options.q}`
      })
   },
  }))
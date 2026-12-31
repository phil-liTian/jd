const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({


  /**
   * 页面的初始数据
   */
  data: {
    feedbackEntryData: [{
      url:'',
      name: '意见与反馈'
    },
    {
      url:'',
      name: '常见问题'
    }]
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      feedbackEntryData: [{
        url: this.domain + 'a/home/' + app.globalData.mallId + '/feedback/list',
        name: '意见与反馈'
      },
      {
        url: this.domain + 'a/custom/' + app.globalData.mallId + '/xtd/faq',
        name: '常见问题'
      }]
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  }
}))
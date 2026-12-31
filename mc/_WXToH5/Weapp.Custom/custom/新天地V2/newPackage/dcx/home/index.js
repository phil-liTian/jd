const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      detail: null,
      markImgIndex: 0,
      showPage: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      this.setData({
        detail: {
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/66g4b203-96ce-4741-ac42-fcb00ebcaba6.png',
            'https://i1.mallcoo.cn/sp_mall/60g4b686-00d2-4b3f-b57a-2cef04602245.png',
            'https://i1.mallcoo.cn/sp_mall/62g5b682-3ef3-4add-99e1-d99a945a5164.png',
            'https://i1.mallcoo.cn/sp_mall/67g7b54d-9033-4f96-b41e-251c452891df.png',
            'https://i1.mallcoo.cn/sp_mall/65g2b34a-64f5-4a45-9c7c-7ab117c2b753.png',
          ],
          LinkList: [
            { MallID: 10764, MallName: '上海新天地' },
            { MallID: 10743, MallName: '虹桥天地' },
            { MallID: 10775, MallName: '瑞虹天地' },
            { MallID: 10776, MallName: '创智天地' },
            { MallID: 10780, MallName: '武汉天地' },
            { MallID: 10782, MallName: '重庆天地' },
            { MallID: 10778, MallName: '佛山岭南天地' },
          ],
        },
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      return {
        title: '天地新引力',
        path: common.getShareUrl(this.domain + 'a/custom/' + getApp().globalData.mallId + '/dcx/home'),
      }
    },
    loadImg: function() {
      this.setData({
        markImgIndex: this.data.markImgIndex + 1,
      })
      if (this.data.markImgIndex == this.data.detail.PageBlock.length) {
        this.setData(
          {
            showPage: true,
          },
          function() {
            wx.hideLoading()
          }
        )
      }
    },
    handleRedirect: function(e) {
      let mallId = e.currentTarget.dataset.mallid,
        url = this.domain + 'a/custom/' + mallId + '/dcx/detail'
      wx.navigateTo({
        url: '/pages/index/index?q=' + encodeURIComponent(url),
      })
    },
  })
)

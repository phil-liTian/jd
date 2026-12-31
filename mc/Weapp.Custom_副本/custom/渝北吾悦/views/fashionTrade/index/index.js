const master = require('../../../utils/app/master.js')
import { getBestTradingList } from '../../../extra/apis/fashionTrade'
Page(
  master.build({
    data: {
      isFirst: false,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/fashion/index',
        _signid: 0,
        _tit: '潮物交易',
      },
      pageIndex: 1,
      pageSize: 6,
      list: [],
      totalCount: 0,
    },
    onLoad() {
      const { domain, mallId } = getApp().globalData
      this.setData({
        itemUrl: `${domain}a/custom/${mallId}/fashion/detail?ID=`,
      })
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    /*  初始化 */
    getList(isClear) {
      let { pageSize, pageIndex, list } = this.data
      getBestTradingList({ pageSize, pageIndex })
        .then(res => {
          if (res?.d?.data) {
            const { totalCount, data } = res.d.data
            this.data.totalCount = totalCount
            if (isClear) {
              list = []
            }
            this.setData({
              list: list.concat(data),
              totalCount,
            })
          }
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          wx.stopPullDownRefresh()
        })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      this.data.pageIndex = 1
      this.getList(true)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      const { totalCount, list } = this.data
      if (totalCount > list.length) {
        this.data.pageIndex += 1
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

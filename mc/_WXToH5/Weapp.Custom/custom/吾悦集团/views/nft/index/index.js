import master from '../../../utils/app/master.js'
import { getDigitalBannerList, getDigitalCollectionList } from '../../../extra/apis/nft/index'
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'

Page(
  master.build({
    data: {
      refresherTriggered: false,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/index',
        _signid: 0,
        _tit: '数字藏品',
      },
      pagination: {
        pageIndex: 1,
        pageSize: 10,
      },
      list: [],
      last: false,
      now: Date.now(),
      detailUrl: getNftRouteList().detail + '?id=',
    },
    onLoad: function() {
      this.getBannerList()
      this.getList()
    },
    getBannerList() {
      try {
        getDigitalBannerList().then(res => {
          const { d } = res
          if (d) {
            this.setData({
              bannerList: res.d,
            })
          }
        })
        // eslint-disable-next-line no-empty
      } catch {}
    },
    async getList() {
      try {
        await getDigitalCollectionList({
          pageInfo: this.data.pagination,
        }).then(res => {
          if (res.d) {
            this.setData({
              list: this.data.list.concat(res.d),
              last: res.last,
            })
          }
        })
        // eslint-disable-next-line no-empty
      } catch {}
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
    async bindrefresherrefresh() {
      this.setData({
        refresherTriggered: true,
      })
      wx.showLoading()
      this.data.pagination.pageIndex = 1
      this.data.list = []
      await Promise.all([this.getList(), this.getBannerList()])
      this.setData({
        refresherTriggered: false,
      })
      wx.hideLoading()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      if (!this.data.last) {
        this.data.pagination.pageIndex++
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
  }),
)

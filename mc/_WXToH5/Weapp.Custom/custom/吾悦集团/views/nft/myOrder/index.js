const master = require('../../../utils/app/master.js')
const { getMyOrderList } = require('../../../extra/apis/nft/index')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/orderDetail',
        _signid: 0,
        _tit: '我的订单',
      },
      list: [],
      pagination: {
        pageIndex: 1,
        pageSize: 10,
      },
      last: false,
      refresherTriggered: false,
    },
    onLoad() {
      this.getList()
    },
    getList() {
      const { pagination, list } = this.data
      getMyOrderList({
        PageInfo: {
          PageIndex: pagination.pageIndex,
          PageSize: pagination.pageSize,
        },
      }).then(res => {
        if (res.d) {
          this.setData({
            list: list.concat(res.d),
            last: res.last,
          })
        }
      })
    },
    imageLoad(e) {
      const { width, height } = e.detail
      this.setData({
        detailImageHeight: (width / 750) * height,
      })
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
    onPullDownRefresh: function() {},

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
      await this.getList()
      this.setData({
        refresherTriggered: false,
      })
      wx.hideLoading()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    bindscrolltolower: function() {
      const { last } = this.data
      if (!last) {
        this.data.pagination.pageIndex++
        this.getList()
      }
    },
  }),
)

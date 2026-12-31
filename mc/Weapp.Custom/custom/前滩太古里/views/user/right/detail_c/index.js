const master = require('../../../../utils/app/master.js')
const { getCustomMemberRightsBySubID } = require('../../../../extra/apis/user/index')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/qttgl/user/rightDetail',
        _signid: 0,
        _tit: '会员权益',
      },
      itemIndex: 0,
      list: [],
    },
    onLoad() {
      this.setData({
        itemIndex: +this.options.index,
      })
      this.getCustomMemberRightsBySubID()
    },
    getCustomMemberRightsBySubID() {
      const { scid, pid } = this.options
      getCustomMemberRightsBySubID({
        CategoryID: pid,
        SubID: scid,
      }).then(res => {
        if (res.d) {
          this.setData({
            list: res.d,
          })
        }
      })
    },
    itemClick(e) {
      this.setData({
        itemIndex: e.currentTarget?.dataset.index,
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
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
  }),
)

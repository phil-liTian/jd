const master = require('../../../utils/app/master.js')
const { getArticleContent, getArticleList } = require('../../../extra/apis/common')
Page(
  master.build({
    data: {
      showMoreButton: false,
      cid: '',
      scid: '',
      html: '',
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/user/upgradeCard',
        _signid: 0,
        _tit: '升级会员卡',
      },
    },
    onLoad: function() {
      this.getArticleContent()
    },
    getArticleContent() {
      getArticleContent({
        id: this.options.id,
        ir: 1,
        ispreview: null,
      }).then(res => {
        if (res.d && res.m) {
          this.data.cid = res.d.cid
          this.data.scid = res.d.scid
          this.setData({
            html: res.d.c,
          })
          this.getArticleList()
        }
      })
    },
    getArticleList() {
      const { cid, scid } = this.data
      getArticleList({
        cid,
        pi: 1,
        ps: 20,
        scid,
        showArt: null,
      }).then(res => {
        if (res.d && res.m) {
          this.setData({
            showMoreButton: res.d?.l?.length,
          })
        }
      })
    },
    toMoreActive() {
      const { cid, scid } = this.data
      wx.navigateTo({
        url: `/views/active/moreActive_c/index?cid=${cid}&scid=${scid}`,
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
    onShareAppMessage: function() {},
  }),
)

const master = require('../../../utils/app/master.js')
const { getMallExtentionConfig, getArticleList } = require('../../../extra/apis/common')
const { dealWidthImage } = require('../../../utils/utils')
Page(
  master.build({
    data: {
      couponCount: 12,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/service/exclusive_c',
        _signid: 0,
        _tit: '精美礼券',
      },
      list: [],
    },
    onLoad: function() {
      this.getList()
    },
    async getList() {
      const idRes = await getMallExtentionConfig({
        ConfigKey: 'exclusiveCategoryId',
      })
      if (idRes.d && idRes.m) {
        getArticleList({
          cid: idRes.d?.ConfigValue,
          pi: 1,
          ps: 20,
          showArt: null,
        }).then(res => {
          if (res.d && res.m) {
            this.setData({
              list: res.d.l.map(n => {
                return {
                  title: n.t,
                  // desc: n.s,
                  icon: dealWidthImage(n.sp),
                  html: n.c,
                }
              }),
            })
          }
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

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

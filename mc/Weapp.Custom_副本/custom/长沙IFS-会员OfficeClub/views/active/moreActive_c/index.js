const master = require('../../../utils/app/master.js')
import { getArticleList } from '../../../extra/apis/common'
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/active/moreActive_c',
        _signid: 0,
        _tit: '更多活动',
      },
      list: [],
    },
    dealWidthImage(src) {
      if (src?.indexOf('http') < 0) {
        return (
          getApp().globalData.domain_dynamicImagePath +
          src
            .replace(/\//g, '')
            .replace(/sp_mall/g, 'sp_mall/')
            .replace(/mc/g, 'mc/')
        )
      }
      return src
    },
    getArticleList() {
      const { cid, scid } = this.options
      getArticleList({
        cid,
        pi: 1,
        ps: 20,
        scid,
        showArt: null,
      }).then(res => {
        if (res.d && res.m) {
          this.setData({
            list: res.d.l.map(n => {
              return {
                ...n,
                title: n.t,
                desc: n.s,
                icon: this.dealWidthImage(n.p),
                html: n.c,
              }
            }),
          })
        }
      })
    },
    openHandler(e) {
      console.log('open', e.detail)
      const value = e.detail
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `//m.mallcoo.cn/a/content/${getApp().globalData.mallId}/article/detail?id=${value.ID}&__r=${value.scid}`,
          },
        },
      })
    },
    onLoad: function() {
      this.getArticleList()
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
